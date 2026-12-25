from __future__ import annotations

import collections
import json
import re
import struct
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

# 修改去混淆算法/输出格式时递增，让 masterdata 状态自动失效并重跑。
DEOBF_VERSION = 1
READABLE_DLL_NAME = "Assembly-CSharp.readable.dll"
RECOVERED_NAMES_NAME = "Assembly-CSharp.readable.names.json"


def _align4(x: int) -> int:
    return (x + 3) & ~3


def _parse_pe(d: bytearray) -> dict:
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


def _rva_to_off(rva: int, secs) -> int:
    for va, vsize, raw_off, raw_size, _name, _sh in secs:
        if va <= rva < va + max(vsize, raw_size):
            return raw_off + (rva - va)
    raise ValueError(f'RVA not mapped: {rva:#x}')


def _read_cstr(heap: bytes, off: int) -> str:
    if off <= 0 or off >= len(heap):
        return ''
    end = heap.find(b'\0', off)
    if end < 0:
        end = len(heap)
    return heap[off:end].decode('utf-8', 'replace')


def _parse_streams_with_headers(d: bytearray, root: int) -> Dict[str, Tuple[int, int, int]]:
    verlen = struct.unpack_from('<I', d, root + 12)[0]
    q = root + 16 + verlen
    nstreams = struct.unpack_from('<H', d, q + 2)[0]
    q += 4
    streams: Dict[str, Tuple[int, int, int]] = {}
    for _ in range(nstreams):
        hdr = q
        so, ss = struct.unpack_from('<II', d, q)
        q += 8
        ne = d.index(b'\0', q)
        name = bytes(d[q:ne]).decode('latin1')
        q = (ne + 1 + 3) & ~3
        streams[name] = (root + so, ss, hdr)
    return streams


def _normalize_name_map(obj: Any) -> Dict[str, str]:
    """接受扁平映射或带 names 字段的 mapping JSON；统一为 raw $ 名 -> 可读名。"""
    if isinstance(obj, dict) and 'names' in obj and isinstance(obj['names'], dict):
        obj = obj['names']
    result: Dict[str, str] = {}
    if not isinstance(obj, dict):
        return result
    for k, v in obj.items():
        if not isinstance(k, str) or not isinstance(v, str):
            continue
        if k.startswith('_0024'):
            k = '$' + k[len('_0024'):]
        if not k.startswith('$'):
            continue
        result[k] = v
    return result


def deobfuscate_dll(src: Path, dst: Path, name_map: Optional[Any] = None, fix_params: bool = True) -> Dict[str, int]:
    """生成可读 DLL：修复参数名，并可选应用名称映射。返回统计信息。"""
    from KalpaCdph import _parse_til_header, _table_positions, _table_row_size

    name_map = _normalize_name_map(name_map) if name_map else {}
    d = bytearray(Path(src).read_bytes())
    pe = _parse_pe(d)
    cli_off = _rva_to_off(pe['cli_rva'], pe['secs'])
    meta_rva, _old_meta_size = struct.unpack_from('<II', d, cli_off + 8)
    meta_off = _rva_to_off(meta_rva, pe['secs'])
    if d[meta_off:meta_off + 4] != b'BSJB':
        raise ValueError('metadata root BSJB not found')
    streams = _parse_streams_with_headers(d, meta_off)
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
    added: Dict[str, int] = {}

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
            if seq > 0 and _read_cstr(old_heap, noff) == '1':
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
            old_name = _read_cstr(old_heap, noff)
            new_name = name_map.get(old_name)
            if new_name and new_name != old_name:
                new_off = add_str(new_name)
                struct.pack_into('<I' if strsz == 4 else '<H', d, til_off + base + 8, new_off)
                methods_renamed += 1

    new_heap_bytes = bytes(new_heap)
    if new_heap_bytes != old_heap:
        new_heap_abs = _align4(len(d))
        rel = new_heap_abs - meta_off
        if rel >= 2 ** 32:
            raise ValueError('new #Strings offset exceeds 32-bit')
        new_meta_size = _align4(new_heap_abs + len(new_heap_bytes) - meta_off)
        struct.pack_into('<II', d, str_hdr, rel, len(new_heap_bytes))
        d += b'\0' * (new_heap_abs - len(d))
        d += new_heap_bytes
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

    dst = Path(dst)
    dst.parent.mkdir(parents=True, exist_ok=True)
    dst.write_bytes(d)
    return {'params_fixed': params_fixed, 'methods_renamed': methods_renamed, 'size': len(d)}



