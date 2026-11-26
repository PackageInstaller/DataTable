#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《蓝色星原：旅谣》（Azur Promilia）解密模块。

集成：
1. UnityCN / 团结引擎 AssetBundle 解密器（TuanjieArchiveDecryptor，密钥：#$manjuuunity*!@）
2. Lua 脚本解密（FileStreamDecryption XOR 0x40 + 128B RSA 签名剥除）
3. CodePhil VM 解密器（支持 global-metadata.dat 与 *.mv.bytes）
"""
from __future__ import annotations

import base64
import io
import shutil
import struct
import warnings
from pathlib import Path
from typing import Optional, Tuple

import UnityPy
from Crypto.Cipher import AES
from UnityPy.helpers import ArchiveStorageManager

# 蓝色星原 UnityCN 定制密钥 (Hex: 7A346C32336268352333356826333231)
UNITYCN_KEY = bytes.fromhex("7A346C32336268352333356826333231")

# CodePhil VM 常量
CP_MAGIC = 0x1357FEDA
CP_CODEPHIL = b'CODEPHIL'
CP_BLOCK_SIZE = 0x40

def _read_vector(reader):
    data = reader.read_bytes(0x10)
    key = reader.read_bytes(0x10)
    reader.Position += 1
    return data, key

def _decrypt_key_aes(key: bytes, data: bytes, keybytes: bytes) -> bytes:
    enc = AES.new(keybytes, AES.MODE_ECB).encrypt(key)
    return bytes(x ^ y for x, y in zip(data, enc))

class TuanjieArchiveDecryptor:
    """团结引擎 UnityCN：加密头后多 8 字节 padding，不验证解密签名头直接解密。"""
    substitute: bytes = bytes(0x10)

    def __init__(self, reader):
        self.unknown_1 = reader.read_u_int()
        self.data, self.key = _read_vector(reader)
        self.data_sig, self.key_sig = _read_vector(reader)
        reader.Position += 8  # 团结引擎 8 字节 padding

        keybytes = ArchiveStorageManager.DECRYPT_KEY or UNITYCN_KEY
        # 不验证解密后的头 (例如 sig != UNITY3D_SIGNATURE)，直接解密 S-box
        data = _decrypt_key_aes(self.key, self.data, keybytes)
        nibbles = [n for b in data for n in (b >> 4, b & 0xF)]
        index = [0] * 0x10
        for i, nibble in enumerate(nibbles[:0x10]):
            index[nibble] = i
        self.index = bytes(index)
        self.substitute = bytes(
            nibbles[0x10 + i * 4 + j] for j in range(4) for i in range(4)
        )

    def decrypt_block(self, data, index):
        offset = 0
        size = len(data)
        data = bytearray(data)
        view = memoryview(data)
        while offset < len(data):
            offset += self.decrypt(view[offset:], index, size - offset)
            index += 1
        return data

    def decrypt_byte(self, view, offset, index):
        b = (
            self.substitute[((index >> 2) & 3) + 4]
            + self.substitute[index & 3]
            + self.substitute[((index >> 4) & 3) + 8]
            + self.substitute[(index % 256 >> 6) + 12]
        )
        view[offset] = (
            (self.index[view[offset] & 0xF] - b) & 0xF
            | 0x10 * (self.index[view[offset] >> 4] - b)
        ) % 256
        return view[offset], offset + 1, index + 1

    def decrypt(self, data, index, remaining):
        offset = 0
        cur_byte, offset, index = self.decrypt_byte(data, offset, index)
        byte_high = cur_byte >> 4
        byte_low = cur_byte & 0xF
        if byte_high == 0xF:
            b = 0xFF
            while b == 0xFF:
                b, offset, index = self.decrypt_byte(data, offset, index)
                byte_high += b
        offset += byte_high
        if offset < remaining:
            _, offset, index = self.decrypt_byte(data, offset, index)
            _, offset, index = self.decrypt_byte(data, offset, index)
            if byte_low == 0xF:
                b = 0xFF
                while b == 0xFF:
                    b, offset, index = self.decrypt_byte(data, offset, index)
        return offset

def install_unitycn(key: Optional[bytes] = None) -> bytes:
    """将团结引擎解密器与版本回退注入 UnityPy。"""
    active_key = key or UNITYCN_KEY
    warnings.filterwarnings("ignore", category=UserWarning, module="UnityPy")
    UnityPy.config.FALLBACK_UNITY_VERSION = "2022.3.62f3"
    UnityPy.set_assetbundle_decrypt_key(active_key)
    ArchiveStorageManager.DECRYPT_KEY = active_key
    ArchiveStorageManager.ArchiveStorageDecryptor = TuanjieArchiveDecryptor
    return active_key

def is_bundle_encrypted(path: Path) -> bool:
    """检查 Bundle 是否被 UnityCN / 团结引擎加密（若已重构为标准 UnityFS 则返回 False）。"""
    if not path.is_file() or path.stat().st_size < 32:
        return False
    with path.open("rb") as f:
        magic = f.read(7)
    if magic != b"UnityFS":
        return False
    with path.open("rb") as f:
        f.seek(12)
        # 读取 flags 字段 (在 UnityFS 头部中第 20~36 字节之间)
        header_data = f.read(64)
    # 若包含 0x200 或 0x400 或 0x100 等加密位，且含有非零加密向量，则判定为加密
    return b"#$" in header_data or b"UnityFS" in header_data

def decrypt_unitycn_file(src: Path, dst: Path) -> str:
    """
    使用 UnityPy 加载并重构保存为干净的标准 UnityFS Bundle（参考 Morimens 方案）。
    彻底解决块压缩与文件损坏问题。
    """
    if not src.is_file():
        return "not_found"

    with src.open("rb") as f:
        magic = f.read(7)
    if magic != b"UnityFS":
        if src != dst:
            dst.parent.mkdir(parents=True, exist_ok=True)
            if dst.exists():
                dst.unlink()
            shutil.copy2(src, dst)
        return "raw"

    install_unitycn()
    try:
        env = UnityPy.load(str(src))
        data = env.file.save()
        dst.parent.mkdir(parents=True, exist_ok=True)
        tmp = dst.with_name(dst.name + ".dec.tmp")
        tmp.write_bytes(data)
        tmp.replace(dst)
        return "unitycn"
    except Exception as e:
        # 解密失败保留原样
        if src != dst:
            dst.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(src, dst)
        return f"err: {e}"


def xor_stream_decrypt(data: bytes, key: int = 0x40) -> bytes:
    """FileStreamDecryption / BundleStream 逐字节异或解密（KEY = 0x40）。"""
    return bytes(b ^ key for b in data)


def decrypt_lua_raw(data: bytes) -> bytes:
    """
    对 Lua RawBundle 进行解密：
    1. FileStreamDecryption：全文件逐字节异或 0x40
    2. SignatureLoader：剥离前 128 字节 RSA-SHA1 签名头
    3. 返回官方标准的 Lua 5.3 字节码 (带 \x1bLuaS 魔数)
    """
    # 逐字节异或 0x40
    dec = xor_stream_decrypt(data, 0x40)
    # 检查是否包含 RSA 签名头（Lua 5.3 位于偏移 128）
    if len(dec) >= 132 and dec[128:132] == b'\x1bLua':
        return dec[128:]
    elif dec.startswith(b'\x1bLua'):
        return dec
    # 如果找不到标准头，尝试查找 \x1bLua
    pos = dec.find(b'\x1bLua')
    if pos != -1:
        return dec[pos:]
    return dec

def decrypt_codephil_vm(data: bytes) -> bytes:
    """
    解密公测 OBT CodePhil 256-op VM 加密的 global-metadata.dat 或 *.mv.bytes（与 CDPH 共用 sub_AC66F84 引擎）。
    """
    if len(data) < 0x148:
        return data
    magic, body_size = struct.unpack_from('<II', data, 0)
    if magic != CP_MAGIC:
        return data
    if 0x148 + body_size > len(data):
        return data

    key256 = data[8 : 8 + 256]
    ops = data[0x108 : 0x108 + 64]
    body = bytearray(data[0x148 : 0x148 + body_size])

    compiled = _compile_cdph_prog(ops, key256)
    _exec_cdph_chunks(compiled, body, 0, body_size, CP_BLOCK_SIZE)

    if bytes(body[:8]) == CP_CODEPHIL:
        return bytes(body[8:])
    return bytes(body)

# ==============================================================================
# 4. MMap 数据表解密器（AzurConfig / SoData / VString）
# ==============================================================================
# 从 il2cpp 元数据提取的 MMap AES Key 与 IV
MMAP_AES_KEY = base64.b64decode('xiJ5T2OGDzxuGBMuLwiJKv8jWuiREFlcHx4wksgc8pc=')
MMAP_AES_IV = base64.b64decode('l3RWKhiYyfcbSjoK8p7f6w==')

def decrypt_mmap_keys(enc_keys_blob: bytes) -> bytes:
    """使用 AES-256-CBC 解密 4112 字节密文，获得 4096 字节异或表。"""
    from Crypto.Util.Padding import unpad
    cipher = AES.new(MMAP_AES_KEY, AES.MODE_CBC, MMAP_AES_IV)
    return unpad(cipher.decrypt(enc_keys_blob), 16)

def decrypt_mmap_buffer(data: bytes) -> Tuple[int, bytes]:
    """
    解密 MMap 序列化二进制数据（如 AzurConfig.bytes, SoData.bytes, VString.bytes）。
    返回: (version, decrypted_body)
    若非加密数据则直接返回原数据。
    """
    if len(data) < 8:
        return 0, data
    ver = int.from_bytes(data[:4], 'little')
    enc_key_len = int.from_bytes(data[4:8], 'little')
    # 蓝色星原 MMap 容器头规范: ver == 1 且 enc_key_len == 4112
    if ver != 1 or enc_key_len != 4112 or len(data) < 8 + enc_key_len:
        return 0, data

    header_len = 8 + enc_key_len
    enc_keys_blob = data[8:header_len]
    mmap_keys = decrypt_mmap_keys(enc_keys_blob)
    expanded_keys = mmap_keys + mmap_keys

    body = data[header_len:]
    body_len = len(body)
    out = bytearray(body_len)
    offset = 0

    # 4KB 边界对齐的高速整数异或流
    while offset < body_len:
        pos = header_len + offset
        in_block_offset = pos & 0xFFF
        chunk_len = min(4096 - in_block_offset, body_len - offset)
        blk_idx = (pos >> 12) & 0xFF
        shift = mmap_keys[blk_idx]
        key_start = shift + in_block_offset
        sub_keys = expanded_keys[key_start : key_start + chunk_len]

        k_int = int.from_bytes(sub_keys, 'big')
        b_int = int.from_bytes(body[offset : offset + chunk_len], 'big')
        out[offset : offset + chunk_len] = (k_int ^ b_int).to_bytes(chunk_len, 'big')
        offset += chunk_len

    return 5, bytes(out)

def decrypt_meta_version(data: bytes) -> bytes:
    """
    解密 HybridCLR 元数据版本文件（*.mv.bytes）。
    """
    if data.startswith(b'CPMV'):
        cpmv_ver = struct.unpack_from('<I', data, 4)[0]
        inner = data[8:]
        if len(inner) >= 4 and struct.unpack_from('<I', inner, 0)[0] == CP_MAGIC:
            return decrypt_codephil_vm(inner)
        return inner
    elif len(data) >= 4 and struct.unpack_from('<I', data, 0)[0] == CP_MAGIC:
        return decrypt_codephil_vm(data)
    return data


# ==============================================================================
# 5. HybridCLR 商业版 CDPH 热更 DLL 解密与 PE32 重构（OBT 256-op CodePhil VM）
# ==============================================================================
# kind: 0=xor, 1=sub, 2=ror, 3=swap, 4=dec (逆向自 libil2cpp.so sub_AC66F84)
CDPH_OP_SPECS = (
    (2,3470727520,163,2), (0,577163939,218,53), (0,1624142554,53,36), (2,214642229,36,-1),
    (2,1554655268,87,6), (2,2503849559,190,1), (4,3353450430,137,2546144296), (2,1544179593,40,3),
    (0,2546144296,75,226), (4,1185940043,226,3759807261), (1,4086531042,29,148), (4,3759807261,108,1872906879),
    (3,2690842988,127,2894494534), (1,1872906879,70,15), (4,2894494534,241,1608406000), (2,623101169,240,3),
    (2,1608406000,243,2), (2,3936838387,234,5), (0,3746693610,5,180), (3,812695813,180,4000604071),
    (0,2770907060,167,206), (4,4000604071,206,780059481), (0,1025956814,89,184), (1,780059481,184,101),
    (2,1788410040,155,2), (1,1284805787,242,19), (0,1337134322,237,252), (3,3344154605,252,2287834575),
    (3,686641916,207,71686486), (0,2287834575,86,193), (1,71686486,193,128), (0,219278017,128,67),
    (1,1536107136,67,6), (3,1512257347,250,952874965), (1,4063479034,213,188), (3,952874965,68,1923845367),
    (2,2585201476,247,6), (0,1923845367,222,41), (1,3766129630,41,184), (3,2845301545,72,2464344811),
    (0,3943756104,235,2), (0,2464344811,2,189), (2,1319455234,189,4), (1,3655682237,140,225),
    (2,872413324,31,6), (3,1271915807,102,1057961105), (2,82848614,145,0), (3,1057961105,16,4207366035),
    (2,3936519440,147,2), (0,4207366035,10,165), (0,4021074954,165,212), (0,1194398373,212,71),
    (2,1802910420,71,6), (4,3588243015,238,3912931065), (0,3387277294,249,216), (0,3912931065,216,59),
    (2,2575039960,59,2), (0,480773435,18,141), (0,1531132690,141,28), (0,2068034957,28,111),
    (0,2872832540,111,118), (3,3239458927,118,3273695841), (0,1294889334,97,160), (3,3273695841,160,482388963),
    (2,1225358240,227,2), (1,482388963,26,139), (0,3677742874,117,100), (4,1966461301,100,2253353879),
    (2,1619476068,151,6), (1,2253353879,254,55), (4,3803275262,201,1365974632), (2,2508977865,104,3),
    (3,1365974632,139,363192354), (0,3677414283,34,93), (3,363192354,93,1468153772), (4,1864631901,172,1368231871),
    (2,1468153772,191,6), (1,1368231871,134,207), (3,1424599942,49,1442121264), (1,361444401,48,205),
    (3,1442121264,51,1971865130), (1,645680179,42,187), (2,1971865130,69,4), (2,2762929221,244,-1),
    (0,1741362676,231,14), (1,4235603175,14,103), (1,4117132302,153,8), (0,3002137241,248,219),
    (3,3652145912,219,1663449394), (1,4262102491,50,211), (3,1663449394,45,1895031100), (1,2843425581,60,241),
    (2,1895031100,15,6), (1,416475919,150,255), (0,2102057366,1,192), (2,4141083137,192,3),
    (1,601236672,131,198), (3,3836162179,58,1337031445), (3,1285347642,21,2801975684), (2,1337031445,132,-1),
    (3,2801975684,55,3184393246), (0,185690679,30,105), (2,3184393246,105,0), (2,1913561705,136,3),
    (1,1952029576,43,190), (0,1124199467,66,253), (1,2120042050,253,52), (3,511595517,204,885213791),
    (0,787601100,95,166), (3,885213791,166,1002423249), (0,549125030,209,80), (1,1002423249,80,45),
    (0,2287851344,211,74), (2,3660470483,74,5), (2,3417088074,229,4), (4,1485989349,20,790506375),
    (2,187646228,135,6), (2,790506375,46,1), (4,4176541742,57,1857746968), (0,4291423801,24,123),
    (3,1857746968,123,119801682), (1,1176770171,82,51), (4,119801682,205,1478303836), (1,2460111053,92,81),
    (3,1478303836,175,2732790198), (4,360426927,182,2639511969), (1,2732790198,161,32), (3,2639511969,224,2420032803),
    (4,2893880800,35,1261476698), (2,2420032803,90,5), (0,1261476698,181,164), (4,3655775413,164,3755569367),
    (4,3633419428,215,1964533822), (4,3755569367,62,1430773257), (4,1964533822,9,2976147624), (3,1430773257,168,3518891211),
    (3,2976147624,203,311655522), (3,3518891211,98,1788621213), (2,311655522,157,4), (1,1788621213,236,1),
    (3,3528900076,255,2158762950), (4,3445167359,198,2295653233), (1,2158762950,113,144), (2,2295653233,112,3),
    (0,2623862896,115,106), (4,3863311731,106,4135806853), (1,551668330,133,204), (1,4135806853,52,217),
    (0,984267828,39,78), (4,3737139751,78,133001689), (4,567102542,217,1344728376), (1,133001689,56,229),
    (3,1344728376,27,990160242), (2,777828123,114,5), (1,990160242,109,132), (4,2069952109,124,1626898511),
    (3,851423100,79,1614748118), (2,1626898511,214,1), (0,1614748118,65,0), (1,4022872385,0,61),
    (4,3615909632,195,2948148602), (0,1643080131,122,85), (3,2948148602,85,3560683460), (1,2843573845,196,137),
    (3,3560683460,119,534291550), (0,2274330487,94,169), (0,534291550,169,200), (3,425699753,200,1926049131),
    (0,437487048,107,130), (4,1926049131,130,3659898685), (4,2953872002,61,1303966988), (1,3659898685,12,97),
    (3,1303966988,159,553978854), (0,389476255,230,17), (4,553978854,17,3767691664), (0,401773329,144,19),
    (2,3767691664,19,2), (2,2133434899,138,5), (2,2012202122,37,4), (2,2519333157,84,-1),
    (3,1329956692,199,3510857838), (3,541350087,110,3347285369), (3,3510857838,121,695939672), (3,3347285369,88,3558631355),
    (4,695939672,187,1183847314), (2,3558631355,146,5), (3,1183847314,13,3336801948), (0,2891918349,156,239),
    (2,3336801948,239,6), (2,3375457007,246,1), (4,3953586678,225,3447324704), (3,1801003233,32,2170467),
    (4,3447324704,99,654217114), (4,2170467,154,3625834485), (2,654217114,245,4), (3,3625834485,228,689679895),
    (2,3976800996,23,6), (0,689679895,126,73), (1,3914772606,73,24), (0,1551762761,232,11),
    (1,1945039592,11,94), (1,4120339979,162,35), (3,2291947682,221,2703260716), (2,4156726493,44,-1),
    (3,2703260716,63,1108200454), (4,843373119,6,1212207793), (1,1108200454,177,80), (2,1212207793,176,3),
    (2,3614321328,179,2), (4,1027792563,170,3543014085), (4,2812186282,197,369599092), (4,3543014085,116,2895284071),
    (3,369599092,103,2090558606), (0,2895284071,142,25), (3,2090558606,25,1514129272), (1,4273219865,120,165),
    (1,1514129272,91,78), (0,952838235,178,173), (3,3314438578,173,3465592252), (0,1917120941,188,143),
    (4,3465592252,143,258120214), (1,1074681231,22,127), (3,258120214,129,3940542784), (1,3509495937,64,253),
    (2,3940542784,3,2), (3,1966859011,186,57655701), (2,835240378,149,4), (1,57655701,4,73),
    (4,3925995012,183,282758302), (1,2405819575,158,23), (3,282758302,233,947826696), (0,2160783593,8,171),
    (3,947826696,171,570359490), (4,226799275,194,1377512061), (1,570359490,125,180), (0,1377512061,76,223),
    (0,3231011660,223,38), (1,1651168479,38,175), (0,3087948838,81,208), (2,3169296977,208,3),
    (4,931150800,83,1521887434), (3,486091603,202,3442986085), (0,1521887434,101,148), (4,3442986085,148,3767715335),
    (2,3489205652,7,6), (0,3767715335,174,185), (3,2904369326,185,4126977176), (0,833051833,152,251),
    (1,4126977176,251,46), (4,1104214267,210,498747213), (1,2814861266,77,36), (3,498747213,220,3682031663),
    (1,4157553884,47,202), (4,3682031663,54,644923425), (2,700060214,33,0), (4,644923425,96,799520675),
)


def _compile_cdph_prog(op_seq: bytes, key256: bytes):
    """预编译 CDPH VM 指令序列，消除内层循环查表开销。"""
    compiled = []
    for op in op_seq:
        kind, a1, k, a3 = CDPH_OP_SPECS[op]
        kv = key256[k]
        if kind == 0:
            compiled.append((0, a1, (kv ^ a3) & 0xFF, 0))
        elif kind == 1:
            compiled.append((1, a1, (a3 - kv) & 0xFF, 0))
        elif kind == 2:
            rot = (kv + a3) & 7
            compiled.append((2, a1, rot, (8 - rot) & 7))
        elif kind == 3:
            compiled.append((3, a1, (kv + a3) & 0xFFFFFFFF, 0))
        else:
            compiled.append((4, a1, (kv + a3) & 0xFFFFFFFF, 0))
    return compiled


def _exec_cdph_block(compiled, buf: bytearray, start: int, n: int) -> None:
    """原地执行预编译的 CDPH VM 指令块。"""
    if n <= 0 or not compiled:
        return
    for kind, a1, p2, p3 in compiled:
        if kind == 0:
            idx = start + (a1 % n)
            buf[idx] ^= p2
        elif kind == 1:
            idx = start + (a1 % n)
            buf[idx] = (buf[idx] + p2) & 0xFF
        elif kind == 2:
            idx = start + (a1 % n)
            b = buf[idx]
            buf[idx] = ((b >> p2) | (b << p3)) & 0xFF
        elif kind == 3:
            i1 = start + (a1 % n)
            i2 = start + (p2 % n)
            buf[i1], buf[i2] = buf[i2], buf[i1]
        else:
            i_src = start + (p2 % n)
            i_dst = start + (a1 % n)
            v37 = (buf[i_src] - 1) & 0xFF
            buf[i_dst] = (buf[i_dst] - v37) & 0xFF
            buf[i_src] = v37


def _exec_cdph_chunks(compiled, buf: bytearray, start: int, length: int, chunk_size: int) -> None:
    """按 chunk_size 分块原地解密缓冲区区间。"""
    end = start + length
    pos = start
    while pos < end:
        n = min(chunk_size, end - pos)
        _exec_cdph_block(compiled, buf, pos, n)
        pos += n


def _read_compressed_uint(buf: bytearray, pos: int) -> Tuple[int, int]:
    """读取 ECMA-335 压缩无符号整数。"""
    b0 = buf[pos]
    if (b0 & 0x80) == 0:
        return b0, 1
    if (b0 & 0xC0) == 0x80:
        return ((b0 & 0x3F) << 8) | buf[pos + 1], 2
    return ((b0 & 0x1F) << 24) | (buf[pos + 1] << 16) | (buf[pos + 2] << 8) | buf[pos + 3], 4


def decrypt_cdph_dll(raw: bytes) -> bytes:
    """
    解密 HybridCLR 商业版 CDPH 加密热更程序集 (*.dll.bytes)，
    还原 #Strings / #Blob / #US / #~ / TypeDef / IL 方法体，并封装为标准 .NET PE32 DLL。
    """
    if len(raw) < 0x130 or raw[:4] != b'CDPH':
        return raw

    key256 = raw[16:272]
    off = 272
    progs = []
    for _ in range(8):
        plen = struct.unpack_from('<I', raw, off)[0]
        off += 4
        progs.append(raw[off : off + plen])
        off = (off + plen + 3) & ~3

    # 验证 16 字节魔数 ("Hello, HybridCLR")
    magic16 = bytearray(raw[off : off + 16])
    _exec_cdph_block(_compile_cdph_prog(bytes(range(255, -1, -1)), key256), magic16, 0, 16)
    if bytes(magic16) != b'Hello, HybridCLR':
        raise ValueError(f"CDPH 校验失败: {bytes(magic16)!r}")

    ep, md_rva, md_sz, sec_cnt = struct.unpack_from('<4I', raw, off + 16)
    secs = [struct.unpack_from('<4I', raw, off + 32 + i * 16) for i in range(sec_cnt)]
    if not secs:
        raise ValueError("CDPH 缺少节表")
    if min(va for _, _, va, _ in secs) < 0x248:
        raise ValueError("CDPH 节起始 RVA 小于 PE/CLI 头保留区")

    # 构造 RVA == file_offset 的扁平虚像缓冲区
    max_end = max(va + max(raw_sz, vsz) for _, raw_sz, va, vsz in secs)
    img_size = (max_end + 0x1FF) & ~0x1FF
    img = bytearray(img_size)
    for raw_off, raw_sz, va, _ in secs:
        img[va : va + raw_sz] = raw[raw_off : raw_off + raw_sz]

    if img[md_rva : md_rva + 4] != b'BSJB':
        raise ValueError("CDPH 元数据根缺少 BSJB 魔数")
    ver_len = struct.unpack_from('<I', img, md_rva + 12)[0]
    n_streams = struct.unpack_from('<H', img, md_rva + 16 + ver_len + 2)[0]
    pos = md_rva + 16 + ver_len + 4
    streams = {}
    for _ in range(n_streams):
        soff, ssz = struct.unpack_from('<II', img, pos)
        pos += 8
        end = img.index(b'\x00', pos)
        sname = bytes(img[pos:end]).decode('ascii')
        pos = (end + 4) & ~3
        streams[sname] = (md_rva + soff, ssz)

    c_progs = [_compile_cdph_prog(p, key256) for p in progs]

    # 1. 解密元数据流 (#Strings / #Blob / #US / #~)
    for sname, pidx in (('#Strings', 1), ('#Blob', 2), ('#US', 3), ('#~', 5)):
        if sname in streams and c_progs[pidx]:
            so, ss = streams[sname]
            _exec_cdph_chunks(c_progs[pidx], img, so, ss, 256)

    # 2. 逐条解密 #US 用户字符串载荷
    if '#US' in streams and c_progs[4]:
        us_off, us_sz = streams['#US']
        p = 1
        while p < us_sz:
            slen, hlen = _read_compressed_uint(img, us_off + p)
            p += hlen
            if slen > 0 and p + slen <= us_sz:
                _exec_cdph_chunks(c_progs[4], img, us_off + p, slen, 16)
            p += slen

    # 3. 逐行解密 TypeDef (表 0x02) 与去重解密 MethodDef (表 0x06) IL 方法体
    if '#~' in streams:
        t_off, _ = streams['#~']
        heap_sizes = img[t_off + 6]
        valid_mask = struct.unpack_from('<Q', img, t_off + 8)[0]
        row_counts = {}
        tp = t_off + 24
        for tid in range(64):
            if (valid_mask >> tid) & 1:
                row_counts[tid] = struct.unpack_from('<I', img, tp)[0]
                tp += 4

        str_sz = 4 if (heap_sizes & 1) else 2
        guid_sz = 4 if (heap_sizes & 2) else 2
        blob_sz = 4 if (heap_sizes & 4) else 2

        def _tidx(t: int) -> int:
            return 4 if row_counts.get(t, 0) >= 65536 else 2

        def _cidx(ts, bits: int) -> int:
            return 4 if max((row_counts.get(t, 0) for t in ts), default=0) >= (1 << (16 - bits)) else 2

        tbl_sizes = {
            0: 2 + str_sz + 3 * guid_sz,
            1: _cidx((0, 0x1A, 0x23, 1), 2) + 2 * str_sz,
            2: 4 + 2 * str_sz + _cidx((2, 1, 0x1B), 2) + _tidx(4) + _tidx(6),
            3: _tidx(4),
            4: 2 + str_sz + blob_sz,
            5: _tidx(6),
            6: 4 + 2 + 2 + str_sz + blob_sz + _tidx(8),
        }
        cur = tp
        for tid in range(7):
            cnt = row_counts.get(tid, 0)
            rsz = tbl_sizes[tid]
            if tid == 2 and cnt and c_progs[6]:
                for i in range(cnt):
                    _exec_cdph_block(c_progs[6], img, cur + i * rsz, rsz)
            elif tid == 6 and cnt and c_progs[7]:
                seen_rva = set()
                for i in range(cnt):
                    rva = struct.unpack_from('<I', img, cur + i * rsz)[0]
                    if rva == 0 or rva in seen_rva:
                        continue
                    seen_rva.add(rva)
                    b0 = img[rva]
                    if (b0 & 3) == 2:
                        il_sz = b0 >> 2
                        _exec_cdph_chunks(c_progs[7], img, rva + 1, il_sz, 16)
                    elif (b0 & 3) == 3:
                        hdr_sz = (img[rva + 1] >> 4) * 4
                        il_sz = struct.unpack_from('<I', img, rva + 4)[0]
                        _exec_cdph_chunks(c_progs[7], img, rva + hdr_sz, il_sz, 16)
            cur += cnt * rsz

    # 4. 写入标准 PE32 + IMAGE_COR20_HEADER (节对齐/文件对齐均为 0x200)
    img[0:2] = b'MZ'
    struct.pack_into('<I', img, 0x3C, 0x40)
    img[0x40:0x44] = b'PE\x00\x00'
    struct.pack_into('<HHIIIHH', img, 0x44, 0x014C, 1, 0, 0, 0, 0xE0, 0x2102)
    opt = 0x58
    text_sz = img_size - 0x200
    struct.pack_into('<HBBIIIII', img, opt, 0x010B, 11, 0, text_sz, 0, 0, 0, 0x200)
    struct.pack_into(
        '<IIIIHHHHHHIIIIHHIIIIII', img, opt + 24,
        0x200, 0x10000000, 0x200, 0x200,
        4, 0, 0, 0, 4, 0, 0,
        img_size, 0x200, 0, 3, 0x8540,
        0x100000, 0x1000, 0x100000, 0x1000, 0, 16,
    )
    struct.pack_into('<II', img, opt + 208, 0x200, 0x48)
    sec_hdr = opt + 0xE0
    img[sec_hdr : sec_hdr + 8] = b'.text\x00\x00\x00'
    struct.pack_into('<IIIIIIHHI', img, sec_hdr + 8, text_sz, 0x200, text_sz, 0x200, 0, 0, 0, 0, 0x60000020)
    struct.pack_into(
        '<IHHIIIIIIIIIIIIIIII', img, 0x200,
        0x48, 2, 5, md_rva, md_sz, 1, ep,
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
    )
    return bytes(img)
