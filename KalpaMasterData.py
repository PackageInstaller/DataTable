#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》ConfigData 提取、Protobuf 反序列化与 MasterData JSON 导出模块。"""
from __future__ import annotations

import json
import os
import re
import struct
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import UnityPy
from rich.progress import BarColumn, Progress, TextColumn

from KalpaCommon import (
    DEFAULT_RETRIES,
    MASTER_STATE_FILE,
    TABLES_SUBDIR,
    TARGET_BUNDLE_NAME,
    assets_platform_dir,
    console,
    load_json_file,
    mode_root,
    save_json_file,
)
from KalpaDecrypt import (
    decrypt_asset_file_inplace,
    is_unity_bundle_file,
    is_unityfs_encrypted,
)
from KalpaDownload import (
    asset_entry_hash,
    asset_state_path,
    load_asset_states,
    save_asset_states,
    sync_bundles,
)
from KalpaSchema import (
    load_merged_pool_and_index,
    resolve_message_candidates,
)


def _str_to_script_bytes(s: str) -> bytes:
    return s.encode("utf-8", errors="surrogateescape") if s else b""


def get_textasset_bytes(obj, data) -> bytes:
    try:
        tt = obj.read_typetree()
        if isinstance(tt, dict):
            for key in ("m_Script", "script", "Script", "m_ScriptData"):
                v = tt.get(key)
                if isinstance(v, memoryview):
                    b = v.tobytes()
                    if b:
                        return b
                if isinstance(v, (bytes, bytearray)) and v:
                    return bytes(v)
                if isinstance(v, str) and v:
                    return _str_to_script_bytes(v)
    except Exception:
        pass

    for attr in ("script", "m_Script", "m_ScriptData", "bytes", "raw_data"):
        v = getattr(data, attr, None)
        if isinstance(v, memoryview):
            b = v.tobytes()
            if b:
                return b
        if isinstance(v, (bytes, bytearray)) and v:
            return bytes(v)
        if isinstance(v, str) and v:
            return _str_to_script_bytes(v)
    return b""


def _safe_name(name: str) -> str:
    return re.sub(r'[<>:"/\\\\|?*]+', "_", name).strip() or "unnamed"


def extract_bundle_manifest_from_bytes(bundle_data: bytes) -> Dict[str, Any]:
    env = UnityPy.load(bundle_data)
    for obj in env.objects:
        if obj.type.name not in ("MonoBehaviour", "AssetBundleManifest", "TextAsset"):
            continue
        try:
            tt = obj.read_typetree()
        except Exception:
            continue
        if not isinstance(tt, dict):
            continue
        for key in ("m_bundleList", "bundleList"):
            if isinstance(tt.get(key), list):
                manifest_name = tt.get("m_Name") or "BundleDataStandaloneWindows64"
                console.print(
                    f"[bold green]✔ 成功解析出目标清单 (Name: {manifest_name})[/]"
                )
                return tt
    raise RuntimeError("未找到可用的 BundleDataStandaloneWindows64 清单对象")


def collect_configdata_assets_from_bytes(bundle_data: bytes) -> Dict[str, bytes]:
    env = UnityPy.load(bundle_data)
    files: Dict[str, bytes] = {}
    total_entries = 0
    text_asset_count = 0

    with Progress(
        TextColumn("Extracting"),
        BarColumn(),
        TextColumn("{task.completed}/{task.total} Files"),
        console=console,
    ) as progress:
        task = progress.add_task("extract", total=len(env.container))
        for path, obj in env.container.items():
            total_entries += 1
            progress.advance(task)
            try:
                if obj.type.name != "TextAsset":
                    continue
                norm = path.replace("\\", "/").lower()
                if "/configdata00/" not in norm:
                    continue
                data = obj.read()
                blob = get_textasset_bytes(obj, data)
                base_name = _safe_name(
                    os.path.basename(path) or getattr(data, "name", "unnamed")
                )
                if not os.path.splitext(base_name)[1]:
                    base_name += ".bytes"
                files[base_name] = blob
                text_asset_count += 1
            except Exception:
                continue
    return files



