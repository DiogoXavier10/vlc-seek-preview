using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

internal static class Startup {
    internal const string Entry = "luaintf{intf=SeekPreviewStartup}";

    internal static string Configure(string text, bool install) {
        string newline = text.Contains("\r\n") ? "\r\n" : "\n";
        var lines = new List<string>(Regex.Split(text, "\r?\n"));
        int setting = -1, placeholder = -1, core = -1;
        for (int i=0; i<lines.Count; ++i) {
            if (lines[i].StartsWith("[core]")) core=i;
            if (lines[i].StartsWith("#extraintf=")) placeholder=i;
            if (lines[i].StartsWith("extraintf=")) setting=i;
        }
        if (setting < 0 && !install) return text;
        var values = new List<string>();
        if (setting >= 0) {
            foreach (string value in lines[setting].Substring("extraintf=".Length).Split(':'))
                if (value.Length>0 && value!=Entry) values.Add(value);
        }
        if (install) values.Add(Entry);
        string line = "extraintf="+string.Join(":",values);
        if (setting >= 0) lines[setting]=line;
        else if (placeholder >= 0) lines.Insert(placeholder+1,line);
        else if (core >= 0) lines.Insert(core+1,line);
        else return text+newline+"[core]"+newline+line+newline;
        return string.Join(newline,lines);
    }

    internal static int Apply(string root, bool install) {
        try {
            string path=Path.Combine(root,"vlcrc");
            string folder=Path.Combine(root,"SeekPreview");
            Directory.CreateDirectory(folder);
            bool exists=File.Exists(path);
            string before=exists ? File.ReadAllText(path,new UTF8Encoding(false,true)) : "";
            string after=Configure(before,install);
            if (before==after) return 0;
            string backup=Path.Combine(folder,"vlcrc.before-startup");
            if (exists && !File.Exists(backup)) File.Copy(path,backup);
            string tmp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
            try {
                File.WriteAllText(tmp,after,new UTF8Encoding(true));
                if (exists) File.Replace(tmp,path,null);
                else File.Move(tmp,path);
            } finally { if (File.Exists(tmp)) File.Delete(tmp); }
            return 0;
        } catch (Exception) { return 1; }
    }
}
