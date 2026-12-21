using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

class IconBuilder
{
    static GraphicsPath Rounded(float x, float y, float width, float height, float radius)
    {
        var path = new GraphicsPath(); float d = radius * 2;
        path.AddArc(x, y, d, d, 180, 90); path.AddArc(x + width - d, y, d, d, 270, 90);
        path.AddArc(x + width - d, y + height - d, d, d, 0, 90); path.AddArc(x, y + height - d, d, d, 90, 90);
        path.CloseFigure(); return path;
    }
    static byte[] Render(int size)
    {
        using (var bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(bitmap))
        using (var stream = new MemoryStream())
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(size / 64f, size / 64f);
            using (var bg = new SolidBrush(Color.FromArgb(246, 246, 246)))
            using (var path = Rounded(1, 1, 62, 62, 15)) g.FillPath(bg, path);
            using (var path = Rounded(14, 9, 33, 44, 4))
            using (var pen = new Pen(Color.FromArgb(90, 90, 90), 2.5f))
            { g.FillPath(Brushes.White, path); g.DrawPath(pen, path); }
            using (var pen = new Pen(Color.FromArgb(145, 145, 145), 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            { g.DrawLine(pen, 21, 21, 40, 21); g.DrawLine(pen, 21, 28, 36, 28); g.DrawLine(pen, 21, 35, 32, 35); }
            using (var red = new SolidBrush(Color.FromArgb(255, 95, 87))) g.FillEllipse(red, 33, 33, 23, 23);
            using (var pen = new Pen(Color.White, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(pen, new[] { new PointF(38, 44), new PointF(43, 49), new PointF(51, 40) });
            bitmap.Save(stream, ImageFormat.Png); return stream.ToArray();
        }
    }
    static void Main(string[] args)
    {
        int[] sizes = { 16, 24, 32, 48, 64, 128, 256 };
        var frames = new List<byte[]>(); foreach (var size in sizes) frames.Add(Render(size));
        using (var file = new BinaryWriter(File.Create(args[0])))
        {
            file.Write((short)0); file.Write((short)1); file.Write((short)sizes.Length);
            int offset = 6 + sizes.Length * 16;
            for (int i = 0; i < sizes.Length; i++)
            {
                file.Write((byte)(sizes[i] == 256 ? 0 : sizes[i])); file.Write((byte)(sizes[i] == 256 ? 0 : sizes[i]));
                file.Write((byte)0); file.Write((byte)0); file.Write((short)1); file.Write((short)32);
                file.Write(frames[i].Length); file.Write(offset); offset += frames[i].Length;
            }
            foreach (var frame in frames) file.Write(frame);
        }
    }
}
