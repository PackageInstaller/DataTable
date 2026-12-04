from __future__ import annotations

import shutil
import subprocess
from pathlib import Path

import UnityPy
from rich.console import Console

HOT_BUNDLE = "bundles/res/10_dlls.ab"
AOT_BUNDLE = "bundles/res/10_dlls/aotmetadata.ab"
GAME_ASSEMBLY_PREFIXES = ("IQIGame", "Game", "HotUpdate")
ASSEMBLY_SUFFIXES = (".dll", ".pdb")


def read_text_assets(bundle_path: Path) -> dict[str, bytes]:
    """读取 AssetBundle 内的全部 TextAsset（DLL 与 PDB 均以 TextAsset 形式存放）。"""
    data = bundle_path.read_bytes()
    environment = UnityPy.load(data)
    assets: dict[str, bytes] = {}
    for obj in environment.objects:
        if obj.type.name != "TextAsset":
            continue
        resource = obj.read()
        raw = resource.m_Script
        payload = raw.encode("utf-8", "surrogateescape") if isinstance(raw, str) else bytes(raw)
        assets[resource.m_Name] = payload
    return assets


def extract_assemblies(bundle_path: Path, output_dir: Path, console: Console | None = None) -> tuple[int, int]:
    output_dir.mkdir(parents=True, exist_ok=True)
    assets = read_text_assets(bundle_path)
    written = 0
    skipped = 0
    for name, payload in assets.items():
        if not name.lower().endswith(ASSEMBLY_SUFFIXES):
            continue
        target = output_dir / name
        if target.exists() and target.stat().st_size == len(payload):
            skipped += 1
            continue
        target.write_bytes(payload)
        written += 1
    if console:
        console.print(f"[green]✓[/green] 从 {bundle_path.name} 提取程序集: 写入 {written} 跳过 {skipped} → {output_dir}")
    return written, skipped


def is_game_assembly(name: str) -> bool:
    return name.startswith(GAME_ASSEMBLY_PREFIXES)


def decompile_assembly(
    dll_path: Path,
    output_dir: Path,
    reference_dir: Path | None = None,
    force: bool = False,
    console: Console | None = None,
) -> bool:
    """使用 ilspycmd 把 DLL 反编译为 C# 工程，依赖目录只作为引用路径，不参与反编译。"""
    if not force and output_dir.exists():
        existing = list(output_dir.glob("**/*.cs"))
        if existing:
            return True

    ilspycmd = shutil.which("ilspycmd")
    if not ilspycmd:
        if console:
            console.print("[red]未找到 ilspycmd，请先安装 dotnet tool install -g ilspycmd[/red]")
        return False

    output_dir.mkdir(parents=True, exist_ok=True)
    command = [ilspycmd, "-p", "-o", str(output_dir.resolve())]
    if reference_dir is not None and reference_dir.exists():
        command.extend(["-r", str(reference_dir.resolve())])
    command.append(str(dll_path.resolve()))

    if console:
        console.print(f"[cyan]正在反编译[/cyan] {dll_path.name} → {output_dir.name}/")
    process = subprocess.run(command, capture_output=True, text=True)
    if process.returncode != 0:
        message = process.stderr.strip() or f"exit code {process.returncode}"
        if console:
            console.print(f"[red]ilspycmd 反编译失败[/red] {dll_path.name}: {message[:400]}")
        return False
    return True


def decompile_directory(
    dll_dir: Path,
    output_root: Path,
    reference_dir: Path | None = None,
    force: bool = False,
    only_game: bool = False,
    console: Console | None = None,
) -> tuple[int, int]:
    ok = 0
    fail = 0
    for dll_path in sorted(dll_dir.glob("*.dll")):
        if only_game and not is_game_assembly(dll_path.name):
            continue
        target = output_root / dll_path.stem
        if decompile_assembly(dll_path, target, reference_dir=reference_dir, force=force, console=console):
            ok += 1
        else:
            fail += 1
    return ok, fail
