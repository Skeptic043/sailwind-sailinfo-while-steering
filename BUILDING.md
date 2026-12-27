# Building SailInfo While Steering

## Requirements

- Windows with PowerShell and the .NET Framework 4.8 compiler
- A local Sailwind installation with BepInEx 5 and SailInfo

## Build, test and package

From the repository root, run the following with your own paths. If you use a mod manager, point `-BepInEx` and `-SailInfo` at the active profile.

```powershell
.\Build.ps1 -Managed 'C:\Games\Sailwind\Sailwind_Data\Managed' `
    -BepInEx 'C:\Games\Sailwind\BepInEx' `
    -SailInfo 'C:\Games\Sailwind\BepInEx\plugins\SailInfo\SailInfo.dll'
```

The script compiles the plugin, runs the offline steering checks and verifies `artifacts/SailInfoWhileSteering-<version>.zip`. The ZIP contains the plugin under `BepInEx/plugins/SailInfoWhileSteering/` along with `manifest.json`, `README.md`, `CHANGELOG.md` and `LICENSE`.