_IFACE_HEAD = re.compile(r'^(?:(?:public|internal)\s+)*interface\s+(\w+)(?:<[^>]+>)?(?:\s*:\s*([^\n]+))?')
_IFACE_DECL = re.compile(
    r'^\s*(?:(?:new|virtual|abstract|static|public|protected|internal|private)\s+)*'
    r'([A-Za-z_][\w<>,.\[\] ]*?)\s+(_0024\w+)\s*\(([^)]*)\)\s*;'
)
_FIELD_RE = re.compile(
    r'^\t(?:private|protected|public|internal)\s+(?:readonly\s+|static\s+)*'
    r'([A-Za-z_][\w<>,.\[\] ]*?)\s+(m_\w+|_\w+)\s*(?:=|;)'
)
_METHOD_RE = re.compile(
    r'^\t(?:public|protected|private|internal)\s+'
    r'(?:(?:static|virtual|override|sealed|abstract|new|extern|unsafe)\s+)*'
    r'([A-Za-z_][\w<>,.\[\] ]*?)\s+(\w+)\s*\(([^)]*)\)\s*$'
)


def _split_params(s: str) -> List[str]:
    s = s.strip()
    if not s:
        return []
    parts, depth, cur = [], 0, []
    for ch in s:
        if ch in '<[(':
            depth += 1
        elif ch in '>])':
            depth -= 1
        if ch == ',' and depth == 0:
            parts.append(''.join(cur).strip())
            cur = []
        else:
            cur.append(ch)
    parts.append(''.join(cur).strip())
    return parts


def _norm_params(s: str) -> List[str]:
    out = []
    for p in _split_params(s):
        p = re.sub(r'^\s*(ref|out|in|params)\s+', lambda m: m.group(1) + ' ', p.strip())
        m = re.match(r'^(.*\S)\s+\w+$', p)
        if m:
            p = m.group(1)
        out.append(re.sub(r'\s+', '', p))
    return out


def _norm_ret(s: str) -> str:
    return re.sub(r'\s+', '', s.strip())


def recover_names_from_tree(cs_dir: Path) -> Dict[str, Any]:
    """扫描 ilspycmd 反编译树，返回 {source, count, names, conflicts, evidence}。"""
    root = Path(cs_dir)
    if not root.is_dir():
        return {'source': str(root), 'count': 0, 'names': {}, 'conflicts': {}, 'evidence': {}}
    texts: Dict[Path, str] = {}
    iface_names = set()
    iface_bases: Dict[str, set] = collections.defaultdict(set)
    iface_decl: Dict[str, List[Tuple[str, str, str]]] = collections.defaultdict(list)
    for p in root.rglob('*.cs'):
        try:
            txt = p.read_text(encoding='utf-8')
        except Exception:
            continue
        texts[p] = txt
        cur = None
        for ln in txt.splitlines():
            mi = _IFACE_HEAD.match(ln)
            if mi:
                cur = mi.group(1)
                iface_names.add(cur)
                for b in (mi.group(2) or '').split(','):
                    b = b.strip().split('<')[0].split('.')[-1]
                    if b:
                        iface_bases[cur].add(b)
            m = _IFACE_DECL.match(ln)
            if m and cur:
                ret, name, params = m.groups()
                iface_decl[name].append((ret.strip(), params.strip(), cur))

    def is_subiface(sub: str, base: str) -> bool:
        seen, stack = set(), [sub]
        while stack:
            x = stack.pop()
            if x == base:
                return True
            if x in seen:
                continue
            seen.add(x)
            stack.extend(iface_bases.get(x, ()))
        return False

    cand: Dict[str, set] = collections.defaultdict(set)
    evidence: Dict[str, List[dict]] = collections.defaultdict(list)
    for p, txt in texts.items():
        lines = txt.splitlines()
        fields: Dict[str, str] = {}
        for ln in lines:
            m = _FIELD_RE.match(ln)
            if m:
                typ, fld = m.group(1).strip(), m.group(2)
                base = typ.split('<')[0].split('.')[-1]
                if base in iface_names:
                    fields[fld] = base
        if not fields:
            continue
        i = 0
        while i < len(lines):
            m = _METHOD_RE.match(lines[i])
            if not (m and i + 1 < len(lines) and lines[i + 1].strip() == '{'):
                i += 1
                continue
            ret, name, params = m.groups()
            depth, j, body = 1, i + 2, []
            while j < len(lines) and depth > 0:
                s = lines[j]
                depth += s.count('{') - s.count('}')
                if depth > 0:
                    body.append(s)
                j += 1
            if name.startswith('_0024') or name.startswith('_get_') or name.startswith('_set_'):
                i = j
                continue
            b = '\n'.join(body).strip()
            for fld, field_iface in fields.items():
                mm = re.match(r'^(?:return\s+)?' + re.escape(fld) + r'\.(_0024\w+)\((.*)\);$', b, re.S)
                if not mm:
                    continue
                call = mm.group(1)
                for dret, dparams, diface in iface_decl.get(call, []):
                    if (is_subiface(field_iface, diface)
                            and _norm_ret(dret) == _norm_ret(ret)
                            and _norm_params(dparams) == _norm_params(params)):
                        cand[call].add(name)
                        evidence[call].append({
                            'wrapper': name,
                            'file': str(p.relative_to(root)),
                            'field_type': field_iface,
                            'declaring_interface': diface,
                        })
                        break
            i = j

    names: Dict[str, str] = {}
    conflicts: Dict[str, List[str]] = {}
    for call, wrappers in cand.items():
        raw = call.replace('_0024', '$')
        if len(wrappers) == 1:
            names[raw] = next(iter(wrappers))
        else:
            conflicts[raw] = sorted(wrappers)
    names = dict(sorted(names.items()))
    return {
        'source': str(root),
        'method': 'thin wrapper delegation + exact signature match',
        'count': len(names),
        'names': names,
        'conflicts': conflicts,
        'evidence': {k: evidence[k] for k in sorted(evidence)},
    }



