#!/usr/bin/env bash
set -euo pipefail

root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")/.." && pwd)"
output_dir="$root/dist"
force=false

while (($#)); do
    case "$1" in
        --output-dir)
            if (($# < 2)) || [[ -z "$2" ]]; then
                echo "Missing output directory." >&2
                exit 1
            fi
            output_dir="$2"
            shift 2
            ;;
        --force)
            force=true
            shift
            ;;
        *)
            echo "Usage: $0 [--output-dir DIRECTORY] [--force]" >&2
            exit 1
            ;;
    esac
done

for tool in dotnet python3 zip; do
    if ! command -v "$tool" >/dev/null 2>&1; then
        echo "Required tool not found: $tool" >&2
        exit 1
    fi
done
if [[ -z "${KSP2_DIR:-}" || ! -d "$KSP2_DIR/KSP2_x64_Data/Managed" ]]; then
    echo "Set KSP2_DIR to the KSP2 installation directory." >&2
    exit 1
fi

version="$(python3 - "$root" <<'PY'
import json
import pathlib
import re
import sys

root = pathlib.Path(sys.argv[1])
with (root / "manifest.json").open(encoding="utf-8-sig") as file:
    manifest = json.load(file)
with (root / "swinfo.json").open(encoding="utf-8-sig") as file:
    swinfo = json.load(file)
version = manifest.get("version")
if not isinstance(version, str) or not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9.+-]*", version):
    sys.exit("Invalid manifest version.")
if swinfo.get("version") != version:
    sys.exit("manifest.json and swinfo.json versions do not match.")
print(version)
PY
)"

mkdir -p -- "$output_dir"
output_dir="$(cd -- "$output_dir" && pwd)"
archive="$output_dir/Astrogation-$version.zip"
if [[ -e "$archive" ]] && ! "$force"; then
    echo "Archive already exists: $archive (use --force to replace it)" >&2
    exit 1
fi

export KSP2_DIR="${KSP2_DIR%/}/"
dotnet build "$root/Astrogation.csproj" -c Release -t:Rebuild -p:SkipDeploy=true

stage="$(mktemp -d "$output_dir/.astrogation-release.XXXXXXXX")"
trap 'rm -rf -- "$stage"' EXIT
mkdir -- "$stage/Astrogation"
cp -- "$root/bin/Release/netstandard2.1/Astrogation.dll" "$root/swinfo.json" "$stage/Astrogation/"
(cd -- "$stage" && zip -q release.zip Astrogation/Astrogation.dll Astrogation/swinfo.json)
if "$force"; then
    mv -f -- "$stage/release.zip" "$archive"
else
    ln -- "$stage/release.zip" "$archive"
fi
echo "Created $archive"
