from __future__ import annotations

import json
import struct
from dataclasses import dataclass
from pathlib import Path

MANIFEST_MAGIC = b"PMD"
MANIFEST_HEADER_PAD = 5


@dataclass
class FileInfo:
    path: str
    size: int
    md5: str

    @property
    def is_bundle(self) -> bool:
        return self.path.lower().endswith(".ab")


def _read_varint(data: bytes, offset: int) -> tuple[int, int]:
    value = 0
    shift = 0
    while True:
        byte = data[offset]
        offset += 1
        value |= (byte & 0x7F) << shift
        if not byte & 0x80:
            return value, offset
        shift += 7


def parse_binary_manifest(data: bytes) -> tuple[str, list[FileInfo]]:
    """解析 PMD 格式的补丁清单（游戏内 patch_manifest.bytes）。

    结构: "PMD" + 5 字节保留位 + 版本串长度 + 版本串 + 条目数 + 条目列表
    条目: varint 路径长度 + 路径 + u64 文件大小 + u8 md5 长度 + md5 + 两个 u32 标记
    """
    if data[:3] != MANIFEST_MAGIC:
        raise ValueError("不是有效的 PMD 清单文件")
    offset = len(MANIFEST_MAGIC) + MANIFEST_HEADER_PAD
    version_len = data[offset]
    offset += 1
    version = data[offset:offset + version_len].decode("utf-8")
    offset += version_len
    count = struct.unpack_from("<I", data, offset)[0]
    offset += 4
    entries: list[FileInfo] = []
    for _ in range(count):
        path_len, offset = _read_varint(data, offset)
        path = data[offset:offset + path_len].decode("utf-8")
        offset += path_len
        size = struct.unpack_from("<Q", data, offset)[0]
        offset += 8
        md5_len = data[offset]
        offset += 1
        md5 = data[offset:offset + md5_len].decode("utf-8")
        offset += md5_len
        offset += 8  # 两个 u32 标记位，当前版本恒为 1
        entries.append(FileInfo(path=path, size=size, md5=md5))
    return version, entries


def parse_text_manifest(data: bytes) -> tuple[str, list[FileInfo]]:
    """解析 APK 内置的 patch_manifest_text.json。"""
    payload = json.loads(data.decode("utf-8"))
    version = str(payload.get("patchVersion") or payload.get("version") or "")
    entries = [
        FileInfo(path=item["filePath"], size=int(item["fileSize"]), md5=str(item["fileMd5"]).lower())
        for item in payload.get("fileInfoList", [])
    ]
    return version, entries


def load_manifest_file(path: Path) -> tuple[str, list[FileInfo]]:
    data = path.read_bytes()
    if data[:3] == MANIFEST_MAGIC:
        return parse_binary_manifest(data)
    return parse_text_manifest(data)


def manifest_to_json(version: str, entries: list[FileInfo]) -> dict:
    return {
        "patchVersion": version,
        "fileCount": len(entries),
        "totalSize": sum(item.size for item in entries),
        "files": [{"path": item.path, "size": item.size, "md5": item.md5} for item in entries],
    }
