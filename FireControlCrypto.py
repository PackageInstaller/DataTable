from __future__ import annotations

import hashlib
import re
from pathlib import Path

KEY_SENTINEL = b"sdfsdfsdf"
DEFAULT_KEY = (
    b"sdfsdfsdfweerterewwr9ikieioerf[ssfdkjnbnf7t7tt6jfdi354k5kdsdfjksandfgjssijewoowj"
    b"fsdfoijsdfjsd===-009kskdkdsjsdlkdldlfd[r[hsgswmnckof"
)
METADATA_CANDIDATES = (
    "global-metadata.dat",
    "assets/bin/Data/Managed/Metadata/global-metadata.dat",
    "com.sunborn.net/files/il2cpp/Metadata/global-metadata.dat",
)
VERSION_RE = re.compile(rb"\d+\.\d+\.\d+[a-z]\d+")


def find_metadata(project_dir: Path) -> Path | None:
    for name in METADATA_CANDIDATES:
        candidate = project_dir / name
        if candidate.is_file():
            return candidate
    return None


def xor_decrypt(data: bytes, key: bytes) -> bytes:
    length = len(key)
    if length == 0:
        return data
    try:
        import numpy

        array = numpy.frombuffer(data, dtype=numpy.uint8)
        repeated = numpy.resize(numpy.frombuffer(key, dtype=numpy.uint8), array.size)
        return (array ^ repeated).tobytes()
    except Exception:  # noqa: BLE001 - 没有 numpy 时退回纯 Python
        return bytes(byte ^ key[index % length] for index, byte in enumerate(data))


def is_bundle(data: bytes) -> bool:
    return data[:8] == b"UnityFS\x00"


def parse_bundle_header(data: bytes) -> dict[str, object] | None:
    """解析 UnityFS 头，用于校验解密是否正确。"""
    if len(data) < 32 or not is_bundle(data):
        return None
    position = 8
    version = int.from_bytes(data[position:position + 4], "big")
    position += 4
    if version not in (6, 7, 8):
        return None
    end = data.find(b"\x00", position, position + 64)
    if end < 0:
        return None
    unity_version = data[position:end].decode("ascii", "replace")
    position = end + 1
    end = data.find(b"\x00", position, position + 64)
    if end < 0:
        return None
    revision = data[position:end].decode("ascii", "replace")
    position = end + 1
    if position + 20 > len(data):
        return None
    size = int.from_bytes(data[position:position + 8], "big")
    compressed = int.from_bytes(data[position + 8:position + 12], "big")
    uncompressed = int.from_bytes(data[position + 12:position + 16], "big")
    flags = int.from_bytes(data[position + 16:position + 20], "big")
    return {
        "version": version,
        "unityVersion": unity_version,
        "revision": revision,
        "size": size,
        "compressed": compressed,
        "uncompressed": uncompressed,
        "flags": flags,
    }


def _valid_header(decrypted: bytes, file_size: int) -> bool:
    header = parse_bundle_header(decrypted)
    if header is None:
        return False
    if header["size"] != file_size:
        return False
    if not re.fullmatch(r"\d+\.\d+\.\d+[a-z]\d+", str(header["revision"])):
        return False
    return 0 < int(header["compressed"]) <= file_size


def discover_key(metadata_path: Path | None, sample_bundle: Path | None) -> bytes:
    """从 global-metadata.dat 定位 SimpleCryptoProvider 的 XOR 密钥。"""
    if metadata_path is not None and metadata_path.is_file() and sample_bundle is not None and sample_bundle.is_file():
        metadata = metadata_path.read_bytes()
        sample = sample_bundle.read_bytes()
        head = sample[:4096]
        position = metadata.find(KEY_SENTINEL)
        while position >= 0:
            for length in range(len(KEY_SENTINEL), 512):
                candidate = metadata[position:position + length]
                if len(candidate) < length or 0 in candidate:
                    break
                if _valid_header(xor_decrypt(head, candidate), len(sample)):
                    return candidate
            position = metadata.find(KEY_SENTINEL, position + 1)
    return DEFAULT_KEY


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