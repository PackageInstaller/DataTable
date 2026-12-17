#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《リリコレX》（RelecolleX）Addressables 目录解析、热更包增量下载与资产解包模块。"""
from __future__ import annotations

import argparse
import hashlib
import os
import re
import threading
import time
import zipfile
from concurrent.futures import ThreadPoolExecutor, as_completed
from io import BytesIO
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Tuple
from urllib.parse import urlparse

import UnityPy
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

from RelecolleXCommon import (
    ASSETS_MANIFEST_FILE,
    ASSETS_STATE_FILE,
    CATALOG_FILENAME,
    CATALOG_HASH_FILENAME,
    DEFAULT_JOBS,
    DEFAULT_PLATFORM,
    DEFAULT_RETRIES,
    GATE_INIT_URL,
    SERVER_DATA_BASE,
    SUPPORTED_PLATFORMS,
    UNITY_RUNTIME_PATH_TOKEN,
    assets_platform_dir,
    console,
    download_stream_to_file,
    fmt_bytes,
    fmt_dur,
    http_get_bytes,
    http_get_text,
    is_unity_bundle,
    load_json_file,
    platform_catalog_hash_url,
    platform_catalog_url,
    resolve_apk_path,
    safe_rel_path,
    write_bytes_atomic,
    write_json_atomic,
)
from UnityCatalogReader import AssetInfo, UnityCatalogReader

BUNDLE_SUBDIR = "Bundles"
CATALOG_SUBDIR = "Catalog"
EXTRACTED_SUBDIR = "Extracted"


def _suppress_reader_noise(catalog_bytes: bytes) -> UnityCatalogReader:
    """加载二进制/JSON catalog_0.bin，保持主控台输出整洁。"""
    import contextlib
    import io

    buf = io.StringIO()
    with contextlib.redirect_stdout(buf):
        return UnityCatalogReader(catalog_bytes)


def fetch_catalog(
    platform: str = DEFAULT_PLATFORM,
    base_url: str = SERVER_DATA_BASE,
    out_root: Optional[str | Path] = None,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    force_refresh: bool = False,
) -> Tuple[str, bytes, UnityCatalogReader, Path]:
    """拉取远端 catalog_0.hash 与 catalog_0.bin，如与本地缓存一致则复用并更新 Catalog/ 目录。"""
    out_dir = assets_platform_dir(out_root, platform=platform)
    cat_dir = out_dir / CATALOG_SUBDIR
    hash_path = cat_dir / CATALOG_HASH_FILENAME
    bin_path = cat_dir / CATALOG_FILENAME

    hash_url = platform_catalog_hash_url(platform=platform, base_url=base_url)
    bin_url = platform_catalog_url(platform=platform, base_url=base_url)

    remote_hash = http_get_text(hash_url, retries=retries, proxy=proxy).strip()
    local_hash = hash_path.read_text(encoding="utf-8").strip() if hash_path.is_file() else ""

    if not force_refresh and bin_path.is_file() and local_hash == remote_hash:
        catalog_bytes = bin_path.read_bytes()
    else:
        catalog_bytes = http_get_bytes(bin_url, retries=retries, proxy=proxy)
        write_bytes_atomic(bin_path, catalog_bytes)
        write_bytes_atomic(hash_path, (remote_hash + "\n").encode("utf-8"))

    reader = _suppress_reader_noise(catalog_bytes)
    return remote_hash, catalog_bytes, reader, cat_dir


def classify_bundle_category(filename: str) -> str:
    """按 bundle 文件名前缀归类资源用途。"""
    low = filename.lower()
    if low.startswith("spinehome_"):
        return "spine"
    if low.startswith("externalcharagravure_"):
        return "chara"
    if low.startswith(("bgm_", "se_")) or "_sound_" in low:
        return "audio"
    if low.startswith(("commonui_", "commonanimation_", "preregist_")):
        return "ui"
    return "other"


