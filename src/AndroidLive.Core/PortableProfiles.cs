using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AndroidLive.Core
{
    // Whitelist only presentation data. Never serialize UserSettings, machine paths or ADB keys.
    internal static class PortableProfiles
    {
        internal const string Namespace="urn:android-live:tablets:1";
        internal const int MaximumLength=131072;
        internal static string Write(IEnumerable<DeviceProfile> devices)
        {
            XNamespace ns=Namespace;
            var root=new XElement(ns+"tablets",new XAttribute("version","1"),devices.Select(d=>new XElement(ns+"tablet",
                new XAttribute("id",d.Id),new XAttribute("name",d.Name??""),new XAttribute("androidName",d.AndroidName??""),
                new XAttribute("nameMode",(int)d.NameMode),new XAttribute("serial",d.HardwareSerial??""),
                new XAttribute("endpoint",d.Endpoint??""),new XAttribute("audio",d.Audio),new XAttribute("touches",d.ShowTouches),
                new XAttribute("orientation",(int)d.Orientation))));
            string xml=root.ToString(SaveOptions.DisableFormatting);
            Read(xml); // Apply the same limits on both writing and reading.
            return xml;
        }
        internal static List<DeviceProfile> Read(string xml)
        {
            if(string.IsNullOrEmpty(xml))return new List<DeviceProfile>();
            if(xml.Length>MaximumLength)throw new InvalidDataException("Tabletdata i filen er for store.");
            var options=new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=MaximumLength};
            XElement root;
            using(var reader=XmlReader.Create(new StringReader(xml),options))root=XElement.Load(reader);
            XNamespace ns=Namespace;
            if(root.Name!=ns+"tablets" || (string)root.Attribute("version")!="1")throw new InvalidDataException("Filens tabletformat understøttes ikke.");
            var result=new List<DeviceProfile>();var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(var e in root.Elements()) {
                if(e.Name!=ns+"tablet" || result.Count>=64)throw new InvalidDataException("Ugyldige tabletdata i filen.");
                string id=Text(e,"id",64), endpoint=Text(e,"endpoint",64);
                if(!Regex.IsMatch(id,@"^[a-z0-9][a-z0-9_-]{0,63}$") || !ids.Add(id) || (endpoint.Length>0 && !WifiEndpoint.IsValid(endpoint)))
                    throw new InvalidDataException("Ugyldig eller gentaget tabletidentitet i filen.");
                int mode=Number(e,"nameMode",2),orientation=Number(e,"orientation",2);
                result.Add(new DeviceProfile { Id=id,Name=Text(e,"name",60),AndroidName=Text(e,"androidName",60),
                    NameMode=(DeviceNameMode)mode,HardwareSerial=Text(e,"serial",128),Endpoint=endpoint,
                    Audio=Boolean(e,"audio"),ShowTouches=Boolean(e,"touches"),Orientation=(VideoOrientation)orientation,
                    ReconnectOnStartup=false,ImportedFromPresentation=true });
            }
            return result;
        }
        private static string Text(XElement element,string name,int max)
        {
            string value=(string)element.Attribute(name)??"";
            if(value.Length>max || value.Any(char.IsControl))throw new InvalidDataException("Ugyldig tekst i tabletdata.");
            return value;
        }
        private static int Number(XElement e,string name,int max)
        {if(!int.TryParse((string)e.Attribute(name),out var n)||n<0||n>max)throw new InvalidDataException("Ugyldig tabletindstilling.");return n;}
        private static bool Boolean(XElement e,string name)
        {if(!bool.TryParse((string)e.Attribute(name),out var b))throw new InvalidDataException("Ugyldig tabletindstilling.");return b;}
        internal static bool Matches(DeviceProfile expected,DeviceProfile local) => local!=null &&
            (string.IsNullOrEmpty(expected.HardwareSerial) || expected.HardwareSerial==local.HardwareSerial);
        internal static List<DeviceProfile> Capture(IEnumerable<string> referenced,IEnumerable<DeviceProfile> local,IEnumerable<DeviceProfile> previous)
        {
            var result=new List<DeviceProfile>();
            foreach(string id in referenced.Distinct()) {
                var saved=previous.FirstOrDefault(d=>d.Id==id);var current=local.FirstOrDefault(d=>d.Id==id);
                result.Add(current!=null && (saved==null || Matches(saved,current)) ? current : saved ??
                    new DeviceProfile{Id=id,Name="Tablet fra præsentation",ReconnectOnStartup=false});
            }
            return result;
        }
    }
}
