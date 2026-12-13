#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《テクロノス》（Techcronossx）Addressables 热更资源目录解析与增量下载模块。"""
from __future__ import annotations

import os
import threading
import time
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import requests
from rich.progress import (
    BarColumn,
    DownloadColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)

from TechcronossxCommon import (
    ASSET_MANIFEST_FILE,
    ASSET_STATE_FILE,
    CATALOG_VERSION,
    DEFAULT_ENV,
    DEFAULT_JOBS,
    DEFAULT_PLATFORM,
    DEFAULT_RETRIES,
    HTTP_USER_AGENT,
    assets_platform_dir,
    console,
    get_env_config,
    is_unity_bundle_file,
    load_json_file,
    save_json_file,
)
from UnityCatalogReader import UnityCatalogReader


def _build_session(proxy: Optional[str] = None) -> requests.Session:
    sess = requests.Session()
    sess.headers.update({"User-Agent": HTTP_USER_AGENT})
    if proxy:
        sess.proxies.update({"http": proxy, "https": proxy})
    return sess


def _download_file(
    sess: requests.Session,
    url: str,
    dest: Path,
    expected_size: int = 0,
    retries: int = DEFAULT_RETRIES,
    verify_bundle: bool = False,
) -> Tuple[bool, int]:
    """流式原子下载单个文件，返回 (成功与否, 字节数)。"""
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp = dest.with_suffix(dest.suffix + ".tmp")

    for attempt in range(1, max(1, retries) + 1):
        try:
            got = 0
            with sess.get(url, stream=True, timeout=(15, 120)) as resp:
                resp.raise_for_status()
                declared = int(resp.headers.get("Content-Length", "0") or 0)
                with open(tmp, "wb") as f:
                    for chunk in resp.iter_content(chunk_size=256 * 1024):
                        if chunk:
                            f.write(chunk)
                            got += len(chunk)
            if declared and got != declared:
                raise RuntimeError(f"传输不完整 {got} != {declared}")
            if expected_size and got != expected_size:
                raise RuntimeError(f"大小不匹配 {got} != {expected_size}")
            if verify_bundle and dest.suffix == ".bundle" and not is_unity_bundle_file(tmp):
                raise RuntimeError("非标准 UnityFS 资源包头")
            os.replace(tmp, dest)
            return True, got
        except Exception as exc:  # noqa: BLE001
            if tmp.exists():
                tmp.unlink(missing_ok=True)
            if attempt >= retries:
                console.print(f"[yellow]⚠ 下载失败 {dest.name}: {exc}[/yellow]")
            else:
                time.sleep(0.6 * attempt)
    return False, 0


def sync_catalog(
    out_dir: Path,
    platform: str = DEFAULT_PLATFORM,
    force: bool = False,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    env: str = DEFAULT_ENV,
) -> Tuple[Path, str]:
    """拉取远端 Addressables catalog_1.1.1.hash 与 catalog_1.1.1.bin。"""
    out_dir.mkdir(parents=True, exist_ok=True)
    asset_cdn = get_env_config(env)["asset_cdn"]
    hash_url = f"{asset_cdn}/{platform}/catalog_{CATALOG_VERSION}.hash"
    bin_url = f"{asset_cdn}/{platform}/catalog_{CATALOG_VERSION}.bin"
    hash_path = out_dir / f"catalog_{CATALOG_VERSION}.hash"
    bin_path = out_dir / f"catalog_{CATALOG_VERSION}.bin"

    sess = _build_session(proxy)
    r = sess.get(hash_url, timeout=20)
    r.raise_for_status()
    remote_hash = r.text.strip()

    local_hash = hash_path.read_text(encoding="utf-8").strip() if hash_path.is_file() else ""
    if not force and bin_path.is_file() and local_hash == remote_hash:
        console.print(
            f"[green]✓ 资产目录已是最新[/green] ({env}/{platform}, hash={remote_hash[:12]}…)"
        )
        return bin_path, remote_hash

    console.print(
        f"[cyan]正在下载资产目录[/cyan] \\[{env}] {platform}/catalog_{CATALOG_VERSION}.bin "
        f"(hash={remote_hash[:12]}…)..."
    )
    ok, got = _download_file(sess, bin_url, bin_path, retries=retries)
    if not ok:
        raise RuntimeError(f"下载 catalog 失败: {bin_url}")
    hash_path.write_text(remote_hash + "\n", encoding="utf-8")
    console.print(f"[green]✔ catalog 下载完成[/green] ({got / (1024 * 1024):.2f} MB)")
    return bin_path, remote_hash