def _collect_non_method_names(src: Path) -> set:
    """收集 DLL 中非 MethodDef 的符号名（Type/Namespace/Field/Property/Event/TypeRef/MemberRef）。

    用于避免树内全局 token 替换把同名的字段/类型/成员引用一起改掉。
    """
    from KalpaCdph import _parse_til_header, _table_positions, _table_row_size

    d = bytearray(Path(src).read_bytes())
    pe = _parse_pe(d)
    cli_off = _rva_to_off(pe['cli_rva'], pe['secs'])
    meta_rva, _meta_size = struct.unpack_from('<II', d, cli_off + 8)
    meta_off = _rva_to_off(meta_rva, pe['secs'])
    streams = _parse_streams_with_headers(d, meta_off)
    til_off, til_size, _ = streams['#~']
    til = bytes(d[til_off:til_off + til_size])
    hs, bits, counts, row_start = _parse_til_header(til)
    strsz = 4 if hs & 1 else 2
    guidsz = 4 if hs & 2 else 2
    blobsz = 4 if hs & 4 else 2
    tpos = _table_positions(bits, counts, row_start, strsz, guidsz, blobsz)
    olds, oldsz, _ = streams['#Strings']
    heap = bytes(d[olds:olds + oldsz])
    names = set()

    def coded_size(tag_bits: int, tables) -> int:
        limit = 1 << (16 - tag_bits)
        return 2 if max((counts.get(t, 0) for t in tables), default=0) < limit else 4

    def add_table(bit: int, offsets) -> None:
        if bit not in tpos or counts.get(bit, 0) == 0:
            return
        row = _table_row_size(bit, counts, strsz, guidsz, blobsz)
        for i in range(counts[bit]):
            base = tpos[bit] + i * row
            for off in offsets:
                noff = struct.unpack_from('<I' if strsz == 4 else '<H', til, base + off)[0]
                s = _read_cstr(heap, noff)
                if s:
                    names.add(s)

    add_table(2, [4, 4 + strsz])                     # TypeDef: Name, Namespace
    add_table(4, [2])                                # Field
    add_table(20, [2])                               # Event
    add_table(23, [2])                               # Property
    if 1 in tpos:                                    # TypeRef: Name, Namespace
        rs = coded_size(2, (0, 26, 35, 1))
        add_table(1, [rs, rs + strsz])
    if 10 in tpos:                                   # MemberRef: Name
        mrp = coded_size(3, (2, 1, 26, 6, 27))
        add_table(10, [mrp])
    return names


