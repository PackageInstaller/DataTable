#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《忘却前夜》（Morimens）QZ CDN 清单查询与多线程下载/实时 UnityCN 解密模块。"""

from __future__ import annotations

import argparse
import hashlib
import json
import multiprocessing
import threading
import time
import uuid
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Tuple

import requests
from rich.progress import (
    BarColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeRemainingColumn,
)

from MorimensCommon import (
    ANDROID_PKG,
    ASSETS_DIR,
    CARBON_URL,
    CDN_LIST,
    CHUNK_SIZE,
    DEFAULT_CHANNEL,
    DEFAULT_DECRYPT_JOBS,
    DEFAULT_JOBS,
    GAME_ID,
    MANIFEST_PATH,
    PRODUCT_CODE,
    RETRY_COUNT,
    STEAM_PKG,
    ProgressPump,
    TaskSpeedColumn,
    TaskStatsColumn,
    console,
    load_manifest,
    now_str,
    save_manifest,
    session,
)
from MorimensDecrypt import (
    _decrypt_process_init,
    _decrypt_process_job,
    decrypt_unitycn,
    install_unitycn,
)


def carbon_body(platform: str) -> Dict[str, Any]:
    os_name = "windows" if platform == "windows" else "android"
    pkg = STEAM_PKG if platform == "windows" else ANDROID_PKG
    uid = str(uuid.uuid4())
    return {
        "id": int(time.time() * 1000),
        "client": {
            "contextInfo": {
                "devInfo": {
                    "os": os_name,
                    "system": os_name,
                    "publishArea": "global",
                    "language": "zh",
                    "langScript": "zh-hans",
                    "airline": "qookka",
                    "uuid": uid,
                    "deviceId": uid,
                    "utdid": uid,
                    "isSimulator": False,
                    "net": "wifi",
                },
                "runId": uid,
                "customInfo": {},
                "gmInfo": {
                    "pkgName": pkg,
                    "app_version_name": "2.5.2",
                    "lua_version": "3.12.0",
                    "ejoysdk_version": "2.10.77",
                    "appVer": "2.5.2",
                },
                "chInfo": {"ch": "", "subCh": ""},
                "accInfo": {},
            },
            "ve": "3.12.0",
            "os": os_name,
            "appId": GAME_ID,
            "env": PRODUCT_CODE,
        },
        "data": {
            "namespaceList": [
                {"version": -1, "namespace": ns, "hash": ""}
                for ns in ("qz_patch", "qz_config", "qz_boot", "apm", "ejoysdk_biz")
            ],
            "exInfos": {},
            "type": 0,
        },
    }


def query_channel(platform: str, channel: str) -> Dict[str, Any]:
    os_name = "windows" if platform == "windows" else "android"
    url = CARBON_URL.format(os=os_name)
    r = session().post(
        url,
        json=carbon_body(platform),
        headers={"Content-Type": "application/json"},
        timeout=30,
    )
    r.raise_for_status()
    body = r.json()
    if (body.get("state") or {}).get("code") != 2000000:
        raise RuntimeError(f"配置中心失败: {body.get('state')}")
    cfgs = body.get("data", {}).get("configList") or []
    patch = next((c for c in cfgs if c.get("namespace") == "qz_patch"), None)
    if not patch:
        raise RuntimeError("配置中心没有 qz_patch")
    cfg = patch.get("config") or {}
    init = cfg.get("initConf") or {}
    addrs = init.get("addressList") or list(CDN_LIST)
    info = cfg.get(channel)
    if not info or not info.get("version"):
        available = [k for k, v in cfg.items() if isinstance(v, dict) and v.get("version")]
        raise RuntimeError(f"没有频道 {channel}，可用: {available}")
    info = dict(info)
    info["_cdns"] = [str(a).rstrip("/") for a in addrs] or list(CDN_LIST)
    info["_hash"] = patch.get("hash", "")
    return info


