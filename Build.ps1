param(
    [Parameter(Mandatory)][string]$Managed,
    [Parameter(Mandatory)][string]$BepInEx,
    [Parameter(Mandatory)][string]$SailInfo
)
$ErrorActionPreference = 'Stop'

$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$outDir = Join-Path $PSScriptRoot 'artifacts'
New-Item -ItemType Directory -Force $outDir | Out-Null
$dll = Join-Path $outDir 'SailInfoWhileSteering.dll'
$refs = @("$BepInEx\core\BepInEx.dll","$BepInEx\core\0Harmony.dll",$SailInfo,
    "$Managed\Assembly-CSharp.dll","$Managed\netstandard.dll","$Managed\UnityEngine.dll",
    "$Managed\UnityEngine.CoreModule.dll","$Managed\UnityEngine.TextRenderingModule.dll")
& $csc /nologo /warnaserror /target:library "/out:$dll" "/reference:$($refs -join ',')" "$PSScriptRoot\src\*.cs"
if ($LASTEXITCODE) { throw 'Build failed' }
$tests = Join-Path $outDir 'Tests.exe'
& $csc /nologo /warnaserror "/out:$tests" "$PSScriptRoot\src\HelmHint.cs" "$PSScriptRoot\tests\SteeringTests.cs"
if ($LASTEXITCODE) { throw 'Test build failed' }
& $tests
if ($LASTEXITCODE) { throw 'Steering checks failed' }

& "$PSScriptRoot\Package.ps1" -Dll $dll -OutDir $outDir
