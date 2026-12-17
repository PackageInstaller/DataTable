#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《リリコレX》（RelecolleX）EnvData.txt 加解密、HMAC-SHA512 校验与 FlatBuffer 解析模块。

格式逆向自 libil2cpp.so:
  - Moana.Common.EnvDataEncryption.Decrypt (0x02B22504)
  - Moana.Common.EnvDataEncryption.ComputeTag (0x02B22A40)
  - Moana.Common.EnvData (FlatBuffers IFlatbufferObject, TypeDefIndex: 10528)

二进制结构:
  [0x00..0x04]  Header          = b"ENV\\x01"
  [0x04..0x24]  HMAC-SHA512 Key = 32 bytes
  [0x24..0x44]  AES-256-CBC Key = 32 bytes
  [0x44..0x54]  AES-CBC IV      = 16 bytes
  [0x54..-0x20] Ciphertext      = PKCS7 填充密文 (长度需 >= 16 且为 16 的倍数)
  [-0x20..]     Tag             = HMAC-SHA512(hmac_key, raw[:-32] + 0000000000000220)[:32]
"""
from __future__ import annotations

import base64
import hashlib
import hmac
import json
import os
import struct
import tempfile
import zipfile
from pathlib import Path
from typing import Any, Dict, Iterable, Optional, Tuple

import UnityPy
from cryptography.hazmat.primitives import padding
from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes

ENV_HEADER = b"ENV\x01"
ENV_HMAC_KEY_OFFSET = 4
ENV_HMAC_KEY_SIZE = 32
ENV_AES_KEY_OFFSET = 36
ENV_AES_KEY_SIZE = 32
ENV_IV_OFFSET = 68
ENV_IV_SIZE = 16
ENV_CIPHER_OFFSET = 84
ENV_TAG_SIZE = 32
ENV_MIN_SIZE = 132
ENV_HMAC_TRAILER = b"\x00\x00\x00\x00\x00\x00\x02\x20"

# Moana.Common.EnvData FlatBuffer vtable 槽位顺序（0..10）
ENV_FIELDS: Tuple[str, ...] = (
    "app_id",
    "consumer_key",
    "consumer_secret",
    "product_id",
    "iap_token",
    "client_id",
    "client_secret",
    "secret_key",
    "redirect_url",
    "base_url",
    "server_url",
)


def is_env_data_bytes(raw: bytes) -> bool:
    """判断字节流是否符合 EnvData.txt (`ENV\\x01`) 加密封装格式。"""
    return (
        len(raw) >= ENV_MIN_SIZE
        and raw[:4] == ENV_HEADER
        and ((len(raw) + 12) & 0xF) == 0
    )


def compute_env_tag(raw: bytes) -> bytes:
    """复现 Moana.Common.EnvDataEncryption.ComputeTag 的 HMAC-SHA512 前 32 字节摘要。"""
    if len(raw) < ENV_MIN_SIZE:
        raise ValueError(f"EnvData 长度不足: {len(raw)} < {ENV_MIN_SIZE}")
    hmac_key = raw[ENV_HMAC_KEY_OFFSET : ENV_HMAC_KEY_OFFSET + ENV_HMAC_KEY_SIZE]
    msg = raw[:-ENV_TAG_SIZE] + ENV_HMAC_TRAILER
    return hmac.new(hmac_key, msg, hashlib.sha512).digest()[:ENV_TAG_SIZE]


def verify_env_tag(raw: bytes) -> bool:
    """校验 EnvData.txt 尾部 32 字节 HMAC-SHA512 完整性标签。"""
    if not is_env_data_bytes(raw):
        return False
    expected = compute_env_tag(raw)
    return hmac.compare_digest(expected, raw[-ENV_TAG_SIZE:])


def decrypt_env_data_flatbuffer(raw: bytes, verify_tag: bool = True) -> bytes:
    """解密 EnvData.txt 为原始 FlatBuffer 字节流。"""
    if len(raw) < ENV_MIN_SIZE or ((len(raw) + 12) & 0xF) != 0:
        raise ValueError(f"EnvData 格式长度非法: {len(raw)} bytes")
    if raw[:4] != ENV_HEADER:
        raise ValueError(f"EnvData 魔数不匹配: {raw[:4]!r} (期望 {ENV_HEADER!r})")
    if verify_tag:
        calc_tag = compute_env_tag(raw)
        if not hmac.compare_digest(calc_tag, raw[-ENV_TAG_SIZE:]):
            raise ValueError("EnvData HMAC-SHA512 标签校验失败")

    aes_key = raw[ENV_AES_KEY_OFFSET : ENV_AES_KEY_OFFSET + ENV_AES_KEY_SIZE]
    iv = raw[ENV_IV_OFFSET : ENV_IV_OFFSET + ENV_IV_SIZE]
    ciphertext = raw[ENV_CIPHER_OFFSET:-ENV_TAG_SIZE]

    decryptor = Cipher(algorithms.AES(aes_key), modes.CBC(iv)).decryptor()
    padded = decryptor.update(ciphertext) + decryptor.finalize()
    unpadder = padding.PKCS7(128).unpadder()
    return unpadder.update(padded) + unpadder.finalize()


def parse_env_data_flatbuffer(fb_bytes: bytes) -> Dict[str, Optional[str]]:
    """无第三方 flatbuffers 依赖的 Moana.Common.EnvData FlatBuffer 解析器。"""
    if len(fb_bytes) < 8:
        raise ValueError(f"EnvData FlatBuffer 过短: {len(fb_bytes)} bytes")

    root_off = struct.unpack_from("<I", fb_bytes, 0)[0]
    if root_off + 4 > len(fb_bytes):
        raise ValueError(f"FlatBuffer root 越界: {root_off}")

    vtable_rel = struct.unpack_from("<i", fb_bytes, root_off)[0]
    vtable_off = root_off - vtable_rel
    if vtable_off < 0 or vtable_off + 4 > len(fb_bytes):
        raise ValueError(f"FlatBuffer vtable 越界: {vtable_off}")

    vtable_size, _table_size = struct.unpack_from("<HH", fb_bytes, vtable_off)
    if vtable_size < 4 or vtable_off + vtable_size > len(fb_bytes):
        raise ValueError(f"FlatBuffer vtable_size 非法: {vtable_size}")

    num_slots = (vtable_size - 4) // 2
    result: Dict[str, Optional[str]] = {}
    for idx, field_name in enumerate(ENV_FIELDS):
        value: Optional[str] = None
        if idx < num_slots:
            field_rel = struct.unpack_from("<H", fb_bytes, vtable_off + 4 + idx * 2)[0]
            if field_rel:
                field_pos = root_off + field_rel
                str_rel = struct.unpack_from("<I", fb_bytes, field_pos)[0]
                str_off = field_pos + str_rel
                str_len = struct.unpack_from("<I", fb_bytes, str_off)[0]
                str_bytes = fb_bytes[str_off + 4 : str_off + 4 + str_len]
                value = str_bytes.decode("utf-8")
        result[field_name] = value
    return result


def decrypt_env_data(raw: bytes, verify_tag: bool = True) -> Dict[str, Optional[str]]:
    """一次性解密 EnvData.txt 原始字节并反序列化为字典。"""
    fb_bytes = decrypt_env_data_flatbuffer(raw, verify_tag=verify_tag)
    return parse_env_data_flatbuffer(fb_bytes)


def decrypt_env_data_file(path: Path, verify_tag: bool = True) -> Dict[str, Optional[str]]:
    """读取并解密磁盘上的 EnvData.txt 文件。"""
    raw = Path(path).read_bytes()
    return decrypt_env_data(raw, verify_tag=verify_tag)


def decode_jwt_unverified(token: Optional[str]) -> Optional[Dict[str, Any]]:
    """仅做 Base64URL 解码展示 JWT header/payload（不做签名校验）。"""
    if not token or token.count(".") != 2:
        return None
    try:
        hdr_b64, pay_b64, _sig = token.split(".", 2)
        def _b64d(seg: str) -> Any:
            pad = "=" * (-len(seg) % 4)
            return json.loads(base64.urlsafe_b64decode(seg + pad).decode("utf-8"))
        return {"header": _b64d(hdr_b64), "payload": _b64d(pay_b64)}
    except Exception:
        return None


def extract_apk_text_assets(
    apk_path: Path,
    target_names: Optional[Iterable[str]] = None,
) -> Dict[str, bytes]:
    """从 APK 的 assets/bin/Data/ 中提取指定 TextAsset 原始字节。"""
    wanted = set(target_names) if target_names is not None else None
    out: Dict[str, bytes] = {}
    with zipfile.ZipFile(apk_path, "r") as zf, tempfile.TemporaryDirectory() as tmpdir:
        members = [n for n in zf.namelist() if n.startswith("assets/bin/Data/")]
        if not members:
            return out
        for name in members:
            zf.extract(name, tmpdir)
        data_dir = os.path.join(tmpdir, "assets", "bin", "Data")
        env = UnityPy.load(data_dir)
        for obj in env.objects:
            if obj.type.name != "TextAsset":
                continue
            ta = obj.read()
            asset_name = getattr(ta, "m_Name", "") or ""
            if wanted is not None and asset_name not in wanted:
                continue
            script = getattr(ta, "m_Script", b"")
            raw = (
                script.encode("utf-8", errors="surrogateescape")
                if isinstance(script, str)
                else bytes(script)
            )
            if asset_name and (asset_name not in out or len(raw) > len(out[asset_name])):
                out[asset_name] = raw
    return out
