#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""UE4.26 Pak v11（AES-256-ECB + Zlib/Oodle）解包器与 Tencent NIFS (StormLib MPQ v4) 读取器。"""

from __future__ import annotations

import bisect
import ctypes
import hashlib
import io
import lzma
import os
import struct
import threading
import zipfile
import zlib
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from typing import TYPE_CHECKING, Callable, Dict, Iterator, List, Optional, Set, Tuple

import requests
import zstandard as zstd
from Crypto.Cipher import AES
from requests.adapters import HTTPAdapter

from KaleidoRiderCommon import LIBOOZ_CANDIDATES, OBB_INNER_NAME, PAK_AES_KEY

if TYPE_CHECKING:
    from KaleidoRiderNet import RepoChunkEntry, RepoFileEntry

PAK_MAGIC = 0x5A6F12E1
PAK_FOOTER_SIZE = 221
NIFS_MAGIC = b"nifs"
NIFS_SECTOR_SIZE = 0x4000

_libooz_fn: Optional[Callable] = None


def _get_ooz_decompress() -> Callable:
    global _libooz_fn
    if _libooz_fn is not None:
        return _libooz_fn
    for cand in LIBOOZ_CANDIDATES:
        if cand and os.path.isfile(cand):
            lib = ctypes.CDLL(cand)
            fn = lib._Z17Kraken_DecompressPKhmPhm
            fn.argtypes = [ctypes.c_char_p, ctypes.c_size_t, ctypes.c_char_p, ctypes.c_size_t]
            fn.restype = ctypes.c_int
            _libooz_fn = fn
            return fn
    raise FileNotFoundError(f"未找到 libooz.so（已尝试: {LIBOOZ_CANDIDATES}）")


def _aes_decrypt(buf: bytes, key: bytes = PAK_AES_KEY) -> bytes:
    rem = len(buf) & 15
    if rem:
        buf = buf + b"\x00" * (16 - rem)
    return AES.new(key, AES.MODE_ECB).decrypt(buf)


def read_ue_fstring(buf: bytes, pos: int) -> Tuple[str, int]:
    length, = struct.unpack_from("<i", buf, pos)
    pos += 4
    if length == 0:
        return "", pos
    if length < 0:
        byte_len = (-length) * 2
        s = buf[pos : pos + byte_len].decode("utf-16le", "replace").rstrip("\x00")
        return s, pos + byte_len
    s = buf[pos : pos + length].decode("utf-8", "replace").rstrip("\x00")
    return s, pos + length


def decompress_pak_block(method_name: str, data: bytes, raw_size: int) -> bytes:
    if method_name == "None":
        return data[:raw_size]
    if method_name == "Zlib":
        return zlib.decompress(data)
    if method_name == "Oodle":
        # Ooz wild-copy 可能访问输出/输入末尾后最多 64 字节，需预留安全余量防止堆损坏
        in_buf = data + (b"\x00" * 64)
        out = ctypes.create_string_buffer(raw_size + 64)
        res = _get_ooz_decompress()(in_buf, len(data), out, raw_size)
        if res != raw_size:
            raise RuntimeError(f"Oodle Kraken 解压失败: got {res}, expected {raw_size}")
        return out.raw[:raw_size]
    raise ValueError(f"不支持的 Pak 压缩算法: {method_name!r}")


class SliceReader(io.RawIOBase):
    """对底层文件的任意偏移区间提供零拷贝 seekable 视图（如 APK 内 OBB 中的 .pak）。"""

    def __init__(self, file_obj, offset: int, size: int) -> None:
        self._f = file_obj
        self._off = offset
        self._sz = size
        self._pos = 0

    def readable(self) -> bool:
        return True

    def seekable(self) -> bool:
        return True

    def seek(self, offset: int, whence: int = 0) -> int:
        if whence == 0:
            self._pos = offset
        elif whence == 1:
            self._pos += offset
        elif whence == 2:
            self._pos = self._sz + offset
        else:
            raise ValueError(whence)
        return self._pos

    def tell(self) -> int:
        return self._pos

    def read(self, n: int = -1) -> bytes:
        if n < 0 or self._pos + n > self._sz:
            n = max(0, self._sz - self._pos)
        if n == 0:
            return b""
        self._f.seek(self._off + self._pos)
        chunk = self._f.read(n)
        self._pos += len(chunk)
        return chunk