def parse_remote_entries(
    catalog_path: Path,
    platform: str,
    env: str = DEFAULT_ENV,
) -> List[Dict[str, Any]]:
    """从二进制 Addressables catalog 提取全部可下载远端资源（AssetBundle + CRI）。"""
    asset_cdn = get_env_config(env)["asset_cdn"]
    reader = UnityCatalogReader(str(catalog_path))
    raw_list = reader.get_asset_list()

    seen: Dict[str, Dict[str, Any]] = {}
    for item in raw_list:
        provider = str(item.get("provider_id") or "")
        if "AssetBundleProvider" in provider:
            kind = "bundle"
        elif "CriResourceProvider" in provider:
            kind = "cri"
        else:
            continue

        iid = str(item.get("internal_id") or "").replace("\\", "/")
        if "{RemoteLoadPath}" not in iid:
            continue

        rel_url = iid.replace("{RemoteLoadPath}/", "").lstrip("/")
        filename = rel_url.rsplit("/", 1)[-1]
        if filename in seen:
            continue

        url = f"{asset_cdn}/{rel_url}"
        seen[filename] = {
            "name": filename,
            "kind": kind,
            "bundle_name": str(item.get("bundle_name") or ""),
            "hash": str(item.get("hash") or ""),
            "size": int(item.get("bundle_size") or 0),
            "url": url,
            "platform": platform,
            "env": env,
        }

    return sorted(seen.values(), key=lambda x: (x["kind"], x["name"]))


