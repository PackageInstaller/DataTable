#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《忘却前夜》（Morimens）MasterData 数据表与 Lua 脚本离线解密/反编译模块。

支持两种输入来源：
1. 本地 `LuaT0` 目录或单文件（`--dir lua` 或位置参数）
2. 自动从 `Assets/` 下的团结引擎 `.ab` 包与 `luascript_update.archive` 提取
   （若缺少本地包且未指定 `--no-download`，自动通过 CDN 拉取 `Scripts` / `Lang_Text_*` 等脚本组）
"""

from __future__ import annotations

import argparse
import json
import multiprocessing
import shutil
import subprocess
import tempfile
import time
from concurrent.futures import ProcessPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Tuple

import UnityPy
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
)

from MorimensAssets import sync_assets
from MorimensCommon import (
    ARCHIVE_ASSET_TO,
    ASSETS_DIR,
    DEBUG_CONFIG_ASSET_TO,
    DEFAULT_CHANNEL,
    DEFAULT_DECRYPT_JOBS,
    DEFAULT_JOBS,
    DEFAULT_PLATFORM,
    LANG_GROUP_PREFIX,
    MASTER_DIR,
    SCRIPT_GROUPS,
    console,
    file_nonempty,
    fmt_dur,
    is_luat0,
    is_luat0_bytes,
    write_bytes_atomic,
)
from MorimensDecrypt import (
    extract_luascript_archive,
    install_unitycn,
    luat0_to_luac,
    proto_to_dict,
)

SCRIPT_AB_NAMES = {
    "config.ab",
    "config_debug.ab",
    "ejoysdk_lua.ab",
    "foundation.ab",
    "gamelauncher.ab",
    "gamescript.ab",
    "share.ab",
    "vue.ab",
}


def chunk_relpath(name: str) -> str:
    rel = name.replace("\\", "/").lstrip("/")
    if rel.lower().endswith(".lua"):
        rel = rel[:-4]
    return rel or "chunk"


def _extract_ab_relpath(obj, data) -> str:
    """结合 Unity container 小写目录与 TextAsset.m_Name 还原原始文件名大小写。"""
    rel = getattr(obj, "container", "") or ""
    rel = rel.replace("\\", "/")
    if rel.lower().endswith(".bytes"):
        rel = rel[: -len(".bytes")]
    marker = "assets/lua/"
    low = rel.lower()
    if marker in low:
        rel = rel[low.index(marker) + len(marker) :]
    rel = rel.lstrip("/")

    m_name = str(getattr(data, "m_Name", "") or "").strip()
    if m_name:
        if not m_name.lower().endswith((".lua", ".txt")):
            m_name = f"{m_name}.lua"
        if "/" in rel:
            rel = f"{rel.rsplit('/', 1)[0]}/{m_name}"
        else:
            rel = m_name
    elif not rel:
        rel = f"{obj.path_id}.lua"
    elif not rel.lower().endswith((".lua", ".txt")):
        rel = f"{rel}.lua"
    return rel


def _is_script_bundle(path: Path) -> bool:
    nm = path.name.lower()
    return nm in SCRIPT_AB_NAMES or (nm.startswith("text_") and nm.endswith(".ab"))


def _extract_bundle_luat0(ab_path: Path) -> List[Tuple[str, bytes]]:
    install_unitycn()
    env = UnityPy.load(str(ab_path))
    items: List[Tuple[str, bytes]] = []
    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        try:
            data = obj.read()
            raw = (
                data.m_Script.encode("utf-8", "surrogateescape")
                if isinstance(data.m_Script, str)
                else bytes(data.m_Script)
            )
        except Exception:
            continue
        if not is_luat0_bytes(raw):
            continue
        items.append((_extract_ab_relpath(obj, data), raw))
    return items


def collect_luat0_from_assets(
    assets_dir: Path,
    lua_save_dir: Optional[Path] = None,
    langs: Optional[Iterable[str]] = None,
) -> Dict[str, bytes]:
    """从 Assets/ 下脚本 .ab 与 luascript_update.archive 提取全部 LuaT0 字节流。"""
    want_langs = {x.strip().lower() for x in langs if x.strip()} if langs else None
    ab_files: List[Path] = []
    for p in sorted(assets_dir.rglob("*.ab")):
        if not _is_script_bundle(p):
            continue
        nm = p.name.lower()
        if want_langs is not None and nm.startswith("text_"):
            lang = nm[len("text_") : -len(".ab")]
            if lang not in want_langs:
                continue
        ab_files.append(p)

    collected: Dict[str, bytes] = {}
    for ab in ab_files:
        for rel, raw in _extract_bundle_luat0(ab):
            collected[rel] = raw

    arc_path = assets_dir / ARCHIVE_ASSET_TO
    if arc_path.is_file():
        arc_items = extract_luascript_archive(arc_path.read_bytes(), prefix="local/")
        for rel, raw in arc_items.items():
            if is_luat0_bytes(raw):
                collected[rel] = raw

    if lua_save_dir is not None:
        for rel, raw in collected.items():
            write_bytes_atomic(lua_save_dir / rel, raw)

    return collected


def unluac_one(luac_path: Path, lua_path: Path, nins: int) -> str:
    lua_path.parent.mkdir(parents=True, exist_ok=True)
    tmp_lua = lua_path.with_name(lua_path.name + ".unluac.tmp")
    timeout_sec = max(300, min(1800, nins // 80 + 180))

    def _run_unluac(extra_args: List[str]) -> subprocess.CompletedProcess:
        return subprocess.run(
            ["unluac", *extra_args, "--output", str(tmp_lua), str(luac_path)],
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
            timeout=timeout_sec,
            check=False,
        )

    try:
        for extra, label in (
            (["--rawstring"], "反编译"),
            (["--nodebug", "--rawstring"], "无调试反编译"),
        ):
            r = _run_unluac(extra)
            if r.returncode == 0 and tmp_lua.is_file():
                if tmp_lua.stat().st_size == 0:
                    tmp_lua.write_text("-- empty chunk\n", encoding="utf-8")
                    tmp_lua.replace(lua_path)
                    return "空脚本"
                with tmp_lua.open("rb") as f:
                    head = f.read(16)
                if not head.startswith(b".version"):
                    tmp_lua.replace(lua_path)
                    return label

        r = _run_unluac(["--disassemble", "--nodebug", "--rawstring"])
        if r.returncode == 0 and tmp_lua.is_file() and tmp_lua.stat().st_size > 0:
            tmp_lua.replace(lua_path)
            return "反汇编"
        raise RuntimeError(f"unluac 失败 rc={r.returncode}")
    finally:
        if tmp_lua.exists():
            tmp_lua.unlink(missing_ok=True)


def _process_one_worker(task: Tuple[Any, ...]) -> Tuple[str, str, str, int, Optional[str], Optional[str]]:
    """子进程执行单元：LuaT0 -> .luac -> unluac。

    返回 (status, rel, mode, insns, err_msg, jsonl_line)
    """
    (
        rel,
        src_path_str,
        raw_bytes,
        luac_path_str,
        keep_luac,
        lua_path_str,
        skip_lua,
        want_json,
    ) = task
    luac_path = Path(luac_path_str)
    lua_path = Path(lua_path_str)
    try:
        data = raw_bytes if raw_bytes is not None else Path(src_path_str).read_bytes()
        raw_len = len(data)
        luac_bytes, insns, tree = luat0_to_luac(data, rel)
        jsonl_line: Optional[str] = None
        if want_json:
            payload = {
                "type": "fullproto3",
                "stage": "offline",
                "chunk": {"size": raw_len, "name": rel},
                "proto": proto_to_dict(tree),
            }
            jsonl_line = json.dumps(payload, ensure_ascii=False)

        if keep_luac or not skip_lua:
            write_bytes_atomic(luac_path, luac_bytes)

        mode = "跳过转换"
        if not skip_lua:
            mode = unluac_one(luac_path, lua_path, insns)
        return "ok", rel, mode, insns, None, jsonl_line
    except Exception as exc:  # noqa: BLE001
        return "err", rel, "", 0, str(exc), None
    finally:
        if not keep_luac and luac_path.exists():
            luac_path.unlink(missing_ok=True)


def run_masterdata(args: argparse.Namespace) -> int:
    t_start = time.monotonic()
    master_dir = (
        Path(args.master).expanduser().resolve()
        if getattr(args, "master", "")
        else MASTER_DIR
    )
    luac_opt = getattr(args, "luac", "") or ""
    keep_luac = bool(luac_opt)
    skip_lua = bool(getattr(args, "skip_lua", False))
    fresh = bool(getattr(args, "fresh", False))
    limit = int(getattr(args, "limit", 0) or 0)
    jobs = int(getattr(args, "jobs", DEFAULT_JOBS) or DEFAULT_JOBS)
    if jobs <= 0:
        import os

        jobs = max(1, os.cpu_count() or 1)
    jsonl_opt = getattr(args, "jsonl", "") or ""

    if not skip_lua and shutil.which("unluac") is None:
        raise RuntimeError("找不到 unluac 命令，请先安装 unluac 或加 --skip-lua")

    src_dir_opt = getattr(args, "dir", "") or ""
    one_opt = getattr(args, "file", "") or ""
    assets_dir = (
        Path(args.assets_dir).expanduser().resolve()
        if getattr(args, "assets_dir", "")
        else ASSETS_DIR
    )

    entries: List[Tuple[str, Optional[Path], Optional[bytes]]] = []
    source_desc = ""

    if one_opt:
        p = Path(one_opt).expanduser().resolve()
        if not p.is_file():
            raise FileNotFoundError(f"找不到输入文件: {p}")
        entries.append((p.name, p, None))
        source_desc = "(单文件)"
    elif src_dir_opt:
        in_dir = Path(src_dir_opt).expanduser().resolve()
        if not in_dir.is_dir():
            raise FileNotFoundError(f"找不到 LuaT0 目录: {in_dir}")
        for p in sorted(in_dir.rglob("*")):
            if p.is_file() and is_luat0(p):
                rel = p.relative_to(in_dir).as_posix()
                entries.append((rel, p, None))
        entries.sort(key=lambda x: x[0])
        source_desc = str(in_dir)
    else:
        langs_raw = getattr(args, "langs", "") or ""
        want_langs = [x.strip() for x in langs_raw.split(",") if x.strip()] if langs_raw else None
        if not getattr(args, "no_download", False):
            if want_langs:
                lang_groups = tuple(f"{LANG_GROUP_PREFIX}{x.upper()}" for x in want_langs)
                group_prefixes: Tuple[str, ...] = ()
            else:
                lang_groups = ()
                group_prefixes = (LANG_GROUP_PREFIX,)
            extra_tos = [ARCHIVE_ASSET_TO]
            if not getattr(args, "skip_debug", False):
                extra_tos.append(DEBUG_CONFIG_ASSET_TO)
            _, dl_fail, _ = sync_assets(
                assets_dir=assets_dir,
                platform=getattr(args, "platform", DEFAULT_PLATFORM) or DEFAULT_PLATFORM,
                channel=getattr(args, "channel", DEFAULT_CHANNEL) or DEFAULT_CHANNEL,
                threads=getattr(args, "threads", DEFAULT_JOBS) or DEFAULT_JOBS,
                decrypt_threads=getattr(args, "decrypt_threads", DEFAULT_DECRYPT_JOBS)
                or DEFAULT_DECRYPT_JOBS,
                groups=SCRIPT_GROUPS + lang_groups,
                group_prefixes=group_prefixes,
                extra_tos=extra_tos,
                fresh=False,
                no_decrypt=False,
                label="同步脚本资产",
            )
            if dl_fail:
                raise RuntimeError(f"同步脚本资产有 {dl_fail} 个失败，停止导出")

        lua_save_opt = getattr(args, "lua_dir", "") or ""
        lua_save_dir = Path(lua_save_opt).expanduser().resolve() if lua_save_opt else None
        console.print(f"[bold]从资产包提取 LuaT0[/bold] 源={assets_dir}")
        extracted = collect_luat0_from_assets(
            assets_dir=assets_dir,
            lua_save_dir=lua_save_dir,
            langs=want_langs,
        )
        if not extracted:
            raise RuntimeError(f"在 {assets_dir} 中未找到任何 LuaT0 脚本（可先运行 assets 或不加 --no-download）")
        for rel in sorted(extracted):
            entries.append((rel, None, extracted[rel]))
        source_desc = f"Assets({len(entries)} 条提取)"

    if limit > 0 and len(entries) > limit:
        entries = entries[:limit]

    if not skip_lua:
        master_dir.mkdir(parents=True, exist_ok=True)
    if keep_luac:
        luac_dir = Path(luac_opt).expanduser().resolve()
        luac_dir.mkdir(parents=True, exist_ok=True)
        temp_luac_ctx = None
    elif skip_lua:
        # 显式 --skip-lua 且未传 --luac 时落盘到默认 Luac/，避免结果直接丢弃
        luac_dir = Path(getattr(args, "default_luac", "") or (MASTER_DIR.parent / "Luac"))
        luac_dir.mkdir(parents=True, exist_ok=True)
        keep_luac = True
        temp_luac_ctx = None
    else:
        temp_luac_ctx = tempfile.TemporaryDirectory(prefix="morimens_luac_")
        luac_dir = Path(temp_luac_ctx.name)

    jf = None
    if jsonl_opt:
        jf_path = Path(jsonl_opt).expanduser().resolve()
        jf_path.parent.mkdir(parents=True, exist_ok=True)
        jf = jf_path.open("w" if fresh else "a", encoding="utf-8")

    console.print(
        f"[*] 共 {len(entries)} 个文件  输入={source_desc}  "
        f"Luac={luac_dir if keep_luac else '(临时目录)'}  MasterData={master_dir}  "
        f"断点续传={'关' if fresh else '开'}  进程={jobs}  jsonl={jsonl_opt or '-'}"
    )

    ok = bad = skip = lua_ok = lua_nd = lua_empty = lua_dis = 0
    pending_tasks: List[Tuple[Any, ...]] = []
    for rel, src_path, raw_bytes in entries:
        stem = chunk_relpath(rel)
        luac_path = luac_dir / f"{stem}.luac"
        lua_path = master_dir / f"{stem}.lua"
        target_done = luac_path if skip_lua else lua_path
        if not fresh and file_nonempty(target_done):
            skip += 1
            continue
        pending_tasks.append(
            (
                rel,
                str(src_path) if src_path is not None else "",
                raw_bytes,
                str(luac_path),
                keep_luac,
                str(lua_path),
                skip_lua,
                bool(jf),
            )
        )

    def _record_result(res: Tuple[Any, ...], prog_console) -> None:
        nonlocal ok, bad, lua_ok, lua_nd, lua_empty, lua_dis
        status, rel, mode, _insns, err_msg, jsonl_line = res
        if status == "ok":
            ok += 1
            if mode == "反编译":
                lua_ok += 1
            elif mode == "无调试反编译":
                lua_nd += 1
            elif mode == "空脚本":
                lua_empty += 1
            elif mode == "反汇编":
                lua_dis += 1
            if jf and jsonl_line is not None:
                jf.write(jsonl_line + "\n")
        else:
            bad += 1
            prog_console.print(f"[red]失败[/red] {rel}: {err_msg}")

    try:
        if pending_tasks:
            workers = min(jobs, len(pending_tasks))
            progress = Progress(
                SpinnerColumn(),
                TextColumn("[progress.description]{task.description}"),
                BarColumn(),
                "[progress.percentage]{task.percentage:>3.1f}%",
                "•",
                MofNCompleteColumn(),
                "•",
                TimeElapsedColumn(),
                TimeRemainingColumn(),
                console=console,
                transient=False,
                refresh_per_second=8,
            )
            with progress:
                tid = progress.add_task("[cyan]解密反编译", total=len(pending_tasks))
                if workers == 1:
                    for task in pending_tasks:
                        _record_result(_process_one_worker(task), progress.console)
                        progress.advance(tid, 1)
                else:
                    ctx = multiprocessing.get_context("spawn")
                    with ProcessPoolExecutor(max_workers=workers, mp_context=ctx) as pool:
                        futs = [pool.submit(_process_one_worker, t) for t in pending_tasks]
                        for fut in as_completed(futs):
                            _record_result(fut.result(), progress.console)
                            progress.advance(tid, 1)
    finally:
        if jf is not None:
            jf.close()
        if temp_luac_ctx is not None:
            temp_luac_ctx.cleanup()

    elapsed = fmt_dur(time.monotonic() - t_start)
    console.print(
        f"[bold]== 完成[/bold] 成功={ok} 失败={bad} 跳过={skip} "
        f"反编译={lua_ok} 无调试={lua_nd} 空脚本={lua_empty} 反汇编={lua_dis}  "
        f"耗时={elapsed}  MasterData={master_dir}"
    )
    return 1 if bad else 0
