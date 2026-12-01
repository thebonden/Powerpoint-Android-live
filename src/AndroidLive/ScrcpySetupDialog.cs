using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AndroidLive.Core;

namespace AndroidLive
{
    internal sealed class ScrcpySetupDialog : Form
    {
        private const string InstallUrl = "https://github.com/Genymobile/scrcpy/blob/master/doc/windows.md";
        private readonly UserSettings settings;
        private readonly Label status;
        private readonly Button retry, install, browse;
        private readonly CancellationTokenSource cancellation = new CancellationTokenSource();
        private bool busy, disposed;
        internal ScrcpySetupDialog(UserSettings settings)
        {
            this.settings = settings;
            Text = "Klargør tabletforbindelsen"; ClientSize = new Size(610, 270);
            AutoScaleMode = AutoScaleMode.Dpi; FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen; MinimizeBox = false; MaximizeBox = false;
            status = new Label { Left=20, Top=20, Width=565, Height=140, Text="Søger efter scrcpy på din pc…" };
            install = new Button { Left=20, Top=170, Width=200, Height=36, Text="Installér scrcpy…", Enabled=false };
            retry = new Button { Left=235, Top=170, Width=165, Height=36, Text="Søg igen", Enabled=false };
            browse = new Button { Left=415, Top=170, Width=170, Height=36, Text="Vælg mappe…", Enabled=false };
            var cancel = new Button { Left=465, Top=225, Width=120, Text="Annuller", DialogResult=DialogResult.Cancel };
            Controls.AddRange(new Control[] {status,install,retry,browse,cancel}); CancelButton=cancel;
            install.Text = "Installér ADB og scrcpy…";
            install.Click += async (s,e) => await Install();
            var guide = new LinkLabel { Left=20, Top=230, Width=420, Text="Officiel installationsvejledning" };
            guide.LinkClicked += (s,e) => { try { Process.Start(new ProcessStartInfo(InstallUrl) { UseShellExecute=true }); } catch(Exception ex) { status.Text=ex.Message; } };
            Controls.Add(guide);
            var license = new LinkLabel { Left=20, Top=258, Width=430, Text="Læs Android SDK-licensen før download" };
            license.LinkClicked += (s,e) => { try { Process.Start(new ProcessStartInfo("https://developer.android.com/studio/terms") { UseShellExecute=true }); } catch(Exception ex) { status.Text=ex.Message; } };
            Controls.Add(license); ClientSize=new Size(610,290);
            retry.Click += async (s,e) => await Search();
            browse.Click += async (s,e) => {
                using (var picker = new OpenFileDialog { Filter="scrcpy|scrcpy.exe", CheckFileExists=true })
                    if(picker.ShowDialog(this)==DialogResult.OK) {
                        busy=true; retry.Enabled=install.Enabled=browse.Enabled=false;
                        try { await Accept(picker.FileName); }
                        finally { busy=false; if(!IsDisposed) retry.Enabled=install.Enabled=browse.Enabled=true; }
                    }
            };
            Shown += async (s,e) => await Search();
            FormClosing += (s,e) => cancellation.Cancel();
        }
        private async Task Search()
        {
            if(busy || cancellation.IsCancellationRequested) return;
            busy=true; retry.Enabled=install.Enabled=browse.Enabled=false; status.Text="Søger efter scrcpy på din pc…";
            var token=cancellation.Token;
            try {
                var excluded=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for(int attempt=0;attempt<32;attempt++) {
                    string found=await Task.Run(() => ScrcpyLocator.Find(settings.ScrcpyPath, PathFolders(), SearchRoots(), token,excluded),token);
                    if(IsDisposed || token.IsCancellationRequested) return;
                    if(found==null) break;
                    if(await Accept(found)) return;
                    excluded.Add(found);
                }
                status.Text="scrcpy skal installeres, før tabletten kan forbindes. Det er programmet, der viser tabletbilledet.\n\nKlik Installér ADB og scrcpy for en sikker installation i din brugermappe. Når installationen er færdig, klik Søg igen. En ufuldstændig pakke skal udpakkes igen.";
            } catch(OperationCanceledException) { }
            catch(Exception ex) { if(!IsDisposed && !token.IsCancellationRequested) status.Text="Søgningen kunne ikke gennemføres: "+ex.Message; }
            finally { busy=false; if(!IsDisposed && !token.IsCancellationRequested) retry.Enabled=install.Enabled=browse.Enabled=true; }
        }
        private async Task<bool> Accept(string path)
        {
            try {
                await ToolSetup.ValidateScrcpyAsync(path, cancellation.Token);
                string adb = await ToolSetup.FindAdbAsync(path, cancellation.Token);
                if(adb==null) { status.Text="scrcpy blev fundet, men kompatibel ADB mangler. Klik Installér ADB og scrcpy."; return false; }
                if(IsDisposed || cancellation.IsCancellationRequested) return false;
                settings.ScrcpyPath=path; settings.AdbPath=adb; ToolSetup.SelectAdb(path,adb);
                DialogResult=DialogResult.OK; Close(); return true;
            } catch(OperationCanceledException) { return false; }
            catch(Exception ex) { if(!IsDisposed) status.Text=ex.Message; return false; }
        }
        private async Task Install()
        {
            if(busy) return;
            string message="Hent Android Platform Tools "+ToolSetup.PlatformVersion+" fra Google og hele scrcpy "+ToolSetup.ScrcpyVersion+" fra Genymobile?\n\n"+
                "Filerne hentes via HTTPS og kontrolleres med SHA-256 før brug. Op til 400 MB download.\nMappe: "+ToolSetup.Root+
                "\n\nIngen administratorrettigheder, ændring af PATH eller ændring af WinTAK. Ved at fortsætte accepterer du Android SDK-licensen (developer.android.com/studio/terms). Du kan annullere undervejs. Virksomhedens IT-regler gælder stadig.";
            if(MessageBox.Show(this,message,"Tillad download og installation?",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            busy=true; retry.Enabled=install.Enabled=browse.Enabled=false;
            using(var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancellation.Token)) {
                timeout.CancelAfter(TimeSpan.FromMinutes(10));
                try {
                    status.Text="Henter og kontrollerer Android Platform Tools…";
                    string adb=await ToolSetup.InstallAsync(true,true,timeout.Token);
                    if(IsDisposed) return;
                    status.Text="Henter og kontrollerer hele scrcpy-pakken…";
                    string scrcpy=await ToolSetup.InstallAsync(false,true,timeout.Token);
                    if(IsDisposed || timeout.IsCancellationRequested) return;
                    settings.AdbPath=adb; settings.ScrcpyPath=scrcpy; ToolSetup.SelectAdb(scrcpy,adb);
                    DialogResult=DialogResult.OK; Close();
                } catch(OperationCanceledException) { if(!IsDisposed) status.Text="Installationen blev annulleret eller tog for lang tid. Prøv igen."; }
                catch(Exception ex) { if(!IsDisposed) status.Text="Installationen mislykkedes: "+ex.Message+"\nPrøv igen, vælg en eksisterende pakke eller brug den officielle vejledning/IT."; }
                finally { busy=false; if(!IsDisposed) retry.Enabled=install.Enabled=browse.Enabled=true; }
            }
        }
        private static IEnumerable<string> PathFolders()
        {
            foreach(var target in new[] {EnvironmentVariableTarget.User,EnvironmentVariableTarget.Machine,EnvironmentVariableTarget.Process})
                foreach(string entry in (Environment.GetEnvironmentVariable("PATH",target) ?? "").Split(';')) yield return entry;
        }
        private static IEnumerable<string> SearchRoots()
        {
            string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string profile=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            yield return ToolSetup.Root;
            yield return Path.Combine(local,"Microsoft","WinGet","Packages");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"WinGet","Packages");
            yield return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            yield return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            yield return Path.Combine(local,"Programs");
            yield return Path.Combine(profile,"Downloads");
            yield return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            yield return Path.Combine(profile,"scoop","apps","scrcpy");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"chocolatey","lib","scrcpy","tools");
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing && !disposed) { disposed=true; cancellation.Cancel(); cancellation.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
