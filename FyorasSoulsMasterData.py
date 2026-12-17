#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《芙娅之魂》（FyorasSouls）配置表、技能脚本、多语言字典与地图 JSON 下载解析模块。"""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import struct
import time
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple
from urllib.parse import urljoin

from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
)

from CocosAssetRestore import build_url_to_uuid_map, parse_cc_config
from FyorasSoulsCommon import (
    ASSETS_DIR,
    DEFAULT_JOBS,
    DEFAULT_OS,
    DEFAULT_PLATFORM,
    MASTER_DIR,
    MASTER_STATE_PATH,
    REMOTE_CONFIG_BIN_URL,
    REMOTE_CONFIG_MSG_URL,
    RESPACK_MANIFEST_URL,
    clean_stale_json_files,
    console,
    fetch_group_project_manifest,
    fetch_platform_config,
    fmt_dur,
    http_get_bytes,
    http_get_json,
    load_json_safe,
    raw_inflate,
    safe_rel_path,
    save_json_atomic,
    unwrap_cc_asset,
    write_json_atomic,
)


def read_u16(buf: bytes, off: int) -> int:
    return struct.unpack_from("<H", buf, off)[0]


def read_u32(buf: bytes, off: int) -> int:
    return struct.unpack_from("<I", buf, off)[0]


def read_utf(buf: bytes, off: int) -> Tuple[str, int]:
    n = read_u16(buf, off)
    return buf[off + 2 : off + 2 + n].decode("utf-8"), off + 2 + n


def read_num(buf: bytes, off: int, length: int, signed: bool = False) -> Tuple[int, int]:
    if length == 1:
        fmt = "<b" if signed else "<B"
    elif length == 2:
        fmt = "<h" if signed else "<H"
    elif length == 4:
        fmt = "<i" if signed else "<I"
    else:
        raise ValueError(f"unsupported int byte width: {length}")
    return struct.unpack_from(fmt, buf, off)[0], off + length


def parse_json_combo(dec: bytes) -> Dict[str, str]:
    """解析 JsonComboBinVer1 容器 (`u32 count` + `(utf8 name, utf8 json)` 对)。"""
    count = read_u32(dec, 0)
    off = 4
    out: Dict[str, str] = {}
    for _ in range(count):
        name, off = read_utf(dec, off)
        value, off = read_utf(dec, off)
        out[name] = value
    return out


def parse_cfg_entries(dec: bytes) -> List[Tuple[str, bytes]]:
    """解析 CfgBinVer2 容器 (`u32 count` + `(utf8 name, u32 size, blob)` 表列表)。"""
    count = read_u32(dec, 0)
    off = 4
    out: List[Tuple[str, bytes]] = []
    for _ in range(count):
        name, off = read_utf(dec, off)
        size = read_u32(dec, off)
        off += 4
        out.append((name, dec[off : off + size]))
        off += size
    return out


def parse_table(data: bytes, skip_cleanup_marker: bool = True) -> Dict[str, Any]:
    """严格对齐 CfgItemVer2.ts + ByteArrayYL.ts 解析单张业务配置表。

    - 长度头与列索引为无符号整数；行 ID 与数值单元为有符号整数 (int8/int16/int32)。
    - CfgItemVer2 约定 `id == -1` 为清理/注释标记行（如 Excel 备注行），默认过滤。
    """
    pos = 0

    len_type = data[pos]
    pos += 1
    col_count, pos = read_num(data, pos, len_type, signed=False)

    id_len_type = data[pos]
    pos += 1
    row_count, pos = read_num(data, pos, id_len_type, signed=False)

    columns: List[str] = []
    for _ in range(col_count):
        name, pos = read_utf(data, pos)
        columns.append(name)

    rows: List[Dict[str, Any]] = []
    for _ in range(row_count):
        row_id, pos = read_num(data, pos, id_len_type, signed=True)
        field_count, pos = read_num(data, pos, len_type, signed=False)
        row: Dict[str, Any] = {}
        is_cleanup = row_id == -1
        for _ in range(field_count):
            key, pos = read_num(data, pos, len_type, signed=False)
            value_type = data[pos]
            pos += 1
            if value_type == 0:
                value, pos = read_utf(data, pos)
            elif value_type in (1, 2, 4):
                value, pos = read_num(data, pos, value_type, signed=True)
            else:
                raise ValueError(f"unknown value type {value_type}")
            col = columns[key] if key < len(columns) else str(key)
            row[col] = value
            if key == 0 and value == -1:
                is_cleanup = True
        if skip_cleanup_marker and is_cleanup:
            continue
        rows.append({"id": row_id, **row})
    return {"columns": columns, "rows": rows}


