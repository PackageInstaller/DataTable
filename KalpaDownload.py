#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》远端配置拉取、AssetBundle 与 HotUpdate 下载同步模块。"""
from __future__ import annotations

import json
import os
import re
import threading
import time
from concurrent.futures import Future, ProcessPoolExecutor, ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import requests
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

from KalpaCommon import (
    ASSET_MANIFEST_FILE,
    ASSET_STATE_FILE,
    DEFAULT_JOBS,
    DEFAULT_RETRIES,
    HOTUPDATE_AUTO_DECRYPT_BUNDLES,
    HOTUPDATE_MAIN_DLL_NAME,
    HOT_UPDATE_REMOTE_DIR,
    MANIFEST_BUNDLE_NAME,
    PLATFORM_NAME,
    SETTING_URL,
    assets_platform_dir,
    console,
    file_md5,
    hotupdate_platform_dir,
    load_json_file,
    mode_root,
    save_json_file,
)
from KalpaDecrypt import (
    decrypt_asset_dir,
    decrypt_asset_file_inplace,
    decrypt_bundle_worker,
    is_unity_bundle_file,
    is_unityfs_encrypted,
    load_decrypt_state,
    save_decrypt_state,
    unityfs_is_complete,
)


def fetch_server_setting() -> Dict[str, List[str]]:
    """解析 ServerSetting，返回资源与热更服务器列表。"""
    console.print(f"正在请求 ServerSetting: {SETTING_URL}")
    r = requests.get(SETTING_URL, timeout=20)
    r.raise_for_status()
    text = r.text

    def parse_list(key: str) -> List[str]:
        m = re.search(rf"^{re.escape(key)}\s*=\s*(.+)$", text, re.M)
        if not m:
            return []
        return [x.strip().rstrip("/") for x in m.group(1).split(",") if x.strip()]

    settings = {
        "asset": parse_list("AssetBundleDownLoadServerList"),
        "hot": parse_list("HotUpdateDataDownLoadServerList"),
    }
    if not settings["asset"] and not settings["hot"]:
        raise RuntimeError("未能从 ServerSetting 中解析热更新下载路径")
    return settings


def get_base_url() -> str:
    settings = fetch_server_setting()
    base = (settings["asset"] or settings["hot"])[0]
    console.print(f"[bold green]✔ 获取到基础下载路径: {base}[/]")
    return base


def download_bytes(
    url: str, expected_size: Optional[int] = None, retries: int = 3
) -> Optional[bytes]:
    for attempt in range(1, retries + 1):
        try:
            chunks: List[bytes] = []
            with requests.get(url, stream=True, timeout=30) as r:
                r.raise_for_status()
                total = int(r.headers.get("Content-Length", "0")) or expected_size or 0
                with Progress(
                    TextColumn("Downloading {task.description}"),
                    BarColumn(),
                    DownloadColumn(),
                    TransferSpeedColumn(),
                    TimeRemainingColumn(),
                    console=console,
                ) as progress:
                    task = progress.add_task(
                        url.rsplit("/", 1)[-1], total=total if total > 0 else None
                    )
                    for chunk in r.iter_content(chunk_size=1024 * 256):
                        if not chunk:
                            continue
                        chunks.append(chunk)
                        progress.update(task, advance=len(chunk))
            blob = b"".join(chunks)
            if expected_size is not None and len(blob) != expected_size:
                raise RuntimeError(f"文件大小不匹配: {len(blob)} != {expected_size}")
            console.print(f"[bold green]✔ 下载完成: {url.rsplit('/', 1)[-1]}[/]")
            return blob
        except Exception as e:
            console.print(f"[yellow]⚠ 下载失败 (尝试 {attempt}/{retries}): {e}[/]")
            time.sleep(1)
    return None



