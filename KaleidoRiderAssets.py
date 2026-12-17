#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《追逐卡蕾多》（KaleidoRIDER）热更资产下载、增量校验与 UE4 Pak 解包流水线。"""

from __future__ import annotations

import json
import os
import queue
import threading
import time
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from typing import Any, Callable, Dict, List, Optional, Set, Tuple

import requests
from rich.progress import (
    BarColumn,
    DownloadColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)

from KaleidoRiderCommon import (
    ASSETS_DIR,
    DEFAULT_ENV,
    DEFAULT_JOBS,
    DEFAULT_OBB_APK,
    DEFAULT_PC_REGION,
    DEFAULT_PLATFORM,
    MANIFEST_PATH,
    PAKS_CACHE_DIR,
    console,
    fmt_bytes,
    load_json_safe,
    normalize_pak_relpath,
    update_version_state,
    write_bytes_atomic,
    write_json_atomic,
)
from KaleidoRiderNet import (
    RemoteUpdateState,
    RepoFileEntry,
    RepoVersionResult,
    fetch_remote_state,
    fetch_repo_files,
    query_repo_version,
)
from KaleidoRiderPak import (
    NifsRemoteArchive,
    PakArchive,
    download_repo_file_to,
    open_local_pc_paks,
    open_obb_paks,
)


def _load_manifest(manifest_path: Path) -> Dict[str, Any]:
    data = load_json_safe(manifest_path, {})
    if not isinstance(data, dict):
        data = {}
    data.setdefault("paks", {})
    data.setdefault("versions", {})
    return data


def _extract_pak_to_assets(
    pak: PakArchive,
    assets_dir: Path,
    source_tag: str,
    priority: int,
    file_priorities: Dict[str, int],
    prio_lock: threading.Lock,
    on_file: Optional[Callable[[int], None]] = None,
) -> Tuple[int, int]:
    """将 PakArchive 内全部文件还原写入 assets_dir，并遵守挂载优先级。"""
    mp = pak.mount_point
    extracted = 0
    total_bytes = 0
    for rel in pak.list_files():
        norm = normalize_pak_relpath(mp, rel)
        with prio_lock:
            prev_p = file_priorities.get(norm, 0)
            if prev_p > priority:
                continue
            file_priorities[norm] = priority
        data = pak.read_file(rel)
        out_path = assets_dir / norm
        write_bytes_atomic(out_path, data)
        extracted += 1
        total_bytes += len(data)
        if on_file:
            on_file(1)
    return extracted, total_bytes


def _should_include_chunk_pak(
    rel_name: str,
    skip_optional: bool,
    only_chunks: Optional[Set[str]],
    langs: Optional[Set[str]],
) -> bool:
    if skip_optional and "optional" in rel_name.lower():
        return False
    if only_chunks:
        base = rel_name.rsplit("/", 1)[-1].lower()
        if not any(c.lower() in base for c in only_chunks):
            return False
    if langs:
        # 音频可选语言包（25=en, 26=ja, 29=ko-KR）按 --langs 过滤
        lang_pak_map = {"pakchunk25": "en", "pakchunk26": "ja", "pakchunk29": "ko"}
        low = rel_name.lower()
        for k, lv in lang_pak_map.items():
            if k in low and lv not in langs:
                return False
    return True


def _unpack_local_paks(
    pak_iter,
    source_prefix: str,
    assets_dir: Path,
    manifest: Dict[str, Any],
    manifest_path: Path,
    file_priorities: Dict[str, int],
    prio_lock: threading.Lock,
    fresh: bool,
    desc_prefix: str,
    prio_fn: Optional[Callable[[str], int]] = None,
) -> int:
    count_paks = 0
    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        TextColumn("{task.completed}/{task.total}"),
        TimeRemainingColumn(),
        console=console,
    ) as prog:
        for pak_name, pak, _ps, psz in pak_iter:
            count_paks += 1
            short_name = Path(pak_name).name
            pak_key = f"{source_prefix}/{short_name}"
            prio = prio_fn(short_name) if prio_fn else 1
            nfiles = len(pak.list_files())
            rec = (manifest.get("paks") or {}).get(pak_key)
            if rec and rec.get("size") == psz and rec.get("files") == nfiles and not fresh:
                console.print(f"[dim]✓ {desc_prefix} 已存在且完整，跳过: {short_name} ({nfiles} 文件, {fmt_bytes(psz)})[/dim]")
                for rel in pak.list_files():
                    norm = normalize_pak_relpath(pak.mount_point, rel)
                    with prio_lock:
                        if prio >= file_priorities.get(norm, 0):
                            file_priorities[norm] = prio
                continue
            t = prog.add_task(f"解包 {desc_prefix} {short_name}", total=nfiles)
            cnt, _bytes = _extract_pak_to_assets(
                pak, assets_dir, pak_key, prio, file_priorities, prio_lock, lambda d, tid=t: prog.update(tid, advance=d)
            )
            manifest["paks"][pak_key] = {"source": source_prefix, "size": psz, "files": cnt, "mount": pak.mount_point}
            write_json_atomic(manifest_path, manifest)
    return count_paks


