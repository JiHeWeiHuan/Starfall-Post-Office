using System;
using System.Drawing;
using System.Windows.Forms;
partial class Yaya {
 static Random rng=new Random();
 static long eventStart;
 static int round;static bool reply;
 bool Free{get{return Visible&&!down&&!fall&&!Seated&&mode<=1;}}
 static bool StepTo(Yaya p,int x,int y,int speed){
  int dx=x-p.Left,dy=y-p.Top;
  p.Location=new Point(p.Left+Clamp(dx,-speed,speed),p.Top+Clamp(dy,-speed,speed));
  return Math.Abs(dx)<=speed&&Math.Abs(dy)<=speed;
 }
 static void Snuggle(){
  if(Array.Exists(pets,p=>!p.Visible))return;
  StopPair();anchor=pets[1];guest=pets[0];phase=7;
  foreach(var p in pets){p.Release();p.Show();p.Touch();p.Play(1);}
  anchor.Say("小毯子铺好啦，挤一挤～");
 }
 static void Special(){
  var r=Screen.FromControl(anchor).WorkingArea;
  if(phase==7){
   int w=0;foreach(var p in pets)w+=p.Width*3/4;
   int x=Clamp(anchor.Left+anchor.Width/2-w/2,r.Left,r.Right-w-60);
   int bottom=Clamp(anchor.Bottom,r.Top+240,r.Bottom);bool done=true;
   foreach(var p in pets){done&=StepTo(p,x,bottom-p.Height,18);x+=p.Width*3/4;}
   if(done){StopPair();foreach(var p in pets){p.Play(3);p.awakeAt=Time+30000;}pets[2].Say("三只团子，晚安……");}
   return;
  }
  if(phase==5){
   int gap=Math.Min(anchor.Width,guest.Width)*(game==3?21:32)/100;
   int x=anchor.Left+anchor.Width+guest.Width-gap<=r.Right?anchor.Right-gap:anchor.Left-guest.Width+gap;
   if(!StepTo(guest,x,Clamp(anchor.Bottom-guest.Height,r.Top,r.Bottom-guest.Height),17))return;
   phase=6;anchor.Reward(1,"安心");guest.Reward(1,"安心");
   guest.Say(guest.HugLine());until=Time+2500;reply=true;
  }else if(phase==6){
   anchor.Invalidate();guest.Invalidate();
   if(Time>=until&&reply){reply=false;anchor.Say(anchor.HugLine());until=Time+2450;return;}
   if(Time>=until){guest.Location=anchor.Destination();StopPair();}
  }else if(phase==8){
   int margin=30;long dt=Time-eventStart;
   int x=Clamp((int)(r.Left+r.Width*(0.5+0.32*Math.Sin(dt/850.0))),r.Left+margin,r.Right-anchor.Width-margin);
   StepTo(anchor,x,anchor.Top,14);
   int gx=guest.Left<anchor.Left?anchor.Left-guest.Width+10:anchor.Right-10;
   StepTo(guest,Clamp(gx,r.Left,r.Right-guest.Width),Clamp(anchor.Bottom-guest.Height,r.Top,r.Bottom-guest.Height),12);
   if(dt>6200){guest.Say("抓到你啦！");phase=5;game=4;}
  }
 }
 static void AutoEvent(Yaya[] ready){
  int choice=round++%6;
  if(ready.Length==3&&(choice==0||choice==3)){
   Chorus();return;
  }
  if(ready.Length==3&&choice==5){Snuggle();return;}
  int i=rng.Next(ready.Length);var host=ready[i];
  host.other=ready[(i+1+rng.Next(ready.Length-1))%ready.Length];
  host.Invite(choice==1?3:choice==2?5:choice==4?4:rng.Next(2));
 }
 void MoreMenu(ContextMenuStrip menu){
  var status=new ToolStripMenuItem();status.Enabled=false;menu.Items.Add(status);
  menu.Opening+=delegate{status.Text=Status();};
  menu.Items.Add("爬到窗口上坐下",null,delegate{TryClimb(false);});
  menu.Items.Add("从左边框爬上去",null,delegate{TryClimb(false,-1);});
  menu.Items.Add("从右边框爬上去",null,delegate{TryClimb(false,1);});
  menu.Items.Add("下来玩",null,delegate{avoid=ledge;avoidUntil=Time+650;Release();Play(0);Touch();fall=physics;});
  var nap=menu.Items.Add("三人挤着睡",null,delegate{Snuggle();});menu.Opening+=delegate{nap.Enabled=Array.TrueForAll(pets,p=>p.Visible);};
  var decor=new ToolStripMenuItem("摆放家具");menu.Items.Add(decor);
  for(int i=0;i<3;i++){int k=i;decor.DropDownItems.Add(kinds[k],null,delegate{new Furniture(k,new Point(Left,Bottom-50));Save();});}
  menu.Items.Add("设置与存档",null,delegate{Settings();});
 }
 string Status(){return Text+"   "+(mode==3?"睡梦中":Time<reaction?feeling:mood>80?"幸福":mood>55?"开心":"平静")+"   心情 "+mood+"   好感 "+love;}
}
