// Copyright (C) 2026 D4RKBYT3X
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Windows.Threading;
using System.Diagnostics;
using System.Management;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using W=System.Windows;
using Path=System.IO.Path;
using Brush=System.Windows.Media.Brush;

public class Prefs {
 public string Game="",Profile="Equilibrado",Res="1920x1080",Rain="Original",Rate="30";
 public string Timing="Padrão", Vram="Automático";
 [XmlElement("Cache")] public string CacheSetting="Cache";
 [XmlIgnore] public string Cache {
  get {return string.IsNullOrWhiteSpace(CacheSetting)||CacheSetting=="Cache"?DefaultCache:CacheSetting;}
  set {CacheSetting=string.Equals(value,DefaultCache,StringComparison.OrdinalIgnoreCase)?"Cache":value;}
 }
 static string DefaultCache {get{return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Cache");}}
}
partial class Xenon:Window {
 static string root=AppDomain.CurrentDomain.BaseDirectory,ini=Path.Combine(root,"Xenon.xml"),gameName="game_scarlett_master.exe";
 static string Local(string name){return Path.Combine(root,name);}
 static Prefs defaults(){
  var p=new Prefs();
  foreach(var f in new[]{Local("../"+gameName),Local(gameName)})if(File.Exists(f)){p.Game=Path.GetFullPath(f);break;}
  p.Cache=Local("Cache");
  if(!File.Exists(Local(@"DLSS-Teste\nvngx_dlss.dll")))p.Profile="Nativo";
  return p;
 }
 Prefs p=defaults();
 static XmlSerializer xml=new XmlSerializer(typeof(Prefs));
 static Brush B(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
 static LinearGradientBrush Grad(string a,string b,double angle=0){return new LinearGradientBrush(((SolidColorBrush)B(a)).Color,((SolidColorBrush)B(b)).Color,angle);}
 static string dim="#A4ABC5",white="#F5F6FF",blue="#72C6FF",card="#151729";
 static void Pos(Canvas c,FrameworkElement o,double x,double y){c.Children.Add(o);Canvas.SetLeft(o,x);Canvas.SetTop(o,y);}
 static TextBlock Txt(Canvas c,string s,double x,double y,double sz,string col="#F5F6FF",bool heavy=false){
 var t=new TextBlock{Text=s,FontFamily=new FontFamily("Segoe UI"),FontSize=sz,Foreground=B(col),FontWeight=heavy?FontWeights.SemiBold:FontWeights.Normal,TextTrimming=TextTrimming.CharacterEllipsis};Pos(c,t,x,y);return t;}
 static Border Box(Canvas c,double x,double y,double w,double h,Brush fill,int r=12){
 var b=new Border{Background=fill,Width=w,Height=h,CornerRadius=new CornerRadius(r)};Pos(c,b,x,y);return b;}
 static Button Btn(Canvas c,string text,double x,double y,double w,double h,Action click,bool primary=false){
 var b=new Button{Content=text,Width=w,Height=h,Background=primary?Grad("#3161F4","#7841DF"):B("#242840"),Foreground=B(white),FontWeight=FontWeights.SemiBold,FontSize=primary?19:14,Cursor=Cursors.Hand};
 var f=new FrameworkElementFactory(typeof(Border));f.SetValue(Border.CornerRadiusProperty,new CornerRadius(9));f.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 var label=new FrameworkElementFactory(typeof(ContentPresenter));label.SetValue(HorizontalAlignmentProperty,HorizontalAlignment.Center);label.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(label);
 b.Template=new ControlTemplate(typeof(Button)){VisualTree=f};b.MouseEnter+=(s,e)=>{b.Opacity=.78;};b.MouseLeave+=(s,e)=>{b.Opacity=1;};b.Click+=(s,e)=>{try{click();}catch(Exception err){MessageBox.Show(err.Message,"XENON");}};Pos(c,b,x,y);return b;}
 static void Shape(Canvas c,string d,Brush fill){c.Children.Add(new System.Windows.Shapes.Path{Data=Geometry.Parse(d),Fill=fill});}
 static void Logo(Canvas c){
 Shape(c,"M 0,0 L 12,0 39,36 27,36 Z M 27,0 L 39,0 25,18 19,10 Z M 0,36 L 14,18 20,26 12,36 Z",Grad("#55DBFF","#9953FF",45));}
 static DrawingImage Art(){
 var g=new DrawingGroup();var random=new Random(731);
 using(var dc=g.Open()){
 Action<double,double,double,double,Brush> rect=(x,y,w,h,b)=>dc.DrawRectangle(b,null,new Rect(x,y,w,h));
 dc.PushClip(new RectangleGeometry(new Rect(0,0,936,294),16,16));
 var sky=Grad("#101B52","#FA78AE",90);sky.GradientStops.Add(new GradientStop(Color.FromRgb(93,55,183),.32));sky.GradientStops.Add(new GradientStop(Color.FromRgb(255,140,144),.73));
 rect(0,0,936,294,sky);
 for(int i=0;i<110;i++)rect(random.Next(370,936),random.Next(4,142),1.25,1.25,B("#77E4ECFF"));
 dc.DrawEllipse(new RadialGradientBrush(Color.FromArgb(145,255,145,149),Colors.Transparent),null,new Point(685,131),180,180);
 dc.PushClip(new EllipseGeometry(new Point(685,133),91,91));
 rect(590,41,190,184,Grad("#FFF0B2","#FF598D",90));
 for(int i=0;i<10;i++)rect(590,100+i*12,190,1+i*.52,B("#C2794ABC"));
 dc.Pop();
 for(int j=0;j<3;j++){
 for(int x=318;x<947;){
 int w=random.Next(10,34),h=random.Next(18,103-j*12);if(Math.Abs(x-685)<80)h/=2;
 if(x>767&&x<804)h+=59;
 int y=217-h;var wall=B(new[]{"#8362B2","#392D7C","#13183F"}[j]);
 rect(x,y,w,h,wall);rect(x,y,2,h,B("#5968A3FF"));
 if(random.Next(3)==0){rect(x+3,y-5,w-6,6,wall);rect(x+w/2,y-23,1,23,wall);}
 for(int u=x+4;u<x+w-2;u+=5)for(int v=y+5;v<215;v+=7)if(random.Next(5)==0)rect(u,v,2,2,B(random.Next(3)==1?"#C9FF97B4":"#AD81C5FF"));
 x+=w+random.Next(1,6);
 }}
 rect(0,215,936,79,Grad("#503993","#101737",90));
 for(int i=0;i<750;i++){int x=random.Next(360,930);rect(x,random.Next(216,294),random.Next(2,32),random.Next(1,3),B(Math.Abs(x-672)<56?"#80FF90B3":"#53617BFD"));}
 var ink=B("#0A1030");
 for(int i=0;i<10;i++)rect(370+i*61,212,4,9,ink);
 rect(340,210,600,4,ink);
 foreach(var a in new[]{new[]{895,54,238},new[]{514,126,135},new[]{818,153,150}}){
 double x=a[0],y=a[1],k=a[2]/230.0;
 dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new ScaleTransform(k,k));
 dc.DrawGeometry(ink,null,Geometry.Parse("M -2,0 Q -21,108 34,255 L 53,255 Q -13,94 3,0 Z"));
 for(int j=0;j<12;j++){
 double angle=j*30+random.Next(-8,9),len=random.Next(69,120);
 dc.PushTransform(new RotateTransform(angle));
 dc.DrawGeometry(ink,null,Geometry.Parse("M 0,0 Q 49,-31 113,6 Q 42,-13 0,4 Z"));
 for(int n=1;n<23;n++){double t=n/24.0,xx=t*len,yy=-40*t*(1-t)+6*t;
 dc.DrawLine(new Pen(ink,3.4*(1-t)+1),new Point(xx,yy-2),new Point(xx+15,yy+Math.Sin(t*3.14)*random.Next(8,24)));}
 dc.Pop();}
 dc.Pop();dc.Pop();}
 var shade=Grad("#10132B","#0010132B");shade.GradientStops.Add(new GradientStop(Color.FromRgb(16,19,43),.30));shade.GradientStops.Add(new GradientStop(Color.FromArgb(0,16,19,43),.69));
 rect(0,0,936,294,shade);dc.Pop();
 }
 g.Freeze();return new DrawingImage(g);
 }
 Canvas screen=new Canvas{Width=1000,Height=730,Background=B("#0C0E1B")},body=new Canvas{Width=1000,Height=585};
 Button[] tabs=new Button[3];TextBlock hw,status;string hardware="Identificando hardware…";int page;
 Process proc;StreamWriter log;object gate=new object();bool testing;
 void Save(){
 var tmp=ini+".tmp";using(var f=File.Create(tmp))xml.Serialize(f,p);
 if(File.Exists(ini))File.Replace(tmp,ini,null);else File.Move(tmp,ini);
 }
 void ShowPage(int idx){
 page=idx;body.Children.Clear();
 for(int i=0;i<3;i++){tabs[i].Background=B(i==idx?"#232844":"#0C0E1B");tabs[i].Foreground=B(i==idx?white:dim);}
 if(idx==0)Home();else if(idx==1)Settings();else ControlsPage();
 }
 static ImageSource art=Art();
 TextBlock sessionText,fpsText,msText;
 string fps="—",ms="—"; long sampleAt;
 static readonly Regex sample=new Regex(@"larp_gpu::host:\s+([0-9]{1,5}(?:\.[0-9]+)?) fps,\s*([0-9]{1,6}(?:\.[0-9]+)?) ms/frame",RegexOptions.CultureInvariant);
 static readonly Regex ansi=new Regex(@"\x1B\[[0-9;]*m");
 TextBlock gpuLine,vramLine,frameTail;
 string gpuStatus="GPU —    •    — °C",gpuMem="VRAM da placa   —";
 long tailAt;string tail="";
 static readonly Regex frameStats=new Regex(@"times between presents over \d+ frames:.*?99th ([\d.]+), longest");
 static class Nvidia {
  [StructLayout(LayoutKind.Sequential)] struct Util { public uint gpu,mem; }
  [StructLayout(LayoutKind.Sequential)] struct Memory { public ulong total,free,used; }
  [DllImport("nvml.dll",CallingConvention=CallingConvention.Cdecl),DefaultDllImportSearchPaths(DllImportSearchPath.System32)] static extern int nvmlInit_v2();
  [DllImport("nvml.dll",CallingConvention=CallingConvention.Cdecl),DefaultDllImportSearchPaths(DllImportSearchPath.System32)] static extern int nvmlDeviceGetHandleByIndex_v2(uint i,out IntPtr h);
  [DllImport("nvml.dll",CallingConvention=CallingConvention.Cdecl),DefaultDllImportSearchPaths(DllImportSearchPath.System32)] static extern int nvmlDeviceGetTemperature(IntPtr h,uint sensor,out uint temp);
  [DllImport("nvml.dll",CallingConvention=CallingConvention.Cdecl),DefaultDllImportSearchPaths(DllImportSearchPath.System32)] static extern int nvmlDeviceGetUtilizationRates(IntPtr h,out Util u);
  [DllImport("nvml.dll",CallingConvention=CallingConvention.Cdecl),DefaultDllImportSearchPaths(DllImportSearchPath.System32)] static extern int nvmlDeviceGetMemoryInfo(IntPtr h,out Memory m);
  static IntPtr handle;static bool initialized;
  public static string[] Read(){
   try{
    if(!initialized){initialized=true;if(nvmlInit_v2()!=0||nvmlDeviceGetHandleByIndex_v2(0,out handle)!=0)handle=IntPtr.Zero;}
    if(handle!=IntPtr.Zero){
     Util u;uint temp;Memory m;
     var gpu=nvmlDeviceGetUtilizationRates(handle,out u)==0?u.gpu+"%":"—";
     var heat=nvmlDeviceGetTemperature(handle,0,out temp)==0?temp+" °C":"—";
     var mem=nvmlDeviceGetMemoryInfo(handle,out m)==0?string.Format("{0:F1} / {1:F1} GiB",m.used/1073741824.0,m.total/1073741824.0):"—";
     return new[]{"GPU "+gpu+"     •     "+heat,"VRAM da placa   "+mem};
    }
   }catch(Exception){handle=IntPtr.Zero;}
   return new[]{"Sensores indisponíveis","F9   •   Desempenho do jogo"};
  }
 }
 bool readingGpu;
 async void PollGpu(){
  if(readingGpu||page!=0||WindowState==WindowState.Minimized||!IsVisible)return;
  readingGpu=true;
  try{
   var values=await Task.Run(()=>Nvidia.Read());
   gpuStatus=values[0];gpuMem=values[1];
   if(gpuLine!=null){gpuLine.Text=gpuStatus;vramLine.Text=gpuMem;}
  }finally{readingGpu=false;}
 }
 void ReadSample(string line){
 if(line.Contains("times between presents over")){
  var q=frameStats.Match(ansi.Replace(line,""));
  if(q.Success)lock(gate){tail=q.Groups[1].Value;tailAt=Stopwatch.GetTimestamp();}
  return;
 }
 if(!line.Contains(" ms/frame"))return;
 line=ansi.Replace(line,"");
 var match=sample.Match(line);if(!match.Success)return;
 lock(gate){fps=match.Groups[1].Value;ms=match.Groups[2].Value;sampleAt=Stopwatch.GetTimestamp();}
 }
 bool attached;
 static readonly Regex windowStats=new Regex(@"\blarp\s+(\d{1,5}(?:[.,]\d+)?)\s+fps\s+(\d{1,6}(?:[.,]\d+)?)\s+ms/frame\b",RegexOptions.CultureInvariant);
 bool FromWindow(){
  try{
   proc.Refresh();
   var match=windowStats.Match(proc.MainWindowTitle);
   if(!match.Success)return false;
   double rate=double.Parse(match.Groups[1].Value.Replace(',','.'),CultureInfo.InvariantCulture);
   lock(gate){
    fps=rate.ToString("0.0",CultureInfo.InvariantCulture);
    ms=match.Groups[2].Value.Replace(',','.');
    sampleAt=Stopwatch.GetTimestamp();
   }
   return true;
  }catch(InvalidOperationException){return false;}catch(System.ComponentModel.Win32Exception){return false;}
 }
 void ReadRecent(){
 try{
 using(var stream=new FileStream(Local("Xenon.log"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
 stream.Position=Math.Max(0,stream.Length-32768);
 using(var reader=new StreamReader(stream)){
 string line;while((line=reader.ReadLine())!=null){
 if(!line.Contains(" ms/frame"))continue;line=ansi.Replace(line,"");
 DateTimeOffset when;if(line.Length>27&&DateTimeOffset.TryParse(line.Split(' ')[0],out when)&&when.UtcDateTime.Ticks>=start&&(DateTimeOffset.UtcNow-when).TotalSeconds<12)ReadSample(line);
 }}}
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 TextBlock Metric(int x,string caption,string unit,bool accent){
 var block=Box(body,x,477,310,88,accent?(Brush)Grad("#162D59","#302050"):B("#181B31"),0);
 block.CornerRadius=x==32?new CornerRadius(11,0,0,11):x==658?new CornerRadius(0,11,11,0):new CornerRadius(0);
 if(accent)Box(body,x,483,4,76,Grad("#54DAFF","#9052FF",90),2);
 Txt(body,caption,x+22,490,12,accent?blue:"#B9BCE0",true);
 var stack=new StackPanel{Orientation=Orientation.Horizontal};Pos(body,stack,x+20,505);
 var value=new TextBlock{FontFamily=new FontFamily("Segoe UI"),FontSize=34,FontWeight=FontWeights.Bold,Foreground=B(white)};stack.Children.Add(value);
 if(unit!="")stack.Children.Add(new TextBlock{Text=unit,Margin=new Thickness(6,19,0,0),FontWeight=FontWeights.SemiBold,FontSize=15,Foreground=B(accent?blue:"#B393FF")});
 block.ToolTip=unit==""?"Tempo desde a abertura do jogo":"Dados da janela do VODKA ou do registro de desempenho";
 return value;
 }
 void UpdateMetrics(long seconds){
 string a="—",b="—";
 lock(gate){if(proc!=null&&sampleAt!=0&&Stopwatch.GetTimestamp()-sampleAt<12L*Stopwatch.Frequency){a=fps;b=ms;}}
 if(fpsText!=null){fpsText.Text=a;msText.Text=b;sessionText.Text=seconds<3600?FormatTime(seconds).Substring(3):FormatTime(seconds);}
 }
 long start;
 DispatcherTimer clock=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
 static string FormatTime(long seconds){return string.Format("{0:00}:{1:00}:{2:00}",seconds/3600,seconds/60%60,seconds%60);}
 static long Stamp(Process game){return game.StartTime.ToUniversalTime().Ticks;}
 static long Elapsed(Process game,long t){
 var end=game.HasExited?game.ExitTime.ToUniversalTime():DateTime.UtcNow;
 return Math.Max(0,(end.Ticks-t)/TimeSpan.TicksPerSecond);
 }
 void RefreshTime(){
 if(frameTail!=null)lock(gate){frameTail.Text=proc!=null&&tailAt!=0&&Stopwatch.GetTimestamp()-tailAt<12L*Stopwatch.Frequency?"P99   •   "+tail+" ms":"Alterações salvas automaticamente";}
 long seconds=proc==null?0:Elapsed(proc,start);string time=FormatTime(seconds);
 if(proc!=null&&!FromWindow()&&attached&&seconds%2==0)ReadRecent();
 UpdateMetrics(seconds);
 if(proc!=null)Title="XENON   •   "+time;
 }
 void BeginTime(){lock(gate){sampleAt=0;tailAt=0;}start=Stamp(proc);RefreshTime();clock.Start();}
 void EndTime(){attached=false;clock.Stop();Title="XENON 0.7.7";closingGame=false;}
 static bool IsGame(Process child){
 try{return new[]{"vodka.exe","vodka-gotas.exe","vodka-chuva.exe"}.Any(n=>string.Equals(child.MainModule.FileName,Local(n),StringComparison.OrdinalIgnoreCase));}catch{return false;}
 }
 Button play,exitButton;
 string Engine(){return "vodka.exe";}
 static string[] RateChoices={"30 FPS","40 FPS","60 FPS","60 FPS • DLSS 2×","90 FPS • DLSS 3×","120 FPS • DLSS 4×","150 FPS • DLSS 5×","180 FPS • DLSS 6×"};
 int Multiplier(){
  for(int n=2;n<=6;n++)if(p.Rate==(30*n)+"fg")return n;
  return 1;
 }
 bool Balanced60(){return p.Profile=="Equilibrado" && p.Rate=="60";}
 bool Real60(){return p.Profile=="60 sem FG" && p.Rate=="60";}
 bool Generated(){return Multiplier()>1 && p.Profile!="Nativo" && p.Profile!="Inicial";}
 string RateLabel(){return Generated()?RateChoices[Multiplier()+1]:(Multiplier()>1?"60":p.Rate)+" FPS";}
 void ChooseRate(string value){
  int idx=Array.IndexOf(RateChoices,value);
  if(idx<0)return;
  if(p.Profile=="60 sem FG" && idx!=2)p.Profile=idx>=3?"Equilibrado":"Desempenho";
  p.Rate=idx>=3?(30*(idx-1))+"fg":value.Split(' ')[0];
  if(Multiplier()>1&&!Generated())p.Profile="Equilibrado";
 }
 void ChooseProfile(string value){
  p.Profile=value;
  if(value=="60 sem FG")p.Rate="60";
  if(Multiplier()>1&&!Generated())p.Rate="60";
 }
 void Home(){
 Box(body,32,6,936,294,Grad("#11152F","#64406E"),16);
 var photo=Box(body,444,6,524,294,new ImageBrush(art){Stretch=Stretch.UniformToFill,AlignmentY=AlignmentY.Top},16);
 var fade=Grad("#00000000","#FF000000");fade.GradientStops.Add(new GradientStop(Colors.Black,.32));photo.OpacityMask=fade;
 Txt(body,"VODKA  0.7.6    /    PT-BR",62,33,12,blue,true);
 var title=Txt(body,"Grand Theft Auto VI",60,64,43,white,true);title.FontFamily=new FontFamily("Segoe UI Semibold");
 Txt(body,p.Res.Replace("x"," × ")+"     •     "+RateLabel()+"     •     "+(Real60()?"DLSS Desempenho":p.Profile=="Inicial"?"Series S":p.Profile=="Nativo"?"TAAU":"DLSS "+p.Profile),64,136,16,dim);
 play=Btn(body,proc==null?"▶   Jogar":"Em execução",64,202,168,60,Launch,true);
 play.IsEnabled=proc==null;if(!play.IsEnabled)play.Opacity=.62;
 exitButton=Btn(body,closingGame?"Saindo…":"■   Sair do jogo",244,202,177,60,GameButton,true);
 exitButton.FontSize=17;exitButton.IsEnabled=proc!=null&&!closingGame;
 exitButton.Background=proc==null?B("#39243F"):Grad("#C43362","#A33668");
 if(proc==null)exitButton.Foreground=B("#D8B6D1");
 Btn(body,"Configurar",433,202,114,60,()=>ShowPage(1)).Background=B("#ED282A49");
 Txt(body,"Configuração rápida",32,320,20,white,true);

 Option(32,364,300,"Perfil gráfico",p.Profile,new[]{"60 sem FG","Desempenho","Equilibrado","Qualidade","Nativo","Inicial"},ChooseProfile);
 Option(350,364,300,"Meta de quadros",RateLabel(),RateChoices,ChooseRate);
 Box(body,668,364,300,96,B(card));
 Txt(body,"Placa de vídeo",684,375,14,blue,true);
 gpuLine=Txt(body,gpuStatus,684,398,17,white,true);
 vramLine=Txt(body,gpuMem,684,427,14,dim);
 gpuLine.ToolTip=vramLine.ToolTip="Primeira GPU NVIDIA • VRAM total em uso por todos os programas";
 frameTail=Txt(body,"",704,325,14,blue,true);
 fpsText=Metric(32,Generated()?"FPS BASE • SEM GERAÇÃO":"TAXA DE QUADROS","fps",true);
 msText=Metric(345,"TEMPO POR QUADRO","ms",false);
 sessionText=Metric(658,"SESSÃO","",false);RefreshTime();
 }
 string RainName(){return p.Rain=="Gotas"?"Gotas • experimental":p.Rain=="Clima"?"Clima corrigido":"Original";}
 void Option(int x,int y,int w,string label,string value,string[] values,Action<string> set){
 Box(body,x,y,w,96,B(card));Txt(body,label,x+16,y+11,14,dim);
 var b=Btn(body,value+"     ▾",x+12,y+39,w-24,43,()=>{});
 b.FontSize=16;b.Background=B("#20243D");
 b.Click+=(s,e)=>{var menu=new ContextMenu{PlacementTarget=b,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,MinWidth=w-24,Background=B("#222641"),Foreground=B(white)};
 foreach(var v in values){string chosen=v;var item=new MenuItem{Header=v,IsChecked=v==value,FontSize=15,Padding=new Thickness(8)};
 item.Click+=(a,z)=>{try{set(chosen);Save();ShowPage(page);}catch(Exception err){MessageBox.Show(err.Message);}};menu.Items.Add(item);}b.ContextMenu=menu;menu.IsOpen=true;};
 }

 string CacheLabel(){return string.Equals(p.Cache,Local("Cache"),StringComparison.OrdinalIgnoreCase)?"Cache (pasta do XENON)":p.Cache;}
 void Settings(){ Btn(body,"Verificar atualizações",757,0,211,40,()=>Updates(false));
 Txt(body,"Configurações",32,4,28,white,true);
 Option(32,57,300,"Resolução",p.Res,new[]{"1280x720","1920x1080","2560x1440"},v=>p.Res=v);
 Option(350,57,300,"Perfil gráfico",p.Profile,new[]{"60 sem FG","Desempenho","Equilibrado","Qualidade","Nativo","Inicial"},ChooseProfile);
 Option(668,57,300,"Meta de quadros",RateLabel(),RateChoices,ChooseRate);
 Txt(body,"Equilibrado a 60 FPS usa DLSS a 58%, visão a 40%, trânsito e pedestres a 50% e texturas um nível abaixo.",34,168,14,dim);
 PathRow(207,"Executável do jogo",p.Game,()=>{
 var d=new Microsoft.Win32.OpenFileDialog{Filter="Jogo|"+gameName,FileName=gameName};if(d.ShowDialog()==true){p.Game=d.FileName;Save();ShowPage(1);}});
 PathRow(306,"Cache do VODKA",CacheLabel(),()=>{
 using(var d=new System.Windows.Forms.FolderBrowserDialog{Description="Escolha uma pasta exclusiva para o cache",SelectedPath=p.Cache})if(d.ShowDialog()==System.Windows.Forms.DialogResult.OK){p.Cache=d.SelectedPath;Save();ShowPage(1);}});
 Txt(body,"Mudar a pasta pode exigir nova compilação de shaders. Os saves e o cache do DirectX ficam onde estão.",34,406,14,dim);
 Btn(body,"Restaurar padrão",32,467,174,46,()=>{if(MessageBox.Show("Restaurar as preferências do XENON? Os saves serão mantidos.","XENON",MessageBoxButton.YesNo)==MessageBoxResult.Yes){p=defaults();Save();ShowPage(1);}});
 Btn(body,"Voltar ao início",794,467,174,46,()=>ShowPage(0));
 Option(222,442,270,"Orçamento de VRAM",p.Vram,new[]{"Automático","6,2 GiB","6,5 GiB"},v=>p.Vram=v);
 Option(506,442,270,"Fluidez a 30 FPS",p.Timing,new[]{"Padrão","Listas maiores primeiro","Reflex desligado"},v=>p.Timing=v);
 Txt(body,"A VRAM é um orçamento para a próxima partida. O uso real pode variar.",34,552,14,dim);
 }
 void PathRow(int y,string title,string path,Action change){
 Box(body,32,y,936,86,B(card));Txt(body,title,50,y+12,14,blue,true);
 var t=Txt(body,path,50,y+39,15);t.Width=742;t.ToolTip=path;Btn(body,"Alterar",825,y+20,122,45,change);
 }
 void ControlsPage(){
 Txt(body,"Controles e sistema",32,4,28,white,true);
 Box(body,32,62,455,365,B(card));Box(body,505,62,463,365,B(card));
 Txt(body,"Atalhos no jogo",54,82,20,white,true);Txt(body,"Seu computador",527,82,20,white,true);
 string[] keys={"F6","F8","F9","F10","S / W"},desc={"Travar ou liberar o cursor","Centralização da câmera do veículo","Desempenho e memória","Configurações e controles","Inclinação do avião"};
 for(int i=0;i<keys.Length;i++){int y=124+i*46;Box(body,54,y,62,33,B("#283050"),6);Txt(body,keys[i],65,y+5,14,blue,true);Txt(body,desc[i],133,y+5,15);}
 Btn(body,"Editar bindings.ini",54,366,180,42,()=>Process.Start("notepad.exe","\""+Local("bindings.ini")+"\""));
 Txt(body,hardware.Replace("  •  ","\n\n"),527,135,15).Width=420;
 Txt(body,"Motor   /   "+Engine(),527,279,15,blue);
 Txt(body,"Cache   /   "+CacheLabel(),527,310,14,dim).Width=415;
 Btn(body,"Abrir pasta",527,366,146,42,()=>Process.Start("explorer.exe","\""+root.TrimEnd('\\')+"\""));
 Btn(body,"Ver registro",688,366,148,42,()=>{if(!File.Exists(Local("Xenon.log")))throw new Exception("Inicie pelo XENON para criar o registro.");Process.Start("notepad.exe","\""+Local("Xenon.log")+"\"");});
 Txt(body,"Os saves ficam na pasta Dados. Use uma instalação separada para testar.",32,490,15,blue,true);Txt(body,"Para remapear teclas, abra F10 → Controles durante a partida. O arquivo também pode ser editado com o jogo fechado.",32,453,14,dim);
 }
 ProcessStartInfo Plan(){
 if(!File.Exists(p.Game)||!Path.GetFileName(p.Game).Equals(gameName,StringComparison.OrdinalIgnoreCase))throw new Exception("Escolha "+gameName+" em Configurações.");
 if(!File.Exists(Local(Engine()))||!Directory.Exists(Local("shader-replace"))||!File.Exists(Local(@"D3D12\D3D12Core.dll")))throw new Exception("Confira o motor, a pasta de shaders e o Direct3D na pasta do XENON.");
 if(!Path.IsPathRooted(p.Cache)||!Directory.Exists(Path.GetPathRoot(p.Cache)))throw new Exception("Selecione um disco disponível para o cache.");
 var s=new ProcessStartInfo(Local(Engine()),"run \""+p.Game+"\" --execute --console series-s"){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=root,RedirectStandardOutput=true,RedirectStandardError=true};
 if(p.Vram=="6,5 GiB")s.Arguments+=" --card-budget 6656";else if(p.Vram=="6,2 GiB")s.Arguments+=" --card-budget 6342";
 var e=s.EnvironmentVariables;e["LARP_DATA_DIR"]=Local("Dados");e["LARP_MNK_BINDINGS"]=Local("bindings.ini");e["LARP_CACHE_DIR"]=p.Cache;e["LARP_FRAME_RATE"]=Generated()?"30":Multiplier()>1?"60":p.Rate;e["LARP_RESOLUTION"]=p.Res;e["LARP_FRAME_GENERATION"]="off";e.Remove("LARP_WEATHER_FIX");e.Remove("LARP_RAIN_FIX");
 if(Balanced60()){
  e["LARP_FRAME_GENERATION"]="off";
  e["LARP_DRAW_SCALE"]="0.40";e["LARP_CROWD_DENSITY"]="0.50";e["LARP_TRAFFIC_DENSITY"]="0.50";
  e["LARP_TEXTURE_DETAIL"]="1";
  e["LARP_THIN_THREADS"]="10";e["LARP_THIN_EARLY_PRIORITY"]="1";
  e["LARP_THIN_LARGEST_FIRST"]="1";
 }
 if(Real60()){
  e["LARP_FRAME_RATE"]="60";e["LARP_FRAME_GENERATION"]="off";
  e["LARP_DRAW_SCALE"]="0.50";e["LARP_CROWD_DENSITY"]="0.50";e["LARP_TRAFFIC_DENSITY"]="0.50";
  e["LARP_THIN_LARGEST_FIRST"]="1";
 }
 if(Generated()){
  var sl=Local("streamline");
  foreach(var lib in new[]{"sl.interposer.dll","sl.common.dll","sl.dlss_g.dll","sl.pcl.dll","sl.reflex.dll","nvngx_dlssg.dll"})
    if(!File.Exists(Path.Combine(sl,lib)))throw new Exception("Streamline incompleto. Selecione 60 FPS sem geração.");
  e["LARP_STREAMLINE_DIR"]=sl;
  e["LARP_FRAME_GENERATION"]=Multiplier()+"x";
  e["LARP_FRAME_GENERATOR"]="dlss";
  e["LARP_REFLEX"]="on";
 }
 if(p.Rate=="30"){
 if(p.Timing=="Listas maiores primeiro")e["LARP_THIN_LARGEST_FIRST"]="1";
 if(p.Timing=="Reflex desligado")e["LARP_REFLEX"]="off";
 }
 if(p.Profile=="Inicial"){
 foreach(string key in new[]{"LARP_UPSCALER","LARP_UPSCALER_SCALE","LARP_SHARPENING","LARP_DLSS_PATH","LARP_FRAME_GENERATION","LARP_WEATHER_FIX","LARP_RAIN_FIX"})e.Remove(key);
 if(p.Rain!="Original"){e["LARP_RAIN_FIX"]="1";e["LARP_WEATHER_FIX"]="0";}
 if(p.Rate=="30")e.Remove("LARP_FRAME_RATE");
 if(p.Res=="1920x1080")e.Remove("LARP_RESOLUTION");
 return s;
 }
 if(p.Profile=="Nativo")e["LARP_UPSCALER"]="off";
 else{
 if(!File.Exists(Local(@"DLSS-Teste\nvngx_dlss.dll")))throw new Exception("DLSS indisponível. Selecione o perfil Nativo.");
 e["LARP_DLSS_PATH"]=Local("DLSS-Teste");e["LARP_UPSCALER"]="dlss";e["LARP_UPSCALER_SCALE"]=p.Profile=="Qualidade"?"0.6666666666666666":(Real60()||p.Profile=="Desempenho")?"0.5":"0.58";e["LARP_SHARPENING"]="0.3";
 }
 return s;
 }
 long lastFlush;
 void Note(object sender,DataReceivedEventArgs a){if(a.Data==null)return;ReadSample(a.Data);lock(gate){try{if(log!=null&&log.BaseStream.Position<8*1024*1024){log.WriteLine(a.Data);long now=Stopwatch.GetTimestamp();if(now-lastFlush>=2L*Stopwatch.Frequency){log.Flush();lastFlush=now;}}}catch{}}}
 bool closingGame;
 static bool RequestExit(Func<bool> confirm,Func<bool> stillRunning,Func<bool> close){
  return confirm() && stillRunning() && close();
 }
 void GameButton(){
  var child=proc;
  if(child==null)return;
  if(closingGame||child.HasExited)return;

  bool sent=RequestExit(
   ()=>MessageBox.Show(this,"Sair do jogo agora? O progresso não salvo pode ser perdido.","XENON • Sair do jogo",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes,
   ()=>proc==child&&!child.HasExited&&IsGame(child)&&Stamp(child)==start,
   ()=>{child.Refresh();if(child.CloseMainWindow())return true;MessageBox.Show(this,"Não encontrei uma janela disponível. Aguarde o carregamento ou verifique a janela do jogo.","XENON");return false;});
  if(!sent||proc!=child)return;
  closingGame=true;ShowPage(0);
  Task.Delay(8000).ContinueWith(t=>Dispatcher.BeginInvoke(new Action(()=>{
   if(proc==child&&!child.HasExited){closingGame=false;ShowPage(page);MessageBox.Show(this,"O jogo ainda está aberto. Confira se há uma confirmação na janela dele. Nenhum processo foi forçado a fechar.","XENON");}
  })));
 }
 void AttachSession(){
  try{
   foreach(string name in new[]{"vodka","vodka-chuva","vodka-gotas"})foreach(var child in Process.GetProcessesByName(name)){
    if(!IsGame(child)||child.HasExited||child.SessionId!=Process.GetCurrentProcess().SessionId)continue;
    using(var q=new ManagementObjectSearcher("SELECT ParentProcessId FROM Win32_Process WHERE ProcessId="+child.Id))
    foreach(ManagementObject row in q.Get())using(var parent=Process.GetProcessById(Convert.ToInt32(row["ParentProcessId"]))){
     if(parent.StartTime>child.StartTime||!new[]{"Xenon.exe","Xenon-1.1.exe","Xenon-1.2.exe","Xenon-1.4.0.bak"}.Any(n=>string.Equals(parent.MainModule.FileName,Local(n),StringComparison.OrdinalIgnoreCase)))continue;
     attached=true;proc=child;BeginTime();status.Text="●   Em execução";
     Task.Run(()=>{child.WaitForExit();Dispatcher.BeginInvoke(new Action(()=>{
      if(proc!=child)return;EndTime();proc=null;closingGame=false;child.Dispose();status.Text="●   Pronto";ShowPage(0);
     }));});
     return;
    }
   }
  }catch(Exception){ /* The other session may have already ended. */ }
 }
 void Launch(){
 if(proc!=null){MessageBox.Show("O jogo já está aberto.");return;}
 foreach(var name in new[]{"vodka","vodka-chuva","vodka-gotas"})if(Process.GetProcessesByName(name).Length>0){MessageBox.Show("O VODKA já está aberto. Feche o jogo antes de iniciar outra sessão.");return;}
 var plan=Plan();Directory.CreateDirectory(p.Cache);Save();
 var child=new Process{StartInfo=plan};child.OutputDataReceived+=Note;child.ErrorDataReceived+=Note;
 log=new StreamWriter(Local("Xenon.log"),false,Encoding.UTF8,16384);
 try{child.Start();}catch{log.Dispose();log=null;throw;}
 closingGame=false;proc=child;BeginTime();child.BeginOutputReadLine();child.BeginErrorReadLine();status.Text="●   Em execução";ShowPage(0);WindowState=WindowState.Minimized;
 Task.Run(()=>{child.WaitForExit();int exit=child.ExitCode;lock(gate){log.Dispose();log=null;}
 Dispatcher.BeginInvoke(new Action(()=>{EndTime();proc=null;child.Dispose();WindowState=WindowState.Normal;Activate();ShowPage(0);status.Text="●   Pronto";if(exit!=0)MessageBox.Show("O jogo fechou com o código "+exit+". Consulte Controles → Ver registro.","XENON");}));});
 }
 static string Query(string table,string key){
 using(var q=new ManagementObjectSearcher("SELECT "+key+" FROM "+table))foreach(ManagementObject o in q.Get())return Convert.ToString(o[key]);return "Indisponível";}
 string Hardware(){
 try{return Regex.Replace(Query("Win32_Processor","Name").Replace("(R)","").Split('@')[0].Replace(" CPU "," "),@"\s+"," ").Trim()+"  •  "+Query("Win32_VideoController","Name")+"  •  "+Math.Round(Convert.ToDouble(Query("Win32_ComputerSystem","TotalPhysicalMemory"))/1073741824)+" GB RAM";}catch{return "Hardware indisponível";}}
 Xenon(bool test){
 testing=test;Title="XENON 0.7.7";WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.CanMinimize;WindowStartupLocation=WindowStartupLocation.CenterScreen;
 double scale=Math.Min(1,Math.Min(SystemParameters.WorkArea.Width/1000,(SystemParameters.WorkArea.Height-10)/730));Width=1000*scale;Height=730*scale;
 Content=new Viewbox{Child=screen};Background=B("#0C0E1B");
 try{if(File.Exists(ini))using(var f=File.OpenRead(ini))p=(Prefs)xml.Deserialize(f);}catch{p=defaults();}
 if(string.Equals(p.Cache,Local("Cache"),StringComparison.OrdinalIgnoreCase))p.CacheSetting="Cache";
 if(!File.Exists(p.Game))p.Game=defaults().Game;
 if(p.CacheSetting=="Cache")Directory.CreateDirectory(p.Cache);
 var bar=Box(screen,0,0,1000,76,Brushes.Transparent,0);bar.MouseLeftButtonDown+=(s,e)=>DragMove();
 var logo=new Canvas{Width=40,Height=40};Logo(logo);Pos(screen,logo,34,22);
 Txt(screen,"X E N O N",86,23,21,white,true).IsHitTestVisible=false;
 string[] names={"Início","Configurações","Controles"};
 for(int i=0;i<3;i++){int n=i;tabs[i]=Btn(screen,names[i],265+i*148,19,142,42,()=>ShowPage(n));}
 status=Txt(screen,File.Exists(p.Game)?"●   Pronto":"●   Configurar",746,30,14,"#76E9BD",true);
 Btn(screen,"—",884,21,39,36,()=>WindowState=WindowState.Minimized).Background=Brushes.Transparent;
 Btn(screen,"✕",933,21,39,36,Close).Background=Brushes.Transparent;
 Pos(screen,body,0,76);
 Box(screen,32,660,936,1,B("#272B41"),0);hw=Txt(screen,hardware,34,681,14,dim);hw.Width=500;
 var credit=Txt(screen,"XENON  |  dev ",550,681,14,white,true);
 credit.Measure(new Size(double.PositiveInfinity,30));
 var alias=Txt(screen,"D4RKBYT3X",550+credit.DesiredSize.Width,681,14,blue,true);
 alias.Foreground=Grad("#58D9FF","#BA85FF");
 Txt(screen,"0.7.7",873,682,13,blue,true);
 clock.Tick+=(s,e)=>RefreshTime();
 if(!testing){var sensors=new DispatcherTimer{Interval=TimeSpan.FromSeconds(3)};sensors.Tick+=(sender,ev)=>PollGpu();sensors.Start();Closed+=(sender,ev)=>sensors.Stop();Loaded+=(sender,ev)=>PollGpu();Loaded+=(s,e)=>{if(!Environment.GetCommandLineArgs().Contains("--updated")&&!Playing())Updates(true);};AttachSession();Activated+=(s,e)=>{if(proc==null){AttachSession();if(proc!=null)ShowPage(0);}};}
 ShowPage(0);
 Closing+=(s,e)=>{if(proc!=null){e.Cancel=true;WindowState=WindowState.Minimized;}};
 if(!testing)Task.Run(()=>{string h=Hardware();Dispatcher.BeginInvoke(new Action(()=>{hw.Text=hardware=h;if(page==2)ShowPage(2);}));});
 }
 void Check(){
 if(defaults().Cache!=Local("Cache")||!Directory.Exists(p.Cache))throw new Exception("Cache local");
 if(Environment.GetCommandLineArgs().Contains("--cache-only")){Save();return;}
 ShowPage(0);if(exitButton.IsEnabled||!play.IsEnabled||!sessionText.Text.EndsWith("00:00")||fpsText.Text!="—")throw new Exception("Repouso");
 int requests=0;
 Func<bool> fake=()=>{requests++;return true;};
 if(RequestExit(()=>false,()=>true,fake)||RequestExit(()=>true,()=>false,fake)||!RequestExit(()=>true,()=>true,fake)||requests!=1)throw new Exception("Saída");
 hw.Text=hardware=Hardware();
 var savedVram=p.Vram;
 foreach(string v in new[]{"Automático","6,2 GiB","6,5 GiB"}){
  p.Vram=v;string args=Plan().Arguments;
  if(v=="Automático"?args.Contains("--card-budget"):!args.EndsWith(v=="6,5 GiB"?"--card-budget 6656":"--card-budget 6342"))throw new Exception("VRAM");
 }
 p.Vram=savedVram;
 var original=p;
 var savedProfile=p.Profile;var savedTiming=p.Timing;var savedRate=p.Rate;
 ChooseRate("60 FPS • DLSS 2×");ChooseProfile("60 sem FG");
 var real=Plan().EnvironmentVariables;
 if(!Real60()||Generated()||real["LARP_UPSCALER"]!="dlss"||real["LARP_UPSCALER_SCALE"]!="0.5"||real["LARP_FRAME_RATE"]!="60"||real["LARP_FRAME_GENERATION"]!="off"||real["LARP_THIN_LARGEST_FIRST"]!="1")throw new Exception("60 sem FG");
 foreach(string key in new[]{"LARP_DRAW_SCALE","LARP_CROWD_DENSITY","LARP_TRAFFIC_DENSITY"})if(real[key]!="0.50")throw new Exception(key);
 ChooseRate("60 FPS • DLSS 2×");
 if(Real60()||!Generated()||p.Profile!="Equilibrado"||Plan().EnvironmentVariables["LARP_DRAW_SCALE"]!=Environment.GetEnvironmentVariable("LARP_DRAW_SCALE"))throw new Exception("Volta ao DLSS");
 for(int n=2;n<=6;n++){
  ChooseProfile("Nativo");ChooseRate(RateChoices[n+1]);
  var checkFg=Plan().EnvironmentVariables;
  if(Multiplier()!=n||RateLabel()!=RateChoices[n+1]||checkFg["LARP_FRAME_GENERATION"]!=n+"x"||checkFg["LARP_FRAME_RATE"]!="30"||checkFg["LARP_FRAME_GENERATOR"]!="dlss")throw new Exception("DLSS "+n);
  ChooseProfile("Inicial");if(Generated()||p.Rate!="60")throw new Exception("Perfil inicial");
 }
 ChooseProfile("Nativo");ChooseRate("60 FPS • DLSS 2×");
 var fg=Plan().EnvironmentVariables;
 if(!Generated()||fg["LARP_FRAME_RATE"]!="30"||fg["LARP_FRAME_GENERATION"]!="2x"||fg["LARP_FRAME_GENERATOR"]!="dlss"||fg["LARP_UPSCALER"]!="dlss"||fg["LARP_REFLEX"]!="on")throw new Exception("DLSS 2x");
 ChooseRate("60 FPS");var normal=Plan().EnvironmentVariables;
 if(normal["LARP_FRAME_GENERATION"]!="off"||normal["LARP_FRAME_RATE"]!="60")throw new Exception("60 FPS");
 p.Profile="Equilibrado";p.Rate=savedRate;
 foreach(var cap in new[]{"30","60"})foreach(var testMode in new[]{"Padrão","Listas maiores primeiro","Reflex desligado"}){
 p.Rate=cap;p.Timing=testMode;
 var env=Plan().EnvironmentVariables;
 if(cap=="60" && (Generated()||env["LARP_FRAME_RATE"]!="60"||env["LARP_FRAME_GENERATION"]!="off"||env["LARP_UPSCALER"]!="dlss"||env["LARP_UPSCALER_SCALE"]!="0.58"||env["LARP_THIN_THREADS"]!="10"||env["LARP_DRAW_SCALE"]!="0.40"||env["LARP_TEXTURE_DETAIL"]!="1"))throw new Exception("Equilibrado sem FG");
 if(env["LARP_DATA_DIR"]!=Local("Dados")||env["LARP_CACHE_DIR"]!=Local("Cache")||env["LARP_MNK_BINDINGS"]!=Local("bindings.ini"))throw new Exception("Pastas do XENON");
 if(env["LARP_THIN_LARGEST_FIRST"]!=(cap=="60"||testMode=="Listas maiores primeiro"?"1":Environment.GetEnvironmentVariable("LARP_THIN_LARGEST_FIRST"))
 ||env["LARP_REFLEX"]!=(cap=="30"&&testMode=="Reflex desligado"?"off":Environment.GetEnvironmentVariable("LARP_REFLEX")))throw new Exception("Fluidez");
 }
 p.Profile=savedProfile;p.Timing=savedTiming;p.Rate=savedRate;
 ReadSample("times between presents over 150 frames: median 33.3, 99th 44.5, longest 60");if(tail!="44.5")throw new Exception("P99");var sensorsNow=Nvidia.Read();gpuStatus=sensorsNow[0];gpuMem=sensorsNow[1];var rows=new List<string>{string.Join(" ",sensorsNow),hardware,"Saida: cancelamento, fim de sessao e confirmacao OK"};
 if(File.Exists(Local("Xenon.log"))){foreach(string line in File.ReadLines(Local("Xenon.log")))ReadSample(line);rows.Add("Log: "+fps+" fps, "+ms+" ms");}
 proc=Process.GetCurrentProcess();status.Text="●   Em execução";start=Stamp(proc);ShowPage(0);ReadSample("INFO larp_gpu::host: 30.0 fps, 33.3 ms/frame (");UpdateMetrics(400);if(fpsText.Text!="30.0"||msText.Text!="33.3"||sessionText.Text!="06:40")throw new Exception("Métricas");
 if(!exitButton.IsEnabled||play.IsEnabled||exitButton.Content.ToString()!="■   Sair do jogo")throw new Exception("Botão");
 screen.Measure(new Size(1000,730));screen.Arrange(new Rect(0,0,1000,730));screen.UpdateLayout();
 var preview=new RenderTargetBitmap(1000,730,96,96,PixelFormats.Pbgra32);preview.Render(screen);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(preview));using(var output=File.Create("saida.png"))png.Save(output);
 UpdateMetrics(3661);if(sessionText.Text!="01:01:01")throw new Exception("Horas");sampleAt-=13L*Stopwatch.Frequency;UpdateMetrics(400);if(fpsText.Text!="—")throw new Exception("Amostra vencida");proc.Dispose();proc=null;status.Text="●   Pronto";
 for(int i=0;i<3;i++){ShowPage(i);screen.Measure(new Size(1000,730));screen.Arrange(new Rect(0,0,1000,730));screen.UpdateLayout();
 var bitmap=new RenderTargetBitmap(1000,730,96,96,PixelFormats.Pbgra32);bitmap.Render(screen);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bitmap));using(var s=File.Create(Path.Combine(Environment.CurrentDirectory,"tela"+i+".png")))enc.Save(s);}
 using(var mem=new MemoryStream()){xml.Serialize(mem,p);mem.Position=0;p=(Prefs)xml.Deserialize(mem);}
 foreach(string rain in new[]{"Original"})foreach(string profile in new[]{"Equilibrado","Qualidade","Desempenho","Nativo","Inicial"}){
 p.Rain=rain;p.Profile=profile;var plan=Plan();if(profile=="Inicial"&&rain=="Original"&&(plan.EnvironmentVariables["LARP_UPSCALER"]!=null||plan.EnvironmentVariables["LARP_SHARPENING"]!=null||!plan.FileName.EndsWith("vodka.exe")))throw new Exception("Inicial");rows.Add(profile+" "+plan.FileName+" "+plan.EnvironmentVariables["LARP_CACHE_DIR"]+" "+plan.EnvironmentVariables["LARP_UPSCALER_SCALE"]);}
 p=original;
 if(Environment.GetCommandLineArgs().Contains("--window-test")){
  var probe=new Window{Title="Americas | larp 30 fps 33.3 ms/frame 86 draws/frame",ShowActivated=false,Opacity=0,Width=2,Height=2,Left=-5000,Top=-5000};
  try{
   probe.Show();proc=Process.GetCurrentProcess();start=Stamp(proc);ShowPage(0);
   foreach(var expected in new[]{"30.0 / 33.3","43.0 / 23.5"}){
    if(expected.StartsWith("43"))probe.Title="Americas | larp 43 fps 23.5 ms/frame 1500 draws/frame";
    sampleAt=0;RefreshTime();var actual=fpsText.Text+" / "+msText.Text;
    if(actual!=expected)throw new Exception("Janela: "+proc.MainWindowTitle+" -> "+actual);
    rows.Add("Janela OK: "+actual);
   }
  }finally{proc=null;probe.Close();}
 }
 foreach(string mode in new[]{"Original","Clima","Gotas"}){
 p.Rain=mode;var check=Plan();check.Arguments="config";
 using(var child=Process.Start(check)){var output=child.StandardOutput.ReadToEnd();child.WaitForExit();if(child.ExitCode!=0||!output.Contains(p.Cache))throw new Exception("Erro no cache de "+mode);rows.Add(mode+" OK");}}
 foreach(string name in new[]{"vodka","vodka-chuva","vodka-gotas"})foreach(var child in Process.GetProcessesByName(name)){
  if(!IsGame(child)||child.HasExited)continue;
  proc=child;start=Stamp(child);sampleAt=0;status.Text="●   Em execução";ShowPage(0);
  RefreshTime();rows.Add("Ao vivo: "+child.MainWindowTitle+" => "+fpsText.Text+" fps "+msText.Text+" ms "+sessionText.Text);
  screen.Measure(new Size(1000,730));screen.Arrange(new Rect(0,0,1000,730));screen.UpdateLayout();
  var live=new RenderTargetBitmap(1000,730,96,96,PixelFormats.Pbgra32);live.Render(screen);var encLive=new PngBitmapEncoder();encLive.Frames.Add(BitmapFrame.Create(live));using(var f=File.Create("ao-vivo.png"))encLive.Save(f);
  proc=null;child.Dispose();
 }
 File.WriteAllLines("teste-xenon.txt",rows);
 }
 [STAThread] static void Main(string[] args){
 bool test=args.Contains("--test");try{if(args.Length==2&&(args[0]=="--apply"||args[0]=="--restore")){Helper(args);return;}var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};var win=new Xenon(test);if(test){win.Check();return;}app.Run(win);}catch(Exception ex){if(test)File.WriteAllText("falha-xenon.txt",ex.ToString());else MessageBox.Show(ex.Message,"XENON");Environment.ExitCode=1;}}
}
