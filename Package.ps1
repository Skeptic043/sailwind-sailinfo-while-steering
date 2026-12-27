param(
    [Parameter(Mandatory)][string]$Dll,
    [Parameter(Mandatory)][string]$OutDir
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$version = (Get-Content -Raw (Join-Path $PSScriptRoot 'manifest.json') | ConvertFrom-Json).version_number
$assembly = [Reflection.AssemblyName]::GetAssemblyName((Resolve-Path -LiteralPath $Dll).Path)
if ($assembly.Name -ne 'SailInfoWhileSteering' -or $assembly.Version.ToString(3) -ne $version) {
    throw 'Unexpected plugin or version'
}
$OutDir = (New-Item -ItemType Directory -Force $OutDir).FullName
$files = [ordered]@{
    'manifest.json' = Join-Path $PSScriptRoot 'manifest.json'
    'README.md' = Join-Path $PSScriptRoot 'README.md'
    'CHANGELOG.md' = Join-Path $PSScriptRoot 'CHANGELOG.md'
    'LICENSE' = Join-Path $PSScriptRoot 'LICENSE'
    'BepInEx/plugins/SailInfoWhileSteering/SailInfoWhileSteering.dll' = (Resolve-Path -LiteralPath $Dll).Path
}
$path = Join-Path $OutDir "SailInfoWhileSteering-$version.zip"
$stream = [IO.File]::Create($path)
try {
    $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($entry in $files.Keys) {
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$files[$entry],$entry) | Out-Null
        }
    } finally { $zip.Dispose() }
} finally { $stream.Dispose() }
$zip = [IO.Compression.ZipFile]::OpenRead($path)
try {
    if ($zip.Entries.Count -ne $files.Count) { throw 'Unexpected package contents' }
    foreach ($entry in $files.Keys) {
        $stream = $zip.GetEntry($entry).Open()
        try {
            if ((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash -LiteralPath $files[$entry]).Hash) {
                throw "Package mismatch for $entry"
            }
        } finally { $stream.Dispose() }
    }
} finally { $zip.Dispose() }
Get-FileHash $path,$Dll | Format-List Path,Hash
