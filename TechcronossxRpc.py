#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《テクロノス》（Techcronossx）WebSocket MessagePack RPC 客户端模块。

无需 DMM 登录态、Cookie 或抓包，直接通过 wss://.../rpc/ws 完成：
  RpcHello -> RpcBegin -> RpcObfuscatedRequest(IGetVersionService__GetVersion)
获取最新 MasterData 版本号、AES DecryptKey 与全部 ScheduleKeys (OB_KEYS)。
"""
from __future__ import annotations

import asyncio
import json
import os
import random
import time
import urllib.request
from dataclasses import dataclass
from datetime import datetime, timezone
from pathlib import Path
from typing import Any, Dict, List, Optional

import aiohttp
import msgpack

from TechcronossxCommon import (
    DEFAULT_ENV,
    HTTP_USER_AGENT,
    MASTER_AES_IV_B64,
    RPC_METHOD_GET_VERSION,
    RPC_UNION_BEGIN,
    RPC_UNION_HELLO,
    RPC_UNION_OBFUSCATED_REQUEST,
    RPC_UNION_RESPONSE,
    compute_rpc_mac,
    get_env_config,
    load_json_file,
    save_json_file,
    xor_in_place,
)


@dataclass
class MasterVersionInfo:
    """服务端 GetVersion RPC 返回的 MasterData 元信息。"""

    version: str
    decrypt_key: str
    ob_keys: Dict[int, int]
    iv: str = MASTER_AES_IV_B64
    server_time: str = ""
    session_id_hex: str = ""

    def to_dict(self, app_version: Optional[Dict[str, Any]] = None) -> Dict[str, Any]:
        payload: Dict[str, Any] = {
            "version": self.version,
            "decrypt_key": self.decrypt_key,
            "iv": self.iv or MASTER_AES_IV_B64,
            "ob_keys": {str(k): v for k, v in sorted(self.ob_keys.items())},
            "ob_keys_count": len(self.ob_keys),
            "server_time": self.server_time,
        }
        if app_version is not None:
            payload["app_version"] = app_version
        return payload

    @classmethod
    def from_dict(cls, data: Dict[str, Any]) -> "MasterVersionInfo":
        version = str(data.get("version") or "").strip()
        decrypt_key = str(data.get("decrypt_key") or "").strip()
        if not version or not decrypt_key:
            raise ValueError("version.json 缺少有效的 version 或 decrypt_key 字段")
        raw_ob = data.get("ob_keys") or {}
        ob_keys: Dict[int, int] = {}
        if isinstance(raw_ob, dict):
            for k, v in raw_ob.items():
                ob_keys[int(k)] = int(v)
        elif isinstance(raw_ob, list):
            for item in raw_ob:
                if isinstance(item, list) and len(item) >= 2:
                    ob_keys[int(item[0])] = int(item[1])
        return cls(
            version=version,
            decrypt_key=decrypt_key,
            ob_keys=ob_keys,
            iv=str(data.get("iv") or MASTER_AES_IV_B64),
            server_time=str(data.get("server_time") or ""),
        )


def load_version_file(path: Path) -> Optional[MasterVersionInfo]:
    """从本地 version.json 读取版本号、Key 与 OB_KEYS。"""
    data = load_json_file(path)
    if not data:
        return None
    try:
        return MasterVersionInfo.from_dict(data)
    except Exception:
        return None


def save_version_file(
    path: Path,
    info: MasterVersionInfo,
    app_version: Optional[Dict[str, Any]] = None,
) -> bool:
    """将版本、Key 与 OB_KEYS 写入 version.json；内容未变化时跳过写盘避免无意义变动。"""
    new_payload = info.to_dict(app_version=app_version)
    old_payload = load_json_file(path)
    compare_keys = ("version", "decrypt_key", "iv", "ob_keys", "app_version")
    if old_payload and all(old_payload.get(k) == new_payload.get(k) for k in compare_keys):
        return False
    save_json_file(path, new_payload, indent=2)
    return True


def _format_timestamp(ts: Any) -> str:
    if isinstance(ts, msgpack.Timestamp):
        return ts.to_datetime().isoformat()
    return str(ts or "")


async def _fetch_version_once(
    ws_url: str,
    timeout_sec: float = 15.0,
    proxy: Optional[str] = None,
    trust_env: bool = False,
) -> MasterVersionInfo:
    """执行一次完整的 WebSocket RPC 握手并请求 IGetVersionService__GetVersion。"""
    timeout = aiohttp.ClientTimeout(total=timeout_sec)
    ws_kwargs: Dict[str, Any] = {}
    if proxy:
        ws_kwargs["proxy"] = proxy

    async with aiohttp.ClientSession(timeout=timeout, trust_env=trust_env) as session:
        async with session.ws_connect(ws_url, **ws_kwargs) as ws:
            # 1. 发送 RpcHello（IRpcMessage Union tag=0）
            hello_frame = msgpack.packb([RPC_UNION_HELLO, []])
            await ws.send_bytes(hello_frame)

            # 2. 等待服务端回送 RpcBegin（Union tag=1）
            begin_msg = await ws.receive(timeout=timeout_sec)
            if begin_msg.type != aiohttp.WSMsgType.BINARY:
                raise RuntimeError(
                    f"RpcBegin 响应异常: type={begin_msg.type}, data={begin_msg.data!r}"
                )
            begin_unpacked = msgpack.unpackb(
                begin_msg.data, raw=False, strict_map_key=False
            )
            if (
                not isinstance(begin_unpacked, list)
                or len(begin_unpacked) != 2
                or begin_unpacked[0] != RPC_UNION_BEGIN
            ):
                raise RuntimeError(f"收到非 RpcBegin 帧: {begin_unpacked!r}")

            session_id, ob_key, hmac_key, _begin_time = begin_unpacked[1]
            if not isinstance(hmac_key, (bytes, bytearray)):
                raise RuntimeError(f"RpcBegin.HmacKey 类型异常: {type(hmac_key)}")

            # 3. 构造 RpcRequest 并混淆 + HMAC-SHA256 签名打包为 RpcObfuscatedRequest
            req_id = 1
            param_bytes = msgpack.packb([])
            client_time = msgpack.Timestamp.from_datetime(datetime.now(timezone.utc))
            req_bytes = msgpack.packb(
                [req_id, RPC_METHOD_GET_VERSION, param_bytes, client_time]
            )
            nonce = random.getrandbits(64)
            obf_bytes = xor_in_place(req_bytes, int(ob_key), nonce)
            mac = compute_rpc_mac(bytes(hmac_key), req_id, nonce, obf_bytes)

            req_frame = msgpack.packb(
                [RPC_UNION_OBFUSCATED_REQUEST, [req_id, nonce, obf_bytes, mac]]
            )
            await ws.send_bytes(req_frame)

            # 4. 等待对应 RpcResponse（跳过可能夹杂的心跳/事件帧）
            deadline = time.monotonic() + timeout_sec
            while True:
                remain = deadline - time.monotonic()
                if remain <= 0:
                    raise TimeoutError("等待 GetVersion RpcResponse 超时")
                msg = await ws.receive(timeout=remain)
                if msg.type != aiohttp.WSMsgType.BINARY:
                    raise RuntimeError(
                        f"RpcResponse 异常: type={msg.type}, data={msg.data!r}"
                    )
                frame = msgpack.unpackb(msg.data, raw=False, strict_map_key=False)
                if not isinstance(frame, list) or len(frame) != 2:
                    continue
                if frame[0] != RPC_UNION_RESPONSE:
                    continue

                resp_id, rpc_exc, result_bytes, server_time, _common = frame[1]
                if resp_id != req_id:
                    continue
                if rpc_exc is not None:
                    raise RuntimeError(f"服务端返回 RpcException: {rpc_exc!r}")
                if not isinstance(result_bytes, (bytes, bytearray)):
                    raise RuntimeError("GetVersion 返回空的 Result 负载")

                # IGetVersionService__GetVersion__RpcResponse = [VersionModel]
                # VersionModel = [Version, DecryptKey, [[ScheduleId, ObfuscationKey], ...]]
                unpacked_resp = msgpack.unpackb(
                    result_bytes, raw=False, strict_map_key=False
                )
                if not isinstance(unpacked_resp, list) or not unpacked_resp:
                    raise RuntimeError(f"VersionModel 结构异常: {unpacked_resp!r}")

                ver_model = unpacked_resp[0]
                if not isinstance(ver_model, list) or len(ver_model) < 3:
                    raise RuntimeError(f"VersionModel 字段不足: {ver_model!r}")

                version_str = str(ver_model[0])
                decrypt_key = str(ver_model[1])
                raw_sched = ver_model[2] or []
                ob_keys: Dict[int, int] = {}
                for item in raw_sched:
                    if isinstance(item, list) and len(item) >= 2:
                        ob_keys[int(item[0])] = int(item[1])

                sid_hex = (
                    session_id.hex().upper()
                    if isinstance(session_id, (bytes, bytearray))
                    else str(session_id)
                )
                return MasterVersionInfo(
                    version=version_str,
                    decrypt_key=decrypt_key,
                    ob_keys=ob_keys,
                    server_time=_format_timestamp(server_time),
                    session_id_hex=sid_hex,
                )


def fetch_master_version_info(
    ws_url: Optional[str] = None,
    timeout_sec: float = 15.0,
    proxy: Optional[str] = None,
    retries: int = 3,
    env: str = DEFAULT_ENV,
) -> MasterVersionInfo:
    """通过 WebSocket RPC 获取最新 MasterData 版本、解密 Key 与 OB_KEYS。

    默认先尝试直连（不依赖 VPN）；若直连失败且存在系统代理环境变量，则自动回退代理重试。
    """
    target_ws_url = ws_url or get_env_config(env)["rpc_ws_url"]
    has_env_proxy = any(
        os.environ.get(k)
        for k in ("https_proxy", "HTTPS_PROXY", "http_proxy", "HTTP_PROXY", "all_proxy", "ALL_PROXY")
    )

    attempts: List[tuple[Optional[str], bool]] = []
    if proxy:
        attempts.append((proxy, False))
    else:
        attempts.append((None, False))  # 优先直连
        if has_env_proxy:
            attempts.append((None, True))  # 失败时回退环境代理

    last_err: Optional[Exception] = None
    for _ in range(max(1, retries)):
        for p_url, use_env in attempts:
            try:
                return asyncio.run(
                    _fetch_version_once(
                        ws_url=target_ws_url,
                        timeout_sec=timeout_sec,
                        proxy=p_url,
                        trust_env=use_env,
                    )
                )
            except Exception as exc:  # noqa: BLE001
                last_err = exc
        time.sleep(0.5)

    raise RuntimeError(
        f"无法通过 RPC 获取 MasterData 版本信息 ({target_ws_url}): {last_err}"
    )


def fetch_app_version_json(
    timeout_sec: float = 10.0,
    env: str = DEFAULT_ENV,
) -> Dict[str, Any]:
    """拉取公开的 master/version.json（客户端版本、维护状态与 assetVersion）。"""
    base_url = get_env_config(env)["app_version_url"]
    url = f"{base_url}?t={int(time.time())}"
    req = urllib.request.Request(url, headers={"User-Agent": HTTP_USER_AGENT})
    with urllib.request.urlopen(req, timeout=timeout_sec) as resp:
        return json.loads(resp.read().decode("utf-8"))
