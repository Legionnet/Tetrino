"""Build a single-plugin Dalamud feed from the actual DalamudPackager output."""
import json
import re
import shutil
import sys
import time
from pathlib import Path
from zipfile import ZipFile

root = Path(__file__).resolve().parents[1]
archive = root / "Tetrino.Plugin/bin/Release/TetrinoPlugin/latest.zip"


def package(repository, tag, output):
    if not re.fullmatch(r"[A-Za-z0-9-]+/[A-Za-z0-9_.-]+", repository):
        raise ValueError("Expected a GitHub owner/repository")
    with ZipFile(archive) as bundle:
        if bundle.testzip() or not bundle.read("TetrinoPlugin.dll").startswith(b"MZ"):
            raise ValueError("Invalid plugin archive")
        manifest = json.loads(bundle.read("TetrinoPlugin.json"))

    if manifest["InternalName"] != "TetrinoPlugin" or not manifest["DalamudApiLevel"]:
        raise ValueError("Unexpected plugin identity or API level")
    version = manifest["AssemblyVersion"]
    if not re.fullmatch(r"\d+\.\d+\.\d+\.\d+", version):
        raise ValueError("Expected a four-part assembly version")
    expected = "v" + version.removesuffix(".0")
    if tag and tag != expected:
        raise ValueError(f"Tag {tag} does not match packaged version {expected}")

    home = f"https://github.com/{repository}"
    base = f"{home}/releases/download/{expected}"
    manifest.update(
        RepoUrl=home,
        DownloadLinkInstall=f"{base}/latest.zip",
        DownloadLinkUpdate=f"{base}/latest.zip",
        IconUrl=f"{base}/icon.png",
        LastUpdate=int(time.time()),
    )
    output.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(archive, output / "latest.zip")
    shutil.copyfile(root / "icon.png", output / "icon.png")
    (output / "repo.json").write_text(json.dumps([manifest], indent=2) + "\n", encoding="utf-8")
    print(f"{home}/releases/latest/download/repo.json")


if __name__ == "__main__":
    package(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "", root / "dist")