def download_file(
    url: str,
    dest,
    expected_size: int = 0,
    force: bool = False,
    retries: int = DEFAULT_RETRIES,
    verify_md5: str = "",
) -> bool:
    """下载单个文件；已存在且大小/校验通过则跳过。"""
    dest = Path(dest)
    if dest.exists() and not force:
        size_ok = not expected_size or dest.stat().st_size == expected_size
        md5_ok = (not verify_md5) or file_md5(dest) == verify_md5.upper()
        if size_ok and md5_ok:
            return True

    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp = dest.with_suffix(dest.suffix + ".tmp")

    for attempt in range(1, retries + 1):
        try:
            with requests.get(url, stream=True, timeout=(15, 120)) as r:
                r.raise_for_status()
                declared = int(r.headers.get("Content-Length", "0") or 0)
                with open(tmp, "wb") as f:
                    for chunk in r.iter_content(1024 * 256):
                        if chunk:
                            f.write(chunk)

            got = tmp.stat().st_size
            if declared and got != declared:
                raise RuntimeError(f"传输不完整 {got} != {declared}")
            if expected_size and got != expected_size:
                # 清单 size 不准时，退化为 UnityFS 完整性校验
                if not unityfs_is_complete(tmp):
                    raise RuntimeError(f"大小不匹配 {got} != {expected_size}")
            if verify_md5 and file_md5(tmp) != verify_md5.upper():
                raise RuntimeError("MD5 校验失败")

            os.replace(tmp, dest)
            return True
        except Exception as e:
            console.print(f"[yellow]⚠ 下载失败 ({attempt}/{retries}) {os.path.basename(url)}: {e}[/]")
            if tmp.exists():
                tmp.unlink()
            time.sleep(1)
    return False


def parse_hot_update_filelist(text: str) -> List[Dict[str, Any]]:
    entries: List[Dict[str, Any]] = []
    for line in text.splitlines():
        line = line.strip()
        if not line:
            continue
        parts = line.split(",")
        if len(parts) < 3:
            continue
        try:
            size = int(parts[2])
        except ValueError:
            size = 0
        entries.append({
            "name": parts[0],
            "md5": parts[1].strip().upper(),
            "size": size,
        })
    return entries


def get_asset_bundle_list(asset_base: str, out_dir: Path, force: bool, retries: int) -> List[Dict[str, Any]]:
    """下载并解析 AssetBundleManifest，返回全部资源包信息。"""
    out_dir.mkdir(parents=True, exist_ok=True)
    manifest_url = f"{asset_base}/{PLATFORM_NAME}/{MANIFEST_BUNDLE_NAME}"
    manifest_path = out_dir / MANIFEST_BUNDLE_NAME

    # 清单必须每次刷新，否则无法发现新增/变更资源
    if not download_file(manifest_url, manifest_path, force=True, retries=retries):
        raise RuntimeError(f"下载 AssetBundleManifest 失败: {manifest_url}")

    from KalpaMasterData import extract_bundle_manifest_from_bytes
    data = manifest_path.read_bytes()
    manifest = extract_bundle_manifest_from_bytes(data)
    bundle_list = manifest.get("m_bundleList", []) or manifest.get("bundleList", [])
    result = []
    for b in bundle_list:
        name = b.get("m_bundleName")
        if not name:
            continue
        try:
            size = int(b.get("m_size") or 0)
        except (TypeError, ValueError):
            size = 0
        result.append({
            "name": name,
            "size": size,
            "version": b.get("m_version"),
            "hash": str(b.get("m_bundleHash") or "").upper(),
        })
    return result


UNITY_BUNDLE_MAGICS = (b"UnityFS", b"UnityRaw", b"UnityWeb", b"UnityNEt")

# UnityFS 头部 / compressedBlockInfo 中用到的一些标志位

def asset_state_path(assets_dir: Path) -> Path:
    return assets_dir / ASSET_STATE_FILE



def load_asset_states(path: Path) -> Dict[str, Dict[str, Any]]:
    return load_json_file(path)


def save_asset_states(path: Path, states: Dict[str, Dict[str, Any]]) -> None:
    save_json_file(path, states)


def asset_entry_hash(entry: Dict[str, Any]) -> str:
    """清单里的包 hash；全 0/空表示清单没提供，按“未知”返回空串。"""
    value = str(entry.get("hash") or "").strip().upper()
    if not value or set(value) <= {"0"}:
        return ""
    return value


