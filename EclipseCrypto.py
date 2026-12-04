from __future__ import annotations

import hashlib
from pathlib import Path

# 该游戏所有 AssetBundle 都在 UnityFS 头前拼接了 16 字节 0xA5 干扰数据，
# Media 下的 acb / awb / usm 等资源则没有该头部。
BUNDLE_PREFIX = b"\xa5" * 16
BUNDLE_MAGIC = b"UnityFS"
PREFIX_LEN = len(BUNDLE_PREFIX)


def has_bundle_prefix(data: bytes) -> bool:
    return data[:PREFIX_LEN] == BUNDLE_PREFIX and data[PREFIX_LEN:PREFIX_LEN + 7] == BUNDLE_MAGIC


def strip_bundle_prefix(data: bytes) -> bytes:
    """去掉 AssetBundle 头部的 0xA5 干扰数据，恢复为标准 UnityFS 包。"""
    if has_bundle_prefix(data):
        return data[PREFIX_LEN:]
    if data[:7] == BUNDLE_MAGIC:
        return data
    return data


def is_bundle_path(path: str) -> bool:
    return path.lower().endswith(".ab")


def md5_bytes(data: bytes) -> str:
    return hashlib.md5(data).hexdigest()


def md5_file(path: Path, chunk_size: int = 4 * 1024 * 1024) -> str:
    digest = hashlib.md5()
    with open(path, "rb") as handle:
        while True:
            chunk = handle.read(chunk_size)
            if not chunk:
                break
            digest.update(chunk)
    return digest.hexdigest()


def stored_size(encrypted_size: int, path: str) -> int:
    """还原后（去掉干扰头）的预期文件大小。"""
    if is_bundle_path(path):
        return max(encrypted_size - PREFIX_LEN, 0)
    return encrypted_size


def restore_payload(data: bytes, path: str) -> bytes:
    """按路径类型把 CDN/APK 取到的原始数据还原为可直接使用的资源。"""
    if is_bundle_path(path):
        return strip_bundle_prefix(data)
    return data
