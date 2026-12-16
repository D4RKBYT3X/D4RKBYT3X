// Copyright (C) 2026 D4RKBYT3X
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Path=System.IO.Path;

partial class Xenon {
 const string Release="0.7.6", PublicKey=@"<RSAKeyValue><Modulus>sy2i28cZpNvq5jufliTSOqUN4c2Y1/9CtatTpEH3KDbzFtRiu83xwqb0Iv1IqFb29wctNGpjB6RmMMgNR+tjL9DwXQCqGE0Yarc8LJ7kUV6zmqn+fjZzdGVCbTuUM6t5Mri7ORRCGJWjkt+JqENPMY0k/U7I0Q27hprfB3GAyUwBezhmQAkh7zUT6KCWX8TIHUR8JISUd372yi/qpTt8N/CozD1KFfF1lf2aPw2vrqQK1UeMaggGeqta4RhU+Chd4OUvjxmTbSFf1nMAAM+Zg/1LhJHoYUPOx3Zw2CGp3XJf3H3btSnhWGpup2V7C2Cm8SB9KOwLD1W23MYY/wRsQOy4YYRwfA4Ez17OUuhttJp1xFvRHmJQK90klliUiqqwaKPBMnjF+O6deDprtGdEFMjmIZFhHZKJQLZRXuzWtYqJsD6xuXC9SkESzU7ika6Nlidtl2ZK1UT5JFRj/CEYdK4WkQHlFlHh8I+WJPieaetQtsIC6PdJCljYG9HTNnsF</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
 static string ExeName=Path.GetFileName(typeof(Xenon).Assembly.Location);
 static string Channel=Local("canal-xenon.txt");
 static string Store=Local("Atualizacoes");
 static string Repo(string s){
  s=Regex.Replace(s.Trim().TrimEnd('/'),"^https://github[.]com/","",RegexOptions.IgnoreCase);
  if(!Regex.IsMatch(s,@"^[A-Za-z0-9][A-Za-z0-9-]{0,38}/[A-Za-z0-9_-][A-Za-z0-9_.-]{0,99}$"))throw new Exception("Informe o endereço do repositório público no GitHub.");
  return s;
 }
 static string GetRepo(){return File.Exists(Channel)?Repo(File.ReadAllText(Channel)):"";}
 static string Hash(string file){
  using(var sha=SHA256.Create())using(var f=File.OpenRead(file))return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");
 }
 static string[] ReadRelease(string path){
  var lines=File.ReadAllLines(path);
  if(lines.Length!=2)throw new Exception("Manifesto inválido.");
  var data=Convert.FromBase64String(lines[0]);
  using(var rsa=new RSACryptoServiceProvider(new CspParameters(24))){
   rsa.PersistKeyInCsp=false;rsa.FromXmlString(PublicKey);
   if(!rsa.VerifyData(data,"SHA256",Convert.FromBase64String(lines[1])))throw new Exception("Assinatura inválida. Atualização bloqueada.");
  }
  var m=Encoding.UTF8.GetString(data).Split(new[]{'\n'},4);
  if(m.Length!=4||!Regex.IsMatch(m[0],@"^\d+\.\d+\.\d+(\.\d+)?$")||!Regex.IsMatch(m[1],"^[A-F0-9]{64}$")||!Regex.IsMatch(m[2],@"^\d{1,9}$"))throw new Exception("Versão ou tamanho inválido.");
  return m;
 }
 static async Task Fetch(string url,string dest,long limit,Action<double> progress){
  using(var h=new HttpClient()){h.Timeout=TimeSpan.FromSeconds(25);h.DefaultRequestHeaders.UserAgent.ParseAdd("Xenon/"+Release);
   using(var res=await h.GetAsync(url,HttpCompletionOption.ResponseHeadersRead)){
    res.EnsureSuccessStatusCode();
    if(res.RequestMessage.RequestUri.Scheme!="https")throw new Exception("Conexão inválida.");
    using(var src=await res.Content.ReadAsStreamAsync())using(var f=new FileStream(dest,FileMode.CreateNew,FileAccess.Write)){
     var buf=new byte[81920];int n;long total=0;
     using(var timer=new System.Threading.CancellationTokenSource(TimeSpan.FromMinutes(5)))
     using(timer.Token.Register(()=>src.Dispose())){
      while((n=await src.ReadAsync(buf,0,buf.Length,timer.Token))>0){
       total+=n;if(total>limit)throw new Exception("Arquivo maior que o esperado.");
       await f.WriteAsync(buf,0,n);if(progress!=null)progress(100.0*total/limit);
      }
     }
    }
   }
  }
 }
 static bool Playing(){return Process.GetProcessesByName("vodka").Length!=0;}
 static void SafeDir(string dir){
  Directory.CreateDirectory(dir);
  if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new Exception("Pasta redirecionada. Operação cancelada.");
 }
 static string[] Managed={"Xenon.exe","README.md","CHANGELOG.md","RELEASES.md","LICENSE"};
 static void Unpack(string zip,string dir){
  var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);long size=0;
  using(var z=ZipFile.OpenRead(zip)){
   foreach(var e in z.Entries){
    string name=e.FullName.Replace('\\','/');
    var parts=name.Split('/');
    if(parts.Length!=1||!Managed.Contains(parts[0])||parts.Any(x=>!Regex.IsMatch(x,@"^[a-zA-Z0-9_+@-][a-zA-Z0-9_+. @()-]*$")||x.EndsWith(".")||x.EndsWith(" ")||Regex.IsMatch(x,@"^(CON|PRN|AUX|NUL|COM\d|LPT\d)(\.|$)",RegexOptions.IgnoreCase))||
     !seen.Add(name)||seen.Count>20000||(size+=e.Length)>1500000000)throw new Exception("Conteúdo inválido no pacote.");
    string file=Path.Combine(dir,name);Directory.CreateDirectory(Path.GetDirectoryName(file));e.ExtractToFile(file);
   }
  }
  if(!File.Exists(Path.Combine(dir,"Xenon.exe")))throw new Exception("Launcher ausente.");
 }
 static string Target(string home,string item){return Path.Combine(home,item=="Xenon.exe"?ExeName:item);}
 static void MoveOne(string a,string b){
  if(Directory.Exists(a))Directory.Move(a,b);else File.Move(a,b);
 }
 static void Swap(string home,string stage,string backup){
  Directory.CreateDirectory(backup);
  var undo=new Stack<Action>();
  try{
   foreach(string item in Managed.Reverse()){
    var src=Path.Combine(stage,item);var dst=Target(home,item);var old=Path.Combine(backup,item);
    if(!File.Exists(src)&&!Directory.Exists(src))continue;
    if(File.Exists(dst)||Directory.Exists(dst)){
     MoveOne(dst,old);undo.Push(()=>MoveOne(old,dst));
    }
    MoveOne(src,dst);undo.Push(()=>MoveOne(dst,src));
   }
  }catch{while(undo.Count>0)undo.Pop()();throw;}
 }
 static void VerifyPackage(string job){
  var m=ReadRelease(Path.Combine(job,"xenon.txt"));string zip=Path.Combine(job,"xenon.zip");
  if(new Version(m[0])<=new Version(Release)||new FileInfo(zip).Length!=long.Parse(m[2])||Hash(zip)!=m[1])throw new Exception("Versão ou SHA-256 incorreto.");
 }
 static void Helper(string[] args){
  var job=new DirectoryInfo(root);var store=job.Parent;
  if(store==null||store.Name!="Atualizacoes"||!Regex.IsMatch(job.Name,"^[a-f0-9]{32}$"))throw new Exception("Pasta de atualização inválida.");
  var home=store.Parent.FullName;var pointer=Path.Combine(store.FullName,"anterior.txt");
  try{using(var parent=Process.GetProcessById(int.Parse(args[1])))if(!parent.WaitForExit(20000))throw new Exception("Feche o XENON e tente novamente.");}catch(ArgumentException){}
  if(Playing())throw new Exception("Feche o jogo antes de atualizar.");
  bool restore=args[0]=="--restore";
  string stage=Local("novo");
  if(restore){
   var id=File.ReadAllText(pointer);
   if(!Regex.IsMatch(id,"^[a-f0-9]{32}$"))throw new Exception("Backup inválido.");
   stage=Path.Combine(store.FullName,id,"backup");
   if(!File.Exists(Path.Combine(stage,"Xenon.exe")))throw new Exception("Backup ausente.");
  }else{
   VerifyPackage(root);Unpack(Local("xenon.zip"),stage);
  }
  Swap(home,stage,Local("backup"));
  File.WriteAllText(pointer,job.Name);
  var release=restore?null:ReadRelease(Local("xenon.txt"));
  File.AppendAllText(Path.Combine(store.FullName,"historico.txt"),DateTime.Now.ToString("g")+"  "+(restore?"Restaurada versão anterior":"Instalado XENON "+release[0]+Environment.NewLine+release[3]) +Environment.NewLine);
  Process.Start(new ProcessStartInfo(Path.Combine(home,ExeName),"--updated"){WorkingDirectory=home});
 }
 bool updating;
 string Job(){
  SafeDir(Store);var job=Path.Combine(Store,Guid.NewGuid().ToString("N"));SafeDir(job);return job;
 }
 void Handoff(string dir,bool restore){
  if(Playing()||proc!=null)throw new Exception("Salve e feche o jogo antes de continuar.");
  var helper=Path.Combine(dir,ExeName);
  File.Copy(typeof(Xenon).Assembly.Location,helper);
  Process.Start(new ProcessStartInfo(helper,(restore?"--restore ":"--apply ")+Process.GetCurrentProcess().Id){WorkingDirectory=dir,UseShellExecute=false});
  Application.Current.Dispatcher.BeginInvoke(new Action(()=>Application.Current.Shutdown()));
 }
 void Updates(bool auto){
  if(updating){if(!auto)MessageBox.Show("Consulta em andamento. Você já pode jogar.","XENON");return;}
  string repo="";
  try{repo=GetRepo();}catch{if(auto)return;}
  if(auto&&repo=="")return;
  var c=new Canvas{Width=560,Height=375,Background=B("#101326")};
  var w=new Window{Title="XENON  •  Atualizações",Owner=this,Content=c,SizeToContent=SizeToContent.WidthAndHeight,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=c.Background};
  Txt(c,"Atualizações",24,18,24,white,true);Txt(c,"Instalado   "+Release,387,27,14,blue,true);
  var msg=Txt(c,"",24,65,15,blue,true);msg.Width=510;
  var notes=new TextBox{IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Width=512,Height=126,Background=B(card),Foreground=B(white),BorderThickness=new Thickness(0),Padding=new Thickness(10),FontSize=14};
  Pos(c,notes,24,98);
  var bar=new ProgressBar{Width=512,Height=6,Foreground=B(blue),Background=B(card),BorderThickness=new Thickness(0)};Pos(c,bar,24,236);
  var input=new TextBox{Width=510,Height=30,FontSize=14,Padding=new Thickness(5),Text=repo,Background=B("#242840"),Foreground=B(white),BorderThickness=new Thickness(0),ToolTip="GitHub • usuário/repositório"};Pos(c,input,24,256);
  Button main=null,back=null,later=null;
  string job=null;string[] info=null;bool busy=false;
  Action<bool> lockUI=value=>{busy=value;main.IsEnabled=back.IsEnabled=later.IsEnabled=input.IsEnabled=!value;};
  Action check=async ()=>{
   if(updating)return;updating=true;lockUI(true);
   try{
    if(info==null){
     repo=Repo(input.Text);
     if(!auto)File.WriteAllText(Channel,repo);
     msg.Text="Consultando o GitHub…";job=Job();
     var manifest=Path.Combine(job,"xenon.txt");
     await Fetch("https://github.com/"+repo+"/releases/latest/download/xenon.txt",manifest,65536,null);
     var m=ReadRelease(manifest);
     if(new Version(m[0])<=new Version(Release)){msg.Text="Seu XENON está atualizado.";return;}
     info=m;msg.Text="Disponível   "+m[0]+"   •   "+(long.Parse(m[2])/1048576.0).ToString("0.0")+" MB";
     notes.Text=m[3];main.Content="Atualizar agora";input.IsReadOnly=true;
     if(auto&&IsVisible&&!Playing()&&proc==null){lockUI(false);input.IsEnabled=false;updating=false;w.ShowDialog();}
    }else{
     if(Playing()||proc!=null)throw new Exception("Salve e feche o jogo antes de atualizar.");
     msg.Text="Baixando atualização…";var dest=Job();
     File.Copy(Path.Combine(job,"xenon.txt"),Path.Combine(dest,"xenon.txt"));
     await Fetch("https://github.com/"+repo+"/releases/latest/download/xenon.zip",Path.Combine(dest,"xenon.zip"),long.Parse(info[2]),v=>bar.Value=v);
     msg.Text="Verificando o pacote…";await Task.Run(()=>VerifyPackage(dest));Handoff(dest,false);
    }
   }catch(Exception ex){msg.Text="Não foi possível concluir.";notes.Text=ex.Message;}
   finally{updating=false;lockUI(false);if(info!=null)input.IsEnabled=false;
    else if(job!=null){try{File.Delete(Path.Combine(job,"xenon.txt"));Directory.Delete(job);}catch(IOException){}}
   }
  };
  main=Btn(c,"Verificar atualizações",24,305,201,46,check);
  back=Btn(c,"Restaurar anterior",234,305,167,46,()=>{
   if(!File.Exists(Path.Combine(Store,"anterior.txt")))throw new Exception("Ainda não há versão anterior.");
   if(MessageBox.Show("Restaurar a versão anterior e reiniciar o XENON?","XENON",MessageBoxButton.YesNo)==MessageBoxResult.Yes)Handoff(Job(),true);
  });
  later=Btn(c,"Mais tarde",410,305,126,46,w.Close);
  w.Closing+=(s,e)=>{if(busy&&!Application.Current.Dispatcher.HasShutdownStarted)e.Cancel=true;};
  msg.Text=repo==""?"Canal de atualizações ainda não configurado":"Canal do GitHub   •   "+repo;
  var history=Path.Combine(Store,"historico.txt");
  notes.Text=repo==""?"Quando o canal oficial estiver disponível, cole o link do repositório do XENON abaixo e clique em Verificar atualizações. Você pode jogar normalmente.":"A instalação é opcional. Os saves, controles, configurações e cache ficam na pasta atual.";
  if(File.Exists(history))notes.Text+="\r\n\r\nHistórico\r\n"+File.ReadAllText(history);
  if(auto)check();else w.ShowDialog();
 }
}
