using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class Notice : Form
{
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr window, IntPtr process);
    [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint thread);
    [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr window);

    // Some active text fields cache this preference until reactivated.
    // Do not send keystrokes or touch the clipboard, and respect a user focus change.
    internal static void RefreshInput()
    {
        IntPtr original = GetForegroundWindow();
        if (original == IntPtr.Zero) return;
        uint thread = GetWindowThreadProcessId(original, IntPtr.Zero);
        if (thread == 0 || (GetKeyboardLayout(thread).ToInt64() & 0xffff) != 0x404) return;
        using (var helper = new Form())
        {
            helper.FormBorderStyle = FormBorderStyle.None;
            helper.ShowInTaskbar = false;
            helper.Opacity = 0;
            helper.Size = new Size(1, 1);
            IntPtr handle = helper.Handle;
            if (GetForegroundWindow() != original) return;
            helper.Show();
            if (GetForegroundWindow() == handle) SetForegroundWindow(original);
            helper.Close();
        }
    }

    readonly string badge, caption;
    readonly bool failed;
    readonly float scale;
    static readonly Color Background = Color.FromArgb(255, 250, 244); // #FFFAF4
    int Px(float value) { return (int)Math.Round(value * scale); }

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x80 | 0x80000 | 0x20; // no activate, tool, layered, click through
            return cp;
        }
    }

    Notice(bool simplified, string error)
    {
        failed = error != null;
        badge = simplified ? "简" : "繁";
        caption = error ?? (simplified ? "简体中文" : "繁體中文");
        Text = simplified && !failed ? "微软注音" : "微軟注音";
        AccessibleName = Text + " " + caption;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        BackColor = Background;
        Rectangle area = Screen.PrimaryScreen.WorkingArea;
        Location = new Point(area.Left + 10, area.Top + 10);
        scale = Math.Max(1f, GetDpiForWindow(Handle) / 96f);
        Size = new Size(Px(failed ? 352 : 224), Px(86));
        Location = new Point(area.Right - Width - Px(18), area.Bottom - Height - Px(18));
        using (var outline = Round(0, 0, Width, Height, Px(15)))
            Region = new Region(outline);
        // Explicitly initialize the layered window at full opacity for exact colors.
        SetLayeredWindowAttributes(Handle, 0, 255, 2);
    }

    [DllImport("user32.dll")]
    static extern bool SetLayeredWindowAttributes(IntPtr window, uint colorKey, byte alpha, uint flags);

    static GraphicsPath Round(int x, int y, int w, int h, int r)
    {
        var path = new GraphicsPath();
        int d = r * 2;
        path.AddArc(x, y, d, d, 180, 90);
        path.AddArc(x+w-d, y, d, d, 270, 90);
        path.AddArc(x+w-d, y+h-d, d, d, 0, 90);
        path.AddArc(x, y+h-d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    static void DrawWarning(Graphics g, Rectangle tile)
    {
        var state = g.Save();
        g.TranslateTransform(tile.X, tile.Y);
        g.ScaleTransform(tile.Width / 54f, tile.Height / 54f);
        using (var triangle = new GraphicsPath())
        using (var edge = new Pen(Color.Black, 2.8f))
        using (var mark = new Pen(Color.Black, 4f))
        {
            triangle.AddBezier(23.5f, 8, 25, 5, 29, 5, 30.5f, 8);
            triangle.AddLine(30.5f, 8, 50, 42);
            triangle.AddBezier(50, 42, 51.6f, 45, 50, 48, 46.5f, 48);
            triangle.AddLine(46.5f, 48, 7.5f, 48);
            triangle.AddBezier(7.5f, 48, 4, 48, 2.4f, 45, 4, 42);
            triangle.CloseFigure();
            g.DrawPath(edge, triangle);
            mark.StartCap = mark.EndCap = LineCap.Round;
            g.DrawLine(mark, 27, 20, 27, 31);
            g.FillEllipse(Brushes.Black, 24.7f, 36.2f, 4.6f, 4.6f);
        }
        g.Restore(state);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var border = Round(0, 0, Width-1, Height-1, Px(15)))
        using (var outline = new Pen(Color.FromArgb(187, 181, 173), Px(1)))
            g.DrawPath(outline, border);
        var tile = new Rectangle(Px(16), Px(16), Px(54), Px(54));
        const TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
        if (failed)
        {
            DrawWarning(g, tile);
        }
        else
        {
            using (var path = Round(tile.X, tile.Y, tile.Width, tile.Height, Px(12)))
            using (var frame = new Pen(Color.FromArgb(165, 159, 151), scale))
                g.DrawPath(frame, path);
            using (var symbol = new Font("Microsoft JhengHei UI", Px(32), FontStyle.Bold, GraphicsUnit.Pixel))
                TextRenderer.DrawText(g, badge, symbol, tile, Color.Black, flags | TextFormatFlags.HorizontalCenter);
        }
        using (var small = new Font("Microsoft JhengHei UI", Px(14), FontStyle.Regular, GraphicsUnit.Pixel))
        using (var main = new Font("Microsoft JhengHei UI", Px(failed ? 16 : 24), FontStyle.Bold, GraphicsUnit.Pixel))
        {
            TextRenderer.DrawText(g, Text, small, new Rectangle(Px(87), Px(14), Width-Px(94), Px(22)),
                Color.Black, flags);
            TextRenderer.DrawText(g, caption, main, new Rectangle(Px(86), Px(35), Width-Px(94), Px(36)),
                Color.Black, flags);
        }
        if (!failed)
        {
            using (var check = new Pen(Color.Black, 2.3f*scale))
            {
                check.LineJoin = LineJoin.Round;
                check.StartCap = check.EndCap = LineCap.Round;
                g.DrawLines(check, new Point[] { new Point(Px(191),Px(53)), new Point(Px(195),Px(57)), new Point(Px(203),Px(48)) });
            }
        }
    }

    internal static void ShowMode(bool simplified, string error, Func<bool> current)
    {
        using (var popup = new Notice(simplified, error))
        using (var timer = new Timer())
        {
            if (!current()) return;
            var watch = Stopwatch.StartNew();
            int duration = error == null ? 1650 : 3400;
            timer.Interval = 25;
            timer.Tick += delegate
            {
                long left = duration - watch.ElapsedMilliseconds;
                if (left <= 0 || !current()) { timer.Stop(); popup.Close(); }
                else if (left < 180) popup.Opacity = left/180.0;
            };
            timer.Start();
            Application.Run(popup);
        }
    }
}
