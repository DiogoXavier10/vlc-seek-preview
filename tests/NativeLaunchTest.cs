using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

class NativeLaunchTest {
    [DllImport("kernel32")] static extern IntPtr GetConsoleWindow();
    [DllImport("kernel32", CharSet=CharSet.Unicode)] static extern bool SetDllDirectory(string dir);
    [DllImport("libvlc")] static extern IntPtr libvlc_new(int count, string[] options);
    [DllImport("libvlc")] static extern IntPtr libvlc_media_discoverer_new(IntPtr instance, string name);
    [DllImport("libvlc")] static extern int libvlc_media_discoverer_start(IntPtr module);
    [DllImport("libvlc")] static extern void libvlc_media_discoverer_release(IntPtr module);
    [DllImport("libvlc")] static extern void libvlc_release(IntPtr instance);

    static int Main(string[] args) {
        string folder = AppDomain.CurrentDomain.BaseDirectory;
        string result = Path.Combine(folder, "probe.txt");
        if (args.Length == 0) {
            File.WriteAllText(result, GetConsoleWindow()==IntPtr.Zero ? "OK" : "Console attached");
            return 0;
        }
        SetDllDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"VideoLAN\VLC"));
        IntPtr instance = libvlc_new(2, new[]{"--ignore-config","--no-plugins-cache"});
        if (instance == IntPtr.Zero) return 1;
        IntPtr module = libvlc_media_discoverer_new(instance, "seekpreview");
        if (module == IntPtr.Zero) return 2;
        int status = libvlc_media_discoverer_start(module);
        libvlc_media_discoverer_release(module);
        libvlc_release(instance);
        if (status != 0) return 3;
        for (int i=0; i<100 && !File.Exists(result); i++) Thread.Sleep(50);
        return File.Exists(result) && File.ReadAllText(result)=="OK" ? 0 : 4;
    }
}
