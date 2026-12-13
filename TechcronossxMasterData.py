#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《テクロノス》（Techcronossx）MasterData 下载、解密与按表拆分导出模块。"""
from __future__ import annotations

import base64
import hashlib
import json
import os
import time
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import lz4.block
import msgpack
import requests
from Crypto.Cipher import AES
from Crypto.Util.Padding import unpad
from rich.progress import (
    BarColumn,
    DownloadColumn,
    Progress,
    TextColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)

from TechcronossxCommon import (
    DEFAULT_ENV,
    DEFAULT_RETRIES,
    HTTP_USER_AGENT,
    LEGACY_MONOLITHIC_MASTER,
    MASTER_AES_IV_B64,
    MASTER_STATE_FILE,
    console,
    get_env_config,
    load_json_file,
    master_dir,
    mode_root,
    safe_filename,
    save_json_file,
    version_file_path,
    xor_in_place,
)
from TechcronossxRpc import (
    MasterVersionInfo,
    fetch_app_version_json,
    fetch_master_version_info,
    load_version_file,
    save_version_file,
)

MSGPACK_LIMITS = {
    "max_map_len": 0xFFFFFFFF,
    "max_array_len": 0xFFFFFFFF,
    "max_str_len": 0xFFFFFFFF,
    "max_bin_len": 0xFFFFFFFF,
    "max_ext_len": 0xFFFFFFFF,
}


class MsgPackMap(list):
    """保留 MessagePack Map 顺序与任意类型键的中间容器。"""


def make_json_serializable(obj: Any) -> Any:
    if isinstance(obj, MsgPackMap):
        return {
            str(make_json_serializable(k)): make_json_serializable(v) for k, v in obj
        }
    if isinstance(obj, list):
        return [make_json_serializable(v) for v in obj]
    if isinstance(obj, dict):
        return {
            str(make_json_serializable(k)): make_json_serializable(v)
            for k, v in obj.items()
        }
    if isinstance(obj, msgpack.ExtType):
        if obj.code == 99:
            try:
                unpacker = msgpack.Unpacker(raw=False, strict_map_key=False)
                unpacker.feed(obj.data)
                uncompressed_size = next(unpacker)
                compressed_payload = obj.data[unpacker.tell() :]
                decompressed = lz4.block.decompress(
                    compressed_payload, uncompressed_size=uncompressed_size
                )
                inner_data = msgpack.unpackb(
                    decompressed,
                    raw=False,
                    strict_map_key=False,
                    object_pairs_hook=MsgPackMap,
                    **MSGPACK_LIMITS,
                )
                return make_json_serializable(inner_data)
            except Exception:
                pass
        return f"ExtType(code={obj.code}, len={len(obj.data)})"
    if isinstance(obj, msgpack.Timestamp):
        return obj.to_datetime().isoformat()
    if isinstance(obj, (bytes, bytearray)):
        try:
            return obj.decode("utf-8")
        except Exception:
            return obj.hex().upper()
    return obj


def decompress_if_needed(obj: Any) -> Any:
    """解压 MasterMemory 的 LZ4 块扩展类型（ExtType code=99）。"""
    if isinstance(obj, msgpack.ExtType) and obj.code == 99:
        unpacker = msgpack.Unpacker(raw=False, strict_map_key=False)
        unpacker.feed(obj.data)
        uncompressed_size = next(unpacker)
        compressed_payload = obj.data[unpacker.tell() :]
        decompressed = lz4.block.decompress(
            compressed_payload, uncompressed_size=uncompressed_size
        )
        return msgpack.unpackb(
            decompressed,
            raw=False,
            strict_map_key=False,
            object_pairs_hook=MsgPackMap,
            **MSGPACK_LIMITS,
        )
    return obj


def _ob_keys_digest(ob_keys: Dict[int, int]) -> str:
    payload = json.dumps(sorted(ob_keys.items()), separators=(",", ":")).encode("utf-8")
    return hashlib.md5(payload).hexdigest()


def download_all_ebin(
    version: str,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    env: str = DEFAULT_ENV,
) -> bytes:
    """从对应环境的 MASTER_CDN 下载加密数据表 all.ebin。"""
    master_cdn = get_env_config(env)["master_cdn"]
    url = f"{master_cdn}/{version}/all.ebin"
    proxies = {"http": proxy, "https": proxy} if proxy else None
    headers = {"User-Agent": HTTP_USER_AGENT}

    last_err: Optional[Exception] = None
    for attempt in range(1, max(1, retries) + 1):
        try:
            chunks: List[bytes] = []
            with requests.get(
                url,
                headers=headers,
                proxies=proxies,
                stream=True,
                timeout=(15, 120),
            ) as resp:
                resp.raise_for_status()
                total = int(resp.headers.get("Content-Length", "0") or 0)
                with Progress(
                    TextColumn("[cyan]下载数据表[/cyan] {task.description}"),
                    BarColumn(),
                    DownloadColumn(),
                    TransferSpeedColumn(),
                    TimeRemainingColumn(),
                    console=console,
                ) as progress:
                    task = progress.add_task(
                        f"{version}/all.ebin", total=total if total > 0 else None
                    )
                    for chunk in resp.iter_content(chunk_size=256 * 1024):
                        if not chunk:
                            continue
                        chunks.append(chunk)
                        progress.update(task, advance=len(chunk))
            blob = b"".join(chunks)
            if total and len(blob) != total:
                raise RuntimeError(f"下载不完整: {len(blob)} != {total}")
            return blob
        except Exception as exc:  # noqa: BLE001
            last_err = exc
            console.print(f"[yellow]⚠ 下载 all.ebin 失败 ({attempt}/{retries}): {exc}[/yellow]")
            time.sleep(1)

    raise RuntimeError(f"下载 {url} 失败: {last_err}")