def detect_kind(dec: bytes) -> str:
    off = 4
    _, off = read_utf(dec, off)
    if off + 2 <= len(dec):
        n = read_u16(dec, off)
        if off + 2 + n <= len(dec):
            try:
                json.loads(dec[off + 2 : off + 2 + n].decode("utf-8"))
                return "json"
            except (ValueError, UnicodeDecodeError):
                pass
    return "cfg"


def parse_text_package(text: str) -> Dict[str, str]:
    """对齐 TextPackageParser.ts 解析 `res/language/...` 空行分隔键值文本包。"""
    lines = text.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    out: Dict[str, str] = {}
    i = 0
    n = len(lines)
    while i < n:
        while i < n and lines[i] == "":
            i += 1
        if i >= n:
            break
        key = lines[i]
        i += 1
        vals: List[str] = []
        while i < n and lines[i] != "":
            vals.append("" if lines[i].strip() == "" else lines[i])
            i += 1
        out[key] = "\n".join(vals)
    return out


def export_config_blob(
    raw_blob: bytes,
    out_dir: Path,
    skip_cleanup_marker: bool = True,
    clean_stale: bool = True,
) -> Tuple[int, int]:
    """解压并导出 `config.bin` 至 `<out_dir>/<table_name>.json`。"""
    dec = raw_inflate(raw_blob)
    entries = parse_cfg_entries(dec)
    parsed = 0
    expected: List[str] = []
    for name, blob in entries:
        rel = safe_rel_path(name) + ".json"
        expected.append(rel)
        tbl = parse_table(blob, skip_cleanup_marker=skip_cleanup_marker)
        write_json_atomic(out_dir / rel, tbl, indent=2)
        parsed += 1
    if clean_stale:
        clean_stale_json_files(out_dir, expected)
    return parsed, len(entries)


def export_cfg_skill_blob(
    raw_blob: bytes,
    out_dir: Path,
    clean_stale: bool = True,
) -> int:
    """解压并导出 `cfg_skill.bin` 至 `<out_dir>/<rel>.json`。"""
    dec = raw_inflate(raw_blob)
    entries = parse_json_combo(dec)
    expected: List[str] = []
    for name, text in entries.items():
        rel = safe_rel_path(name) + ".json"
        expected.append(rel)
        obj = json.loads(text)
        write_json_atomic(out_dir / rel, obj, indent=2)
    if clean_stale:
        clean_stale_json_files(out_dir, expected)
    return len(entries)


def process_local_bin(
    path: Path,
    out_root: Path,
    skip_cleanup_marker: bool = True,
) -> None:
    """离线解析单个本地 .bin 文件（保留旧版 FyorasSouls.py `<folder>` 兼容性）。"""
    base = path.stem
    dest = out_root / base
    dest.mkdir(parents=True, exist_ok=True)
    data = path.read_bytes()
    dec = raw_inflate(data)
    console.print(f"[cyan]{base}:[/cyan] {len(data):,} -> {len(dec):,} bytes (raw inflate)")
    kind = detect_kind(dec)
    if kind == "json":
        cnt = export_cfg_skill_blob(data, dest, clean_stale=False)
        console.print(f"  [green]json entries:[/green] {cnt}")
    else:
        parsed, total = export_config_blob(
            data,
            dest,
            skip_cleanup_marker=skip_cleanup_marker,
            clean_stale=False,
        )
        console.print(f"  [green]cfg tables:[/green] {parsed}/{total}")


def run_local_folders(
    folders: List[str],
    out_root: Path = MASTER_DIR,
    skip_cleanup_marker: bool = True,
) -> int:
    out_root.mkdir(parents=True, exist_ok=True)
    found = 0
    for folder_str in folders:
        folder = Path(folder_str)
        if not folder.exists():
            console.print(f"[yellow]! 跳过不存在的路径: {folder}[/yellow]")
            continue
        if folder.is_file() and folder.suffix.lower() == ".bin":
            process_local_bin(folder, out_root, skip_cleanup_marker=skip_cleanup_marker)
            found += 1
            continue
        for p in sorted(folder.rglob("*.bin")):
            if p.is_file():
                process_local_bin(p, out_root, skip_cleanup_marker=skip_cleanup_marker)
                found += 1
    if found == 0:
        console.print("[yellow]! 未在指定目录找到 .bin 文件[/yellow]")
    return 0


