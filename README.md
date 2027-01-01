# Astrogation

![Astrogation maneuver node window](Astrogation.jpg)

Astrogation is a KSP2 Redux mod that adds compact, granular maneuver node controls to flight.

It provides direct prograde, normal, radial, and node-time adjustments with configurable increments, Kerbin-aware time formatting, navball marker icons, and a flight AppBar toggle.

## Features

- Compact maneuver node control window aligned beside the stock burn timer.
- Fine and coarse increment buttons for prograde, normal, radial, and node time.
- Editable increment fields, including duration units for time such as `1s`, `5m`, `2h`, `1d`, `1M`, and `1y`.
- Draggable window with close/reopen behavior.

Maneuver value edits apply on Enter or when the field loses focus. Decimal input accepts
`.` and the current locale's decimal separator, without thousands separators.

## Requirements

- Kerbal Space Program 2 with Redux.
- SpaceWarp2 `2.0.0` or newer.

The mod targets KSP2 `0.2.3.0` or newer, matching the metadata in `swinfo.json`.

## Installation

Download a release archive and copy the `Astrogation` folder into your KSP2 `Mods` directory:

```text
Kerbal Space Program 2/
  Mods/
    Astrogation/
      Astrogation.dll
      swinfo.json
```

## Building From Source

Set `KSP2_DIR` if your KSP2 install is not in the default Steam path:

```powershell
$env:KSP2_DIR = "C:\Program Files (x86)\Steam\steamapps\common\Kerbal Space Program 2\"
dotnet build .\Astrogation.csproj
```

The post-build target copies `Astrogation.dll` and `swinfo.json` to:

```text
$(Ksp2RootPath)\Mods\Astrogation\
```

To build a release archive without deploying to the game, set `KSP2_DIR` and run:

```bash
bash scripts/build-release.sh
```

Or, in PowerShell:

```powershell
.\scripts\build-release.ps1
```

The scripts create `dist/Astrogation-<version>.zip`. They require matching versions in
`manifest.json` and `swinfo.json` and refuse to replace an archive unless `--force` (Bash)
or `-Force` (PowerShell) is supplied. Bash also requires Python 3 and `zip`.
Use `--output-dir <directory>` or `-OutputDirectory <directory>` to select another destination.

## Repository Layout

```text
src/                  C# source files
scripts/              Release build and packaging scripts
Astrogation.csproj    Build configuration and KSP2/Redux references
Astrogation.jpg       Screenshot
swinfo.json           SpaceWarp mod metadata
manifest.json         Repository/release metadata
README.md             Project documentation
LICENSE               MIT license
```

## Development Notes

- Runtime logs are prefixed with `[Astrogation]`.
- Maneuver edits go through KSP's `ManeuverProvider` so the burn timer and map state update correctly, including while paused.

## License

Astrogation is licensed under the MIT License. See `LICENSE` for details.
