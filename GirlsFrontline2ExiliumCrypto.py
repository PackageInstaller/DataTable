"""《少女前线2：追放》资产与 Lua 脚本解密工具。"""

from __future__ import annotations

import os
import re
import struct
from pathlib import Path

# UnityFS 已知明文前缀（16 字节），用于自推导每文件 16 字节 XOR 密钥
UNITYFS_KNOWN_PREFIX = b"UnityFS\x00\x00\x00\x00\x075.x."
UNITYFS_XOR_LEN = 0x8000  # 仅对前 32KB 做 XOR 加密

LUA_MAGIC = b"\x1bLua"
LUA_XOR_MAGIC = bytes(b ^ 0xFF for b in LUA_MAGIC)  # b"\xe4\xb3\x8a\x9e"


def decrypt_assetbundle(data: bytes) -> tuple[bytes, bool]:
    """
    解密 GF2 自定义 AssetBundle（前 0x8000 字节按 16 字节每文件密钥循环 XOR）。

    返回: (解密后的字节数据, 是否执行了解密)
    """
    if len(data) < 32:
        return data, False
    if data[:7] == b"UnityFS":
        return data, False

    # 自推导 16 字节每文件密钥
    key = bytes(data[i] ^ UNITYFS_KNOWN_PREFIX[i] for i in range(16))

    # 校验第 16..23 字节解密后是否为 "x\x002019." 或 "x\x00202"
    check = bytes(data[16 + i] ^ key[i] for i in range(8))
    if not (check[:2] == b"x\x00" and check[2:5] in (b"201", b"202")):
        return data, False

    buf = bytearray(data)
    limit = min(UNITYFS_XOR_LEN, len(buf))
    # 按 16 字节切片加速异或
    full_blocks = (limit // 16) * 16
    for off in range(0, full_blocks, 16):
        for j in range(16):
            buf[off + j] ^= key[j]
    for off in range(full_blocks, limit):
        buf[off] ^= key[off % 16]

    return bytes(buf), True


def decrypt_assetbundle_file_inplace(path: Path) -> bool:
    """
    就地解密磁盘上的 AssetBundle（仅读写前 0x8000 字节，避免大文件整包拷贝与内存暴涨）。

    返回: 是否执行了解密
    """
    with open(path, "r+b") as f:
        head = f.read(UNITYFS_XOR_LEN)
        if len(head) < 32 or head[:7] == b"UnityFS":
            return False
        dec_head, decrypted = decrypt_assetbundle(head)
        if not decrypted:
            return False
        f.seek(0)
        f.write(dec_head)
        return True


def decrypt_lua_bytecode(data: bytes) -> tuple[bytes, bool]:
    """
    解密 GF2 LuaScripts 字节码（标准 Lua 5.3 字节码整体按位取反 ^ 0xFF）。

    返回: (标准 Lua 5.3 字节码, 是否执行了解密)
    """
    if len(data) < 4:
        return data, False
    if data[:4] == LUA_MAGIC:
        return data, False
    if data[:4] == LUA_XOR_MAGIC:
        table = bytes(range(255, -1, -1))
        return data.translate(table), True
    return data, False


def extract_lua_source_path(luac_bytes: bytes, fallback_name: str) -> str:
    """
    从 Lua 5.3 字节码头部提取原始源文件路径并规范化为相对路径。
    Lua 5.3 头部固定 34 字节（含 1 字节 sizeupvalues），紧接 source 字符串长度与内容。
    """
    src = ""
    if len(luac_bytes) > 36 and luac_bytes[:5] == b"\x1bLuaS":
        slen = luac_bytes[34]
        if slen == 0xFF and len(luac_bytes) > 43:
            slen = int.from_bytes(luac_bytes[35:43], "little")
            start = 43
        else:
            start = 35
        if slen > 1 and start + slen - 1 <= len(luac_bytes):
            src = luac_bytes[start : start + slen - 1].decode("utf-8", errors="replace")

    if src:
        cleaned = src.lstrip("@").replace("\\", "/")
        # 提取 LuaScripts/src/ 之后的相对路径
        m = re.search(r"LuaScripts/src/(.+)$", cleaned, re.IGNORECASE)
        if m:
            rel = m.group(1)
        else:
            m2 = re.search(r"Assets/(.+)$", cleaned, re.IGNORECASE)
            rel = m2.group(1) if m2 else Path(cleaned).name
        rel = rel.lstrip("/")
        if not rel.endswith(".lua"):
            rel += ".lua"
        # 防止路径穿越
        parts = [p for p in rel.split("/") if p not in ("", ".", "..")]
        if parts:
            return os.path.join(*parts)

    stem = Path(fallback_name).stem
    return f"_unknown/{stem}.lua"


def _read_compressed_uint(buf: bytes | bytearray, pos: int) -> tuple[int, int]:
    b0 = buf[pos]
    if b0 < 0x80:
        return b0, pos + 1
    if b0 < 0xC0:
        return ((b0 & 0x3F) << 8) | buf[pos + 1], pos + 2
    return (
        ((b0 & 0x1F) << 24) | (buf[pos + 1] << 16) | (buf[pos + 2] << 8) | buf[pos + 3],
        pos + 4,
    )


def decrypt_hybridclr_dll(raw: bytes) -> tuple[bytes, int]:
    """
    解密 GF2 HybridCLR 热更 DLL 中的自定义加密 IL 方法体（逆向自 libil2cpp.so HiTransform::Transform）：
      v14 = local_var_count or 2
      v12 = exception_clause_count or 2
      val32 = (v14 * code_size * v12) & 0xFFFFFFFF
      val64 = int64(val32 | (val32 << 32))
      key = str(val64).encode("ascii")
      ilcodes[i] ^= key[i % len(key)]

    内置幂等检测（抽样校验方法尾字节是否为 0x2A ret），已解密或明文 DLL 不会重复异或。
    返回: (解密后的 DLL 字节, 解密的方法数)
    """
    if len(raw) < 0x100 or raw[:2] != b"MZ":
        return raw, 0

    data = bytearray(raw)
    pe_off = struct.unpack_from("<I", data, 0x3C)[0]
    if pe_off + 24 >= len(data) or data[pe_off : pe_off + 4] != b"PE\x00\x00":
        return raw, 0

    num_sec = struct.unpack_from("<H", data, pe_off + 6)[0]
    opt_sz = struct.unpack_from("<H", data, pe_off + 20)[0]
    sec_off = pe_off + 24 + opt_sz
    sections: list[tuple[int, int, int]] = []
    for i in range(num_sec):
        off = sec_off + i * 40
        if off + 40 > len(data):
            break
        vsize, vaddr, rsize, rptr = struct.unpack_from("<IIII", data, off + 8)
        sections.append((vaddr, max(vsize, rsize), rptr))

    def rva_to_off(rva: int) -> int | None:
        for va, vs, rp in sections:
            if va <= rva < va + vs:
                return rp + (rva - va)
        return None

    magic = struct.unpack_from("<H", data, pe_off + 24)[0]
    dd_off = pe_off + 24 + (112 if magic == 0x20B else 96)
    cli_rva = struct.unpack_from("<I", data, dd_off + 14 * 8)[0]
    if cli_rva == 0:
        return raw, 0
    cli_off = rva_to_off(cli_rva)
    if cli_off is None:
        return raw, 0
    meta_rva = struct.unpack_from("<I", data, cli_off + 8)[0]
    bsjb = rva_to_off(meta_rva)
    if bsjb is None or data[bsjb : bsjb + 4] != b"BSJB":
        return raw, 0

    ver_len = struct.unpack_from("<I", data, bsjb + 12)[0]
    num_streams = struct.unpack_from("<H", data, bsjb + 16 + ver_len + 2)[0]
    pos = bsjb + 16 + ver_len + 4
    streams: dict[str, tuple[int, int]] = {}
    for _ in range(num_streams):
        off, sz = struct.unpack_from("<II", data, pos)
        pos += 8
        end = data.find(b"\x00", pos)
        streams[data[pos:end].decode("ascii", "replace")] = (bsjb + off, sz)
        pos = (end + 4) & ~3

    if "#~" not in streams or "#Blob" not in streams:
        return raw, 0

    tilde_off, _ = streams["#~"]
    blob_off, _ = streams["#Blob"]

    heap_sizes = data[tilde_off + 6]
    str_sz = 4 if (heap_sizes & 1) else 2
    guid_sz = 4 if (heap_sizes & 2) else 2
    blob_sz = 4 if (heap_sizes & 4) else 2
    valid_mask = struct.unpack_from("<Q", data, tilde_off + 8)[0]

    pos = tilde_off + 24
    rc: dict[int, int] = {}
    for t in range(64):
        if (valid_mask >> t) & 1:
            rc[t] = struct.unpack_from("<I", data, pos)[0]
            pos += 4

    def tidx(t: int) -> int:
        return 4 if rc.get(t, 0) >= 65536 else 2

    def cidx(tables: list[int], bits: int) -> int:
        mx = max((rc.get(t, 0) for t in tables), default=0)
        return 4 if mx >= (1 << (16 - bits)) else 2

    rsz = {
        0x00: 2 + str_sz + 3 * guid_sz,
        0x01: cidx([0x00, 0x1A, 0x23, 0x01], 2) + 2 * str_sz,
        0x02: 4 + 2 * str_sz + cidx([0x02, 0x01, 0x1B], 2) + tidx(0x04) + tidx(0x06),
        0x03: tidx(0x04),
        0x04: 2 + str_sz + blob_sz,
        0x05: tidx(0x06),
        0x06: 4 + 2 + 2 + str_sz + blob_sz + tidx(0x08),
        0x07: tidx(0x08),
        0x08: 2 + 2 + str_sz,
        0x09: tidx(0x02) + cidx([0x02, 0x01, 0x1B], 2),
        0x0A: cidx([0x02, 0x01, 0x1A, 0x06, 0x1B], 3) + str_sz + blob_sz,
        0x0B: 2 + cidx([0x04, 0x08, 0x17], 2) + blob_sz,
        0x0C: cidx(
            [6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20, 17, 26, 27, 32, 35, 38, 39, 40, 42, 44, 43],
            5,
        )
        + cidx([0x06, 0x0A], 3)
        + blob_sz,
        0x0D: cidx([0x04, 0x08], 1) + blob_sz,
        0x0E: 2 + cidx([0x02, 0x06, 0x20], 2) + blob_sz,
        0x0F: 2 + 4 + tidx(0x02),
        0x10: 4 + tidx(0x04),
        0x11: blob_sz,
    }

    toff: dict[int, int] = {}
    for t in range(0x12):
        if t in rc:
            toff[t] = pos
            pos += rc[t] * rsz[t]

    if 0x06 not in toff:
        return raw, 0

    md_off, md_cnt, md_rsz = toff[0x06], rc[0x06], rsz[0x06]
    sas_off, sas_cnt = toff.get(0x11, 0), rc.get(0x11, 0)

    def get_local_count(local_sig_tok: int) -> int:
        if local_sig_tok == 0 or (local_sig_tok >> 24) != 0x11:
            return 0
        rid = local_sig_tok & 0xFFFFFF
        if rid == 0 or rid > sas_cnt:
            return 0
        bidx = struct.unpack_from(
            "<I" if blob_sz == 4 else "<H", data, sas_off + (rid - 1) * blob_sz
        )[0]
        if bidx == 0:
            return 0
        slen, bp = _read_compressed_uint(data, blob_off + bidx)
        if slen < 2 or data[bp] != 0x07:
            return 0
        cnt, _ = _read_compressed_uint(data, bp + 1)
        return cnt

    # 收集全部非空方法体 (code_off, code_sz, xor_key)
    methods: list[tuple[int, int, bytes]] = []
    for i in range(md_cnt):
        rva = struct.unpack_from("<I", data, md_off + i * md_rsz)[0]
        if rva == 0:
            continue
        moff = rva_to_off(rva)
        if moff is None or moff >= len(data):
            continue
        b0 = data[moff]
        fmt = b0 & 3
        if fmt == 2:  # Tiny
            code_sz = b0 >> 2
            code_off = moff + 1
            local_cnt = 0
            eh_cnt = 0
        elif fmt == 3:  # Fat
            fs = struct.unpack_from("<H", data, moff)[0]
            code_sz = struct.unpack_from("<I", data, moff + 4)[0]
            local_tok = struct.unpack_from("<I", data, moff + 8)[0]
            code_off = moff + ((fs >> 12) & 0xF) * 4
            local_cnt = get_local_count(local_tok)
            eh_cnt = 0
            if fs & 0x08:
                soff = (code_off + code_sz + 3) & ~3
                while soff + 4 <= len(data):
                    kind = data[soff]
                    is_fat = bool(kind & 0x40)
                    has_more = bool(kind & 0x80)
                    dsz = (
                        (data[soff + 1] | (data[soff + 2] << 8) | (data[soff + 3] << 16))
                        if is_fat
                        else data[soff + 1]
                    )
                    if (kind & 0x3F) == 1:
                        eh_cnt += (dsz - 4) // (24 if is_fat else 12)
                    if not has_more or dsz == 0:
                        break
                    soff = (soff + dsz + 3) & ~3
        else:
            continue

        if code_sz == 0 or code_off + code_sz > len(data):
            continue

        v12 = eh_cnt if eh_cnt != 0 else 2
        v14 = local_cnt if local_cnt != 0 else 2
        val32 = (v14 * code_sz * v12) & 0xFFFFFFFF
        val64 = val32 | (val32 << 32)
        if val64 >= (1 << 63):
            val64 -= 1 << 64
        key = str(val64).encode("ascii")
        methods.append((code_off, code_sz, key))

    if not methods:
        return raw, 0

    # 幂等检测：抽样前 80 个方法统计尾字节是否为 0x2A (ret)
    plain_ret = 0
    dec_ret = 0
    for code_off, code_sz, key in methods[:80]:
        last_b = data[code_off + code_sz - 1]
        if last_b == 0x2A:
            plain_ret += 1
        if (last_b ^ key[(code_sz - 1) % len(key)]) == 0x2A:
            dec_ret += 1

    if dec_ret <= plain_ret:
        return raw, 0

    for code_off, code_sz, key in methods:
        klen = len(key)
        for k in range(code_sz):
            data[code_off + k] ^= key[k % klen]

    return bytes(data), len(methods)
