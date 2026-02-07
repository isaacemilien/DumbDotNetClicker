namespace DumbDotNetClicker;

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class Program
{
    static bool clicking = false;
    static Timer clickTimer;
    static IntPtr hookId;
    static LowLevelMouseProc proc = HookCallback;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        clickTimer = new Timer { Interval = 50 }; 
        clickTimer.Tick += (s, e) => LeftClick();

        hookId = SetHook(proc);
        Application.Run(new Form { ShowInTaskbar = false, WindowState = FormWindowState.Minimized });
        UnhookWindowsHookEx(hookId);
    }

    static void LeftClick()
    {
        mouse_event(0x02, 0, 0, 0, UIntPtr.Zero); 
        mouse_event(0x04, 0, 0, 0, UIntPtr.Zero);
    }

    static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0 && wParam == (IntPtr)0x0207) 
        {
            clicking = !clicking;
            if (clicking) clickTimer.Start();
            else clickTimer.Stop();
        }
        return CallNextHookEx(hookId, nCode, wParam, lParam);
    }

    static IntPtr SetHook(LowLevelMouseProc proc)
    {
        using (Process curProcess = Process.GetCurrentProcess())
        using (ProcessModule curModule = curProcess.MainModule)
        {
            return SetWindowsHookEx(14, proc,
                GetModuleHandle(curModule.ModuleName), 0);
        }
    }

    delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll")]
    static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    static extern IntPtr GetModuleHandle(string lpModuleName);

    [DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);
}

