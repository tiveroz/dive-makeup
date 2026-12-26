using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Microsoft.Win32;

public class Watch : Form {
    class Folder {
        public string Path;
        public Dictionary<string,string> Files;
        public DateTime Last;
        public bool Quiet, Failed, Busy;
        public override string ToString(){return Path;}
    }
    readonly List<Folder> folders = new List<Folder>();
    readonly ListBox paths = new ListBox(), log = new ListBox();
    readonly Label status = new Label();
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Timer timer = new Timer();
    readonly NumericUpDown minutes = new NumericUpDown();
    readonly TextBox reminder = new TextBox();
    readonly DateTimePicker due = new DateTimePicker();
    readonly List<Tuple<DateTime,string>> tasks = new List<Tuple<DateTime,string>>();
    bool closed;

    static Dictionary<string,string> Snapshot(string path){
        var files = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(var f in new DirectoryInfo(path).EnumerateFiles()){
            if(files.Count>=25000) throw new IOException("Folder limit exceeded");
            if((f.Attributes & FileAttributes.ReparsePoint)!=0) continue;
            files[f.Name]=f.Length+"-"+f.LastWriteTimeUtc.Ticks;
        }
        return files;
    }
    static string Compare(Folder f,Dictionary<string,string> next,DateTime now,int quiet){
        var old=f.Files;
        f.Files=next;
        if(old==null){f.Last=now; f.Quiet=false; return null;}
        var changed=next.Keys.Where(k=>!old.ContainsKey(k)||old[k]!=next[k]).ToArray();
        int removed=old.Keys.Count(k=>!next.ContainsKey(k));
        if(changed.Length+removed>0){
            f.Last=now; f.Quiet=false;
            return changed.Length+" new or updated, "+removed+" removed. "+String.Join(", ",changed.Take(3));
        }
        if(quiet>0&&!f.Quiet&&(now-f.Last).TotalMinutes>=quiet){
            f.Quiet=true; return "No visible changes for "+quiet+" minutes. Check progress.";
        }
        return null;
    }
    static string Report(string input){
        var doc=(Dictionary<string,object>)new JavaScriptSerializer().DeserializeObject(input);
        if(!(doc["all_ok"] is bool)||!(doc["checks"] is object[])) throw new FormatException();
        var checks=(object[])doc["checks"];
        if(checks.Length==0) throw new FormatException();
        var failed=new List<string>();
        foreach(var item in checks){
            var c=(Dictionary<string,object>)item;
            if(!(bool)c["ok"])failed.Add((string)c["id"]);
        }
        if((bool)doc["all_ok"]!=(failed.Count==0))throw new FormatException();
        return "Dive report: "+checks.Length+" checks. "+(failed.Count==0?"All passed.":"Review "+String.Join(", ",failed));
    }
    static void Test(){
        var now=DateTime.UtcNow;var f=new Folder();
        var a=new Dictionary<string,string>{{"a","1"}};
        var b=new Dictionary<string,string>{{"a","2"},{"b","3"}};
        if(Compare(f,a,now,1)!=null||Compare(f,a,now.AddMinutes(1),1)==null||
           Compare(f,a,now.AddMinutes(2),1)!=null||!Compare(f,b,now,1).StartsWith("2 ")||
           f.Quiet||!Compare(f,a,now,1).Contains("1 removed")||
           Compare(f,a,now.AddDays(1),0)!=null)throw new Exception();
        if(!Report(@"{""all_ok"":false,""checks"":[{""id"":""sample"",""ok"":false}]}").Contains("sample"))throw new Exception();
        if(!Snapshot(AppDomain.CurrentDomain.BaseDirectory).ContainsKey("Watch.cs"))throw new Exception();
    }
    [STAThread] public static int Main(string[] args){
        if(args.Length==1&&args[0]=="--test"){try{Test();return 0;}catch(Exception e){MessageBox.Show(e.Message);return 1;}}
        Application.EnableVisualStyles();
        using(var w=new Watch()) Application.Run(w);
        return 0;
    }
    void Note(string message,bool alert){
        if(closed)return;
        log.Items.Insert(0,DateTime.Now.ToString("HH:mm:ss")+"   "+message);
        if(log.Items.Count>100)log.Items.RemoveAt(100);
        if(alert)tray.ShowBalloonTip(5000,"Watch","New activity. Open Watch for details.",ToolTipIcon.Info);
    }
    void Scan(Folder f){
        if(f.Busy||closed)return;
        f.Busy=true;
        var worker=new System.ComponentModel.BackgroundWorker();
        worker.DoWork+=(s,e)=>{e.Result=Snapshot(f.Path);};
        worker.RunWorkerCompleted+=(s,e)=>{
            worker.Dispose();f.Busy=false;
            if(closed||!folders.Contains(f))return;
            if(e.Error!=null){
                if(!f.Failed)Note(f.Path+" unavailable or above 25,000 files. Retrying.",true);
                f.Failed=true;f.Files=null;return;
            }
            if(f.Files==null)Note("Baseline: "+f.Path,false);
            f.Failed=false;
            string msg=Compare(f,(Dictionary<string,string>)e.Result,DateTime.UtcNow,(int)minutes.Value);
            if(msg!=null)Note(System.IO.Path.GetFileName(f.Path)+" / "+msg,true);
            status.Text="Checked "+DateTime.Now.ToString("HH:mm:ss")+"   |   "+f.Files.Count+" files in "+f.Path;
        };
        worker.RunWorkerAsync();
    }
    void Add(string path){
        if(String.IsNullOrWhiteSpace(path)||!Directory.Exists(path)){Note("Folder unavailable. Use Add folder.",false);return;}
        if(folders.Any(f=>String.Equals(f.Path,path,StringComparison.OrdinalIgnoreCase)))return;
        var item=new Folder{Path=path};folders.Add(item);paths.Items.Add(item);paths.SelectedItem=item;Scan(item);
    }
    void ShowWindow(){Show();WindowState=FormWindowState.Normal;Activate();}
    Button Btn(string text,Action action){
        var b=new Button{Text=text,AutoSize=true,Height=34,BackColor=Color.FromArgb(17,94,86),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
        b.Click+=(s,e)=>action();return b;
    }
    FlowLayoutPanel Row(params Control[] controls){
        var r=new FlowLayoutPanel{AutoSize=true,WrapContents=false};r.Controls.AddRange(controls);return r;
    }
    Watch(){
        Text="Watch | Local assistant";Icon=SystemIcons.Application;
        Font=new Font("Segoe UI",10);BackColor=Color.WhiteSmoke;AutoScaleMode=AutoScaleMode.Font;
        ClientSize=new Size(780,570);StartPosition=FormStartPosition.CenterScreen;
        var body=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(16),FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};
        Controls.Add(body);
        body.Controls.Add(new Label{Text="Watch   /   Local assistant",Font=new Font(Font,FontStyle.Bold),AutoSize=true});
        body.Controls.Add(new Label{Text="Select a folder to begin. Top level only, checked every 15 seconds. Close to stop.",AutoSize=true});
        body.Controls.Add(Row(Btn("Downloads",()=>{
            string path=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders","{374DE290-123F-4565-9164-39C4925E467B}",null) as string;
            Add(String.IsNullOrEmpty(path)?System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads"):Environment.ExpandEnvironmentVariables(path));
        }),Btn("Add folder",()=>{using(var d=new FolderBrowserDialog{ShowNewFolderButton=false})if(d.ShowDialog()==DialogResult.OK)Add(d.SelectedPath);}),
        Btn("Remove watch",()=>{var f=paths.SelectedItem as Folder;if(f!=null){folders.Remove(f);paths.Items.Remove(f);status.Text="Watch removed. No files changed.";}}),
        Btn("Test alert",()=>Note("Test alert",true))));
        paths.Size=new Size(710,78);paths.HorizontalScrollbar=true;body.Controls.Add(paths);
        minutes.Maximum=1440;minutes.Width=75;
        body.Controls.Add(Row(new Label{Text="Quiet alert for all folders, minutes (0 = off)",AutoSize=true},minutes));
        status.Size=new Size(710,28);status.AutoEllipsis=true;body.Controls.Add(status);
        reminder.Width=220;due.Format=DateTimePickerFormat.Custom;due.CustomFormat="dd MMM yyyy HH:mm";due.Value=DateTime.Now.AddMinutes(15);
        body.Controls.Add(Row(reminder,due,Btn("Set reminder",()=>{
            if(reminder.Text.Trim()==""||due.Value<=DateTime.Now){Note("Enter a reminder and future time.",false);return;}
            tasks.Add(Tuple.Create(due.Value,reminder.Text));Note("Scheduled "+due.Value.ToString("g")+" / "+reminder.Text,false);reminder.Clear();
        }),Btn("Clear reminders",()=>{tasks.Clear();Note("Reminders cleared.",false);})));
        log.Size=new Size(710,174);log.HorizontalScrollbar=true;body.Controls.Add(log);
        body.Controls.Add(Row(Btn("Read Dive report",()=>{
            using(var d=new OpenFileDialog{Filter="Dive doctor report|*.json"}){
                if(d.ShowDialog()!=DialogResult.OK)return;
                try{if(new FileInfo(d.FileName).Length>1000000)throw new FormatException();Note(Report(File.ReadAllText(d.FileName)),false);}
                catch{Note("Cannot read this Dive doctor JSON report.",false);}
            }
        }),Btn("Hide to tray",Hide),Btn("Stop and exit",Close)));
        tray.Icon=SystemIcons.Information;tray.Text="Watch - double-click to open";
        tray.DoubleClick+=(s,e)=>ShowWindow();
        tray.ContextMenuStrip=new ContextMenuStrip();
        tray.ContextMenuStrip.Items.Add("Open Watch",null,(s,e)=>ShowWindow());
        tray.ContextMenuStrip.Items.Add("Stop and exit",null,(s,e)=>Close());tray.Visible=true;
        timer.Interval=15000;timer.Tick+=(s,e)=>{
            foreach(var f in folders)Scan(f);
            foreach(var t in tasks.Where(x=>x.Item1<=DateTime.Now).ToArray()){tasks.Remove(t);Note(t.Item2,true);}
        };timer.Start();
        FormClosed+=(s,e)=>{closed=true;timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();};
    }
}
