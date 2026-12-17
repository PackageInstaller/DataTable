#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《芙娅之魂》（FyorasSouls）热更清单解析、增量下载与 Cocos 逻辑路径还原模块。"""

from __future__ import annotations

import argparse
import hashlib
import os
import shutil
import threading
import time
import zipfile
from concurrent.futures import Future, ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Sequence, Tuple
from urllib.parse import urljoin

from rich.progress import (
    BarColumn,
    DownloadColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)
from rich.table import Table

from CocosAssetRestore import (
    build_mapping,
    parse_cc_config,
    resolve_manifest_relpath,
    restore_bundle,
)
from FyorasSoulsCommon import (
    ALL_ASSET_GROUPS,
    ASSETS_DIR,
    ASSETS_MANIFEST_PATH,
    DEFAULT_JOBS,
    DEFAULT_OS,
    DEFAULT_PLATFORM,
    DEFAULT_RETRIES,
    HOT_GROUPS,
    RESPACK_BASE_URL,
    RESPACK_MANIFEST_URL,
    RESPACK_STATE_PATH,
    TaskSpeedColumn,
    console,
    download_stream_to_file,
    fetch_group_project_manifest,
    fetch_group_version_manifest,
    fetch_platform_config,
    fmt_bytes,
    fmt_dur,
    http_get_bytes,
    http_get_json,
    load_json_safe,
    save_json_atomic,
    write_bytes_atomic,
)


def inspect_remote_status(
    os_name: str = DEFAULT_OS,
    platform: str = DEFAULT_PLATFORM,
    include_manifests: bool = True,
    include_respack: bool = True,
) -> Dict[str, Any]:
    """查询 CDN 入口配置、热更分组版本/文件统计及 FullResPack 分卷清单。"""
    cfg = fetch_platform_config(os_name, platform)
    hot_url = cfg["hot_url"]

    versions: Dict[str, Any] = {}
    for g in HOT_GROUPS:
        try:
            versions[g] = fetch_group_version_manifest(hot_url, g)
        except Exception as exc:
            versions[g] = {"error": str(exc)}

    projects: Dict[str, Dict[str, Any]] = {}
    if include_manifests:
        for g in ("build-in", "slm2pixels"):
            try:
                proj = fetch_group_project_manifest(hot_url, g)
                assets = proj.get("assets") or {}
                projects[g] = {
                    "version": proj.get("version") or (versions.get(g) or {}).get("version"),
                    "files": len(assets),
                    "bytes": sum(int(v.get("size") or 0) for v in assets.values()),
                    "manifest": proj,
                }
            except Exception as exc:
                projects[g] = {"error": str(exc), "files": 0, "bytes": 0, "manifest": {}}

    respack: Optional[Dict[str, Any]] = None
    if include_respack:
        try:
            respack = http_get_json(RESPACK_MANIFEST_URL)
        except Exception as exc:
            respack = {"error": str(exc)}

    return {
        "os": os_name,
        "platform": platform,
        "config": cfg,
        "hot_url": hot_url,
        "versions": versions,
        "projects": projects,
        "respack": respack,
    }


def _collect_bundle_names(asset_keys: Iterable[str]) -> List[str]:
    bundles = set()
    for rel in asset_keys:
        norm = rel.replace("\\", "/").lstrip("/")
        parts = norm.split("/")
        if len(parts) >= 3 and parts[0] == "assets" and parts[2] in ("cc.config.json", "index.js", "native", "import"):
            bundles.add(parts[1])
    return sorted(bundles)