def _run_download_unpack_pipeline(
    todo: List[Tuple[int, str, str, int, str, bool, Path, Callable[[Callable[[int], None]], None]]],
    assets_dir: Path,
    manifest: Dict[str, Any],
    manifest_path: Path,
    manifest_lock: threading.Lock,
    file_priorities: Dict[str, int],
    prio_lock: threading.Lock,
    jobs: int,
    keep_paks: bool,
) -> List[str]:
    total_dl_bytes = sum(x[3] for x in todo)
    console.print(
        f"[cyan]待同步 {len(todo)} 个热更包/文件，合计 {fmt_bytes(total_dl_bytes)}（下载线程池={min(jobs, 6)}，实时解包流水线开启）[/cyan]"
    )
    unpack_q: queue.Queue[Optional[Tuple[int, str, str, Path, int, str, bool]]] = queue.Queue()
    errors: List[str] = []
    unpacked_cnt = [0]

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        DownloadColumn(),
        TransferSpeedColumn(),
        TimeRemainingColumn(),
        console=console,
    ) as prog:
        dl_task = prog.add_task("[cyan]云端流式下载+扇区解压 (已解包 0 文件)", total=total_dl_bytes)

        def _on_unpack(n: int) -> None:
            with prio_lock:
                unpacked_cnt[0] += n
                cur = unpacked_cnt[0]
            prog.update(dl_task, description=f"[cyan]云端流式下载+扇区解压 (已解包 {cur:,} 文件)")

        def _unpack_worker() -> None:
            while True:
                item = unpack_q.get()
                if item is None:
                    unpack_q.task_done()
                    break
                prio, key, source, local_path, fsize, fmd5, is_pak = item
                try:
                    if is_pak:
                        with open(local_path, "rb") as fp:
                            pak = PakArchive(fp)
                            fcnt, _ = _extract_pak_to_assets(
                                pak, assets_dir, key, prio, file_priorities, prio_lock, _on_unpack
                            )
                        with manifest_lock:
                            manifest["paks"][key] = {
                                "source": source,
                                "md5": fmd5,
                                "size": fsize,
                                "files": fcnt,
                                "mount": pak.mount_point,
                            }
                            write_json_atomic(manifest_path, manifest)
                        if not keep_paks:
                            local_path.unlink(missing_ok=True)
                    else:
                        norm = key.split("/", 1)[1].lstrip("/")
                        if not norm.startswith(("KaleidoRIDER/", "Engine/")):
                            norm = "KaleidoRIDER/" + norm
                        write_bytes_atomic(assets_dir / norm, local_path.read_bytes())
                        _on_unpack(1)
                        with manifest_lock:
                            manifest["paks"][key] = {
                                "source": source,
                                "md5": fmd5,
                                "size": fsize,
                                "files": 1,
                            }
                            write_json_atomic(manifest_path, manifest)
                        if not keep_paks:
                            local_path.unlink(missing_ok=True)
                except Exception as exc:
                    errors.append(f"{key}: {exc}")
                finally:
                    unpack_q.task_done()

        unpack_workers = [threading.Thread(target=_unpack_worker, daemon=True) for _ in range(2)]
        for tw in unpack_workers:
            tw.start()

        phases = [
            [x for x in todo if x[0] < 4],
            [x for x in todo if x[0] >= 4],
        ]
        dl_workers = min(jobs, 6)
        for phase in phases:
            if not phase:
                continue

            def _dl_one(entry) -> None:
                prio, key, source, fsize, fmd5, is_pak, cache_file, dl_fn = entry
                try:
                    dl_fn(lambda n: prog.update(dl_task, advance=n))
                    unpack_q.put((prio, key, source, cache_file, fsize, fmd5, is_pak))
                except Exception as exc:
                    errors.append(f"下载 {key}: {exc}")

            with ThreadPoolExecutor(max_workers=dl_workers) as ex:
                list(ex.map(_dl_one, phase))
            unpack_q.join()

        for _ in unpack_workers:
            unpack_q.put(None)
        for tw in unpack_workers:
            tw.join()

    return errors


