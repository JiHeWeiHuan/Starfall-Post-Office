using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
partial class Yaya {
 static void Test(bool v,string s){if(!v)throw new Exception(s);Console.WriteLine("PASS "+s);}
 public static void RunChecks(){
 var a=new Yaya(true);var b=new Yaya(false);var c=new Yaya(true,true);pets=new[]{a,b,c};
 var all=new HashSet<string>();
 foreach(var p in pets){
  p.timer.Stop();string last=null;for(int i=0;i<50;i++){var cycle=new HashSet<string>();for(int j=0;j<25;j++){string line=p.HugLine();if(!cycle.Add(line)||last==line)throw new Exception(line);last=line;all.Add(line);}}
 }
 Test(all.Count==75,"75 lines");
 a.Show();a.Location=new Point(550,80);a.fall=true;a.vy=41;
 for(int i=0;i<30&&a.fall;i++)a.Motion();
 Test(a.Seated&&a.perched&&a.bounce>0,"fast fall top");
 var h=a.ledge;Rectangle w;ReadWindow(h,out w);Console.WriteLine(w);
 a.landed=Time-500;a.Motion();Test(a.Bottom==w.Top+a.Height/8,"seat");
 a.avoid=h;a.avoidUntil=Time+600;a.Release();a.fall=true;a.Motion();Test(a.ledge!=h,"drop through");
 foreach(int side in new[]{-1,1}){
  a.Release();a.Location=new Point(side<0?w.Left-a.Width:w.Right,w.Top+50);
  Test(a.TryClimb(true)&&a.rightRail==(side>0),"rail "+side);
  for(int i=0;i<300&&a.climbing;i++)a.Motion();
  Test(!a.climbing&&a.Seated&&a.Top==w.Top-a.Height*7/8,"crest");
 }
 a.Release();b.Show();a.Location=new Point(130,500);b.Location=new Point(260,500);a.vx=33;a.fall=true;a.Motion();Test(a.vx<0&&b.vx>0,"momentum");
 a.Release();b.Release();a.other=b;a.Invite(3);for(int i=0;i<100&&phase!=6;i++)Special();
 Test(phase==6&&reply,"cuddle");until=0;Special();Test(!reply&&phase==6,"reply");
 StopPair();a.Location=new Point(540,80);a.fall=true;a.avoidUntil=0;
 for(int i=0;i<40&&a.fall;i++)a.Motion();
 Test(a.Seated,"repeat");
 int oldSeat=a.Left; b.Release();b.Location=new Point(548,85);b.fall=true;b.vy=34;
 for(int i=0;i<80&&b.fall;i++)b.Motion();
 Test(a.Left==oldSeat,"existing sitter not teleported on join");
 a.Motion();Test(a.walking&&a.mode==1&&Math.Abs(a.Left-oldSeat)<=2,"existing sitter stands and walks");
 for(int i=0;i<250;i++){a.Motion();b.Motion();}
 Test(!a.walking&&a.mode==0&&a.Left!=oldSeat,"existing sitter reseated");
 c.Show();c.Location=new Point(548,85);c.fall=true;c.vy=34;
 for(int i=0;i<80&&c.fall;i++)c.Motion();
 Test(a.Seated&&b.Seated&&c.Seated&&a.ledge==b.ledge&&b.ledge==c.ledge,"three land");
 bool walked=false;
 for(int i=0;i<300;i++){
  foreach(var p in pets){
   int prior=p.Left;p.Motion();
   if(Math.Abs(p.Left-prior)>7)throw new Exception("jump "+prior+" "+p.Left);
   if(p.mode==1&&p.Left!=prior)walked=true;
  }
 }
 Test(walked&&Array.TrueForAll(pets,p=>!p.walking&&!p.waiting),"walk and settle");
 Test(a.stride!=b.stride&&a.bias!=c.bias,"random");
 Test(!a.Bounds.IntersectsWith(b.Bounds)&&!a.Bounds.IntersectsWith(c.Bounds)&&!b.Bounds.IntersectsWith(c.Bounds),"spacing");
 int stable=a.Left;for(int i=0;i<120;i++)a.Motion();Test(a.Left==stable,"stable");
 int slot;
 StopPair();cool=0;railNext=0;sequence=0;
 Test(RailSocial()&&company.Length==3,"sill auto chat");
 for(int i=0;i<3;i++){railDue=0;RailSocial();Test(bubble.speaker==company[i]&&company[i].Seated,"seated reply");}
 railDue=0;RailSocial();Test(company==null,"chat done");
 Test(a.Meet(1),"neighbor");
 for(int i=0;i<200;i++){foreach(var p in pets)p.Motion();RailSocial();if(railLine==1)break;}
 Test(railLine==1&&company[0].lean==1&&company[1].lean==-1&&company[0].Right<=company[1].Left,"seated cuddle");
 EndRail();for(int i=0;i<300;i++)foreach(var p in pets)p.Motion();
 Test(a.Left==stable,"walk back");
 b.ClientSize=new Size(96,96);c.ClientSize=new Size(192,192);a.Arrange(w,out slot);for(int i=0;i<300;i++)foreach(var p in pets)p.Motion();
 Test(!a.Bounds.IntersectsWith(b.Bounds)&&!a.Bounds.IntersectsWith(c.Bounds)&&!b.Bounds.IntersectsWith(c.Bounds),"mixed sizes");
 b.ClientSize=c.ClientSize=new Size(144,144);
 var narrow=w;narrow.Width=320;a.Arrange(narrow,out slot);for(int i=0;i<300;i++)foreach(var p in new[]{a,b}){p.Arrange(narrow,out slot);p.WalkSeat(narrow,slot);}Test(c.fall&&!a.Bounds.IntersectsWith(b.Bounds),"shrink");
 int startX=a.Left;var resize=narrow;resize.X-=120;resize.Width+=120;
 a.Arrange(resize,out slot);a.WalkSeat(resize,slot);
 Test(Math.Abs(a.Left-startX)<=7,"left resize smooth");
 b.Release();c.Release();b.Hide();c.Hide();
 for(int j=0;j<300;j++){int before=a.Left;a.Motion();if(Math.Abs(a.Left-before)>7)throw new Exception("departure jump");}
 Test(a.mode==0&&!a.walking,"departure walk");
 a.avoid=a.ledge;a.Release();a.Top=40;a.down=a.drag=true;a.vy=28;a.sampled=Time;
 a.Drop(new MouseEventArgs(MouseButtons.Left,1,50,50,0));
 for(int j=0;j<30&&a.fall;j++)a.Motion();
 Test(a.Seated,"rethrow");int old=a.Left;
 folder=System.IO.Path.GetFullPath("testdata");file=System.IO.Path.Combine(folder,"solo.txt");
 b.Show();c.Show();a.OnlyMe();Test(a.Visible&&!b.Visible&&!c.Visible,"solo");
 b.Show();c.Show();LoadState();Test(a.Visible&&!b.Visible&&!c.Visible,"solo restore");
 for(int i=0;i<300;i++)a.Motion();old=a.Left;
 Test(a.Meet(2),"solo stroll");
 for(int i=0;i<200;i++)a.Motion();
 Test(a.Left!=old&&a.Seated,"still on window");
 EndRail();for(int i=0;i<200;i++)a.Motion();Test(a.Left==old,"solo returns");
 var trayMenu=new ContextMenuStrip();TrayFriends(trayMenu);var roles=(ToolStripMenuItem)trayMenu.Items[0];
 roles.DropDownItems[1].PerformClick();Test(b.Visible&&!c.Visible,"tray one");
 roles.DropDownItems[1].PerformClick();Test(!b.Visible,"tray off");
 System.IO.File.WriteAllText("move.flag","1");System.Threading.Thread.Sleep(460);a.Motion();Test(old!=a.Left,"follow");System.Threading.Thread.Sleep(800);a.Motion();Test(a.ledge==IntPtr.Zero,"detach");
 }
}
class TestEdge{[STAThread]static int Main(){try{Yaya.RunChecks();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}}