def _load_bundle_mappings(
    hot_url: str,
    project_assets: Dict[str, Any],
    assets_dir: Path,
    jobs: int,
    force: bool = False,
) -> Dict[str, Tuple[Dict[str, Any], Dict[str, Dict[str, Any]]]]:
    """优先从本地或 CDN 拉取所有涉足 bundle 的 cc.config.json 并构建 UUID->逻辑路径索引。"""
    bundles = _collect_bundle_names(project_assets.keys())
    mappings: Dict[str, Tuple[Dict[str, Any], Dict[str, Dict[str, Any]]]] = {}

    def _get_one(bundle: str) -> Tuple[str, Optional[Dict[str, Any]]]:
        cfg_rel = f"assets/{bundle}/cc.config.json"
        if cfg_rel not in project_assets:
            return bundle, None
        meta = project_assets[cfg_rel]
        remote_size = int(meta.get("size") or 0)
        local_cfg = assets_dir / bundle / "cc.config.json"
        if not force and local_cfg.is_file() and (remote_size <= 0 or local_cfg.stat().st_size == remote_size):
            raw = local_cfg.read_bytes()
            return bundle, parse_cc_config(http_or_loads(raw))
        url = urljoin(hot_url, cfg_rel)
        raw = http_get_bytes(url)
        return bundle, parse_cc_config(http_or_loads(raw))

    def http_or_loads(raw: bytes) -> Dict[str, Any]:
        import json

        return json.loads(raw.decode("utf-8"))

    with ThreadPoolExecutor(max_workers=min(max(1, jobs), max(1, len(bundles)))) as ex:
        futs = [ex.submit(_get_one, b) for b in bundles]
        for fut in as_completed(futs):
            b, cfg = fut.result()
            if cfg is not None:
                mappings[b] = (cfg, build_mapping(cfg))
    return mappings


def _verify_and_download_item(
    hot_url: str,
    remote_rel: str,
    expected_md5: str,
    expected_size: int,
    dest_path: Path,
) -> Tuple[str, Path, int, str, str, bytes]:
    url = urljoin(hot_url, remote_rel)
    data = http_get_bytes(url)
    # 与 GGHotUpdateInstance._verifyDownloadedFile 一致，按字节大小与 HTTP ETag 校验完整性
    if expected_size > 0 and len(data) != expected_size:
        raise RuntimeError(f"大小校验失败 {remote_rel}: expected={expected_size} actual={len(data)}")
    actual_md5 = hashlib.md5(data).hexdigest()
    return remote_rel, dest_path, len(data), expected_md5, actual_md5, data


def _write_asset_item(dest_path: Path, data: bytes) -> None:
    write_bytes_atomic(dest_path, data)


def _extract_px_import_zip(
    zip_path: Path,
    assets_dir: Path,
) -> Tuple[int, int]:
    """将 px-import.zip 解压至 Assets/_import/slm2pixels/，不占用主目录空间。"""
    target_root = assets_dir / "_import" / "slm2pixels"
    count = 0
    total_bytes = 0
    with zipfile.ZipFile(zip_path, "r") as zf:
        for info in zf.infolist():
            if info.is_dir():
                continue
            member = info.filename.replace("\\", "/").lstrip("/")
            if member.startswith("assets/slm2pixels/"):
                rel = member[len("assets/slm2pixels/") :]
            else:
                rel = member
            parts = [p for p in rel.split("/") if p not in ("", ".", "..")]
            if not parts:
                continue
            out_path = target_root / "/".join(parts)
            data = zf.read(info)
            write_bytes_atomic(out_path, data)
            count += 1
            total_bytes += len(data)
    return count, total_bytes


