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

# 资产分类子目录：普通 Unity AssetBundle 与 CRI 音视频分开放置
BUNDLE_SUBDIR = "Bundle"
VIDEO_SUBDIR = "Video"
AUDIO_SUBDIR = "Audio"
CRI_FALLBACK_SUBDIR = "Cri"
CRI_CANDIDATE_LAYOUTS: Tuple[Tuple[str, str], ...] = (
    (VIDEO_SUBDIR, ".usm"),
    (AUDIO_SUBDIR, ".acb"),
    (AUDIO_SUBDIR, ".awb"),
    (AUDIO_SUBDIR, ".acf"),
    (CRI_FALLBACK_SUBDIR, ""),
)


def classify_cri_file(path: Path) -> Tuple[str, str]:
    """根据文件魔数区分 CRI 音视频类型，返回 (目标子目录, 推荐扩展名)。"""
    try:
        with open(path, "rb") as f:
            head = f.read(4096)
    except OSError:
        return CRI_FALLBACK_SUBDIR, ""

    magic = head[:4]
    if magic == b"CRID":
        return VIDEO_SUBDIR, ".usm"
    if magic == b"AFS2":
        return AUDIO_SUBDIR, ".awb"
    if magic == b"@UTF":
        # CRI Atom CueSheet 包含 CueTable -> .acb；否则为全局配置 .acf
        if b"CueTable" in head:
            return AUDIO_SUBDIR, ".acb"
        return AUDIO_SUBDIR, ".acf"
    return CRI_FALLBACK_SUBDIR, ""


def _resolve_existing_entry_path(
    out_dir: Path,
    entry: Dict[str, Any],
    rec: Dict[str, Any],
) -> Optional[Path]:
    """定位某条资源在本地分类目录中是否已存在。"""
    rel = rec.get("rel_path")
    if rel:
        p = out_dir / rel
        if p.is_file():
            return p

    name = entry["name"]
    if entry["kind"] == "bundle":
        p = out_dir / BUNDLE_SUBDIR / name
        return p if p.is_file() else None

    for subdir, ext in CRI_CANDIDATE_LAYOUTS:
        p = out_dir / subdir / f"{name}{ext}"
        if p.is_file():
            return p
    return None


def _migrate_legacy_flat_files(
    out_dir: Path,
    entries_all: List[Dict[str, Any]],
    files_state: Dict[str, Dict[str, Any]],
) -> int:
    """将早期平铺在 Assets/<platform>/ 根目录的旧文件原地归类迁移到 Bundle/Video/Audio，避免重复下载。"""
    entry_by_name = {e["name"]: e for e in entries_all}
    moved = 0
    for p in list(out_dir.iterdir()):
        if not p.is_file():
            continue
        name = p.name
        entry = entry_by_name.get(name)
        if entry is None:
            # 跳过 catalog_*.bin/.hash 与 assets_*.json 等元数据文件
            if name.endswith(".bundle"):
                dest = out_dir / BUNDLE_SUBDIR / name
            elif p.suffix == "" and len(name) == 32:
                subdir, ext = classify_cri_file(p)
                dest = out_dir / subdir / f"{name}{ext}"
            else:
                continue
        elif entry["kind"] == "bundle":
            dest = out_dir / BUNDLE_SUBDIR / name
        else:
            subdir, ext = classify_cri_file(p)
            dest = out_dir / subdir / f"{name}{ext}"

        dest.parent.mkdir(parents=True, exist_ok=True)
        os.replace(p, dest)
        moved += 1
        rel_path = dest.relative_to(out_dir).as_posix()
        rec = dict(files_state.get(name) or {})
        if entry is not None:
            rec.update(
                {
                    "kind": entry["kind"],
                    "bundle_name": entry["bundle_name"],
                    "hash": entry["hash"],
                    "size": entry["size"] or dest.stat().st_size,
                }
            )
        rec["rel_path"] = rel_path
        files_state[name] = rec

    if moved:
        console.print(
            f"[cyan]已原地归类迁移旧平铺文件[/cyan] {moved} 个 -> Bundle / Video / Audio（零重下）"
        )
    return moved