class PakArchive:
    """UE4.26 Pak v11 读取器：支持加密索引、UTF-16LE 目录名与各 Pak 独立压缩方法槽。"""

    def __init__(self, stream, aes_key: bytes = PAK_AES_KEY) -> None:
        self.stream = stream
        self.aes_key = aes_key
        stream.seek(-PAK_FOOTER_SIZE, 2)
        ftr = stream.read(PAK_FOOTER_SIZE)
        if len(ftr) != PAK_FOOTER_SIZE:
            raise ValueError("Pak footer 长度不足")
        self.encrypted_index = bool(ftr[16])
        magic, ver, idx_off, idx_sz = struct.unpack_from("<IIQQ", ftr, 17)
        if magic != PAK_MAGIC:
            raise ValueError(f"无效 Pak Magic: {hex(magic)}")
        self.version = ver
        self.methods: List[str] = ["None"] + [
            ftr[61 + i * 32 : 61 + (i + 1) * 32].split(b"\x00", 1)[0].decode("ascii", "replace")
            for i in range(5)
        ]

        stream.seek(idx_off)
        idx = _aes_decrypt(stream.read(idx_sz), aes_key) if self.encrypted_index else stream.read(idx_sz)
        self.mount_point, pos = read_ue_fstring(idx, 0)
        n_entries, _ph_seed = struct.unpack_from("<IQ", idx, pos)
        pos += 12
        has_ph, _ph_off, _ph_sz = struct.unpack_from("<iQQ", idx, pos)
        pos += 20 + (20 if has_ph else 0)
        has_fd, fd_off, fd_sz = struct.unpack_from("<iQQ", idx, pos)
        pos += 20 + (20 if has_fd else 0)
        eb_sz, = struct.unpack_from("<i", idx, pos)
        pos += 4
        self.eb = idx[pos : pos + eb_sz]
        self.entries: Dict[str, int] = {}

        if has_fd and fd_sz > 0:
            stream.seek(fd_off)
            fd = _aes_decrypt(stream.read(fd_sz), aes_key) if self.encrypted_index else stream.read(fd_sz)
            fp = 0
            dir_cnt, = struct.unpack_from("<i", fd, fp)
            fp += 4
            for _ in range(dir_cnt):
                dn, fp = read_ue_fstring(fd, fp)
                fc, = struct.unpack_from("<i", fd, fp)
                fp += 4
                for _ in range(fc):
                    fn, fp = read_ue_fstring(fd, fp)
                    eo, = struct.unpack_from("<i", fd, fp)
                    fp += 4
                    self.entries[(dn + fn).lstrip("/")] = eo
        else:
            _ = n_entries

    def list_files(self) -> List[str]:
        return list(self.entries.keys())

    def entry_info(self, path: str) -> Tuple[int, int, int]:
        """返回 (offset, uncompressed_size, compressed_size)。"""
        p = self.entries[path.lstrip("/")]
        fl, = struct.unpack_from("<I", self.eb, p)
        p += 4
        if (fl & 0x3F) == 0x3F:
            p += 4
        off = struct.unpack_from("<I" if (fl & 0x80000000) else "<Q", self.eb, p)[0]
        p += 4 if (fl & 0x80000000) else 8
        uc = struct.unpack_from("<I" if (fl & 0x40000000) else "<Q", self.eb, p)[0]
        p += 4 if (fl & 0x40000000) else 8
        cm = (fl >> 23) & 0x3F
        if cm != 0:
            cs = struct.unpack_from("<I" if (fl & 0x20000000) else "<Q", self.eb, p)[0]
        else:
            cs = uc
        return off, uc, cs

    def read_file(self, path: str) -> bytes:
        p = self.entries[path.lstrip("/")]
        fl, = struct.unpack_from("<I", self.eb, p)
        p += 4
        bs_flag = fl & 0x3F
        if bs_flag == 0x3F:
            c_blk_sz, = struct.unpack_from("<I", self.eb, p)
            p += 4
        else:
            c_blk_sz = bs_flag << 11

        off = struct.unpack_from("<I" if (fl & 0x80000000) else "<Q", self.eb, p)[0]
        p += 4 if (fl & 0x80000000) else 8
        uc = struct.unpack_from("<I" if (fl & 0x40000000) else "<Q", self.eb, p)[0]
        p += 4 if (fl & 0x40000000) else 8

        cm = (fl >> 23) & 0x3F
        is_enc = bool((fl >> 22) & 1)
        bc = (fl >> 6) & 0xFFFF
        if cm != 0:
            cs = struct.unpack_from("<I" if (fl & 0x20000000) else "<Q", self.eb, p)[0]
            p += 4 if (fl & 0x20000000) else 8
        else:
            cs = uc

        if uc == 0:
            return b""

        if cm == 0:
            self.stream.seek(off + 53)
            rlen = ((cs + 15) & ~15) if is_enc else cs
            raw = self.stream.read(rlen)
            if is_enc:
                raw = _aes_decrypt(raw, self.aes_key)[:cs]
            return raw[:uc]

        if bc == 1 and not is_enc:
            blk_sizes = [cs]
        elif bc == 1:
            blk_sizes = [struct.unpack_from("<I", self.eb, p)[0]]
        else:
            blk_sizes = list(struct.unpack_from(f"<{bc}I", self.eb, p))

        cur = off + 57 + bc * 16
        rlens = [((bsz + 15) & ~15) if is_enc else bsz for bsz in blk_sizes]
        self.stream.seek(cur)
        all_raw = self.stream.read(sum(rlens))

        out = bytearray()
        rem = uc
        pos_in_raw = 0
        method_name = self.methods[cm]
        for bsz, rlen in zip(blk_sizes, rlens):
            raw = all_raw[pos_in_raw : pos_in_raw + rlen]
            pos_in_raw += rlen
            if is_enc:
                raw = _aes_decrypt(raw, self.aes_key)[:bsz]
            want = min(c_blk_sz, rem) if c_blk_sz else rem
            out += decompress_pak_block(method_name, raw, want)
            rem -= want
        return bytes(out)


def open_obb_paks(apk_path: Path) -> Iterator[Tuple[str, PakArchive, io.RawIOBase, int]]:
    """流式打开 split_obbassets.apk -> main.obb.png 内的每个未压缩存储 .pak 文件。"""
    with zipfile.ZipFile(apk_path) as zf:
        obb_zi = zf.getinfo(OBB_INNER_NAME)
        if obb_zi.compress_type != zipfile.ZIP_STORED:
            raise RuntimeError(f"{OBB_INNER_NAME} 不是 STORED 格式: {obb_zi.compress_type}")
        with open(apk_path, "rb") as raw:
            raw.seek(obb_zi.header_offset)
            lh = raw.read(30)
            fnl, exl = struct.unpack_from("<HH", lh, 26)
            obb_off = obb_zi.header_offset + 30 + fnl + exl
        with open(apk_path, "rb") as raw_obb:
            obb_slice = SliceReader(raw_obb, obb_off, obb_zi.file_size)
            with zipfile.ZipFile(obb_slice) as oz:
                for pzi in oz.infolist():
                    if not pzi.filename.endswith(".pak"):
                        continue
                    if pzi.compress_type != zipfile.ZIP_STORED:
                        raise RuntimeError(f"OBB 内 {pzi.filename} 不是 STORED 格式")
                    raw_obb.seek(obb_off + pzi.header_offset)
                    lh = raw_obb.read(30)
                    fnl, exl = struct.unpack_from("<HH", lh, 26)
                    pak_off = obb_off + pzi.header_offset + 30 + fnl + exl
                    with open(apk_path, "rb") as f_pak:
                        pak_slice = SliceReader(f_pak, pak_off, pzi.file_size)
                        pak = PakArchive(pak_slice)
                        yield pzi.filename, pak, pak_slice, pzi.file_size