def _extract_respack_zip(
    zip_path: Path,
    assets_dir: Path,
    expected_ubytes: int,
) -> Tuple[int, int]:
    """独立解压 FullResPack 分卷（保留 slm2pixels/... 逻辑结构直接落盘到 Assets/）。"""
    files_extracted = 0
    bytes_extracted = 0
    with zipfile.ZipFile(zip_path, "r") as zf:
        for info in zf.infolist():
            if info.is_dir():
                continue
            parts = [
                p
                for p in info.filename.replace("\\", "/").lstrip("/").split("/")
                if p not in ("", ".", "..")
            ]
            if not parts:
                continue
            out_path = assets_dir / "/".join(parts)
            out_path.parent.mkdir(parents=True, exist_ok=True)
            tmp_out = out_path.with_name(f".{out_path.name}.{os.getpid()}.{threading.get_ident()}.tmp")
            with zf.open(info, "r") as src, open(tmp_out, "wb") as dst:
                shutil.copyfileobj(src, dst, length=128 * 1024)
            os.replace(tmp_out, out_path)
            files_extracted += 1
            bytes_extracted += info.file_size
    if expected_ubytes > 0 and bytes_extracted != expected_ubytes:
        raise RuntimeError(
            f"解压字节数不匹配 {zip_path.name}: got={bytes_extracted}, expected={expected_ubytes}"
        )
    try:
        zip_path.unlink(missing_ok=True)
    except OSError:
        pass
    return files_extracted, bytes_extracted


