<#
.SYNOPSIS
Builds the standalone Windows Setup Installer (dist\FRD-Setup.exe) bundling FRD.exe,
Engine\FRD-Core.exe, Direct3D 12 Agility SDK, and all 183 replacement shaders.
Copyright (c) 2026 Forde_Reter (https://github.com/vdovvt32-hub)
#>
[CmdletBinding()]
param(
    [string]$OutSetupExe = ''
)
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$distDir = Join-Path $root 'dist'
New-Item -ItemType Directory -Path $distDir -Force | Out-Null
if (-not $OutSetupExe) { $OutSetupExe = Join-Path $distDir 'FRD-Setup.exe' }

$frdExe = Join-Path $root 'FRD.exe'
$coreExe = Join-Path $root 'Engine\FRD-Core.exe'
$icoPath = Join-Path $root 'SDK\frd-desktop-app\FRD.ico'
$setupCs = Join-Path $root 'SDK\frd-installer\FrdSetup.cs'

foreach ($req in @($frdExe, $coreExe, $icoPath, $setupCs)) {
    if (-not (Test-Path -LiteralPath $req -PathType Leaf)) {
        throw "Required file missing for installer build: $req"
    }
}

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpfDir = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF'

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("frd-setup-build-" + [Guid]::NewGuid().ToString('N'))
$stageDir = Join-Path $tempRoot 'stage'
$stubExe = Join-Path $tempRoot 'FrdSetupStub.exe'
$payloadZip = Join-Path $tempRoot 'payload.zip'
New-Item -ItemType Directory -Path $stageDir -Force | Out-Null

try {
    Write-Host '[1/4] Compiling installer stub FrdSetup.cs ...'
    $cscArgs = @(
        '/nologo',
        '/target:winexe',
        '/optimize+',
        '/platform:x64',
        "/out:$stubExe",
        "/win32icon:$icoPath",
        "/resource:$icoPath,FrdSetup.FRD.ico",
        "/r:$wpfDir\PresentationCore.dll",
        "/r:$wpfDir\PresentationFramework.dll",
        "/r:$wpfDir\WindowsBase.dll",
        '/r:System.Xaml.dll',
        '/r:System.IO.Compression.dll',
        '/r:System.IO.Compression.FileSystem.dll',
        '/r:System.Windows.Forms.dll',
        $setupCs
    )
    & $csc @cscArgs
    if ($LASTEXITCODE -ne 0) { throw "csc.exe failed building FrdSetupStub.exe ($LASTEXITCODE)" }

    Write-Host '[2/4] Staging complete clean FRD port files ...'
    Copy-Item -LiteralPath $frdExe -Destination (Join-Path $stageDir 'FRD.exe') -Force
    foreach ($doc in @('LICENSE', 'NOTICE', 'README.md')) {
        $p = Join-Path $root $doc
        if (Test-Path -LiteralPath $p -PathType Leaf) {
            Copy-Item -LiteralPath $p -Destination (Join-Path $stageDir $doc) -Force
        }
    }

    $stageEngine = Join-Path $stageDir 'Engine'
    New-Item -ItemType Directory -Path $stageEngine -Force | Out-Null
    Copy-Item -LiteralPath $coreExe -Destination (Join-Path $stageEngine 'FRD-Core.exe') -Force
    foreach ($engExtra in @('LICENSE', 'SDL3.dll', 'sdl3-license.txt', 'gtavi_ar_dict.bin', 'gtavi_ar_font.cfx', 'evail-keys.ini', 'vise_core.dll', 'xinput1_4.dll', 'vise.ini', 'vise-bundle.json')) {
        $ep = Join-Path $root ("Engine\" + $engExtra)
        if (Test-Path -LiteralPath $ep -PathType Leaf) {
            Copy-Item -LiteralPath $ep -Destination (Join-Path $stageEngine $engExtra) -Force
        }
    }

    foreach ($sub in @('D3D12', 'shader-replace', 'native', 'starter-saves', 'plugins', 'profiles', 'scripts', 'licenses')) {
        $srcSub = Join-Path $root ("Engine\" + $sub)
        if (Test-Path -LiteralPath $srcSub -PathType Container) {
            Copy-Item -LiteralPath $srcSub -Destination (Join-Path $stageEngine $sub) -Recurse -Force
        }
    }

    $stageMods = Join-Path $stageEngine 'mods'
    New-Item -ItemType Directory -Path $stageMods -Force | Out-Null
    foreach ($coreMod in @('MeerabArabic.dll', 'MeerabNative-room.dll', 'drivehud.dll', 'ViceHook.dll', 'ViceHook.ini', 'drivehud-meerab.ini')) {
        $mp = Join-Path $root ("Engine\mods\" + $coreMod)
        if (Test-Path -LiteralPath $mp -PathType Leaf) {
            Copy-Item -LiteralPath $mp -Destination (Join-Path $stageMods $coreMod) -Force
        }
    }
    foreach ($modSubDir in @('drivehud', 'FightClub')) {
        if (Test-Path -LiteralPath (Join-Path $root ("Engine\mods\" + $modSubDir)) -PathType Container) {
            Copy-Item -LiteralPath (Join-Path $root ("Engine\mods\" + $modSubDir)) -Destination (Join-Path $stageMods $modSubDir) -Recurse -Force
        }
    }

    $srcProfiles = Join-Path $root 'Profiles'
    if (Test-Path -LiteralPath $srcProfiles -PathType Container) {
        Copy-Item -LiteralPath $srcProfiles -Destination (Join-Path $stageDir 'Profiles') -Recurse -Force
    }

    Write-Host '[3/4] Compressing embedded payload archive ...'
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory($stageDir, $payloadZip, [System.IO.Compression.CompressionLevel]::Optimal, $false)

    Write-Host "[4/4] Assembling self-extracting installer -> $OutSetupExe ..."
    $outStream = [System.IO.File]::Create($OutSetupExe)
    try {
        $stubBytes = [System.IO.File]::ReadAllBytes($stubExe)
        $outStream.Write($stubBytes, 0, $stubBytes.Length)

        $zipStream = [System.IO.File]::OpenRead($payloadZip)
        try {
            $zipLen = [int64]$zipStream.Length
            $zipStream.CopyTo($outStream)
        }
        finally {
            $zipStream.Dispose()
        }

        $lenBytes = [BitConverter]::GetBytes([int64]$zipLen)
        $magicBytes = [System.Text.Encoding]::ASCII.GetBytes('FRDSET01')
        $outStream.Write($lenBytes, 0, 8)
        $outStream.Write($magicBytes, 0, 8)
        $outStream.Flush()
    }
    finally {
        $outStream.Dispose()
    }

    $proc = Start-Process -FilePath $OutSetupExe -ArgumentList '--selftest' -Wait -PassThru
    if ($proc.ExitCode -ne 0) {
        throw "FRD-Setup.exe --selftest failed with exit code $($proc.ExitCode)"
    }

    $fi = Get-Item -LiteralPath $OutSetupExe
    $sha = (Get-FileHash -LiteralPath $OutSetupExe -Algorithm SHA256).Hash.ToUpperInvariant()
    $mb = [math]::Round($fi.Length / 1MB, 2)
    Write-Host "[OK] Built $OutSetupExe ($mb MB | SHA-256: $sha)"
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
    }
}
