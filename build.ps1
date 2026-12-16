# Copyright (C) 2026 D4RKBYT3X
# SPDX-License-Identifier: GPL-3.0-or-later
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
New-Item -ItemType Directory -Path dist -Force | Out-Null
$refs = 'WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Management.dll,System.Windows.Forms.dll,System.Xaml.dll,System.Net.Http.dll,System.IO.Compression.dll,System.IO.Compression.FileSystem.dll'
& "$fx\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ "/lib:$fx\WPF" "/r:$refs" /out:dist\Xenon.exe src\Launcher.cs src\Updates.cs
if ($LASTEXITCODE) { throw 'Build failed' }
