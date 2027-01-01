using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Yaya{
 const int Space=8;
 long joined;
 static long serial;
 void Unseat(){
  avoid=ledge;avoidUntil=Time+700;Release();Play(0);fall=true;vx=rightRail?7:-7;vy=1;
 }
 bool Room(IntPtr h,Rectangle win){
  int needed=Width;
  foreach(var p in pets)if(p!=this&&p.Visible&&p.ledge==h)needed+=p.Width+Space;
  return needed<=Rectangle.Intersect(win,Screen.FromRectangle(win).WorkingArea).Width;
 }
 bool Arrange(Rectangle win,out int target){
  target=0;var strip=Rectangle.Intersect(win,Screen.FromRectangle(win).WorkingArea);
  var group=new List<Yaya>();
  foreach(var p in pets)if(p.Visible&&p.ledge==ledge)group.Add(p);
  group.Sort((a,b)=>Comparer<long>.Default.Compare(a.joined,b.joined));
  int used=-Space;
  foreach(var p in group)used+=p.Width+Space;
  while(used>strip.Width&&group.Count>0){
   var last=group[group.Count-1];group.RemoveAt(group.Count-1);
   used-=last.Width+Space;last.Unseat();
  }
  if(!group.Contains(this))return false;
  // A resize from the left must not drag seated pets by the resize delta.
  foreach(var p in group){
   if(p.prevWidth!=0&&p.prevWidth!=win.Width&&!p.climbing)p.offset=p.Left-win.Left;
   p.prevWidth=win.Width;
  }
  long key=17;
  foreach(var p in group)key=unchecked(key*1000003+p.joined*257+p.Width);
  if(group.Exists(p=>p.layout!=key)){
   if(company!=null&&meeting==ledge)EndRail();
   foreach(var p in group){
    if(!p.placed){
     p.offset=p.climbing?(p.rightRail?win.Width:0):p.Left-win.Left;
     p.placed=true;
    }
    p.layout=key;p.stride=3.2+rng.NextDouble()*3.5;
    p.bias=.24+rng.NextDouble()*.52;
    p.rankX=p.climbing?(p.rightRail?win.Width+1:-1):p.offset+p.Width/2;
   }
   group.Sort(delegate(Yaya a,Yaya b){
    if(a.rankX!=b.rankX)return a.rankX<b.rankX?-1:1;
    return a.joined<b.joined?-1:a.joined>b.joined?1:0;
   });
   for(int i=0;i<group.Count;i++)group[i].rank=i;
  }
  int before=0;
  foreach(var p in group)if(p.rank<rank)before+=p.Width+Space;
  int spare=strip.Width-used;
  int slot=strip.Left-win.Left+before+(int)Math.Round(spare*(rank+bias)/group.Count);
  if(group.Count==1)slot=Clamp(seatX==int.MaxValue?win.Width-Width:seatX,strip.Left-win.Left,strip.Right-win.Left-Width);
  if(visit.HasValue)slot=Clamp(visit.Value,strip.Left-win.Left,strip.Right-win.Left-Width);
  target=win.Left+slot;
  return true;
 }
 long layout;
 double stride,bias,pace,lift;
 int offset,rank,rankX,prevWidth;
 bool placed,walking,waiting,announceSeat;
 void WalkSeat(Rectangle win,int target){
  int delta=target-win.Left-offset;
  int lo=int.MinValue,hi=int.MaxValue;
  foreach(var p in pets){
   if(p==this||!p.Visible||p.ledge!=ledge||p.climbing||p.waiting)continue;
   if(p.rank<rank)lo=Math.Max(lo,p.offset+p.Width+Space);
   else hi=Math.Min(hi,p.offset-Width-Space);
  }
  bool blocked=offset<lo||offset>hi;
  if(waiting&&!blocked)waiting=false;
  int dist=Math.Abs(delta);
  if(dist!=0){
   double goal=Math.Min(stride,Math.Sqrt(dist*1.35));
   pace=Math.Min(goal,pace+.78);
   int move=Math.Sign(delta)*Math.Min(dist,Math.Max(1,(int)Math.Round(pace)));
   if(!blocked)move=Clamp(offset+move,lo,hi)-offset;
   offset+=move;
   if(!walking||mode!=1){walking=true;Play(1);}
  }else if(!blocked){
   pace=0;
   if(walking){walking=false;Play(0);}
  }
  int y=win.Top-Height;
  double wanted=(walking?0:Height/8);
  if(waiting)wanted=-Height*.8;
  lift+=Math.Max(-8,Math.Min(8,wanted-lift));
  double t=(Time-landed)/310.0;
  int hop=perched&&t<1?(int)(bounce*Math.Sin(t*Math.PI)*(1-t)):0;
  Location=new Point(win.Left+offset,Math.Max(Screen.FromRectangle(win).WorkingArea.Top,y+(int)lift-hop));
  if(!walking&&!waiting&&announceSeat&&lift==wanted){announceSeat=false;Contact(true);}
 }
 static void Separate(){
  if(phase!=0||paused)return;
  for(int i=0;i<pets.Length;i++)for(int j=i+1;j<pets.Length;j++){
   Yaya a=pets[i],b=pets[j];
   if(!a.Visible||!b.Visible||a.down||b.down||a.fall||b.fall||a.climbing||b.climbing||a.mode==3&&b.mode==3)continue;
   if(!a.Bounds.IntersectsWith(b.Bounds)||a.Seated&&b.Seated)continue;
   if(a.Left>b.Left){var p=b;b=a;a=p;}
   int overlap=a.Right-b.Left+2;
   int l=a.Seated?0:Math.Min(12,a.Left-Screen.FromControl(a).WorkingArea.Left);
   int r=b.Seated?0:Math.Min(12,Screen.FromControl(b).WorkingArea.Right-b.Right);
   int dx=Clamp(overlap/2,0,l);int dy=Clamp(overlap-dx,0,r);
   dx=Clamp(overlap-dy,0,l);
   if(dx+dy==0){
    var p=a.Seated?b:a;var q=p==a?b:a;
    p.Left=p==a?q.Right+2:q.Left-p.Width-2;p.Fit();
   }else{a.Left-=dx;b.Left+=dy;}
   a.dir=-1;b.dir=1;
  }
 }
}