def extract_bundle_entries(
    reader: UnityCatalogReader,
    platform: str = DEFAULT_PLATFORM,
    base_url: str = SERVER_DATA_BASE,
) -> List[Dict[str, Any]]:
    """从 Catalog 位置列表中去重提取全部唯一 AssetBundle 条目。"""
    by_id: Dict[str, Dict[str, Any]] = {}
    for loc in reader.get_all_locations():
        iid = (loc.internal_id or "").strip()
        if not iid or ".bundle" not in iid.lower():
            continue
        is_local = iid.startswith(UNITY_RUNTIME_PATH_TOKEN)
        if is_local:
            rel_runtime = iid[len(UNITY_RUNTIME_PATH_TOKEN) :].replace("\\", "/").lstrip("/")
            filename = rel_runtime.rsplit("/", 1)[-1]
            url = None
            apk_member = f"assets/aa/{rel_runtime}"
        else:
            parsed = urlparse(iid.replace("\\", "/"))
            path_part = (parsed.path or "").replace("\\", "/")
            filename = path_part.rsplit("/", 1)[-1] or iid.replace("\\", "/").rsplit("/", 1)[-1]
            if iid.startswith(("http://", "https://")):
                url = iid
            else:
                url = f"{base_url.rstrip('/')}/{platform}/{filename}"
            apk_member = None

        rec = by_id.get(filename)
        if rec is None:
            by_id[filename] = {
                "filename": filename,
                "internal_id": iid,
                "url": url,
                "apk_member": apk_member,
                "is_local": is_local,
                "category": classify_bundle_category(filename),
                "bundle_name": loc.bundle_name or "",
                "bundle_size": int(loc.bundle_size or 0),
                "crc": loc.crc or "",
                "hash": loc.hash or "",
                "primary_key": str(loc.primary_key or filename),
            }
        else:
            if not rec["bundle_size"] and loc.bundle_size:
                rec["bundle_size"] = int(loc.bundle_size)
            if not rec["hash"] and loc.hash:
                rec["hash"] = loc.hash
            if not rec["bundle_name"] and loc.bundle_name:
                rec["bundle_name"] = loc.bundle_name

    # 追加反查资产所属依赖包数量
    dep_counts: Dict[str, int] = {}
    for loc in reader.get_all_locations():
        for dep in loc.dependencies or ():
            diid = (dep.internal_id or "").strip().replace("\\", "/")
            if diid and ".bundle" in diid.lower():
                fname = (urlparse(diid).path or diid).rsplit("/", 1)[-1]
                dep_counts[fname] = dep_counts.get(fname, 0) + 1
    for fname, rec in by_id.items():
        rec["referenced_assets"] = dep_counts.get(fname, 0)

    return sorted(by_id.values(), key=lambda x: x["filename"])


def build_catalog_summary(
    reader: UnityCatalogReader,
    bundle_entries: List[Dict[str, Any]],
    platform: str,
    remote_hash: str,
) -> Dict[str, Any]:
    """构建结构化的 Catalog 摘要与资源路径索引表。"""
    type_counts: Dict[str, int] = {}
    assets_compact: List[Dict[str, Any]] = []
    seen_pairs = set()

    for loc in reader.get_all_locations():
        rt_name = loc.resource_type.class_name if loc.resource_type else "Unknown"
        type_counts[rt_name] = type_counts.get(rt_name, 0) + 1
        if rt_name == "UnityEngine.ResourceManagement.ResourceProviders.IAssetBundleResource":
            continue
        dep_bundles = []
        for dep in loc.dependencies or ():
            diid = (dep.internal_id or "").strip()
            if ".bundle" in diid.lower():
                dep_bundles.append(Path(urlparse(diid).path).name or diid.rsplit("/", 1)[-1])
        pair = (str(loc.primary_key), loc.internal_id, rt_name, tuple(dep_bundles))
        if pair in seen_pairs:
            continue
        seen_pairs.add(pair)
        assets_compact.append(
            {
                "primary_key": str(loc.primary_key),
                "internal_id": loc.internal_id,
                "resource_type": rt_name,
                "bundles": dep_bundles,
            }
        )

    cat_counts: Dict[str, int] = {}
    for b in bundle_entries:
        cat = b["category"]
        cat_counts[cat] = cat_counts.get(cat, 0) + 1

    return {
        "platform": platform,
        "catalog_version": reader.version,
        "locator_id": reader.locator_id,
        "build_result_hash": reader.build_result_hash,
        "catalog_hash": remote_hash,
        "resource_keys_count": len(reader.resources),
        "total_locations": sum(len(v) for v in reader.resources.values()),
        "bundle_count": len(bundle_entries),
        "remote_bundle_count": sum(1 for b in bundle_entries if not b["is_local"]),
        "local_bundle_count": sum(1 for b in bundle_entries if b["is_local"]),
        "total_remote_bytes": sum(b["bundle_size"] for b in bundle_entries if not b["is_local"]),
        "bundle_categories": cat_counts,
        "resource_types": dict(sorted(type_counts.items(), key=lambda kv: (-kv[1], kv[0]))),
        "assets": assets_compact,
    }


