using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Yaya{
 IntPtr avoid;long avoidUntil,landed;bool perched;int bounce;
 bool Land(int x,int y,bool release){
  int foot=Bottom,after=y+Height;
  if(after<foot)return false;
  IntPtr target=IntPtr.Zero;Rectangle hit=Rectangle.Empty;
  int best=int.MaxValue,where=0;
  var covered=new List<Rectangle>();
  EnumWindows(delegate(IntPtr h,IntPtr arg){
   Rectangle w;if(!ReadWindow(h,out w))return true;
   int distance=w.Top-foot;
   int slack=release?Math.Max(8,Height/10):0;
   int cx=Left+Width/2+(int)((x-Left)*Math.Min(1,Math.Max(0,distance)/(double)Math.Max(1,after-foot)));
   if(w.Top<=after+slack&&distance>=-slack&&w.Top<best&&w.Width>=Width&&cx>=w.Left&&cx<w.Right&&
      !(h==avoid&&Time<avoidUntil)&&!IsZoomed(h)&&w.Top>=Screen.FromRectangle(w).WorkingArea.Top+Height&&
      Room(h,w)&&!covered.Exists(c=>c.Contains(cx,w.Top+3))){
     target=h;hit=w;best=w.Top;where=cx;
   }
   covered.Add(w);return true;
  },IntPtr.Zero);
  if(target==IntPtr.Zero)return false;
  int force=Math.Max(6,(int)vy);
  Release();joined=++serial;ledge=target;perched=true;landed=Time;bounce=Math.Min(Height/4,force);
  seatX=Clamp(where-hit.Left-Width/2,0,hit.Width-Width);
  Touch();Play(0);Impact(force,false);BeginSeat(hit);Rail();return true;
 }
}
