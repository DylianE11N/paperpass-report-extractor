## [非常无聊的小工具] 之 PaperPass 离线报告解包

[📦 下载发行版 v1.0.0](https://github.com/DylianE11N/paperpass-report-extractor/releases/tag/v1.0.0)


# 在日常下载PAPERPASS论文离线查重结果时，你一定遇到过要zip解包，和面对乱七八糟的乱码文件。
<img width="2784" height="760" alt="Snipaste_2026-12-21_17-26-49" src="https://github.com/user-attachments/assets/025f52e2-8f0b-44e1-8057-806a2fd5e164" />
<img width="1999" height="569" alt="Snipaste_2026-12-21_17-36-10" src="https://github.com/user-attachments/assets/3dab954c-5aa9-49a8-9f56-97782e8db72d" />


# 这个 Windows 只需要将 PaperPass ZIP 报告拖入窗口后，就会自动把 AIGC 报告和查重报告提取到压缩包所在文件夹。

- 文件名包含 `AIGC` 的 PDF 识别为 AIGC 报告，同一文件夹中唯一的另一个 PDF 识别为查重报告。
- 输出文件名为 `PAPERPASS_AIGC率报告.pdf` 和 `PAPERPASS_查重率报告.pdf`。
- 两个文件提取完成后删除原 ZIP。若目标文件已存在或不能唯一识别报告，则保留 ZIP 并提示错误。

## 使用

在 Windows 上运行程序，将 ZIP 报告拖入窗口。要求系统安装 .NET Framework 4.8。

<img width="1240" height="780" alt="Snipaste_2026-12-21_17-37-18" src="https://github.com/user-attachments/assets/bb709a7d-f743-4383-9741-8904b70680ca" />

## 界面特点：拥有非常apple的圆角和半透明的背景

[📦 下载发行版 v1.0.0](https://github.com/DylianE11N/paperpass-report-extractor/releases/tag/v1.0.0)

## 编译

在安装了 .NET Framework 4.8 的 64 位 Windows 上，打开 PowerShell 并在项目目录运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```