def decrypt_and_parse_master(
    encrypted_blob: bytes,
    decrypt_key_b64: str,
    ob_keys: Dict[int, int],
    iv_b64: str = MASTER_AES_IV_B64,
) -> Tuple[Dict[str, Any], List[int], int]:
    """解密 all.ebin 并解包为 {table_name: data}，同时解密合并所有 obfuscated_* 混淆表。

    返回 (tables_dict, missing_schedule_ids, decrypted_ob_items)。
    """
    key = base64.b64decode(decrypt_key_b64)
    iv = base64.b64decode(iv_b64)

    cipher = AES.new(key, AES.MODE_CBC, iv)
    decrypted_data = unpad(cipher.decrypt(encrypted_blob), 16)

    unpacker = msgpack.Unpacker(
        raw=False,
        strict_map_key=False,
        object_pairs_hook=MsgPackMap,
        **MSGPACK_LIMITS,
    )
    unpacker.feed(decrypted_data)

    header_map = next(unpacker)
    header = {str(k): v for k, v in header_map}
    table_names = list(header.keys())

    final_data: Dict[str, Any] = {}
    missing_obkey_sids: set[int] = set()
    decrypted_ob_items = 0

    for table_name in table_names:
        raw_obj = decompress_if_needed(next(unpacker))
        if table_name.startswith("obfuscated_") and isinstance(raw_obj, list):
            target_name = table_name[len("obfuscated_") :]
            decoded_list: List[Any] = []
            for item_map in raw_obj:
                item = dict(item_map)
                ob_data = item.get("ObfuscatedData") or item.get(
                    "ObfuscatedData_k__BackingField"
                )
                sid = item.get("ScheduleId")
                if sid is None:
                    sid = item.get("ScheduleId_k__BackingField")
                nonce = item.get("Nonce")
                if nonce is None:
                    nonce = item.get("Nonce_k__BackingField")

                if ob_data and sid is not None and int(sid) in ob_keys:
                    dec_bytes = xor_in_place(ob_data, ob_keys[int(sid)], int(nonce))
                    unpacked_inner = msgpack.unpackb(
                        dec_bytes,
                        raw=False,
                        strict_map_key=False,
                        object_pairs_hook=MsgPackMap,
                        **MSGPACK_LIMITS,
                    )
                    decoded_list.append(make_json_serializable(unpacked_inner))
                    decrypted_ob_items += 1
                elif ob_data and sid is not None:
                    missing_obkey_sids.add(int(sid))
                    decoded_list.append(make_json_serializable(item_map))
                else:
                    decoded_list.append(make_json_serializable(item_map))

            # 合并到主表
            if target_name in final_data and isinstance(final_data[target_name], list):
                final_data[target_name].extend(decoded_list)
            else:
                final_data[target_name] = decoded_list
        else:
            obj_json = make_json_serializable(raw_obj)
            if (
                table_name in final_data
                and isinstance(final_data[table_name], list)
                and isinstance(obj_json, list)
            ):
                # 混淆表先出现时保证普通明文记录在前，与原始合并顺序一致
                final_data[table_name] = obj_json + final_data[table_name]
            else:
                final_data[table_name] = obj_json

    # 移除已合并到主表的临时 obfuscated_* 键
    for k in list(final_data.keys()):
        if k.startswith("obfuscated_") and k[len("obfuscated_") :] in final_data:
            del final_data[k]

    return final_data, sorted(missing_obkey_sids), decrypted_ob_items


def is_master_up_to_date(out_dir: Path, info: MasterVersionInfo) -> bool:
    """检查本地 MasterData/*.json 是否已对应线上最新版本与全套 OB_KEYS。"""
    state = load_json_file(out_dir / MASTER_STATE_FILE)
    if not state:
        return False
    if state.get("version") != info.version:
        return False
    if state.get("decrypt_key") != info.decrypt_key:
        return False
    if state.get("ob_keys_md5") != _ob_keys_digest(info.ob_keys):
        return False
    expected_tables = int(state.get("table_count") or 0)
    if expected_tables <= 0 or not out_dir.is_dir():
        return False
    actual_tables = sum(1 for p in out_dir.glob("*.json") if not p.name.startswith("."))
    return actual_tables >= expected_tables


