"""《飞跃虹镜》Dhao 热更程序集解密与 ilspycmd 反编译模块。"""

from __future__ import annotations

import shutil
import subprocess
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path

from rich.console import Console
from rich.markup import escape
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
)

import LeapOverTheRainbowConfig as C
import LeapOverTheRainbowCrypto as Crypto


def _ensure_ilspycmd() -> str:
    exe = shutil.which("ilspycmd")
    if not exe:
        raise RuntimeError("未在 PATH 环境变量中找到 ilspycmd 命令")
    return exe


def _load_meta_manifest_names(dhao_dir: Path) -> set[str]:
    """读取 metaManifest.txt 中列出的 AOT 补充元数据 DLL 名称集合（如 mscorlib.dll 等）。"""
    mf = dhao_dir / "metaManifest.txt"
    if not mf.is_file():
        return set()
    names: set[str] = set()
    for line in mf.read_text(encoding="utf-8", errors="replace").splitlines():
        s = line.strip()
        if s:
            names.add(s.lower())
    return names


def prepare_decrypted_dlls(
    dhao_dir: Path = C.DHAO_DIR,
    decrypted_dir: Path | None = None,
    all_dhao: bool = False,
    force: bool = False,
    console: Console | None = None,
) -> tuple[list[Path], Path]:
    """
    解密 MasterData/Dhao/*.dll.bytes 到 MasterData/Dhao/Decrypted/*.dll：
    - 默认仅处理热更业务程序集（如 CDPH 加密的 Assembly-CSharp.dll.bytes 或未列入 metaManifest.txt 的 DLL）；
    - 若 all_dhao=True，则连同 metaManifest.txt 中的 AOT 补充元数据 DLL 一并输出。
    返回 (待反编译的 .dll 路径列表, 解密输出目录)。
    """
    con = console or Console()
    out_dir = decrypted_dir or (dhao_dir / "Decrypted")
    out_dir.mkdir(parents=True, exist_ok=True)

    meta_names = _load_meta_manifest_names(dhao_dir)
    candidates = sorted(dhao_dir.glob("*.dll.bytes"))
    targets: list[Path] = []

    for src in candidates:
        dll_name = src.name[:-6]  # 去掉 ".bytes"
        raw_head = src.read_bytes()[:4]
        is_cdph = raw_head == Crypto.CDPH_MAGIC
        if not all_dhao and not is_cdph and dll_name.lower() in meta_names:
            continue

        dst = out_dir / dll_name
        if force or not dst.is_file() or dst.stat().st_size == 0:
            raw = src.read_bytes()
            dec, changed = Crypto.decrypt_cdph_dll(raw)
            dst.write_bytes(dec)
            if changed:
                con.print(f"[green]✓ 已解密 CDPH 程序集:[/green] {src.name} → {dst.name} ({len(dec) / 1024 / 1024:.2f} MB)")
        targets.append(dst)

    return targets, out_dir


def decompile_one_dll(
    dll_path: Path,
    output_dir: Path,
    reference_dirs: list[Path],
    ilspycmd_bin: str,
    force: bool = False,
) -> tuple[str, str]:
    """使用 ilspycmd -p -r <依赖目录> 将单个解密后的 .dll 反编译为 C# 工程源码。"""
    if not force and output_dir.is_dir() and any(output_dir.rglob("*.cs")):
        return "skip", dll_path.stem

    if force and output_dir.exists():
        shutil.rmtree(output_dir, ignore_errors=True)
    output_dir.mkdir(parents=True, exist_ok=True)

    cmd = [ilspycmd_bin, "-p", "-o", str(output_dir)]
    for ref in reference_dirs:
        if ref.is_dir():
            cmd.extend(["-r", str(ref)])
    cmd.append(str(dll_path))

    proc = subprocess.run(cmd, capture_output=True, text=True, timeout=600)
    if proc.returncode != 0:
        err = (proc.stderr or proc.stdout).strip().splitlines()
        msg = err[-1] if err else f"rc={proc.returncode}"
        return "fail", f"{dll_path.name}: {msg}"

    cs_count = sum(1 for _ in output_dir.rglob("*.cs"))
    if cs_count == 0:
        return "fail", f"{dll_path.name}: 反编译完成但未产出 .cs 文件"
    return "ok", f"{dll_path.name} ({cs_count} 个 .cs)"


def decompile_dhao(
    dhao_dir: Path = C.DHAO_DIR,
    output_root: Path = C.HOTFIX_DIR,
    reference_dir: Path = C.REFERENCE_DIR,
    all_dhao: bool = False,
    force: bool = False,
    jobs: int = 2,
    console: Console | None = None,
) -> dict[str, int]:
    """
    解密并反编译 MasterData/Dhao/ 中的热更程序集到 MasterData/Hotfix/<程序集名>/。
    注意：reference_dir（如 /home/rikka/Games/飞跃虹镜/dll）仅作为 ilspycmd -r 依赖目录，绝不反编译其中内容。
    """
    con = console or Console()
    ilspycmd_bin = _ensure_ilspycmd()

    if not dhao_dir.is_dir():
        con.print(f"[yellow]未找到热更程序集目录: {dhao_dir}[/yellow]")
        return {"ok": 0, "skip": 0, "fail": 0}

    dll_files, dec_dir = prepare_decrypted_dlls(
        dhao_dir=dhao_dir, all_dhao=all_dhao, force=force, console=con
    )
    if not dll_files:
        con.print(f"[yellow]未找到待反编译的热更程序集: {dhao_dir}[/yellow]")
        return {"ok": 0, "skip": 0, "fail": 0}

    # 依赖目录仅作 -r 查找，绝不作为待反编译输入
    ref_dirs: list[Path] = []
    if reference_dir.is_dir():
        ref_dirs.append(reference_dir)
    else:
        con.print(f"[yellow]警告: 依赖目录不存在 ({reference_dir})，可能影响类型解析[/yellow]")
    if dec_dir.is_dir() and dec_dir != reference_dir:
        ref_dirs.append(dec_dir)

    stats = {"ok": 0, "skip": 0, "fail": 0}
    output_root.mkdir(parents=True, exist_ok=True)
    workers = max(1, min(jobs, len(dll_files), 4))

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        console=con,
    )
    with progress:
        task = progress.add_task("ilspycmd 反编译热更程序集", total=len(dll_files))
        with ThreadPoolExecutor(max_workers=workers) as ex:
            futs = {
                ex.submit(
                    decompile_one_dll,
                    dll,
                    output_root / dll.stem,
                    ref_dirs,
                    ilspycmd_bin,
                    force,
                ): dll
                for dll in dll_files
            }
            for fut in as_completed(futs):
                status, msg = fut.result()
                stats[status] += 1
                if status == "fail":
                    con.print(f"[red]反编译失败:[/red] {escape(msg)}")
                elif status == "ok":
                    con.print(f"[green]✓ 反编译完成:[/green] {escape(msg)}")
                progress.advance(task)

    return stats
