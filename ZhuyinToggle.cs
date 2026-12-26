using System;
using System.IO.MemoryMappedFiles;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("微軟注音繁簡切換")]
[assembly: AssemblyDescription("切換微軟注音的繁體與簡體中文輸出")]
[assembly: AssemblyProduct("ZhuyinToggle")]
[assembly: AssemblyVersion("1.1.1.0")]

internal static class ZhuyinToggle
{
    const string KeyPath = @"Software\Microsoft\IME\15.0\IMETC";
    const string Setting = "Enable Simplified Chinese Output";
    const string Instance = @"Local\ZhuyinToggle.59E4C788";
    const string Traditional = "0x00000000", Simplified = "0x00000001";

    [DllImport("user32.dll")]
    static extern bool SetProcessDpiAwarenessContext(IntPtr context);

    static bool Apply(string command)
    {
        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(KeyPath, command != "--status"))
        {
            if (key == null || key.GetValue(Setting) == null)
                throw new InvalidOperationException("找不到微軟注音的繁簡設定");
            string oldValue = key.GetValue(Setting) as string;
            if (key.GetValueKind(Setting) != RegistryValueKind.String ||
                (oldValue != Traditional && oldValue != Simplified))
                throw new InvalidOperationException("設定格式不符，未變更");
            string newValue;
            switch (command)
            {
                case "": newValue = oldValue == Traditional ? Simplified : Traditional; break;
                case "--status": newValue = oldValue; break;
                case "--traditional": newValue = Traditional; break;
                case "--simplified": newValue = Simplified; break;
                default: throw new InvalidOperationException("參數錯誤，未變更");
            }
            if (oldValue != newValue)
                key.SetValue(Setting, newValue, RegistryValueKind.String);
            if ((key.GetValue(Setting) as string) != newValue)
                throw new InvalidOperationException("無法確認切換結果");
            if (newValue != oldValue) Notice.RefreshInput();
            return newValue == Simplified;
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            SetProcessDpiAwarenessContext(new IntPtr(-4));
            string command = args.Length == 0 ? "" :
                args.Length == 1 && args[0].Length != 0 ? args[0].ToLowerInvariant() : "?";
            // Keep only the newest notification if the button is pressed again.
            using (var mutex = new Mutex(false, Instance + ".lock"))
            using (var map = MemoryMappedFile.CreateOrOpen(Instance + ".notice", 8))
            using (var view = map.CreateViewAccessor(0, 8))
            {
                bool ownsLock = false, simplified = false;
                long token = 0;
                string error = null;
                try
                {
                    try { ownsLock = mutex.WaitOne(1800); }
                    catch (AbandonedMutexException) { ownsLock = true; }
                    if (!ownsLock) throw new InvalidOperationException("切換忙碌中，請再試一次");
                    token = view.ReadInt64(0) + 1;
                    view.Write(0, token);
                    simplified = Apply(command);
                }
                catch (InvalidOperationException ex) { error = ex.Message; }
                catch (UnauthorizedAccessException) { error = "無權存取微軟注音設定"; }
                catch (SecurityException) { error = "無權存取微軟注音設定"; }
                catch (Exception) { error = "無法讀寫微軟注音設定"; }
                finally { if (ownsLock) mutex.ReleaseMutex(); }
                Func<bool> current = delegate { return token == 0 || token == view.ReadInt64(0); };
                if (current())
                    Notice.ShowMode(simplified, error, current);
                return error == null ? 0 : 1;
            }
        }
        catch (Exception)
        {
            MessageBox.Show("請到微軟注音的「一般」設定確認目前的輸出字元類型。", "無法確認繁簡切換狀態",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return 2;
        }
    }
}
