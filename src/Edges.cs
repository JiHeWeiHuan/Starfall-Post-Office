using System;
using System.Drawing;
using System.Windows.Forms;
partial class Yaya {
 long impactAt=-1000;int power;bool sideHit;
 void Impact(double speed,bool side){
  if(speed<4)return;
  if(Time-impactAt<100&&speed<12)return;
  Contact(false);power=Clamp((int)(speed/7),1,4);sideHit=side;impactAt=Time;Invalidate();
 }
 void Squeeze(Graphics g){
  long t=Time-impactAt;if(t<0||t>=270||drag||climbing)return;
  float amount=(float)(power*0.047*Math.Exp(-t/115.0)*Math.Cos(t/45.0));
  float x=sideHit?1-amount:1+amount*.42f,y=sideHit?1+amount*.26f:1-amount;
  g.TranslateTransform(Width*(1-x)/2,Height*(1-y));g.ScaleTransform(x,y);
 }
 bool rightRail,overTop;
 bool TryClimb(bool near,int side=0){
  var area=Screen.FromControl(this).WorkingArea;IntPtr target=IntPtr.Zero;
  int best=int.MaxValue;bool right=false;
  EnumWindows(delegate(IntPtr h,IntPtr a){
   Rectangle r;if(!ReadWindow(h,out r)||IsZoomed(h)||r.Top<area.Top+Height*7/8||r.Top>area.Bottom-40||r.Width<Width||!area.IntersectsWith(r))return true;
   if(!Room(h,r))return true;
   if(near&&(Bottom<r.Top-20||Top>r.Bottom))return true;
   int l=Math.Abs(Right-r.Left),u=Math.Abs(Left-r.Right);
   int mid=Left+Width/2;
   if(r.Left>=Left&&r.Left<=Right)l=0;
   if(r.Right>=Left&&r.Right<=Right)u=0;
   bool useRight=side==1||(side==0&&u<l);
   int edge=useRight?r.Right:r.Left;
   if(edge<area.Left||edge>area.Right)return true;
   int dist=useRight?u:l;
   if(near&&dist>32)return true;
   int score=near?dist:Math.Abs(mid-edge)+Math.Max(0,r.Top-Bottom);
   if(score<best){best=score;target=h;right=useRight;}
   return near&&score>0;
  },IntPtr.Zero);
  if(target==IntPtr.Zero){if(!near)Say("把窗口往下移，给我留个座吧～");return false;}
  Release();joined=++serial;seatX=right?int.MaxValue:0;perched=false;ledge=target;climbing=true;rightRail=right;overTop=false;Play(1);return true;
 }
 void BeginSeat(Rectangle win){
  offset=Left-win.Left;placed=true;announceSeat=true;pending=-1;
  lift=Top-win.Top+Height;
  waiting=Array.Exists(pets,p=>p!=this&&p.Visible&&p.ledge==ledge&&!p.climbing&&Left<p.Right+Space&&Right+Space>p.Left);
  if(!waiting)lift=Height/8;
 }
 void Rail(){
  Rectangle r;
  if(!ReadWindow(ledge,out r)||IsZoomed(ledge)||r.Width<Width||r.Top<Screen.FromRectangle(r).WorkingArea.Top+Height*7/8){Release();fall=physics;return;}
  var area=Screen.FromRectangle(r).WorkingArea;
  int y=r.Top-Height+Height/8;
  int seat;if(!Arrange(r,out seat))return;
  if(!climbing){WalkSeat(r,seat);return;}
  int x=Clamp(rightRail?r.Right-Width/4:r.Left-Width*3/4,area.Left,area.Right-Width);
  if(!overTop){
   Left+=Clamp(x-Left,-18,18);
   if(Math.Abs(x-Left)<18){
    int speed=Time/130%2==0?8:3;
    Top+=Clamp(y-Top,-speed,speed);
    if(y==Top)overTop=true;
   }
  }else{
   seat=rightRail?r.Right-Width:r.Left;
   Left+=Clamp(seat-Left,-7,7);
   Top=y-(int)(Height*.08*Math.Sin(Math.Min(1,Math.Abs(seat-Left)/(Width*.75))*Math.PI));
   if(Left==seat){climbing=false;Top=y;Impact(10,false);Play(0);BeginSeat(r);}
  }
  Invalidate();
 }
 void Flight(){
  var r=Screen.FromControl(this).WorkingArea;
  vy=Math.Min(44,vy+2.15);vx*=0.978;
  int x=Left+(int)Math.Round(vx),y=Top+(int)Math.Round(vy);
  if(x<r.Left||x+Width>r.Right){Impact(Math.Abs(vx),true);vx*=-.54;}
  if(y<r.Top){Impact(Math.Abs(vy),false);vy=Math.Abs(vy)*.42;}
  if(vy>0&&Land(x,y,false))return;
  if(phase==0)foreach(var p in pets){
   if(p==this||!p.Visible||p.down||p.climbing)continue;
   if(p.ledge!=IntPtr.Zero&&vy>0&&Bottom<=p.Top&&y+Height>=p.Top&&x+Width>p.Left&&x<p.Right){
    Rectangle window;
    if(ReadWindow(p.ledge,out window)&&Room(p.ledge,window)&&!(avoid==p.ledge&&Time<avoidUntil)){
     p.Impact(vy,false);Impact(vy,false);vx=0;
     var rail=p.ledge;Release();ledge=rail;joined=++serial;seatX=Clamp(x-window.Left,0,window.Width-Width);perched=true;landed=Time;bounce=12;Touch();Play(0);BeginSeat(window);Rail();return;
    }
   }
   int pad=(Width+p.Width)/9;
   Rectangle box=new Rectangle(p.Left-Width+pad,p.Top-Height+pad/2,p.Width+Width-2*pad,p.Height+Height-pad);
   if(!box.Contains(x,y)||box.Contains(Left,Top))continue;
   bool vertical=Top<=box.Top||Top>=box.Bottom;
   double speed=vertical?Math.Abs(vy):Math.Abs(vx);
   Impact(speed, !vertical);p.Impact(speed,!vertical);
   if(vertical){y=vy>0?box.Top-1:box.Bottom;vy*=-.48;vx+=Left<p.Left?-6:6;}
   else{
    x=vx>0?box.Left-1:box.Right;
    if(p.Free){p.Play(0);p.vx=vx*.48;p.vy=-Math.Min(8,speed*.32);p.fall=true;}
    vx*=-.49;
   }
   break;
  }
  if(y+Height>=r.Bottom){
   Impact(vy,false);vx*=.74;vy*=-.39;
   if(Math.Abs(vy)<2.7){vy=0;if(Math.Abs(vx)<1.4){Release();Play(0);}}
  }
  Location=new Point(Clamp(x,r.Left,r.Right-Width),Clamp(y,r.Top,r.Bottom-Height));Invalidate();
 }
}
