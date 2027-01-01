using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using System.Diagnostics;
partial class Yaya:Form {
 Bitmap sheet=new Bitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream("pet.png"));
 int[][] times={new[]{280,280,280,140,140,140,140,140,140,280,140,140},new[]{110,110,110,110,110,110,110,110},new[]{300,150,100,100,90,100,90,100,100,120,130,170,180,320},new[]{650,220,650,170,130,130,130,250,320,340,320,360,330,350,320,600,140,130,130,160,280}};
 Bitmap mio=new Bitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream("Mio.png"));

 int[][] catTimes={Repeat(12,220),Repeat(8,110),Repeat(14,110),Repeat(21,180),Repeat(12,130),Repeat(12,140),Repeat(12,120)};
 static int[] Repeat(int n,int t){return System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Repeat(t,n));}
 bool cat=true;
 static Yaya[] pets;
 bool snow;
 Bitmap yuki=new Bitmap(Assembly.GetExecutingAssembly().GetManifestResourceStream("Yuki.png"));
 Yaya other;
 bool FindFriend(){
  double best=double.MaxValue;other=null;
  foreach(var p in pets){
   if(p==this||!p.Visible||p.down||!p.Free||p.ContextMenuStrip.Visible||!Near(p))continue;
   double dist=Math.Abs(Left-p.Left)+Math.Abs(Bottom-p.Bottom);
   if(dist<best){other=p;best=dist;}
  }
  return other!=null;
 }

 static Yaya anchor,guest;
 static int phase,game;
 static long until,cool;
 static bool social=true;
 static Stopwatch shared=Stopwatch.StartNew();
 static long Time{get{return shared.ElapsedMilliseconds;}}
 static void StopPair(){
  if(company!=null)EndRail();
  if(bubble!=null)bubble.Hide();if(phase==4||phase==7)pets[2].Play(0);if(phase!=0){anchor.Play(0);guest.Play(0);}
  phase=0;cool=Time+16500;
 }
 bool Near(Yaya other){return Math.Abs(Bottom-other.Bottom)<Math.Max(Height,other.Height)/2 &&
 Math.Abs(Left+Width/2-other.Left-other.Width/2)<(Width+other.Width)/2+60;}
 void Invite(int kind){
  StopPair();
  if((kind==3||kind==4)&&OnSill&&other.OnSill&&ledge==other.ledge){
   if(!Meet(1,other))Say("隔着小伙伴呢，找邻座贴贴吧～");
   return;
  }
  anchor=this;guest=other;game=kind;
  Release();other.Release();other.Show();Touch();other.Touch();Play(0);other.Play(1);phase=1;
  if(kind>=3){phase=kind==5?8:5;eventStart=Time;if(kind==5)Play(1);Say(kind==5?"追得到我嘛？":kind==3?"来贴贴吧！":"给你一个抱抱～");}
 }
 Point Destination(){
  Rectangle r=Screen.FromControl(this).WorkingArea;
  bool right=r.Right-Right>=other.Width+6 && (other.Left>=Left||Left-r.Left<other.Width+6);
  int x=right?Right+6:Left-other.Width-6;
  int top=Math.Max(r.Top,Math.Min(r.Bottom-other.Height,Bottom-other.Height));
  foreach(int left in new[]{x,Left-other.Width-6,Right+6}){
   Rectangle dest=new Rectangle(left,top,other.Width,other.Height);
   bool ok=r.Contains(dest);
   foreach(var pet in pets)if(pet!=other&&pet.Visible&&dest.IntersectsWith(pet.Bounds))ok=false;
   if(ok)return dest.Location;
  }
  return new Point(Math.Max(r.Left,Math.Min(r.Right-other.Width,x)),Math.Max(r.Top,Top-other.Height-6));
 }
 static void PairTick(){
  if(phase==0)return;
  if(anchor.down||guest.down||anchor.ContextMenuStrip.Visible||guest.ContextMenuStrip.Visible)return;
  Yaya m=anchor.snow?anchor:guest.snow?guest:anchor.cat?anchor:guest,y=m==anchor?guest:anchor;
  if(phase==1){
   Point p=anchor.Destination();
   int dx=p.X-guest.Left,dy=p.Y-guest.Top;
   double dist=Math.Sqrt((double)dx*dx+(double)dy*dy);
   if(dist>6){
    double k=Math.Max(6/dist,0.045);
    guest.Location=new Point(guest.Left+(int)Math.Round(dx*k),guest.Top+(int)Math.Round(dy*k));return;
   }
   guest.Location=p;m.Play(4);y.Play(0);m.Say(game==2?"一起打个盹吧？":game==1?"一、二、三，跳！":m.snow?"给你一封雪花信～":"送你一颗小心心 ♡");phase=2;until=Time+2450;return;
  }
  if(Time<until)return;
  if(phase==2){
   if(game==2){StopPair();y.Say("晚安，做个甜甜的梦。");m.Play(3);y.Play(3);return;}
   m.Play(game==0?2:6);y.Play(game==1&&y.cat?6:2);y.Say(game==1?"好耶！再来一次～":y.cat?"喵！我会好好收着的。":"收到啦！转个圈圈～");phase=3;until=Time+2450;
  }else StopPair();
 }
 static Stopwatch clock=Stopwatch.StartNew();
 long now{get{return clock.ElapsedMilliseconds;}}
 long next,last,walk=15000;
 int mode,frame,scale=6,dir=1;
 bool down,drag,roam=true;
 Point start,pos;
 Timer timer=new Timer();
 void Fit(){var r=Screen.FromControl(this).WorkingArea;Location=new Point(Math.Max(r.Left,Math.Min(Left,r.Right-Width)),Math.Max(r.Top,Math.Min(Top,r.Bottom-Height)));}
 void Play(int m,int n=0){if(m!=3||n==0)awakeAt=0;mode=m;frame=n;next=now+times[m][n];Invalidate();}
 void Touch(){last=now;walk=now+(cat?15000:18500);}
 void Tick(){
 if(ContextMenuStrip.Visible||paused)return;
 if(!Visible||Motion())return;
 if(mode==3&&awakeAt>0&&Time>=awakeAt){Touch();Play(3,cat?17:16);}
 if(phase==0&&!Seated&&!quiet){
  if(mode==1){
   var r=Screen.FromControl(this).WorkingArea;
   if(Left<=r.Left)dir=1;if(Right>=r.Right)dir=-1;
   var test=Bounds;test.Offset(dir*2,0);
   foreach(var p in pets)if(p!=this&&p.Visible&&test.IntersectsWith(p.Bounds)&&Math.Abs(test.Left-p.Left)<Math.Abs(Left-p.Left)){if(physics){Impact(7,true);p.Impact(7,true);}dir=-dir;break;}
   Left=Math.Max(r.Left,Math.Min(r.Right-Width,Left+dir*2));
  }
  if(mode==0&&now-last>60000){Play(3);awakeAt=Time+napDelay;return;}
  if(mode==0&&roam&&now>walk){dir=-dir;Play(1);return;}
 }
 if(now<next)return;
 int n=frame+1;
 if(mode==3&&n==16)n=8;
 if(mode==1&&n==8&&(walking||climbing||phase==1||phase>=5||(next-walk)<2700))n=0;
 if(n==times[mode].Length){walk=now+15000;Play(0);}else Play(mode,n);
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
 Render(g);}
 Yaya(bool isCat,bool white=false){snow=white;
 cat=isCat;if(cat)times=catTimes;
 Text=snow?"雪绵":cat?"澪澪":"芽芽";FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;BackColor=TransparencyKey=Color.Magenta;StartPosition=FormStartPosition.Manual;
 ClientSize=new Size(144,144);var area=Screen.PrimaryScreen.WorkingArea;Location=new Point(area.Right-(snow?580:cat?220:400),area.Bottom-170);
 Touch();dir=cat?-1:1;
 var menu=ContextMenuStrip=new ContextMenuStrip();
 var pair=new ToolStripMenuItem("双宠互动");menu.Items.Add(pair);
 menu.Opening+=delegate{
  while(pair.DropDownItems.Count>0){var old=pair.DropDownItems[0];pair.DropDownItems.RemoveAt(0);old.Dispose();}
  foreach(var p in pets){
   if(p==this)continue;
   var friend=p;
   var pick=new ToolStripMenuItem(friend.Text);
   pair.DropDownItems.Add(pick);
   pick.DropDownItems.Add(snow||friend.snow?"寄送雪花信":"送心与转圈",null,delegate{other=friend;Invite(0);});
   pick.DropDownItems.Add("贴贴",null,delegate{other=friend;Invite(3);});
   pick.DropDownItems.Add("抱抱",null,delegate{other=friend;Invite(4);});
   pick.DropDownItems.Add("追逐游戏",null,delegate{other=friend;Invite(5);});
   pick.DropDownItems.Add("一起庆祝",null,delegate{other=friend;Invite(1);});
   pick.DropDownItems.Add("靠在一起睡",null,delegate{other=friend;Invite(2);});
   pick.DropDownItems.Add(friend.Visible?"暂时隐藏":"召回",null,delegate{
    StopPair();if(friend.Visible)Dismiss(friend);else{other=friend;friend.Location=Destination();friend.Show();friend.Touch();friend.Play(0);}
   });
  }
 };
 var auto=new ToolStripMenuItem("自动互动与聊天"){Checked=true,CheckOnClick=true};
 auto.Click+=delegate{social=auto.Checked;};menu.Items.Add(auto);
 var talk=new ToolStripMenuItem("显示对话气泡"){CheckOnClick=true,Checked=true};
 talk.Click+=delegate{speech=talk.Checked;if(!speech&&bubble!=null)bubble.Hide();};menu.Items.Add(talk);
 var chat=menu.Items.Add("三人聊聊天",null,delegate{if(OnSill&&Array.TrueForAll(pets,p=>p.ledge==ledge&&p.OnSill)){StopPair();Meet(0);}else Chorus();});
 menu.Opening+=delegate{auto.Checked=social;talk.Checked=speech;chat.Enabled=Array.TrueForAll(pets,p=>p.Visible);};
 menu.Items.Add("在场伙伴一起庆祝",null,delegate{
  StopPair();foreach(var p in pets)if(p.Visible){p.Touch();p.Play(p.cat?6:2);}
 });
 menu.ItemClicked+=delegate(object o,ToolStripItemClickedEventArgs e){if(e.ClickedItem!=pair)StopPair();};
 if(cat){
 string[] tricks=snow?new[]{"眨眼点雪","揉揉眼睛","雪花跃动"}:new[]{"挥爪招呼","害羞揉脸","跳星星"};
 for(int i=0;i<3;i++){int action=i+4;menu.Items.Add(tricks[i],null,delegate{Touch();Play(action);});}
 }
 menu.Items.Add(snow?"举起雪花信":cat?"送你爱心":"开心转圈",null,delegate{Touch();Play(2);});
 menu.Items.Add("睡觉",null,delegate{Touch();Play(3);});
 var move=new ToolStripMenuItem("自动散步"){Checked=true,CheckOnClick=true};menu.Items.Add(move);move.Click+=delegate{roam=move.Checked;Touch();Play(0);};
 var pin=new ToolStripMenuItem("保持置顶"){Checked=true,CheckOnClick=true};menu.Items.Add(pin);pin.Click+=delegate{TopMost=pin.Checked;};
 foreach(int z in new[]{4,6,8,10}){int size=z;menu.Items.Add((24*z)+" px",null,delegate{Top+=24*(scale-size);scale=size;ClientSize=new Size(24*scale,24*scale);Fit();});}
 menu.Opening+=delegate{move.Checked=roam;pin.Checked=TopMost;};
 MoreMenu(menu);SillMenu(menu);
 menu.Items.Add("退出全部桌宠",null,delegate{Save();Application.ExitThread();});
 MouseDown+=delegate(object o,MouseEventArgs e){Press(e);};
 MouseMove+=delegate(object o,MouseEventArgs e){MovePet(e);};
 MouseUp+=delegate(object o,MouseEventArgs e){Drop(e);};
 MouseCaptureChanged+=delegate{if(down&&MouseButtons==MouseButtons.None&&!Capture){down=drag=false;fall=physics;}};
 Play(0);timer.Interval=30;timer.Tick+=delegate{Tick();};timer.Start();
 }
 [STAThread]static void Main(){bool ok;using(var m=new System.Threading.Mutex(true,"YayaPet_83a3884f",out ok)){if(!ok)return;Application.EnableVisualStyles();var a=new Yaya(true);var b=new Yaya(false);var c=new Yaya(true,true);pets=new[]{a,b,c};
 foreach(var pet in pets){pet.FormClosing+=delegate{if(!ending){Save();ending=true;} };pet.FormClosed+=delegate{Application.ExitThread();};pet.Show();}
 Boot();var director=new Timer();director.Interval=45;director.Tick+=delegate{Housekeeping();if(!paused){Separate();SocialTick();}};director.Start();cool=Time+4000;Application.Run();Shutdown();GC.KeepAlive(director);}}
}