def _build_session(proxy: Optional[str] = None) -> requests.Session:
    sess = requests.Session()
    sess.headers.update({"User-Agent": HTTP_USER_AGENT})
    if proxy:
        sess.proxies.update({"http": proxy, "https": proxy})
    return sess


def _download_entry(
    sess: requests.Session,
    out_dir: Path,
    entry: Dict[str, Any],
    retries: int = DEFAULT_RETRIES,
    verify_bundle: bool = False,
) -> Tuple[bool, int, str]:
    """流式原子下载单条资产，并按类型/魔数归类落盘到 Bundle/Video/Audio，返回 (成功, 字节数, 相对路径)。"""
    name = entry["name"]
    kind = entry["kind"]
    expected_size = int(entry.get("size") or 0)
    tmp = out_dir / f".{name}.tmp"

    for attempt in range(1, max(1, retries) + 1):
        try:
            got = 0
            with sess.get(entry["url"], stream=True, timeout=(15, 120)) as resp:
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

            if kind == "bundle":
                if verify_bundle and not is_unity_bundle_file(tmp):
                    raise RuntimeError("非标准 UnityFS 资源包头")
                dest = out_dir / BUNDLE_SUBDIR / name
            else:
                subdir, ext = classify_cri_file(tmp)
                dest = out_dir / subdir / f"{name}{ext}"

            dest.parent.mkdir(parents=True, exist_ok=True)
            os.replace(tmp, dest)
            return True, got, dest.relative_to(out_dir).as_posix()
        except Exception as exc:  # noqa: BLE001
            if tmp.exists():
                tmp.unlink(missing_ok=True)
            if attempt >= retries:
                console.print(f"[yellow]⚠ 下载失败 {name}: {exc}[/yellow]")
            else:
                time.sleep(0.6 * attempt)
    return False, 0, ""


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

    # 先自动把早期平铺在根目录的资源原地归类迁移到 Bundle/Video/Audio
    _migrate_legacy_flat_files(out_dir, entries_all, files_state)

    # 识别同逻辑 bundle_name 已换新 hash 的旧文件，下载完后自动清理
    latest_by_bname: Dict[str, str] = {
        e["bundle_name"]: e["name"] for e in entries_all if e.get("bundle_name")
    }

    targets: List[Dict[str, Any]] = []
    skipped = 0
    for e in entries:
        rec = files_state.get(e["name"]) or {}
        existing = None if force else _resolve_existing_entry_path(out_dir, e, rec)
        if existing is not None:
            size_ok = not e["size"] or existing.stat().st_size == e["size"]
            bundle_ok = (not verify) or e["kind"] != "bundle" or is_unity_bundle_file(existing)
            if size_ok and bundle_ok:
                skipped += 1
                files_state[e["name"]] = {
                    "kind": e["kind"],
                    "bundle_name": e["bundle_name"],
                    "hash": e["hash"],
                    "size": e["size"],
                    "rel_path": existing.relative_to(out_dir).as_posix(),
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

            def _worker(entry: Dict[str, Any]) -> Tuple[Dict[str, Any], bool, int, str]:
                success, got, rel_path = _download_entry(
                    _get_sess(),
                    out_dir,
                    entry,
                    retries=retries,
                    verify_bundle=verify,
                )
                return entry, success, got, rel_path

            with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
                futs = [pool.submit(_worker, e) for e in targets]
                for fut in as_completed(futs):
                    entry, success, got, rel_path = fut.result()
                    with lock:
                        if success:
                            ok += 1
                            files_state[entry["name"]] = {
                                "kind": entry["kind"],
                                "bundle_name": entry["bundle_name"],
                                "hash": entry["hash"],
                                "size": entry["size"] or got,
                                "rel_path": rel_path,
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
                candidates = []
                if rec.get("rel_path"):
                    candidates.append(out_dir / rec["rel_path"])
                candidates.append(out_dir / old_name)
                candidates.append(out_dir / BUNDLE_SUBDIR / old_name)
                for subdir, ext in CRI_CANDIDATE_LAYOUTS:
                    candidates.append(out_dir / subdir / f"{old_name}{ext}")
                for old_p in candidates:
                    if old_p.is_file():
                        old_p.unlink(missing_ok=True)
                        cleaned += 1
                        break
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