# ==============================================================================
# Tencent GCloud NIFS (StormLib MPQ v4 变体) 读取与 HTTP Range 流式下载器
# ==============================================================================


def _prepare_crypt_table() -> List[int]:
    crypt = [0] * 0x500
    seed = 0x00100001
    for i1 in range(0x100):
        idx = i1
        for _ in range(5):
            seed = (seed * 125 + 3) % 0x2AAAAB
            t1 = (seed & 0xFFFF) << 16
            seed = (seed * 125 + 3) % 0x2AAAAB
            t2 = seed & 0xFFFF
            crypt[idx] = t1 | t2
            idx += 0x100
    return crypt


_MPQ_CRYPT = _prepare_crypt_table()


def mpq_hash_string(s: str, hash_type: int) -> int:
    s1, s2 = 0x7FED7FED, 0xEEEEEEEE
    for ch in s.upper().encode("ascii"):
        s1 = (_MPQ_CRYPT[(hash_type << 8) + ch] ^ (s1 + s2)) & 0xFFFFFFFF
        s2 = (ch + s1 + s2 + (s2 << 5) + 3) & 0xFFFFFFFF
    return s1


def mpq_decrypt(data: bytes, key: int) -> bytes:
    out = bytearray()
    seed = 0xEEEEEEEE
    n_words = len(data) // 4
    for i in range(n_words):
        seed = (seed + _MPQ_CRYPT[0x400 + (key & 0xFF)]) & 0xFFFFFFFF
        val, = struct.unpack_from("<I", data, i * 4)
        ch = (val ^ ((key + seed) & 0xFFFFFFFF)) & 0xFFFFFFFF
        key = (((~key << 0x15) + 0x11111111) | (key >> 0x0B)) & 0xFFFFFFFF
        seed = (ch + seed + (seed << 5) + 3) & 0xFFFFFFFF
        out += struct.pack("<I", ch)
    rem = len(data) & 3
    if rem:
        out += data[-rem:]
    return bytes(out)


def _rot32(x: int, k: int) -> int:
    return ((x << k) | (x >> (32 - k))) & 0xFFFFFFFF


def nifs_filename_hash(path: str) -> int:
    """自 libgcloud.so 0x6554a8 还原：小写+反斜杠，hashlittle2(pc=2, pb=1) -> ((b<<32)|c)|(1<<63)。"""
    data = path.lower().replace("/", "\\").encode("utf-8")
    length = len(data)
    a = b = c = (0xDEADBEEF + length + 2) & 0xFFFFFFFF
    c = (c + 1) & 0xFFFFFFFF
    pos = 0
    while length - pos > 12:
        k0, k1, k2 = struct.unpack_from("<3I", data, pos)
        a = (a + k0) & 0xFFFFFFFF; b = (b + k1) & 0xFFFFFFFF; c = (c + k2) & 0xFFFFFFFF
        a = (a - c) & 0xFFFFFFFF; a ^= _rot32(c, 4); c = (c + b) & 0xFFFFFFFF
        b = (b - a) & 0xFFFFFFFF; b ^= _rot32(a, 6); a = (a + c) & 0xFFFFFFFF
        c = (c - b) & 0xFFFFFFFF; c ^= _rot32(b, 8); b = (b + a) & 0xFFFFFFFF
        a = (a - c) & 0xFFFFFFFF; a ^= _rot32(c, 16); c = (c + b) & 0xFFFFFFFF
        b = (b - a) & 0xFFFFFFFF; b ^= _rot32(a, 19); a = (a + c) & 0xFFFFFFFF
        c = (c - b) & 0xFFFFFFFF; c ^= _rot32(b, 4); b = (b + a) & 0xFFFFFFFF
        pos += 12
    rem = length - pos
    if rem > 0:
        pad = data[pos:] + b"\x00" * (12 - rem)
        k0, k1, k2 = struct.unpack("<3I", pad)
        a = (a + k0) & 0xFFFFFFFF; b = (b + k1) & 0xFFFFFFFF; c = (c + k2) & 0xFFFFFFFF
        c ^= b; c = (c - _rot32(b, 14)) & 0xFFFFFFFF
        a ^= c; a = (a - _rot32(c, 11)) & 0xFFFFFFFF
        b ^= a; b = (b - _rot32(a, 25)) & 0xFFFFFFFF
        c ^= b; c = (c - _rot32(b, 16)) & 0xFFFFFFFF
        a ^= c; a = (a - _rot32(c, 4)) & 0xFFFFFFFF
        b ^= a; b = (b - _rot32(a, 14)) & 0xFFFFFFFF
        c ^= b; c = (c - _rot32(b, 24)) & 0xFFFFFFFF
    return ((b << 32) | c) | (1 << 63)


