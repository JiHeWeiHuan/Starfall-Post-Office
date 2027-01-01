using System;
using System.Windows.Forms;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class Yaya {
 [StructLayout(LayoutKind.Sequential)]struct Box {public int x,y,r,b;public Rectangle Rect{get{return Rectangle.FromLTRB(x,y,r,b);}}}
 delegate bool Scan(IntPtr h,IntPtr arg);
 [DllImport("user32.dll")]static extern bool EnumWindows(Scan fn,IntPtr arg);
 [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out Box b);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern IntPtr GetShellWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
 [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr h,int a,out int v,int n);
 static int pid=System.Diagnostics.Process.GetCurrentProcess().Id;
 static bool ReadWindow(IntPtr h,out Rectangle r){
  r=Rectangle.Empty;int id,cloaked;Box b;
  GetWindowThreadProcessId(h,out id);
  if(h==IntPtr.Zero||id==pid||h==GetShellWindow()||!IsWindowVisible(h)||IsIconic(h)||!GetWindowRect(h,out b))return false;
  if(DwmGetWindowAttribute(h,14,out cloaked,4)==0&&cloaked!=0)return false;
  r=b.Rect;return r.Width>180&&r.Height>100;
 }
 [DllImport("user32.dll")]static extern bool IsZoomed(IntPtr h);static bool Full(){
  IntPtr h=GetForegroundWindow();Rectangle r;
  if(!ReadWindow(h,out r))return false;
  var b=Screen.FromHandle(h).Bounds;
  return r.Contains(b) && (!IsZoomed(h)||r==b);
 }
 IntPtr ledge;int seatX;bool climbing,fall;Furniture chair;
 double vx,vy;Point lastMouse;long sampled,held,patAt;
 int mood=65,love,lookX,lookY;long reaction;string feeling="自在";
 bool Seated{get{return ledge!=IntPtr.Zero||chair!=null;}}
 void Release(){layout=0;prevWidth=0;placed=walking=waiting=announceSeat=false;pace=lift=0;ledge=IntPtr.Zero;chair=null;fall=climbing=false;vx=vy=0;}
 void Reward(int n,string label){
  love=Math.Min(9999,love+n);mood=Math.Min(100,mood+4);feeling=label;reaction=Time+2300;Invalidate();
 }
 void Stroke(){
  if(Time<patAt||mode==3)return;
  patAt=Time+1800;Reward(2,"喜欢");Touch();Play(cat?5:2);
  Say(Quote(1));
 }
 int strokes;Point hover;long hoverTime;
 void Press(MouseEventArgs e){
  if(e.Button!=MouseButtons.Left)return;
  pending=-1;StopPair();avoid=ledge;Release();start=lastMouse=Cursor.Position;pos=Location;held=sampled=Time;down=true;drag=false;Touch();
 }
 void MovePet(MouseEventArgs e){
  if(!down){
   if(mode==0&&phase==0&&!quiet&&e.Y<Height*0.36){
    if(Time-hoverTime>450)strokes=0;
    else strokes+=Math.Abs(e.X-hover.X);
    hoverTime=Time;hover=e.Location;
    if(strokes>Width/2){strokes=0;Stroke();}
   }
   return;
  }
  var pt=Cursor.Position;int x=pt.X-start.X,y=pt.Y-start.Y;
  if(Math.Abs(x)+Math.Abs(y)>6)drag=true;
  if(!drag)return;
  double f=30.0/Math.Max(10,Time-sampled);
  vx=Clamp((int)((pt.X-lastMouse.X)*f),-38,38);vy=Clamp((int)((pt.Y-lastMouse.Y)*f),-32,32);
  lastMouse=pt;sampled=Time;Location=new Point(pos.X+x,pos.Y+y);
 }
 static int Clamp(int v,int lo,int hi){return Math.Max(lo,Math.Min(v,hi));}
 void Drop(MouseEventArgs e){
  if(!down)return;down=false;Touch();Fit();
  if(drag){
   drag=false;Play(0);if(Time-sampled>100)vx=vy=0;
   foreach(var f in furniture)if(f.Visible&&f.Bounds.IntersectsWith(Bounds)){Sit(f);return;}
   Rectangle original;
   avoidUntil=ReadWindow(avoid,out original)&&Bottom>=original.Top?Time+360:0;
   if(physics&&vy>=0&&Land(Left,Top, true))return;
   if(social&&!quiet&&Math.Abs(vx)+Math.Abs(vy)<16&&FindFriend()&&Bounds.IntersectsWith(other.Bounds)){Invite(3);return;}
   if(physics&&Math.Abs(vx)+Math.Abs(vy)<16&&TryClimb(true))return;fall=physics;return;
  }
  int x=e.X*24/Width,y=e.Y*24/Height;
  if(mode==3){Play(3,cat?17:16);Say(Quote(4));}
  else if(y<9&&(x<8||x>15)){Reward(1,"耳朵痒");Play(cat?4:2);Say(Quote(2));}
  else if(y<9||Time-held>450){if(Time<patAt)Say(Quote(1));else Stroke();}
  else if(y<=15){Reward(1,"害羞");Play(cat?5:2);Say(Quote(3));}
  else{Reward(1,"开心");Play(2);Say(Quote(0));}
 }
 void Sit(Furniture f,bool announce=true){StopPair();Release();chair=f;Touch();Play(f.kind==1?3:0);Motion();if(announce&&f.kind!=1)Contact(true);}
 bool Motion(){
  if(down){Invalidate();return true;}
  if(chair!=null){
   if(chair.IsDisposed||!chair.Visible){Release();fall=physics;}
   else{Location=new Point(chair.Left+(chair.Width-Width)/2,chair.Top-Height+chair.Height/2);Fit();Invalidate();return false;}
  }
  if(Time-impactAt<330)Invalidate();
  if(ledge!=IntPtr.Zero){Rail();Invalidate();}
  if(fall){Flight();return true;}
  if(mode==0&&gaze){
   var pt=PointToClient(Cursor.Position);int x=Clamp((pt.X-Width/2)/55,-1,1),y=Clamp((pt.Y-Height/2)/80,-1,1);
   if(x!=lookX||y!=lookY){lookX=x;lookY=y;Invalidate();}
  }
  return false;
 }
}
