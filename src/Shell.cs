using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;
partial class Yaya {
 static bool ending;static bool quiet,paused,physics=true,gaze=true,autoHide=true;
 static NotifyIcon tray;
 static Form options;
 static string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YayaPet");
 static string file=Path.Combine(folder,"life-v2.txt");
 static string error="";
 static long nextCheck,flush,decay;
 static List<Form> hidden=new List<Form>();
 static void Pause(bool hide){
  if(hide==paused)return;paused=hide;
  if(hide){
   if(bubble!=null)bubble.Hide();
   foreach(var p in pets)if(p.Visible){hidden.Add(p);p.Hide();}
   foreach(var f in furniture)if(f.Visible){hidden.Add(f);f.Hide();}
  }else{foreach(var f in hidden)if(!f.IsDisposed)f.Show();hidden.Clear();}
 }
 protected override bool ShowWithoutActivation{get{return true;}}
 static void Housekeeping(){
  if(Time<nextCheck)return;nextCheck=Time+500;
  Pause(autoHide&&Full());
  if(Time>=flush){flush=Time+20000;Save();}
  if(Time>decay){
   decay=Time+35000;
   foreach(var p in pets)if(p.mood>55)p.mood--;
  }
 }
 static void Save(){
  try{
   Directory.CreateDirectory(folder);
   var data=new List<string>();
   data.Add(string.Join(",",quiet,physics,gaze,social,speech,autoHide));
   foreach(var p in pets)data.Add(string.Join(",",p.Left,p.Top,p.scale,p.mood,p.love,p.roam,p.TopMost,p.Visible||hidden.Contains(p),furniture.IndexOf(p.chair)));
   foreach(var f in furniture)data.Add(string.Join(",",f.kind,f.Left,f.Top));
   File.WriteAllLines(file+".tmp",data.ToArray());
   if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);
   error="";
  }catch(Exception e){error=e.Message;}
 }
 static void LoadState(){
  if(!File.Exists(file))return;
  try{
   var data=File.ReadAllLines(file);var v=data[0].Split(',');
   quiet=bool.Parse(v[0]);physics=bool.Parse(v[1]);gaze=bool.Parse(v[2]);social=bool.Parse(v[3]);speech=bool.Parse(v[4]);autoHide=bool.Parse(v[5]);
   for(int i=0;i<3;i++){
    var p=pets[i];var a=data[i+1].Split(',');
    p.scale=Clamp(int.Parse(a[2]),4,10);p.ClientSize=new Size(24*p.scale,24*p.scale);
    p.Location=new Point(int.Parse(a[0]),int.Parse(a[1]));p.Fit();
    p.mood=Clamp(int.Parse(a[3]),0,100);p.love=Clamp(int.Parse(a[4]),0,9999);
    p.roam=bool.Parse(a[5]);p.TopMost=bool.Parse(a[6]);if(!bool.Parse(a[7]))p.Hide();
   }

   for(int i=4;i<data.Length&&i<54;i++){
    var a=data[i].Split(',');new Furniture(Clamp(int.Parse(a[0]),0,2),new Point(int.Parse(a[1]),int.Parse(a[2])));
   }
   for(int i=0;i<3;i++){
    var a=data[i+1].Split(',');int k;
    if(a.Length>8&&int.TryParse(a[8],out k)&&k>=0&&k<furniture.Count)pets[i].Sit(furniture[k],false);
   }
  }catch(Exception e){error=e.Message;try{File.Copy(file,file+".invalid",true);}catch{}}
 }
 static void Silence(bool b){
  quiet=b;StopPair();foreach(var p in pets)if(p.mode==1)p.Play(0);Save();
 }
 static void Boot(){
  LoadState();flush=Time+20000;
  tray=new NotifyIcon();tray.Text="星屑邮局 · 双击打开设置";
  using(var ico=new Bitmap(32,32)){
   using(var g=Graphics.FromImage(ico)){g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;g.DrawImage(pets[1].sheet,new Rectangle(0,0,32,32),new Rectangle(0,0,24,24),GraphicsUnit.Pixel);}
   var h=ico.GetHicon();tray.Icon=(Icon)Icon.FromHandle(h).Clone();DestroyIcon(h);
  }
  var menu=tray.ContextMenuStrip=new ContextMenuStrip();
  menu.Items.Add("星屑邮局 · 设置",null,delegate{Settings();});
  var q=new ToolStripMenuItem("安静模式");menu.Items.Add(q);q.Click+=delegate{Silence(!quiet);};
  menu.Opening+=delegate{q.Checked=quiet;};
  TrayFriends(menu);
  menu.Items.Add("召回三位伙伴",null,delegate{
   Pause(false);StopPair();var r=Screen.FromPoint(Cursor.Position).WorkingArea;int x=r.Right-15;
   foreach(var p in pets){p.Release();p.Show();p.Touch();p.Play(0);x-=p.Width+10;p.Location=new Point(x,r.Bottom-p.Height);p.Fit();}
  });
  menu.Items.Add("保存并退出",null,delegate{Save();Application.ExitThread();});
  tray.DoubleClick+=delegate{Settings();};tray.Visible=true;
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr h);
 static void Shutdown(){if(tray!=null){tray.Visible=false;tray.Dispose();}}
 static void Settings(){
  if(options!=null&&!options.IsDisposed){options.Activate();return;}
  var f=options=new Form{Text="星屑邮局   /   桌宠设置",ClientSize=new Size(420,502),TopMost=true,StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,BackColor=Color.FromArgb(251,247,255),Font=new Font("Microsoft YaHei UI",10)};
  var title=new Label{Text="星屑邮局    ✦    伙伴日记",Bounds=new Rectangle(22,16,370,32),ForeColor=Color.Indigo,Font=new Font(f.Font.FontFamily,14,FontStyle.Bold)};
  f.Controls.Add(title);
  var info=new Label{Bounds=new Rectangle(24,56,385,82)};f.Controls.Add(info);
  var timer=new Timer{Interval=500};timer.Tick+=delegate{info.Text=string.Join(Environment.NewLine,Array.ConvertAll(pets,p=>p.Status()));};timer.Start();
  f.FormClosed+=delegate{timer.Dispose();Save();};
  int row=142;
  Action<string,bool,Action<bool>> add=(name,value,change)=>{
   var check=new CheckBox{Text=name,Checked=value,Bounds=new Rectangle(26,row,373,30)};
   check.CheckedChanged+=delegate{change(check.Checked);Save();};f.Controls.Add(check);row+=35;
  };
  add("安静模式 · 暂停闲逛、自动社交和气泡",quiet,Silence);
  add("全屏应用时隐藏桌宠与家具",autoHide,b=>autoHide=b);
  add("重力、抛落和窗口边缘吸附",physics,b=>physics=b);
  add("视线跟随鼠标",gaze,b=>gaze=b);
  add("自动追逐、贴贴与聊天",social,b=>social=b);
  add("显示对话气泡",speech,b=>{speech=b;if(!b&&bubble!=null)bubble.Hide();});
  f.Controls.Add(new Label{Text="右键角色放家具，右键家具邀请伙伴。\n长按头顶摸摸，拖到窗口侧边攀爬。",Bounds=new Rectangle(25,360,385,54)});
  var save=new Button{Text="立即存档",Bounds=new Rectangle(25,421,145,36)};
  var open=new Button{Text="打开存档目录",Bounds=new Rectangle(185,421,180,36)};
  var msg=new Label{Bounds=new Rectangle(25,465,385,32),Text=error};
  save.Click+=delegate{Save();msg.Text=error==""?"已保存  "+DateTime.Now.ToString("HH:mm:ss"):error;};
  open.Click+=delegate{Save();if(Directory.Exists(folder))System.Diagnostics.Process.Start(folder);};
  f.Controls.AddRange(new Control[]{save,open,msg});f.Show();
 }
}