def http_get(
    url: str, timeout: Any = 60, cdns: Optional[List[str]] = None
) -> requests.Response:
    urls = [url]
    if cdns:
        for cdn in cdns:
            if url.startswith(cdn):
                urls = [
                    url.replace(cdn, other, 1) if other != cdn else url
                    for other in cdns
                ]
                break
    last: Optional[Exception] = None
    for u in urls:
        try:
            r = session().get(u, timeout=timeout, stream=True)
            if r.status_code == 200:
                return r
            last = RuntimeError(f"HTTP {r.status_code} {u}")
        except Exception as e:
            last = e
    raise last or RuntimeError(f"下载失败 {url}")


def fetch_json(url: str, cdns: List[str]) -> Any:
    r = http_get(url, timeout=60, cdns=cdns)
    r.raw.decode_content = True
    return json.loads(r.content)


def file_url(cdns: List[str], folder: str, from_name: str) -> str:
    return f"{cdns[0]}/z1g/{folder}/{from_name}"


def collect_items(
    file_list: List[Dict[str, Any]],
    groups: Optional[Iterable[str]] = None,
    skip_groups: Iterable[str] = (),
    group_prefixes: Tuple[str, ...] = (),
    extra_tos: Iterable[str] = (),
    to_prefixes: Tuple[str, ...] = (),
) -> List[Dict[str, Any]]:
    want_groups = set(groups) if groups else set()
    skip = set(skip_groups)
    want_tos = {x.replace("\\", "/").lstrip("/") for x in extra_tos if x}
    has_filter = bool(want_groups or group_prefixes or want_tos or to_prefixes)

    items: List[Dict[str, Any]] = []
    seen = set()
    for g in file_list:
        name = g.get("g") or "default"
        if name in skip:
            continue
        group_hit = (
            not has_filter
            or name in want_groups
            or (group_prefixes and name.startswith(group_prefixes))
        )
        for it in g.get("items") or []:
            dest = (it.get("to") or "").replace("\\", "/").lstrip("/")
            if not dest or dest in seen:
                continue
            item_hit = (
                group_hit
                or (dest in want_tos)
                or (to_prefixes and dest.lower().startswith(to_prefixes))
            )
            if not item_hit:
                continue
            seen.add(dest)
            items.append(
                {
                    "from": it["from"],
                    "to": dest,
                    "md5": it.get("md5") or "",
                    "size": int(it.get("size") or 0),
                    "group": name,
                }
            )
    return items


def download_one(
    item: Dict[str, Any],
    dest: Path,
    cdns: List[str],
    folder: str,
    decrypt: bool,
    on_bytes=None,
    decrypt_pool: Optional[ProcessPoolExecutor] = None,
) -> Tuple[str, int]:
    """返回 (status, 已向进度条上报的字节数)。"""
    dest.parent.mkdir(parents=True, exist_ok=True)
    url = file_url(cdns, folder, item["from"])
    tmp = dest.with_suffix(dest.suffix + ".part")
    expect = item["md5"].lower()
    size = int(item["size"] or 0)
    last_err: Optional[Exception] = None
    reported = 0

    def report(n: int) -> None:
        nonlocal reported
        if on_bytes and n:
            on_bytes(n)
            reported += n

    def rewind() -> None:
        nonlocal reported
        if on_bytes and reported:
            on_bytes(-reported)
        reported = 0

    for attempt in range(1, RETRY_COUNT + 1):
        rewind()
        try:
            r = http_get(url, timeout=(15, 300), cdns=cdns)
            h = hashlib.md5()
            n = 0
            with tmp.open("wb") as f:
                for chunk in r.iter_content(CHUNK_SIZE):
                    if not chunk:
                        continue
                    f.write(chunk)
                    h.update(chunk)
                    n += len(chunk)
                    report(len(chunk))
            got = h.hexdigest()
            if expect and got != expect:
                raise RuntimeError(f"md5 不符 {got} != {expect}")
            if size and n != size:
                raise RuntimeError(f"大小不符 {n} != {size}")
            if decrypt:
                if decrypt_pool is not None:
                    decrypt_pool.submit(
                        _decrypt_process_job, str(tmp), str(dest)
                    ).result()
                else:
                    decrypt_unitycn(tmp, dest)
            else:
                tmp.replace(dest)
            if size and reported != size:
                report(size - reported)
            return "ok", reported
        except Exception as e:
            last_err = e
            if tmp.exists():
                tmp.unlink(missing_ok=True)
            time.sleep(min(2 * attempt, 8))
    rewind()
    raise RuntimeError(f"{item['to']}: {last_err}")


