#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《忘却前夜》（Morimens）资产与 LuaT0 字节码离线解密模块。

包含两部分：
1. 团结引擎 UnityCN 块解密（`TuanjieArchiveDecryptor` / `decrypt_unitycn`）
2. `luascript_update.archive` 解包与 `LuaT0` 纯 Python + ARC4(C 扩展) 离线解密、
   opcode 重映射及标准 Lua 5.4 `.luac` 序列化
"""

from __future__ import annotations

import array
import os
import shutil
import struct
import warnings
from bisect import bisect_left
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import spookyhash
import UnityPy
from Crypto.Cipher import AES
from UnityPy.helpers import ArchiveStorageManager

from MorimensCommon import (
    LUASCRIPT_ARCHIVE_KEY,
    UNITY3D_SIGNATURE,
    UNITYCN_PASSWORD,
)

try:
    from Crypto.Cipher import ARC4 as _ARC4  # type: ignore
except ImportError:  # pragma: no cover
    try:
        from Cryptodome.Cipher import ARC4 as _ARC4  # type: ignore
    except ImportError:  # pragma: no cover
        _ARC4 = None


# ---- UnityCN (Tuanjie) 解密 -------------------------------------------------


def unitycn_key() -> bytes:
    h1, h2 = spookyhash.hash128_pair(UNITYCN_PASSWORD)
    return struct.pack("<QQ", h1, h2).hex()[:16].encode()


def _decrypt_key_aes(key: bytes, data: bytes, keybytes: bytes) -> bytes:
    enc = AES.new(keybytes, AES.MODE_ECB).encrypt(key)
    return bytes(x ^ y for x, y in zip(data, enc))


def _read_vector(reader):
    data = reader.read_bytes(0x10)
    key = reader.read_bytes(0x10)
    reader.Position += 1
    return data, key


class TuanjieArchiveDecryptor:
    """团结引擎 UnityCN：加密头后多 8 字节 padding。"""

    substitute: bytes = bytes(0x10)

    def __init__(self, reader):
        self.unknown_1 = reader.read_u_int()
        self.data, self.key = _read_vector(reader)
        self.data_sig, self.key_sig = _read_vector(reader)
        reader.Position += 8
        keybytes = ArchiveStorageManager.DECRYPT_KEY
        sig = _decrypt_key_aes(self.key_sig, self.data_sig, keybytes)
        if sig != UNITY3D_SIGNATURE:
            raise LookupError(f"UnityCN 签名不匹配: {sig!r}")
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


def install_unitycn() -> bytes:
    key = unitycn_key()
    warnings.filterwarnings("ignore", category=UserWarning, module="UnityPy")
    UnityPy.set_assetbundle_decrypt_key(key)
    ArchiveStorageManager.DECRYPT_KEY = key
    ArchiveStorageManager.ArchiveStorageDecryptor = TuanjieArchiveDecryptor
    return key


def decrypt_unitycn(src: Path, dst: Path, move_src: bool = True) -> str:
    """解密 UnityCN AssetBundle，返回 unitycn / skip / raw。"""
    with src.open("rb") as f:
        magic = f.read(7)
    if magic != b"UnityFS":
        if src != dst:
            dst.parent.mkdir(parents=True, exist_ok=True)
            if dst.exists():
                dst.unlink()
            if move_src:
                src.replace(dst)
            else:
                shutil.copy2(src, dst)
        return "raw"

    install_unitycn()
    env = UnityPy.load(str(src))
    if getattr(env.file, "decryptor", None) is None:
        if src != dst:
            dst.parent.mkdir(parents=True, exist_ok=True)
            if dst.exists():
                dst.unlink()
            if move_src:
                src.replace(dst)
            else:
                shutil.copy2(src, dst)
        return "skip"

    data = env.file.save()
    dst.parent.mkdir(parents=True, exist_ok=True)
    tmp = dst.with_name(dst.name + ".dec.tmp")
    tmp.write_bytes(data)
    tmp.replace(dst)
    if move_src and src != dst and src.exists():
        src.unlink(missing_ok=True)
    return "unitycn"


def _decrypt_process_init() -> None:
    """子进程重定向 stdout/stderr，避免 UnityPy 输出打乱 Rich 进度条。"""
    try:
        dn = os.open(os.devnull, os.O_WRONLY)
        os.dup2(dn, 1)
        os.dup2(dn, 2)
        os.close(dn)
    except OSError:
        pass
    install_unitycn()


def _decrypt_process_job(src: str, dst: str) -> str:
    return decrypt_unitycn(Path(src), Path(dst))


# ---- luascript_update.archive 解包 ------------------------------------------


def _read_u7(data: bytes, pos: int) -> Tuple[int, int]:
    result = 0
    shift = 0
    while True:
        b = data[pos]
        pos += 1
        result |= (b & 0x7F) << shift
        if not (b & 0x80):
            return result, pos
        shift += 7
        if shift > 35:
            raise ValueError("archive 7-bit varint 溢出")


def _read_enc_str(data: bytes, pos: int, key: bytes) -> Tuple[str, int]:
    length, pos = _read_u7(data, pos)
    raw = data[pos : pos + length]
    if len(raw) != length:
        raise EOFError("archive 索引截断")
    pos += length
    klen = len(key)
    dec = bytes(c ^ key[i % klen] for i, c in enumerate(raw))
    return dec.decode("utf-8", "replace"), pos


def parse_luascript_archive(data: bytes) -> Tuple[str, List[Tuple[str, int, int]]]:
    """解析 ResourceManager FileSystemByArchive（luascript_update.archive）。"""
    size = len(data)
    if size < 8:
        raise ValueError("archive 文件过短")
    v36, v40 = struct.unpack_from("<ii", data, size - 8)
    pos = size - 8 - v36
    if pos < 0 or v40 < 0:
        raise ValueError("archive 尾表头非法")
    root_len, pos = _read_u7(data, pos)
    root = data[pos : pos + root_len].decode("utf-8", "replace")
    pos += root_len
    entries: List[Tuple[str, int, int]] = []
    offset = 0
    for _ in range(v40):
        name, pos = _read_enc_str(data, pos, LUASCRIPT_ARCHIVE_KEY)
        length, pos = _read_u7(data, pos)
        entries.append((name, offset, length))
        offset += length
    return root, entries


def extract_luascript_archive(data: bytes, prefix: str = "local/") -> Dict[str, bytes]:
    """从 luascript_update.archive 内存提取 `{rel_path: raw_bytes}`。"""
    root, entries = parse_luascript_archive(data)
    base_prefix = prefix.strip("/")
    if root:
        root_clean = root.strip("/\\").replace("\\", "/")
        base_prefix = f"{base_prefix}/{root_clean}" if base_prefix else root_clean
    out: Dict[str, bytes] = {}
    for name, off, length in entries:
        rel = name.replace("\\", "/").lstrip("/")
        if base_prefix:
            rel = f"{base_prefix}/{rel}"
        out[rel] = data[off : off + length]
    return out


# ---- LuaT0 离线解密与 .luac 序列化 ------------------------------------------

LUAT0_PREFIX = b"\x1bLuaT0\x01\x01\x19\x93\r\n\x1a\n\x04\x08\x08"
LUAT0_HDR_SIZE = 33
LUAT0_RSA_SIZE = 128
LUAC_STD_HEADER = (
    b"\x1bLua\x54\x00\x19\x93\r\n\x1a\n\x04\x08\x08"
    + struct.pack("<qd", 0x5678, 370.5)
)

# 0..53 原样映射；54 为入口前置伪指令（剥除）；55..83 顺次左移 1 位映射到标准 Lua 5.4 (54..82)
OP_MAP: Tuple[int, ...] = tuple(range(54)) + (-1,) + tuple(range(54, 83))

_LUAT0_CONST_NIL = 0x00
_LUAT0_CONST_FALSE = 0x01
_LUAT0_CONST_TRUE = 0x11
_LUAT0_CONST_INT = 0x03
_LUAT0_CONST_FLOAT = 0x13
_LUAT0_CONST_SHORT_STR = 0x04
_LUAT0_CONST_LONG_STR = 0x14

_STR_KEY_PREFIX = b"\x00\x00\x00\x00\x00\x00"


def _arc4_decrypt_py(key: bytes, data: bytes) -> bytes:
    s = list(range(256))
    j = 0
    klen = len(key)
    for i in range(256):
        j = (j + s[i] + key[i % klen]) & 0xFF
        s[i], s[j] = s[j], s[i]
    out = bytearray(len(data))
    i = 0
    j = 0
    for idx, ch in enumerate(data):
        i = (i + 1) & 0xFF
        j = (j + s[i]) & 0xFF
        s[i], s[j] = s[j], s[i]
        out[idx] = ch ^ s[(s[i] + s[j]) & 0xFF]
    return bytes(out)


def _arc4_decrypt(key: bytes, data: bytes) -> bytes:
    if not data:
        return b""
    if _ARC4 is not None:
        return _ARC4.new(key).decrypt(data)
    return _arc4_decrypt_py(key, data)


_STR_KEYS: Tuple[bytes, ...] = tuple(
    b"" if m == 0 else (_STR_KEY_PREFIX + bytes((m, m + 1))) for m in range(0xFE)
)


def decrypt_t0_string(buf: bytes) -> bytes:
    m = len(buf) % 0xFE
    if m == 0:
        return buf
    return _arc4_decrypt(_STR_KEYS[m], buf)


def decrypt_t0_code(linedefined: int, raw_code: bytes) -> bytes:
    if len(raw_code) <= 4:
        return raw_code
    seed = ((linedefined & 0xFFFFFFFF) % 0xFFF1) + 15
    key = _STR_KEY_PREFIX + bytes((seed & 0xFF, (seed >> 8) & 0xFF))
    return raw_code[:4] + _arc4_decrypt(key, raw_code[4:])


def _encode_uvar(x: int) -> bytes:
    if x == 0:
        return b"\x80"
    parts = bytearray()
    while x:
        parts.append(x & 0x7F)
        x >>= 7
    parts.reverse()
    parts[-1] |= 0x80
    return bytes(parts)


_VARINT_CACHE: Tuple[bytes, ...] = tuple(_encode_uvar(i) for i in range(16384))


def _wsize(out: bytearray, x: int) -> None:
    if 0 <= x < 16384:
        out.extend(_VARINT_CACHE[x])
    else:
        out.extend(_encode_uvar(x))


def _wstring(out: bytearray, s: Optional[bytes]) -> None:
    if s is None:
        out.append(0x80)
        return
    _wsize(out, len(s) + 1)
    if s:
        out.extend(s)


@dataclass(slots=True)
class PNode:
    source: Optional[bytes]
    linedefined: int
    lastlinedefined: int
    numparams: int
    is_vararg: int
    maxstacksize: int
    code: array.array
    consts: List[Tuple[int, Any]]
    upvalues: List[Tuple[int, int, int]]
    protos: List["PNode"]
    lineinfo: bytes
    abslineinfo: List[Tuple[int, int]]
    locvars: List[Tuple[Optional[bytes], int, int]]
    upnames: List[Optional[bytes]]
    top_sizeupvalues: int = 0
    _insns_cache: Optional[int] = field(default=None, repr=False)

    def total_insns(self) -> int:
        if self._insns_cache is not None:
            return self._insns_cache
        total = len(self.code)
        for sub in self.protos:
            total += sub.total_insns()
        self._insns_cache = total
        return total


def _read_uvar(buf: bytes, pos: int) -> Tuple[int, int]:
    x = 0
    while True:
        b = buf[pos]
        pos += 1
        x = (x << 7) | (b & 0x7F)
        if b & 0x80:
            return x, pos


def _read_str(buf: bytes, pos: int) -> Tuple[Optional[bytes], int]:
    n, pos = _read_uvar(buf, pos)
    if n == 0:
        return None, pos
    slen = n - 1
    end = pos + slen
    if end > len(buf):
        raise EOFError("LuaT0 字符串越界")
    raw = buf[pos:end]
    return decrypt_t0_string(raw), end


def _parse_t0_proto(
    buf: bytes, pos: int, parent_src: Optional[bytes], depth: int
) -> Tuple[PNode, int]:
    if depth > 64:
        raise ValueError("LuaT0 Proto 嵌套深度超限")

    src, pos = _read_str(buf, pos)
    if src is None and parent_src is not None:
        src = parent_src

    linedef, pos = _read_uvar(buf, pos)
    lastlinedef, pos = _read_uvar(buf, pos)
    numparams = buf[pos]
    is_vararg = buf[pos + 1]
    maxstack = buf[pos + 2]
    pos += 3

    sizecode, pos = _read_uvar(buf, pos)
    code_end = pos + sizecode * 4
    if code_end > len(buf):
        raise EOFError("LuaT0 code 段越界")
    dec_raw = decrypt_t0_code(linedef, buf[pos:code_end])
    pos = code_end
    code_arr = array.array("I")
    code_arr.frombytes(dec_raw)

    sizek, pos = _read_uvar(buf, pos)
    consts: List[Tuple[int, Any]] = []
    for _ in range(sizek):
        t = buf[pos]
        pos += 1
        if t in (_LUAT0_CONST_NIL, _LUAT0_CONST_FALSE, _LUAT0_CONST_TRUE):
            consts.append((t, None))
        elif t == _LUAT0_CONST_INT:
            consts.append((t, buf[pos : pos + 8]))
            if pos + 8 > len(buf):
                raise EOFError("LuaT0 int 常量越界")
            pos += 8
        elif t == _LUAT0_CONST_FLOAT:
            consts.append((t, buf[pos : pos + 8]))
            if pos + 8 > len(buf):
                raise EOFError("LuaT0 float 常量越界")
            pos += 8
        elif t in (_LUAT0_CONST_SHORT_STR, _LUAT0_CONST_LONG_STR):
            s, pos = _read_str(buf, pos)
            consts.append((t, s if s is not None else b""))
        else:
            raise ValueError(f"LuaT0 未知常量类型 tag={t:#x} pos={pos - 1}")

    sizeup, pos = _read_uvar(buf, pos)
    up_end = pos + sizeup * 3
    if up_end > len(buf):
        raise EOFError("LuaT0 upvalues 越界")
    upvalues = [(buf[pos + i * 3], buf[pos + i * 3 + 1], buf[pos + i * 3 + 2]) for i in range(sizeup)]
    pos = up_end

    sizep, pos = _read_uvar(buf, pos)
    protos: List[PNode] = []
    pass_src = src if src else None
    for _ in range(sizep):
        sub, pos = _parse_t0_proto(buf, pos, pass_src, depth + 1)
        protos.append(sub)

    sizeline, pos = _read_uvar(buf, pos)
    line_end = pos + sizeline
    if line_end > len(buf):
        raise EOFError("LuaT0 lineinfo 越界")
    lineinfo = buf[pos:line_end]
    pos = line_end

    sizeabs, pos = _read_uvar(buf, pos)
    absline: List[Tuple[int, int]] = []
    for _ in range(sizeabs):
        pc, pos = _read_uvar(buf, pos)
        ln, pos = _read_uvar(buf, pos)
        absline.append((pc, ln))

    sizeloc, pos = _read_uvar(buf, pos)
    locvars: List[Tuple[Optional[bytes], int, int]] = []
    for _ in range(sizeloc):
        nm, pos = _read_str(buf, pos)
        sp, pos = _read_uvar(buf, pos)
        ep, pos = _read_uvar(buf, pos)
        locvars.append((nm, sp, ep))

    nupnames, pos = _read_uvar(buf, pos)
    upnames: List[Optional[bytes]] = []
    for _ in range(nupnames):
        nm, pos = _read_str(buf, pos)
        upnames.append(nm)

    node = PNode(
        source=src,
        linedefined=linedef,
        lastlinedefined=lastlinedef,
        numparams=numparams,
        is_vararg=is_vararg,
        maxstacksize=maxstack,
        code=code_arr,
        consts=consts,
        upvalues=upvalues,
        protos=protos,
        lineinfo=lineinfo,
        abslineinfo=absline,
        locvars=locvars,
        upnames=upnames,
    )
    return node, pos


def parse_luat0(data: bytes, name: str = "<chunk>") -> PNode:
    if len(data) < LUAT0_HDR_SIZE + LUAT0_RSA_SIZE + 1:
        raise ValueError(f"{name}: 文件过短 ({len(data)})")
    if data[:17] != LUAT0_PREFIX:
        raise ValueError(f"{name}: 非标准 LuaT0 头")
    pos = LUAT0_HDR_SIZE + LUAT0_RSA_SIZE
    top_up = data[pos]
    pos += 1
    root, end_pos = _parse_t0_proto(data, pos, None, 0)
    if end_pos != len(data):
        raise ValueError(f"{name}: 解析后存在未消费尾字节 ({len(data) - end_pos})")
    root.top_sizeupvalues = top_up
    return root


def _get_sj(w: int) -> int:
    return ((w >> 7) & 0x1FFFFFF) - 0xFFFFFF


def _set_sj(w: int, sj: int) -> int:
    return (w & 0x7F) | (((sj + 0xFFFFFF) & 0x1FFFFFF) << 7)


def _get_bx(w: int) -> int:
    return (w >> 15) & 0x1FFFF


def _set_bx(w: int, bx: int) -> int:
    return (w & 0x7FFF) | ((bx & 0x1FFFF) << 15)


def convert_instructions(
    words: array.array, name: str = "<proto>"
) -> Tuple[array.array, Optional[List[int]]]:
    """剥离 op=54 伪指令、修正跳转 PC 并映射至标准 Lua 5.4 opcode。

    快速路径：若恰好仅 words[0] 为 op=54（常见情况），返回 keep=None 表示 PC 整体减 1。
    """
    n = len(words)
    if n == 0:
        return array.array("I"), []

    opmap = OP_MAP
    only_first_stripped = (words[0] & 0x7F) == 54
    keep: List[int] = []
    if only_first_stripped:
        for i in range(1, n):
            op = words[i] & 0x7F
            if op > 83:
                raise ValueError(f"{name}: unknown opcode {op}")
            if op == 54:
                only_first_stripped = False
                keep = [j for j in range(1, i)]
                break

    if not only_first_stripped:
        if not keep:
            for i in range(n):
                op = words[i] & 0x7F
                if op > 83:
                    raise ValueError(f"{name}: unknown opcode {op}")
                if opmap[op] < 0:
                    continue
                if (op == 19 or op == 79) and i + 1 < n and (words[i + 1] & 0x7F) == 83:
                    words[i] |= 1 << 15
                keep.append(i)
        else:
            start_i = len(keep) + 2
            for j in range(start_i, n):
                op = words[j] & 0x7F
                if op > 83:
                    raise ValueError(f"{name}: unknown opcode {op}")
                if opmap[op] >= 0:
                    keep.append(j)
            for idx in keep:
                op = words[idx] & 0x7F
                if (op == 19 or op == 79) and idx + 1 < n and (words[idx + 1] & 0x7F) == 83:
                    words[idx] |= 1 << 15

        out = array.array("I")
        for ni, i in enumerate(keep):
            w = words[i]
            op = w & 0x7F
            if op == 57:
                tgt = i + 1 + _get_sj(w)
                w = _set_sj(w, bisect_left(keep, tgt) - (ni + 1))
            elif op == 75:
                tgt = i + 2 + _get_bx(w)
                w = _set_bx(w, max(bisect_left(keep, tgt) - ni - 2, 0))
            elif op == 76:
                tgt = i + 1 + _get_bx(w)
                w = _set_bx(w, max(bisect_left(keep, tgt) - ni - 1, 0))
            elif op == 74 or op == 78:
                tgt = i + 1 - _get_bx(w)
                w = _set_bx(w, max(ni + 1 - bisect_left(keep, tgt), 0))
            out.append((w & 0xFFFFFF80) | opmap[op])
        return out, keep

    # 快速路径：keep == range(1, n)，即所有新 PC = 旧 PC - 1（最小 0）
    out = array.array("I")
    out_append = out.append
    for i in range(1, n):
        w = words[i]
        op = w & 0x7F
        if (op == 19 or op == 79) and i + 1 < n and (words[i + 1] & 0x7F) == 83:
            w |= 1 << 15
        if op == 57:
            tgt = i + 1 + _get_sj(w)
            ntgt = tgt - 1 if tgt > 1 else 0
            ni = i - 1
            w = _set_sj(w, ntgt - (ni + 1))
        elif op == 75:
            tgt = i + 2 + _get_bx(w)
            ntgt = tgt - 1 if tgt > 1 else 0
            ni = i - 1
            w = _set_bx(w, max(ntgt - ni - 2, 0))
        elif op == 76:
            tgt = i + 1 + _get_bx(w)
            ntgt = tgt - 1 if tgt > 1 else 0
            ni = i - 1
            w = _set_bx(w, max(ntgt - ni - 1, 0))
        elif op == 74 or op == 78:
            tgt = i + 1 - _get_bx(w)
            ntgt = tgt - 1 if tgt > 1 else 0
            ni = i - 1
            w = _set_bx(w, max(ni + 1 - ntgt, 0))
        out_append((w & 0xFFFFFF80) | opmap[op])
    return out, None


def _remap_pc_fast(pc: int, keep: Optional[List[int]]) -> int:
    if keep is None:
        return pc - 1 if pc > 1 else 0
    return bisect_left(keep, pc)


def _write_proto_std(out: bytearray, p: PNode, parent_src: Optional[bytes]) -> None:
    src = p.source if p.source else None
    if src is None or (parent_src is not None and src == parent_src):
        out.append(0x80)
    else:
        _wstring(out, src)
    _wsize(out, p.linedefined & 0xFFFFFFFF)
    _wsize(out, p.lastlinedefined & 0xFFFFFFFF)
    out.append(p.numparams & 0xFF)
    out.append(p.is_vararg & 0xFF)
    out.append(p.maxstacksize & 0xFF)

    sname = p.source.decode("utf-8", "replace") if p.source else "<proto>"
    out_words, keep = convert_instructions(p.code, sname)
    _wsize(out, len(out_words))
    if len(out_words):
        out.extend(out_words.tobytes())

    _wsize(out, len(p.consts))
    for t, val in p.consts:
        if t in (_LUAT0_CONST_NIL, _LUAT0_CONST_FALSE, _LUAT0_CONST_TRUE):
            out.append(t)
        elif t in (_LUAT0_CONST_INT, _LUAT0_CONST_FLOAT):
            out.append(t)
            out.extend(val)
        elif t in (_LUAT0_CONST_SHORT_STR, _LUAT0_CONST_LONG_STR):
            s: bytes = val
            out.append(4 if len(s) <= 40 else 20)
            _wstring(out, s)
        else:
            out.append(0)

    _wsize(out, len(p.upvalues))
    for instack, idx, kind in p.upvalues:
        out.append(instack & 0xFF)
        out.append(idx & 0xFF)
        out.append(kind & 0xFF)

    _wsize(out, len(p.protos))
    for sub in p.protos:
        _write_proto_std(out, sub, src)

    # lineinfo
    n_out = len(out_words)
    if keep is None:
        if len(p.lineinfo) >= len(p.code):
            li = p.lineinfo[1 : len(p.code)]
        else:
            li = p.lineinfo[1:] + b"\x00" * max(0, n_out - max(0, len(p.lineinfo) - 1))
    else:
        raw_li = p.lineinfo
        rlen = len(raw_li)
        li = bytes(raw_li[i] if i < rlen else 0 for i in keep)
    _wsize(out, len(li))
    if li:
        out.extend(li)

    # abslineinfo
    _wsize(out, len(p.abslineinfo))
    for pc, line in p.abslineinfo:
        _wsize(out, _remap_pc_fast(pc, keep) & 0xFFFFFFFF)
        _wsize(out, line & 0xFFFFFFFF)

    # locvars
    _wsize(out, len(p.locvars))
    for nm, sp, ep in p.locvars:
        _wstring(out, nm if nm is not None else b"")
        _wsize(out, _remap_pc_fast(sp, keep) & 0xFFFFFFFF)
        _wsize(out, _remap_pc_fast(ep, keep) & 0xFFFFFFFF)

    # upvalue names
    if p.upnames and any(nm for nm in p.upnames):
        _wsize(out, len(p.upvalues))
        for idx in range(len(p.upvalues)):
            nm = p.upnames[idx] if idx < len(p.upnames) else b""
            _wstring(out, nm if nm is not None else b"")
    else:
        out.append(0x80)


def build_luac(tree: PNode) -> bytes:
    out = bytearray(LUAC_STD_HEADER)
    top_up = max(tree.top_sizeupvalues, len(tree.upvalues))
    out.append(top_up & 0xFF)
    _write_proto_std(out, tree, None)
    return bytes(out)


def luat0_to_luac(data: bytes, name: str = "<chunk>") -> Tuple[bytes, int, PNode]:
    tree = parse_luat0(data, name)
    insns = tree.total_insns()
    luac = build_luac(tree)
    return luac, insns, tree


def proto_to_dict(p: PNode) -> Dict[str, Any]:
    """将解密后 Proto 转换为与旧 --jsonl 兼容的字典结构。"""
    consts_json: List[Dict[str, Any]] = []
    for t, val in p.consts:
        if t == _LUAT0_CONST_NIL:
            consts_json.append({"tt": t, "type": "nil"})
        elif t == _LUAT0_CONST_FALSE:
            consts_json.append({"tt": t, "type": "false"})
        elif t == _LUAT0_CONST_TRUE:
            consts_json.append({"tt": t, "type": "true"})
        elif t == _LUAT0_CONST_INT:
            ival = struct.unpack("<q", val)[0]
            consts_json.append({"tt": t, "type": "integer", "value": str(ival)})
        elif t == _LUAT0_CONST_FLOAT:
            fval = struct.unpack("<d", val)[0]
            consts_json.append({"tt": t, "type": "float", "value": fval})
        elif t in (_LUAT0_CONST_SHORT_STR, _LUAT0_CONST_LONG_STR):
            consts_json.append(
                {
                    "tt": t,
                    "type": "string",
                    "value": val.decode("utf-8", "replace"),
                }
            )
    upvals_json = [
        {
            "name": (
                p.upnames[i].decode("utf-8", "replace")
                if i < len(p.upnames) and p.upnames[i]
                else ""
            ),
            "instack": instack,
            "idx": idx,
            "kind": kind,
        }
        for i, (instack, idx, kind) in enumerate(p.upvalues)
    ]
    return {
        "numparams": p.numparams,
        "is_vararg": p.is_vararg,
        "maxstacksize": p.maxstacksize,
        "sizeupvalues": len(p.upvalues),
        "sizek": len(p.consts),
        "sizecode": len(p.code),
        "sizelineinfo": len(p.lineinfo),
        "sizep": len(p.protos),
        "sizelocvars": len(p.locvars),
        "sizeabslineinfo": len(p.abslineinfo),
        "linedefined": p.linedefined,
        "lastlinedefined": p.lastlinedefined,
        "codeHex": p.code.tobytes().hex(),
        "consts": consts_json,
        "upvalues": upvals_json,
        "lineinfoHex": p.lineinfo.hex(),
        "abslineinfo": [{"pc": pc, "line": ln} for pc, ln in p.abslineinfo],
        "locvars": [
            {
                "name": nm.decode("utf-8", "replace") if nm else "",
                "startpc": sp,
                "endpc": ep,
            }
            for nm, sp, ep in p.locvars
        ],
        "protos": [proto_to_dict(sub) for sub in p.protos],
        "source": p.source.decode("utf-8", "replace") if p.source else "",
    }
