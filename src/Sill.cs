using System;
using System.Drawing;
using System.Windows.Forms;
partial class Yaya {
 static Yaya[] company;
 static int railingAction,railLine,topic,sequence;
 static long railNext,railDue,railTimeout;
 static IntPtr meeting;
 int? visit;
 int lean;
 bool StillMoving{get{return walking||visit.HasValue&&visit.Value!=offset;}}
 bool OnSill {get{return Visible&&ledge!=IntPtr.Zero&&!climbing&&!down&&!waiting&&mode<=1;}}
 static readonly string[][] topics={
 new[]{"你们猜，云会不会也在排队？","那朵小的插队啦！","让它先去送雨吧。"},
 new[]{"脚尖碰不到地，好玩！","一起晃，一、二……","咦，我慢了一拍。"},
 new[]{"这排座位能看好远。","最远能看见哪里？","能看见明天的早餐！"},
 new[]{"有人要分一块饼干吗？","我要带草莓的那半块。","剩下的碎屑留给小鸟。"},
 new[]{"风把我的头发吹乱啦。","靠过来，我帮你理理。","这边还有一枚小发夹。"},
 new[]{"要不要给这里起个名字？","叫晃脚丫车站吧！","下一站，棉花糖山。"},
 new[]{"今天的晚霞会是什么颜色？","我投草莓牛奶一票。","再撒一点金色的糖。"},
 new[]{"我们这么坐着像什么？","像信封上的一排邮票。","嘘，要被寄走啦！"}};
 static void EndRail(){
  if(company!=null)foreach(var p in company){p.visit=null;p.lean=0;p.Invalidate();}
  company=null;railNext=Time+rng.Next(13000,24001);
 }
 bool Meet(int action,Yaya chosen=null){
  if(!OnSill||walking)return false;
  var group=Array.FindAll(pets,p=>p.ledge==ledge&&p.OnSill&&!p.walking);
  Array.Sort(group,(a,b)=>a.rank-b.rank);
  if(action!=2&&group.Length<2)return false;
  if(action==1){
   var peers=Array.FindAll(group,p=>Math.Abs(p.rank-rank)==1&&(chosen==null||p==chosen));
   if(peers.Length==0)return false;
   var mate=peers[rng.Next(peers.Length)];
   group=rank<mate.rank?new[]{this,mate}:new[]{mate,this};
  }
  Rectangle w;if(!ReadWindow(ledge,out w))return false;
  if(action==2){
   int min=0,max=w.Width-Width;
   foreach(var p in pets)if(p!=this&&p.Visible&&p.ledge==ledge){
    if(p.rank<rank)min=Math.Max(min,p.offset+p.Width+Space);
    else max=Math.Min(max,p.offset-Width-Space);
   }
   int a=offset-min,b=max-offset;
   if(Math.Max(a,b)<10)return false;
   int sign=(a<10||b>=10&&rng.Next(2)==1)?1:-1;
   visit=offset+sign*Math.Min(sign>0?b:a,rng.Next(28,123));
   stride=2.2+rng.NextDouble()*2.2;group=new[]{this};
  }
  if(action==1){
   var l=group[0];var r=group[1];
   int half=Math.Max(0,(r.offset-l.offset-l.Width-Space)/2);
   l.visit=l.offset+half;r.visit=l.visit+l.Width+Space;
  }
  company=group;meeting=ledge;railingAction=action;railLine=0;railDue=Time;railTimeout=Time+23000;
  topic=(topic+rng.Next(1,topics.Length))%topics.Length;
  return true;
 }
 static bool RailSocial(){
  if(company==null){
   if(Time<railNext||Time<cool||quiet||bubble!=null&&bubble.Visible)return false;
   var ready=Array.FindAll(pets,p=>p.OnSill&&!p.walking);
   if(ready.Length==0)return false;
   int start=rng.Next(ready.Length);
   for(int k=0;k<3;k++){
    int act=(sequence+k)%3;
    for(int j=0;j<ready.Length;j++){
     var p=ready[(start+j)%ready.Length];
     if(act==2?!p.roam:!social||act==0&&!speech)continue;
     if(p.Meet(act)){sequence=(act+1)%3;return true;}
    }
   }
   railNext=Time+4000;return false;
  }
  if(Time>railTimeout||Array.Exists(company,p=>!p.OnSill||p.ledge!=meeting)){
   EndRail();return false;
  }
  if(Time<railDue)return true;
  if(railLine==0&&Array.Exists(company,p=>p.StillMoving))return true;
  if(railingAction==2){
   if(railLine++==0)railDue=Time+rng.Next(1900,4300);
   else EndRail();
   return true;
  }
  if(railLine==company.Length){EndRail();return true;}
  if(railingAction==1&&railLine==0){
   company[0].lean=1;company[1].lean=-1;
   foreach(var p in company)p.Reward(1,"安心");
  }
  var who=company[railLine];
  who.Say(railingAction==1?who.HugLine():topics[topic][railLine]);
  railLine++;railDue=Time+2480;return true;
 }
 static void Dismiss(Yaya p){
  hidden.Remove(p);p.Release();p.pending=-1;p.Hide();p.Play(0);
 }
 void OnlyMe(){
  StopPair();foreach(var p in pets)if(p!=this)Dismiss(p);
  Save();
 }
 void SillMenu(ContextMenuStrip menu){
  var play=new ToolStripMenuItem("窗沿活动");
  menu.Items.Insert(0,play);
  string[] labels={"坐着聊天","和邻座贴贴","沿窗走走"};
  for(int i=0;i<3;i++){int n=i;play.DropDownItems.Add(labels[i],null,delegate{
   StopPair();if(!Meet(n))Say(n==2?"这里有点挤，挪不开啦。":"等邻座坐好再一起玩吧～");
  });}
  menu.Opening+=delegate{play.Enabled=OnSill&&!walking;};
  menu.Items.Add("只留我 · "+Text,null,delegate{OnlyMe();});
  menu.Items.Add("关闭"+Text,null,delegate{StopPair();Dismiss(this);Save();});
 }
 static void TrayFriends(ContextMenuStrip menu){
  var roles=new ToolStripMenuItem("显示 / 关闭角色");menu.Items.Add(roles);
  foreach(var pet in pets){
   var p=pet;var item=new ToolStripMenuItem(p.Text);roles.DropDownItems.Add(item);
   menu.Opening+=delegate{item.Checked=p.Visible||hidden.Contains(p);};
   item.Click+=delegate{
    StopPair();if(p.Visible||hidden.Contains(p))Dismiss(p);
    else{p.Touch();p.Fit();p.Show();p.Play(0);if(paused){hidden.Add(p);p.Hide();}}
    Save();
   };
  }
 }
}