def plan_asset_jobs(
    entries: List[Dict[str, Any]],
    assets_dir: Path,
    states: Dict[str, Dict[str, Any]],
    decrypted_state: set,
    only=None,
    force: bool = False,
    verify: bool = False,
    decrypt: bool = True,
) -> Dict[str, Any]:
    """按清单和本地状态决定要下载/更新/解密的文件。

    判定顺序：
      1. 状态文件里记录的远端 hash 与清单一致 -> 已是最新；
      2. 本地已是解密后的包（大小通常和远端不一致，但内容是对的）-> 跳过；
      3. 大小一致（--verify 时再确认 UnityFS 结构完整）-> 已下载；
      4. 其余（缺失 / hash 或大小不一致）-> 下载；
    已下载但仍是 UnityCN 加密的包会进入 pending_decrypt。

    注意：清单里的 m_bundleHash 是 Unity 的资源包 hash（用于判断版本变化），
    不是文件 MD5，所以本地校验用“大小 + UnityFS 结构”而不是 MD5。
    """
    plan = {
        "download": [],      # [(entry, reason)]
        "pending_decrypt": [],
        "skipped": 0,
        "unchanged": 0,
        "updated": 0,
        "added": 0,
    }
    for e in entries:
        name = str(e.get("name") or "")
        if not name or (only and not only(name)):
            continue
        dest = assets_dir / name
        state = states.get(name) or {}
        remote_hash = asset_entry_hash(e)
        remote_size = int(e.get("size") or 0)

        if not dest.is_file():
            plan["download"].append((e, "新增"))
            plan["added"] += 1
            continue
        if force:
            plan["download"].append((e, "强制"))
            plan["updated"] += 1
            continue
        # 1) 状态显示就是当前远端版本
        if state and remote_hash and str(state.get("hash") or "").upper() == remote_hash and not verify:
            plan["skipped"] += 1
            plan["unchanged"] += 1
            continue
        # 2) 已是解密后的包
        if is_unity_bundle_file(dest) and (name in decrypted_state or not is_unityfs_encrypted(dest)):
            states[name] = {
                "version": e.get("version"), "hash": remote_hash,
                "size": remote_size, "decrypted": True,
            }
            plan["skipped"] += 1
            plan["unchanged"] += 1
            continue
        # 3) 大小一致（必要时确认文件本身是完整的 UnityFS）
        size_ok = (not remote_size) or dest.stat().st_size == remote_size
        if size_ok and verify and is_unity_bundle_file(dest) and not unityfs_is_complete(dest):
            size_ok = False
        if size_ok:
            if decrypt and is_unity_bundle_file(dest) and is_unityfs_encrypted(dest):
                plan["pending_decrypt"].append(name)
            else:
                states[name] = {
                    "version": e.get("version"), "hash": remote_hash,
                    "size": remote_size, "decrypted": False,
                }
            plan["skipped"] += 1
            plan["unchanged"] += 1
            continue
        # 4) 需要下载/更新
        plan["download"].append((e, "更新"))
        plan["updated"] += 1
    return plan


def fetch_bundle_entries(
    out_root: str, retries: int = DEFAULT_RETRIES
) -> Tuple[str, List[Dict[str, Any]]]:
    """请求 ServerSetting，并下载+解析 AssetBundleManifest。

    清单每次都重新拉取，否则发现不了新增/变更的资源包。
    """
    settings = fetch_server_setting()
    asset_bases = settings["asset"] or settings["hot"]
    if not asset_bases:
        raise RuntimeError("ServerSetting 里没有可用的资源下载地址")
    asset_base = asset_bases[0]
    out = assets_platform_dir(out_root)
    out.mkdir(parents=True, exist_ok=True)
    entries = get_asset_bundle_list(asset_base, out, force=False, retries=retries)
    if not entries:
        raise RuntimeError("AssetBundleManifest 中没有资源包")
    return asset_base, entries