def is_local_bundle_valid(
    bundle_path: Path,
    entry: Dict[str, Any],
    state_entry: Optional[Dict[str, Any]],
    verify_magic: bool = True,
) -> bool:
    """检查本地已落盘 Bundle 是否与 Catalog 清单一致且未损坏。"""
    if not bundle_path.is_file():
        return False
    size = bundle_path.stat().st_size
    if size <= 0:
        return False
    expected_size = int(entry.get("bundle_size") or 0)
    if expected_size > 0 and size != expected_size:
        return False
    if state_entry:
        expected_hash = entry.get("hash") or ""
        if expected_hash and state_entry.get("hash") and state_entry["hash"] != expected_hash:
            return False
    if verify_magic and not is_unity_bundle(bundle_path):
        return False
    return True


def _extract_bundle_object_bytes(
    bundle_path: Path,
    out_dir: Path,
) -> Tuple[int, int]:
    """解包单个 UnityFS Bundle 至逻辑路径目录，返回 (导出文件数, 跳过已存在数)。"""
    env = UnityPy.load(str(bundle_path))
    containers: List[Tuple[str, Any]] = []
    for obj in env.objects:
        if obj.type.name == "AssetBundle":
            ab = obj.read()
            for cpath, ptr in getattr(ab, "m_Container", []) or []:
                asset_ref = getattr(ptr, "asset", ptr)
                if cpath and getattr(asset_ref, "path_id", 0):
                    containers.append((cpath, asset_ref))

    # 建立 path_id -> 首选逻辑路径索引，并优先让 Texture2D 覆盖同路径 Sprite
    path_by_pid: Dict[int, str] = {}
    tex2d_paths = set()
    for cpath, asset_ref in containers:
        if asset_ref is None:
            continue
        pid = int(asset_ref.path_id)
        if pid not in path_by_pid:
            path_by_pid[pid] = cpath
        if asset_ref.type.name == "Texture2D":
            tex2d_paths.add(cpath.lower())

    # Prefab-only / SpineHome 等单一入口容器的父目录回退前缀
    fallback_prefix = ""
    if len(containers) == 1:
        only_path = safe_rel_path(containers[0][0])
        p = Path(only_path)
        fallback_prefix = (p.parent / p.stem).as_posix()
    elif containers:
        parents = {Path(safe_rel_path(c[0])).parent.as_posix() for c in containers}
        if len(parents) == 1:
            fallback_prefix = next(iter(parents))

    exported = 0
    skipped = 0

    def _clean_logical(raw_path: str) -> Path:
        rel = safe_rel_path(raw_path)
        if rel.startswith("Assets/"):
            rel = rel[len("Assets/") :]
        return out_dir / rel

    for obj in env.objects:
        tname = obj.type.name
        if tname not in ("Texture2D", "Sprite", "TextAsset", "AudioClip"):
            continue
        cpath = path_by_pid.get(int(obj.path_id))
        if tname == "Sprite" and cpath and cpath.lower() in tex2d_paths:
            # 该路径已有原始 Texture2D，跳过重复的 Sprite 导出
            continue

        try:
            data = obj.read()
        except Exception:
            continue

        obj_name = getattr(data, "m_Name", "") or f"{tname}_{obj.path_id}"

        if tname in ("Texture2D", "Sprite"):
            target = (
                _clean_logical(cpath)
                if cpath
                else _clean_logical(f"{fallback_prefix or bundle_path.stem}/{obj_name}.png")
            )
            if target.suffix.lower() not in (".png", ".jpg", ".jpeg", ".webp"):
                target = target.with_suffix(".png")
            if target.is_file() and target.stat().st_size > 0:
                skipped += 1
                continue
            try:
                img = data.image
            except Exception:
                continue
            if img is None:
                continue
            target.parent.mkdir(parents=True, exist_ok=True)
            buf = BytesIO()
            img.save(buf, format="PNG")
            write_bytes_atomic(target, buf.getvalue())
            exported += 1

        elif tname == "TextAsset":
            script = getattr(data, "m_Script", b"")
            raw = (
                script.encode("utf-8", errors="surrogateescape")
                if isinstance(script, str)
                else bytes(script)
            )
            if cpath:
                target = _clean_logical(cpath)
            else:
                suffix = ".txt"
                if obj_name.endswith(".atlas"):
                    suffix = ".txt"
                elif raw.lstrip().startswith((b"{", b"[")):
                    suffix = ".json"
                elif obj_name.lower().endswith(".json"):
                    suffix = ".json"
                target = _clean_logical(f"{fallback_prefix or bundle_path.stem}/{obj_name}{suffix}")
                if obj_name.endswith(".atlas") and not target.name.endswith(".atlas.txt"):
                    target = target.with_name(f"{obj_name}.txt")
            if target.is_file() and target.stat().st_size == len(raw):
                skipped += 1
                continue
            write_bytes_atomic(target, raw)
            exported += 1

        elif tname == "AudioClip":
            samples = getattr(data, "samples", None) or {}
            if not samples:
                continue
            for sample_name, audio_bytes in samples.items():
                if not audio_bytes:
                    continue
                if cpath:
                    target = _clean_logical(cpath)
                else:
                    target = _clean_logical(f"{fallback_prefix or bundle_path.stem}/{sample_name}")
                if target.is_file() and target.stat().st_size == len(audio_bytes):
                    skipped += 1
                    continue
                write_bytes_atomic(target, audio_bytes)
                exported += 1

    return exported, skipped


