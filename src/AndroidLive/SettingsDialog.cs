using System;
using System.Drawing;
using System.Windows.Forms;
using AndroidLive.Core;

namespace AndroidLive
{
    internal sealed class SettingsDialog : Form
    {
        internal SettingsDialog(UserSettings settings)
        {
            Text="Android Live · Indstillinger";ClientSize=new Size(600,290);
            AutoScaleMode=AutoScaleMode.Dpi;FormBorderStyle=FormBorderStyle.FixedDialog;
            StartPosition=FormStartPosition.CenterScreen;MinimizeBox=false;MaximizeBox=false;
            var path=new TextBox{Left=16,Top=40,Width=470,Text=settings.ScrcpyPath};
            string selectedAdb=settings.AdbPath;
            var name=new TextBox{Left=16,Top=115,Width=470,Text=settings.Selected?.Name??"",Enabled=settings.Selected!=null,MaxLength=60};
            var browse=new Button{Left=495,Top=38,Width=90,Text="Vælg…"};
            browse.Click+=(s,e)=>{using(var picker=new OpenFileDialog{Filter="scrcpy executable|scrcpy.exe",CheckFileExists=true})
                if(picker.ShowDialog(this)==DialogResult.OK)path.Text=picker.FileName;};
            var find=new Button{Left=16,Top=245,Width=180,Text="Find automatisk"};
            find.Click+=(s,e)=>{var candidate=new UserSettings{ScrcpyPath=path.Text};
                using(var dialog=new ScrcpySetupDialog(candidate))if(dialog.ShowDialog(this)==DialogResult.OK){path.Text=candidate.ScrcpyPath;selectedAdb=candidate.AdbPath;}};
            var save=new Button{Left=395,Top=245,Width=90,Text="Gem"};
            save.Click+=async (s,e)=>{
                string selectedPath=path.Text.Trim();
                save.Enabled=find.Enabled=browse.Enabled=path.Enabled=false;
                try {
                    await ToolSetup.ValidateScrcpyAsync(selectedPath,System.Threading.CancellationToken.None);
                    if(IsDisposed)return;
                    selectedAdb=await ToolSetup.FindAdbAsync(selectedPath,System.Threading.CancellationToken.None);
                    if(selectedAdb==null)throw new InvalidOperationException("Kompatibel ADB mangler. Klik Find automatisk og installér værktøjerne.");
                    if(IsDisposed)return;
                    if(settings.Selected!=null && string.IsNullOrWhiteSpace(name.Text))throw new InvalidOperationException("Giv tabletten et navn.");
                    settings.ScrcpyPath=selectedPath;
                    settings.AdbPath=selectedAdb; ToolSetup.SelectAdb(settings.ScrcpyPath,selectedAdb);
                    if(settings.Selected!=null)settings.Selected.Name=name.Text.Trim();
                    settings.Save();DialogResult=DialogResult.OK;Close();
                } catch(Exception ex){if(!IsDisposed)MessageBox.Show(this,ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
                finally {if(!IsDisposed)save.Enabled=find.Enabled=browse.Enabled=path.Enabled=true;}
            };
            var cancel=new Button{Left=495,Top=245,Width=90,Text="Annuller",DialogResult=DialogResult.Cancel};
            Controls.AddRange(new Control[]{
                new Label{Left=16,Top=16,Width=560,Text="Placering af scrcpy.exe (hele pakken skal være udpakket)"},path,browse,
                new Label{Left=16,Top=90,Width=560,Text="Navn på den valgte tablet"},name,
                new Label{Left=16,Top=155,Width=565,Height=75,Text="Lyd, fingertryk og orientering vælges i Android Live-fanen pr. tablet.\nForbind hver tablet, og indsæt dens ramme på de ønskede slides.\nFlere tablets kan vises på samme slide. Ingen OBS Studio er nødvendig."},
                find,save,cancel
            });
            AcceptButton=save;CancelButton=cancel;
        }
    }
}
