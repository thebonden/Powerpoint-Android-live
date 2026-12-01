using System;
using System.IO;
using System.Linq;
using AndroidLive;
using AndroidLive.Core;

internal static class PortableProfilesTests
{
    private static DeviceProfile Device(string id="tablet-a",string serial="device-A") => new DeviceProfile {
        Id=id,Name="Min undervisningstablet ÆØÅ",AndroidName="Samsung",NameMode=DeviceNameMode.Custom,
        HardwareSerial=serial,Endpoint="10.0.0.8:4444",Audio=true,ShowTouches=true,Orientation=VideoOrientation.Portrait };
    internal static void Run(Action<string,Action> test)
    {
        test("portable: two tablet profiles round trip without keys, paths or autoconnect",()=>{
            var list=PortableProfiles.Read(PortableProfiles.Write(new[]{Device(),Device("tablet-b","device-B")}));
            Check(list.Count==2 && list[0].Name==Device().Name && list[0].Id=="tablet-a");
            Check(list[0].Audio && list[0].ShowTouches && list[0].Orientation==VideoOrientation.Portrait);
            Check(list.All(d=>d.ImportedFromPresentation && !d.ReconnectOnStartup));
            string xml=PortableProfiles.Write(list);
            Check(!xml.Contains("ScrcpyPath")&&!xml.Contains("AdbPath")&&!xml.Contains("ReconnectOnStartup")&&!xml.Contains("adbkey"));
        });
        test("portable: only referenced profiles travel and missing profiles keep slide identity",()=>{
            var captured=PortableProfiles.Capture(new[]{"tablet-a","tablet-a","missing"},new[]{Device(),Device("unused")},new DeviceProfile[0]);
            Check(captured.Count==2 && captured[0].Id=="tablet-a" && captured[1].Id=="missing");
            Check(!captured[1].ReconnectOnStartup && captured[1].Endpoint=="");
        });
        test("portable: identity collision keeps file profile and blocks wrong live video",()=>{
            var saved=Device();var other=Device(serial:"wrong-device");
            Check(!PortableProfiles.Matches(saved,other));Check(!PortableProfiles.Matches(saved,null));
            Check(PortableProfiles.Capture(new[]{saved.Id},new[]{other},new[]{saved})[0].HardwareSerial=="device-A");
        });
        test("portable: absent local profile does not erase embedded identity on save",()=>{
            var saved=Device();Check(PortableProfiles.Capture(new[]{saved.Id},new DeviceProfile[0],new[]{saved})[0].HardwareSerial==saved.HardwareSerial);
            Check(PortableProfiles.Capture(new string[0],new[]{saved},new[]{saved}).Count==0);
        });
        test("portable: DTD, oversized data, unknown version and duplicates rejected",()=>{
            Reject(()=>PortableProfiles.Read("<!DOCTYPE tablets [<!ENTITY x SYSTEM 'file:///C:/test'>]><tablets>&x;</tablets>"));
            Reject(()=>PortableProfiles.Read(new string('x',PortableProfiles.MaximumLength+1)));
            string xml=PortableProfiles.Write(new[]{Device()});
            Reject(()=>PortableProfiles.Read(xml.Replace("version=\"1\"","version=\"2\"")));
            Reject(()=>PortableProfiles.Write(new[]{Device(),Device()}));
            Reject(()=>PortableProfiles.Write(new[]{Device("../path")}));
        });
        test("portable: endpoint and enum values validated before importing",()=>{
            var d=Device();d.Endpoint="10.0.0.8:4444 --bad";Reject(()=>PortableProfiles.Write(new[]{d}));
            d=Device();d.Orientation=(VideoOrientation)99;Reject(()=>PortableProfiles.Write(new[]{d}));
        });
        test("portable: QR cannot replace an imported tablet with the wrong hardware",()=>{
            var profile=PortableProfiles.Read(PortableProfiles.Write(new[]{Device()}))[0];
            var settings=new UserSettings();settings.Devices.Add(profile);
            Reject(()=>settings.AcceptConnection(profile,new DeviceConnection{Endpoint="10.0.0.9:5555",Serial="wrong",Name="Other"}));
            Check(profile.HardwareSerial=="device-A"&&profile.Endpoint=="10.0.0.8:4444");
        });
        test("portable: tablet already paired on destination keeps both slide identities",()=>{
            var profile=PortableProfiles.Read(PortableProfiles.Write(new[]{Device()}))[0];
            var settings=new UserSettings();settings.Devices.Add(Device("local-id"));settings.Devices.Add(profile);
            var accepted=settings.AcceptConnection(profile,new DeviceConnection{Endpoint="10.0.0.9:5555",Serial="device-A",Name="Samsung"});
            Check(accepted.Id=="tablet-a" && settings.Devices.Count==2 && accepted.Endpoint=="10.0.0.9:5555");
        });
        test("portable: imported guard survives local settings save and reload",()=>{
            string folder=Path.Combine(Path.GetTempPath(),"AndroidLive-portable-"+Guid.NewGuid().ToString("N"));
            try {
                var settings=new UserSettings();settings.Devices.Add(PortableProfiles.Read(PortableProfiles.Write(new[]{Device()}))[0]);
                string file=Path.Combine(folder,"settings.xml");settings.SaveTo(file);
                var loaded=UserSettings.LoadFrom(file,file);Check(loaded.Selected.ImportedFromPresentation && !loaded.Selected.ReconnectOnStartup);
            }finally{if(Directory.Exists(folder))Directory.Delete(folder,true);}
        });
    }
    private static void Reject(Action action){bool rejected=false;try{action();}catch(Exception){rejected=true;}Check(rejected);}
    private static void Check(bool value){if(!value)throw new Exception("Portable profile assertion failed");}
}
