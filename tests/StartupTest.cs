using System;
using System.IO;
class StartupTest {
 static void Main(){
  var original="[other]\r\nfoo=bar\r\n[core] # core program\r\nextraintf=http:rc\r\n";
  var folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(folder);
  string config=Path.Combine(folder,"vlcrc");
  File.WriteAllText(config,original);
  string expected=original.Replace("http:rc","http:rc:"+Startup.Entry);
  for(int n=0;n<2;n++)
   if(Startup.Apply(folder,true)!=0 || File.ReadAllText(config)!=expected) throw new Exception("Install");
  if(File.ReadAllText(Path.Combine(folder,"SeekPreview","vlcrc.before-startup"))!=original)throw new Exception("Backup");
  if(Startup.Apply(folder,false)!=0 || File.ReadAllText(config)!=original)throw new Exception("Removal");
  foreach(string text in new[]{"","[core]\n#extraintf=\n","[core]\nextraintf=\n","[core]\n"}){
   string result=Startup.Configure(text,true);
   if(!result.Contains("extraintf="+Startup.Entry) || result!=Startup.Configure(result,true))throw new Exception("Idempotence");
  }
  File.Delete(config);
  File.Delete(Path.Combine(folder,"SeekPreview","vlcrc.before-startup"));
  Directory.Delete(Path.Combine(folder,"SeekPreview"));
  Directory.Delete(folder);
  Console.WriteLine("Startup configuration tests passed.");
 }
}
