from __future__ import annotations

import base64
import hashlib
import hmac
import io
import json
import struct
from typing import Any

import lz4.block
import msgpack
from Crypto.Cipher import AES
from Crypto.Util.Padding import unpad

import ShinoviNexusXConfig as C


def _b64url_decode(data: str) -> bytes:
    """Base64URL 解码（自动补齐填充）。"""
    padding = "=" * (-len(data) % 4)
    return base64.urlsafe_b64decode(data + padding)


def decrypt_api_jwe(jwe_text: str, shared_key: bytes = C.API_JWE_SHARED_KEY) -> Any:
    """解密服务端返回的 JWE (dir / A128CBC-HS256) 响应体并解析为 JSON 对象。"""
    raw_text = jwe_text.strip()
    parts = raw_text.split(".")
    if len(parts) != 5:
        # 若服务端直接返回明文 JSON，尝试直接解析
        return json.loads(raw_text)

    header_b64, _enc_key_b64, iv_b64, ct_b64, tag_b64 = parts
    header = json.loads(_b64url_decode(header_b64).decode("utf-8"))
    if header.get("alg") != "dir" or header.get("enc") != "A128CBC-HS256":
        raise ValueError(f"不支持的 JWE 算法头: {header}")

    mac_key = shared_key[:16]
    enc_key = shared_key[16:32]

    aad = header_b64.encode("ascii")
    iv = _b64url_decode(iv_b64)
    ciphertext = _b64url_decode(ct_b64)
    tag = _b64url_decode(tag_b64)

    al = struct.pack(">Q", len(aad) * 8)
    expected_tag = hmac.new(mac_key, aad + iv + ciphertext + al, hashlib.sha256).digest()[:16]
    if not hmac.compare_digest(tag, expected_tag):
        raise ValueError("JWE 响应体 HMAC-SHA256 校验失败")

    plaintext = unpad(AES.new(enc_key, AES.MODE_CBC, iv).decrypt(ciphertext), AES.block_size)
    return json.loads(plaintext.decode("utf-8"))


def decrypt_pak_bytes(
    raw: bytes,
    aes_key: bytes = C.PAK_AES_KEY,
    aes_iv: bytes = C.PAK_AES_IV,
    hmac_key: bytes = C.PAK_HMAC_KEY,
    verify_hmac: bool = True,
) -> bytes:
    """解密 `.pak` 文件（结构：[AES-128-CBC 密文][32字节明文 HMAC-SHA256]）。"""
    if len(raw) <= 32:
        raise ValueError(f".pak 数据长度异常（{len(raw)} 字节）")
    ciphertext = raw[:-32]
    expected_mac = raw[-32:]
    plaintext = unpad(AES.new(aes_key, AES.MODE_CBC, aes_iv).decrypt(ciphertext), AES.block_size)
    if verify_hmac:
        actual_mac = hmac.new(hmac_key, plaintext, hashlib.sha256).digest()
        if not hmac.compare_digest(expected_mac, actual_mac):
            raise ValueError(".pak 文件 HMAC-SHA256 校验失败")
    return plaintext


def unpack_pak_msgpack(raw: bytes, verify_hmac: bool = True) -> Any:
    """解密 `.pak` 文件并解包为 Python 对象（支持非字符串键转换）。"""
    plaintext = decrypt_pak_bytes(raw, verify_hmac=verify_hmac)
    return decode_msgpack_bytes(plaintext)


def decode_msgpack_bytes(raw: bytes) -> Any:
    """解码标准 MessagePack 或 MessagePack-CSharp LZ4Block(99) / LZ4BlockArray(98) 数据。"""

    def _ext_hook(code: int, data: bytes) -> Any:
        if code == 98:
            # MessagePack-CSharp Lz4BlockArray 头部：包含各个分块的解压后长度
            return ("__MSGPACK_LZ4_BLOCK_ARRAY__", data)
        if code == 99:
            # MessagePack-CSharp Lz4Block：单个压缩块 [int uncomp_len][lz4_bytes]
            unpacker = msgpack.Unpacker(io.BytesIO(data), raw=False)
            uncomp_len = next(unpacker)
            pos = unpacker.tell()
            decompressed = lz4.block.decompress(data[pos:], uncompressed_size=uncomp_len)
            return decode_msgpack_bytes(decompressed)
        return msgpack.ExtType(code, data)

    obj = msgpack.unpackb(raw, raw=False, ext_hook=_ext_hook, strict_map_key=False)
    if (
        isinstance(obj, list)
        and len(obj) >= 2
        and isinstance(obj[0], tuple)
        and len(obj[0]) == 2
        and obj[0][0] == "__MSGPACK_LZ4_BLOCK_ARRAY__"
    ):
        lengths = list(msgpack.Unpacker(io.BytesIO(obj[0][1]), raw=False))
        out = bytearray()
        for uncomp_len, chunk in zip(lengths, obj[1:]):
            out.extend(lz4.block.decompress(chunk, uncompressed_size=uncomp_len))
        return decode_msgpack_bytes(bytes(out))
    return obj


def sanitize_json_obj(obj: Any) -> Any:
    """递归将 MessagePack 解出的对象转换为可安全序列化为 JSON 的结构（字符串化 dict key、bytes 转 base64）。"""
    if isinstance(obj, dict):
        return {str(k): sanitize_json_obj(v) for k, v in obj.items()}
    if isinstance(obj, (list, tuple)):
        return [sanitize_json_obj(v) for v in obj]
    if isinstance(obj, bytes):
        return base64.b64encode(obj).decode("ascii")
    if isinstance(obj, msgpack.ExtType):
        return {
            "__ext_type__": obj.code,
            "data_b64": base64.b64encode(obj.data).decode("ascii"),
        }
    return obj


def sha1_bytes(data: bytes) -> str:
    """计算字节流 SHA-1 十六进制摘要。"""
    return hashlib.sha1(data).hexdigest()


def sha1_file(path: Any) -> str:
    """流式计算本地文件 SHA-1 十六进制摘要。"""
    h = hashlib.sha1()
    with open(path, "rb") as fp:
        for chunk in iter(lambda: fp.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()
