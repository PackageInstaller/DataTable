"""《少女前线2：追放》热更资产下载、解密与整合还原模块（下载与解密/解压线程池完全解耦）。"""

from __future__ import annotations

import os
import zipfile
from concurrent.futures import Future, ThreadPoolExecutor, as_completed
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

import GirlsFrontline2ExiliumApi as Api
import GirlsFrontline2ExiliumConfig as C
import GirlsFrontline2ExiliumCrypto as Crypto


def _strip_assets_prefix(member_name: str) -> str:
    """将 .gf 内置路径 'Assets/ArtsResource/...' 规范化为 'ArtsResource/...'。"""
    norm = member_name.replace("\\", "/").lstrip("/")
    if norm.startswith("Assets/"):
        norm = norm[len("Assets/") :]
    parts = [p for p in norm.split("/") if p not in ("", ".", "..")]
    return "/".join(parts)


def _is_already_synced(entry: Api.VersionEntry, assets_dir: Path) -> bool:
    if entry.is_bundle:
        out_path = assets_dir / "Bundles" / entry.rel_path
        return out_path.is_file() and (entry.size <= 0 or out_path.stat().st_size == entry.size)
    if entry.is_gf:
        marker = assets_dir / ".gf_done" / f"{Path(entry.rel_path).stem}_{entry.md5}.ok"
        return marker.is_file()
    out_path = assets_dir / "Catalog" / entry.rel_path
    return out_path.is_file() and (entry.size <= 0 or out_path.stat().st_size == entry.size)


def _download_to_staging(
    entry: Api.VersionEntry,
    info: Api.ClientResInfo,
    staging_dir: Path,
    retries: int = C.DEFAULT_RETRIES,
) -> Path:
    """仅执行网络流式下载到暂存文件，支持自动重试与断点续传，不做解密/解压工作。"""
    tmp_path = staging_dir / f"{entry.rel_path}.dl"
    return Api.download_file(
        entry.build_urls(info),
        tmp_path,
        expected_size=entry.size,
        expected_md5=entry.md5,
        force=True,
        retries=retries,
    )


def _postprocess_downloaded(
    entry: Api.VersionEntry,
    tmp_path: Path,
    assets_dir: Path,
    decrypt_bundles: bool,
) -> tuple[str, str]:
    """
    在独立解密/解压线程池中执行：
    - .bundle -> 就地 XOR 解密前 0x8000 字节后原子移动到 Assets/Bundles/
    - .gf     -> 解压 ZIP 到 Assets/<内部路径> 并清理暂存文件
    - 其他    -> 原子移动到 Assets/Catalog/
    """
    try:
        if entry.is_bundle:
            if decrypt_bundles:
                Crypto.decrypt_assetbundle_file_inplace(tmp_path)
            out_path = assets_dir / "Bundles" / entry.rel_path
            out_path.parent.mkdir(parents=True, exist_ok=True)
            tmp_path.replace(out_path)
            return "ok", entry.rel_path

        if entry.is_gf:
            with open(tmp_path, "rb") as f:
                magic = f.read(4)
            if magic == b"PK\x03\x04":
                with zipfile.ZipFile(tmp_path, "r") as zf:
                    for m in zf.namelist():
                        if m.endswith("/"):
                            continue
                        rel = _strip_assets_prefix(m)
                        if not rel:
                            continue
                        target = assets_dir / rel
                        target.parent.mkdir(parents=True, exist_ok=True)
                        with zf.open(m, "r") as src, open(target, "wb") as dst:
                            while True:
                                chunk = src.read(256 * 1024)
                                if not chunk:
                                    break
                                dst.write(chunk)
                tmp_path.unlink(missing_ok=True)
            else:
                out_path = assets_dir / "RawGF" / entry.rel_path
                out_path.parent.mkdir(parents=True, exist_ok=True)
                tmp_path.replace(out_path)
            marker = assets_dir / ".gf_done" / f"{Path(entry.rel_path).stem}_{entry.md5}.ok"
            marker.parent.mkdir(parents=True, exist_ok=True)
            marker.write_text(entry.rel_path, encoding="utf-8")
            return "ok", entry.rel_path

        out_path = assets_dir / "Catalog" / entry.rel_path
        out_path.parent.mkdir(parents=True, exist_ok=True)
        tmp_path.replace(out_path)
        return "ok", entry.rel_path
    except Exception as exc:  # noqa: BLE001
        tmp_path.unlink(missing_ok=True)
        return "fail", f"{entry.rel_path}: {exc}"


