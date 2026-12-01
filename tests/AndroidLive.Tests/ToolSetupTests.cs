using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AndroidLive.Core;

internal static class FakeTools
{
    private static string path;
    internal static string Exe {
        get {
            if(path!=null) return path;
            var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
            AdbServerGuard.ServerPort=((IPEndPoint)listener.LocalEndpoint).Port;
            Task.Run(()=>{
                try { while(true) using(var client=listener.AcceptTcpClient()) using(var stream=client.GetStream()) {
                    var query=new byte[16];int offset=0;
                    while(offset<query.Length){int count=stream.Read(query,offset,query.Length-offset);if(count==0)break;offset+=count;}
                    byte[] reply=Encoding.ASCII.GetBytes("OKAY00040029");stream.Write(reply,0,reply.Length);
                } } catch(SocketException){} catch(ObjectDisposedException){} catch(IOException){}
            });
            AppDomain.CurrentDomain.ProcessExit+=(s,e)=>listener.Stop();
            string folder=Path.Combine(Path.GetTempPath(),"AndroidLive-tools-tests-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            path=Path.Combine(folder,"scrcpy.exe");
            File.Copy(typeof(FakeTools).Assembly.Location,path);
            File.Copy(path,Path.Combine(folder,"adb.exe"));
            foreach(string name in new[]{"scrcpy-server","SDL3.dll","avcodec-test.dll","avformat-test.dll","avutil-test.dll","swresample-test.dll","libusb-1.0.dll","AdbWinApi.dll","AdbWinUsbApi.dll"})
                File.WriteAllText(Path.Combine(folder,name),"test fixture");
            AppDomain.CurrentDomain.ProcessExit+=(s,e)=>{try{Directory.Delete(folder,true);}catch(IOException){} };
            return path;
        }
    }
}
internal static class ToolSetupTests
{
    internal static int ProbeHttps()
    {
        var old=System.Net.ServicePointManager.SecurityProtocol;
        try {
            // Reproduce legacy TLS defaults inherited from an Office host, in this test process only.
            System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls;
            Fixture(root=>{
                string path=Path.Combine(root,"platform.zip");
                ToolSetup.DownloadAsync("https://dl.google.com/android/repository/platform-tools_r37.0.3-win.zip",path,CancellationToken.None).GetAwaiter().GetResult();
                ToolSetup.VerifyHash(path,"89d108360a3bf2924d3bea837239edaccc22fd6ff5befd3787c4348a9fe4f09d");
                string scrcpy=Path.Combine(root,"scrcpy.zip");
                ToolSetup.DownloadAsync("https://github.com/Genymobile/scrcpy/releases/download/v5.0.1/scrcpy-win64-v5.0.1.zip",scrcpy,CancellationToken.None).GetAwaiter().GetResult();
                ToolSetup.VerifyHash(scrcpy,"b12a2c4ee8be317422451fc7dcf8ee20a71b5ea7ef9ad73ddd825a25316227a5");
                Check(System.Net.ServicePointManager.SecurityProtocol==System.Net.SecurityProtocolType.Tls);
            });
            Console.WriteLine("Official HTTPS downloads and hashes passed under legacy host TLS defaults; host configuration unchanged.");return 0;
        } catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
        finally{System.Net.ServicePointManager.SecurityProtocol=old;}
    }
    internal static int ProbePackages(string platformZip,string scrcpyZip)
    {
        try {
            Fixture(root=>{
                ToolSetup.VerifyHash(platformZip,"89d108360a3bf2924d3bea837239edaccc22fd6ff5befd3787c4348a9fe4f09d");
                ToolSetup.VerifyHash(scrcpyZip,"b12a2c4ee8be317422451fc7dcf8ee20a71b5ea7ef9ad73ddd825a25316227a5");
                ToolSetup.Extract(platformZip,Path.Combine(root,"adb"),CancellationToken.None);
                ToolSetup.Extract(scrcpyZip,Path.Combine(root,"scrcpy"),CancellationToken.None);
                string adb=Path.Combine(root,"adb","platform-tools","adb.exe");
                string scrcpy=Path.Combine(root,"scrcpy","scrcpy-win64-v5.0.1","scrcpy.exe");
                Check(ToolSetup.AdbComplete(adb));
                Check(ToolSetup.AdbVersion(LocalCommand.RunAsync(adb,"version",CancellationToken.None,TimeSpan.FromSeconds(5)).GetAwaiter().GetResult().Output));
                ToolSetup.ValidateScrcpyAsync(scrcpy,CancellationToken.None).GetAwaiter().GetResult();
            });
            Console.WriteLine("Official archive hashes, safe extraction, completeness and versions passed.");return 0;
        } catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    internal static void Run(Action<string,Action> test)
    {
        test("download: host TLS settings and certificate validation stay unchanged",()=>{
            var before=System.Net.ServicePointManager.SecurityProtocol;
            using(var handler=ToolSetup.DownloadHandler()) {
                Check(handler.SslProtocols==System.Security.Authentication.SslProtocols.Tls12);
                Check(!handler.AllowAutoRedirect && handler.ServerCertificateCustomValidationCallback==null);
            }
            Check(System.Net.ServicePointManager.SecurityProtocol==before);
            Check(ToolSetup.DownloadError(new System.Net.Http.HttpRequestException("generic",new IOException("certificate detail"))).Contains("certificate detail"));
        });
        test("tools: consent required before filesystem or network work",()=>Reject(()=>ToolSetup.InstallAsync(true,false,CancellationToken.None).GetAwaiter().GetResult()));
        test("tools: approved HTTPS hosts only",()=>{
            foreach(string uri in new[]{"http://dl.google.com/a","https://github.com.evil.test/a","https://user@github.com/a","https://github.com:444/a","file:///C:/test"})
                Check(!ToolSetup.AllowedDownload(new Uri(uri)));
            Check(ToolSetup.AllowedDownload(new Uri("https://release-assets.githubusercontent.com/a")));
        });
        test("tools: reject old and unknown ADB protocols",()=>{
            Check(ToolSetup.AdbVersion("Android Debug Bridge version 1.0.41\nVersion 37.0.3-123"));
            foreach(string s in new[]{"", "Android Debug Bridge version 1.0.410\nVersion 37.0.3", "Android Debug Bridge version 1.0.40\nVersion 37.0.3", "Android Debug Bridge version 1.0.41\nVersion 29.0.6"}) Check(!ToolSetup.AdbVersion(s));
        });
        test("tools: scrcpy compatibility boundaries",()=>{
            foreach(string s in new[]{"scrcpy 4.1", "scrcpy 5.0.1"}) Check(ToolSetup.ScrcpyVersionSupported(s));
            foreach(string s in new[]{"scrcpy 3.3.4","scrcpy 4.0","scrcpy 6.0","garbage"}) Check(!ToolSetup.ScrcpyVersionSupported(s));
        });
        test("tools: WinTAK, network and relative paths excluded",()=>{
            foreach(string s in new[]{@"C:\WinTAK\adb.exe",@"C:\tools\wintak-backup\adb.exe",@"\\host\share\adb.exe","adb.exe"}) Check(!ToolSetup.SafeLocal(s));
        });
        test("tools: complete scrcpy does not require adjacent ADB",()=>{
            string exe=FakeTools.Exe;
            Check(ScrcpyLocator.IsComplete(exe));
            string adb=Path.Combine(Path.GetDirectoryName(exe),"adb.exe");
            File.Move(adb,adb+".hold");
            try {Check(ScrcpyLocator.IsComplete(exe));Check(!ToolSetup.AdbComplete(adb));}
            finally {File.Move(adb+".hold",adb);}
        });
        test("tools: SHA256 mismatch blocks package",()=>Fixture(root=>{
            string file=Path.Combine(root,"test");File.WriteAllText(file,"abc");
            ToolSetup.VerifyHash(file,"ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad");
            Reject(()=>ToolSetup.VerifyHash(file,new string('0',64)));
        }));
        test("tools: zip traversal, alternate streams and duplicate entries rejected",()=>{
            foreach(string name in new[]{"../escape.exe","/absolute.exe","C:/escape.exe","tools/adb.exe:stream","tools/../adb.exe","tools./adb.exe"})
                Fixture(root=>{string zip=Archive(root,name);Reject(()=>ToolSetup.Extract(zip,Path.Combine(root,"out"),CancellationToken.None));});
            Fixture(root=>{string zip=Archive(root,"tools/adb.exe","tools/adb.exe");Reject(()=>ToolSetup.Extract(zip,Path.Combine(root,"out"),CancellationToken.None));});
        });
        test("tools: extraction cancellation and valid nested files",()=>Fixture(root=>{
            string zip=Archive(root,"tools/adb.exe");
            Reject(()=>ToolSetup.Extract(zip,Path.Combine(root,"cancel"),new CancellationToken(true)));
            ToolSetup.Extract(zip,Path.Combine(root,"out"),CancellationToken.None);
            Check(File.ReadAllText(Path.Combine(root,"out","tools","adb.exe"))=="fixture");
        }));
        test("ADB server: read-only matching protocol allowed",()=>Server("OKAY00040029",false));
        test("ADB server: incompatible or malformed protocol rejected without kill",()=>{
            Server("OKAY00040028",true);Server("FAIL0004oops",true);Server("OKAYffff0029",true);Server("OK",true);
        });
    }
    private static void Server(string response,bool reject)
    {
        var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
        int port=((IPEndPoint)listener.LocalEndpoint).Port;
        var task=Task.Run(()=>{
            using(var client=listener.AcceptTcpClient()) using(var stream=client.GetStream()) {
                stream.ReadTimeout=2000;var buffer=new byte[16];int n=0;
                while(n<16){int read=stream.Read(buffer,n,16-n);if(read==0)throw new IOException();n+=read;}
                Check(Encoding.ASCII.GetString(buffer)=="000chost:version");
                byte[] bytes=Encoding.ASCII.GetBytes(response);stream.Write(bytes,0,bytes.Length);
            }
        });
        try {if(reject)Reject(()=>AdbServerGuard.Check(port));else AdbServerGuard.Check(port);task.GetAwaiter().GetResult();}
        finally {listener.Stop();}
    }
    private static string Archive(string root,params string[] names)
    {
        string file=Path.Combine(root,"test.zip");
        using(var zip=ZipFile.Open(file,ZipArchiveMode.Create))foreach(string name in names)
            using(var writer=new StreamWriter(zip.CreateEntry(name).Open()))writer.Write("fixture");
        return file;
    }
    private static void Fixture(Action<string> action)
    {
        string root=Path.Combine(Path.GetTempPath(),"AndroidLive-setup-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        try {action(root);} finally {Directory.Delete(root,true);}
    }
    private static void Reject(Action action){bool rejected=false;try{action();}catch(Exception){rejected=true;}Check(rejected);}
    private static void Check(bool value){if(!value)throw new Exception("Tool setup assertion failed");}
}
