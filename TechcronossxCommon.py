#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《テクロノス》（Techcronossx）公共常量、加解密算法与通用工具模块。"""
from __future__ import annotations

import hashlib
import hmac
import json
import os
import re
import struct
from pathlib import Path
from typing import Any, Dict, Optional

from rich.console import Console

console = Console()

ROOT_DIR = os.path.dirname(os.path.abspath(__file__))
MASTER_DIR = os.path.join(ROOT_DIR, "MasterData")
ASSETS_DIR = os.path.join(ROOT_DIR, "Assets")

# 线上环境配置（取自 Noah.Client.Config.NoahClientEnvironmentConfigWrapper）
DEFAULT_ENV = "prod"
SUPPORTED_ENVS = ("prod", "review")
ENVIRONMENTS: Dict[str, Dict[str, str]] = {
    "prod": {
        "wss_base": "wss://server.techcronoss.techcross.co.jp",
        "rpc_ws_url": "wss://server.techcronoss.techcross.co.jp/rpc/ws",
        "master_cdn": "https://contents.techcronoss.techcross.co.jp/master",
        "asset_cdn": "https://contents.techcronoss.techcross.co.jp/ServerData",
        "app_version_url": "https://contents.techcronoss.techcross.co.jp/master/version.json",
    },
    "review": {
        "wss_base": "wss://server-review.dev.techcronoss.techcross.co.jp",
        "rpc_ws_url": "wss://server-review.dev.techcronoss.techcross.co.jp/rpc/ws",
        "master_cdn": "https://contents-review.dev.techcronoss.techcross.co.jp/master",
        "asset_cdn": "https://contents-review.dev.techcronoss.techcross.co.jp/ServerData",
        "app_version_url": "https://contents-review.dev.techcronoss.techcross.co.jp/master/version.json",
    },
}

# 默认正式服（prod）快捷常量
WSS_BASE = ENVIRONMENTS[DEFAULT_ENV]["wss_base"]
RPC_WS_URL = ENVIRONMENTS[DEFAULT_ENV]["rpc_ws_url"]
MASTER_CDN = ENVIRONMENTS[DEFAULT_ENV]["master_cdn"]
ASSET_CDN = ENVIRONMENTS[DEFAULT_ENV]["asset_cdn"]
APP_VERSION_URL = ENVIRONMENTS[DEFAULT_ENV]["app_version_url"]


def get_env_config(env: str = DEFAULT_ENV) -> Dict[str, str]:
    """按环境名返回对应端点配置（支持 prod / review）。"""
    if env not in ENVIRONMENTS:
        raise ValueError(f"不支持的环境: {env!r}，可选: {', '.join(SUPPORTED_ENVS)}")
    return ENVIRONMENTS[env]

# Addressables 远端目录配置（默认 PC 端 StandaloneWindows64）
DEFAULT_PLATFORM = "StandaloneWindows64"
SUPPORTED_PLATFORMS = ("StandaloneWindows64", "Android", "WebGL", "iOS")
CATALOG_VERSION = "1.1.1"

# RPC 协议常量（取自 Techcronoss.Shared.Generated.RpcMethodCode / RpcSharedLogic）
RPC_METHOD_GET_VERSION = 95485374  # IGetVersionService__GetVersion
RPC_MAC_SIZE = 12  # RpcSharedLogic.MacSize
RPC_UNION_HELLO = 0
RPC_UNION_BEGIN = 1
RPC_UNION_HEARTBEAT = 2
RPC_UNION_REQUEST = 3
RPC_UNION_OBFUSCATED_REQUEST = 4
RPC_UNION_RESPONSE = 5
RPC_UNION_EVENT = 6

# 数据表 AES-CBC 固定 IV（取自 Techcronoss.Shared.Services.EncryptService.AesIV）
MASTER_AES_IV_B64 = "gdAHZpuTubM/VsuK14uJdA=="

# 状态与元数据文件名
VERSION_FILE = "version.json"
MASTER_STATE_FILE = ".master_state.json"
ASSET_STATE_FILE = "assets_state.json"
ASSET_MANIFEST_FILE = "assets_manifest.json"
LEGACY_MONOLITHIC_MASTER = "MasterData.json"

DEFAULT_JOBS = 128
DEFAULT_RETRIES = 3
HTTP_USER_AGENT = "Mozilla/5.0"