def _resolve_decrypt_workers(decrypt_workers: int = 0) -> int:
    if decrypt_workers and decrypt_workers > 0:
        return decrypt_workers
    return max(1, min(os.cpu_count() or 4, 8))


def download_asset_bundles(
    out_root: str,
    jobs: int = DEFAULT_JOBS,
    force: bool = False,
    retries: int = DEFAULT_RETRIES,
    decrypt: bool = True,
    only=None,
    verify: bool = False,
    label: str = "资产",
    manifest: Optional[Tuple[str, List[Dict[str, Any]]]] = None,
    decrypt_workers: int = 0,
) -> Dict[str, Any]:
    """检查远端清单并按需下载/更新 AssetBundle（双轨流水线：下载线程池与独立解密进程池解耦）。"""
    if manifest is not None:
        asset_base, entries_all = manifest
    else:
        asset_base, entries_all = fetch_bundle_entries(out_root, retries)
    out = assets_platform_dir(out_root)

    entries = [e for e in entries_all if (not only) or only(str(e.get("name") or ""))]
    report: Dict[str, Any] = {
        "total": len(entries_all),
        "checked": len(entries),
        "added": 0,
        "updated": 0,
        "unchanged": 0,
        "failed": 0,
        "downloaded": [],
        "manifest": {str(e.get("name")): e for e in entries},
    }
    if not entries:
        console.print(f"[yellow]{label}：清单里没有匹配的资源包，跳过[/yellow]")
        save_json_file(out / ASSET_MANIFEST_FILE, entries_all)
        return report

    state_path = asset_state_path(out)
    states = load_asset_states(state_path)
    decrypt_state_path = out / ".unitycn_decrypted.json"
    if force and decrypt_state_path.exists():
        decrypt_state_path.unlink()
    decrypted_state = load_decrypt_state(decrypt_state_path)

    plan = plan_asset_jobs(
        entries, out, states, decrypted_state,
        only=None, force=force, verify=verify, decrypt=decrypt,
    )
    report["added"] = plan["added"]
    report["updated"] = plan["updated"]
    report["unchanged"] = plan["unchanged"]
    targets = plan["download"]
    pending_pre = [
        n for n in plan["pending_decrypt"]
        if (out / n).exists() and is_unity_bundle_file(out / n)
    ]

    console.print(
        f"[cyan]{label}清单[/cyan] 检查 {len(entries)} 个："
        f"新增 {plan['added']}，更新 {plan['updated']}，"
        f"待解密 {len(pending_pre)}，最新 {plan['unchanged']}"
    )
    for e, reason in targets[:5]:
        console.print(f"   [dim]{reason}[/dim] {e.get('name')}")
    if len(targets) > 5:
        console.print(f"   [dim]… 其余 {len(targets) - 5} 个[/dim]")

    ok = fail = dec_ok_cnt = dec_fail_cnt = 0
    entry_by_name = {str(e.get("name")): e for e in entries}

    if targets or (decrypt and pending_pre):
        state_lock = threading.Lock()
        dec_futures: List[Tuple[str, Future]] = []
        n_dec_workers = _resolve_decrypt_workers(decrypt_workers)

        progress = Progress(
            SpinnerColumn(),
            TextColumn("[progress.description]{task.description}"),
            BarColumn(),
            MofNCompleteColumn(),
            TimeElapsedColumn(),
            TimeRemainingColumn(),
            console=console,
        )

        with progress:
            dl_task = (
                progress.add_task(f"[cyan]下载{label}[/cyan]", total=len(targets))
                if targets
                else None
            )
            dec_total = 0
            dec_task = (
                progress.add_task("[magenta]实时解密[/magenta]", total=max(1, len(pending_pre)), visible=(len(pending_pre) > 0))
                if decrypt
                else None
            )

            dec_pool = ProcessPoolExecutor(max_workers=n_dec_workers) if decrypt else None
            try:
                def _on_decrypt_done(bname: str, fut: Future) -> None:
                    nonlocal dec_ok_cnt, dec_fail_cnt
                    try:
                        _, success = fut.result()
                    except Exception:
                        success = False
                    with state_lock:
                        if success:
                            dec_ok_cnt += 1
                            decrypted_state.add(bname)
                            if bname in states:
                                states[bname]["decrypted"] = True
                        else:
                            dec_fail_cnt += 1
                            console.print(f"[red]✗ 实时解密失败: {bname}[/red]")
                        if dec_task is not None:
                            progress.advance(dec_task, 1)

                def _submit_decrypt(bname: str, path: Path) -> None:
                    nonlocal dec_total
                    if dec_pool is None:
                        return
                    with state_lock:
                        dec_total += 1
                        if dec_task is not None:
                            progress.update(dec_task, total=dec_total, visible=True)
                    fut = dec_pool.submit(decrypt_bundle_worker, str(path))
                    fut.add_done_callback(lambda f, n=bname: _on_decrypt_done(n, f))
                    dec_futures.append((bname, fut))

                # 1. 先把本地遗留的待解密包直接丢进独立解密进程池，与下载并行执行
                if decrypt and pending_pre:
                    for bname in pending_pre:
                        _submit_decrypt(bname, out / bname)

                # 2. 下载线程池只负责纯网络 I/O；下完立刻投递解密进程池，绝不等待解密
                if targets:
                    def _dl_one(item) -> Tuple[str, bool]:
                        e, _reason = item
                        name = str(e.get("name"))
                        size = int(e.get("size") or 0)
                        dest = out / name
                        url = f"{asset_base}/{PLATFORM_NAME}/{name}"
                        dl_ok = download_file(
                            url, dest, expected_size=size, force=True, retries=retries,
                        )
                        return name, dl_ok

                    with ThreadPoolExecutor(max_workers=max(1, jobs)) as dl_pool:
                        futs = [dl_pool.submit(_dl_one, t) for t in targets]
                        for fut in as_completed(futs):
                            name, dl_ok = fut.result()
                            e = entry_by_name.get(name, {})
                            if dl_ok:
                                ok += 1
                                report["downloaded"].append(name)
                                dest = out / name
                                need_dec = decrypt and is_unity_bundle_file(dest)
                                with state_lock:
                                    states[name] = {
                                        "version": e.get("version"),
                                        "hash": asset_entry_hash(e),
                                        "size": int(e.get("size") or 0),
                                        "decrypted": not need_dec,
                                    }
                                if need_dec:
                                    _submit_decrypt(name, dest)
                                if ok % 50 == 0:
                                    with state_lock:
                                        save_asset_states(state_path, states)
                                        save_decrypt_state(decrypt_state_path, decrypted_state)
                            else:
                                fail += 1
                            if dl_task is not None:
                                progress.advance(dl_task, 1)

                # 3. 等待解密进程池收尾完成
                for _, dfut in dec_futures:
                    dfut.result()
            finally:
                if dec_pool is not None:
                    dec_pool.shutdown(wait=True)

    report["failed"] = fail + dec_fail_cnt
    save_json_file(out / ASSET_MANIFEST_FILE, entries_all)
    save_asset_states(state_path, states)
    save_decrypt_state(decrypt_state_path, decrypted_state)

    console.print(
        f"[green]{label}完成[/green] 下载/更新={ok} 失败={fail} "
        f"最新={plan['unchanged']}"
        + (f" | 实时解密={dec_ok_cnt} 解密失败={dec_fail_cnt}" if decrypt else "")
    )
    return report


