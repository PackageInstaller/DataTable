#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""对重建后的 Obfuz 混淆 DLL 做“可逆性有限”的去混淆后处理：

1. 修复入口参数名：Obfuz 3.x 把每个方法的参数都改名为字面量 `1`（ilspycmd 反编译时
   会变成 `_1` 重名，导致 ILSpy 输出不可编译且参数引用难以辨认）。本脚本按 Param
   表的 SequenceNumber 把名称 `1` 改成 p1、p2、...；只改参数名，不改任何 IL。
2. 可选地应用由 obfuz_name_recovery.py 从“薄包装类 -> 接口”推导出的方法名映射。
   只改 MethodDef.Name，不影响逻辑。

实现方式：把 #Strings 堆整体复制到文件末尾并追加新字符串，然后更新元数据流头、
CLI metadataSize 与 PE 节大小；对表行的 name 索引做原地修改。

用法：
  python3 obfuz_deobf.py <重构建后的.dll> <输出.dll> [--name-map recovered_names.json]
"""
from __future__ import annotations

import argparse
import json
import struct
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from KalpaCdph import _parse_til_header, _table_positions, _table_row_size  # noqa: E402


def align4(x: int) -> int:
    return (x + 3) & ~3


def parse_pe(d: bytearray):
    e_lfanew = struct.unpack_from('<I', d, 0x3C)[0]
    if d[e_lfanew:e_lfanew + 4] != b'PE\0\0':
        raise ValueError('not a PE file')
    coff = e_lfanew + 4
    nsec = struct.unpack_from('<H', d, coff + 2)[0]
    optsz = struct.unpack_from('<H', d, coff + 16)[0]
    opt = coff + 20
    if struct.unpack_from('<H', d, opt)[0] != 0x10B:
        raise ValueError('only PE32 (0x10B) is supported')
    dd = opt + 96
    cli_rva, cli_size = struct.unpack_from('<II', d, dd + 14 * 8)
    secs = []
    sh = opt + optsz
    for _ in range(nsec):
        name = bytes(d[sh:sh + 8]).rstrip(b'\0').decode('latin1')
        vsize, va, raw_size, raw_off = struct.unpack_from('<IIII', d, sh + 8)
        secs.append((va, vsize, raw_off, raw_size, name, sh))
        sh += 40
    return {'opt': opt, 'cli_rva': cli_rva, 'cli_size': cli_size, 'secs': secs}


def rva_to_off(rva: int, secs) -> int:
    for va, vsize, raw_off, raw_size, _name, _sh in secs:
        if va <= rva < va + max(vsize, raw_size):
            return raw_off + (rva - va)
    raise ValueError(f'RVA not mapped: {rva:#x}')


def read_cstr(heap: bytes, off: int) -> str:
    if off <= 0 or off >= len(heap):
        return ''
    end = heap.find(b'\0', off)
    if end < 0:
        end = len(heap)
    return heap[off:end].decode('utf-8', 'replace')


def parse_streams_with_headers(d: bytearray, root: int):
    """返回 {name: (data_abs_offset, size, stream_header_file_offset)}。"""
    verlen = struct.unpack_from('<I', d, root + 12)[0]
    q = root + 16 + verlen
    nstreams = struct.unpack_from('<H', d, q + 2)[0]
    q += 4
    streams = {}
    for _ in range(nstreams):
        hdr = q
        so, ss = struct.unpack_from('<II', d, q)
        q += 8
        ne = d.index(b'\0', q)
        name = bytes(d[q:ne]).decode('latin1')
        q = (ne + 1 + 3) & ~3
        streams[name] = (root + so, ss, hdr)
    return streams


def load_map(path: str) -> dict:
    data = json.loads(Path(path).read_text(encoding='utf-8'))
    if isinstance(data, dict) and 'names' in data:
        return data['names']
    return data


def deobfuscate(src: Path, dst: Path, name_map: dict | None, fix_params: bool = True) -> None:
    d = bytearray(src.read_bytes())
    pe = parse_pe(d)
    cli_off = rva_to_off(pe['cli_rva'], pe['secs'])
    meta_rva, _old_meta_size = struct.unpack_from('<II', d, cli_off + 8)
    meta_off = rva_to_off(meta_rva, pe['secs'])
    if d[meta_off:meta_off + 4] != b'BSJB':
        raise ValueError('metadata root BSJB not found')
    streams = parse_streams_with_headers(d, meta_off)
    til_off, til_size, _til_hdr = streams['#~']
    til = bytes(d[til_off:til_off + til_size])
    hs, bits, counts, row_start = _parse_til_header(til)
    strsz = 4 if hs & 1 else 2
    guidsz = 4 if hs & 2 else 2
    blobsz = 4 if hs & 4 else 2
    tpos = _table_positions(bits, counts, row_start, strsz, guidsz, blobsz)
    if 8 not in tpos:
        raise ValueError('Param table not found')

    olds, oldsz, str_hdr = streams['#Strings']
    old_heap = bytes(d[olds:olds + oldsz])
    new_heap = bytearray(old_heap)
    added = {}

    def add_str(s: str) -> int:
        if s in added:
            return added[s]
        off = len(new_heap)
        new_heap.extend(s.encode('utf-8') + b'\0')
        added[s] = off
        return off

    params_fixed = 0
    if fix_params:
        prow = _table_row_size(8, counts, strsz, guidsz, blobsz)
        poff = tpos[8]
        for i in range(counts[8]):
            base = poff + i * prow
            _flags, seq = struct.unpack_from('<HH', til, base)
            noff = struct.unpack_from('<I' if strsz == 4 else '<H', til, base + 4)[0]
            if seq > 0 and read_cstr(old_heap, noff) == '1':
                new_off = add_str(f'p{seq}')
                struct.pack_into('<I' if strsz == 4 else '<H', d, til_off + base + 4, new_off)
                params_fixed += 1

    methods_renamed = 0
    if name_map:
        mrow = _table_row_size(6, counts, strsz, guidsz, blobsz)
        moff = tpos[6]
        for i in range(counts[6]):
            base = moff + i * mrow
            noff = struct.unpack_from('<I' if strsz == 4 else '<H', til, base + 8)[0]
            old_name = read_cstr(old_heap, noff)
            new_name = name_map.get(old_name)
            if new_name and new_name != old_name:
                new_off = add_str(new_name)
                struct.pack_into('<I' if strsz == 4 else '<H', d, til_off + base + 8, new_off)
                methods_renamed += 1

    new_heap = bytes(new_heap)
    if new_heap != old_heap:
        new_heap_abs = align4(len(d))
        rel = new_heap_abs - meta_off
        if rel >= 2 ** 32:
            raise ValueError('new #Strings offset exceeds 32-bit')
        new_meta_size = align4(new_heap_abs + len(new_heap) - meta_off)
        struct.pack_into('<II', d, str_hdr, rel, len(new_heap))
        d += b'\0' * (new_heap_abs - len(d))
        d += new_heap
        meta_end = meta_off + new_meta_size
        if len(d) < meta_end:
            d += b'\0' * (meta_end - len(d))
        struct.pack_into('<I', d, cli_off + 12, new_meta_size)
        total = len(d)
        struct.pack_into('<I', d, pe['opt'] + 56, total)  # SizeOfImage
        for _va, _vsize, raw_off, _raw_size, name, sh in pe['secs']:
            if name == '.text':
                struct.pack_into('<I', d, sh + 8, total - raw_off)   # VirtualSize
                struct.pack_into('<I', d, sh + 16, total - raw_off)  # SizeOfRawData
                break
        else:
            raise ValueError('.text section not found')

    dst.parent.mkdir(parents=True, exist_ok=True)
    dst.write_bytes(d)
    print(f'参数名修复: {params_fixed} 个')
    if name_map:
        print(f'应用恢复名映射: {methods_renamed} 个 MethodDef (映射表 {len(name_map)} 条)')
    print(f'输出: {dst} ({len(d)} 字节)')


def main() -> int:
    ap = argparse.ArgumentParser(description='Obfuz 符号混淆后处理（参数名 + 可选恢复名映射）')
    ap.add_argument('input', type=Path)
    ap.add_argument('output', type=Path)
    ap.add_argument('--name-map', type=Path, default=None,
                    help='obfuz_name_recovery.py 生成的 recovered_names.json')
    ap.add_argument('--no-params', action='store_true', help='不修复参数名')
    args = ap.parse_args()
    name_map = load_map(str(args.name_map)) if args.name_map else None
    deobfuscate(args.input, args.output, name_map, fix_params=not args.no_params)
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