def sync_masterdata(
    out_root: Optional[str] = None,
    force: bool = False,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    version_info: Optional[MasterVersionInfo] = None,
    indent: int = 2,
    use_local_version: bool = False,
    env: str = DEFAULT_ENV,
) -> Dict[str, Any]:
    """自动获取最新版本/密钥写入 version.json，并下载解密拆分导出到 MasterData/<表名>.json。"""
    root = mode_root(out_root)
    out_dir = master_dir(out_root, env=env)
    ver_path = version_file_path(out_root, env=env)
    out_dir.mkdir(parents=True, exist_ok=True)

    if version_info is not None:
        info = version_info
    elif use_local_version:
        info = load_version_file(ver_path)
        if info is None:
            raise FileNotFoundError(f"未找到有效的本地版本文件: {ver_path}")
        console.print(f"[cyan]读取本地 {ver_path.name}[/cyan] -> {ver_path}")
    else:
        try:
            info = fetch_master_version_info(proxy=proxy, retries=retries, env=env)
            app_info = None
            try:
                app_info = fetch_app_version_json(env=env)
            except Exception:
                pass
            updated_ver_file = save_version_file(ver_path, info, app_version=app_info)
            if updated_ver_file:
                console.print(f"[green]✔ 已更新版本与密钥清单 ({env})[/green] -> {ver_path}")
        except Exception as exc:  # noqa: BLE001
            local_info = load_version_file(ver_path)
            if local_info is None:
                raise
            console.print(
                f"[yellow]⚠ RPC 获取失败，改用本地 {ver_path.name} ({local_info.version}): {exc}[/yellow]"
            )
            info = local_info

    console.print(
        f"[cyan]版本信息 ({env})[/cyan] version=[bold]{info.version}[/bold] "
        f"| OB_KEYS=[bold]{len(info.ob_keys)}[/bold] 个"
    )

    if not force and is_master_up_to_date(out_dir, info):
        console.print(
            f"[bold green]✔ MasterData ({env}) 已是最新版本 ({info.version})，跳过导出[/bold green] -> {out_dir}"
        )
        return {
            "env": env,
            "version": info.version,
            "skipped": True,
            "table_count": sum(
                1 for p in out_dir.glob("*.json") if not p.name.startswith(".")
            ),
            "missing_sids": [],
        }

    raw_ebin = download_all_ebin(info.version, retries=retries, proxy=proxy, env=env)
    console.print(f"[cyan]正在解密并拆分数据表[/cyan] ({len(raw_ebin):,} bytes)...")
    tables, missing_sids, decrypted_ob_items = decrypt_and_parse_master(
        raw_ebin, info.decrypt_key, info.ob_keys, iv_b64=info.iv
    )

    # 按表名逐个写出到 MasterData/<table_name>.json
    written_files: set[str] = set()
    with Progress(
        TextColumn("[cyan]拆分写入[/cyan]"),
        BarColumn(),
        TextColumn("{task.completed}/{task.total} 张表"),
        console=console,
    ) as progress:
        task = progress.add_task("write", total=len(tables))
        for table_name, content in sorted(tables.items()):
            fname = f"{safe_filename(table_name)}.json"
            save_json_file(out_dir / fname, content, indent=indent)
            written_files.add(fname)
            progress.advance(task)

    # 清理不再存在于当前版本的旧表 JSON
    removed_stale = 0
    for old_path in out_dir.glob("*.json"):
        if old_path.name.startswith("."):
            continue
        if old_path.name not in written_files:
            old_path.unlink()
            removed_stale += 1

    # 清理根目录遗留的单体 MasterData.json（仅正式服）
    if env == DEFAULT_ENV:
        legacy_file = root / LEGACY_MONOLITHIC_MASTER
        if legacy_file.is_file():
            legacy_file.unlink()
            console.print(f"[dim]已清理旧版单体文件: {legacy_file}[/dim]")

    state = {
        "env": env,
        "version": info.version,
        "decrypt_key": info.decrypt_key,
        "ob_keys_count": len(info.ob_keys),
        "ob_keys_md5": _ob_keys_digest(info.ob_keys),
        "table_count": len(tables),
        "decrypted_ob_items": decrypted_ob_items,
        "missing_sids": missing_sids,
        "server_time": info.server_time,
    }
    save_json_file(out_dir / MASTER_STATE_FILE, state, indent=2)

    console.print(
        f"[bold green]✔ MasterData 拆分导出完成[/bold green] "
        f"版本={info.version} 共 {len(tables)} 张表 "
        f"(混淆记录解密={decrypted_ob_items}"
        + (f", 清理旧表={removed_stale}" if removed_stale else "")
        + f") -> {out_dir}"
    )
    if missing_sids:
        console.print(
            f"[yellow]⚠ 缺少 OB_KEYS 的 ScheduleId ({len(missing_sids)} 个): "
            f"{', '.join(str(x) for x in missing_sids)}[/yellow]"
        )

    return {
        "version": info.version,
        "skipped": False,
        "table_count": len(tables),
        "decrypted_ob_items": decrypted_ob_items,
        "missing_sids": missing_sids,
    }