def _read_local_if_valid(
    path: Path,
    expected_size: int,
    assets_manifest_files: Optional[Dict[str, Any]] = None,
    remote_rel: str = "",
    expected_manifest_md5: str = "",
) -> Optional[bytes]:
    if not path.is_file():
        return None
    if expected_size > 0 and path.stat().st_size != expected_size:
        return None
    if assets_manifest_files is not None and remote_rel and expected_manifest_md5:
        rec = assets_manifest_files.get(remote_rel) or {}
        if rec.get("manifest_md5") != expected_manifest_md5:
            return None
    return path.read_bytes()


def _fetch_manifest_asset(
    hot_url: str,
    manifest_assets: Dict[str, Any],
    remote_rel: str,
    local_candidate: Optional[Path] = None,
    assets_manifest_files: Optional[Dict[str, Any]] = None,
) -> Tuple[bytes, str]:
    meta = manifest_assets.get(remote_rel) or {}
    expected_md5 = str(meta.get("md5") or "")
    expected_size = int(meta.get("size") or 0)
    if local_candidate is not None:
        cached = _read_local_if_valid(
            local_candidate,
            expected_size=expected_size,
            assets_manifest_files=assets_manifest_files,
            remote_rel=remote_rel,
            expected_manifest_md5=expected_md5,
        )
        if cached is not None:
            return cached, expected_md5
    raw = http_get_bytes(urljoin(hot_url, remote_rel))
    if expected_size > 0 and len(raw) != expected_size:
        raise RuntimeError(f"大小校验失败 {remote_rel}: expected={expected_size} actual={len(raw)}")
    return raw, expected_md5


