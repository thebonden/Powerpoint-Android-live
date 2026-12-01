using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AndroidLive.Core
{
    internal static class AdbServerGuard
    {
        // Tests substitute a private mock listener; production always uses the shared port.
        internal static int ServerPort = 5037;
        // Query the wire protocol directly: invoking adb to inspect the server could kill it.
        internal static void Check(int port = 0)
        {
            if(port==0) port=ServerPort;
            using (var client = new TcpClient()) {
                try {
                    var connect = client.ConnectAsync(IPAddress.Loopback, port);
                    if (!connect.Wait(3000)) throw new IOException("ADB-serveren svarer ikke. Ingen server er ændret.");
                } catch (AggregateException ex) when (ex.InnerException is SocketException && ((SocketException)ex.InnerException).SocketErrorCode == SocketError.ConnectionRefused) { return; }
                using (var stream = client.GetStream()) {
                    stream.ReadTimeout = 1000; stream.WriteTimeout = 1000;
                    byte[] query = Encoding.ASCII.GetBytes("000chost:version");
                    stream.Write(query, 0, query.Length);
                    if (Read(stream, 4) != "OKAY" || Read(stream, 4) != "0004" || Read(stream, 4) != "0029")
                        throw new IOException("Den delte ADB-server har en ukendt eller inkompatibel version. Android Live har ikke stoppet den. Afslut andre Android-programmer efter eget valg, eller kontakt IT. WinTAK ændres ikke.");
                }
            }
        }
        private static string Read(Stream stream, int length)
        {
            var bytes = new byte[length]; int offset = 0;
            while (offset < length) { int n = stream.Read(bytes, offset, length - offset); if (n == 0) throw new IOException("ADB-serveren lukkede forbindelsen. Forsøget blev stoppet uden ændringer."); offset += n; }
            return Encoding.ASCII.GetString(bytes);
        }
        internal static async Task ValidateClientAsync(string adb, CancellationToken token)
        {
            if (!ToolSetup.AdbComplete(adb)) throw new IOException("Vælg en komplet ADB-installation under Indstillinger.");
            var result = await LocalCommand.RunAsync(adb, "version", token, TimeSpan.FromSeconds(4)).ConfigureAwait(false);
            if (result.ExitCode != 0 || !ToolSetup.AdbVersion(result.Output)) throw new IOException("ADB-versionen understøttes ikke. Åbn klargøring under Indstillinger.");
            await Task.Run(() => Check(), token).ConfigureAwait(false);
        }
    }
}
