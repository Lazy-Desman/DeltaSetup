#!/usr/bin/env bash
# Builds and packages the installer for each runtime given (default: all four).
set -euo pipefail
tools="$(cd "$(dirname "$0")" && pwd)/tools"

rids=("$@")
[ "${#rids[@]}" -gt 0 ] || rids=(win-x64 linux-x64 osx-x64 osx-arm64)

for rid in "${rids[@]}"; do
    echo
    echo "=== $rid ==="
    bash "$tools/build-gui.sh" "$rid"
    bash "$tools/package.sh" "$rid"
done

echo
echo "Done. The files are in artifacts/dist."