def sync_masterdata(
    os_name: str = DEFAULT_OS,
    platform: str = DEFAULT_PLATFORM,
    master_dir: Path = MASTER_DIR,
    assets_dir: Path = ASSETS_DIR,
    jobs: int = DEFAULT_JOBS,
    force: bool = False,
    with_maps: bool = True,
    with_remote_config: bool = False,
    skip_cleanup_marker: bool = True,
    no_download: bool = False,
) -> Dict[str, Any]:
    """从 CDN（或本地 Assets/）精准拉取数据表、语言包、清单与地图配置并反序列化到 MasterData/。"""
    t0 = time.monotonic()
    master_dir = Path(master_dir)
    assets_dir = Path(assets_dir)
    master_dir.mkdir(parents=True, exist_ok=True)
    state_path = master_dir / ".masterdata_state.json"
    state = load_json_safe(
        state_path,
        {"build_in_version": "", "skip_cleanup_marker": skip_cleanup_marker, "items": {}, "mapJsons": {}},
    )
    items_state: Dict[str, str] = state.setdefault("items", {})
    maps_state: Dict[str, str] = state.setdefault("mapJsons", {})
    cleanup_flag_changed = state.get("skip_cleanup_marker", True) != skip_cleanup_marker

    if no_download:
        # 仅离线解析本地 Assets/ 已有文件（config / cfg_skill / language / manifests / mapJsons）
        console.print("[bold cyan]=== 《芙娅之魂》MasterData 本地离线解析模式 ===[/bold cyan]")
        cfg_bin = assets_dir / "slm2res" / "res" / "config" / "config.bin"
        skill_bin = assets_dir / "slm2res" / "res" / "config" / "cfg_skill.bin"
        res_summary: Dict[str, Any] = {}
        if cfg_bin.is_file():
            parsed, total = export_config_blob(
                cfg_bin.read_bytes(), master_dir / "config", skip_cleanup_marker=skip_cleanup_marker
            )
            console.print(f"[green]✓ config:[/green] {parsed}/{total} 张表 -> {master_dir / 'config'}")
            res_summary["config"] = parsed
        if skill_bin.is_file():
            cnt = export_cfg_skill_blob(skill_bin.read_bytes(), master_dir / "cfg_skill")
            console.print(f"[green]✓ cfg_skill:[/green] {cnt:,} 个脚本 -> {master_dir / 'cfg_skill'}")
            res_summary["cfg_skill"] = cnt
        for fname, out_sub, mode in [
            ("res/language/config/zh-CN/config.json", "language/config_zh-CN.json", "text_pkg"),
            ("res/language/config/en-US/config.json", "language/config_en-US.json", "text_pkg"),
            ("res/language/fui/zh-CN/fui.json", "language/fui_zh-CN.json", "text_pkg"),
            ("res/language/fui/en-US/fui.json", "language/fui_en-US.json", "text_pkg"),
            ("res/language/fui/bindings.json", "language/fui_bindings.json", "json_asset"),
        ]:
            fp = assets_dir / "slm2res" / fname
            if fp.is_file():
                _, payload = unwrap_cc_asset(fp.read_bytes())
                obj = parse_text_package(str(payload)) if mode == "text_pkg" else payload
                write_json_atomic(master_dir / out_sub, obj, indent=2)
                console.print(f"[green]✓ {out_sub}[/green]")
        for src_p, out_sub, mode in [
            (assets_dir / "slm2res" / "res" / "config" / "spineResManifest.json", "manifests/spineResManifest.json", "json"),
            (assets_dir / "slm2res" / "res" / "config" / "mapResManifest.json", "manifests/mapResManifest.json", "json"),
            (assets_dir / "resources" / "spineFiles.json", "manifests/spineFiles.json", "lines"),
            (assets_dir / "login" / "res" / "ver_now.json", "manifests/ver_now.json", "json"),
        ]:
            if src_p.is_file():
                _, payload = unwrap_cc_asset(src_p.read_bytes())
                if mode == "lines":
                    payload = [ln.strip() for ln in str(payload).replace("\r\n", "\n").split("\n") if ln.strip()]
                write_json_atomic(master_dir / out_sub, payload, indent=2)
                console.print(f"[green]✓ {out_sub}[/green]")
        if with_maps:
            local_maps_dir = assets_dir / "slm2res" / "res" / "mapJsons"
            if local_maps_dir.is_dir():
                map_cnt = 0
                expected_maps: List[str] = []
                for mp in sorted(local_maps_dir.rglob("*.json")):
                    rel_m = mp.relative_to(local_maps_dir).as_posix()
                    expected_maps.append(rel_m)
                    _, payload = unwrap_cc_asset(mp.read_bytes())
                    write_json_atomic(master_dir / "mapJsons" / rel_m, payload, indent=2)
                    map_cnt += 1
                clean_stale_json_files(master_dir / "mapJsons", expected_maps)
                res_summary["mapJsons"] = map_cnt
                console.print(f"[green]✓ mapJsons:[/green] {map_cnt:,} 个文件 -> {master_dir / 'mapJsons'}")
        return res_summary

    console.print(f"[bold cyan]=== 《芙娅之魂》MasterData 数据表拉取与解析 ({os_name}/{platform}) ===[/bold cyan]")
    plat_cfg = fetch_platform_config(os_name, platform)
    hot_url = plat_cfg["hot_url"]
    server_list_url = plat_cfg.get("serverList_url") or ""

    bi_proj = fetch_group_project_manifest(hot_url, "build-in")
    bi_assets = bi_proj.get("assets") or {}
    console.print(f"[green]✓ build-in 清单:[/green] version={bi_proj.get('version')}")

    assets_mani = load_json_safe(assets_dir / ".manifest.json", {})
    assets_mani_files: Dict[str, Any] = assets_mani.get("files") or {}

    # 拉取 slm2res / resources / login 的 cc.config.json，精确定位所有数据资源 UUID
    bundle_urls: Dict[str, Dict[str, Dict[str, str]]] = {}
    for b in ("slm2res", "resources", "login"):
        cfg_rel = f"assets/{b}/cc.config.json"
        if cfg_rel in bi_assets:
            raw_cfg, _ = _fetch_manifest_asset(
                hot_url, bi_assets, cfg_rel, assets_dir / b / "cc.config.json", assets_mani_files
            )
            cc_cfg = parse_cc_config(json.loads(raw_cfg.decode("utf-8")))
            bundle_urls[b] = build_url_to_uuid_map(cc_cfg)

    slm2res_urls = bundle_urls.get("slm2res") or {}
    resources_urls = bundle_urls.get("resources") or {}
    login_urls = bundle_urls.get("login") or {}

    def _manifest_key_for(bundle: str, url_map: Dict[str, Dict[str, str]], url_key: str, kind: str, ext: str) -> Optional[str]:
        entry = url_map.get(url_key)
        if not entry:
            return None
        u = entry["uuid"]
        return f"assets/{bundle}/{kind}/{u[:2]}/{u}{ext}"

    # 1. config (res/config/config -> MasterData/config/*.json)
    cfg_count = 0
    cfg_key = _manifest_key_for("slm2res", slm2res_urls, "res/config/config", "native", ".bin")
    if cfg_key and cfg_key in bi_assets:
        cfg_md5 = str(bi_assets[cfg_key].get("md5") or "")
        cfg_out = master_dir / "config"
        if not force and not cleanup_flag_changed and items_state.get("config") == cfg_md5 and cfg_out.is_dir():
            cfg_count = sum(1 for _ in cfg_out.glob("*.json"))
            console.print(f"[green]✓ config 已是最新 ({cfg_count} 张表)，跳过[/green]")
        else:
            raw, actual_md5 = _fetch_manifest_asset(
                hot_url,
                bi_assets,
                cfg_key,
                assets_dir / "slm2res" / "res" / "config" / "config.bin",
                assets_mani_files,
            )
            parsed, total = export_config_blob(raw, cfg_out, skip_cleanup_marker=skip_cleanup_marker)
            items_state["config"] = actual_md5
            cfg_count = parsed
            console.print(f"[green]✓ config 解析完成:[/green] {parsed}/{total} 张表 -> {cfg_out}")

    # 2. cfg_skill (res/config/cfg_skill -> MasterData/cfg_skill/**/*.json)
    skill_count = 0
    skill_key = _manifest_key_for("slm2res", slm2res_urls, "res/config/cfg_skill", "native", ".bin")
    if skill_key and skill_key in bi_assets:
        skill_md5 = str(bi_assets[skill_key].get("md5") or "")
        skill_out = master_dir / "cfg_skill"
        if not force and items_state.get("cfg_skill") == skill_md5 and skill_out.is_dir():
            skill_count = sum(1 for _ in skill_out.rglob("*.json"))
            console.print(f"[green]✓ cfg_skill 已是最新 ({skill_count:,} 个脚本)，跳过[/green]")
        else:
            raw, actual_md5 = _fetch_manifest_asset(
                hot_url,
                bi_assets,
                skill_key,
                assets_dir / "slm2res" / "res" / "config" / "cfg_skill.bin",
                assets_mani_files,
            )
            skill_count = export_cfg_skill_blob(raw, skill_out)
            items_state["cfg_skill"] = actual_md5
            console.print(f"[green]✓ cfg_skill 解析完成:[/green] {skill_count:,} 个脚本 -> {skill_out}")

    # 3. 多语言包 (TextPackageParser + JsonAsset)
    lang_dir = master_dir / "language"
    lang_specs = [
        ("lang_config_zh_CN", "res/language/config/zh-CN/config", "config_zh-CN.json", "text_pkg"),
        ("lang_config_en_US", "res/language/config/en-US/config", "config_en-US.json", "text_pkg"),
        ("lang_fui_zh_CN", "res/language/fui/zh-CN/fui", "fui_zh-CN.json", "text_pkg"),
        ("lang_fui_en_US", "res/language/fui/en-US/fui", "fui_en-US.json", "text_pkg"),
        ("lang_fui_bindings", "res/language/fui/bindings", "fui_bindings.json", "json_asset"),
    ]
    lang_count = 0
    for item_id, logical_url, out_name, mode in lang_specs:
        mkey = _manifest_key_for("slm2res", slm2res_urls, logical_url, "import", ".json")
        if not mkey or mkey not in bi_assets:
            continue
        md5_val = str(bi_assets[mkey].get("md5") or "")
        out_path = lang_dir / out_name
        if not force and items_state.get(item_id) == md5_val and out_path.is_file():
            lang_count += 1
            continue
        raw, actual_md5 = _fetch_manifest_asset(
            hot_url, bi_assets, mkey, assets_dir / "slm2res" / f"{logical_url}.json", assets_mani_files
        )
        _, payload = unwrap_cc_asset(raw)
        obj = parse_text_package(str(payload)) if mode == "text_pkg" else payload
        write_json_atomic(out_path, obj, indent=2)
        items_state[item_id] = actual_md5
        lang_count += 1
        console.print(
            f"[green]✓ 语言包 {out_name}:[/green] "
            f"{len(obj):,} 条" if isinstance(obj, dict) else f"[green]✓ {out_name}[/green]"
        )

    # 4. 清单与索引 (spineResManifest, mapResManifest, spineFiles, ver_now, respack_manifest, server_list)
    man_dir = master_dir / "manifests"
    manifest_specs = [
        ("spineResManifest", "slm2res", slm2res_urls, "res/config/spineResManifest", "spineResManifest.json", "json"),
        ("mapResManifest", "slm2res", slm2res_urls, "res/config/mapResManifest", "mapResManifest.json", "json"),
        ("spineFiles", "resources", resources_urls, "spineFiles", "spineFiles.json", "lines"),
        ("ver_now", "login", login_urls, "res/ver_now", "ver_now.json", "json"),
    ]
    for item_id, bname, umap, logical_url, out_name, mode in manifest_specs:
        mkey = _manifest_key_for(bname, umap, logical_url, "import", ".json")
        if not mkey or mkey not in bi_assets:
            continue
        md5_val = str(bi_assets[mkey].get("md5") or "")
        out_path = man_dir / out_name
        if not force and items_state.get(item_id) == md5_val and out_path.is_file():
            continue
        raw, actual_md5 = _fetch_manifest_asset(
            hot_url, bi_assets, mkey, assets_dir / bname / f"{logical_url}.json", assets_mani_files
        )
        _, payload = unwrap_cc_asset(raw)
        if mode == "lines":
            lines = [ln.strip() for ln in str(payload).replace("\r\n", "\n").split("\n") if ln.strip()]
            write_json_atomic(out_path, lines, indent=2)
        else:
            write_json_atomic(out_path, payload, indent=2)
        items_state[item_id] = actual_md5
        console.print(f"[green]✓ 清单 {out_name}[/green]")

    # 远端直出 JSON 清单（respack_manifest / server_list / config_msg）
    for out_name, url in [
        ("respack_manifest.json", RESPACK_MANIFEST_URL),
        ("config_msg.json", REMOTE_CONFIG_MSG_URL),
        ("server_list.json", server_list_url),
    ]:
        if not url:
            continue
        try:
            obj = http_get_json(url)
            write_json_atomic(man_dir / out_name, obj, indent=2)
        except Exception as exc:
            console.print(f"[yellow]! 获取 {out_name} 失败: {exc}[/yellow]")

    # 5. res/mapJsons/* (762 张地图配置与寻路网格 JSON，增量按 MD5 更新)
    map_total = 0
    map_updated = 0
    if with_maps:
        map_dir = master_dir / "mapJsons"
        map_entries = []
        expected_map_rels = []
        for url_key, info in sorted(slm2res_urls.items()):
            if not url_key.startswith("res/mapJsons/"):
                continue
            rel_name = safe_rel_path(url_key[len("res/mapJsons/") :]) + ".json"
            u = info["uuid"]
            mkey = f"assets/slm2res/import/{u[:2]}/{u}.json"
            if mkey not in bi_assets:
                continue
            expected_map_rels.append(rel_name)
            map_total += 1
            remote_md5 = str(bi_assets[mkey].get("md5") or "")
            out_path = map_dir / rel_name
            if not force and maps_state.get(rel_name) == remote_md5 and out_path.is_file():
                continue
            local_cand = assets_dir / "slm2res" / f"{url_key}.json"
            map_entries.append((rel_name, mkey, remote_md5, out_path, local_cand))

        if not map_entries:
            console.print(f"[green]✓ mapJsons 已是最新 ({map_total} 个文件)，跳过[/green]")
        else:
            console.print(f"[cyan][*] 更新 mapJsons:[/cyan] {len(map_entries)}/{map_total} 个文件...")
            with Progress(
                SpinnerColumn(),
                TextColumn("[progress.description]{task.description}"),
                BarColumn(),
                MofNCompleteColumn(),
                TimeElapsedColumn(),
                console=console,
            ) as progress:
                task_m = progress.add_task("拉取并解包 mapJsons", total=len(map_entries))

                def _proc_map(item: Tuple[str, str, str, Path, Path]) -> Tuple[str, str]:
                    rel_n, mkey_n, _rmd5, out_p, lc = item
                    raw_b, act_md5 = _fetch_manifest_asset(hot_url, bi_assets, mkey_n, lc, assets_mani_files)
                    _, payload = unwrap_cc_asset(raw_b)
                    write_json_atomic(out_p, payload, indent=2)
                    return rel_n, act_md5

                with ThreadPoolExecutor(max_workers=jobs) as ex:
                    futs = [ex.submit(_proc_map, it) for it in map_entries]
                    for fut in as_completed(futs):
                        rel_n, act_md5 = fut.result()
                        maps_state[rel_n] = act_md5
                        map_updated += 1
                        progress.advance(task_m, 1)
        clean_stale_json_files(map_dir, expected_map_rels)
        expected_map_set = set(expected_map_rels)
        for k in list(maps_state.keys()):
            if k not in expected_map_set:
                maps_state.pop(k, None)

    # 6. 可选 legacy 远端 config/config.bin (appConfig.config_bin_remote=false)
    if with_remote_config:
        try:
            rem_raw = http_get_bytes(REMOTE_CONFIG_BIN_URL)
            p_rem, t_rem = export_config_blob(
                rem_raw, master_dir / "config_remote", skip_cleanup_marker=skip_cleanup_marker
            )
            console.print(f"[green]✓ config_remote (legacy):[/green] {p_rem}/{t_rem} 张表")
        except Exception as exc:
            console.print(f"[yellow]! 拉取 config_remote 失败: {exc}[/yellow]")

    state["build_in_version"] = str(bi_proj.get("version") or "")
    state["skip_cleanup_marker"] = skip_cleanup_marker
    save_json_atomic(state_path, state)

    elapsed = time.monotonic() - t0
    console.print(
        f"[bold green]✓ MasterData 同步完成[/bold green]: "
        f"config={cfg_count}  cfg_skill={skill_count:,}  language={lang_count}  "
        f"mapJsons={map_total} (本次更新 {map_updated})  耗时={fmt_dur(elapsed)}  输出={master_dir}"
    )
    return {
        "config": cfg_count,
        "cfg_skill": skill_count,
        "language": lang_count,
        "mapJsons": map_total,
        "mapJsons_updated": map_updated,
        "elapsed": elapsed,
    }