def parse_configdata_messages(
    raw: bytes, make_message, full_type: str
) -> Optional[List[Any]]:
    if not raw:
        return None
    if len(raw) == 4 and raw == b"\x00\x00\x00\x00":
        return []

    def _one(blob: bytes) -> Any:
        msg = make_message(full_type)
        msg.ParseFromString(blob)
        return msg

    if len(raw) >= 8:
        count, first_len = struct.unpack(">II", raw[:8])
        if count > 0 and first_len > 0:
            pos = 8
            msgs: List[Any] = []
            msg_len = first_len
            ok = True
            for i in range(count):
                if msg_len <= 0 or pos + msg_len > len(raw):
                    ok = False
                    break
                try:
                    msgs.append(_one(raw[pos : pos + msg_len]))
                except Exception:
                    ok = False
                    break
                pos += msg_len
                if i < count - 1:
                    if pos == len(raw) and msgs:
                        return msgs
                    if pos + 4 > len(raw):
                        ok = False
                        break
                    msg_len = struct.unpack(">I", raw[pos : pos + 4])[0]
                    pos += 4
            if ok and pos == len(raw) and msgs:
                return msgs

    if len(raw) > 8:
        c1, _ = struct.unpack(">II", raw[:8])
        if c1 == 1:
            try:
                return [_one(raw[8:])]
            except Exception:
                pass

    if len(raw) >= 12:
        _c, zero, body_len = struct.unpack(">III", raw[:12])
        if zero == 0 and body_len > 0 and 12 + body_len == len(raw):
            try:
                return [_one(raw[12:])]
            except Exception:
                pass

    if len(raw) >= 12:
        count, zero, first_len = struct.unpack(">III", raw[:12])
        if count > 0 and zero == 0 and first_len > 0:
            pos = 12
            msgs = []
            msg_len = first_len
            ok = True
            for i in range(count):
                if msg_len <= 0 or pos + msg_len > len(raw):
                    ok = False
                    break
                try:
                    msgs.append(_one(raw[pos : pos + msg_len]))
                except Exception:
                    ok = False
                    break
                pos += msg_len
                if i < count - 1:
                    if pos == len(raw) and msgs:
                        return msgs
                    if pos + 4 > len(raw):
                        ok = False
                        break
                    msg_len = struct.unpack(">I", raw[pos : pos + 4])[0]
                    pos += 4
            if ok and pos == len(raw) and msgs:
                return msgs

    if len(raw) >= 12:
        _c, second = struct.unpack(">II", raw[:8])
        if second == 0:
            pos = 12
            short_msgs: List[Any] = []
            while pos + 2 <= len(raw):
                if pos + 4 <= len(raw) and raw[pos : pos + 4] == b"\x00\x00\x00\x02":
                    pos += 4
                if pos + 2 <= len(raw) and raw[pos] == 0x10:
                    try:
                        short_msgs.append(_one(raw[pos : pos + 2]))
                    except Exception:
                        short_msgs.clear()
                        break
                    pos += 2
                else:
                    break
            if short_msgs:
                return short_msgs

    try:
        return [_one(raw)]
    except Exception:
        return None


def export_json_from_memory(
    files: Dict[str, bytes],
    master_root: str,
    refresh_schema: bool = False,
) -> Tuple[int, int]:
    from google.protobuf.json_format import MessageToDict

    ok, fail, empty_tables = 0, 0, 0
    stat_no_schema = 0
    stat_parse = 0
    stat_empty_raw = 0
    stat_dict = 0
    failure_details: List[Dict[str, str]] = []
    master_root = os.path.abspath(master_root)
    tables_dir = os.path.join(master_root, TABLES_SUBDIR)
    os.makedirs(tables_dir, exist_ok=True)

    def record_failure(file_name: str, reason: str, detail: str = ""):
        item = {"file": file_name, "reason": reason}
        if detail:
            item["detail"] = detail
        failure_details.append(item)

    all_files = sorted(
        name
        for name in files
        if os.path.splitext(name)[1].lower() in (".bytes", ".bin")
    )
    _, make_message, merged_index = load_merged_pool_and_index(
        refresh=refresh_schema,
        master_root=Path(master_root),
    )
    console.print(
        f"仅处理 configdata00 目录中的 {len(all_files)} 个数据文件，并平铺导出到 {tables_dir}"
    )

    for base_name in all_files:
        stem, _ = os.path.splitext(base_name)
        resolved_schema, candidates = resolve_message_candidates(stem, merged_index)
        if not candidates:
            stat_no_schema += 1
            fail += 1
            record_failure(base_name, "无可用消息类型匹配")
            continue

        raw = files[base_name]
        if len(raw) == 0:
            stat_empty_raw += 1
            fail += 1
            record_failure(base_name, "空文件")
            continue

        msgs = None
        for full_type in candidates:
            try:
                msgs = parse_configdata_messages(raw, make_message, full_type)
                if msgs is not None:
                    break
            except Exception:
                msgs = None
        if msgs is None:
            stat_parse += 1
            fail += 1
            record_failure(
                base_name, "二进制与 proto 解析不匹配", ", ".join(candidates[:5])
            )
            continue

        try:
            if len(msgs) == 0:
                d = []
                empty_tables += 1
            elif len(msgs) == 1:
                d = MessageToDict(msgs[0], preserving_proto_field_name=True)
            else:
                d = [MessageToDict(m, preserving_proto_field_name=True) for m in msgs]
        except Exception:
            stat_dict += 1
            fail += 1
            record_failure(base_name, "转 JSON 异常")
            continue

        out_name = stem if re.search(r"_\d+$", stem) else (resolved_schema or stem)
        with open(
            os.path.join(tables_dir, f"{out_name}.json"), "w", encoding="utf-8"
        ) as jf:
            json.dump(d, jf, ensure_ascii=False, indent=2)
        ok += 1

    if empty_tables:
        console.print(
            f"[gray]其中空表（仅写入 []）{empty_tables} 个，多为 4 字节全 0 占位。[/]"
        )
    console.print(
        "[dim]失败原因统计："
        f"无可用消息类型匹配：{stat_no_schema}；"
        f"二进制与 proto 解析不匹配：{stat_parse}；"
        f"空文件：{stat_empty_raw}；"
        f"转 JSON 异常：{stat_dict}。[/]"
    )
    return ok, fail



