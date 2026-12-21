# PaperPass 报告解包

一个 Windows 小工具，将 PaperPass ZIP 报告拖入窗口后，自动把 AIGC 报告和查重报告提取到压缩包所在文件夹。

- 文件名包含 `AIGC` 的 PDF 识别为 AIGC 报告，同一文件夹中唯一的另一个 PDF 识别为查重报告。
- 输出文件名为 `PAPERPASS_AIGC率报告.pdf` 和 `PAPERPASS_查重率报告.pdf`。
- 两个文件提取完成后删除原 ZIP。若目标文件已存在或不能唯一识别报告，则保留 ZIP 并提示错误。
- 文件在本机处理，不上传报告。

## 使用

在 Windows 上运行程序，将 ZIP 报告拖入窗口。要求系统安装 .NET Framework 4.8。

## 编译

在安装了 .NET Framework 4.8 的 64 位 Windows 上，打开 PowerShell 并在项目目录运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

生成的程序位于 `dist/PaperPass报告解包.exe`。图标由 `IconBuilder.cs` 中的线条和色块生成。`dist` 和所有报告文件不会提交到 Git。

本项目是独立工具，与 PaperPass 官方无关联。
