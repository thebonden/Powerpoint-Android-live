using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AndroidLive.Core
{
    internal static class ToolSetup
    {
        internal static HttpClientHandler DownloadHandler() => new HttpClientHandler {
            AllowAutoRedirect=false,
            // Office can host the add-in with legacy framework TLS defaults. Scope TLS to this client.
            SslProtocols=System.Security.Authentication.SslProtocols.Tls12
        };
        internal static string DownloadError(Exception error)
        {
            var detail=error;
            while(detail.InnerException!=null)detail=detail.InnerException;
            return "HTTPS-download mislykkedes. Kontrollér internet, Windows-dato, proxy og firewall. " +
                "Certifikatkontrollen er ikke slået fra. Detalje: "+detail.Message;
        }
        private static readonly Dictionary<string, string> selected = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        internal static void SelectAdb(string scrcpy, string adb) { if (!string.IsNullOrEmpty(scrcpy)) lock (selected) selected[scrcpy] = adb; }
        internal static string ResolveAdb(string scrcpy)
        {
            lock (selected) { if (scrcpy != null && selected.TryGetValue(scrcpy, out var adb) && AdbComplete(adb)) return adb; }
            string bundled = Path.Combine(Path.GetDirectoryName(scrcpy), "adb.exe");
            if (!AdbComplete(bundled)) throw new IOException("ADB mangler eller er ufuldstændig. Åbn Indstillinger → Find værktøjer.");
            return bundled;
        }
        internal static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AndroidLive", "Tools");
        internal const string ScrcpyVersion = "5.0.1";
        internal const string PlatformVersion = "37.0.3";
        internal static bool Protected(string path) => (path ?? "").IndexOf("wintak", StringComparison.OrdinalIgnoreCase) >= 0;
        internal static bool SafeLocal(string path)
        {
            try {
                if (Protected(path) || string.IsNullOrWhiteSpace(path) || !Path.IsPathRooted(path)) return false;
                string root = Path.GetPathRoot(path);
                if (root.Length != 3 || root[1] != ':' || new DriveInfo(root).DriveType != DriveType.Fixed) return false;
                for (string p = Path.GetFullPath(path); p != null; p = Path.GetDirectoryName(p))
                    if ((File.Exists(p) || Directory.Exists(p)) && (File.GetAttributes(p) & FileAttributes.ReparsePoint) != 0) return false;
                return true;
            } catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException || ex is NotSupportedException) { return false; }
        }
        internal static bool AdbComplete(string path) => SafeLocal(path) && File.Exists(path) &&
            File.Exists(Path.Combine(Path.GetDirectoryName(path), "AdbWinApi.dll")) &&
            File.Exists(Path.Combine(Path.GetDirectoryName(path), "AdbWinUsbApi.dll"));
        internal static IEnumerable<string> AdbCandidates(string scrcpy)
        {
            yield return Path.Combine(Root, "platform-tools-" + PlatformVersion, "platform-tools", "adb.exe");
            foreach (string folder in ManagedAdbFolders()) yield return Path.Combine(folder, "platform-tools", "adb.exe");
            if (!string.IsNullOrEmpty(scrcpy)) yield return Path.Combine(Path.GetDirectoryName(scrcpy), "adb.exe");
            foreach (string key in new[] { "ANDROID_SDK_ROOT", "ANDROID_HOME" }) {
                string sdk = Environment.GetEnvironmentVariable(key);
                if (SafeLocal(sdk)) yield return Path.Combine(sdk, "platform-tools", "adb.exe");
            }
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Android", "Sdk", "platform-tools", "adb.exe");
            foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
                if (SafeLocal(folder.Trim().Trim('"'))) yield return Path.Combine(folder.Trim().Trim('"'), "adb.exe");
        }
        private static string[] ManagedAdbFolders()
        {
            try { return SafeLocal(Root) && Directory.Exists(Root) ? Directory.EnumerateDirectories(Root, "platform-tools-*").Take(64).ToArray() : new string[0]; }
            catch(IOException) { return new string[0]; }
            catch(UnauthorizedAccessException) { return new string[0]; }
        }
        internal static bool AdbVersion(string output)
        {
            var m = Regex.Match(output ?? "", @"(?m)^Version (\d+)\.(\d+)\.(\d+)");
            return Regex.IsMatch(output ?? "", @"(?m)^Android Debug Bridge version 1\.0\.41\r?$") && m.Success &&
                new Version(m.Groups[1].Value + "." + m.Groups[2].Value + "." + m.Groups[3].Value) >= new Version(30, 0, 0);
        }
        internal static bool ScrcpyVersionSupported(string output)
        {
            var m = Regex.Match(output ?? "", @"^scrcpy (\d+)\.(\d+)(?:\.(\d+))?\b");
            if (!m.Success) return false;
            var v = new Version(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), m.Groups[3].Success ? int.Parse(m.Groups[3].Value) : 0);
            return v >= new Version(4, 1, 0) && v < new Version(6, 0, 0);
        }
        internal static async Task<string> FindAdbAsync(string scrcpy, CancellationToken token)
        {
            foreach (string candidate in AdbCandidates(scrcpy).Distinct(StringComparer.OrdinalIgnoreCase)) {
                token.ThrowIfCancellationRequested();
                if (!AdbComplete(candidate)) continue;
                try {
                    var result = await LocalCommand.RunAsync(candidate, "version", token, TimeSpan.FromSeconds(4)).ConfigureAwait(false);
                    if (result.ExitCode == 0 && AdbVersion(result.Output)) return Path.GetFullPath(candidate);
                } catch (Exception ex) when (ex is IOException || ex is System.ComponentModel.Win32Exception || ex is TimeoutException) { }
            }
            return null;
        }
        internal static async Task ValidateScrcpyAsync(string path, CancellationToken token)
        {
            if (!ScrcpyLocator.IsComplete(path)) throw new IOException("scrcpy-pakken er ufuldstændig. Vælg eller installér hele Windows-pakken.");
            var result = await LocalCommand.RunAsync(path, "--version", token, TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            if (result.ExitCode != 0 || !ScrcpyVersionSupported(result.Output))
                throw new IOException("Denne scrcpy-version understøttes ikke. Brug scrcpy 4.1–5.x eller installér den kontrollerede pakke.");
        }
        internal static bool AllowedDownload(Uri uri) => uri.Scheme == "https" && uri.IsDefaultPort && string.IsNullOrEmpty(uri.UserInfo) &&
            (uri.Host == "dl.google.com" || uri.Host == "github.com" || uri.Host == "release-assets.githubusercontent.com");
        internal static void VerifyHash(string file, string expected)
        {
            using (var stream = File.OpenRead(file)) using (var hash = SHA256.Create())
                if (!string.Equals(BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", ""), expected, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Kontrolsummen stemmer ikke. Downloaden er afvist; prøv igen eller kontakt IT.");
        }
        internal static void Extract(string archive, string destination, CancellationToken token)
        {
            string prefix = Path.GetFullPath(destination) + Path.DirectorySeparatorChar;
            long total = 0;
            using (var zip = ZipFile.OpenRead(archive)) {
                if (zip.Entries.Count > 4096) throw new IOException("Pakken indeholder for mange filer.");
                foreach (var entry in zip.Entries) {
                    token.ThrowIfCancellationRequested();
                    string name = entry.FullName.Replace('/', '\\');
                    if (name.Contains(":") || name.Split('\\').Any(s => s == ".." || s.EndsWith(".") || s.EndsWith(" ")) ||
                        ((entry.ExternalAttributes >> 16) & 0xF000) == 0xA000) throw new IOException("Usikker sti i pakken.");
                    string target = Path.GetFullPath(Path.Combine(destination, name));
                    if (!target.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !SafeLocal(target)) throw new IOException("Usikker sti i pakken.");
                    total += entry.Length;
                    if (total > 600L * 1024 * 1024) throw new IOException("Pakken er for stor.");
                    if (string.IsNullOrEmpty(entry.Name)) { Directory.CreateDirectory(target); continue; }
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    using (var input = entry.Open()) using (var output = new FileStream(target, FileMode.CreateNew)) {
                        byte[] buffer = new byte[81920]; int count;
                        while ((count = input.Read(buffer, 0, buffer.Length)) > 0) { token.ThrowIfCancellationRequested(); output.Write(buffer, 0, count); }
                    }
                }
            }
        }
        internal static async Task DownloadAsync(string url,string archive,CancellationToken token)
        {
                using (var handler = DownloadHandler())
                using (var client = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(5) }) {
                    Uri uri = new Uri(url);
                    for (int redirects = 0; ; redirects++) {
                        if (redirects > 5 || !AllowedDownload(uri)) throw new IOException("Downloadadressen blev afvist.");
                        using (var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false)) {
                            if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400) {
                                if (response.Headers.Location == null) throw new IOException("Downloadadressen mangler.");
                                uri = new Uri(uri, response.Headers.Location); continue;
                            }
                            response.EnsureSuccessStatusCode();
                            using (var input = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                            using (var output = File.Create(archive)) {
                                byte[] buffer = new byte[81920]; int count; long size = 0;
                                while ((count = await input.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false)) > 0) {
                                    size += count; if (size > 200L * 1024 * 1024) throw new IOException("Downloaden er for stor.");
                                    await output.WriteAsync(buffer, 0, count, token).ConfigureAwait(false);
                                }
                            }
                            break;
                        }
                    }
                }
        }
        // Consent is supplied only by the explicit confirmation in the setup dialog.
        internal static async Task<string> InstallAsync(bool platformTools, bool consent, CancellationToken token)
        {
            if (!consent) throw new InvalidOperationException("Download kræver dit samtykke.");
            string arch = Environment.Is64BitOperatingSystem ? "64" : "32";
            if ((Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432") ?? Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE") ?? "").IndexOf("ARM", StringComparison.OrdinalIgnoreCase) >= 0)
                throw new IOException("På ARM-pc: følg den officielle scrcpy-vejledning og vælg en kompatibel pakke manuelt.");
            string folder = platformTools ? "platform-tools-" + PlatformVersion : "scrcpy-win" + arch + "-v" + ScrcpyVersion;
            string url = platformTools ? "https://dl.google.com/android/repository/platform-tools_r37.0.3-win.zip" :
                "https://github.com/Genymobile/scrcpy/releases/download/v5.0.1/" + folder + ".zip";
            string hash = platformTools ? "89d108360a3bf2924d3bea837239edaccc22fd6ff5befd3787c4348a9fe4f09d" :
                arch == "64" ? "b12a2c4ee8be317422451fc7dcf8ee20a71b5ea7ef9ad73ddd825a25316227a5" : "0cb65ebf1bce892fa4d1502d699af0c7a1a7f24d7febcb9ef72894e3f23fc2ad";
            if (!SafeLocal(Root)) throw new IOException("Installationsmappen er ikke en sikker lokal mappe.");
            Directory.CreateDirectory(Root);
            string staging = Path.Combine(Root, ".download-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(staging);
            try {
                string archive = Path.Combine(staging, "package.zip"), unpack = Path.Combine(staging, "unpack");
                await DownloadAsync(url,archive,token).ConfigureAwait(false);
                VerifyHash(archive, hash); Extract(archive, unpack, token);
                string relative = Path.Combine(platformTools ? "platform-tools" : folder, platformTools ? "adb.exe" : "scrcpy.exe");
                string executable = Path.Combine(unpack, relative);
                if (platformTools) {
                    if (!AdbComplete(executable)) throw new IOException("ADB-pakken er ufuldstændig.");
                    var version = await LocalCommand.RunAsync(executable, "version", token, TimeSpan.FromSeconds(5)).ConfigureAwait(false);
                    if (version.ExitCode != 0 || !AdbVersion(version.Output)) throw new IOException("ADB-versionen understøttes ikke.");
                } else await ValidateScrcpyAsync(executable, token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                // Unique destination: never overwrite existing tools, even during concurrent setup.
                string final = Path.Combine(Root, folder + "-" + Guid.NewGuid().ToString("N"));
                Directory.Move(unpack, final);
                return Path.Combine(final, relative);
            } catch(HttpRequestException ex) { throw new IOException(DownloadError(ex),ex); }
            finally { if (Directory.Exists(staging)) Directory.Delete(staging, true); }
        }
    }
}
