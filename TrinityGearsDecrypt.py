#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《湮灭：边境线》（Trinity Gears: Perimeter）加解密模块。

逆向来源：libil2cpp.so -> WMUtilEncrypt (TypeDefIndex: 10607)
- _wmEncryptKeys: 5 字节循环异或密钥 b"\\x02\\x0f\\x03\\x05\\x0d" (Base64: "Ag8DBQ0=")
- WMDecrypt(rscBytes, needDecompress=True):
    1. 按索引 i % 5 与 _wmEncryptKeys 逐字节异或
    2. 若 needDecompress=True，执行标准 Zlib 解压 (Stringcp.Compress.ZlibCompress.DecompressBytes)
- 适用文件：
    * staticlib_<ver>.wmbundle 内部全部静态数据表负载
    * WMHotRelease_<ver>.dll (ILRuntime 热更 C# 程序集)
    * base.apk 内 assets/WMHotBin/WMHotRelease.bytes
"""
from __future__ import annotations

import zlib
from pathlib import Path
from typing import Optional

# WMUtilEncrypt._wmEncryptKeys (cs/il2cpp.cs: _9454F1D8701944B1DDB49650F0CA9560A5A7C1C3 = base64("Ag8DBQ0="))
WM_ENCRYPT_KEYS: bytes = bytes((0x02, 0x0F, 0x03, 0x05, 0x0D))
# 常见 zlib 头 (78 9c / 78 da / 78 01 / 78 5e) 与前 2 字节密钥 (02 0f) 异或后的魔数
_WM_ZLIB_MAGICS = (b"\x7a\x93", b"\x7a\xd5", b"\x7a\x0e", b"\x7a\x51")


def wm_xor(data: bytes, keys: bytes = WM_ENCRYPT_KEYS) -> bytes:
    """对字节流执行 5 字节循环异或（加解密对称）。"""
    if not data:
        return b""
    klen = len(keys)
    # 构造等长重复密钥并使用大整数异或加速大文件（如 5MB+ DLL/wmbundle）
    full_key = (keys * (len(data) // klen + 1))[: len(data)]
    return (int.from_bytes(data, "big") ^ int.from_bytes(full_key, "big")).to_bytes(len(data), "big")


def is_wm_encrypted_zlib(data: bytes) -> bool:
    """判断数据是否疑似 WMUtilEncrypt 加密的 Zlib 流。"""
    return len(data) >= 4 and data[:2] in _WM_ZLIB_MAGICS


def is_unity_bundle(data: bytes) -> bool:
    """判断数据是否为标准未加密 Unity AssetBundle (UnityFS / UnityWeb / UnityRaw)。"""
    return data.startswith((b"UnityFS\x00", b"UnityWeb\x00", b"UnityRaw\x00"))


def wm_decrypt(data: bytes, decompress: bool = True) -> bytes:
    """
    执行 WMUtilEncrypt.WMDecrypt(data, needDecompress=decompress)。
    若未加密或已是明文，视情况抛出异常或由调用方先行检测。
    """
    xored = wm_xor(data)
    if not decompress:
        return xored
    return zlib.decompress(xored)


def wm_encrypt(data: bytes, compress: bool = False) -> bytes:
    """执行 WMUtilEncrypt.WMEncrypt(data, needCompress=compress)。"""
    payload = zlib.compress(data) if compress else data
    return wm_xor(payload)


def try_wm_decrypt(data: bytes, decompress: bool = True) -> bytes:
    """安全尝试解密：若检测到 WMUtilEncrypt 魔数则解密，否则原样返回。"""
    if not is_wm_encrypted_zlib(data):
        return data
    try:
        return wm_decrypt(data, decompress=decompress)
    except zlib.error:
        return data


def decrypt_file(src: Path, dst: Optional[Path] = None, decompress: bool = True) -> bytes:
    """解密单个文件；若指定 dst 则写出到目标路径。"""
    raw = src.read_bytes()
    dec = wm_decrypt(raw, decompress=decompress)
    if dst is not None:
        dst.parent.mkdir(parents=True, exist_ok=True)
        dst.write_bytes(dec)
    return dec