UNITY_BUNDLE_MAGICS = (b"UnityFS", b"UnityRaw", b"UnityWeb", b"UnityNEt")


def mode_root(out_root: Optional[str]) -> Path:
    return Path(out_root) if out_root else Path(ROOT_DIR)


def master_dir(out_root: Optional[str], env: str = DEFAULT_ENV) -> Path:
    dirname = "MasterData" if env == DEFAULT_ENV else f"MasterData_{env}"
    return mode_root(out_root) / dirname


def version_file_path(out_root: Optional[str], env: str = DEFAULT_ENV) -> Path:
    fname = VERSION_FILE if env == DEFAULT_ENV else f"version_{env}.json"
    return mode_root(out_root) / fname


def assets_platform_dir(
    out_root: Optional[str],
    platform: str = DEFAULT_PLATFORM,
    env: str = DEFAULT_ENV,
) -> Path:
    dirname = "Assets" if env == DEFAULT_ENV else f"Assets_{env}"
    return mode_root(out_root) / dirname / platform


def safe_filename(name: str) -> str:
    """将表名清理为安全的文件名。"""
    cleaned = re.sub(r'[<>:"/\\|?*\x00-\x1f]+', "_", str(name or "")).strip()
    return cleaned or "unnamed"


def load_json_file(path: Path) -> Dict[str, Any]:
    """读取 JSON 文件；不存在或损坏时返回空字典。"""
    try:
        data = json.loads(Path(path).read_text(encoding="utf-8"))
    except Exception:
        return {}
    return data if isinstance(data, dict) else {}


def save_json_file(path: Path, data: Any, indent: int = 2) -> None:
    """原子写出 UTF-8 JSON 文件，避免中途中断留下半截文件。"""
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_suffix(path.suffix + ".tmp")
    tmp.write_text(json.dumps(data, ensure_ascii=False, indent=indent), encoding="utf-8")
    os.replace(tmp, path)


def xor_in_place(data: bytes, ob_key: int, nonce: int) -> bytes:
    """Techcronoss.Shared.Logics.RpcSharedLogic.XorInPlace 完整实现。

    同时用于：
    1. WebSocket RPC 的 RpcObfuscatedRequest 负载混淆；
    2. MasterData 中 obfuscated_* 表项的 ObfuscatedData 解密。
    """
    buf = bytearray(data)
    length = len(buf)
    if length < 1:
        return bytes(buf)

    # 种子混合：nonce == ob_key 时使用固定兜底常量 0xD1B54A32D192ED03
    state = (nonce ^ ob_key) if nonce != ob_key else 0xD1B54A32D192ED03
    state &= 0xFFFFFFFFFFFFFFFF
    idx = 0
    while idx < length:
        # Xorshift64* 状态推进
        tmp = (state ^ (state >> 12)) & 0xFFFFFFFFFFFFFFFF
        tmp = (tmp ^ ((tmp << 25) & 0xFFFFFFFFFFFFFFFF)) & 0xFFFFFFFFFFFFFFFF
        state = (tmp ^ (tmp >> 27)) & 0xFFFFFFFFFFFFFFFF
        keystream = (0x2545F4914F6CDD1D * state) & 0xFFFFFFFFFFFFFFFF
        for byte_i in range(8):
            pos = idx + byte_i
            if pos >= length:
                break
            buf[pos] ^= (keystream >> (8 * byte_i)) & 0xFF
        idx += 8
    return bytes(buf)


def compute_rpc_mac(hmac_key: bytes, req_id: int, nonce: int, data: bytes) -> bytes:
    """Techcronoss.Shared.Logics.RpcSharedLogic.ComputeMac 完整实现。

    计算 HMAC-SHA256(hmac_key, u64le(id) || u64le(nonce) || data)[:12]。
    """
    header = struct.pack("<QQ", req_id & 0xFFFFFFFFFFFFFFFF, nonce & 0xFFFFFFFFFFFFFFFF)
    digest = hmac.new(hmac_key, header + data, hashlib.sha256).digest()
    return digest[:RPC_MAC_SIZE]


def file_md5(path: Path) -> str:
    h = hashlib.md5()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest().lower()


def is_unity_bundle_file(path: Path) -> bool:
    try:
        with open(path, "rb") as f:
            magic = f.read(8)
        return magic.rstrip(b"\0") in UNITY_BUNDLE_MAGICS
    except OSError:
        return False