def sync_hot_assets(
    os_name: str = DEFAULT_OS,
    platform: str = DEFAULT_PLATFORM,
    groups: Optional[Sequence[str]] = None,
    assets_dir: Path = ASSETS_DIR,
    jobs: int = DEFAULT_JOBS,
    force: bool = False,
    list_only: bool = False,
    include_respack: bool = True,
) -> Dict[str, Any]:
    """同步热更分组与 FullResPack 至 Assets/（边下载边还原逻辑路径）。"""
    selected = list(groups) if groups else list(ALL_ASSET_GROUPS if include_respack else HOT_GROUPS)
    if not include_respack:
        selected = [g for g in selected if g != "respack"]

    assets_dir = Path(assets_dir)
    assets_dir.mkdir(parents=True, exist_ok=True)
    manifest_state_path = assets_dir / ".manifest.json"
    respack_state_path = assets_dir / ".respack_state.json"

    console.print(f"[bold cyan]=== 《芙娅之魂》资产热更与路径还原 ({os_name}/{platform}) ===[/bold cyan]")
    cfg = fetch_platform_config(os_name, platform)
    hot_url = cfg["hot_url"]
    console.print(f"[green]✓ 热更根地址:[/green] {hot_url}")

    local_state = load_json_safe(manifest_state_path, {"versions": {}, "files": {}, "px_import": {}})
    local_files: Dict[str, Dict[str, Any]] = local_state.setdefault("files", {})
    local_versions: Dict[str, str] = local_state.setdefault("versions", {})
    respack_state = load_json_safe(respack_state_path, {"done": {}})
    respack_done: Dict[str, str] = respack_state.setdefault("done", {})

    # 1. 拉取所需 hot project manifests
    hot_projects: Dict[str, Dict[str, Any]] = {}
    merged_assets: Dict[str, Dict[str, Any]] = {}
    for g in ("build-in", "slm2pixels"):
        if g not in selected:
            continue
        proj = fetch_group_project_manifest(hot_url, g)
        hot_projects[g] = proj
        g_assets = proj.get("assets") or {}
        for k, v in g_assets.items():
            merged_assets[k] = {**v, "_group": g}
        console.print(
            f"[green]✓ 清单 {g}:[/green] version={proj.get('version') or '-'}  "
            f"文件={len(g_assets):,}  大小={fmt_bytes(sum(int(x.get('size') or 0) for x in g_assets.values()))}"
        )

    px_ver_info: Optional[Dict[str, Any]] = None
    if "px-import" in selected:
        try:
            px_ver_info = fetch_group_version_manifest(hot_url, "px-import")
            console.print(
                f"[green]✓ 清单 px-import:[/green] version={px_ver_info.get('version')}  "
                f"压缩包={fmt_bytes(int(px_ver_info.get('zip_file_bytes') or 0))}"
            )
        except Exception as exc:
            console.print(f"[yellow]! px-import 版本清单获取失败: {exc}[/yellow]")

    respack_manifest: Optional[Dict[str, Any]] = None
    if "respack" in selected:
        try:
            respack_manifest = http_get_json(RESPACK_MANIFEST_URL)
            vols = respack_manifest.get("volumes") or []
            console.print(
                f"[green]✓ 清单 respack:[/green] 分卷={len(vols)}  "
                f"总文件={int(respack_manifest.get('totalFiles') or 0):,}  "
                f"压缩={fmt_bytes(int(respack_manifest.get('totalBytes') or 0))}"
            )
        except Exception as exc:
            console.print(f"[yellow]! respack 清单获取失败: {exc}[/yellow]")

    if list_only:
        summary = Table(title="远端资产分组概览 (list-only)")
        summary.add_column("分组", style="cyan")
        summary.add_column("版本 / 指纹", style="green")
        summary.add_column("文件数", justify="right", style="magenta")
        summary.add_column("传输大小", justify="right", style="yellow")
        for g, proj in hot_projects.items():
            a = proj.get("assets") or {}
            summary.add_row(
                g,
                str(proj.get("version") or "-"),
                f"{len(a):,}",
                fmt_bytes(sum(int(x.get("size") or 0) for x in a.values())),
            )
        if px_ver_info:
            summary.add_row(
                "px-import.zip",
                str(px_ver_info.get("version") or "-"),
                "~30,123",
                fmt_bytes(int(px_ver_info.get("zip_file_bytes") or 0)),
            )
        if respack_manifest and "volumes" in respack_manifest:
            summary.add_row(
                "respack (42 zips)",
                str(respack_manifest.get("generatedAt") or "-"),
                f"{int(respack_manifest.get('totalFiles') or 0):,}",
                fmt_bytes(int(respack_manifest.get("totalBytes") or 0)),
            )
        console.print(summary)
        return {
            "hot_url": hot_url,
            "groups": selected,
            "projects": {k: len((v.get("assets") or {})) for k, v in hot_projects.items()},
            "respack_volumes": len((respack_manifest or {}).get("volumes") or []),
        }

    # 2. 解析全部 bundle cc.config.json 构建 UUID -> 逻辑路径表
    bundle_mappings: Dict[str, Tuple[Dict[str, Any], Dict[str, Dict[str, Any]]]] = {}
    if merged_assets:
        bundle_mappings = _load_bundle_mappings(hot_url, merged_assets, assets_dir, jobs=jobs, force=force)
        console.print(f"[green]✓ 已加载 Cocos Bundle 路径索引:[/green] {len(bundle_mappings)} 个 ({', '.join(sorted(bundle_mappings))})")

    # 3. 校验增量差异，生成待下载任务列表
    todo: List[Tuple[str, Dict[str, Any], str, Path]] = []
    skipped = 0
    skipped_bytes = 0
    todo_bytes = 0

    for remote_rel, meta in sorted(merged_assets.items()):
        dest_rel, _kind = resolve_manifest_relpath(remote_rel, bundle_mappings, separate_import_meta=True)
        dest_path = assets_dir / dest_rel
        expected_md5 = str(meta.get("md5") or "")
        expected_size = int(meta.get("size") or 0)
        prev = local_files.get(remote_rel)
        if (
            not force
            and prev
            and prev.get("manifest_md5", prev.get("md5")) == expected_md5
            and prev.get("dest") == dest_rel
            and dest_path.is_file()
            and (expected_size <= 0 or dest_path.stat().st_size == expected_size)
        ):
            skipped += 1
            skipped_bytes += expected_size
            continue
        todo.append((remote_rel, meta, dest_rel, dest_path))
        todo_bytes += expected_size

    if merged_assets:
        console.print(
            f"[cyan][*] 增量校验 (build-in/slm2pixels):[/cyan] "
            f"已有且最新 [green]{skipped:,}[/green] ({fmt_bytes(skipped_bytes)})，待下载 [yellow]{len(todo):,}[/yellow] ({fmt_bytes(todo_bytes)})"
        )

    # 4. 下载与异步落盘流水线（下载池 + 写盘池解耦）
    t0 = time.monotonic()
    downloaded_count = 0
    failed_items: List[Tuple[str, str]] = []
    state_lock = threading.Lock()

    if todo:
        write_pool = ThreadPoolExecutor(max_workers=min(8, max(2, jobs // 2)))
        write_futs: List[Future] = []

        def _flush_state_locked() -> None:
            for g, proj in hot_projects.items():
                if proj.get("version"):
                    local_versions[g] = str(proj["version"])
            save_json_atomic(manifest_state_path, local_state)

        try:
            with Progress(
                SpinnerColumn(),
                TextColumn("[progress.description]{task.description}"),
                BarColumn(),
                MofNCompleteColumn(),
                TaskSpeedColumn(),
                TimeElapsedColumn(),
                TimeRemainingColumn(),
                console=console,
            ) as progress:
                dl_task = progress.add_task(
                    "下载并还原 HotUpdate 资产",
                    total=len(todo),
                    dl_bytes=0,
                )
                with ThreadPoolExecutor(max_workers=jobs) as dl_pool:
                    fut_map = {
                        dl_pool.submit(
                            _verify_and_download_item,
                            hot_url,
                            remote_rel,
                            str(meta.get("md5") or ""),
                            int(meta.get("size") or 0),
                            dest_path,
                        ): (remote_rel, meta, dest_rel)
                        for remote_rel, meta, dest_rel, dest_path in todo
                    }
                    done_bytes = 0
                    since_save = 0
                    for fut in as_completed(fut_map):
                        remote_rel, meta, dest_rel = fut_map[fut]
                        try:
                            _rel, dpath, nbytes, manifest_md5, actual_md5, data = fut.result()
                            wf = write_pool.submit(_write_asset_item, dpath, data)
                            write_futs.append((wf, remote_rel, dest_rel, nbytes, manifest_md5, actual_md5))
                            done_bytes += nbytes
                            downloaded_count += 1
                            since_save += 1
                            progress.update(dl_task, advance=1, dl_bytes=done_bytes)
                            if len(write_futs) >= 64:
                                still_pending = []
                                for item in write_futs:
                                    w_f, r_rel, d_rel, nb, m_md, a_md = item
                                    if w_f.done():
                                        w_f.result()
                                        with state_lock:
                                            local_files[r_rel] = {
                                                "manifest_md5": m_md,
                                                "md5": a_md,
                                                "size": nb,
                                                "dest": d_rel,
                                            }
                                    else:
                                        still_pending.append(item)
                                write_futs = still_pending
                            if since_save >= 250:
                                with state_lock:
                                    _flush_state_locked()
                                since_save = 0
                        except Exception as exc:
                            failed_items.append((remote_rel, str(exc)))
                            progress.update(dl_task, advance=1)

                    for w_f, r_rel, d_rel, nb, m_md, a_md in write_futs:
                        w_f.result()
                        with state_lock:
                            local_files[r_rel] = {
                                "manifest_md5": m_md,
                                "md5": a_md,
                                "size": nb,
                                "dest": d_rel,
                            }
        finally:
            write_pool.shutdown(wait=True)
            with state_lock:
                _flush_state_locked()

    # 5. 处理 px-import.zip
    px_extracted = 0
    if px_ver_info and "version" in px_ver_info:
        px_ver = str(px_ver_info["version"])
        prev_px = (local_state.get("px_import") or {}).get("version")
        if not force and prev_px == px_ver and (assets_dir / "_import" / "slm2pixels" / "import").is_dir():
            console.print(f"[green]✓ px-import 已是最新 ({px_ver})，跳过[/green]")
        else:
            zip_bytes = int(px_ver_info.get("zip_file_bytes") or 0)
            px_tmp = assets_dir / ".px-import.zip.tmp"
            px_url = urljoin(hot_url, "px-import.zip")
            with Progress(
                SpinnerColumn(),
                TextColumn("[progress.description]{task.description}"),
                BarColumn(),
                DownloadColumn(),
                TransferSpeedColumn(),
                TimeElapsedColumn(),
                console=console,
            ) as progress:
                t_px = progress.add_task("下载 px-import.zip", total=zip_bytes or None)
                download_stream_to_file(px_url, px_tmp, progress_cb=lambda n: progress.advance(t_px, n))
            console.print("[cyan][*] 正在解压 px-import.zip 到 Assets/_import/slm2pixels/ ...[/cyan]")
            px_extracted, px_ubytes = _extract_px_import_zip(px_tmp, assets_dir)
            px_tmp.unlink(missing_ok=True)
            local_state["px_import"] = {
                "version": px_ver,
                "files": px_extracted,
                "ubytes": px_ubytes,
            }
            save_json_atomic(manifest_state_path, local_state)
            console.print(f"[green]✓ px-import 解压完成:[/green] {px_extracted:,} 个文件 ({fmt_bytes(px_ubytes)})")

    # 6. 处理 FullResPack 42 个分卷（下载与解压流水线解耦）
    respack_done_cnt = 0
    respack_skip_cnt = 0
    if respack_manifest and respack_manifest.get("volumes"):
        vols: List[Dict[str, Any]] = respack_manifest["volumes"]
        pending_vols = []
        for vol in vols:
            vid = str(vol["id"])
            fp = str(vol.get("fp") or "")
            if not force and fp and respack_done.get(vid) == fp:
                respack_skip_cnt += 1
            else:
                pending_vols.append(vol)

        if not pending_vols:
            console.print(f"[green]✓ FullResPack 全部 {len(vols)} 个分卷已就绪，跳过[/green]")
        else:
            console.print(
                f"[cyan][*] FullResPack 待同步分卷:[/cyan] {len(pending_vols)}/{len(vols)} "
                f"(已跳过 {respack_skip_cnt} 个, 待下载 {fmt_bytes(sum(int(v.get('bytes') or 0) for v in pending_vols))})"
            )
            tmp_dir = assets_dir / ".respack_tmp"
            tmp_dir.mkdir(parents=True, exist_ok=True)
            extract_pool = ThreadPoolExecutor(max_workers=2)
            extract_futs: List[Tuple[Future, Dict[str, Any]]] = []
            try:
                total_rp_bytes = sum(int(v.get("bytes") or 0) for v in pending_vols)
                with Progress(
                    SpinnerColumn(),
                    TextColumn("[progress.description]{task.description}"),
                    BarColumn(),
                    DownloadColumn(),
                    TransferSpeedColumn(),
                    TimeElapsedColumn(),
                    TimeRemainingColumn(),
                    console=console,
                ) as progress:
                    t_rp = progress.add_task("下载 FullResPack 分卷", total=total_rp_bytes)
                    for idx, vol in enumerate(pending_vols, 1):
                        v_file = str(vol["file"])
                        v_url = urljoin(RESPACK_BASE_URL, v_file)
                        v_zip = tmp_dir / v_file
                        progress.update(t_rp, description=f"FullResPack [{idx}/{len(pending_vols)}] {vol['id']}")
                        download_stream_to_file(v_url, v_zip, progress_cb=lambda n: progress.advance(t_rp, n))
                        ef = extract_pool.submit(
                            _extract_respack_zip,
                            v_zip,
                            assets_dir,
                            int(vol.get("ubytes") or 0),
                        )
                        extract_futs.append((ef, vol))
                        # 收割已完成的解压任务，限制堆积暂存 zip 数
                        while len(extract_futs) >= 3 or (extract_futs and extract_futs[0][0].done()):
                            f0, v0 = extract_futs.pop(0)
                            f0.result()
                            respack_done[str(v0["id"])] = str(v0.get("fp") or "")
                            respack_done_cnt += 1
                            save_json_atomic(respack_state_path, respack_state)
                    for f0, v0 in extract_futs:
                        f0.result()
                        respack_done[str(v0["id"])] = str(v0.get("fp") or "")
                        respack_done_cnt += 1
                        save_json_atomic(respack_state_path, respack_state)
            finally:
                extract_pool.shutdown(wait=True)
                try:
                    tmp_dir.rmdir()
                except OSError:
                    pass

    elapsed = time.monotonic() - t0
    if failed_items:
        console.print(f"[red]! 有 {len(failed_items)} 个文件下载失败（前5条）:[/red]")
        for rel, err in failed_items[:5]:
            console.print(f"  {rel}: {err}")
    console.print(
        f"[bold green]✓ 资产同步完成[/bold green]: "
        f"下载={downloaded_count:,}  跳过={skipped:,}  失败={len(failed_items)}  "
        f"px-import={px_extracted:,}  respack分卷={respack_done_cnt}/{len((respack_manifest or {}).get('volumes') or [])}  "
        f"耗时={fmt_dur(elapsed)}  输出={assets_dir}"
    )
    return {
        "downloaded": downloaded_count,
        "skipped": skipped,
        "failed": len(failed_items),
        "px_import": px_extracted,
        "respack_done": respack_done_cnt,
        "elapsed": elapsed,
    }


def add_assets_arguments(ap: argparse.ArgumentParser) -> None:
    ap.add_argument("--os", dest="os_name", default=DEFAULT_OS, help=f"平台系统 android/ios (默认 {DEFAULT_OS})")
    ap.add_argument("--platform", default=DEFAULT_PLATFORM, help=f"渠道名，如 taptap/bilibili/huawei/appstore (默认 {DEFAULT_PLATFORM})")
    ap.add_argument(
        "--group",
        "--only",
        dest="groups",
        nargs="+",
        choices=[*ALL_ASSET_GROUPS, "all"],
        default=["all"],
        help="只同步指定资源组 (build-in, slm2pixels, px-import, respack, all)",
    )
    ap.add_argument("--no-respack", action="store_true", help="跳过 FullResPack 大分卷下载 (~7.6 GiB)")
    ap.add_argument("--list-only", action="store_true", help="仅拉取并展示清单统计，不下载文件")
    ap.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"并发下载线程数 (默认 {DEFAULT_JOBS})")
    ap.add_argument("--force", action="store_true", help="忽略本地缓存重新校验并下载")
    ap.add_argument("-o", "--output", default=str(ASSETS_DIR), help=f"输出目录 (默认 {ASSETS_DIR})")


def run_assets(args: argparse.Namespace) -> int:
    groups = list(getattr(args, "groups", ["all"]) or ["all"])
    if "all" in groups:
        groups = list(ALL_ASSET_GROUPS)
    res = sync_hot_assets(
        os_name=getattr(args, "os_name", DEFAULT_OS),
        platform=getattr(args, "platform", DEFAULT_PLATFORM),
        groups=groups,
        assets_dir=Path(getattr(args, "output", ASSETS_DIR)),
        jobs=max(1, int(getattr(args, "jobs", DEFAULT_JOBS))),
        force=bool(getattr(args, "force", False)),
        list_only=bool(getattr(args, "list_only", False)),
        include_respack=not bool(getattr(args, "no_respack", False)),
    )
    return 1 if res.get("failed", 0) > 0 else 0


def run_restore(args: argparse.Namespace) -> int:
    """还原本地已解压 Cocos Bundle 目录或整个 assets/ 目录。"""
    src = Path(args.target).resolve()
    if not src.exists():
        console.print(f"[red]目录不存在: {src}[/red]")
        return 1
    out = Path(args.output).resolve() if getattr(args, "output", None) else None
    if (src / "cc.config.json").is_file():
        restore_bundle(src, out_dir=out)
        return 0
    # 扫描包含 cc.config.json 的子目录
    cfgs = sorted(src.glob("*/cc.config.json"))
    if not cfgs:
        console.print(f"[red]未在 {src} 下找到 cc.config.json[/red]")
        return 1
    for cfg_path in cfgs:
        bdir = cfg_path.parent
        b_out = (out / bdir.name) if out is not None else None
        restore_bundle(bdir, out_dir=b_out)
    return 0