def unpack_downloaded_bundles(
    bundle_paths: List[Path],
    extract_dir: Path,
    jobs: int = 8,
) -> Tuple[int, int, int]:
    """多线程解包 Bundle 中的 Texture2D/Sprite/TextAsset/AudioClip 到逻辑路径。"""
    if not bundle_paths:
        return 0, 0, 0
    extract_dir.mkdir(parents=True, exist_ok=True)
    total_exported = 0
    total_skipped = 0
    failed = 0

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        console=console,
    )
    with progress:
        task = progress.add_task("[cyan]还原逻辑资产[/cyan]", total=len(bundle_paths))
        with ThreadPoolExecutor(max_workers=max(1, min(16, jobs))) as pool:
            futs = {pool.submit(_extract_bundle_object_bytes, bp, extract_dir): bp for bp in bundle_paths}
            for fut in as_completed(futs):
                try:
                    exp, skp = fut.result()
                    total_exported += exp
                    total_skipped += skp
                except Exception:
                    failed += 1
                progress.advance(task, 1)
    return total_exported, total_skipped, failed


def inspect_remote_status(
    platform: str = DEFAULT_PLATFORM,
    out_root: Optional[str | Path] = None,
    apk_path: Optional[str | Path] = None,
    base_url: str = SERVER_DATA_BASE,
    proxy: Optional[str] = None,
    retries: int = DEFAULT_RETRIES,
) -> Dict[str, Any]:
    """查询网关状态、Addressables Catalog 与本地已同步资产状况。"""
    gate_status: Dict[str, Any] = {}
    try:
        gate_raw = http_get_text(GATE_INIT_URL, retries=2, proxy=proxy)
        import json

        gate_status = json.loads(gate_raw)
    except Exception as exc:
        gate_status = {"error": str(exc)}

    remote_hash, _cat_bytes, reader, cat_dir = fetch_catalog(
        platform=platform,
        base_url=base_url,
        out_root=out_root,
        retries=retries,
        proxy=proxy,
    )
    bundle_entries = extract_bundle_entries(reader, platform=platform, base_url=base_url)

    out_dir = assets_platform_dir(out_root, platform=platform)
    bundle_dir = out_dir / BUNDLE_SUBDIR
    extract_dir = out_dir / EXTRACTED_SUBDIR
    state = load_json_file(out_dir / ASSETS_STATE_FILE)
    files_state: Dict[str, Any] = state.get("files") if isinstance(state.get("files"), dict) else {}

    downloaded = 0
    downloaded_bytes = 0
    for b in bundle_entries:
        bp = bundle_dir / b["filename"]
        if is_local_bundle_valid(bp, b, files_state.get(b["filename"]), verify_magic=False):
            downloaded += 1
            downloaded_bytes += bp.stat().st_size

    resolved_apk = resolve_apk_path(apk_path)
    extracted_count = (
        sum(1 for p in extract_dir.rglob("*") if p.is_file())
        if extract_dir.is_dir()
        else 0
    )

    return {
        "platform": platform,
        "gate": gate_status,
        "catalog_hash": remote_hash,
        "catalog_version": reader.version,
        "locator_id": reader.locator_id,
        "build_result_hash": reader.build_result_hash,
        "resource_keys": len(reader.resources),
        "total_locations": sum(len(v) for v in reader.resources.values()),
        "bundle_count": len(bundle_entries),
        "remote_bundles": sum(1 for b in bundle_entries if not b["is_local"]),
        "local_bundles": sum(1 for b in bundle_entries if b["is_local"]),
        "total_remote_bytes": sum(b["bundle_size"] for b in bundle_entries if not b["is_local"]),
        "downloaded_bundles": downloaded,
        "downloaded_bytes": downloaded_bytes,
        "extracted_files": extracted_count,
        "catalog_dir": str(cat_dir),
        "bundle_dir": str(bundle_dir),
        "apk_path": str(resolved_apk) if resolved_apk else None,
        "categories": {
            cat: sum(1 for b in bundle_entries if b["category"] == cat)
            for cat in ("spine", "chara", "audio", "ui", "other")
        },
    }


