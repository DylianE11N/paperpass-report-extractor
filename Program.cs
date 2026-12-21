using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Windows;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--check")
        {
            try { Extract(args[1]); Environment.ExitCode = 0; }
            catch (Exception e) { Console.Error.WriteLine(e.Message); Environment.ExitCode = 1; }
            return;
        }
        new Application().Run(new MainWindow());
    }

    public static void Extract(string path)
    {
        path = Path.GetFullPath(path);
        if (!File.Exists(path) || !String.Equals(Path.GetExtension(path), ".zip", StringComparison.OrdinalIgnoreCase))
            throw new Exception("请选择存在的 ZIP 压缩包。");
        string directory = Path.GetDirectoryName(path);
        string aigcTarget = Path.Combine(directory, "PAPERPASS_AIGC率报告.pdf");
        string checkTarget = Path.Combine(directory, "PAPERPASS_查重率报告.pdf");
        if (File.Exists(aigcTarget) || File.Exists(checkTarget))
            throw new Exception("输出文件已存在。请先移动或重命名已有报告，压缩包未删除。");

        string temp = Path.Combine(directory, ".paperpass-" + Guid.NewGuid().ToString("N"));
        bool aigcMoved = false, checkMoved = false;
        try
        {
            Directory.CreateDirectory(temp);
            using (var stream = File.OpenRead(path))
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read, false, Encoding.GetEncoding(936)))
            {
                var pdfs = zip.Entries.Where(e => e.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)).ToArray();
                var aigcs = pdfs.Where(e => e.Name.IndexOf("AIGC", StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
                if (aigcs.Length != 1) throw new Exception("未能唯一识别 AIGC PDF，压缩包未删除。");
                var aigc = aigcs[0];
                string folder = aigc.FullName.Substring(0, aigc.FullName.Length - aigc.Name.Length);
                var others = pdfs.Where(e => e != aigc && e.FullName.Substring(0, e.FullName.Length - e.Name.Length) == folder).ToArray();
                if (others.Length != 1) throw new Exception("AIGC PDF 同文件夹下的其他 PDF 不唯一，压缩包未删除。");
                foreach (var pair in new[] { new { Entry = aigc, Name = "a.pdf" }, new { Entry = others[0], Name = "b.pdf" } })
                {
                    if (pair.Entry.Length == 0) throw new Exception("报告 PDF 为空，压缩包未删除。");
                    using (var input = pair.Entry.Open())
                    using (var output = new FileStream(Path.Combine(temp, pair.Name), FileMode.CreateNew, FileAccess.Write))
                        input.CopyTo(output);
                }
            }
            File.Move(Path.Combine(temp, "a.pdf"), aigcTarget); aigcMoved = true;
            File.Move(Path.Combine(temp, "b.pdf"), checkTarget); checkMoved = true;
        }
        catch
        {
            if (aigcMoved) { try { File.Delete(aigcTarget); } catch { } }
            if (checkMoved) { try { File.Delete(checkTarget); } catch { } }
            throw;
        }
        finally { try { if (Directory.Exists(temp)) Directory.Delete(temp, true); } catch { } }
        try { File.Delete(path); }
        catch (Exception e) { throw new Exception("两个 PDF 已提取，但原 ZIP 删除失败：" + e.Message); }
    }
}
