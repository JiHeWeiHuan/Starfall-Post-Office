using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
partial class Yaya{
 static void Assert(bool pass,string name){if(!pass)throw new Exception(name);Console.WriteLine(name);}
 public static void Verify(){
 folder=Path.GetFullPath("testdata");file=Path.Combine(folder,"test.txt");
 var a=new Yaya(true);var b=new Yaya(false);var c=new Yaya(true,true);pets=new[]{a,b,c};
 foreach(var p in pets){p.Show();p.timer.Stop();}
 a.ContextMenuStrip.Show(a.Location);a.ContextMenuStrip.Close();a.ContextMenuStrip.Show(a.Location);a.ContextMenuStrip.Close();
 a.Top=60;a.vx=20;a.fall=true;for(int j=0;j<100;j++)a.Motion();
 Assert(!a.fall&&a.Bottom==Screen.FromControl(a).WorkingArea.Bottom,"land");
 a.Stroke();Assert(a.love==2&&b.love==0,"stroke");
 a.other=b;a.Invite(5);eventStart=Time-6500;
 for(int i=0;i<200&&phase!=6;i++)Special();
 Assert(phase==6,"chase hug");
 using(var preview=new Bitmap(720,288))using(var target=Graphics.FromImage(preview)){
 target.Clear(Color.FromArgb(236,228,246));
 for(int j=0;j<2;j++)for(int i=0;i<5;i++){
 var p=pets[j];p.drag=p.down=(i==1);p.climbing=i==2;phase=i==3?6:0;p.Play(i==4?3:0,i==4?10:0);
 using(var f=new Bitmap(144,144)){p.DrawToBitmap(f,p.ClientRectangle);target.DrawImageUnscaled(f,i*144,j*144);}
 }
 preview.Save("poses.png");}
 StopPair();Snuggle();for(int i=0;i<300&&phase==7;i++)Special();
 Assert(a.mode==3&&b.mode==3&&c.mode==3,"snuggle");
 for(int k=0;k<15;k++){Chorus();story=k;for(int i=0;i<8;i++){until=0;SocialTick();}Assert(phase==0,"story"+k);}
 var f1=new Furniture(0,new Point(430,590));a.Sit(f1);Assert(a.Seated,"seat");Save();int before=a.love;f1.Close();a.love=0;LoadState();Assert(furniture.Count==1&&a.love==before&&a.chair==furniture[0],"save");
 Pause(true);Assert(!a.Visible&&!furniture[0].Visible,"hide");Pause(false);Assert(a.Visible&&furniture[0].Visible,"restore");
 Silence(true);cool=0;SocialTick();Assert(phase==0,"quiet");Settings();options.Close();
 a.Release();a.Location=new Point(400-a.Width,580);
 bool found=a.TryClimb(true);for(int i=0;i<300&&a.climbing;i++)a.Motion();
 Console.WriteLine("climb "+found+" "+a.ledge+" "+a.Location);
 if(found){var old=a.Left;File.WriteAllText("move.flag","1");System.Threading.Thread.Sleep(500);a.Motion();Assert(old!=a.Left,"follow");System.Threading.Thread.Sleep(700);a.Motion();Assert(a.ledge==IntPtr.Zero,"detach");}
 }
}
class TestLife{[STAThread]static int Main(){try{Yaya.Verify();return 0;}catch(Exception e){Console.WriteLine(e);return 1;}}}