HOTUPDATE_STATE_FILE = ".hotupdate_state.json"


def _hotupdate_auto_decrypt_set() -> set:
    return {name.lower() for name in HOTUPDATE_AUTO_DECRYPT_BUNDLES}


def download_hotupdate_files(
    out_root: str,
    jobs: int = DEFAULT_JOBS,
    force: bool = False,
    retries: int = DEFAULT_RETRIES,
    verify: bool = False,
    decrypt: bool = True,
    decrypt_workers: int = 0,
    only=None,
) -> Tuple[int, int, int]:
    settings = fetch_server_setting()
    hot_bases = settings["hot"]
    if not hot_bases:
        raise RuntimeError("未配置 HotUpdateDataDownLoadServerList")
    hot_base = hot_bases[0]
    out = hotupdate_platform_dir(out_root)
    out.mkdir(parents=True, exist_ok=True)

    list_url = f"{hot_base}/{HOT_UPDATE_REMOTE_DIR}/AllFilesPath.txt"
    list_path = out / "AllFilesPath.txt"
    # 热更清单每次刷新
    if not download_file(list_url, list_path, force=True, retries=retries):
        raise RuntimeError(f"下载 AllFilesPath.txt 失败: {list_url}")

    entries_all = parse_hot_update_filelist(list_path.read_text(encoding="utf-8"))
    entries = [e for e in entries_all if (not only) or only(e["name"])]
    state_path = out / HOTUPDATE_STATE_FILE
    states: Dict[str, Dict[str, Any]] = load_json_file(state_path)
    if force and only is None:
        states = {}
    auto_decrypt_names = _hotupdate_auto_decrypt_set()
    entry_map = {e["name"].lower(): e for e in entries}

    targets = []
    skipped = 0
    pending_dec_names: List[str] = []
    for e in entries:
        name = e["name"]
        dest = out / name
        is_auto_dec = name.lower() in auto_decrypt_names
        if dest.exists() and not force:
            rec = states.get(name) or {}
            # 已原地解密的 UnityCN 包体积与原始 MD5 会变化，凭状态记录 + UnityFS 完整性判断跳过
            if (
                is_auto_dec
                and rec.get("md5") == e["md5"]
                and rec.get("decrypted")
                and is_unity_bundle_file(dest)
                and (not verify or unityfs_is_complete(dest))
            ):
                skipped += 1
                continue
            size_ok = not e["size"] or dest.stat().st_size == e["size"]
            md5_ok = (not verify) or file_md5(dest) == e["md5"]
            if size_ok and md5_ok:
                skipped += 1
                if is_auto_dec and decrypt and is_unityfs_encrypted(dest):
                    pending_dec_names.append(name)
                else:
                    states[name] = {
                        "md5": e["md5"],
                        "size": e["size"],
                        "decrypted": is_auto_dec and not is_unityfs_encrypted(dest),
                    }
                continue
        targets.append(e)

    console.print(
        f"[cyan]热更清单[/cyan] 共 {len(entries)} 个，跳过 {skipped}，待下载 {len(targets)}"
    )

    ok = fail = dec_ok = dec_fail = 0
    dec_skip = sum(
        1 for bname in HOTUPDATE_AUTO_DECRYPT_BUNDLES
        if (not only or only(bname))
        and (out / bname).is_file()
        and bname not in pending_dec_names
        and not any(t["name"].lower() == bname.lower() for t in targets)
        and not is_unityfs_encrypted(out / bname)
    )

    if targets or (decrypt and pending_dec_names):
        n_dec_workers = _resolve_decrypt_workers(decrypt_workers)
        dec_futures: List[Tuple[str, Future]] = []
        dec_pool = ProcessPoolExecutor(max_workers=min(n_dec_workers, 2)) if decrypt else None

        try:
            def _queue_hot_decrypt(bname: str) -> None:
                if dec_pool is None:
                    return
                dest = out / bname
                if dest.is_file() and is_unity_bundle_file(dest):
                    dec_futures.append((bname, dec_pool.submit(decrypt_bundle_worker, str(dest))))

            # 先投递本地已存在但未解密的 gameentryres.b / gameentryscene.b
            for bname in pending_dec_names:
                _queue_hot_decrypt(bname)

            # 并发下载热更文件，gameentryres.b / gameentryscene.b 下完立即投递解密进程池
            if targets:
                with Progress(
                    SpinnerColumn(),
                    TextColumn("[progress.description]{task.description}"),
                    BarColumn(),
                    MofNCompleteColumn(),
                    TimeElapsedColumn(),
                    TimeRemainingColumn(),
                    console=console,
                ) as progress:
                    task = progress.add_task("[cyan]下载热更文件[/cyan]", total=len(targets))

                    def one(e: Dict[str, Any]) -> Tuple[Dict[str, Any], bool]:
                        url = f"{hot_base}/{HOT_UPDATE_REMOTE_DIR}/{e['name']}"
                        res = download_file(
                            url, out / e["name"],
                            expected_size=e["size"],
                            force=force,
                            retries=retries,
                            verify_md5=e["md5"] if verify else "",
                        )
                        return e, res

                    with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
                        futs = [pool.submit(one, e) for e in targets]
                        for fut in as_completed(futs):
                            e, res = fut.result()
                            if res:
                                ok += 1
                                states[e["name"]] = {
                                    "md5": e["md5"],
                                    "size": e["size"],
                                    "decrypted": False,
                                }
                                if decrypt and e["name"].lower() in auto_decrypt_names:
                                    _queue_hot_decrypt(e["name"])
                            else:
                                fail += 1
                            progress.advance(task)

            # 收集解密进程池结果
            for bname, dfut in dec_futures:
                try:
                    _, success = dfut.result()
                except Exception:
                    success = False
                e = entry_map.get(bname.lower())
                if success:
                    dec_ok += 1
                    if e:
                        states[e["name"]] = {
                            "md5": e["md5"],
                            "size": e["size"],
                            "decrypted": True,
                        }
                    console.print(f"[green]✓ 热更包已自动解密[/green] {bname} ({(out / bname).stat().st_size} bytes)")
                else:
                    dec_fail += 1
                    console.print(f"[red]✗ 热更包解密失败[/red] {bname}")
        finally:
            if dec_pool is not None:
                dec_pool.shutdown(wait=True)

    save_json_file(state_path, states)
    console.print(
        f"[green]热更同步完成[/green] 成功={ok} 失败={fail} 跳过={skipped}"
        + (f" | 自动解密={dec_ok} 已解密={dec_skip} 解密失败={dec_fail}" if decrypt else "")
    )
    return len(entries), skipped, fail + dec_fail



