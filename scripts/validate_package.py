#!/usr/bin/env python3
import json
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]


def require(condition: bool, message: str) -> None:
    if not condition:
        raise SystemExit(f"[FAIL] {message}")


manifest = json.loads((ROOT / "package.json").read_text(encoding="utf-8"))
require(manifest["name"] == "com.jeanlab.hierarchy-enhancer", "unexpected package name")
require(manifest.get("version"), "package version is missing")
require(manifest.get("unity"), "minimum Unity version is missing")

for filename in ("README.md", "CHANGELOG.md", "LICENSE.md"):
    require((ROOT / filename).is_file(), f"{filename} is missing")

for asmdef in ROOT.rglob("*.asmdef"):
    json.loads(asmdef.read_text(encoding="utf-8"))

for source_root in (ROOT / "Editor", ROOT / "Tests"):
    require(source_root.is_dir(), f"{source_root.name} directory is missing")
    require(source_root.with_suffix(".meta").is_file(), f"{source_root.name}.meta is missing")
    for path in source_root.rglob("*"):
        if path.suffix == ".meta":
            continue
        require(path.with_name(path.name + ".meta").exists(), f"missing meta file for {path.relative_to(ROOT)}")

require((ROOT / "Documentation~" / "preview.png").is_file(), "preview image is missing")
print("[PASS] package manifest, asmdefs, required files, meta pairs, and preview are valid")