def fetch_remote_index(platform: str, channel: str) -> Tuple[Dict[str, Any], List[Dict[str, Any]]]:
    info = query_channel(platform, channel)
    origin = info.get("origin") or {}
    folder = origin.get("folder") or channel
    index_file = origin.get("indexFile")
    cdns = info.get("_cdns") or list(CDN_LIST)
    index_url = f"{cdns[0]}/z1g/{folder}/{index_file}"
    file_list = fetch_json(index_url, cdns)
    info["_folder"] = folder
    info["_index_url"] = index_url
    return info, file_list


def sync_assets(
    *,
    assets_dir: Path = ASSETS_DIR,
    platform: str = "windows",
    channel: str = DEFAULT_CHANNEL,
    threads: int = DEFAULT_JOBS,
    decrypt_threads: int = DEFAULT_DECRYPT_JOBS,
    groups: Optional[Iterable[str]] = None,
    skip_groups: Iterable[str] = (),
    group_prefixes: Tuple[str, ...] = (),
    extra_tos: Iterable[str] = (),
    to_prefixes: Tuple[str, ...] = (),
    fresh: bool = False,
    no_decrypt: bool = False,
    limit: int = 0,
    label: str = "查询热更",
) -> Tuple[int, int, int]:
    """增量同步匹配条件的 CDN 资源并并发解密到 assets_dir，返回 (ok, fail, skipped)。"""
    install_unitycn()
    assets_dir.mkdir(parents=True, exist_ok=True)
    manifest_path = assets_dir / ".manifest.json"

    console.print(f"[bold]{label}[/bold] platform={platform} channel={channel}")
    info, file_list = fetch_remote_index(platform, channel)
    pack_key = info.get("packKey") or platform
    version = info["version"]
    origin = info.get("origin") or {}
    folder = info["_folder"]
    cdns = info.get("_cdns") or list(CDN_LIST)
    console.print(
        f"  远程 {channel}  packKey={pack_key}  version=[green]{version}[/green]  "
        f"文件={origin.get('cnt')}  约 {int(origin.get('size') or 0) / 1024 / 1024 / 1024:.2f} GiB"
    )
    console.print(f"  CDN {cdns[0]}")
    console.print(f"  清单 {info['_index_url']}")

    items = collect_items(
        file_list,
        groups=groups,
        skip_groups=skip_groups,
        group_prefixes=group_prefixes,
        extra_tos=extra_tos,
        to_prefixes=to_prefixes,
    )
    if limit:
        items = items[:limit]
    skip_set = set(skip_groups)
    if skip_set:
        console.print(f"  待处理 {len(items)} 个文件（已排除组: {sorted(skip_set)}）")
    else:
        console.print(f"  待处理 {len(items)} 个文件")

    mani = load_manifest(manifest_path)
    local_ver = mani.get("version")
    local_files: Dict[str, Any] = dict(mani.get("files") or {})
    if local_ver and local_ver != version:
        console.print(f"[yellow]本地版本 {local_ver} → 远程 {version}，按 hash 增量[/yellow]")
    elif local_ver == version:
        console.print("本地已是该版本，检查缺文件 / 损坏")
    else:
        console.print("本地无清单，全量下载")

    pending: List[Dict[str, Any]] = []
    skipped = 0
    for it in items:
        rec = local_files.get(it["to"]) or {}
        dest = assets_dir / it["to"]
        if (
            not fresh
            and dest.is_file()
            and dest.stat().st_size > 0
            and rec.get("md5") == it["md5"]
        ):
            skipped += 1
            continue
        pending.append(it)

    console.print(f"  跳过已是最新 {skipped}，实际下载 {len(pending)}")
    if not pending:
        mani.update(
            {
                "channel": channel,
                "packKey": pack_key,
                "version": version,
                "platform": platform,
                "updated": now_str(),
                "files": local_files,
            }
        )
        save_manifest(mani, manifest_path)
        console.print("[green]没有更新[/green]")
        return 0, 0, skipped

    total_bytes = sum(int(i["size"] or 0) for i in pending)
    ok = fail = 0
    lock = threading.Lock()
    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        "[progress.percentage]{task.percentage:>3.1f}%",
        "•",
        TaskStatsColumn(),
        "•",
        TaskSpeedColumn(),
        TimeRemainingColumn(),
        console=console,
        transient=False,
        refresh_per_second=8,
        redirect_stdout=False,
        redirect_stderr=False,
    )
    decrypt_pool: Optional[ProcessPoolExecutor] = None
    if not no_decrypt:
        decrypt_pool = ProcessPoolExecutor(
            max_workers=max(1, decrypt_threads),
            mp_context=multiprocessing.get_context("spawn"),
            initializer=_decrypt_process_init,
        )
    try:
        with progress:
            t_bytes = progress.add_task(
                "[cyan]下载", total=total_bytes or None, kind="bytes"
            )
            t_files = progress.add_task(
                "[green]文件", total=len(pending), kind="files"
            )
            pump = ProgressPump(progress, t_bytes, t_files)
            pump.start()

            def work(it: Dict[str, Any]) -> Tuple[bool, str, Dict[str, Any]]:
                dest = assets_dir / it["to"]
                try:
                    download_one(
                        it,
                        dest,
                        cdns,
                        folder,
                        decrypt=not no_decrypt,
                        on_bytes=pump.add_bytes,
                        decrypt_pool=decrypt_pool,
                    )
                    return True, "", it
                except Exception as e:
                    return False, str(e), it

            try:
                with ThreadPoolExecutor(max_workers=max(1, threads)) as pool:
                    futs = {pool.submit(work, it): it for it in pending}
                    for fut in as_completed(futs):
                        success, msg, it = fut.result()
                        with lock:
                            if success:
                                ok += 1
                                local_files[it["to"]] = {
                                    "md5": it["md5"],
                                    "size": it["size"],
                                    "group": it["group"],
                                }
                            else:
                                fail += 1
                                progress.live.print(f"[red]失败[/red] {it['to']}: {msg}")
                            pump.add_file(1)

                            if (ok + fail) % 50 == 0:
                                mani.update(
                                    {
                                        "channel": channel,
                                        "packKey": pack_key,
                                        "version": version,
                                        "platform": platform,
                                        "files": local_files,
                                    }
                                )
                                save_manifest(mani, manifest_path)
            finally:
                pump.close()
    finally:
        if decrypt_pool is not None:
            decrypt_pool.shutdown(wait=True, cancel_futures=True)

    mani.update(
        {
            "channel": channel,
            "packKey": pack_key,
            "version": version,
            "platform": platform,
            "updated": now_str(),
            "files": local_files,
        }
    )
    save_manifest(mani, manifest_path)
    console.print(
        f"[bold]完成[/bold] 成功={ok} 失败={fail} 跳过={skipped}  "
        f"版本={version} → {assets_dir}"
    )
    return ok, fail, skipped


def run_assets(args: argparse.Namespace) -> int:
    groups = [g.strip() for g in args.groups.split(",") if g.strip()] if args.groups else None
    skip_groups = ("Debug",) if args.skip_debug else ()
    assets_dir = (
        Path(args.assets_dir).expanduser().resolve()
        if getattr(args, "assets_dir", "")
        else ASSETS_DIR
    )
    _, fail, _ = sync_assets(
        assets_dir=assets_dir,
        platform=args.platform,
        channel=args.channel,
        threads=args.threads,
        decrypt_threads=args.decrypt_threads,
        groups=groups,
        skip_groups=skip_groups,
        fresh=args.fresh,
        no_decrypt=args.no_decrypt,
        limit=args.limit,
    )
    return 1 if fail else 0
