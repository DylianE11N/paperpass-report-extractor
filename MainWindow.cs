using System;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

class MainWindow : Window
{
    readonly ReportSurface surface = new ReportSurface();
    public MainWindow()
    {
        Title = "PaperPass 报告解包";
        Width = 620; Height = 390;
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Opacity = 0.90;
        using (var icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location))
        {
            if (icon != null)
                Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
        }
        Content = surface;
        TextOptions.SetTextRenderingMode(this, TextRenderingMode.Grayscale);
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);
        AllowDrop = true;
        DragEnter += delegate(object sender, DragEventArgs e) { e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true; };
        Drop += delegate(object sender, DragEventArgs e) {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null) return;
            foreach (string file in files) {
                try { Program.Extract(file); surface.Message = "成功：" + Path.GetFileName(file) + "\n两个报告已保存到原文件夹，ZIP 已删除。"; }
                catch (Exception ex) { surface.Message = "未完成：" + Path.GetFileName(file) + "\n" + ex.Message; }
                surface.InvalidateVisual();
            }
        };
        MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e) {
            Point p = e.GetPosition(surface);
            if (p.X >= 558 && p.X <= 586 && p.Y >= 25 && p.Y <= 53) Close();
            else DragMove();
        };
        MouseMove += delegate(object sender, MouseEventArgs e) {
            Point p = e.GetPosition(surface);
            Cursor = p.X >= 558 && p.X <= 586 && p.Y >= 25 && p.Y <= 53 ? Cursors.Hand : Cursors.Arrow;
        };
    }
}

class ReportSurface : FrameworkElement
{
    public string Message = "";
    static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(85, 85, 85));
    static readonly Typeface Regular = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
    static readonly Typeface Bold = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        double width = ActualWidth, height = ActualHeight, radius = 30, stroke = 7;
        Rect bounds = new Rect(9, 9, Math.Max(1, width - 18), Math.Max(1, height - 18));
        dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(250, 250, 250)), null, bounds, radius, radius);
        double perimeter = 2 * (bounds.Width + bounds.Height - 4 * radius) + 2 * Math.PI * radius;
        int count = Math.Max(1, (int)Math.Round(perimeter / 24.5));
        double step = perimeter / count;
        var border = new Pen(new SolidColorBrush(Color.FromRgb(145, 145, 145)), stroke);
        border.DashCap = PenLineCap.Round;
        border.DashStyle = new DashStyle(new double[] { step * 0.60 / stroke, step * 0.40 / stroke }, 0);
        dc.DrawRoundedRectangle(null, border, bounds, radius, radius);
        dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(255, 95, 87)), null, new Point(572, 39), 14, 14);
        var cross = new Pen(new SolidColorBrush(Color.FromRgb(125, 30, 27)), 2) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        dc.DrawLine(cross, new Point(567, 34), new Point(577, 44));
        dc.DrawLine(cross, new Point(577, 34), new Point(567, 44));
        DrawText(dc, "解压PAPERPASS查重报告", Bold, 28, new Rect(35, 125, width - 70, 52), true);
        DrawText(dc, "将 ZIP 拖入窗口，自动提取报告至原文件夹", Regular, 13.333, new Rect(35, 180, width - 70, 28), true);
        if (Message.Length > 0) DrawText(dc, Message, Regular, 12, new Rect(45, 263, width - 90, 91), false);
    }
    void DrawText(DrawingContext dc, string text, Typeface face, double size, Rect area, bool center)
    {
        var formatted = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, face, size, Ink, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        formatted.MaxTextWidth = area.Width;
        formatted.MaxTextHeight = area.Height;
        formatted.Trimming = TextTrimming.CharacterEllipsis;
        formatted.TextAlignment = center ? TextAlignment.Center : TextAlignment.Left;
        double y = center ? area.Y + (area.Height - formatted.Height) / 2 : area.Y;
        dc.DrawText(formatted, new Point(area.X, y));
    }
}