def sync_assets(
    info: Api.ClientResInfo,
    entries: list[Api.VersionEntry],
    assets_dir: Path = C.ASSETS_DIR,
    only_bundles: bool = False,
    only_gf: bool = False,
    decrypt_bundles: bool = True,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    decrypt_jobs: int = C.DEFAULT_DECRYPT_JOBS,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """
    并发同步并还原热更资产到 Assets/ 目录：
    - 下载线程池（默认 32 线程）专注网络 IO，流式落盘到暂存目录；
    - 独立解密/解压线程池在每个资产下载完成后立刻接手处理，互不阻塞。
    """
    con = console or Console()
    selected = entries
    if only_bundles:
        selected = [e for e in entries if e.is_bundle]
    elif only_gf:
        selected = [e for e in entries if e.is_gf]

    if limit > 0:
        selected = selected[:limit]

    stats = {"ok": 0, "skip": 0, "fail": 0}
    if not selected:
        return stats

    pending: list[Api.VersionEntry] = []
    for entry in selected:
        if not force and _is_already_synced(entry, assets_dir):
            stats["skip"] += 1
        else:
            pending.append(entry)

    if not pending:
        return stats

    staging_dir = assets_dir / ".staging"
    staging_dir.mkdir(parents=True, exist_ok=True)

    dl_workers = max(1, jobs)
    dec_workers = max(1, min(decrypt_jobs, os.cpu_count() or 4))

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=con,
    )

    try:
        remaining = list(pending)
        max_rounds = 3
        for round_idx in range(1, max_rounds + 1):
            failed_entries: list[Api.VersionEntry] = []
            round_label = "" if round_idx == 1 else f" [重试轮 {round_idx - 1}/{max_rounds - 1}]"
            with progress:
                dl_task = progress.add_task(
                    f"下载 {info.platform_label} 资产 ({dl_workers} 线程){round_label}",
                    total=len(remaining),
                )
                dec_task = progress.add_task(
                    f"解密/解压资产 ({dec_workers} 独立线程){round_label}",
                    total=len(remaining),
                )

                post_futures: dict[Future[tuple[str, str]], Api.VersionEntry] = {}
                with (
                    ThreadPoolExecutor(max_workers=dl_workers, thread_name_prefix="dl") as dl_pool,
                    ThreadPoolExecutor(max_workers=dec_workers, thread_name_prefix="dec") as dec_pool,
                ):
                    dl_futs = {
                        dl_pool.submit(_download_to_staging, entry, info, staging_dir, retries): entry
                        for entry in remaining
                    }

                    for dl_fut in as_completed(dl_futs):
                        entry = dl_futs[dl_fut]
                        progress.advance(dl_task)
                        try:
                            tmp_path = dl_fut.result()
                        except Exception as exc:  # noqa: BLE001
                            progress.advance(dec_task)
                            failed_entries.append(entry)
                            if round_idx == max_rounds:
                                con.print(f"[red]下载失败:[/red] {entry.rel_path}: {exc}")
                            continue

                        # 单个资产下载完成后立即异步投递到独立解密/解压池，不阻塞下载线程
                        pf = dec_pool.submit(_postprocess_downloaded, entry, tmp_path, assets_dir, decrypt_bundles)
                        pf.add_done_callback(lambda _: progress.advance(dec_task))
                        post_futures[pf] = entry

                    for pf in as_completed(post_futures):
                        entry = post_futures[pf]
                        status, msg = pf.result()
                        if status == "ok":
                            stats["ok"] += 1
                        else:
                            failed_entries.append(entry)
                            if round_idx == max_rounds:
                                con.print(f"[red]解密/解压失败:[/red] {msg}")

            if not failed_entries:
                remaining = []
                break
            remaining = failed_entries
            if round_idx < max_rounds:
                con.print(f"[yellow]本轮有 {len(remaining)} 个资产失败，正在自动重试...[/yellow]")

        stats["fail"] = len(remaining)
    finally:
        # 清理空的暂存目录
        try:
            if staging_dir.is_dir() and not any(staging_dir.iterdir()):
                staging_dir.rmdir()
        except OSError:
            pass

    return stats