def sync_assets(
    out_root: Optional[str] = None,
    platform: str = DEFAULT_PLATFORM,
    only: str = "all",
    jobs: int = DEFAULT_JOBS,
    retries: int = DEFAULT_RETRIES,
    force: bool = False,
    verify: bool = False,
    limit: int = 0,
    proxy: Optional[str] = None,
    env: str = DEFAULT_ENV,
) -> Dict[str, Any]:
    """增量同步 PC/移动端热更资源（AssetBundle + CRI）到 Assets/<platform>/（review 写入 Assets_review/<platform>/）。"""
    out_dir = assets_platform_dir(out_root, platform, env=env)
    catalog_path, catalog_hash = sync_catalog(
        out_dir, platform=platform, force=force, retries=retries, proxy=proxy, env=env
    )

    entries_all = parse_remote_entries(catalog_path, platform, env=env)
    if only == "bundle":
        entries = [e for e in entries_all if e["kind"] == "bundle"]
    elif only == "cri":
        entries = [e for e in entries_all if e["kind"] == "cri"]
    else:
        entries = entries_all

    if limit > 0:
        entries = entries[:limit]

    state_path = out_dir / ASSET_STATE_FILE
    state = {} if force else load_json_file(state_path)
    files_state: Dict[str, Dict[str, Any]] = dict(state.get("files") or {})

    # 识别同逻辑 bundle_name 已换新 hash 的旧文件，下载完后自动清理
    latest_by_bname: Dict[str, str] = {
        e["bundle_name"]: e["name"] for e in entries_all if e.get("bundle_name")
    }

    targets: List[Dict[str, Any]] = []
    skipped = 0
    for e in entries:
        dest = out_dir / e["name"]
        if not force and dest.is_file():
            size_ok = not e["size"] or dest.stat().st_size == e["size"]
            bundle_ok = (not verify) or e["kind"] != "bundle" or is_unity_bundle_file(dest)
            if size_ok and bundle_ok:
                skipped += 1
                files_state[e["name"]] = {
                    "kind": e["kind"],
                    "bundle_name": e["bundle_name"],
                    "hash": e["hash"],
                    "size": e["size"],
                }
                continue
        targets.append(e)

    total_bytes = sum(e["size"] for e in targets)
    console.print(
        f"[cyan]资产清单 ({env}/{platform}/{only})[/cyan] "
        f"总计 {len(entries)} 个 | 跳过 {skipped} 个 | 待下载 {len(targets)} 个 "
        f"({total_bytes / (1024 * 1024):.2f} MB)"
    )

    ok = fail = 0
    lock = threading.Lock()
    tls = threading.local()

    def _get_sess() -> requests.Session:
        s = getattr(tls, "sess", None)
        if s is None:
            s = _build_session(proxy)
            tls.sess = s
        return s

    if targets:
        progress = Progress(
            SpinnerColumn(),
            TextColumn("[progress.description]{task.description}"),
            BarColumn(),
            DownloadColumn(),
            TransferSpeedColumn(),
            TimeElapsedColumn(),
            TimeRemainingColumn(),
            console=console,
        )
        with progress:
            dl_task = progress.add_task(
                f"[cyan]下载 {platform}[/cyan]",
                total=total_bytes if total_bytes > 0 else len(targets),
            )

            def _worker(entry: Dict[str, Any]) -> Tuple[Dict[str, Any], bool, int]:
                success, got = _download_file(
                    _get_sess(),
                    entry["url"],
                    out_dir / entry["name"],
                    expected_size=entry["size"],
                    retries=retries,
                    verify_bundle=verify,
                )
                return entry, success, got

            with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
                futs = [pool.submit(_worker, e) for e in targets]
                for fut in as_completed(futs):
                    entry, success, got = fut.result()
                    with lock:
                        if success:
                            ok += 1
                            files_state[entry["name"]] = {
                                "kind": entry["kind"],
                                "bundle_name": entry["bundle_name"],
                                "hash": entry["hash"],
                                "size": entry["size"] or got,
                            }
                        else:
                            fail += 1
                        progress.advance(dl_task, got if total_bytes > 0 else 1)

    # 清理同逻辑包已被新 hash 取代的过时文件（仅全量模式且无失败时执行）
    cleaned = 0
    if only == "all" and limit == 0 and fail == 0:
        for old_name in list(files_state.keys()):
            rec = files_state.get(old_name) or {}
            bname = rec.get("bundle_name")
            if bname and bname in latest_by_bname and latest_by_bname[bname] != old_name:
                old_p = out_dir / old_name
                if old_p.is_file():
                    old_p.unlink(missing_ok=True)
                    cleaned += 1
                files_state.pop(old_name, None)

    save_json_file(
        out_dir / ASSET_MANIFEST_FILE,
        {
            "env": env,
            "platform": platform,
            "catalog_version": CATALOG_VERSION,
            "catalog_hash": catalog_hash,
            "total_remote_files": len(entries_all),
            "bundle_count": sum(1 for e in entries_all if e["kind"] == "bundle"),
            "cri_count": sum(1 for e in entries_all if e["kind"] == "cri"),
            "total_size_bytes": sum(e["size"] for e in entries_all),
        },
        indent=2,
    )
    save_json_file(
        state_path,
        {
            "env": env,
            "platform": platform,
            "catalog_hash": catalog_hash,
            "files": files_state,
        },
        indent=2,
    )

    console.print(
        f"[bold green]✔ 资产同步完成 ({env}/{platform})[/bold green] "
        f"下载={ok} 跳过={skipped} 失败={fail}"
        + (f" 清理过期包={cleaned}" if cleaned else "")
        + f" -> {out_dir}"
    )
    return {
        "env": env,
        "platform": platform,
        "catalog_hash": catalog_hash,
        "downloaded": ok,
        "skipped": skipped,
        "failed": fail,
        "cleaned": cleaned,
    }
