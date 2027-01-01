# Astrogation development

- This is a standalone .NET project, not a Unity editor project: no Unity version or Redux SDK snapshot is pinned. It targets `netstandard2.1` and references assemblies from a local KSP2 Redux installation.
- `src/` contains the plugin, maneuver editing and UI; `scripts/` contains release scripts; `Astrogation.csproj` defines build and deployment; `swinfo.json` and `manifest.json` contain mod/release metadata. Runtime logs use `[Astrogation]`. No repository pipelines or Unity project assets are present.
- Build with `dotnet build Astrogation.csproj` after setting `KSP2_DIR` to the game root, including a trailing directory separator. The build outputs `bin/Debug/netstandard2.1/Astrogation.dll` and copies it with `swinfo.json` to `Mods/Astrogation/` in the game directory.
- The default game path is Windows-specific; on Linux set `KSP2_DIR` explicitly. The post-build copy modifies the game installation, so check the destination before building.
- The project references `Ksp2Redux.dll` and `UitkForKsp2.dll` from the installed game; their APIs must match the installed Redux build.
- For releases, keep the versions in `manifest.json` and `swinfo.json` consistent; check any additional release metadata when preparing a release.
- With `KSP2_DIR` set, run `bash scripts/build-release.sh` or `./scripts/build-release.ps1` to rebuild Release and package `dist/Astrogation-<version>.zip` without deploying (`-p:SkipDeploy=true`). The DLL is `bin/Release/netstandard2.1/Astrogation.dll`; Bash additionally requires Python 3 and `zip`.
- Release scripts validate matching metadata versions and refuse to overwrite archives unless given `--force` or `-Force`. Use `--output-dir <directory>` or `-OutputDirectory <directory>` for another destination. The archive contains `Astrogation/Astrogation.dll` and `Astrogation/swinfo.json`.
- The PowerShell release script has not yet been tested. A successful build or archive check does not replace an in-game test.