def sync_bundles(
    out_root: Optional[str],
    label: str,
    only,
    args,
    force: Optional[bool] = None,
    manifest: Optional[Tuple[str, List[Dict[str, Any]]]] = None,
) -> Dict[str, Any]:
    """按清单检查更新并下载（only 过滤，只动这个模式需要的包）。"""
    return download_asset_bundles(
        out_root=str(mode_root(out_root)),
        jobs=int(getattr(args, "jobs", DEFAULT_JOBS) or DEFAULT_JOBS),
        force=bool(getattr(args, "force", False)) if force is None else bool(force),
        retries=int(getattr(args, "retries", DEFAULT_RETRIES) or DEFAULT_RETRIES),
        decrypt=not bool(getattr(args, "no_decrypt", False)),
        only=only,
        verify=bool(getattr(args, "verify", False)),
        label=label,
        manifest=manifest,
    )


def ensure_hotupdate_dll(out_root: Optional[str], args) -> Path:
    """确保热更主程序集 Assembly-CSharp.dll.bytes 存在且为最新版本（仅同步该文件）。"""
    root = mode_root(out_root)
    dest = hotupdate_platform_dir(out_root) / HOTUPDATE_MAIN_DLL_NAME
    try:
        download_hotupdate_files(
            out_root=str(root),
            jobs=int(getattr(args, "jobs", DEFAULT_JOBS) or DEFAULT_JOBS),
            force=bool(getattr(args, "force", False)),
            retries=int(getattr(args, "retries", DEFAULT_RETRIES) or DEFAULT_RETRIES),
            verify=bool(getattr(args, "verify", False)),
            decrypt=False,
            only=lambda n: n.lower() == HOTUPDATE_MAIN_DLL_NAME.lower(),
        )
    except Exception as exc:  # noqa: BLE001
        if dest.is_file():
            console.print(f"[yellow]⚠ 检查远端热更 DLL 失败，改用本地文件: {exc}[/yellow]")
        else:
            raise
    return dest


