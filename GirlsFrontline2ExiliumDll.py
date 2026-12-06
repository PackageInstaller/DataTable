"""《少女前线2：追放》HybridCLR 热更程序集 (Codes/*.dll) 反编译模块。"""

from __future__ import annotations

import shutil
import subprocess
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path

from rich.console import Console
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
)

import GirlsFrontline2ExiliumCrypto as Crypto


def decompile_assembly(
    dll_path: Path,
    output_dir: Path,
    reference_dirs: list[Path] | None = None,
    force: bool = False,
) -> tuple[str, str]:
    """
    使用 ilspycmd -p -r 反编译单个热更 DLL 为 .cs 文件。
    reference_dirs 仅作为 -r 依赖解析目录，不会反编译其中的 DLL。

    返回: (状态 'ok'|'skip'|'fail', 信息)
    """
    if not force and output_dir.is_dir() and any(output_dir.rglob("*.cs")):
        return "skip", dll_path.name

    # 若 DLL 方法体仍处于 HybridCLR 加密状态，先自动就地解密还原标准 IL
    raw_bytes = dll_path.read_bytes()
    dec_bytes, dec_cnt = Crypto.decrypt_hybridclr_dll(raw_bytes)
    if dec_cnt > 0:
        dll_path.write_bytes(dec_bytes)

    ilspycmd = shutil.which("ilspycmd")
    if not ilspycmd:
        return "fail", "未找到 ilspycmd，请确认已安装并在 PATH 中"

    output_dir.mkdir(parents=True, exist_ok=True)
    cmd = [ilspycmd, "-p", "-o", str(output_dir.resolve())]
    for ref in reference_dirs or []:
        if ref is not None and ref.is_dir():
            cmd.extend(["-r", str(ref.resolve())])
    cmd.append(str(dll_path.resolve()))

    try:
        res = subprocess.run(cmd, capture_output=True, text=True, timeout=300)
        cs_count = sum(1 for _ in output_dir.rglob("*.cs"))
        if res.returncode == 0 or cs_count > 0:
            if res.returncode != 0:
                return "ok", f"{dll_path.name} (部分方法体加密，已输出 {cs_count} 个 .cs)"
            return "ok", f"{dll_path.name} ({cs_count} 个 .cs)"
        err = (res.stderr or res.stdout or f"exit code {res.returncode}").strip().splitlines()[0]
        return "fail", f"{dll_path.name}: {err[:200]}"
    except subprocess.TimeoutExpired:
        return "fail", f"{dll_path.name}: ilspycmd 超时 (300s)"
    except Exception as exc:  # noqa: BLE001
        return "fail", f"{dll_path.name}: {exc}"


def decompile_directory(
    codes_dir: Path,
    output_root: Path,
    reference_dir: Path | None = None,
    force: bool = False,
    jobs: int = 4,
    console: Console | None = None,
) -> dict[str, int]:
    """
    批量反编译 codes_dir 下的所有 *.dll 到 output_root/<AssemblyName>/。
    reference_dir（如 dll/）仅作为 -r 引用路径，绝不参与反编译。
    """
    con = console or Console()
    stats = {"ok": 0, "skip": 0, "fail": 0}
    if not codes_dir.is_dir():
        con.print(f"[yellow]未找到程序集目录: {codes_dir}[/yellow]")
        return stats

    dlls = sorted(codes_dir.glob("*.dll"))
    if not dlls:
        return stats

    ref_dirs: list[Path] = []
    if reference_dir is not None and reference_dir.is_dir():
        ref_dirs.append(reference_dir)
    # 同目录的热更 DLL 互相引用时也可通过 -r 解析
    ref_dirs.append(codes_dir)

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=con,
    )

    with progress:
        task = progress.add_task("ilspycmd 反编译 Codes/*.dll", total=len(dlls))
        with ThreadPoolExecutor(max_workers=max(1, min(jobs, len(dlls)))) as ex:
            futs = {
                ex.submit(decompile_assembly, dll, output_root / dll.stem, ref_dirs, force): dll
                for dll in dlls
            }
            for fut in as_completed(futs):
                status, msg = fut.result()
                stats[status] += 1
                if status == "fail":
                    con.print(f"[yellow]反编译失败:[/yellow] {msg}")
                progress.advance(task)

    return stats