def _plan_pc_repo_tasks(
    ver_res: RepoVersionResult,
    pc_region: str,
    paks_cache: Path,
    manifest: Dict[str, Any],
    fresh: bool,
    patch_only: bool,
    skip_optional: bool,
    only_chunks: Optional[Set[str]],
    langs: Optional[Set[str]],
    sess: requests.Session,
) -> Tuple[List[Tuple[int, str, str, int, str, bool, Path, Callable[[Callable[[int], None]], None]]], int, int]:
    entries = fetch_repo_files(ver_res, session=sess)
    source = f"PC_{pc_region}"
    manifest["versions"][source] = ver_res.version_id or ver_res.version_name
    todo: List[Tuple[int, str, str, int, str, bool, Path, Callable[[Callable[[int], None]], None]]] = []
    skipped_cnt = 0
    skipped_bytes = 0

    for cdn_root, ent in entries:
        low = ent.path.lower()
        is_pak = low.endswith(".pak")
        is_content = is_pak or "/content/" in low or low.endswith((".ini", ".json", ".locres", ".uplugin", ".uproject"))
        if not is_content:
            continue
        if is_pak:
            is_patch_pak = Path(ent.path).stem.lower().endswith("_p")
            if patch_only and not is_patch_pak:
                continue
            if not _should_include_chunk_pak(ent.path, skip_optional, only_chunks, langs):
                continue
            prio = 4 if is_patch_pak else 2
        else:
            if patch_only:
                continue
            prio = 3

        key = f"{source}/{ent.path}"
        rec = (manifest.get("paks") or {}).get(key)
        if rec and rec.get("md5") == ent.md5 and rec.get("size") == ent.size and not fresh:
            skipped_cnt += 1
            skipped_bytes += ent.size
            continue

        cache_file = paks_cache / source / ent.path

        def _make_dl(cdn: str = cdn_root, e: RepoFileEntry = ent, dst: Path = cache_file):
            return lambda cb: download_repo_file_to(cdn, e, dst, progress_cb=cb, verify_md5=True, workers=4)

        todo.append((prio, key, source, ent.size, ent.md5, is_pak, cache_file, _make_dl()))

    return todo, skipped_cnt, skipped_bytes