class NifsRemoteArchive:
    """基于 HTTP Range 访问远程 Puffer/Patch .ifs 归档：按需解析目录与按文件提取/流式下载。"""

    def __init__(self, url: str, session: Optional[requests.Session] = None, timeout: int = 30) -> None:
        self.url = url
        self.sess = session or requests.Session()
        self.timeout = timeout

        hdr = self._range(0, 172)
        if hdr[:4] != NIFS_MAGIC:
            raise ValueError(f"无效 NIFS 文件头: {hdr[:4]!r}")
        self.bet_off, = struct.unpack_from("<Q", hdr, 20)
        self.het_off, = struct.unpack_from("<Q", hdr, 28)

        # 读取并解密 HET 与 BET
        _, _, hdsz = struct.unpack("<4sII", self._range(self.het_off, 12))
        het_dec = mpq_decrypt(self._range(self.het_off + 12, hdsz), mpq_hash_string("(hash table)", 3))
        self.het = self._parse_het(het_dec)

        _, _, bdsz = struct.unpack("<4sII", self._range(self.bet_off, 12))
        bet_dec = mpq_decrypt(self._range(self.bet_off + 12, bdsz), mpq_hash_string("(block table)", 3))
        self.entries = self._parse_bet(bet_dec)

        # 解密 (listfile) 并映射全文件表
        self.files_by_name: Dict[str, dict] = {}
        lf_entry = self.lookup_entry("(listfile)")
        if lf_entry and lf_entry["fsize"] > 0:
            raw_lf = self.read_file_entry(lf_entry, filename="(listfile)")
            for line in raw_lf.decode("utf-8", "replace").splitlines():
                line = line.strip()
                if not line:
                    continue
                norm = line.replace("\\", "/")
                ent = self.lookup_entry(norm)
                if ent and ent["fsize"] > 0:
                    self.files_by_name[norm] = ent

    def _range(self, pos: int, length: int) -> bytes:
        if length <= 0:
            return b""
        last_err: Optional[Exception] = None
        for attempt in range(3):
            try:
                r = self.sess.get(
                    self.url,
                    headers={"Range": f"bytes={pos}-{pos + length - 1}"},
                    timeout=self.timeout,
                )
                r.raise_for_status()
                return r.content
            except Exception as exc:
                last_err = exc
        raise RuntimeError(f"HTTP Range 失败 bytes={pos}-{pos + length - 1}: {last_err}")

    @staticmethod
    def _parse_het(het_dec: bytes) -> dict:
        _dsz, max_fc, hash_tbl_sz, hash_entry_sz, idx_tot, idx_ext, idx_bits, _blk_sz = struct.unpack_from(
            "<8I", het_dec, 0
        )
        hash_arr = het_dec[32 : 32 + hash_tbl_sz]
        bet_idx_int = int.from_bytes(het_dec[32 + hash_tbl_sz :], "little")
        return {
            "max_fc": max_fc,
            "hash_tbl_sz": hash_tbl_sz,
            "hash_entry_sz": hash_entry_sz,
            "idx_tot": idx_tot,
            "idx_ext": idx_ext,
            "idx_bits": idx_bits,
            "hash_arr": hash_arr,
            "bet_idx_int": bet_idx_int,
        }

    @staticmethod
    def _parse_bet(bet_dec: bytes) -> List[dict]:
        hdr = struct.unpack_from("<21I", bet_dec, 0)
        _dsz, cnt, ebits = hdr[0], hdr[1], hdr[2]
        bi_pos, bi_fsz, bi_csz, bi_flg, bi_md5 = hdr[3], hdr[4], hdr[5], hdr[6], hdr[7]
        bc_pos, bc_fsz, bc_csz, bc_flg, bc_md5 = hdr[9], hdr[10], hdr[11], hdr[12], hdr[13]
        hbits = hdr[17]
        hash_arr_sz = hdr[18]
        ebytes = (cnt * ebits + 7) // 8
        val = int.from_bytes(bet_dec[84 : 84 + ebytes], "little")
        hval = int.from_bytes(bet_dec[84 + ebytes : 84 + ebytes + hash_arr_sz], "little")

        def gb(v: int, bi: int, bc: int) -> int:
            return (v >> bi) & ((1 << bc) - 1) if bc else 0

        entries = []
        for i in range(cnt):
            ev = val >> (i * ebits)
            md5_int = gb(ev, bi_md5, bc_md5)
            entries.append(
                {
                    "idx": i,
                    "pos": gb(ev, bi_pos, bc_pos),
                    "fsize": gb(ev, bi_fsz, bc_fsz),
                    "csize": gb(ev, bi_csz, bc_csz),
                    "flags": gb(ev, bi_flg, bc_flg),
                    "md5": md5_int.to_bytes(16, "little").hex() if bc_md5 == 128 else "",
                    "bet_hash": (hval >> (i * hbits)) & ((1 << hbits) - 1),
                }
            )
        return entries

    def lookup_entry(self, path: str) -> Optional[dict]:
        h64 = nifs_filename_hash(path)
        nh2 = (h64 >> 56) & 0xFF
        b56 = h64 & ((1 << 56) - 1)
        tbl_sz = self.het["hash_tbl_sz"]
        start = h64 % tbl_sz
        for step in range(tbl_sz):
            slot = (start + step) % tbl_sz
            hv = self.het["hash_arr"][slot]
            if hv == 0:
                break
            if hv == nh2:
                bidx = (self.het["bet_idx_int"] >> (slot * self.het["idx_tot"])) & (
                    (1 << self.het["idx_tot"]) - 1
                )
                if bidx < len(self.entries) and self.entries[bidx]["bet_hash"] == b56:
                    return self.entries[bidx]
        return None

    def read_file_entry(self, entry: dict, filename: str = "") -> bytes:
        """读取小文件或元数据文件（如 PakFileList.json、(listfile)）。"""
        fsize, csize, pos, flg = entry["fsize"], entry["csize"], entry["pos"], entry["flags"]
        if fsize == 0:
            return b""
        raw = self._range(pos, csize)
        n_secs = (fsize + NIFS_SECTOR_SIZE - 1) // NIFS_SECTOR_SIZE

        if flg & 0x10000:
            base = filename.replace("\\", "/").rsplit("/", 1)[-1]
            key = mpq_hash_string(base, 3)
            if flg & 0x20000:
                key = ((key + pos) ^ fsize) & 0xFFFFFFFF
            if (flg & 0x200) and not (flg & 0x1000000):
                secs = struct.unpack(f"<{n_secs + 1}I", mpq_decrypt(raw[: (n_secs + 1) * 4], (key - 1) & 0xFFFFFFFF))
                out = bytearray()
                for si in range(n_secs):
                    chunk = mpq_decrypt(raw[secs[si] : secs[si + 1]], (key + si) & 0xFFFFFFFF)
                    want = min(NIFS_SECTOR_SIZE, fsize - si * NIFS_SECTOR_SIZE)
                    out += _decompress_nifs_sector(chunk, want)
                return bytes(out)
            dec = mpq_decrypt(raw, key)
            return _decompress_nifs_sector(dec, fsize) if (flg & 0x200) else dec[:fsize]

        if (flg & 0x200) and not (flg & 0x1000000):
            secs = struct.unpack_from(f"<{n_secs + 1}I", raw, 0)
            out = bytearray()
            for si in range(n_secs):
                want = min(NIFS_SECTOR_SIZE, fsize - si * NIFS_SECTOR_SIZE)
                out += _decompress_nifs_sector(raw[secs[si] : secs[si + 1]], want)
            return bytes(out)
        if flg & 0x200:
            return _decompress_nifs_sector(raw, fsize)
        return raw[:fsize]

    def read_file(self, path: str) -> bytes:
        ent = self.files_by_name.get(path.replace("\\", "/")) or self.lookup_entry(path)
        if not ent:
            raise FileNotFoundError(f"NIFS 内不存在文件: {path}")
        return self.read_file_entry(ent, filename=path)

    def open_remote_stream(self, entry: dict) -> "NifsRemoteFileStream":
        return NifsRemoteFileStream(self.url, entry, session=self.sess, timeout=self.timeout)

    def download_file_to(
        self,
        entry: dict,
        dest: Path,
        progress_cb: Optional[Callable[[int], None]] = None,
        verify_md5: bool = True,
        workers: int = 6,
    ) -> None:
        """并发分段下载并实时解压 NIFS 内文件到 dest，支持 MD5 校验、断点续传与原子写入。"""
        fsize, pos, flg = entry["fsize"], entry["pos"], entry["flags"]
        dest.parent.mkdir(parents=True, exist_ok=True)
        tmp_path = dest.with_suffix(dest.suffix + ".part")

        if fsize == 0:
            tmp_path.write_bytes(b"")
            os.replace(tmp_path, dest)
            return

        if not (flg & 0x200) or (flg & 0x1000000):
            data = self.read_file_entry(entry)
            if verify_md5 and entry.get("md5"):
                got = hashlib.md5(data).hexdigest()
                if got != entry["md5"]:
                    raise ValueError(f"MD5 校验失败: got={got}, expect={entry['md5']}")
            tmp_path.write_bytes(data)
            os.replace(tmp_path, dest)
            if progress_cb:
                progress_cb(len(data))
            return

        n_secs = (fsize + NIFS_SECTOR_SIZE - 1) // NIFS_SECTOR_SIZE
        secs = struct.unpack(f"<{n_secs + 1}I", self._range(pos, (n_secs + 1) * 4))

        # 断点续传：若存在 .part 且恰好为整扇区倍数
        start_sec = 0
        md5_h = hashlib.md5()
        if tmp_path.is_file():
            done_bytes = tmp_path.stat().st_size
            if done_bytes > 0 and done_bytes < fsize and (done_bytes % NIFS_SECTOR_SIZE) == 0:
                start_sec = done_bytes // NIFS_SECTOR_SIZE
                with open(tmp_path, "rb") as ef:
                    while True:
                        blk = ef.read(1024 * 1024)
                        if not blk:
                            break
                        md5_h.update(blk)
                if progress_cb:
                    progress_cb(done_bytes)
            else:
                tmp_path.unlink(missing_ok=True)

        # 按 ~1 MiB（64 个扇区）切分批次，并发拉取并按序写盘以保持流式 .part 断点续传与低内存占用
        batch_secs = 64
        batches: List[Tuple[int, int]] = []
        si = start_sec
        while si < n_secs:
            ej = min(n_secs - 1, si + batch_secs - 1)
            batches.append((si, ej))
            si = ej + 1

        tls_sess = threading.local()

        def _dl_batch(span: Tuple[int, int]) -> bytes:
            b0, b1 = span
            s = getattr(tls_sess, "s", None)
            if s is None:
                s = requests.Session()
                s.mount("http://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
                s.mount("https://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
                tls_sess.s = s
            start_b = pos + secs[b0]
            end_b = pos + secs[b1 + 1] - 1
            raw_batch = b""
            last_err: Optional[Exception] = None
            for _ in range(3):
                try:
                    r = s.get(self.url, headers={"Range": f"bytes={start_b}-{end_b}"}, timeout=self.timeout)
                    r.raise_for_status()
                    raw_batch = r.content
                    break
                except Exception as exc:
                    last_err = exc
            else:
                raise RuntimeError(f"HTTP Range 失败 bytes={start_b}-{end_b}: {last_err}")
            base = secs[b0]
            buf = bytearray()
            for k in range(b0, b1 + 1):
                want = min(NIFS_SECTOR_SIZE, fsize - k * NIFS_SECTOR_SIZE)
                c = raw_batch[secs[k] - base : secs[k + 1] - base]
                buf += _decompress_nifs_sector(c, want)
            return bytes(buf)

        mode = "ab" if start_sec > 0 else "wb"
        eff_workers = max(1, min(workers, len(batches))) if len(batches) > 1 else 1
        with open(tmp_path, mode) as out_f:
            if eff_workers == 1:
                for span in batches:
                    buf = _dl_batch(span)
                    out_f.write(buf)
                    md5_h.update(buf)
                    if progress_cb:
                        progress_cb(len(buf))
            else:
                with ThreadPoolExecutor(max_workers=eff_workers) as ex:
                    for buf in ex.map(_dl_batch, batches):
                        out_f.write(buf)
                        md5_h.update(buf)
                        if progress_cb:
                            progress_cb(len(buf))

        if verify_md5 and entry.get("md5"):
            got = md5_h.hexdigest()
            if got != entry["md5"]:
                tmp_path.unlink(missing_ok=True)
                raise ValueError(f"MD5 校验失败 ({dest.name}): got={got}, expect={entry['md5']}")
        os.replace(tmp_path, dest)


def _decompress_nifs_sector(chunk: bytes, want: int) -> bytes:
    if len(chunk) == want:
        return chunk
    comp = chunk[0]
    if comp == 0x02:
        return zlib.decompress(chunk[1:])
    if comp == 0x00:
        return chunk[1:]
    raise ValueError(f"未知 NIFS 扇区压缩标志: {hex(comp)}")


class NifsRemoteFileStream(io.RawIOBase):
    """为远程 .ifs 内的单个 .pak 提供随机读 + 扇区合并与并发预取缓存视图。"""

    def __init__(
        self,
        url: str,
        entry: dict,
        session: Optional[requests.Session] = None,
        timeout: int = 30,
    ) -> None:
        self.url = url
        self.entry = entry
        if session is None:
            session = requests.Session()
            session.mount("http://", HTTPAdapter(pool_connections=16, pool_maxsize=16))
            session.mount("https://", HTTPAdapter(pool_connections=16, pool_maxsize=16))
        self.sess = session
        self.timeout = timeout
        self._sz = entry["fsize"]
        self._pos = 0
        self._n_secs = (self._sz + NIFS_SECTOR_SIZE - 1) // NIFS_SECTOR_SIZE
        self._secs: Optional[Tuple[int, ...]] = None
        self._cache: Dict[int, bytes] = {}
        self._lock = threading.Lock()
        self._tls = threading.local()

    def readable(self) -> bool:
        return True

    def seekable(self) -> bool:
        return True

    def _get_sess(self) -> requests.Session:
        s = getattr(self._tls, "s", None)
        if s is None:
            s = requests.Session()
            s.mount("http://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
            s.mount("https://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
            self._tls.s = s
        return s

    def _range(self, pos: int, n: int, sess: Optional[requests.Session] = None) -> bytes:
        use_sess = sess or self.sess
        last_err: Optional[Exception] = None
        for _ in range(3):
            try:
                r = use_sess.get(
                    self.url,
                    headers={"Range": f"bytes={pos}-{pos + n - 1}"},
                    timeout=self.timeout,
                )
                r.raise_for_status()
                return r.content
            except Exception as exc:
                last_err = exc
        raise RuntimeError(f"HTTP Range 失败 bytes={pos}-{pos + n - 1}: {last_err}")

    def _ensure_secs(self) -> None:
        if self._secs is not None:
            return
        flg = self.entry["flags"]
        if (flg & 0x200) and not (flg & 0x1000000):
            raw = self._range(self.entry["pos"], (self._n_secs + 1) * 4)
            self._secs = struct.unpack(f"<{self._n_secs + 1}I", raw)
        else:
            self._secs = ()

    def prefetch_ranges(self, ranges: List[Tuple[int, int]], workers: int = 6) -> None:
        """按 Pak 偏移区间批量合并相邻 NIFS 扇区并并发下载到扇区缓存。"""
        if not ranges:
            return
        self._ensure_secs()
        if not self._secs:
            return

        sec_intervals: List[Tuple[int, int]] = []
        for off, length in ranges:
            if length <= 0 or off >= self._sz:
                continue
            s0 = max(0, off // NIFS_SECTOR_SIZE)
            s1 = min(self._n_secs - 1, (off + length - 1) // NIFS_SECTOR_SIZE)
            sec_intervals.append((s0, s1))
        if not sec_intervals:
            return

        sec_intervals.sort()
        merged: List[Tuple[int, int]] = []
        for s0, s1 in sec_intervals:
            if merged and s0 <= merged[-1][1] + 4 and (s1 - merged[-1][0] + 1) <= 64:
                merged[-1] = (merged[-1][0], max(merged[-1][1], s1))
            else:
                # 拆分超过 64 扇区 (1 MiB) 的大段以利于并发
                cur = s0
                while cur <= s1:
                    end = min(s1, cur + 63)
                    merged.append((cur, end))
                    cur = end + 1

        # 过滤完全命中缓存的区间
        jobs: List[Tuple[int, int]] = []
        with self._lock:
            for s0, s1 in merged:
                if any(k not in self._cache for k in range(s0, s1 + 1)):
                    jobs.append((s0, s1))
        if not jobs:
            return

        def _fetch_chunk(span: Tuple[int, int]) -> None:
            s0, s1 = span
            assert self._secs is not None
            raw_batch = self._range(
                self.entry["pos"] + self._secs[s0],
                self._secs[s1 + 1] - self._secs[s0],
                sess=self._get_sess(),
            )
            base = self._secs[s0]
            decoded: Dict[int, bytes] = {}
            for k in range(s0, s1 + 1):
                want = min(NIFS_SECTOR_SIZE, self._sz - k * NIFS_SECTOR_SIZE)
                c = raw_batch[self._secs[k] - base : self._secs[k + 1] - base]
                decoded[k] = _decompress_nifs_sector(c, want)
            with self._lock:
                self._cache.update(decoded)

        with ThreadPoolExecutor(max_workers=workers) as ex:
            list(ex.map(_fetch_chunk, jobs))

    def seek(self, offset: int, whence: int = 0) -> int:
        if whence == 0:
            self._pos = offset
        elif whence == 1:
            self._pos += offset
        elif whence == 2:
            self._pos = self._sz + offset
        else:
            raise ValueError(whence)
        return self._pos

    def tell(self) -> int:
        return self._pos

    def read(self, n: int = -1) -> bytes:
        if n < 0 or self._pos + n > self._sz:
            n = max(0, self._sz - self._pos)
        if n == 0:
            return b""
        self._ensure_secs()
        cur = self._pos
        rem = n
        if not self._secs:
            data = self._range(self.entry["pos"] + cur, rem)
            self._pos += len(data)
            return data

        s_start = cur // NIFS_SECTOR_SIZE
        s_end = (cur + rem - 1) // NIFS_SECTOR_SIZE
        si = s_start
        while si <= s_end:
            with self._lock:
                if si in self._cache:
                    si += 1
                    continue
            ej = min(s_end, si + 127)
            with self._lock:
                while ej > si and ej in self._cache:
                    ej -= 1
            raw_batch = self._range(
                self.entry["pos"] + self._secs[si],
                self._secs[ej + 1] - self._secs[si],
            )
            base = self._secs[si]
            decoded: Dict[int, bytes] = {}
            for k in range(si, ej + 1):
                want = min(NIFS_SECTOR_SIZE, self._sz - k * NIFS_SECTOR_SIZE)
                c = raw_batch[self._secs[k] - base : self._secs[k + 1] - base]
                decoded[k] = _decompress_nifs_sector(c, want)
            with self._lock:
                self._cache.update(decoded)
            si = ej + 1

        out = bytearray()
        with self._lock:
            while rem > 0:
                si = cur // NIFS_SECTOR_SIZE
                so = cur % NIFS_SECTOR_SIZE
                sec = self._cache[si]
                take = min(rem, len(sec) - so)
                out += sec[so : so + take]
                cur += take
                rem -= take
        self._pos = cur
        return bytes(out)


# ==============================================================================
# PC Level Infinite RepoSVC Chunkv2 流式读取器与本地 PC 目录遍历器
# ==============================================================================


def _decompress_repo_chunk(
    raw: bytes,
    method_id: int,
    expected_md5: str = "",
    expected_size: Optional[int] = None,
) -> bytes:
    if method_id == 0:
        data = raw
    elif method_id == 1:
        if not raw:
            raise ValueError("空 LZMA2 Chunk 数据")
        prop = raw[0]
        dict_sz = 0xFFFFFFFF if prop >= 40 else ((2 | (prop & 1)) << (prop // 2 + 11))
        data = lzma.decompress(
            raw[1:],
            format=lzma.FORMAT_RAW,
            filters=[{"id": lzma.FILTER_LZMA2, "dict_size": dict_sz}],
        )
    elif method_id == 3:
        data = zstd.ZstdDecompressor().decompress(raw)
    else:
        raise ValueError(f"不支持的 Repo Chunk 压缩方式: {method_id}")

    if expected_size is not None and len(data) != expected_size:
        raise ValueError(f"Chunk 解压长度不匹配: got={len(data)}, expect={expected_size}")
    if expected_md5:
        got = hashlib.md5(data).hexdigest()
        if got != expected_md5:
            raise ValueError(f"Chunk MD5 校验失败: got={got}, expect={expected_md5}")
    return data


def _fetch_repo_chunk(
    session: requests.Session,
    cdn_root: str,
    chunk: "RepoChunkEntry",
    timeout: int = 30,
) -> bytes:
    url = f"{cdn_root.rstrip('/')}/chunksv2/{chunk.md5[:2]}/{chunk.md5}{chunk.size:x}.wgc"
    last_err: Optional[Exception] = None
    for _ in range(3):
        try:
            r = session.get(url, timeout=timeout)
            r.raise_for_status()
            return _decompress_repo_chunk(
                r.content,
                chunk.compress_method_id,
                expected_md5=chunk.md5,
                expected_size=chunk.size,
            )
        except Exception as exc:
            last_err = exc
    raise RuntimeError(f"Repo Chunk 拉取失败 ({url}): {last_err}")


class RepoRemoteFileStream:
    """将 RepoSVC manifestv2 文件映射为按 Chunkv2 按需拉取 + 并发预取的只读文件流，可直接交给 PakArchive 解析。"""

    def __init__(
        self,
        cdn_root: str,
        entry: "RepoFileEntry",
        session: Optional[requests.Session] = None,
        timeout: int = 30,
    ) -> None:
        self.cdn_root = cdn_root.rstrip("/")
        self.entry = entry
        if session is None:
            session = requests.Session()
            session.mount("http://", HTTPAdapter(pool_connections=16, pool_maxsize=16))
            session.mount("https://", HTTPAdapter(pool_connections=16, pool_maxsize=16))
        self.sess = session
        self.timeout = timeout
        self._sz = entry.size
        self._pos = 0
        self._chunks = sorted(entry.chunks, key=lambda c: c.base_offset)
        self._starts = [c.base_offset for c in self._chunks]
        self._cache: Dict[int, bytes] = {}
        self._lock = threading.Lock()
        self._tls = threading.local()

    def readable(self) -> bool:
        return True

    def seekable(self) -> bool:
        return True

    def _get_sess(self) -> requests.Session:
        s = getattr(self._tls, "s", None)
        if s is None:
            s = requests.Session()
            s.mount("http://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
            s.mount("https://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
            self._tls.s = s
        return s

    def seek(self, offset: int, whence: int = 0) -> int:
        if whence == 0:
            self._pos = offset
        elif whence == 1:
            self._pos += offset
        elif whence == 2:
            self._pos = self._sz + offset
        else:
            raise ValueError(whence)
        return self._pos

    def tell(self) -> int:
        return self._pos

    def _indices_for_span(self, off: int, length: int) -> range:
        if length <= 0 or off >= self._sz or not self._chunks:
            return range(0)
        end = min(self._sz, off + length) - 1
        c0 = max(0, bisect.bisect_right(self._starts, off) - 1)
        c1 = max(c0, bisect.bisect_right(self._starts, end) - 1)
        return range(c0, min(len(self._chunks), c1 + 1))

    def prefetch_ranges(self, ranges: List[Tuple[int, int]], workers: int = 8) -> None:
        if not ranges or not self._chunks:
            return
        needed: Set[int] = set()
        for off, ln in ranges:
            for idx in self._indices_for_span(off, ln):
                needed.add(idx)
        with self._lock:
            jobs = sorted(idx for idx in needed if idx not in self._cache)
        if not jobs:
            return

        def _worker(idx: int) -> None:
            data = _fetch_repo_chunk(self._get_sess(), self.cdn_root, self._chunks[idx], timeout=self.timeout)
            with self._lock:
                self._cache[idx] = data

        with ThreadPoolExecutor(max_workers=workers) as ex:
            list(ex.map(_worker, jobs))

    def read(self, n: int = -1) -> bytes:
        if n < 0 or self._pos + n > self._sz:
            n = max(0, self._sz - self._pos)
        if n == 0 or not self._chunks:
            return b""
        cur = self._pos
        rem = n
        self.prefetch_ranges([(cur, rem)], workers=6)
        out = bytearray()
        while rem > 0:
            idx = max(0, bisect.bisect_right(self._starts, cur) - 1)
            ch = self._chunks[idx]
            with self._lock:
                buf = self._cache.get(idx)
            if buf is None:
                buf = _fetch_repo_chunk(self.sess, self.cdn_root, ch, timeout=self.timeout)
                with self._lock:
                    self._cache[idx] = buf
            in_off = cur - ch.base_offset
            take = min(rem, len(buf) - in_off)
            if take <= 0:
                break
            out += buf[in_off : in_off + take]
            cur += take
            rem -= take
        self._pos = cur
        return bytes(out)


def download_repo_file_to(
    cdn_root: str,
    entry: "RepoFileEntry",
    dest: Path,
    session: Optional[requests.Session] = None,
    progress_cb: Optional[Callable[[int], None]] = None,
    verify_md5: bool = True,
    workers: int = 8,
    timeout: int = 30,
) -> None:
    """并发按 Chunkv2 下载并实时解压 RepoSVC 文件到 dest，支持 MD5 校验、断点续传与原子落盘。"""
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp_path = dest.with_suffix(dest.suffix + ".part")

    if entry.size == 0 or not entry.chunks:
        tmp_path.write_bytes(b"")
        os.replace(tmp_path, dest)
        return

    chunks = sorted(entry.chunks, key=lambda c: c.base_offset)
    start_idx = 0
    md5_h = hashlib.md5()
    if tmp_path.is_file():
        done_bytes = tmp_path.stat().st_size
        matched = 0
        for idx, ch in enumerate(chunks):
            if ch.base_offset == done_bytes:
                matched = idx
                break
            if ch.base_offset > done_bytes:
                break
        if done_bytes > 0 and done_bytes < entry.size and matched > 0 and chunks[matched].base_offset == done_bytes:
            start_idx = matched
            with open(tmp_path, "rb") as ef:
                while True:
                    blk = ef.read(1024 * 1024)
                    if not blk:
                        break
                    md5_h.update(blk)
            if progress_cb:
                progress_cb(done_bytes)
        else:
            tmp_path.unlink(missing_ok=True)

    tls_sess = threading.local()

    def _dl_one(idx: int) -> bytes:
        s = getattr(tls_sess, "s", None)
        if s is None:
            s = requests.Session()
            s.mount("http://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
            s.mount("https://", HTTPAdapter(pool_connections=4, pool_maxsize=4))
            if session is not None and session.headers:
                s.headers.update(session.headers)
            tls_sess.s = s
        return _fetch_repo_chunk(s, cdn_root, chunks[idx], timeout=timeout)

    batch_sz = max(4, workers * 2)
    mode = "ab" if start_idx > 0 else "wb"
    with open(tmp_path, mode) as out_f, ThreadPoolExecutor(max_workers=workers) as ex:
        for b0 in range(start_idx, len(chunks), batch_sz):
            b1 = min(len(chunks), b0 + batch_sz)
            for data in ex.map(_dl_one, range(b0, b1)):
                out_f.write(data)
                md5_h.update(data)
                if progress_cb:
                    progress_cb(len(data))

    if verify_md5 and entry.md5:
        got = md5_h.hexdigest()
        if got != entry.md5:
            tmp_path.unlink(missing_ok=True)
            raise ValueError(f"文件 MD5 校验失败 ({entry.path}): got={got}, expect={entry.md5}")
    os.replace(tmp_path, dest)


def open_local_pc_paks(pc_dir: Path) -> Iterator[Tuple[str, PakArchive, io.BufferedReader, int]]:
    """打开本地已安装的 Windows PC 版目录中的所有 .pak（含 Content/Paks 与 Content/ChunkPaks）。"""
    candidates: List[Path] = []
    seen: Set[Path] = set()
    for pat in ("*.pak", "*/*.pak", "*/*/*.pak", "*/*/*/*.pak"):
        for p in sorted(pc_dir.glob(pat)):
            rp = p.resolve()
            if rp.is_file() and rp not in seen:
                seen.add(rp)
                candidates.append(p)
    # 先加载主干 pakchunk0/1/6... 再加载补丁 _p.pak，保证合并顺序正确
    candidates.sort(key=lambda p: (1 if p.stem.endswith("_p") else 0, p.name.lower()))
    for p in candidates:
        sz = p.stat().st_size
        with open(p, "rb") as f:
            pak = PakArchive(f)
            yield p.name, pak, f, sz
