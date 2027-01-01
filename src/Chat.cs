using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
partial class Yaya {
 class Cloud:Form{
  public Yaya speaker;
  public long end;
  string line;
  Color edge,fill;
  int tip;
  bool above;
  protected override bool ShowWithoutActivation{get{return true;}}
  protected override CreateParams CreateParams{get{var c=base.CreateParams;c.ExStyle|=0x080800A0;return c;}}
  public Cloud(){
   FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;
   BackColor=TransparencyKey=Color.Magenta;DoubleBuffered=true;
   Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold);
  }
  public void Speak(Yaya p,string s){
   speaker=p;end=Time+2350;line=s;TopMost=p.TopMost;
   edge=p.snow?Color.FromArgb(122,116,184):p.cat?Color.FromArgb(184,85,141):Color.FromArgb(161,91,55);
   fill=p.snow?Color.Lavender:p.cat?Color.LavenderBlush:Color.Cornsilk;
   Size size=TextRenderer.MeasureText(s,Font);
   ClientSize=new Size(size.Width+32,size.Height+32);Follow();Invalidate();if(!Visible)Show();
  }
  public void Follow(){
   var p=speaker;if(p==null||!p.Visible||Time>=end){Hide();return;}
   Rectangle r=Screen.FromControl(p).WorkingArea;
   int center=p.Left+p.Width/2;
   int x=Math.Max(r.Left,Math.Min(center-Width/2,r.Right-Width));
   above=p.Top>=r.Top+Height;
   Location=new Point(x,above?p.Top-Height:p.Bottom);
   tip=Math.Max(22,Math.Min(Width-22,center-x));Invalidate();
  }
  protected override void OnPaint(PaintEventArgs e){
   int t=above?2:12,b=above?Height-12:Height-2,w=Width-3;
   var pts=new[]{new Point(10,t),new Point(above?10:tip-9,t),new Point(above?10:tip,above?t:2),new Point(above?10:tip+9,t),new Point(w-8,t),new Point(w,t+8),new Point(w,b-8),new Point(w-8,b),new Point(above?tip+9:w-8,b),new Point(above?tip:w-8,above?Height-2:b),new Point(above?tip-9:w-8,b),new Point(10,b),new Point(2,b-8),new Point(2,t+8)};
   using(var brush=new SolidBrush(fill))using(var pen=new Pen(edge,2)){e.Graphics.FillPolygon(brush,pts);e.Graphics.DrawPolygon(pen,pts);}
   TextRenderer.DrawText(e.Graphics,line,Font,new Rectangle(0,t,Width,b-t),Color.FromArgb(65,49,82),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
  }
 }
 static Cloud bubble;
 static bool speech=true;
 static int story,index;
 static long napDelay=23000;
 long awakeAt;
 void Say(string text){
  if(!speech||quiet||paused)return;
  if(bubble==null)bubble=new Cloud();
  bubble.Speak(this,text);
 }
 static string[][] scripts={
 new[]{"我的蓝发夹不见了！","最后一次在哪儿？","先看一眼我的雪花信。","信封上怎么夹着蓝发夹？","因为它也想去旅行呀！","我把它送回你耳边吧。"},
 new[]{"蘑菇帽怎么在动？","嘘，我在孵一颗星星。","让我听听……","喵！它打了个喷嚏！","其实是我藏了只小猫。","那就叫它星星吧。"},
 new[]{"今晚谁来守邮局？","我有一盏萤火灯。","我带了三条毯子。","灯怎么一闪一闪的？","萤火虫也困啦！","那就一起闭眼三秒。"},
 new[]{"有张明信片没写地址。","上面画了三双小脚印。","沿着脚印走走看？","咦，绕回桌面啦！","原来寄给今天的我们。","背面写着：辛苦啦。"},
 new[]{"雪绵，尾巴借我捂捂。","我也想暖暖手！","排队，一人三秒～"},
 new[]{"谁偷吃了草莓？","你的胡须上有颗籽。","破案啦，小馋猫。"},
 new[]{"想坐在窗边看晚霞。","我来搬长椅！","给月亮也留个座吧。"},
 new[]{"我捡到一颗纽扣。","是我邮包上的！","我带了针线，别急。"},
 new[]{"一起玩捉迷藏吧！","帽子外面露出耳朵啦。","这次只算躲好了一半。"},
 new[]{"今天的云像奶泡。","可以打包寄走吗？","我用雪花给你封口。"},
 new[]{"今天谁收到信啦？","收件人写着「我们三个」！","嘘，拆开会飘雪哦～"},
 new[]{"我的尾巴沾了什么呀？","一枚小小的邮票！","那就把你寄来我家吧 ♡"},
 new[]{"想喝草莓牛奶喵～","我带了三根吸管！","冰块就交给我啦。"},
 new[]{"绵绵，借我一片雪花～","我来把它送到春天！","好呀，记得放进保温袋。"},
 new[]{"你们听见咕噜声了吗？","是肚子饿了嘛？","是我呀……太舒服了。"}};
 static void Chorus(){
  StopPair();story=(story+1+rng.Next(scripts.Length-1))%scripts.Length;phase=4;anchor=pets[0];guest=pets[1];index=0;
  foreach(var p in pets){p.Release();p.Touch();p.Play(0);}
  Line();
 }
 static void Line(){
  var p=pets[index%3];p.Say(scripts[story][index]);p.Play(index==0?4:2);index++;until=Time+2450;
 }
 static void SocialTick(){
  if(bubble!=null&&bubble.Visible)bubble.Follow();
  foreach(var p in pets)if(p.down||p.ContextMenuStrip.Visible)return;
  SpeakContact();
  if(phase>=5){Special();return;}
  if(phase==4){
   if(Time<until)return;
   if(index<scripts[story].Length)Line();
   else{StopPair();foreach(var p in pets)p.Play(p.cat?6:2);}
   return;
  }
  if(phase!=0){PairTick();return;}
  if(RailSocial())return;
  if(quiet||!social||Time<cool)return;
  var ready=Array.FindAll(pets,p=>p.Free);
  if(ready.Length>=2)AutoEvent(ready);
 }
}
