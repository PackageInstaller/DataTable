#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《追逐卡蕾多》（KaleidoRIDER）资产热更与 MasterData / 配置解析工具。

模块划分：
  KaleidoRiderCommon.py     - 公共常量、路径配置、版本转换与原子写入辅助
  KaleidoRiderPak.py        - UE4.26 Pak v11 (AES-256-ECB + Zlib/Oodle)、NIFS 与 RepoSVC Chunkv2 读取器
  KaleidoRiderNet.py        - Alidns DoH + TUAP RPC + Level Infinite PC RepoSVC & Manifestv2 客户端
  KaleidoRiderAssets.py     - PC Repo / OBB / ChunkPuffer / PatchPuffer 增量校验、流式下载与双轨解包
  KaleidoRiderMasterData.py - Locres / Lua 5.4 (.lua) / UE4 DataTable / .pb / CSV(.csv) / Wwise 导出
"""

from __future__ import annotations

import argparse
import json
import sys
import time
from pathlib import Path
from typing import Any, Dict, List, Optional

import requests
from rich.table import Table

from KaleidoRiderAssets import run_assets
from KaleidoRiderCommon import (
    ASSETS_DIR,
    DEFAULT_APP_VERSION,
    DEFAULT_ENV,
    DEFAULT_JOBS,
    DEFAULT_LANG,
    DEFAULT_OBB_APK,
    DEFAULT_PC_REGION,
    DEFAULT_PLATFORM,
    DEFAULT_RES_VERSION,
    ENV_ENDPOINTS,
    GAME_TITLE,
    MASTER_DIR,
    MANIFEST_PATH,
    MASTER_STATE_PATH,
    PC_REPO_ENDPOINTS,
    console,
    fmt_bytes,
    load_json_safe,
    update_version_state,
)
from KaleidoRiderMasterData import run_masterdata
from KaleidoRiderNet import fetch_remote_state, fetch_repo_files, query_repo_version
from KaleidoRiderPak import NifsRemoteArchive


def cmd_status(args: argparse.Namespace) -> int:
    env = getattr(args, "env", DEFAULT_ENV) or DEFAULT_ENV
    app_version_arg = str(getattr(args, "app_version", "") or "").strip() or None
    cookie = str(getattr(args, "cookie", "") or "").strip()
    quick = bool(getattr(args, "quick", False))
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》热更版本与本地导出状态 ===[/bold cyan]\n")

    sess = requests.Session()

    # 1. PC Level Infinite RepoSVC 状态
    pc_tbl = Table(title="PC 客户端 Level Infinite RepoSVC 状态")
    pc_tbl.add_column("区域 / 目标", style="cyan")
    pc_tbl.add_column("GameID / Branch", justify="right")
    pc_tbl.add_column("版本号", style="green")
    pc_tbl.add_column("状态 / error_code", justify="right")
    pc_tbl.add_column("文件数 / 大小", justify="right", style="magenta")

    pc_discovered: Dict[str, Any] = {}
    for reg_key in PC_REPO_ENDPOINTS:
        for tgt in ("launcher", "game"):
            try:
                rv = query_repo_version(pc_region=reg_key, target=tgt, cookie=cookie, session=sess)
                st_txt = "0 (success)" if rv.error_code == 0 else f"{rv.error_code} ({rv.error_msg})"
                fstat = "-"
                if rv.error_code == 0 and rv.cos_repos:
                    if not quick:
                        entries = fetch_repo_files(rv, session=sess)
                        tot_sz = sum(e.size for _, e in entries)
                        fstat = f"{len(entries):,} files / {fmt_bytes(tot_sz)}"
                    else:
                        fstat = fmt_bytes(rv.installed_size) if rv.installed_size else "OK"
                if tgt == "game":
                    pc_discovered[reg_key] = {
                        "version_id": rv.version_id,
                        "build_id": rv.build_id,
                        "error_code": rv.error_code,
                    }
                pc_tbl.add_row(
                    f"{reg_key}/{tgt}",
                    f"{rv.game_id} (b={rv.branch_id})",
                    rv.version_id or "-",
                    st_txt,
                    fstat,
                )
            except Exception as exc:
                pc_tbl.add_row(f"{reg_key}/{tgt}", "-", "-", f"err: {exc}", "-")

    console.print(pc_tbl)
    console.print()

    # 2. TUAP Dolphin / Puffer 状态（自动从 Dolphin 探测最新 AppVersion）
    state = fetch_remote_state(env=env, app_version=app_version_arg, session=sess)

    console.print(f"[green]✓ TUAP 目标环境:[/green] {state.env} ({state.env_label})")
    console.print(f"[green]✓ 自动探测基线:[/green] App={state.app_version}  BaseRes={state.res_version}")
    if state.dolphin:
        console.print(
            f"[green]✓ Dolphin ApkUpdate:[/green] ver=[bold]{state.dolphin.version}[/bold] "
            f"result={state.dolphin.result} url={state.dolphin.url or '-'}"
        )

    remote_tbl = Table(title="云端 TUAP Puffer / Patch NIFS 清单")
    remote_tbl.add_column("频道", style="cyan")
    remote_tbl.add_column("ProductID", justify="right")
    remote_tbl.add_column("版本号", style="green")
    remote_tbl.add_column("文件数 / 内容", justify="right")
    remote_tbl.add_column("IFS 大小 / 状态", justify="right", style="magenta")

    patch_p4_ver = ""
    patch_last_paks: List[str] = []
    for rsp in (state.patch_puffer, state.chunk_puffer, state.appdiff_puffer):
        if not rsp:
            continue
        finfo = "-"
        ifs_sz = f"ret={rsp.result}" if rsp.result != 0 and not rsp.url else "-"
        if rsp.url:
            try:
                if not quick:
                    hr = sess.head(rsp.url, timeout=15)
                    cl = int(hr.headers.get("Content-Length") or 0)
                    ifs_sz = fmt_bytes(cl) if cl else "-"
                    arc = NifsRemoteArchive(rsp.url, session=sess)
                    pfl = json.loads(arc.read_file("PakFileList.json").decode("utf-8"))
                    if "patch" in pfl:
                        patch_p4_ver = str(pfl.get("p4_version") or "")
                        patch_last_paks = [str(p.get("last") or "") for p in (pfl.get("patch") or []) if p.get("last")]
                        finfo = f"p4={patch_p4_ver or '-'}, patch={len(pfl['patch'])}, outpak={len(pfl.get('outpak_content') or [])}, raw={len(arc.files_by_name)}"
                    else:
                        finfo = f"files={len(pfl.get('files') or {})}, assets={len(pfl.get('assets') or {})}"
                else:
                    hr = sess.head(rsp.url, timeout=15)
                    cl = int(hr.headers.get("Content-Length") or 0)
                    ifs_sz = fmt_bytes(cl) if cl else "-"
            except Exception as exc:
                finfo = f"err: {exc}"
        remote_tbl.add_row(rsp.channel_name, str(rsp.product_id), rsp.version or "-", finfo, ifs_sz)

    console.print(remote_tbl)
    console.print()

    # 记录云端发现版本快照到 version_state.json
    discovered_snap: Dict[str, Any] = {
        "checked_at": time.strftime("%Y-%m-%d %H:%M:%S"),
        "app_version": state.app_version,
        "res_version": state.res_version,
        "patch_puffer_version": state.patch_puffer.version if state.patch_puffer else "",
        "patch_puffer_md5": state.patch_puffer.md5 if state.patch_puffer else "",
        "chunk_puffer_version": state.chunk_puffer.version if state.chunk_puffer else "",
        "chunk_puffer_md5": state.chunk_puffer.md5 if state.chunk_puffer else "",
        "appdiff_puffer_version": state.appdiff_puffer.version if state.appdiff_puffer else "",
        "pc": pc_discovered,
    }
    if patch_p4_ver:
        discovered_snap["patch_p4_version"] = patch_p4_ver
    if patch_last_paks:
        discovered_snap["patch_last_paks"] = patch_last_paks
    update_version_state(env, {"discovered": discovered_snap})

    def _count(path: Path, pattern: str) -> int:
        return sum(1 for p in path.rglob(pattern) if p.is_file() and not p.name.startswith(".")) if path.exists() else 0

    assets_dir = Path(getattr(args, "assets_dir", "") or ASSETS_DIR).resolve()
    master_dir = Path(getattr(args, "master", "") or MASTER_DIR).resolve()
    mani = load_json_safe(assets_dir / ".manifest.json", {})
    md_state = load_json_safe(master_dir / ".masterdata_state.json", {})
    mani_vers = (mani or {}).get("versions") or {}
    md_remote = (md_state or {}).get("remote") or {}
    md_fp = (md_state or {}).get("fingerprint") or {}

    cloud_patch = state.patch_puffer.version if state.patch_puffer else ""
    cloud_patch_md5 = state.patch_puffer.md5 if state.patch_puffer else ""
    cloud_chunk = state.chunk_puffer.version if state.chunk_puffer else ""

    assets_patch = str(mani_vers.get("PatchPuffer") or "无")
    assets_chunk = str(mani_vers.get("ChunkPuffer") or "无")
    assets_av = str(mani_vers.get("app_version") or md_remote.get("app_version") or "-")
    md_av = str(md_fp.get("app_version") or md_remote.get("app_version") or "无")
    md_patch = str(md_fp.get("patch_puffer_version") or md_remote.get("patch_puffer_version") or "无")
    md_patch_md5 = str(md_fp.get("patch_puffer_md5") or md_remote.get("patch_puffer_md5") or "")
    md_chunk = str(md_fp.get("chunk_puffer_version") or md_remote.get("chunk_puffer_version") or "无")

    def _sync_tag(local_v: str, cloud_v: str, local_md5: str = "", cloud_md5: str = "") -> str:
        if not cloud_v or cloud_v == "0.0.0.0":
            return "-"
        if local_v != cloud_v or (cloud_md5 and local_md5 and local_md5 != cloud_md5):
            return f"{local_v} -> [yellow]需更新 ({cloud_v})[/yellow]"
        return f"{local_v} [green](最新)[/green]"

    lua_cnt = _count(master_dir / "LuaConfigs", "*.lua")
    stale_lua_json = _count(master_dir / "LuaConfigs", "*.json")
    lua_stat = f"{lua_cnt:,}" + (f" (旧 .json: {stale_lua_json})" if stale_lua_json else "")

    local_tbl = Table(title="本地同步与版本比对统计")
    local_tbl.add_column("目录 / 项", style="cyan")
    local_tbl.add_column("数量 / 状态", justify="right", style="magenta")
    local_tbl.add_row("Assets/ (全部提取文件)", f"{_count(assets_dir, '*'):,}")
    local_tbl.add_row("Assets/ 已记录 Pak 数", str(len((mani or {}).get("paks") or {})))
    local_tbl.add_row("Assets/ PatchPuffer", _sync_tag(assets_patch, cloud_patch, str(mani_vers.get("patch_md5") or ""), cloud_patch_md5))
    local_tbl.add_row("Assets/ ChunkPuffer", _sync_tag(assets_chunk, cloud_chunk))
    local_tbl.add_row("Assets/ 基线 AppVersion", _sync_tag(assets_av, state.app_version))
    local_tbl.add_row("MasterData/ PatchPuffer", _sync_tag(md_patch, cloud_patch, md_patch_md5, cloud_patch_md5))
    local_tbl.add_row("MasterData/ ChunkPuffer", _sync_tag(md_chunk, cloud_chunk))
    local_tbl.add_row("MasterData/ 基线 AppVersion", _sync_tag(md_av, state.app_version))
    local_tbl.add_row("MasterData/LuaConfigs (*.lua)", lua_stat)
    local_tbl.add_row(
        "MasterData/Config/AudioEventsDuration.lua",
        "存在" if (master_dir / "Config" / "AudioEventsDuration.lua").is_file() else "无",
    )
    local_tbl.add_row("MasterData/DataTables (*.json)", f"{_count(master_dir / 'DataTables', '*.json'):,}")
    local_tbl.add_row("MasterData/Localization (*.json)", f"{_count(master_dir / 'Localization', '*.json'):,}")
    local_tbl.add_row("MasterData/Network (*.proto / *.json)", f"{_count(master_dir / 'Network', '*'):,}")
    csv_cnt = _count(master_dir / "NonAsset/CSV", "*.csv")
    stale_csv_json = _count(master_dir / "NonAsset/CSV", "*.json")
    csv_stat = f"{csv_cnt:,}" + (f" (旧 .json: {stale_csv_json})" if stale_csv_json else "")
    local_tbl.add_row("MasterData/NonAsset/CSV (*.csv)", csv_stat)
    local_tbl.add_row("MasterData/ 最近更新时间", str((md_state or {}).get("updated_at") or "无"))
    console.print(local_tbl)
    return 0


def cmd_all(args: argparse.Namespace) -> int:
    rc = run_assets(args)
    if rc != 0:
        return rc
    return run_masterdata(args)


def _add_shared_args(p: argparse.ArgumentParser) -> None:
    p.add_argument("--env", choices=tuple(ENV_ENDPOINTS.keys()), default=DEFAULT_ENV, help=f"TUAP 服务器环境 (默认 {DEFAULT_ENV})")
    p.add_argument("--app-version", default="", help="手动指定 AppVersion（默认留空自动从云端 Dolphin 探测最新版本号）")
    p.add_argument("--platform", choices=("auto", "pc", "android"), default=DEFAULT_PLATFORM, help=f"资产来源平台优先级 (默认 {DEFAULT_PLATFORM}，优先 PC 并在无权限时回退 TUAP)")
    p.add_argument("--pc-region", choices=tuple(PC_REPO_ENDPOINTS.keys()), default=DEFAULT_PC_REGION, help=f"PC Level Infinite 区域 (默认 {DEFAULT_PC_REGION})")
    p.add_argument("--pc-dir", default="", help="本地已安装的 PC Windows 客户端目录（含 Content/Paks / ChunkPaks）")
    p.add_argument("--cookie", default="", help="PC RepoSVC 鉴权 Cookie（或设置环境变量 KALEIDORIDER_PC_COOKIE）")
    p.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"下载/反编译并发线程数 (默认 {DEFAULT_JOBS})")
    p.add_argument("--assets-dir", default="", help=f"Assets 输出目录 (默认 {ASSETS_DIR})")
    p.add_argument("--master", default="", help=f"MasterData 输出目录 (默认 {MASTER_DIR})")
    p.add_argument("--obb", default="", help=f"本地 split_obbassets.apk 路径 (默认 {DEFAULT_OBB_APK})")


def _add_assets_args(p: argparse.ArgumentParser) -> None:
    _add_shared_args(p)
    p.add_argument("--fresh", action="store_true", help="忽略本地 .manifest.json，强制重新校验与覆盖解包")
    p.add_argument("--no-remote", action="store_true", help="仅解包本地 OBB，不联网同步 ChunkPuffer / PatchPuffer")
    p.add_argument("--patch-only", action="store_true", help="仅同步 OBB 与 PatchPuffer 最新热更包，跳过 14GiB ChunkPuffer")
    p.add_argument("--skip-obb", action="store_true", help="跳过本地 OBB 解包")
    p.add_argument("--skip-optional", action="store_true", help="跳过 optional 分包（如 pakchunk401optional）")
    p.add_argument("--chunks", default="", help="只下载指定名子串匹配的 Chunk 包（逗号分隔，如 pakchunk1,pakchunk6）")
    p.add_argument("--langs", default="", help="过滤语音分包（逗号分隔，如 en,ja,ko；留空全下）")
    p.add_argument("--keep-paks", action="store_true", help="保留下载原始 .pak 文件在 Assets/.paks_cache 中")


def _add_masterdata_args(p: argparse.ArgumentParser) -> None:
    _add_shared_args(p)
    p.add_argument("--lang", default=DEFAULT_LANG, help=f"主本地化替换语言 zh-CN/zh-Hant/en/ja/ko-KR (默认 {DEFAULT_LANG})")
    p.add_argument("--keep-loc-obj", action="store_true", help="FLocText/FText 保留 {{ns,key,text}} 对象而非纯文本")
    p.add_argument("--no-download", action="store_true", help="仅使用本地 Assets/ 与 OBB，不联网拉取云端 Patch/Config")
    p.add_argument("--fresh", action="store_true", help="忽略本地版本指纹，强制重新提取与反编译全部 MasterData")


def build_parser() -> argparse.ArgumentParser:
    ap = argparse.ArgumentParser(
        prog="KaleidoRider.py",
        description=f"《{GAME_TITLE}》热更资产还原与 MasterData 数据表导出工具",
    )
    sub = ap.add_subparsers(dest="command", title="子命令")

    p_status = sub.add_parser("status", aliases=("check",), help="自动获取云端最新版本号并与本地 Assets/MasterData 对比")
    _add_shared_args(p_status)
    p_status.add_argument("--quick", action="store_true", help="跳过解析远端 NIFS 文件列表，仅获取版本与总大小")
    p_status.set_defaults(func=cmd_status)

    p_assets = sub.add_parser("assets", help="自动获取最新版本并增量同步解包全资产到 Assets/")
    _add_assets_args(p_assets)
    p_assets.set_defaults(func=run_assets)

    p_md = sub.add_parser("masterdata", help="检测数据表版本变更并增量提取还原 MasterData/")
    _add_masterdata_args(p_md)
    p_md.set_defaults(func=run_masterdata)

    p_all = sub.add_parser("all", aliases=("update",), help="自动检测最新版本并依次增量更新 Assets/ 与 MasterData/")
    _add_assets_args(p_all)
    p_all.add_argument("--lang", default=DEFAULT_LANG, help=f"主本地化替换语言 (默认 {DEFAULT_LANG})")
    p_all.add_argument("--keep-loc-obj", action="store_true", help="FLocText/FText 保留 {{ns,key,text}} 对象")
    p_all.add_argument("--no-download", action="store_true", help=argparse.SUPPRESS)
    p_all.set_defaults(func=cmd_all)

    return ap


def main(argv: Optional[List[str]] = None) -> int:
    ap = build_parser()
    args = ap.parse_args(argv)
    if not getattr(args, "command", None):
        ap.print_help()
        return 0
    return int(args.func(args))


if __name__ == "__main__":
    sys.exit(main())