def ensure_datatable(
    out_root: Optional[str],
    args,
    manifest: Optional[Tuple[str, List[Dict[str, Any]]]] = None,
) -> Tuple[Path, Dict[str, Any]]:
    """确保数据表 configdata_abs.b 存在且是最新版本（只下载这一个包）。"""
    dest = assets_platform_dir(out_root) / TARGET_BUNDLE_NAME
    report = sync_bundles(
        out_root, "数据表", lambda n: n == TARGET_BUNDLE_NAME, args, manifest=manifest
    )
    if report["failed"]:
        raise RuntimeError(f"{TARGET_BUNDLE_NAME} 下载失败（见上方日志）")
    if not dest.is_file():
        raise FileNotFoundError(f"缺少数据表: {dest}")
    return dest, report



def datatable_is_exported(master_root: Path, remote_hash: str) -> bool:
    """MasterData/Tables 目录里的 JSON 是否已经对应远端当前版本。"""
    state = load_json_file(master_root / MASTER_STATE_FILE)
    tables_dir = master_root / TABLES_SUBDIR
    json_count = sum(1 for _ in tables_dir.glob("*.json")) if tables_dir.is_dir() else 0
    return bool(
        json_count > 50
        and remote_hash
        and str(state.get("hash") or "").upper() == remote_hash
    )


def export_datatable(
    assets_dir: Path,
    master_root: Path,
    refresh_schema: bool = False,
) -> Tuple[int, int]:
    """把 configdata_abs.b 里的原始表导出成 MasterData/Tables/*.json。"""
    dest = Path(assets_dir) / TARGET_BUNDLE_NAME
    if is_unity_bundle_file(dest) and is_unityfs_encrypted(dest):
        console.print("[cyan]数据表仍是 UnityCN 加密包，先原地解密[/cyan]")
        if not decrypt_asset_file_inplace(dest, force=True):
            console.print("[yellow]⚠ 数据表解密失败，尝试直接解析[/yellow]")
    config_files = collect_configdata_assets_from_bytes(dest.read_bytes())
    good, bad = export_json_from_memory(
        config_files,
        str(master_root),
        refresh_schema=refresh_schema,
    )
    console.print(f"[bold green]JSON 导出完成：成功 {good}，跳过/失败 {bad}[/]")
    console.print(f"[gray]MasterData/Tables 目录: {master_root / TABLES_SUBDIR}[/]")
    return good, bad


def sync_master_state(assets_dir: Path, master_root: Path, entry: Dict[str, Any]) -> None:
    """记录数据表状态：MasterData 侧的导出状态 + Assets 侧的资产状态。"""
    record = {
        "name": TARGET_BUNDLE_NAME,
        "version": entry.get("version"),
        "hash": asset_entry_hash(entry),
        "size": int(entry.get("size") or 0),
        "decrypted": True,
    }
    save_json_file(master_root / MASTER_STATE_FILE, record)
    # 同步资产模式的状态，避免下次资产模式把解密后的数据表当成“大小不符”重下
    assets_dir = Path(assets_dir)
    state_path = asset_state_path(assets_dir)
    states = load_asset_states(state_path)
    states[TARGET_BUNDLE_NAME] = record
    save_asset_states(state_path, states)