def sync_assets(
    platform: str = DEFAULT_PLATFORM,
    out_root: Optional[str | Path] = None,
    apk_path: Optional[str | Path] = None,
    base_url: str = SERVER_DATA_BASE,
    jobs: int = DEFAULT_JOBS,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    only: str = "all",
    limit: int = 0,
    verify: bool = True,
    extract: bool = False,
    extract_only: bool = False,
) -> Dict[str, Any]:
    """同步远端 Addressables 热更包并按需解包至逻辑路径。"""
    t0 = time.monotonic()
    console.print(f"[bold cyan]正在获取 {platform} 平台 Addressables 清单...[/bold cyan]")
    remote_hash, _cat_bytes, reader, cat_dir = fetch_catalog(
        platform=platform,
        base_url=base_url,
        out_root=out_root,
        retries=retries,
        proxy=proxy,
        force_refresh=True,
    )

    bundle_entries = extract_bundle_entries(reader, platform=platform, base_url=base_url)
    summary = build_catalog_summary(reader, bundle_entries, platform=platform, remote_hash=remote_hash)

    out_dir = assets_platform_dir(out_root, platform=platform)
    bundle_dir = out_dir / BUNDLE_SUBDIR
    extract_dir = out_dir / EXTRACTED_SUBDIR
    bundle_dir.mkdir(parents=True, exist_ok=True)

    # 写出精简 Catalog 索引到 Assets/<platform>/Catalog/catalog_summary.json
    write_json_atomic(cat_dir / "catalog_summary.json", summary, indent=2)

    state_path = out_dir / ASSETS_STATE_FILE
    state = load_json_file(state_path)
    files_state: Dict[str, Any] = state.get("files") if isinstance(state.get("files"), dict) else {}

    if only == "all":
        selected = list(bundle_entries)
    elif only == "remote":
        selected = [b for b in bundle_entries if not b["is_local"]]
    elif only == "local":
        selected = [b for b in bundle_entries if b["is_local"]]
    else:
        selected = [b for b in bundle_entries if b["category"] == only]

    if limit > 0:
        selected = selected[:limit]

    resolved_apk = resolve_apk_path(apk_path)

    remote_targets: List[Dict[str, Any]] = []
    local_targets: List[Dict[str, Any]] = []
    skipped = 0

    for entry in selected:
        fname = entry["filename"]
        bp = bundle_dir / fname
        if is_local_bundle_valid(bp, entry, files_state.get(fname), verify_magic=verify):
            skipped += 1
            files_state[fname] = {
                "category": entry["category"],
                "bundle_name": entry["bundle_name"],
                "hash": entry["hash"],
                "size": bp.stat().st_size,
                "is_local": entry["is_local"],
                "rel_path": bp.relative_to(out_dir).as_posix(),
            }
            continue
        if entry["is_local"]:
            local_targets.append(entry)
        else:
            remote_targets.append(entry)

    # 从 APK 提取内置 local_targets ({RuntimePath}/<platform>/...)
    local_ok = 0
    local_missing = 0
    if local_targets and not extract_only:
        if resolved_apk and resolved_apk.is_file():
            with zipfile.ZipFile(resolved_apk, "r") as zf:
                names_set = set(zf.namelist())
                for entry in local_targets:
                    member = entry.get("apk_member") or ""
                    if member in names_set:
                        data = zf.read(member)
                        bp = bundle_dir / entry["filename"]
                        write_bytes_atomic(bp, data)
                        files_state[entry["filename"]] = {
                            "category": entry["category"],
                            "bundle_name": entry["bundle_name"],
                            "hash": entry["hash"],
                            "size": len(data),
                            "is_local": True,
                            "source": f"apk:{member}",
                            "rel_path": bp.relative_to(out_dir).as_posix(),
                        }
                        local_ok += 1
                    else:
                        local_missing += 1
        else:
            local_missing = len(local_targets)

    total_dl_bytes = sum(e["bundle_size"] for e in remote_targets)
    console.print(
        f"[cyan]资产清单 ({platform}/{only})[/cyan] "
        f"匹配={len(selected)} | 跳过已有={skipped} | APK提取={local_ok}"
        + (f" (无对应平台内置包跳过={local_missing})" if local_missing else "")
        + f" | 待下载={len(remote_targets)} ({fmt_bytes(total_dl_bytes)})"
    )

    ok = 0
    fail = 0
    dl_actual_bytes = 0
    lock = threading.Lock()

    if remote_targets and not extract_only:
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
                total=total_dl_bytes if total_dl_bytes > 0 else len(remote_targets),
            )

            def _worker(entry: Dict[str, Any]) -> Tuple[Dict[str, Any], bool, int]:
                bp = bundle_dir / entry["filename"]
                got = 0

                def _cb(n: int) -> None:
                    nonlocal got
                    got += n
                    if total_dl_bytes > 0:
                        progress.advance(dl_task, n)

                try:
                    written = download_stream_to_file(
                        entry["url"],
                        bp,
                        retries=retries,
                        proxy=proxy,
                        progress_cb=_cb,
                    )
                    if verify and not is_unity_bundle(bp):
                        bp.unlink(missing_ok=True)
                        return entry, False, 0
                    if entry["bundle_size"] > 0 and written != entry["bundle_size"]:
                        return entry, False, written
                    if total_dl_bytes <= 0:
                        progress.advance(dl_task, 1)
                    return entry, True, written
                except Exception:
                    return entry, False, 0

            with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
                futs = [pool.submit(_worker, e) for e in remote_targets]
                for fut in as_completed(futs):
                    entry, success, got = fut.result()
                    with lock:
                        if success:
                            ok += 1
                            dl_actual_bytes += got
                            bp = bundle_dir / entry["filename"]
                            files_state[entry["filename"]] = {
                                "category": entry["category"],
                                "bundle_name": entry["bundle_name"],
                                "hash": entry["hash"],
                                "size": entry["bundle_size"] or got,
                                "is_local": False,
                                "rel_path": bp.relative_to(out_dir).as_posix(),
                            }
                        else:
                            fail += 1

    # 清理全量同步时已被新版本取代的旧 Bundle
    cleaned = 0
    if only == "all" and limit == 0 and fail == 0 and not extract_only:
        valid_names = {b["filename"] for b in bundle_entries}
        for old_p in list(bundle_dir.glob("*.bundle")):
            if old_p.name not in valid_names:
                old_p.unlink(missing_ok=True)
                files_state.pop(old_p.name, None)
                cleaned += 1

    # 按需将 Bundle 内容还原到逻辑路径 Extracted/
    extracted_files = 0
    extracted_skipped = 0
    extracted_failed = 0
    if extract or extract_only:
        target_bundle_paths = [
            bundle_dir / b["filename"]
            for b in selected
            if (bundle_dir / b["filename"]).is_file()
        ]
        extracted_files, extracted_skipped, extracted_failed = unpack_downloaded_bundles(
            target_bundle_paths,
            extract_dir,
            jobs=jobs,
        )

    write_json_atomic(
        out_dir / ASSETS_MANIFEST_FILE,
        {
            "platform": platform,
            "catalog_hash": remote_hash,
            "catalog_version": reader.version,
            "locator_id": reader.locator_id,
            "build_result_hash": reader.build_result_hash,
            "total_bundles": len(bundle_entries),
            "remote_bundles": sum(1 for b in bundle_entries if not b["is_local"]),
            "local_bundles": sum(1 for b in bundle_entries if b["is_local"]),
            "total_remote_bytes": sum(b["bundle_size"] for b in bundle_entries if not b["is_local"]),
            "bundles": bundle_entries,
        },
        indent=2,
    )
    write_json_atomic(
        state_path,
        {
            "platform": platform,
            "catalog_hash": remote_hash,
            "files": files_state,
        },
        indent=2,
    )

    console.print(
        f"[bold green]✓ 资产同步完成 ({platform})[/bold green] "
        f"下载={ok} ({fmt_bytes(dl_actual_bytes)}) | APK提取={local_ok} | 跳过={skipped} | 失败={fail}"
        + (f" | 清理旧包={cleaned}" if cleaned else "")
        + (
            f" | 解包导出={extracted_files} (跳过={extracted_skipped}, 失败={extracted_failed})"
            if (extract or extract_only)
            else ""
        )
        + f" | 耗时={fmt_dur(time.monotonic() - t0)} -> {out_dir}"
    )

    return {
        "platform": platform,
        "catalog_hash": remote_hash,
        "downloaded": ok,
        "local_extracted": local_ok,
        "local_missing_apk": local_missing,
        "skipped": skipped,
        "failed": fail,
        "cleaned": cleaned,
        "extracted_files": extracted_files,
        "extracted_skipped": extracted_skipped,
        "extracted_failed": extracted_failed,
    }