def find_name_collisions(src: Path, name_map: Any) -> List[str]:
    """返回 name_map 中、同时被非方法符号占用的名字（如有，树内替换应跳过）。"""
    raw_map = _normalize_name_map(name_map)
    if not raw_map:
        return []
    other = _collect_non_method_names(src)
    return sorted(k for k in raw_map if k in other)

_IDENT_START = set('abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ_')
_IDENT_CONT = _IDENT_START | set('0123456789')


def _rename_csharp_text(text: str, mapping: Dict[str, str]) -> Tuple[str, int]:
    n = len(text)
    out: List[str] = []
    i = 0
    changed = 0
    while i < n:
        c = text[i]
        # line comment
        if c == '/' and i + 1 < n and text[i + 1] == '/':
            j = text.find('\n', i)
            if j < 0:
                j = n
            else:
                j += 1
            out.append(text[i:j])
            i = j
            continue
        # block comment
        if c == '/' and i + 1 < n and text[i + 1] == '*':
            j = text.find('*/', i + 2)
            j = n if j < 0 else j + 2
            out.append(text[i:j])
            i = j
            continue
        # verbatim string @"..." (handles "")
        if c == '@' and i + 1 < n and text[i + 1] == '"':
            j = i + 2
            while j < n:
                if text[j] == '"':
                    if j + 1 < n and text[j + 1] == '"':
                        j += 2
                        continue
                    j += 1
                    break
                j += 1
            out.append(text[i:j])
            i = j
            continue
        # interpolated string / verbatim interpolated string: 保守跳过整段；
        # 这类字符串里出现被映射方法名调用的概率极低（当前热更树 0 处）。
        if c == '$' and i + 1 < n and (text[i + 1] == '"' or (text[i + 1] == '@' and i + 2 < n and text[i + 2] == '"')):
            j = i + 1
            verbatim = False
            if text[j] == '@':
                verbatim = True
                j += 1
            j += 1  # opening quote
            while j < n:
                ch = text[j]
                if verbatim:
                    if ch == '"':
                        if j + 1 < n and text[j + 1] == '"':
                            j += 2
                            continue
                        j += 1
                        break
                    j += 1
                else:
                    if ch == '\\':
                        j += 2
                        continue
                    if ch == '"':
                        j += 1
                        break
                    j += 1
            out.append(text[i:j])
            i = j
            continue
        # regular string
        if c == '"':
            j = i + 1
            while j < n:
                ch = text[j]
                if ch == '\\':
                    j += 2
                    continue
                if ch == '"':
                    j += 1
                    break
                j += 1
            out.append(text[i:j])
            i = j
            continue
        # char literal
        if c == "'":
            j = i + 1
            while j < n:
                ch = text[j]
                if ch == '\\':
                    j += 2
                    continue
                if ch == "'":
                    j += 1
                    break
                j += 1
            out.append(text[i:j])
            i = j
            continue
        # identifier
        if c in _IDENT_START:
            j = i + 1
            while j < n and text[j] in _IDENT_CONT:
                j += 1
            ident = text[i:j]
            rep = mapping.get(ident)
            if rep is not None:
                out.append(rep)
                changed += 1
            else:
                out.append(ident)
            i = j
            continue
        out.append(c)
        i += 1
    return ''.join(out), changed


def apply_name_map_to_tree(cs_dir: Path, name_map: Any) -> Dict[str, int]:
    """在反编译树中把 `_0024xxx` 标识符替换为恢复名；返回改动文件/token 数。"""
    raw_map = _normalize_name_map(name_map)
    mapping = {k.replace('$', '_0024'): v for k, v in raw_map.items()}
    files_changed = tokens_changed = 0
    if not mapping:
        return {'files_changed': 0, 'tokens_changed': 0}
    root = Path(cs_dir)
    for p in root.rglob('*.cs'):
        try:
            text = p.read_text(encoding='utf-8')
        except Exception:
            continue
        if not any(k in text for k in mapping):
            continue
        new_text, changed = _rename_csharp_text(text, mapping)
        if changed:
            p.write_text(new_text, encoding='utf-8')
            files_changed += 1
            tokens_changed += changed
    return {'files_changed': files_changed, 'tokens_changed': tokens_changed}


def save_recovered_names(path: Path, result: Dict[str, Any]) -> None:
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(result, ensure_ascii=False, indent=1), encoding='utf-8')
