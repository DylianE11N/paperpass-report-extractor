$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpf = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\WPF'
$output = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$generator = Join-Path $output 'icon-builder.exe'
$icon = Join-Path $output 'app.ico'
& $compiler /nologo /codepage:65001 /target:exe "/out:$generator" /reference:System.Drawing.dll (Join-Path $PSScriptRoot 'IconBuilder.cs')
if ($LASTEXITCODE -ne 0) { throw '图标生成器编译失败。' }
& $generator $icon
if ($LASTEXITCODE -ne 0) { throw '图标生成失败。' }
$exe = Join-Path $output 'PaperPass报告解包.exe'
& $compiler /nologo /codepage:65001 /target:winexe "/out:$exe" "/win32manifest:$(Join-Path $PSScriptRoot 'app.manifest')" "/win32icon:$icon" "/reference:$(Join-Path $wpf 'PresentationFramework.dll')" "/reference:$(Join-Path $wpf 'PresentationCore.dll')" "/reference:$(Join-Path $wpf 'WindowsBase.dll')" /reference:System.Drawing.dll /reference:System.Xaml.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll (Join-Path $PSScriptRoot 'Program.cs') (Join-Path $PSScriptRoot 'MainWindow.cs')
if ($LASTEXITCODE -ne 0) { throw '程序编译失败。' }
Write-Host "编译完成：$exe"
