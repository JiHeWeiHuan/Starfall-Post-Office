using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Yaya {
 static List<Furniture> furniture=new List<Furniture>();
 static string[] kinds={"莓果沙发","星星床","花园长椅"};
 class Furniture:Form{
  public int kind;Point grab;
  protected override bool ShowWithoutActivation{get{return true;}}
  public Furniture(int n,Point at){
   kind=n;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
   BackColor=TransparencyKey=Color.Magenta;TopMost=true;ShowInTaskbar=false;DoubleBuffered=true;
   Size=new Size(192,96);Location=at;Text=kinds[n];Limit();
   MouseDown+=delegate(object o,MouseEventArgs e){grab=e.Location;};
   MouseMove+=delegate(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left)Location=new Point(Left+e.X-grab.X,Top+e.Y-grab.Y);};
   MouseUp+=delegate{Limit();Save();};
   var menu=ContextMenuStrip=new ContextMenuStrip();
   foreach(var p in pets){var friend=p;menu.Items.Add("邀请"+p.Text,null,delegate{friend.Show();friend.Sit(this);});}
   menu.Items.Add("收起家具",null,delegate{Close();});
   FormClosed+=delegate{furniture.Remove(this);};
   furniture.Add(this);Show();
  }
  void Limit(){var r=Screen.FromControl(this).WorkingArea;Left=Clamp(Left,r.Left,r.Right-Width);Top=Clamp(Top,r.Top,r.Bottom-Height);}
  protected override void OnPaint(PaintEventArgs e){
   int u=Width/32;var g=e.Graphics;
   Color dk=Color.FromArgb(73,48,78),a=kind==0?Color.PaleVioletRed:kind==1?Color.SlateBlue:Color.Sienna;
   Color b=kind==0?Color.LightPink:kind==1?Color.LightSteelBlue:Color.BurlyWood;
   Action<int,int,int,int,Color> box=(x,y,w,h,c)=>{using(var br=new SolidBrush(c))g.FillRectangle(br,x*u,y*u,w*u,h*u);};
   for(int x=3;x<30;x+=24)box(x,12,2,4,dk);
   box(2,1,28,12,dk);box(3,2,26,9,a);box(4,2,24,5,b);
   box(1,8,30,5,dk);box(2,9,28,3,b);box(2,9,28,1,Color.AntiqueWhite);
   if(kind==2){box(3,4,26,1,dk);box(3,7,26,1,dk);}
   else for(int x=0;x<29;x+=28){box(x,6,4,7,dk);box(x+1,7,2,5,a);}
   for(int x=6;x<29;x+=9){box(x,3,1,3,Color.White);box(x-1,4,3,1,kind==1?Color.Gold:Color.White);}
   if(kind==1){box(5,6,8,3,Color.White);box(13,7,15,4,Color.Lavender);}
  }
 }
 static void Pixels(Graphics g,int x,int y,int w,int h,Color c){using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
 void Render(Graphics g){
  var atlas=snow?yuki:cat?mio:sheet;int beat=(int)(Time/145%2);
  bool dangling=down&&drag||fall;
  bool sit=Seated&&!climbing&&mode==0;
  bool hug=phase==6&&(this==anchor||this==guest);
  int row=dangling||climbing||hug?0:mode;
  int f=row==mode?frame:0;
  if(dangling||climbing||hug)f=0;
  int bottom=dangling||sit||climbing?20:24;
  int shift=lean!=0?lean*2:dangling?beat*2-1:hug?(Left<otherPartner().Left?1:-1):0;
  int dy=dangling?1:0;
  Squeeze(g);g.ScaleTransform(Width/24f,Height/24f);
  g.DrawImage(atlas,new Rectangle(shift,dy,24,bottom),new Rectangle(f*24,row*24,24,bottom),GraphicsUnit.Pixel);
  Color ink=Color.FromArgb(65,45,75),cloth=snow?Color.Lavender:cat?Color.LightSkyBlue:Color.LightGreen;
  if(bottom==20){
   for(int j=0;j<2;j++){int x=7+6*j+shift,y=19+((beat+j)%2);
    Pixels(g,x,19,4,3,ink);Pixels(g,x+1,19,2,2,Color.MistyRose);
    Pixels(g,x+(sit?j*2-1:0),y+1,4,3,ink);Pixels(g,x+1+(sit?j*2-1:0),y+1,2,2,cloth);}
  }
  if(dangling||hug||climbing){
   for(int j=0;j<2;j++){
    int x=j==0?2:17,y=hug?15+beat:climbing?8+7*((beat+j)%2):12+3*((beat+j)%2);
    if(climbing){x=rightRail?1+j*3:15+j*3;}
    if(hug){x+=Left<otherPartner().Left?2:-2;if(game==3)continue;}
    Pixels(g,x,y,5,5,ink);Pixels(g,x+1,y+1,3,3,cloth);Pixels(g,x+1,y+1,3,2,Color.Bisque);Pixels(g,x+2,y+1,1,1,Color.LightPink);
   }
  }
  if(gaze&&row==0&&!dangling&&!climbing&&!hug){
   int y=snow?11:cat?10:12;
   foreach(int x in snow?new[]{7,15}:cat?new[]{8,15}:new[]{9,14}){
    int yy=y;
    for(;yy<y+3;yy++){var c=atlas.GetPixel(f*24+x,yy);if(c.R<110&&c.B<150)break;}
    if(yy>=y+3||f==10||(!cat&&f==6))continue;
    Pixels(g,x+lookX,yy+1+Math.Max(0,lookY),1,1,ink);
    Pixels(g,x+lookX,yy+Math.Min(0,lookY),1,1,Color.White);
   }
  }
  if((lean!=0||hug||Time<reaction)&&!dangling&&!climbing&&mode!=3){
   int x=lean!=0?(lean>0?18:1):hug?(Left<otherPartner().Left?18:1):1,y=1+beat;
   Pixels(g,x,y,2,2,Color.HotPink);Pixels(g,x+3,y,2,2,Color.HotPink);
   Pixels(g,x+1,y+1,3,2,Color.HotPink);Pixels(g,x+2,y+3,1,1,Color.HotPink);
  }
 }
 Yaya otherPartner(){return this==anchor?guest:anchor;}
}