def add_assets_arguments(parser: argparse.ArgumentParser) -> None:
    """为 CLI 注入 assets 子命令参数。"""
    parser.add_argument(
        "-p",
        "--platform",
        default=DEFAULT_PLATFORM,
        choices=SUPPORTED_PLATFORMS,
        help=f"Addressables 目标平台（默认 {DEFAULT_PLATFORM}）",
    )
    parser.add_argument(
        "-j",
        "--jobs",
        type=int,
        default=DEFAULT_JOBS,
        help=f"并发下载/解包线程数（默认 {DEFAULT_JOBS}）",
    )
    parser.add_argument(
        "--only",
        default="all",
        choices=("all", "remote", "local", "chara", "spine", "audio", "ui", "other"),
        help="筛选需要同步的 Bundle 类别（默认 all）",
    )
    parser.add_argument(
        "--limit",
        type=int,
        default=0,
        help="仅同步前 N 个符合条件的 Bundle（调试用，默认 0 不限制）",
    )
    parser.add_argument(
        "--extract",
        action="store_true",
        help="同步后将 Bundle 内的 Texture2D / Sprite / TextAsset / AudioClip 还原至逻辑路径",
    )
    parser.add_argument(
        "--extract-only",
        action="store_true",
        help="不下载新文件，仅解包本地已缓存的 Bundle",
    )
    parser.add_argument(
        "--apk",
        default=None,
        help="指定安装包 .apk 路径，用于提取 {RuntimePath} 内置 Bundle",
    )
    parser.add_argument(
        "--out",
        default=None,
        help="指定输出根目录（默认写入脚本同级目录 Assets/）",
    )
    parser.add_argument(
        "--no-verify",
        action="store_true",
        help="跳过下载/本地 Bundle 头部 UnityFS 魔数校验",
    )
    parser.add_argument(
        "--proxy",
        default=None,
        help="可选 HTTP/HTTPS 代理（如 http://127.0.0.1:7890）",
    )
