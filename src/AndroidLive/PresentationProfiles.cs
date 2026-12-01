using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using AndroidLive.Core;
using Office=Microsoft.Office.Core;
using PowerPoint=Microsoft.Office.Interop.PowerPoint;

namespace AndroidLive
{
    // Office callbacks execute on the owning STA. Cache only plain data, never COM objects.
    internal sealed class PresentationProfiles : IDisposable
    {
        private readonly PowerPoint.Application app;
        private readonly UserSettings settings;
        private readonly Action changed;
        private readonly Dictionary<string,List<DeviceProfile>> profiles=new Dictionary<string,List<DeviceProfile>>(StringComparer.OrdinalIgnoreCase);
        internal string Status {get;private set;}="Tabletprofiler følger med, når du gemmer præsentationen.";
        internal PresentationProfiles(PowerPoint.Application app,UserSettings settings,Action changed)
        {
            this.app=app;this.settings=settings;this.changed=changed;
            app.PresentationOpen+=Opened;app.WindowActivate+=Activated;
            app.PresentationBeforeSave+=BeforeSave;app.PresentationSave+=Opened;
            PowerPoint.Presentations decks=null;
            try {decks=app.Presentations;for(int i=1;i<=decks.Count;i++){var deck=decks[i];try{Opened(deck);}finally{Release(deck);}}}
            finally {Release(decks);}
        }
        private void Activated(PowerPoint.Presentation deck,PowerPoint.DocumentWindow window){Opened(deck);}
        private void Opened(PowerPoint.Presentation deck)
        {
            string key=null;
            try {
                key=deck.FullName;
                var ids=Referenced(deck);var embedded=Read(deck).Where(d=>ids.Contains(d.Id)).ToList();
                profiles[key]=embedded;
                var added=embedded.Where(d=>settings.Devices.All(local=>local.Id!=d.Id)).ToList();
                if(added.Count>0) {
                    string selected=settings.SelectedDeviceId;
                    settings.Devices.AddRange(added);
                    settings.SelectedDeviceId=added[0].Id;
                    try{settings.Save();}
                    catch{foreach(var device in added)settings.Devices.Remove(device);settings.SelectedDeviceId=selected;throw;}
                }
                int conflicts=embedded.Count(d=>!PortableProfiles.Matches(d,settings.Devices.FirstOrDefault(local=>local.Id==d.Id)));
                Status=conflicts>0 ? "Tabletidentitet er i konflikt med denne pc. Livebilledet er blokeret for de berørte rammer; profilerne i filen er bevaret." :
                    embedded.Count>0 ? embedded.Count+" tabletprofiler fra filen. Vælg Forbind valgt. På en ny pc kan Opdater valgt / QR være nødvendig. Copilot er ikke nødvendig." :
                    "Gem præsentationen på opsætnings-pc’en, så tabletprofilerne følger med filen.";
                changed();
            } catch(Exception ex) {
                if(key!=null)profiles[key]=null;
                Status="Tabletprofiler kunne ikke læses: "+ex.Message+" Livebilleder fra denne fil er blokeret.";
                changed();
            }
        }
        internal bool CanDisplay(PowerPoint.Presentation deck,string id)
        {
            if(!profiles.TryGetValue(deck.FullName,out var embedded)) {Opened(deck);profiles.TryGetValue(deck.FullName,out embedded);}
            if(embedded==null)return false;
            var expected=embedded.FirstOrDefault(d=>d.Id==id);
            return expected==null || PortableProfiles.Matches(expected,settings.Devices.FirstOrDefault(d=>d.Id==id));
        }
        private void BeforeSave(PowerPoint.Presentation deck,ref bool cancel)
        {
            try {
                var previous=Read(deck);var ids=Referenced(deck);
                if(ids.Count==0 && previous.Count==0)return;
                var captured=PortableProfiles.Capture(ids,settings.Devices,previous);
                string xml=PortableProfiles.Write(captured);
                Office.CustomXMLParts parts=null,matches=null;Office.CustomXMLPart part=null;
                try {
                    parts=deck.CustomXMLParts;matches=parts.SelectByNamespace(PortableProfiles.Namespace);
                    if(matches.Count>1)throw new InvalidOperationException("Filen indeholder flere sæt tabletdata.");
                    if(matches.Count==1) {
                        part=matches[1];
                        if(part.XML!=xml && !part.LoadXML(xml))throw new InvalidOperationException("PowerPoint kunne ikke gemme tabletdata.");
                    } else part=parts.Add(xml);
                    profiles[deck.FullName]=PortableProfiles.Read(xml);
                    Status="Tabletprofiler gemmes med præsentationen. Android Live-pluginet skal også være installeret på den anden pc.";
                } finally {Release(part);Release(matches);Release(parts);}
            } catch(Exception ex) {
                // Preserve both the presentation and previous metadata. Do not silently cancel the user's save.
                Status="Præsentationen kan gemmes, men tabletprofilerne blev ikke opdateret: "+ex.Message;
                System.Windows.Forms.MessageBox.Show(Status,"Android Live · Tabletprofiler",System.Windows.Forms.MessageBoxButtons.OK,System.Windows.Forms.MessageBoxIcon.Warning);
            }
            changed();
        }
        private static List<DeviceProfile> Read(PowerPoint.Presentation deck)
        {
            Office.CustomXMLParts parts=null,matches=null;Office.CustomXMLPart part=null;
            try {
                parts=deck.CustomXMLParts;matches=parts.SelectByNamespace(PortableProfiles.Namespace);
                if(matches.Count==0)return new List<DeviceProfile>();
                if(matches.Count!=1)throw new InvalidOperationException("Filen indeholder flere sæt tabletdata.");
                part=matches[1];return PortableProfiles.Read(part.XML);
            } finally {Release(part);Release(matches);Release(parts);}
        }
        private static HashSet<string> Referenced(PowerPoint.Presentation deck)
        {
            var ids=new HashSet<string>(StringComparer.Ordinal);PowerPoint.Slides slides=null;
            try {
                slides=deck.Slides;
                for(int s=1;s<=slides.Count;s++) {
                    PowerPoint.Slide slide=null;PowerPoint.Shapes shapes=null;
                    try {
                        slide=slides[s];shapes=slide.Shapes;
                        for(int i=1;i<=shapes.Count;i++) {
                            PowerPoint.Shape shape=null;PowerPoint.Tags tags=null;
                            try {shape=shapes[i];tags=shape.Tags;string id=SlideIdentity.Resolve(shape.Name,tags[SlideIdentity.Tag],tags[LegacyCompatibility.SlideTag]);if(id!=null)ids.Add(id);}
                            finally{Release(tags);Release(shape);}
                        }
                    } finally{Release(shapes);Release(slide);}
                }
                return ids;
            } finally{Release(slides);}
        }
        private static void Release(object value){if(value!=null && Marshal.IsComObject(value))Marshal.ReleaseComObject(value);}
        public void Dispose()
        {app.PresentationOpen-=Opened;app.WindowActivate-=Activated;app.PresentationBeforeSave-=BeforeSave;app.PresentationSave-=Opened;profiles.Clear();}
    }
}