def run_assets(args) -> int:
    started = time.time()
    env = getattr(args, "env", DEFAULT_ENV) or DEFAULT_ENV
    app_version_arg = str(getattr(args, "app_version", "") or "").strip() or None
    platform = str(getattr(args, "platform", DEFAULT_PLATFORM) or DEFAULT_PLATFORM).lower()
    pc_region = str(getattr(args, "pc_region", DEFAULT_PC_REGION) or DEFAULT_PC_REGION).lower()
    pc_dir_arg = str(getattr(args, "pc_dir", "") or "").strip()
    cookie = str(getattr(args, "cookie", "") or "").strip()
    assets_dir = Path(getattr(args, "assets_dir", "") or ASSETS_DIR).resolve()
    obb_apk = Path(getattr(args, "obb", "") or DEFAULT_OBB_APK).resolve()
    jobs = max(1, int(getattr(args, "jobs", DEFAULT_JOBS) or DEFAULT_JOBS))
    fresh = bool(getattr(args, "fresh", False))
    no_remote = bool(getattr(args, "no_remote", False))
    patch_only = bool(getattr(args, "patch_only", False))
    skip_obb = bool(getattr(args, "skip_obb", False))
    skip_optional = bool(getattr(args, "skip_optional", False))
    keep_paks = bool(getattr(args, "keep_paks", False))
    raw_chunks = str(getattr(args, "chunks", "") or "").strip()
    only_chunks = {x.strip() for x in raw_chunks.split(",") if x.strip()} if raw_chunks else None
    raw_langs = str(getattr(args, "langs", "") or "").strip().lower()
    langs = {x.strip() for x in raw_langs.split(",") if x.strip()} if raw_langs else None

    assets_dir.mkdir(parents=True, exist_ok=True)
    paks_cache = assets_dir / ".paks_cache"
    paks_cache.mkdir(parents=True, exist_ok=True)
    manifest_path = assets_dir / ".manifest.json"
    manifest = {"paks": {}, "versions": {}} if fresh else _load_manifest(manifest_path)

    file_priorities: Dict[str, int] = {}
    prio_lock = threading.Lock()
    manifest_lock = threading.Lock()

    console.print(f"[bold cyan]=== 同步并还原《追逐卡蕾多》全量资产到 {assets_dir} (platform={platform}) ===[/bold cyan]")

    sess = requests.Session()
    used_pc_source = False

    # 1A. 若指定了本地 PC 客户端目录，优先直接解包 Windows .pak
    if platform in ("pc", "auto") and pc_dir_arg:
        pc_dir = Path(pc_dir_arg).resolve()
        if not pc_dir.is_dir():
            console.print(f"[red]✗ 指定的 --pc-dir 不存在: {pc_dir}[/red]")
            if platform == "pc":
                return 1
        else:
            pc_cnt = _unpack_local_paks(
                open_local_pc_paks(pc_dir),
                "pc_dir",
                assets_dir,
                manifest,
                manifest_path,
                file_priorities,
                prio_lock,
                fresh,
                "PC",
                prio_fn=lambda nm: 4 if Path(nm).stem.lower().endswith("_p") else 1,
            )
            if pc_cnt > 0:
                used_pc_source = True
            elif platform == "pc" and no_remote:
                console.print(f"[red]✗ --pc-dir 中未找到 .pak 文件: {pc_dir}[/red]")
                return 1

    # 1B. PC RepoSVC 仓库尝试 (platform in ("pc", "auto") and not no_remote)
    if platform in ("pc", "auto") and not no_remote and not used_pc_source:
        pc_ver = query_repo_version(pc_region=pc_region, target="game", cookie=cookie, session=sess)
        if pc_ver.error_code == 0 and pc_ver.cos_repos:
            console.print(
                f"[green]✓ PC Depot ({pc_region}, GameId={pc_ver.game_id}):[/green] {pc_ver.version_id} ({pc_ver.version_name})"
            )
            todo, skipped_cnt, skipped_bytes = _plan_pc_repo_tasks(
                pc_ver, pc_region, paks_cache, manifest, fresh, patch_only, skip_optional, only_chunks, langs, sess
            )
            if skipped_cnt:
                console.print(f"[green]✓ 本地已最新且校验通过:[/green] {skipped_cnt} 项 ({fmt_bytes(skipped_bytes)})，直接跳过")
            if todo:
                errs = _run_download_unpack_pipeline(
                    todo, assets_dir, manifest, manifest_path, manifest_lock, file_priorities, prio_lock, jobs, keep_paks
                )
                if errs:
                    for err in errs[:10]:
                        console.print(f"[red]✗ {err}[/red]")
                    return 1
            else:
                console.print(f"[bold green]✓ 全部 PC 资产已处于最新状态！耗时 {time.time() - started:.1f}s[/bold green]")
            manifest["versions"][f"PC_{pc_region}_build_id"] = pc_ver.build_id
            write_json_atomic(manifest_path, manifest)
            update_version_state(
                env,
                {
                    "discovered": {
                        "checked_at": time.strftime("%Y-%m-%d %H:%M:%S"),
                        f"pc_{pc_region}": {"version_id": pc_ver.version_id, "build_id": pc_ver.build_id},
                    },
                    "assets": {
                        "updated_at": time.strftime("%Y-%m-%d %H:%M:%S"),
                        "source": f"PC_{pc_region}",
                        "pc_version_id": pc_ver.version_id,
                        "pc_build_id": pc_ver.build_id,
                    },
                },
            )
            return 0

        msg = f"PC Depot ({pc_region}, GameId={pc_ver.game_id}, branch={pc_ver.branch_id}, region={pc_ver.region_id}) 返回 error_code={pc_ver.error_code} ({pc_ver.error_msg})"
        if platform == "pc":
            console.print(f"[red]✗ {msg}[/red]")
            console.print("[yellow]提示: PC 游戏主仓库当前需要测试白名单 Cookie (--cookie 或 KALEIDORIDER_PC_COOKIE)，或通过 --pc-dir 指定本地 PC 客户端目录。[/yellow]")
            return 1
        console.print(f"[yellow]! {msg} -> auto 模式回退至 TUAP 通道 (OBB + ChunkPuffer + PatchPuffer)[/yellow]")

    if used_pc_source and (no_remote or platform == "pc"):
        write_json_atomic(manifest_path, manifest)
        console.print(f"[bold green]✓ 本地 PC 资产解包完成！耗时 {time.time() - started:.1f}s -> {assets_dir}[/bold green]")
        return 0

    # 2. 本地 Android OBB Pak（pakchunk0 / 32 / 33），Priority=1
    if not used_pc_source and not skip_obb and obb_apk.is_file():
        _unpack_local_paks(
            open_obb_paks(obb_apk),
            "obb",
            assets_dir,
            manifest,
            manifest_path,
            file_priorities,
            prio_lock,
            fresh,
            "OBB",
        )

    if no_remote:
        console.print("[yellow]已指定 --no-remote，跳过云端 Puffer / Patch 拉取。[/yellow]")
        return 0

    # 3. 自动获取最新版本号并拉取 TUAP 远端 NIFS 清单（PatchPuffer + ChunkPuffer + AppDiffPuffer）
    state: RemoteUpdateState = fetch_remote_state(env=env, app_version=app_version_arg, session=sess)
    prev_vers = dict(manifest.get("versions") or {})
    prev_av = str(prev_vers.get("app_version") or "")
    prev_pv = str(prev_vers.get("PatchPuffer") or "")
    console.print(
        f"[green]✓ 环境:[/green] {state.env_label}  "
        f"[green]自动发现基线:[/green] App={state.app_version}"
        + (f"（原 {prev_av}）" if prev_av and prev_av != state.app_version else "")
        + f" / BaseRes={state.res_version}"
    )

    tuap_todo: List[Tuple[int, str, str, int, str, bool, Path, Callable[[Callable[[int], None]], None]]] = []
    skipped_cnt = 0
    skipped_bytes = 0
    active_patch_keys: Set[str] = set()
    patch_p4_ver = ""
    patch_last_paks: List[str] = []

    def _collect_nifs(prio: int, group: str, url: str) -> None:
        nonlocal skipped_cnt, skipped_bytes, patch_p4_ver
        if not url:
            return
        arc = NifsRemoteArchive(url, session=sess)
        pfl = json.loads(arc.read_file("PakFileList.json").decode("utf-8"))
        selected: List[Tuple[str, dict, bool]] = []
        if group == "PatchPuffer":
            patch_p4_ver = str(pfl.get("p4_version") or "")
            for pitem in pfl.get("patch") or []:
                cid = pitem.get("chunkid", "")
                last_pak = pitem.get("last", "")
                if last_pak:
                    patch_last_paks.append(last_pak)
                    rel = f"{cid}/{last_pak}" if cid else last_pak
                    active_patch_keys.add(f"{group}/{rel}")
                    ent = arc.files_by_name.get(rel) or arc.lookup_entry(rel)
                    if ent:
                        selected.append((rel, ent, True))
            for out_rel in pfl.get("outpak_content") or []:
                active_patch_keys.add(f"{group}/{out_rel}")
                ent = arc.files_by_name.get(out_rel) or arc.lookup_entry(out_rel)
                if ent:
                    selected.append((out_rel, ent, False))
        else:
            for frel in (pfl.get("files") or {}).keys():
                if not _should_include_chunk_pak(frel, skip_optional, only_chunks, langs):
                    continue
                ent = arc.files_by_name.get(frel) or arc.lookup_entry(frel)
                if ent:
                    selected.append((frel, ent, frel.endswith(".pak")))
            for arel in (pfl.get("assets") or {}).keys():
                ent = arc.files_by_name.get(arel) or arc.lookup_entry(arel)
                if ent:
                    selected.append((arel, ent, False))

        for rel, ent, is_pak in selected:
            key = f"{group}/{rel}"
            rec = (manifest.get("paks") or {}).get(key)
            if rec and rec.get("md5") == ent.get("md5") and rec.get("size") == ent.get("fsize") and not fresh:
                skipped_cnt += 1
                skipped_bytes += ent["fsize"]
                continue
            cache_file = paks_cache / group / rel

            def _make_nifs_dl(src_arc: NifsRemoteArchive = arc, e: dict = ent, dst: Path = cache_file):
                def _run(cb: Callable[[int], None]) -> None:
                    local_arc = NifsRemoteArchive.__new__(NifsRemoteArchive)
                    local_arc.__dict__.update(src_arc.__dict__)
                    local_arc.sess = requests.Session()
                    local_arc.download_file_to(e, dst, progress_cb=cb, verify_md5=True)
                return _run

            tuap_todo.append((prio, key, group, ent["fsize"], ent.get("md5", ""), is_pak, cache_file, _make_nifs_dl()))

    if not patch_only and state.chunk_puffer and state.chunk_puffer.url:
        console.print(f"[cyan]正在解析 ChunkPuffer ({state.chunk_puffer.version})...[/cyan]")
        _collect_nifs(2, "ChunkPuffer", state.chunk_puffer.url)
        manifest["versions"]["ChunkPuffer"] = state.chunk_puffer.version
        manifest["versions"]["chunk_md5"] = state.chunk_puffer.md5
    if not patch_only and state.appdiff_puffer and state.appdiff_puffer.url:
        _collect_nifs(3, "AppDiffPuffer", state.appdiff_puffer.url)
        manifest["versions"]["AppDiffPuffer"] = state.appdiff_puffer.version
    if state.patch_puffer and state.patch_puffer.url:
        diff_note = f"（原 {prev_pv} -> 发现更新!）" if prev_pv and prev_pv != state.patch_puffer.version else ""
        console.print(f"[cyan]正在解析 PatchPuffer ({state.patch_puffer.version})...[/cyan]{diff_note}")
        _collect_nifs(4, "PatchPuffer", state.patch_puffer.url)
        manifest["versions"]["PatchPuffer"] = state.patch_puffer.version
        manifest["versions"]["patch_md5"] = state.patch_puffer.md5
        if patch_p4_ver:
            manifest["versions"]["patch_p4_version"] = patch_p4_ver

    manifest["versions"]["app_version"] = state.app_version
    manifest["versions"]["res_version"] = state.res_version

    def _save_versions_and_prune() -> None:
        if active_patch_keys:
            for old_k in [k for k in list((manifest.get("paks") or {}).keys()) if k.startswith("PatchPuffer/") and k not in active_patch_keys]:
                manifest["paks"].pop(old_k, None)
        write_json_atomic(manifest_path, manifest)
        now_ts = time.strftime("%Y-%m-%d %H:%M:%S")
        discovered_rec = {
            "checked_at": now_ts,
            "app_version": state.app_version,
            "res_version": state.res_version,
            "patch_puffer_version": state.patch_puffer.version if state.patch_puffer else "",
            "patch_puffer_md5": state.patch_puffer.md5 if state.patch_puffer else "",
            "patch_p4_version": patch_p4_ver,
            "patch_last_paks": patch_last_paks,
            "chunk_puffer_version": state.chunk_puffer.version if state.chunk_puffer else "",
            "chunk_puffer_md5": state.chunk_puffer.md5 if state.chunk_puffer else "",
            "appdiff_puffer_version": state.appdiff_puffer.version if state.appdiff_puffer else "",
        }
        assets_rec = {
            "updated_at": now_ts,
            "app_version": state.app_version,
            "res_version": state.res_version,
            "patch_puffer_version": manifest["versions"].get("PatchPuffer", ""),
            "patch_p4_version": manifest["versions"].get("patch_p4_version", ""),
            "chunk_puffer_version": manifest["versions"].get("ChunkPuffer", ""),
        }
        update_version_state(env, {"discovered": discovered_rec, "assets": assets_rec})

    if skipped_cnt:
        console.print(f"[green]✓ 本地已最新且校验通过:[/green] {skipped_cnt} 项 ({fmt_bytes(skipped_bytes)})，直接跳过")
    if not tuap_todo:
        _save_versions_and_prune()
        console.print(f"[bold green]✓ 全部资产已处于最新状态！耗时 {time.time() - started:.1f}s[/bold green]")
        return 0

    tuap_todo.sort(key=lambda x: (x[0], x[3]))
    errors = _run_download_unpack_pipeline(
        tuap_todo, assets_dir, manifest, manifest_path, manifest_lock, file_priorities, prio_lock, jobs, keep_paks
    )
    if errors:
        for err in errors[:10]:
            console.print(f"[red]✗ {err}[/red]")
        return 1

    _save_versions_and_prune()
    console.print(f"[bold green]✓ 资产同步与解包完成！耗时 {time.time() - started:.1f}s -> {assets_dir}[/bold green]")
    return 0
