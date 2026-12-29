using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using static CombatAssistant.Native;

namespace CombatAssistant;

internal static class Native
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Rect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    public struct Point { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    public struct Msg
    {
        public IntPtr Hwnd;
        public uint Message;
        public UIntPtr WParam;
        public IntPtr LParam;
        public uint Time;
        public Point Pt;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct PaintStruct
    {
        public IntPtr Hdc;
        public int Erase;
        public Rect Paint;
        public int Restore;
        public int IncUpdate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)] public byte[] Reserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct WndClassEx
    {
        public uint Size;
        public uint Style;
        public IntPtr WndProc;
        public int ClsExtra;
        public int WndExtra;
        public IntPtr Instance;
        public IntPtr Icon;
        public IntPtr Cursor;
        public IntPtr Background;
        public char* MenuName;
        public char* ClassName;
        public IntPtr IconSm;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct ProcessEntry
    {
        public uint Size;
        public uint Usage;
        public uint ProcessID;
        public UIntPtr DefaultHeapID;
        public uint ModuleID;
        public uint Threads;
        public uint ParentProcessID;
        public int PriClassBase;
        public uint Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string ExeFile;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct ModuleEntry
    {
        public uint Size;
        public uint ModuleID;
        public uint ProcessID;
        public uint GlblcntUsage;
        public uint ProccntUsage;
        public IntPtr BaseAddr;
        public uint BaseSize;
        public IntPtr Module;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string ModuleName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string ExePath;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SharedBlock
    {
        public uint Magic;
        public uint Version;
        public uint Toggles;
        public uint Stage;
        public uint Heartbeat;
        public uint Error;
        public uint Active;
        public uint Reserved;
        public ulong Player;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetMessageW(ref Msg m, IntPtr hwnd, uint min, uint max);
    [DllImport("user32.dll")] public static extern int TranslateMessage(ref Msg m);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr DispatchMessageW(ref Msg m);
    [DllImport("user32.dll")] public static extern void PostQuitMessage(int code);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr DefWindowProcW(IntPtr hwnd, uint msg, UIntPtr w, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern unsafe ushort RegisterClassExW(WndClassEx* wc);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern unsafe IntPtr CreateWindowExW(uint exStyle, char* className, char* title, uint style, int x, int y, int w, int h, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll")] public static extern int ShowWindow(IntPtr hwnd, int cmd);
    [DllImport("user32.dll")] public static extern int UpdateWindow(IntPtr hwnd);
    [DllImport("user32.dll")] public static extern IntPtr LoadCursorW(IntPtr instance, int name);
    [DllImport("user32.dll")] public static extern IntPtr LoadImageW(IntPtr instance, IntPtr name, uint type, int cx, int cy, uint load);
    [DllImport("user32.dll")] public static extern int GetSystemMetrics(int index);
    [DllImport("user32.dll")] public static extern int AdjustWindowRectEx(ref Rect r, uint style, int menu, uint exStyle);
    [DllImport("user32.dll")] public static extern UIntPtr SetTimer(IntPtr hwnd, UIntPtr id, uint ms, IntPtr func);
    [DllImport("user32.dll")] public static extern int KillTimer(IntPtr hwnd, UIntPtr id);
    [DllImport("user32.dll")] public static extern int InvalidateRect(IntPtr hwnd, IntPtr r, int erase);
    [DllImport("user32.dll")] public static extern IntPtr BeginPaint(IntPtr hwnd, ref PaintStruct ps);
    [DllImport("user32.dll")] public static extern int EndPaint(IntPtr hwnd, ref PaintStruct ps);
    [DllImport("user32.dll")] public static extern int GetClientRect(IntPtr hwnd, ref Rect r);
    [DllImport("user32.dll")] public static extern int FillRect(IntPtr dc, ref Rect r, IntPtr brush);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern unsafe int DrawTextW(IntPtr dc, char* text, int count, ref Rect r, uint flags);
    [DllImport("user32.dll")] public static extern int SetProcessDPIAware();
    [DllImport("user32.dll")] public static extern uint GetDpiForSystem();

    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleBitmap(IntPtr dc, int w, int h);
    [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] public static extern int DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] public static extern int DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern int BitBlt(IntPtr dst, int x, int y, int w, int h, IntPtr src, int sx, int sy, uint rop);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateSolidBrush(uint color);
    [DllImport("gdi32.dll")] public static extern IntPtr CreatePen(int style, int width, uint color);
    [DllImport("gdi32.dll")] public static extern int RoundRect(IntPtr dc, int l, int t, int r, int b, int w, int h);
    [DllImport("gdi32.dll")] public static extern int Ellipse(IntPtr dc, int l, int t, int r, int b);
    [DllImport("gdi32.dll")] public static extern int SetBkMode(IntPtr dc, int mode);
    [DllImport("gdi32.dll")] public static extern uint SetTextColor(IntPtr dc, uint color);
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] public static extern unsafe IntPtr CreateFontW(int height, int width, int esc, int orient, int weight, uint italic, uint underline, uint strikeout, uint charset, uint outPrec, uint clipPrec, uint quality, uint pitch, char* face);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern unsafe IntPtr GetModuleHandleW(char* name);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandleW(string name);
    [DllImport("kernel32.dll")] public static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern int Process32FirstW(IntPtr snap, ref ProcessEntry e);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern int Process32NextW(IntPtr snap, ref ProcessEntry e);
    [DllImport("kernel32.dll")] public static extern int CloseHandle(IntPtr handle);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern int Module32FirstW(IntPtr snap, ref ModuleEntry e);
    [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(uint access, int inherit, uint pid);
    [DllImport("kernel32.dll")] public static extern int GetExitCodeProcess(IntPtr process, out uint code);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern unsafe IntPtr CreateFileMappingW(IntPtr file, IntPtr attr, uint protect, uint high, uint low, char* name);
    [DllImport("kernel32.dll")] public static extern IntPtr MapViewOfFile(IntPtr map, uint access, uint high, uint low, UIntPtr size);
    [DllImport("kernel32.dll")] public static extern IntPtr VirtualAllocEx(IntPtr process, IntPtr addr, UIntPtr size, uint type, uint protect);
    [DllImport("kernel32.dll")] public static extern int VirtualFreeEx(IntPtr process, IntPtr addr, UIntPtr size, uint type);
    [DllImport("kernel32.dll")] public static extern unsafe int WriteProcessMemory(IntPtr process, IntPtr addr, void* src, UIntPtr size, out UIntPtr written);
    [DllImport("kernel32.dll")] public static extern IntPtr CreateRemoteThread(IntPtr process, IntPtr attr, UIntPtr stack, IntPtr start, IntPtr param, uint flags, IntPtr id);
    [DllImport("kernel32.dll")] public static extern uint WaitForSingleObject(IntPtr handle, uint ms);
    [DllImport("kernel32.dll")] public static extern int GetExitCodeThread(IntPtr thread, out uint code);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi)] public static extern IntPtr GetProcAddress(IntPtr module, string name);
}

internal static class Program
{
    const string GameProcess = "PBZ.exe";
    const string WindowTitle = "Combat Assistant - Auto Block and Perfect Dodge";
    const string ClassName = "CombatAssistantWindow";
    const int TimerId = 1;
    const uint TimerMs = 1500;
    const int ClientW = 520;
    const int ClientH = 448;

    const uint WmCreate = 0x0001;
    const uint WmDestroy = 0x0002;
    const uint WmPaint = 0x000F;
    const uint WmEraseBkgnd = 0x0014;
    const uint WmTimer = 0x0113;
    const uint WmLButtonDown = 0x0201;

    const uint CsVRedraw = 0x0001;
    const uint CsHRedraw = 0x0002;
    const uint WsMinimizeBox = 0x00020000;
    const uint WsSysMenu = 0x00080000;
    const uint WsCaption = 0x00C00000;

    const int SwShow = 5;
    const uint SrcCopy = 0x00CC0020;
    const int IdcArrow = 32512;
    const int BkTransparent = 1;
    const uint Th32Process = 2;
    const uint Th32Modules = 0x18;
    const uint GameAccess = 0x1000 | 0x0002 | 0x0008 | 0x0010 | 0x0020;
    const uint StillActive = 259;
    const int IconResource = 1;
    const uint ImageIcon = 1;
    const int SmCxIcon = 11;
    const int SmCyIcon = 12;
    const int SmCxSmIcon = 49;
    const int SmCySmIcon = 50;
    const string SharedName = "Local\\CombatAssistantShared";
    const uint SharedMagic = 0x4D414343;
    const uint SharedVersion = 2;
    const uint SharedSize = 40;
    const uint FileMapAll = 0xF001F;
    const uint PageReadWrite = 0x04;
    const uint MemCommitReserve = 0x3000;
    const uint MemRelease = 0x8000;
    const int StallLimit = 4;

    const uint DtLeft = 0x0000;
    const uint DtCenter = 0x0001;
    const uint DtRight = 0x0002;
    const uint DtVCenter = 0x0004;
    const uint DtSingleLine = 0x0020;
    const uint DtNoPrefix = 0x0800;
    const uint DtEndEllipsis = 0x8000;

    enum GameState { Waiting, Denied, Failed, Linked }

    sealed class Feature
    {
        public string Key;
        public string Title;
        public string Desc;
        public bool On;
        public Feature(string key, string title, string desc, bool on) { Key = key; Title = title; Desc = desc; On = on; }
    }

    static readonly Feature[] Features =
    {
        new Feature("AutoBlock", "Auto Block", "Blocks and lands perfect parries automatically", true),
        new Feature("AutoPerfectDodge", "Auto Perfect Dodge", "Dodges at the perfect moment before a hit lands", true),
        new Feature("AutoDodge", "Auto Dodge", "Also dodges ordinary attacks. Off lets you dodge", true),
    };

    static uint Rgb(uint r, uint g, uint b) => r | (g << 8) | (b << 16);

    static readonly uint ColBg = Rgb(16, 19, 26);
    static readonly uint ColCard = Rgb(24, 28, 38);
    static readonly uint ColBorder = Rgb(42, 48, 62);
    static readonly uint ColText = Rgb(232, 236, 242);
    static readonly uint ColMuted = Rgb(136, 146, 164);
    static readonly uint ColAccent = Rgb(45, 200, 165);
    static readonly uint ColAccentDim = Rgb(30, 112, 98);
    static readonly uint ColTrackOff = Rgb(54, 60, 76);
    static readonly uint ColKnob = Rgb(244, 247, 250);
    static readonly uint ColWarning = Rgb(230, 104, 92);
    static readonly uint ColSignature = Rgb(62, 70, 88);

    static double Scale = 1.0;
    static GameState Status;
    static IntPtr GameHandle;
    static unsafe SharedBlock* Shared;
    static uint LastBeat;
    static int Stalled;
    static string PayloadDll;
    static IntPtr FontTitle, FontBody, FontSmall;

    static int Px(int v) => (int)Math.Round(v * Scale);

    static uint MainModuleSize(uint pid)
    {
        IntPtr snap = Native.CreateToolhelp32Snapshot(Th32Modules, pid);
        if (snap == new IntPtr(-1)) return 0;
        try
        {
            ModuleEntry m = default;
            m.Size = (uint)Marshal.SizeOf<ModuleEntry>();
            if (Native.Module32FirstW(snap, ref m) == 0) return 0;
            return m.BaseSize;
        }
        finally { Native.CloseHandle(snap); }
    }

    static uint FindGameProcess()
    {
        IntPtr snap = Native.CreateToolhelp32Snapshot(Th32Process, 0);
        if (snap == new IntPtr(-1)) return 0;
        try
        {
            ProcessEntry e = default;
            e.Size = (uint)Marshal.SizeOf<ProcessEntry>();
            uint best = 0, bestSize = 0;
            int ok = Native.Process32FirstW(snap, ref e);
            while (ok != 0)
            {
                if (string.Equals(e.ExeFile, GameProcess, StringComparison.OrdinalIgnoreCase))
                {
                    uint size = MainModuleSize(e.ProcessID);
                    if (size > bestSize) { best = e.ProcessID; bestSize = size; }
                }
                ok = Native.Process32NextW(snap, ref e);
            }
            return best;
        }
        finally { Native.CloseHandle(snap); }
    }

    static unsafe bool OpenShared()
    {
        fixed (char* name = SharedName)
        {
            IntPtr mapping = Native.CreateFileMappingW(new IntPtr(-1), IntPtr.Zero, PageReadWrite, 0, SharedSize, name);
            if (mapping == IntPtr.Zero) return false;
            IntPtr view = Native.MapViewOfFile(mapping, FileMapAll, 0, 0, (UIntPtr)SharedSize);
            if (view == IntPtr.Zero) return false;
            Shared = (SharedBlock*)view;
            Volatile.Write(ref Shared->Magic, SharedMagic);
            Volatile.Write(ref Shared->Version, SharedVersion);
            return true;
        }
    }

    static uint TogglesMask()
    {
        uint mask = 0;
        for (int i = 0; i < Features.Length; i++)
            if (Features[i].On) mask |= 1u << i;
        return mask;
    }

    static unsafe void SyncToggles() => Volatile.Write(ref Shared->Toggles, TogglesMask());

    static byte[] LoadPayloadBytes()
    {
        Assembly asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream("payload.dll");
        if (stream == null) return null;
        byte[] data = new byte[stream.Length];
        int off = 0;
        while (off < data.Length)
        {
            int n = stream.Read(data, off, data.Length - off);
            if (n <= 0) break;
            off += n;
        }
        return data;
    }

    static string PayloadPath()
    {
        if (PayloadDll != null) return PayloadDll;
        byte[] data = LoadPayloadBytes();
        if (data == null) return null;
        byte[] hash = SHA256.HashData(data);
        string tag = Convert.ToHexString(hash, 0, 4).ToLowerInvariant();
        string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "CombatAssistant_" + tag + ".dll");
        try { System.IO.File.WriteAllBytes(path, data); }
        catch { return null; }
        PayloadDll = path;
        return path;
    }

    static unsafe bool Inject(IntPtr process)
    {
        string path = PayloadPath();
        if (path == null) return false;
        byte[] wide = new byte[(path.Length + 1) * 2];
        System.Text.Encoding.Unicode.GetBytes(path, 0, path.Length, wide, 0);
        UIntPtr size = (UIntPtr)wide.Length;
        IntPtr remote = Native.VirtualAllocEx(process, IntPtr.Zero, size, MemCommitReserve, PageReadWrite);
        if (remote == IntPtr.Zero) return false;
        try
        {
            UIntPtr written;
            bool wrote;
            fixed (byte* src = wide)
                wrote = Native.WriteProcessMemory(process, remote, src, size, out written) != 0;
            if (!wrote || written != size) return false;
            IntPtr kernel = Native.GetModuleHandleW("kernel32.dll");
            IntPtr loader = Native.GetProcAddress(kernel, "LoadLibraryW");
            if (loader == IntPtr.Zero) return false;
            IntPtr thread = Native.CreateRemoteThread(process, IntPtr.Zero, UIntPtr.Zero, loader, remote, 0, IntPtr.Zero);
            if (thread == IntPtr.Zero) return false;
            try
            {
                if (Native.WaitForSingleObject(thread, 5000) != 0) return false;
                Native.GetExitCodeThread(thread, out uint module);
                return module != 0;
            }
            finally { Native.CloseHandle(thread); }
        }
        finally { Native.VirtualFreeEx(process, remote, UIntPtr.Zero, MemRelease); }
    }

    static unsafe void ResetLink()
    {
        Volatile.Write(ref Shared->Stage, 0);
        Volatile.Write(ref Shared->Error, 0);
        Volatile.Write(ref Shared->Heartbeat, 0);
        Volatile.Write(ref Shared->Player, 0);
        LastBeat = 0;
        Stalled = 0;
    }

    static unsafe GameState RefreshGame()
    {
        if (GameHandle != IntPtr.Zero)
        {
            Native.GetExitCodeProcess(GameHandle, out uint code);
            if (code != StillActive)
            {
                Native.CloseHandle(GameHandle);
                GameHandle = IntPtr.Zero;
                ResetLink();
            }
        }
        if (GameHandle == IntPtr.Zero)
        {
            uint pid = FindGameProcess();
            if (pid == 0) return GameState.Waiting;
            IntPtr h = Native.OpenProcess(GameAccess, 0, pid);
            if (h == IntPtr.Zero) return GameState.Denied;
            ResetLink();
            if (!Inject(h)) { Native.CloseHandle(h); return GameState.Failed; }
            GameHandle = h;
        }
        uint beat = Volatile.Read(ref Shared->Heartbeat);
        if (beat != LastBeat) { LastBeat = beat; Stalled = 0; }
        else if (Stalled < StallLimit) Stalled++;
        return GameState.Linked;
    }

    static unsafe (string, uint) LinkText()
    {
        switch (Status)
        {
            case GameState.Denied:
                return (GameProcess + " found - run as administrator", ColWarning);
            case GameState.Failed:
                return ("Could not attach to " + GameProcess, ColWarning);
            case GameState.Linked:
                if (Stalled >= StallLimit && LastBeat == 0)
                    return ("Connecting to " + GameProcess, ColMuted);
                if (Stalled >= StallLimit)
                    return ("Connection to " + GameProcess + " lost", ColWarning);
                uint err = Volatile.Read(ref Shared->Error);
                if (err != 0)
                    return ("Game data not recognised (code " + err + ")", ColWarning);
                switch (Volatile.Read(ref Shared->Stage))
                {
                    case 3: return ("Connected to " + GameProcess + " - waiting for the player", ColAccent);
                    case 4: return ("Connected to " + GameProcess + " - preparing", ColAccent);
                    case 5:
                        if (Volatile.Read(ref Shared->Active) != 0)
                            return ("Connected to " + GameProcess + " - assist active", ColAccent);
                        return ("Connected to " + GameProcess + " - ready", ColAccent);
                }
                return ("Connected to " + GameProcess + " - loading", ColAccent);
        }
        return ("Waiting for " + GameProcess, ColMuted);
    }

    static Rect CardRect(int i)
    {
        int top = Px(104 + 84 * i);
        return new Rect { Left = Px(28), Top = top, Right = Px(492), Bottom = top + Px(72) };
    }

    static Rect ToggleRect(Rect card) =>
        new Rect { Left = card.Right - Px(72), Top = card.Top + Px(22), Right = card.Right - Px(20), Bottom = card.Top + Px(50) };

    static Rect EnableRect() => new Rect { Left = Px(28), Top = Px(364), Right = Px(168), Bottom = Px(400) };

    static Rect StopRect() => new Rect { Left = Px(180), Top = Px(364), Right = Px(320), Bottom = Px(400) };

    static bool Contains(Rect r, int x, int y) => x >= r.Left && x < r.Right && y >= r.Top && y < r.Bottom;

    static unsafe IntPtr MakeFont(int height, int weight)
    {
        fixed (char* face = "Segoe UI")
            return Native.CreateFontW(-Px(height), 0, 0, 0, weight, 0, 0, 0, 1, 0, 0, 5, 0, face);
    }

    static void Solid(IntPtr dc, Rect r, uint color)
    {
        IntPtr brush = Native.CreateSolidBrush(color);
        Native.FillRect(dc, ref r, brush);
        Native.DeleteObject(brush);
    }

    static void RoundRectDraw(IntPtr dc, Rect r, uint fill, uint line, int radius)
    {
        IntPtr brush = Native.CreateSolidBrush(fill);
        IntPtr pen = Native.CreatePen(0, 1, line);
        IntPtr oldBrush = Native.SelectObject(dc, brush);
        IntPtr oldPen = Native.SelectObject(dc, pen);
        Native.RoundRect(dc, r.Left, r.Top, r.Right, r.Bottom, radius, radius);
        Native.SelectObject(dc, oldBrush);
        Native.SelectObject(dc, oldPen);
        Native.DeleteObject(brush);
        Native.DeleteObject(pen);
    }

    static void EllipseDraw(IntPtr dc, Rect r, uint color)
    {
        IntPtr brush = Native.CreateSolidBrush(color);
        IntPtr pen = Native.CreatePen(0, 1, color);
        IntPtr oldBrush = Native.SelectObject(dc, brush);
        IntPtr oldPen = Native.SelectObject(dc, pen);
        Native.Ellipse(dc, r.Left, r.Top, r.Right, r.Bottom);
        Native.SelectObject(dc, oldBrush);
        Native.SelectObject(dc, oldPen);
        Native.DeleteObject(brush);
        Native.DeleteObject(pen);
    }

    static unsafe void Text(IntPtr dc, string s, Rect r, IntPtr font, uint color, uint flags)
    {
        Native.SelectObject(dc, font);
        Native.SetTextColor(dc, color);
        Native.SetBkMode(dc, BkTransparent);
        fixed (char* p = s)
            Native.DrawTextW(dc, p, -1, ref r, flags | DtSingleLine | DtNoPrefix);
    }

    static void Render(IntPtr dc, int w, int h)
    {
        Solid(dc, new Rect { Left = 0, Top = 0, Right = w, Bottom = h }, ColBg);
        Text(dc, "Combat Assistant", new Rect { Left = Px(28), Top = Px(22), Right = Px(492), Bottom = Px(58) }, FontTitle, ColText, DtLeft | DtVCenter);
        Text(dc, "Auto Block and Perfect Dodge for Phantom Blade Zero", new Rect { Left = Px(28), Top = Px(60), Right = Px(492), Bottom = Px(84) }, FontSmall, ColMuted, DtLeft | DtVCenter);

        for (int i = 0; i < Features.Length; i++)
        {
            Feature f = Features[i];
            Rect card = CardRect(i);
            uint border = f.On ? ColAccentDim : ColBorder;
            RoundRectDraw(dc, card, ColCard, border, Px(14));

            Rect tg = ToggleRect(card);
            Rect label = new Rect { Left = tg.Left - Px(48), Top = card.Top + Px(22), Right = tg.Left - Px(12), Bottom = card.Top + Px(50) };
            int textRight = label.Left - Px(8);
            Text(dc, f.Title, new Rect { Left = card.Left + Px(20), Top = card.Top + Px(12), Right = textRight, Bottom = card.Top + Px(38) }, FontBody, ColText, DtLeft | DtVCenter | DtEndEllipsis);
            Text(dc, f.Desc, new Rect { Left = card.Left + Px(20), Top = card.Top + Px(38), Right = textRight, Bottom = card.Top + Px(60) }, FontSmall, ColMuted, DtLeft | DtVCenter | DtEndEllipsis);

            uint track = ColTrackOff;
            string state = "Off";
            uint stateColor = ColMuted;
            Rect knob = new Rect { Left = tg.Left + Px(3), Top = tg.Top + Px(3), Right = tg.Left + Px(25), Bottom = tg.Top + Px(25) };
            if (f.On)
            {
                track = ColAccent;
                state = "On";
                stateColor = ColAccent;
                knob = new Rect { Left = tg.Right - Px(25), Top = tg.Top + Px(3), Right = tg.Right - Px(3), Bottom = tg.Top + Px(25) };
            }
            Text(dc, state, label, FontBody, stateColor, DtRight | DtVCenter);
            RoundRectDraw(dc, tg, track, track, Px(28));
            EllipseDraw(dc, knob, ColKnob);
        }

        Rect enable = EnableRect();
        RoundRectDraw(dc, enable, ColCard, ColBorder, Px(10));
        Text(dc, "Enable All", enable, FontBody, ColText, DtCenter | DtVCenter);
        Rect stop = StopRect();
        RoundRectDraw(dc, stop, ColCard, ColBorder, Px(10));
        Text(dc, "Stop All", stop, FontBody, ColText, DtCenter | DtVCenter);

        Solid(dc, new Rect { Left = Px(28), Top = Px(412), Right = Px(492), Bottom = Px(413) }, ColBorder);
        (string status, uint dot) = LinkText();
        EllipseDraw(dc, new Rect { Left = Px(28), Top = Px(426), Right = Px(38), Bottom = Px(436) }, dot);
        Text(dc, status, new Rect { Left = Px(46), Top = Px(420), Right = Px(390), Bottom = Px(442) }, FontSmall, ColMuted, DtLeft | DtVCenter | DtEndEllipsis);
        Text(dc, "by Saigofu", new Rect { Left = Px(392), Top = Px(420), Right = Px(492), Bottom = Px(442) }, FontSmall, ColSignature, DtRight | DtVCenter);
    }

    static void Paint(IntPtr hwnd)
    {
        PaintStruct ps = default;
        ps.Reserved = new byte[32];
        IntPtr hdc = Native.BeginPaint(hwnd, ref ps);
        Rect rc = default;
        Native.GetClientRect(hwnd, ref rc);
        int w = rc.Right - rc.Left, h = rc.Bottom - rc.Top;
        IntPtr mem = Native.CreateCompatibleDC(hdc);
        IntPtr bmp = Native.CreateCompatibleBitmap(hdc, w, h);
        IntPtr old = Native.SelectObject(mem, bmp);
        Render(mem, w, h);
        Native.BitBlt(hdc, 0, 0, w, h, mem, 0, 0, SrcCopy);
        Native.SelectObject(mem, old);
        Native.DeleteObject(bmp);
        Native.DeleteDC(mem);
        Native.EndPaint(hwnd, ref ps);
    }

    static void Invalidate(IntPtr hwnd) => Native.InvalidateRect(hwnd, IntPtr.Zero, 0);

    static void SetAll(IntPtr hwnd, bool on)
    {
        for (int i = 0; i < Features.Length; i++) Features[i].On = on;
        SyncToggles();
        Invalidate(hwnd);
    }

    static void Click(IntPtr hwnd, int x, int y)
    {
        for (int i = 0; i < Features.Length; i++)
        {
            if (Contains(CardRect(i), x, y))
            {
                Features[i].On = !Features[i].On;
                SyncToggles();
                Invalidate(hwnd);
                return;
            }
        }
        if (Contains(EnableRect(), x, y)) SetAll(hwnd, true);
        else if (Contains(StopRect(), x, y)) SetAll(hwnd, false);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(System.Runtime.CompilerServices.CallConvStdcall) })]
    static unsafe IntPtr WndProc(IntPtr hwnd, uint message, UIntPtr wparam, IntPtr lparam)
    {
        switch (message)
        {
            case WmCreate:
                FontTitle = MakeFont(26, 600);
                FontBody = MakeFont(15, 600);
                FontSmall = MakeFont(13, 400);
                Native.SetTimer(hwnd, (UIntPtr)TimerId, TimerMs, IntPtr.Zero);
                return IntPtr.Zero;
            case WmEraseBkgnd:
                return new IntPtr(1);
            case WmPaint:
                Paint(hwnd);
                return IntPtr.Zero;
            case WmTimer:
                Status = RefreshGame();
                Invalidate(hwnd);
                return IntPtr.Zero;
            case WmLButtonDown:
                long l = lparam.ToInt64();
                Click(hwnd, (short)(l & 0xFFFF), (short)((l >> 16) & 0xFFFF));
                return IntPtr.Zero;
            case WmDestroy:
                Native.KillTimer(hwnd, (UIntPtr)TimerId);
                Volatile.Write(ref Shared->Magic, 0);
                if (GameHandle != IntPtr.Zero) Native.CloseHandle(GameHandle);
                Native.DeleteObject(FontTitle);
                Native.DeleteObject(FontBody);
                Native.DeleteObject(FontSmall);
                Native.PostQuitMessage(0);
                return IntPtr.Zero;
        }
        return Native.DefWindowProcW(hwnd, message, wparam, lparam);
    }

    [STAThread]
    static unsafe int Main()
    {
        Native.SetProcessDPIAware();
        uint dpi = Native.GetDpiForSystem();
        if (dpi == 0) dpi = 96;
        Scale = dpi / 96.0;

        if (!OpenShared()) return 0;
        SyncToggles();
        Status = RefreshGame();

        IntPtr instance = Native.GetModuleHandleW((char*)null);
        IntPtr cursor = Native.LoadCursorW(IntPtr.Zero, IdcArrow);
        int bigW = Native.GetSystemMetrics(SmCxIcon);
        int bigH = Native.GetSystemMetrics(SmCyIcon);
        int smallW = Native.GetSystemMetrics(SmCxSmIcon);
        int smallH = Native.GetSystemMetrics(SmCySmIcon);
        IntPtr iconBig = Native.LoadImageW(instance, new IntPtr(IconResource), ImageIcon, bigW, bigH, 0);
        IntPtr iconSmall = Native.LoadImageW(instance, new IntPtr(IconResource), ImageIcon, smallW, smallH, 0);

        WndClassEx wc = default;
        wc.Size = (uint)sizeof(WndClassEx);
        wc.Style = CsHRedraw | CsVRedraw;
        wc.WndProc = (IntPtr)(delegate* unmanaged[Stdcall]<IntPtr, uint, UIntPtr, IntPtr, IntPtr>)&WndProc;
        wc.Instance = instance;
        wc.Icon = iconBig;
        wc.IconSm = iconSmall;
        wc.Cursor = cursor;
        fixed (char* cls = ClassName)
        {
            wc.ClassName = cls;
            Native.RegisterClassExW(&wc);

            uint style = WsCaption | WsSysMenu | WsMinimizeBox;
            Rect frame = new Rect { Left = 0, Top = 0, Right = Px(ClientW), Bottom = Px(ClientH) };
            Native.AdjustWindowRectEx(ref frame, style, 0, 0);
            int width = frame.Right - frame.Left, height = frame.Bottom - frame.Top;
            int screenW = Native.GetSystemMetrics(0);
            int screenH = Native.GetSystemMetrics(1);
            int x = (screenW - width) / 2;
            int y = (screenH - height) / 2;

            fixed (char* title = WindowTitle)
            {
                IntPtr hwnd = Native.CreateWindowExW(0, cls, title, style, x, y, width, height, IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);
                Native.ShowWindow(hwnd, SwShow);
                Native.UpdateWindow(hwnd);
            }
        }

        Msg m = default;
        while (true)
        {
            int r = Native.GetMessageW(ref m, IntPtr.Zero, 0, 0);
            if (r <= 0) break;
            Native.TranslateMessage(ref m);
            Native.DispatchMessageW(ref m);
        }
        return 0;
    }
}
