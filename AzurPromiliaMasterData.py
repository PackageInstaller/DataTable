#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《蓝色星原：旅谣》（Azur Promilia）MasterData 提取与反编译模块。

功能：
1. 从 raw_nostreaming_package 批量提取 Lua 脚本，异或 0x40 解密并剥离签名
2. 调用系统 unluac --rawstring 批量反编译出 Lua 业务源码至 MasterData/Lua/
3. 从 raw_base_package 提取基础配置表 (azurconfig, sodata, vstring) 至 MasterData/Config/
4. 解密 OriginalMetaVersions/*.mv.bytes，若含程序集则调用 ilspycmd 反编译至 MasterData/CSharp/
"""
from __future__ import annotations

import os
import shutil
import subprocess
import tempfile
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Dict, List, Optional, Tuple

import requests
from rich.console import Console

from AzurPromiliaCatalog import BundleInfo, ManifestInfo
from AzurPromiliaDecrypt import decrypt_codephil_vm, decrypt_lua_raw, xor_stream_decrypt

console = Console()


def download_bundle_bytes(
    url: str,
    file_offset: int = 0,
    file_size: int = 0,
    session: Optional[requests.Session] = None,
    chunk_size: int = 4 * 1024 * 1024,
    workers: int = 8,
    timeout: int = 30,
) -> Optional[bytes]:
    """
    下载单个 Bundle 切片：大于 8 MB 时自动切换多线程 Range 分片并发下载并重试，避免大文件单连接读超时。
    """
    if file_size > 8 * 1024 * 1024:
        ranges = [
            (file_offset + i, file_offset + min(i + chunk_size, file_size) - 1)
            for i in range(0, file_size, chunk_size)
        ]
        buf = bytearray(file_size)

        def _fetch_chunk(rg: Tuple[int, int]) -> bool:
            s, e = rg
            expected = e - s + 1
            for _ in range(5):
                try:
                    r = requests.get(url, headers={'Range': f'bytes={s}-{e}'}, timeout=timeout)
                    if r.status_code in (200, 206) and len(r.content) == expected:
                        rel_s = s - file_offset
                        buf[rel_s : rel_s + expected] = r.content
                        return True
                except Exception:
                    pass
            return False

        with ThreadPoolExecutor(max_workers=workers) as ex:
            results = list(ex.map(_fetch_chunk, ranges))
        return bytes(buf) if all(results) else None

    sess = session or requests.Session()
    headers = {}
    if file_size > 0:
        headers['Range'] = f'bytes={file_offset}-{file_offset + file_size - 1}'
    for _ in range(3):
        try:
            r = sess.get(url, headers=headers, timeout=timeout)
            if r.status_code in (200, 206):
                return r.content
        except Exception:
            pass
    return None


def clean_lua_relative_path(bundle_name: str) -> str:
    """将 bundle 原始名或 OBT Unity 路径还原为 MasterData/Lua 下的整洁相对路径。"""
    s = bundle_name.replace('\\', '/').lstrip('/')
    sl = s.lower()
    if '/' in s:
        for prefix in (
            'assets/resourcesassets/lua/64/',
            'assets/resourcesassets/lua/',
            'assets/resourceslang/',
        ):
            if sl.startswith(prefix):
                s = ('lang/' if 'resourceslang' in prefix else '') + s[len(prefix):]
                break
        if s.lower().endswith('.lua.bytes'):
            s = s[:-6]
        elif s.lower().endswith('.bytes.bytes'):
            s = s[:-6]
        return s

    if s.startswith('rn_'):
        s = s[3:]
    if s.startswith('assets_resourcesassets_lua_64_'):
        s = s[len('assets_resourcesassets_lua_64_'):]
    elif s.startswith('assets_resourcesassets_lua_'):
        s = s[len('assets_resourcesassets_lua_'):]
    elif s.startswith('assets_resourceslang_'):
        s = 'lang/' + s[len('assets_resourceslang_'):]

    if s.endswith('_lua_bytes'):
        s = s[:-10] + '.lua'
    elif s.endswith('_bytes_bytes'):
        s = s[:-12] + '.bytes'
    elif s.endswith('_lua'):
        s = s[:-4] + '.lua'
    elif s.endswith('_bytes'):
        s = s[:-6] + '.bytes'

    for prefix in ('configshell_', 'config_', 'src_', 'lang_'):
        if s.startswith(prefix):
            folder = prefix[:-1]
            rest = s[len(prefix):]
            if folder == 'configshell':
                folder = 'configShell'
            s = f"{folder}/{rest}"
            break

    return s

def decompile_lua_worker(task: Tuple[bytes, Path]) -> Tuple[bool, str]:
    """
    单个 Lua 反编译 Worker：
    输入 (lua_bytecode, target_lua_file)
    直接调用系统 unluac --rawstring 并写入 target_lua_file
    """
    bytecode, target_file = task
    try:
        target_file.parent.mkdir(parents=True, exist_ok=True)
        # 如果不是标准 Lua 字节码（例如 pb.bytes 协议文件），直接写二进制
        if not bytecode.startswith(b'\x1bLua'):
            with open(target_file, 'wb') as f:
                f.write(bytecode)
            return True, target_file.name

        with tempfile.NamedTemporaryFile(suffix='.luac', delete=False) as tf:
            tf.write(bytecode)
            tmp_path = tf.name

        try:
            # 必须设置 text=False，避免包含特殊编码字符时 Python 在读取 stdout 时触发 UnicodeDecodeError
            res = subprocess.run(
                ['unluac', '--rawstring', tmp_path],
                stdout=subprocess.PIPE,
                stderr=subprocess.PIPE,
                check=False
            )
            if res.returncode == 0:
                with open(target_file, 'wb') as f:
                    f.write(res.stdout)
                old_luac = target_file.with_suffix('.luac')
                if old_luac.exists() and old_luac != target_file:
                    old_luac.unlink(missing_ok=True)
                return True, target_file.name
            else:
                with open(target_file.with_suffix('.luac'), 'wb') as f:
                    f.write(bytecode)
                err_msg = res.stderr.decode('utf-8', errors='replace').strip()[:100]
                return False, f"{target_file.name}: {err_msg}"
        finally:
            if os.path.exists(tmp_path):
                try:
                    os.remove(tmp_path)
                except OSError:
                    pass

    except Exception as e:
        return False, str(e)


def extract_and_decompile_lua(
    lua_bundles: List[BundleInfo],
    cdn_base: str,
    output_dir: Path,
    max_workers: int = 8,
    limit: int = 0,
    force: bool = False,
) -> None:
    """批量下载/截取 Lua bundle，解密并调用 unluac 反编译（支持本地缓存跳过）。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    targets = lua_bundles[:limit] if limit > 0 else lua_bundles

    from urllib3.util import Retry
    from requests.adapters import HTTPAdapter
    session = requests.Session()
    retries = Retry(total=3, backoff_factor=0.3, status_forcelist=[500, 502, 503, 504])
    session.mount('https://', HTTPAdapter(max_retries=retries))

    needed_bundles: List[Tuple[BundleInfo, Path]] = []
    skipped = 0
    for b in targets:
        rel = clean_lua_relative_path(b.bundle_name)
        out_path = output_dir / rel
        if not force and out_path.is_file():
            skipped += 1
            continue
        needed_bundles.append((b, out_path))

    if not needed_bundles:
        console.print(f"Lua 已最新 ({skipped})")
        return

    console.print(f"Lua 下载反编译: {len(needed_bundles)} (跳过 {skipped})")
    tasks_to_decompile: List[Tuple[bytes, Path]] = []

    def download_task(item: Tuple[BundleInfo, Path]):
        b, out_path = item
        url = f"{cdn_base}/{b.pack_res_name}"
        headers = {}
        if b.file_size > 0:
            headers['Range'] = f"bytes={b.file_offset}-{b.file_offset + b.file_size - 1}"
        for _ in range(3):
            try:
                r = session.get(url, headers=headers, timeout=20)
                if r.status_code in (200, 206):
                    clean_bytes = decrypt_lua_raw(r.content)
                    return clean_bytes, out_path
            except Exception:
                pass
        return None, out_path

    with ThreadPoolExecutor(max_workers=max_workers * 2) as t_pool:
        futures = [t_pool.submit(download_task, it) for it in needed_bundles]
        for fut in as_completed(futures):
            c_bytes, out_p = fut.result()
            if c_bytes:
                tasks_to_decompile.append((c_bytes, out_p))

    success_decomp = 0
    fail_decomp = 0
    with ProcessPoolExecutor(max_workers=max_workers) as executor:
        futures = {executor.submit(decompile_lua_worker, item): item for item in tasks_to_decompile}
        for fut in as_completed(futures):
            ok, _ = fut.result()
            if ok:
                success_decomp += 1
            else:
                fail_decomp += 1

    console.print(f"Lua 完成: 成功 {success_decomp}, 失败 {fail_decomp}")


def parse_and_export_azurconfig(
    dec_body: bytes,
    out_json_path: Path,
    vs: Optional['VStringReader'] = None,
) -> List[Dict]:
    """解析 AzurConfig 内存解密数据体中的全部配置表索引（并通过 VString 还原 C# 类型名）导出 JSON。"""
    import struct, json
    if len(dec_body) < 24:
        return []
    ver, u0, u1, array_ptr = struct.unpack_from('<IQQI', dec_body, 0)
    header_len = 4120
    rel_ptr = array_ptr - header_len
    if rel_ptr < 0 or rel_ptr + 4 > len(dec_body):
        return []
    title_count = int.from_bytes(dec_body[rel_ptr : rel_ptr + 4], 'little')
    tables = []
    curr_offset = rel_ptr + 4
    for idx in range(title_count):
        if curr_offset + 24 > len(dec_body):
            break
        vtype_key, dic_ptr, fp0, fp1 = struct.unpack_from('<IIQQ', dec_body, curr_offset)
        entry = {
            'index': idx,
            'vtype_key': vtype_key,
            'type_name': vs.read(vtype_key) if vs is not None else f'0x{vtype_key:08x}',
            'dic_pointer': dic_ptr,
            'fingerprint': f'{fp0:016x}{fp1:016x}',
        }
        tables.append(entry)
        curr_offset += 24

    with open(out_json_path, 'w', encoding='utf-8') as f:
        json.dump({
            'version': ver,
            'table_count': len(tables),
            'tables': tables
        }, f, indent=2, ensure_ascii=False)
    return tables


def parse_and_export_sodata(
    dec_body: bytes,
    out_json_path: Path,
    vs: Optional['VStringReader'] = None,
) -> List[Dict]:
    """解析 SOData (sodata.bytes) 内存解密数据体中的全部 ScriptableObject 索引并导出 JSON。"""
    import struct, json
    if len(dec_body) < 4:
        return []
    count = struct.unpack_from('<I', dec_body, 0)[0]
    entries: List[Dict] = []
    raw_items: List[Tuple[int, int]] = []
    for i in range(count):
        off = 4 + i * 8
        if off + 8 > len(dec_body):
            break
        vkey, stream_pos = struct.unpack_from('<II', dec_body, off)
        raw_items.append((vkey, stream_pos))

    for i, (vkey, stream_pos) in enumerate(raw_items):
        rel_off = stream_pos - _MMAP_BASE
        next_rel = (raw_items[i + 1][1] - _MMAP_BASE) if i + 1 < len(raw_items) else len(dec_body)
        entries.append({
            'index': i,
            'vkey': vkey,
            'asset_path': vs.read(vkey) if vs is not None else '',
            'stream_offset': stream_pos,
            'size': max(0, next_rel - rel_off),
        })

    with open(out_json_path, 'w', encoding='utf-8') as f:
        json.dump({
            'total_entries': len(entries),
            'entries': entries,
        }, f, indent=2, ensure_ascii=False)
    return entries


# ==============================================================
# VString 解析器（IDA 逆向确认，支持文件路径或纯内存 bytes）
# ==============================================================

# MMap 容器头大小（加密key header = 4字节ver + 4字节enc_key_len + 4112字节key = 4120字节）
_MMAP_BASE = 4120
# LRGB 表格魔数
_LRGB_MAGIC = b'LRGB1001'
# 字段类型 -> 字节宽度
_FIELD_SIZES: Dict = {
    'int':4,'int32':4,'Int32':4,'uint':4,'uint32':4,'UInt32':4,
    'bool':4,'Bool':4,'string':4,
    'float':4,'Float':4,'single':4,'Single':4,
    'long':8,'int64':8,'Int64':8,'ulong':8,'uint64':8,'UInt64':8,
    'double':8,'Double':8,
    'short':2,'Int16':2,'ushort':2,'UInt16':2,
    'byte':1,'Byte':1,'sbyte':1,'SByte':1,
}

import mmap as _mmap


class VStringReader:
    """
    VStringWR.Read(key) 的 Python 等价实现（支持直接传入解密后的内存 bytes 或文件路径）。
    基于 IDA 逆向 VStringPool/VStringWR/LittleEndianStream 确认：
      解密数据体偏移 = stream_pos - _MMAP_BASE
    """
    def __init__(self, source: Path | bytes | bytearray | memoryview):
        import struct as _s
        self._f = None
        self._is_mmap = False
        if isinstance(source, (bytes, bytearray, memoryview)):
            self._mm = source
        else:
            self._f = open(source, 'rb')
            self._mm = _mmap.mmap(self._f.fileno(), 0, access=_mmap.ACCESS_READ)
            self._is_mmap = True
        # 读 hashWR 头（2 个 int32）
        hash_tb, hash_sp = _s.unpack_from('<2i', self._mm, 0)
        # SeekBegin(stream, hash_tb + hash_sp) -> dec 偏移
        vs_dec = (hash_tb + hash_sp) - _MMAP_BASE
        _, _, vs_osp, _, vs_sc = _s.unpack_from('<5i', self._mm, vs_dec)
        self._osp   = vs_osp  # offsetStartPosition（stream 绝对值）
        self._count = vs_sc   # stringsCount

    def read(self, key: int) -> str:
        """读取 vkey 对应的 UTF-8 字符串，无效 key (0 / -1 / 越界) 返回空串。"""
        if key <= 0 or key >= self._count:
            return ''
        import struct as _s
        entry_dec = (self._osp + 4 * key) - _MMAP_BASE
        if entry_dec < 0 or entry_dec + 4 > len(self._mm):
            return ''
        v12 = _s.unpack_from('<i', self._mm, entry_dec)[0]
        if v12 == 0:
            return ''
        str_dec = v12 - _MMAP_BASE
        if str_dec < 0 or str_dec + 4 > len(self._mm):
            return ''
        slen = _s.unpack_from('<i', self._mm, str_dec)[0]
        if slen <= 0 or str_dec + 4 + slen > len(self._mm):
            return ''
        return bytes(self._mm[str_dec + 4: str_dec + 4 + slen]).decode('utf-8', errors='replace')

    def close(self):
        if self._is_mmap and self._mm is not None:
            self._mm.close()
        if self._f is not None:
            self._f.close()

    def __enter__(self):
        return self

    def __exit__(self, *_):
        self.close()


def _parse_lrgb_field_list(dec_body: bytes, offset: int, length: int) -> List[str]:
    """解析 LRGB 元数据区字段列表（格式: 0x16 + 1字节长度 + UTF-8 字节串）。"""
    names: List[str] = []
    end = offset + length
    pos = offset
    while pos < end:
        if pos >= len(dec_body):
            break
        marker = dec_body[pos]; pos += 1
        if marker != 0x16:
            continue
        if pos >= end:
            break
        nlen = dec_body[pos]; pos += 1
        if pos + nlen > len(dec_body):
            break
        names.append(dec_body[pos: pos + nlen].decode('utf-8', errors='replace'))
        pos += nlen
    return names


def _parse_single_lrgb_table(
    dec_body: bytes, real_pos: int, vs: VStringReader
) -> Dict:
    """
    解析单张 LRGB 格式表。
    real_pos: dec_body 中实际起始偏移（= spos - 4116）。
    返回: {'col', 'row', 'fields', 'rows': [row_dict, ...]}
    """
    import struct as _s, math
    pos = real_pos

    # 8 字节魔数
    if dec_body[pos: pos + 8] != _LRGB_MAGIC:
        return {'error': f'bad_magic@{real_pos}: {dec_body[pos:pos+8].hex()}'}
    block_size = _s.unpack_from('<I', dec_body, pos - 4)[0] if pos >= 4 else 0
    pos += 8

    # 6 个大端 int32 + 1 个小端 int32（data_len）
    col, row, fp_len, fc_len, ft_len, fn_len = _s.unpack_from('>6i', dec_body, pos)
    pos += 24
    # data_len 小端
    pos += 4  # 跳过 data_len

    # 元数据区顺序：fingerprint -> comment -> type -> name
    pos += fp_len + fc_len
    type_start = pos; pos += ft_len
    name_start = pos; pos += fn_len

    fnames = _parse_lrgb_field_list(dec_body, name_start, fn_len)
    ftypes = _parse_lrgb_field_list(dec_body, type_start, ft_len)

    # 数据区
    if pos + 8 > len(dec_body):
        return {'error': 'truncated_data'}
    row_width     = _s.unpack_from('<i', dec_body, pos)[0]; pos += 4
    key_bytes_len = _s.unpack_from('<i', dec_body, pos)[0]; pos += 4
    # 首列主键宽度决定 key 索引步进（64 位主键如多语言表 id 为 8 字节，32 位主键为 4 字节）
    first_base    = ftypes[0].rstrip('[]? ').strip() if ftypes else 'int'
    key_width     = _FIELD_SIZES.get(first_base, 4)
    actual_rows   = key_bytes_len // key_width
    pos += key_bytes_len   # 跳过 key 索引区
    matrix_start  = pos

    if block_size > 0 and matrix_start + actual_rows * row_width != real_pos + block_size:
        return {'error': f'block_size_mismatch@{real_pos}: expected={real_pos+block_size}, actual={matrix_start+actual_rows*row_width}'}

    rows: List[Dict] = []
    for r in range(actual_rows):
        rstart = matrix_start + r * row_width
        if rstart + row_width > len(dec_body):
            break
        rdict: Dict = {}
        fpos = rstart
        for c, fname in enumerate(fnames):
            ftype = ftypes[c] if c < len(ftypes) else 'int'
            base  = ftype.rstrip('[]? ').strip()
            fsz   = _FIELD_SIZES.get(base, 4)
            if fpos + fsz > rstart + row_width:
                break
            raw = dec_body[fpos: fpos + fsz]; fpos += fsz

            if base == 'string':
                vk = _s.unpack_from('<i', raw)[0]
                rdict[fname] = vs.read(vk) if vk > 0 else ''
            elif base in ('int', 'int32', 'Int32', 'bool', 'Bool'):
                rdict[fname] = _s.unpack_from('<i', raw)[0]
            elif base in ('uint', 'uint32', 'UInt32'):
                rdict[fname] = _s.unpack_from('<I', raw)[0]
            elif base in ('float', 'Float', 'single', 'Single'):
                fv = _s.unpack_from('<f', raw)[0]
                rdict[fname] = fv if math.isfinite(fv) else None
            elif base in ('long', 'int64', 'Int64'):
                rdict[fname] = _s.unpack_from('<q', raw)[0]
            elif base in ('ulong', 'uint64', 'UInt64'):
                rdict[fname] = _s.unpack_from('<Q', raw)[0]
            elif base in ('double', 'Double'):
                dv = _s.unpack_from('<d', raw)[0]
                rdict[fname] = dv if math.isfinite(dv) else None
            elif base in ('short', 'Int16'):
                rdict[fname] = _s.unpack_from('<h', raw)[0]
            elif base in ('ushort', 'UInt16'):
                rdict[fname] = _s.unpack_from('<H', raw)[0]
            elif base in ('byte', 'Byte'):
                rdict[fname] = raw[0]
            elif base in ('sbyte', 'SByte'):
                rdict[fname] = _s.unpack_from('<b', raw)[0]
            else:
                rdict[fname] = _s.unpack_from('<i', raw)[0] if fsz == 4 else raw.hex()
        rows.append(rdict)

    return {
        'col': col,
        'row': actual_rows,
        'fields': list(zip(fnames, ftypes)),
        'rows': rows,
    }


def parse_and_export_all_tables(
    dec_body: bytes,
    vstring_source: Path | bytes | VStringReader,
    out_dir: Path,
) -> Dict[str, int]:
    """
    完整反序列化 table_data 中全部核心业务表与多语言表，
    自动将字符串类型的多语言键关联还原为明文中文（严禁替换源数值列），导出为明文 JSON。
    """
    import struct as _s, json
    from contextlib import nullcontext

    if len(dec_body) < 4:
        return {'core': 0}

    # 1. 解析核心业务表索引
    table_count = _s.unpack_from('<I', dec_body, 0)[0]
    offset = 4
    core_tables: List[Tuple[str, int]] = []
    for i in range(table_count):
        if offset + 4 > len(dec_body): break
        nlen = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
        if offset + nlen > len(dec_body): break
        name = dec_body[offset: offset + nlen].decode('utf-8', errors='replace'); offset += nlen
        if offset + 4 > len(dec_body): break
        spos = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
        core_tables.append((name, spos - 4116))

    # 2. 解析多语言分区索引
    lang_tables: Dict[str, List[Tuple[str, int]]] = {}
    if offset + 4 <= len(dec_body):
        lang_sections_count = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
        for s in range(lang_sections_count):
            if offset + 4 > len(dec_body): break
            lname_len = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
            if offset + lname_len > len(dec_body): break
            lname = dec_body[offset: offset + lname_len].decode('utf-8', errors='replace'); offset += lname_len
            if offset + 4 > len(dec_body): break
            st_count = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
            sub: List[Tuple[str, int]] = []
            for t in range(st_count):
                if offset + 4 > len(dec_body): break
                tn_len = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
                if offset + tn_len > len(dec_body): break
                tn = dec_body[offset: offset + tn_len].decode('utf-8', errors='replace'); offset += tn_len
                if offset + 4 > len(dec_body): break
                spos = _s.unpack_from('<I', dec_body, offset)[0]; offset += 4
                sub.append((tn, spos - 4116))
            lang_tables[lname] = sub

    out_dir.mkdir(parents=True, exist_ok=True)
    counts: Dict[str, int] = {'core': 0}
    for lname in lang_tables:
        counts[lname] = 0

    vs_ctx = nullcontext(vstring_source) if isinstance(vstring_source, VStringReader) else VStringReader(vstring_source)
    with vs_ctx as vs:
        # 3. 优先解析并导出 chs 多语言表，并构建多语言字典缓存
        chs_cache: Dict[str, Dict[int, str]] = {}
        if 'chs' in lang_tables:
            chs_dir = out_dir / "chs"
            chs_dir.mkdir(parents=True, exist_ok=True)
            for tn, rpos in lang_tables['chs']:
                try:
                    res = _parse_single_lrgb_table(dec_body, rpos, vs)
                    if 'rows' in res:
                        with open(chs_dir / f'{tn}.json', 'w', encoding='utf-8') as f:
                            json.dump(res['rows'], f, indent=2, ensure_ascii=False)
                        chs_cache[tn] = {
                            r['id']: r['value']
                            for r in res['rows']
                            if 'id' in r and 'value' in r and r['value']
                        }
                        counts['chs'] += 1
                except Exception as e:
                    console.print(f"chs.{tn} 失败: {e}")

        # 4. 动态导出其余所有语言分区 (jp, en, kr, cht 等)
        for lname, ltables in lang_tables.items():
            if lname == 'chs':
                continue
            ldir = out_dir / lname
            ldir.mkdir(parents=True, exist_ok=True)
            for tn, rpos in ltables:
                try:
                    res = _parse_single_lrgb_table(dec_body, rpos, vs)
                    if 'rows' in res:
                        with open(ldir / f'{tn}.json', 'w', encoding='utf-8') as f:
                            json.dump(res['rows'], f, indent=2, ensure_ascii=False)
                        counts[lname] += 1
                except Exception:
                    pass

        # 5. 反序列化全部核心业务表，仅对字符串类型的本地化键进行中文还原（不覆盖源数值列）
        for tn, rpos in core_tables:
            try:
                res = _parse_single_lrgb_table(dec_body, rpos, vs)
                if 'rows' in res:
                    c_cache = chs_cache.get(tn)
                    if c_cache:
                        for row in res['rows']:
                            for k, v in list(row.items()):
                                if isinstance(v, str) and v.isdigit():
                                    iv = int(v)
                                    if iv in c_cache:
                                        row[f'{k}_id'] = v
                                        row[k] = c_cache[iv]
                    with open(out_dir / f'{tn}.json', 'w', encoding='utf-8') as f:
                        json.dump(res['rows'], f, indent=2, ensure_ascii=False)
                    counts['core'] += 1
                elif 'error' in res:
                    console.print(f"{tn}: {res['error']}")
            except Exception as e:
                console.print(f"{tn} 失败: {e}")

    # 6. 生成全量表汇总目录
    summary = {
        'total_tables': sum(counts.values()),
        'core_tables_count': counts['core'],
        'language_counts': {k: v for k, v in counts.items() if k != 'core'},
        'core_tables': [name for name, _ in core_tables],
        'language_partitions': {k: [name for name, _ in v] for k, v in lang_tables.items()}
    }
    with open(out_dir / 'tables_index.json', 'w', encoding='utf-8') as f:
        json.dump(summary, f, indent=2, ensure_ascii=False)

    return counts


def parse_and_export_table_data(dec_body: bytes, out_json_path: Path) -> List[Dict]:
    """解析游戏总管数据表 table_data.bytes 中的全部业务数据表并导出索引字典（兼容旧调用）。"""
    import struct, json
    if len(dec_body) < 4:
        return []
    table_count = struct.unpack_from('<I', dec_body, 0)[0]
    tables = []
    offset = 4
    for i in range(table_count):
        if offset + 4 > len(dec_body):
            break
        name_len = struct.unpack_from('<I', dec_body, offset)[0]
        offset += 4
        if offset + name_len > len(dec_body):
            break
        name = dec_body[offset : offset + name_len].decode('utf-8', errors='replace')
        offset += name_len
        if offset + 4 > len(dec_body):
            break
        table_pos = struct.unpack_from('<I', dec_body, offset)[0]
        offset += 4
        tables.append({
            'index': i,
            'name': name,
            'offset': table_pos,
            'hex_offset': f'0x{table_pos:08x}',
        })

    with open(out_json_path, 'w', encoding='utf-8') as f:
        json.dump({
            'total_tables': len(tables),
            'tables': tables
        }, f, indent=2, ensure_ascii=False)
    return tables

_PROTO_MAP: Optional[Dict[int, Tuple[str, str]]] = None
_PROTO_INCLUDES: Optional[Dict[int, str]] = None

def get_proto_metadata() -> Tuple[Dict[int, Tuple[str, str]], Dict[int, str]]:
    """从 cs/il2cpp.cs 懒加载提取 Protobuf-net 字段映射与继承包含关系。"""
    global _PROTO_MAP, _PROTO_INCLUDES
    if _PROTO_MAP is not None and _PROTO_INCLUDES is not None:
        return _PROTO_MAP, _PROTO_INCLUDES

    proto_map: Dict[int, Tuple[str, str]] = {}
    proto_includes: Dict[int, str] = {}
    cs_path = Path(__file__).resolve().parent / "cs" / "il2cpp.cs"
    if cs_path.is_file():
        import re
        with open(cs_path, "r", encoding="utf-8") as f:
            curr_class = ""
            pending_tag = None
            for line in f:
                line_s = line.strip()
                m_cls = re.search(r"public class (\w+)", line_s)
                if m_cls:
                    curr_class = m_cls.group(1)
                m_inc = re.search(r"\[ProtoInclude\((\d+),\s*typeof\((\w+)\)\)\]", line_s)
                if m_inc:
                    proto_includes[int(m_inc.group(1))] = m_inc.group(2)
                m_tag = re.search(r"\[ProtoMember\((\d+)\)\]", line_s)
                if m_tag:
                    pending_tag = int(m_tag.group(1))
                    continue
                if pending_tag is not None:
                    m_field = re.search(r"(?:public|private|protected)\s+(?:[\w<>,\s]+?)\s+(\w+)\s*[{;=]", line_s)
                    if m_field:
                        field_name = m_field.group(1)
                        proto_map[pending_tag] = (curr_class, field_name)
                    pending_tag = None

    _PROTO_MAP = proto_map
    _PROTO_INCLUDES = proto_includes
    return _PROTO_MAP, _PROTO_INCLUDES

def parse_protobuf_task(data: bytes, pm: Dict[int, Tuple[str, str]], pi: Dict[int, str], offset: int = 0, end: Optional[int] = None) -> Dict:
    """递归反序列化 protobuf-net 编码的 Task 决策流数据为 Python 字典。"""
    import struct
    if end is None:
        end = len(data)
    obj: Dict = {}
    curr = offset

    def decode_varint(off: int) -> Tuple[int, int]:
        res = 0
        shift = 0
        while off < end:
            b = data[off]
            off += 1
            res |= (b & 0x7f) << shift
            shift += 7
            if not (b & 0x80):
                break
        return res, off

    while curr < end:
        try:
            tag_val, curr = decode_varint(curr)
        except Exception:
            break
        wire = tag_val & 7
        field = tag_val >> 3
        if field == 0:
            break

        if field in pm:
            key = pm[field][1]
        elif field in pi:
            key = f"__type_{pi[field]}"
        else:
            key = f"field_{field}"

        val = None
        if wire == 0:
            try:
                val, curr = decode_varint(curr)
            except Exception:
                break
        elif wire == 1:
            if curr + 8 > end:
                break
            val = struct.unpack_from("<d", data, curr)[0]
            curr += 8
        elif wire == 5:
            if curr + 4 > end:
                break
            val = round(struct.unpack_from("<f", data, curr)[0], 4)
            curr += 4
        elif wire == 2:
            try:
                length, curr = decode_varint(curr)
            except Exception:
                break
            if curr + length > end:
                break
            sub_data = data[curr : curr + length]
            curr += length

            # 尝试作为嵌套 protobuf 消息
            is_sub = False
            if len(sub_data) > 0:
                try:
                    sub_obj = parse_protobuf_task(sub_data, pm, pi, 0, len(sub_data))
                    if sub_obj and isinstance(sub_obj, dict):
                        val = sub_obj
                        is_sub = True
                except Exception:
                    pass
            if not is_sub:
                try:
                    s_str = sub_data.decode("utf-8")
                    if all(c.isprintable() or c in "\r\n\t" for c in s_str):
                        val = s_str
                    else:
                        val = sub_data.hex()
                except UnicodeDecodeError:
                    val = sub_data.hex()
        else:
            break

        if key in obj:
            if not isinstance(obj[key], list):
                obj[key] = [obj[key]]
            obj[key].append(val)
        else:
            obj[key] = val

    return obj

def extract_streaming_configs(
    streaming_bundles: List[BundleInfo],
    cdn_base: str,
    output_dir: Path,
    limit: int = 0,
    force: bool = False,
    max_workers: int = 16,
    vs: Optional[VStringReader] = None,
) -> None:
    """
    从 raw_streaming_package 纯内存解密并反序列化（不残留原始二进制）：
    1. 游戏总管数据表 table_data.bytes -> 全部业务表与多语言表 JSON
    2. 任务系统 AST 决策流配置表 -> JSON（indent=2）
    """
    import json
    output_dir.mkdir(parents=True, exist_ok=True)
    task_dir = output_dir / "Task"
    task_dir.mkdir(parents=True, exist_ok=True)
    session = requests.Session()

    # 1. 内存下载、解密并反序列化总管数据表 table_data
    td_bundle = next((b for b in streaming_bundles if 'table_data' in b.bundle_name.lower()), None)
    if td_bundle:
        json_path = output_dir / "table_data_index.json"
        tables_out_dir = output_dir.parent / "Tables"

        need_deserialize = (
            force
            or not json_path.is_file()
            or not (tables_out_dir / "hero.json").is_file()
            or not (tables_out_dir / "tables_index.json").is_file()
        )
        if not need_deserialize:
            console.print("Tables 已最新")
        else:
            console.print(f"下载 table_data ({td_bundle.file_size / (1024*1024):.1f} MB)")
            url = f"{cdn_base}/{td_bundle.pack_res_name}"
            try:
                content = download_bundle_bytes(
                    url,
                    file_offset=td_bundle.file_offset,
                    file_size=td_bundle.file_size,
                    session=session,
                )
                if content:
                    from AzurPromiliaDecrypt import decrypt_mmap_buffer
                    mver, dec_body = decrypt_mmap_buffer(content)
                    if mver == 5:
                        parse_and_export_table_data(dec_body, json_path)
                        if vs is not None:
                            counts = parse_and_export_all_tables(dec_body, vs, tables_out_dir)
                            console.print(f"Tables 完成: {sum(counts.values())} (core {counts.get('core', 0)})")
            except Exception as e:
                console.print(f"table_data 失败: {e}")

    # 2. 提取任务决策流表并直接反序列化为 JSON（兼容公测 Config/Task/ast_* 与 CBT3 task_ast_*）
    task_bundles = [
        b for b in streaming_bundles
        if 'task_ast' in b.bundle_name.lower() or '/config/task/' in b.bundle_name.lower()
    ]
    if limit > 0:
        task_bundles = task_bundles[:limit]

    pm, pi = get_proto_metadata()

    needed_tasks: List[Tuple[BundleInfo, Path, bool]] = []
    skipped_tasks = 0
    for b in task_bundles:
        fname = b.bundle_name.replace('\\', '/')
        is_lua = fname.lower().endswith('.lua') or fname.lower().endswith('_lua')
        if '/' in fname:
            fname = fname.rsplit('/', 1)[-1]
            if fname.startswith('ast_'):
                fname = fname[4:]
            if is_lua:
                out_name = fname if fname.endswith('.lua') else fname + '.lua'
                # 清理此前误解析为 .lua.json 的残留
                old_bad = task_dir / (fname + '.json')
                if old_bad.is_file():
                    old_bad.unlink(missing_ok=True)
            elif fname.endswith('.bin'):
                out_name = fname[:-4] + '.json'
            elif fname.endswith('.bytes'):
                out_name = fname[:-6] + '.json'
            else:
                out_name = fname + '.json'
        else:
            for p in ('rs_assets_resourcesassets_config_task_ast_', 'rs_'):
                if fname.startswith(p):
                    fname = fname[len(p):]
                    break
            if is_lua:
                out_name = fname[:-4] + '.lua' if fname.endswith('_lua') else fname + '.lua'
            elif fname.endswith('_bin'):
                out_name = fname[:-4] + '.json'
            elif fname.endswith('_bytes'):
                out_name = fname[:-6] + '.json'
            else:
                out_name = fname + '.json'

        target_path = task_dir / out_name
        if not force and target_path.is_file() and target_path.stat().st_size > 0:
            skipped_tasks += 1
            continue
        needed_tasks.append((b, target_path, is_lua))

    if not needed_tasks:
        console.print(f"Task 已最新 ({skipped_tasks})")
    else:
        console.print(f"Task 提取: {len(needed_tasks)} (跳过 {skipped_tasks})")

        def _fetch_and_parse_task(item: Tuple[BundleInfo, Path, bool]) -> bool:
            b, target_path, is_lua = item
            url = f"{cdn_base}/{b.pack_res_name}"
            raw = download_bundle_bytes(url, b.file_offset, b.file_size, timeout=20)
            if not raw:
                return False
            if b.is_encrypted:
                raw = xor_stream_decrypt(raw, 0x40)
            if is_lua:
                target_path.write_bytes(raw)
                return True
            res = parse_protobuf_task(raw, pm, pi)
            with open(target_path, 'w', encoding='utf-8') as f:
                json.dump(res, f, indent=2, ensure_ascii=False)
            return True

        ok_cnt = 0
        with ThreadPoolExecutor(max_workers=max_workers) as pool:
            for ok in pool.map(_fetch_and_parse_task, needed_tasks):
                if ok:
                    ok_cnt += 1
        console.print(f"Task 完成: {ok_cnt}/{len(needed_tasks)}")

    # 3. 提取 Program/GM/*.bytes 资产清单文本
    gm_prefix = 'assets/resourcesassets/program/gm/'
    gm_dir = output_dir / "GM"
    needed_gm: List[Tuple[BundleInfo, Path]] = []
    skipped_gm = 0
    for b in streaming_bundles:
        norm = b.bundle_name.replace('\\', '/')
        nl = norm.lower()
        if nl.startswith(gm_prefix) and nl.endswith('.bytes'):
            rel = norm[len(gm_prefix):-6] + '.txt'
            target = gm_dir / rel
            if not force and target.is_file() and target.stat().st_size > 0:
                skipped_gm += 1
            else:
                needed_gm.append((b, target))
    if limit > 0:
        needed_gm = needed_gm[:limit]
    if not needed_gm:
        if skipped_gm > 0:
            console.print(f"GM 已最新 ({skipped_gm})")
    else:
        console.print(f"GM 提取: {len(needed_gm)} (跳过 {skipped_gm})")

        def _fetch_gm(item: Tuple[BundleInfo, Path]) -> bool:
            b, target = item
            raw = download_bundle_bytes(f"{cdn_base}/{b.pack_res_name}", b.file_offset, b.file_size, timeout=20)
            if not raw:
                return False
            if b.is_encrypted:
                raw = xor_stream_decrypt(raw, 0x40)
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(raw)
            return True

        ok_gm = 0
        with ThreadPoolExecutor(max_workers=max_workers) as pool:
            for ok in pool.map(_fetch_gm, needed_gm):
                if ok:
                    ok_gm += 1
        console.print(f"GM 完成: {ok_gm}/{len(needed_gm)}")


def extract_behavior_trees(
    nostreaming_bundles: List[BundleInfo],
    cdn_base: str,
    output_dir: Path,
    limit: int = 0,
    force: bool = False,
    max_workers: int = 16,
) -> None:
    """提取世界行为树 JSON 配置文件（公测 XOR 0x40 自动解密，支持本地缓存跳过）。"""
    bt_bundles = [
        b for b in nostreaming_bundles
        if 'behaviortree' in b.bundle_name.lower()
        and (b.bundle_name.lower().endswith('.json') or b.bundle_name.lower().endswith('_json'))
    ]
    if limit > 0:
        bt_bundles = bt_bundles[:limit]
    if not bt_bundles:
        return

    output_dir.mkdir(parents=True, exist_ok=True)
    needed_bts: List[Tuple[BundleInfo, Path]] = []
    skipped = 0
    for b in bt_bundles:
        fname = b.bundle_name.replace('\\', '/')
        if '/' in fname:
            fname = fname.rsplit('/', 1)[-1]
        else:
            for p in ('rn_assets_resourcesassets_config_world_behaviortree_', 'rn_'):
                if fname.startswith(p):
                    fname = fname[len(p):]
                    break
            fname = fname.replace('_json', '.json')
        target_p = output_dir / fname
        if not force and target_p.is_file() and target_p.stat().st_size > 0:
            skipped += 1
            continue
        needed_bts.append((b, target_p))

    if not needed_bts:
        console.print(f"BehaviorTree 已最新 ({skipped})")
        return

    console.print(f"BehaviorTree 提取: {len(needed_bts)} (跳过 {skipped})")

    def _fetch_bt(item: Tuple[BundleInfo, Path]) -> bool:
        b, target_p = item
        url = f"{cdn_base}/{b.pack_res_name}"
        raw = download_bundle_bytes(url, b.file_offset, b.file_size, timeout=20)
        if not raw:
            return False
        # 公测行为树 JSON 启用了 FileStreamDecryption (XOR 0x40)
        if b.is_encrypted or (raw and raw.lstrip()[:1] not in (b'{', b'[')):
            dec = xor_stream_decrypt(raw, 0x40)
            if dec.lstrip()[:1] in (b'{', b'['):
                raw = dec
        target_p.write_bytes(raw)
        return True

    ok_cnt = 0
    with ThreadPoolExecutor(max_workers=max_workers) as pool:
        for ok in pool.map(_fetch_bt, needed_bts):
            if ok:
                ok_cnt += 1
    console.print(f"BehaviorTree 完成: {ok_cnt}/{len(needed_bts)}")


def load_vstring_in_memory(vs_bundle: BundleInfo, cdn_base: str) -> Optional[VStringReader]:
    """下载并解密 vstring.bytes，返回 VStringReader（不落盘原始二进制）。"""
    from AzurPromiliaDecrypt import decrypt_mmap_buffer
    url = f"{cdn_base}/{vs_bundle.pack_res_name}"
    console.print(f"加载 VString ({vs_bundle.file_size / (1024*1024):.1f} MB)")
    content = download_bundle_bytes(url, vs_bundle.file_offset, vs_bundle.file_size)
    if not content:
        return None
    mver, dec_body = decrypt_mmap_buffer(content)
    if mver != 5:
        return None
    return VStringReader(dec_body)


def extract_configs(
    config_bundles: List[BundleInfo],
    cdn_base: str,
    output_dir: Path,
    force: bool = False,
    vs: Optional[VStringReader] = None,
) -> None:
    """解密并全量反序列化 AzurConfig (120 张类型表) 与 sodata (193 项 SOData)，输出 JSON，不残留原始二进制。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    session = requests.Session()
    from AzurPromiliaDecrypt import decrypt_mmap_buffer
    from AzurPromiliaDeepConfig import export_all_azurconfig, export_all_sodata, export_soundbanks_info

    cs_path = Path(__file__).resolve().parent / "cs" / "il2cpp.cs"
    targets: List[Tuple[BundleInfo, str, Path, Optional[Path]]] = []
    for b in config_bundles:
        bl = b.bundle_name.lower()
        if 'azurconfig' in bl:
            targets.append((b, 'AzurConfig', output_dir / 'azurconfig_tables.json', output_dir / 'AzurConfig'))
        elif 'sodata' in bl:
            targets.append((b, 'sodata', output_dir / 'sodata_index.json', output_dir / 'SOData'))
        elif 'soundbanksinfo.bytes' in bl:
            targets.append((b, 'SoundbanksInfo', output_dir / 'soundbanks_info.json', None))

    for b, clean_name, out_json, out_sub in targets:
        is_cached = False
        if not force and out_json.is_file() and out_json.stat().st_size > 0:
            if out_sub is None:
                is_cached = True
            elif out_sub.is_dir():
                try:
                    import json as _json
                    meta = _json.loads(out_json.read_text(encoding='utf-8'))
                    marker = 'total_records' if clean_name == 'AzurConfig' else 'exported'
                    is_cached = marker in meta and any(out_sub.rglob('*.json'))
                except Exception:
                    is_cached = False
        if is_cached:
            console.print(f"{clean_name} 已最新")
            continue

        console.print(f"下载 {clean_name} ({b.file_size / (1024*1024):.1f} MB)")
        url = f"{cdn_base}/{b.pack_res_name}"
        try:
            content = download_bundle_bytes(url, b.file_offset, b.file_size, session=session)
            if not content:
                console.print(f"{clean_name} 下载失败")
                continue
            if clean_name == 'SoundbanksInfo' and vs is not None:
                stats = export_soundbanks_info(content, vs, out_json)
                console.print(f"SoundbanksInfo 完成: {stats['events']} events / {stats['externalWem2Pcks']} wems")
                continue
            mver, dec_body = decrypt_mmap_buffer(content)
            if mver == 5 and vs is not None:
                if clean_name == 'AzurConfig':
                    tcnt, rcnt = export_all_azurconfig(dec_body, vs, out_sub, out_json, cs_path)
                    console.print(f"AzurConfig 完成: {tcnt} 表 / {rcnt} 条")
                elif clean_name == 'sodata':
                    ecnt = export_all_sodata(dec_body, vs, out_sub, out_json)
                    console.print(f"SOData 完成: {ecnt} 项")
        except Exception as e:
            console.print(f"{clean_name} 失败: {e}")


def extract_default_json_configs(
    default_bundles: List[BundleInfo],
    cdn_base: str,
    output_dir: Path,
    limit: int = 0,
    force: bool = False,
    max_workers: int = 16,
) -> None:
    """从 default_package 抽取剧情对话/语音标记/UI 时间轴 JSON TextAsset（不残留 .bundle）。"""
    import UnityPy
    from AzurPromiliaDecrypt import install_unitycn

    categories = [
        ('assets/resourcesassets/config/dialoguesystem/', output_dir / 'DialogueSystem', '.json', True),
        ('assets/resourcesassets/config/storyaudioeventmarkerconfig/', output_dir / 'StoryAudioEventMarkerConfig', '.json', True),
        ('assets/resourcesassets/timeline/ui/', output_dir / 'TimelineUI', '.json', True),
        ('assets/resourcesassets/config/world/', output_dir / 'World', '.bytes', False),
    ]

    needed: List[Tuple[BundleInfo, Path, bool]] = []
    skipped = 0
    for b in default_bundles:
        norm = b.bundle_name.replace('\\', '/')
        pl = norm.lower()
        for prefix, sub_dir, ext, is_json in categories:
            if pl.startswith(prefix) and pl.endswith(ext):
                rel = norm[len(prefix):]
                if not is_json and rel.lower().endswith('.bytes'):
                    rel = rel[:-6] + '.lua'
                target = sub_dir / rel
                if not force and target.is_file() and target.stat().st_size > 0:
                    skipped += 1
                else:
                    needed.append((b, target, is_json))
                break

    if limit > 0:
        needed = needed[:limit]
    if not needed:
        if skipped > 0:
            console.print(f"Story/UI/World 已最新 ({skipped})")
        return

    install_unitycn()
    console.print(f"Story/UI/World 提取: {len(needed)} (跳过 {skipped})")

    def _fetch_text_asset(item: Tuple[BundleInfo, Path, bool]) -> bool:
        b, target, is_json = item
        raw = download_bundle_bytes(f"{cdn_base}/{b.pack_res_name}", b.file_offset, b.file_size, timeout=20)
        if not raw:
            return False
        try:
            env = UnityPy.load(raw)
            for obj in env.objects:
                if obj.type.name == 'TextAsset':
                    ta = obj.read()
                    sc = ta.m_Script
                    data = sc.encode('utf-8', 'surrogateescape') if isinstance(sc, str) else bytes(sc)
                    target.parent.mkdir(parents=True, exist_ok=True)
                    if is_json:
                        try:
                            import json as _json
                            parsed = _json.loads(data.decode('utf-8'))
                            target.write_text(_json.dumps(parsed, indent=4, ensure_ascii=False) + '\n', encoding='utf-8')
                        except Exception:
                            target.write_bytes(data)
                    else:
                        target.write_bytes(data)
                    return True
        except Exception:
            return False
        return False

    ok_cnt = 0
    with ThreadPoolExecutor(max_workers=max_workers) as pool:
        for ok in pool.map(_fetch_text_asset, needed):
            if ok:
                ok_cnt += 1
    console.print(f"Story/UI/World 完成: {ok_cnt}/{len(needed)}")


META_VERSION_FILES = [
    "AzurLoader.mv.bytes",
    "ThirdPart.mv.bytes",
    "AzurFramework.mv.bytes",
    "Assembly-CSharp.mv.bytes",
    "AzurProto.mv.bytes",
]


def extract_meta_versions(
    cdn_root: str,
    output_dir: Path,
    force: bool = False,
    base_bundles: Optional[List[BundleInfo]] = None,
) -> None:
    """提取并解密 HybridCLR 元数据版本文件，仅保存解密后的 *.mv（不留原始文件、不带 dec）。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    from AzurPromiliaDecrypt import decrypt_meta_version

    session = requests.Session()
    mv_bundles = [
        b for b in (base_bundles or [])
        if b.bundle_name.lower().endswith('.mv.bytes')
    ]

    if mv_bundles:
        ok_cnt = 0
        skipped = 0
        for b in mv_bundles:
            mv_name = b.bundle_name.replace('\\', '/').rsplit('/', 1)[-1]
            dest = output_dir / mv_name.replace('.mv.bytes', '.mv')
            if not force and dest.is_file() and dest.stat().st_size > 0:
                skipped += 1
                continue
            url = f"{cdn_root}/{b.pack_res_name}"
            try:
                content = download_bundle_bytes(url, b.file_offset, b.file_size, session=session)
                if content:
                    dest.write_bytes(decrypt_meta_version(content))
                    ok_cnt += 1
            except Exception as e:
                console.print(f"{dest.name} 失败: {e}")
        if ok_cnt == 0 and skipped > 0:
            console.print(f"MetaVersions 已最新 ({skipped})")
        else:
            console.print(f"MetaVersions 完成: {ok_cnt} (跳过 {skipped})")
        return

    ok_cnt = 0
    skipped = 0
    for mv_name in META_VERSION_FILES:
        dest = output_dir / mv_name.replace('.mv.bytes', '.mv')
        if not force and dest.is_file() and dest.stat().st_size > 0:
            skipped += 1
            continue
        url = f"{cdn_root}/OriginalMetaVersions/{mv_name}"
        try:
            r = session.get(url, timeout=30)
            if r.status_code == 200:
                dest.write_bytes(decrypt_meta_version(r.content))
                ok_cnt += 1
        except Exception as e:
            console.print(f"{dest.name} 失败: {e}")
    if ok_cnt == 0 and skipped > 0:
        console.print(f"MetaVersions 已最新 ({skipped})")
    else:
        console.print(f"MetaVersions 完成: {ok_cnt} (跳过 {skipped})")

def extract_hotfix_dlls(
    base_bundles: List[BundleInfo],
    cdn_base: str,
    output_dir: Path,
    force: bool = False,
) -> None:
    """下载并解密 raw_base_package 中的 CDPH 热更 DLL，重构为标准 .NET PE32 DLL。"""
    from AzurPromiliaDecrypt import decrypt_cdph_dll

    dll_bundles = [
        b for b in base_bundles
        if b.bundle_name.lower().endswith('.dll.bytes')
    ]
    if not dll_bundles:
        return

    output_dir.mkdir(parents=True, exist_ok=True)
    needed: List[Tuple[BundleInfo, Path]] = []
    skipped = 0
    for b in dll_bundles:
        fname = b.bundle_name.replace('\\', '/').rsplit('/', 1)[-1]
        out_name = fname[:-6] if fname.lower().endswith('.bytes') else fname
        dest = output_dir / out_name
        if not force and dest.is_file() and dest.stat().st_size > 0:
            skipped += 1
            continue
        needed.append((b, dest))

    if not needed:
        console.print(f"HotfixDlls 已最新 ({skipped})")
        return

    console.print(f"HotfixDlls 解密重构: {len(needed)} (跳过 {skipped})")
    ok_cnt = 0
    for b, dest in needed:
        url = f"{cdn_base}/{b.pack_res_name}"
        try:
            raw = download_bundle_bytes(url, b.file_offset, b.file_size, timeout=30)
            if not raw:
                console.print(f"{dest.name} 下载失败")
                continue
            pe_bytes = decrypt_cdph_dll(raw)
            dest.write_bytes(pe_bytes)
            ok_cnt += 1
        except Exception as e:
            console.print(f"{dest.name} 失败: {e}")
    console.print(f"HotfixDlls 完成: {ok_cnt}/{len(needed)}")


def decompile_csharp_dlls(
    hotfix_dll_dir: Path,
    output_dir: Path,
    force: bool = False,
    ref_dir: Optional[Path] = None,
) -> None:
    """若存在已解密的热更 DLL，使用 ilspycmd 批量反编译为 C# 项目（ref_dir 仅作为 -r 依赖引用目录，不作为反编译目标）。"""
    if not hotfix_dll_dir.exists():
        return
    dlls = sorted(hotfix_dll_dir.glob("*.dll"))
    if not dlls:
        return

    output_dir.mkdir(parents=True, exist_ok=True)
    needed_dlls = []
    for dll_path in dlls:
        target_proj_dir = output_dir / dll_path.stem
        if not force and target_proj_dir.exists() and any(target_proj_dir.rglob("*.cs")):
            continue
        needed_dlls.append(dll_path)

    if not needed_dlls:
        console.print(f"CSharp 已最新 ({len(dlls)})")
        return

    console.print(f"CSharp 反编译: {len(needed_dlls)}")
    for dll_path in needed_dlls:
        target_proj_dir = output_dir / dll_path.stem
        target_proj_dir.mkdir(parents=True, exist_ok=True)
        try:
            cmd = ["ilspycmd", "-p", "-o", str(target_proj_dir), "-r", str(hotfix_dll_dir)]
            if ref_dir and ref_dir.is_dir():
                cmd.extend(["-r", str(ref_dir)])
            cmd.append(str(dll_path))
            res = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, check=False)
            if res.returncode != 0:
                console.print(f"{dll_path.name} 警告: {res.stderr.strip()[:100]}")
        except FileNotFoundError:
            console.print("未找到 ilspycmd，跳过 CSharp")
            break
        except Exception as e:
            console.print(f"{dll_path.name} 失败: {e}")