def add_masterdata_arguments(ap: argparse.ArgumentParser) -> None:
    ap.add_argument("--os", dest="os_name", default=DEFAULT_OS, help=f"平台系统 android/ios (默认 {DEFAULT_OS})")
    ap.add_argument("--platform", default=DEFAULT_PLATFORM, help=f"渠道名 (默认 {DEFAULT_PLATFORM})")
    ap.add_argument("--dir", nargs="+", dest="local_dirs", help="离线解析指定本地目录中的 .bin 文件")
    ap.add_argument("--no-download", action="store_true", help="仅解析本地 Assets/ 已有文件，不请求网络")
    ap.add_argument("--no-maps", action="store_true", help="跳过 762 个 mapJsons 地图配置拉取")
    ap.add_argument("--remote-config", action="store_true", help="额外拉取 legacy slm2pixels/config/config.bin")
    ap.add_argument(
        "--keep-cleanup-row",
        action="store_true",
        help="保留 CfgItemVer2 中 id == -1 的清理标记/备注行 (默认与游戏逻辑一致过滤)",
    )
    ap.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"并发线程数 (默认 {DEFAULT_JOBS})")
    ap.add_argument("--force", action="store_true", help="忽略本地状态强制重新拉取与覆盖导出")
    ap.add_argument("-o", "--output", default=str(MASTER_DIR), help=f"输出目录 (默认 {MASTER_DIR})")
    ap.add_argument("--assets-dir", default=str(ASSETS_DIR), help=f"本地资产缓存目录 (默认 {ASSETS_DIR})")


def run_masterdata(args: argparse.Namespace) -> int:
    out_dir = Path(getattr(args, "output", MASTER_DIR))
    skip_cleanup = not bool(getattr(args, "keep_cleanup_row", False))
    local_dirs = getattr(args, "local_dirs", None)
    if local_dirs:
        return run_local_folders(list(local_dirs), out_root=out_dir, skip_cleanup_marker=skip_cleanup)

    sync_masterdata(
        os_name=getattr(args, "os_name", DEFAULT_OS),
        platform=getattr(args, "platform", DEFAULT_PLATFORM),
        master_dir=out_dir,
        assets_dir=Path(getattr(args, "assets_dir", ASSETS_DIR)),
        jobs=max(1, int(getattr(args, "jobs", DEFAULT_JOBS))),
        force=bool(getattr(args, "force", False)),
        with_maps=not bool(getattr(args, "no_maps", False)),
        with_remote_config=bool(getattr(args, "remote_config", False)),
        skip_cleanup_marker=skip_cleanup,
        no_download=bool(getattr(args, "no_download", False)),
    )
    return 0
