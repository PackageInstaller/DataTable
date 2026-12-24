from __future__ import annotations
import argparse
import json
import math
import re
import shutil
import struct
import subprocess
import sys
import tempfile
import time
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Sequence, Tuple
ROOT_DIR = Path(__file__).resolve().parent
VM_BASE_HEADER = 'using System;\nusing System.Collections.Generic;\nusing System.Globalization;\nusing System.IO;\nusing System.Text;\n\nnamespace Obfuz\n{\n    public abstract class EncryptorBase\n    {\n        public abstract int OpCodeCount { get; }\n        public abstract int Encrypt(int value, int opts, int salt);\n        public abstract int Decrypt(int value, int opts, int salt);\n        public static int[] ConvertToIntKey(byte[] key)\n        {\n            int[] array = new int[key.Length / 4];\n            Buffer.BlockCopy(key, 0, array, 0, array.Length * 4);\n            return array;\n        }\n    }\n}\n'.replace('\n', '\n')
VM_PROGRAM_BODY = '\npublic class Program\n{\n    static byte[] HexToBytes(string hex)\n    {\n        hex = hex.Replace(" ", "").Replace("-", "");\n        byte[] b = new byte[hex.Length / 2];\n        for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);\n        return b;\n    }\n    static string Hex(byte[] b) { return BitConverter.ToString(b).Replace("-", ""); }\n\n    static void DecryptBlock(Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine vm, byte[] data, int ops, int salt)\n    {\n        int n = data.Length >> 2; int last = 0;\n        for (int i = 0; i < n; i++)\n        {\n            int oldLast = last;\n            last = BitConverter.ToInt32(data, i * 4);\n            int val = vm.Decrypt(oldLast ^ last, ops, salt);\n            Buffer.BlockCopy(BitConverter.GetBytes(val), 0, data, i * 4, 4);\n        }\n        for (int i = n * 4; i < data.Length; i++) data[i] = (byte)(data[i] ^ salt);\n    }\n    static long DecryptLong(Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine vm, long enc, int ops, int salt)\n    {\n        int low = vm.Decrypt((int)(enc & 0xFFFFFFFFL), ops, salt);\n        int high = vm.Decrypt((int)(enc >> 32), ops, salt);\n        return ((long)high << 32) | (uint)low;\n    }\n    static float DecryptFloat(Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine vm, float value, int ops, int salt)\n    {\n        if (float.IsNaN(value) || float.IsInfinity(value)) return value;\n        int bits = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);\n        bits ^= ((1 << 23) - 1) & vm.Decrypt(0xABCD, ops, salt);\n        return BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);\n    }\n    static double DecryptDouble(Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine vm, double value, int ops, int salt)\n    {\n        if (double.IsNaN(value) || double.IsInfinity(value)) return value;\n        long bits = BitConverter.ToInt64(BitConverter.GetBytes(value), 0);\n        bits ^= ((1L << 52) - 1) & DecryptLong(vm, 0xAABBCCDDL, ops, salt);\n        return BitConverter.ToDouble(BitConverter.GetBytes(bits), 0);\n    }\n    static byte[] DecryptBytes(Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine vm, byte[] value, int offset, int length, int ops, int salt)\n    {\n        if (length == 0) return new byte[0];\n        byte[] res = new byte[length];\n        Buffer.BlockCopy(value, offset, res, 0, length);\n        int n = length >> 2; int last = 0;\n        for (int i = 0; i < n; i++)\n        {\n            int oldLast = last;\n            last = BitConverter.ToInt32(res, i * 4);\n            int dv = vm.Decrypt(oldLast ^ last, ops, salt);\n            Buffer.BlockCopy(BitConverter.GetBytes(dv), 0, res, i * 4, 4);\n        }\n        for (int i = n * 4; i < length; i++) res[i] = (byte)(res[i] ^ salt);\n        return res;\n    }\n    static string DecryptString(Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine vm, byte[] value, int offset, int length, int ops, int salt)\n    {\n        return Encoding.UTF8.GetString(DecryptBytes(vm, value, offset, length, ops, salt));\n    }\n\n    static void Main(string[] args)\n    {\n        byte[] key = HexToBytes(File.ReadAllText(args[0]).Trim());\n        var vm = new Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine(key);\n        var arrays = new Dictionary<string, byte[]>();\n        var lines = File.ReadAllLines(args[1], Encoding.UTF8);\n        var outLines = new List<string>();\n        foreach (var rawLine in lines)\n        {\n            if (string.IsNullOrWhiteSpace(rawLine)) continue;\n            var parts = rawLine.Split(\'\\t\');\n            switch (parts[0])\n            {\n                case "ARRAY":\n                {\n                    byte[] data = HexToBytes(parts[4]);\n                    DecryptBlock(vm, data, int.Parse(parts[2], CultureInfo.InvariantCulture), int.Parse(parts[3], CultureInfo.InvariantCulture));\n                    arrays[parts[1]] = data;\n                    break;\n                }\n                case "INT":\n                {\n                    byte[] arr = arrays[parts[2]];\n                    int enc = BitConverter.ToInt32(arr, int.Parse(parts[3], CultureInfo.InvariantCulture));\n                    int val = vm.Decrypt(enc, int.Parse(parts[4], CultureInfo.InvariantCulture), int.Parse(parts[5], CultureInfo.InvariantCulture));\n                    outLines.Add(parts[1] + "\\t" + val.ToString(CultureInfo.InvariantCulture));\n                    break;\n                }\n                case "LONG":\n                {\n                    byte[] arr = arrays[parts[2]];\n                    long enc = BitConverter.ToInt64(arr, int.Parse(parts[3], CultureInfo.InvariantCulture));\n                    long val = DecryptLong(vm, enc, int.Parse(parts[4], CultureInfo.InvariantCulture), int.Parse(parts[5], CultureInfo.InvariantCulture));\n                    outLines.Add(parts[1] + "\\t" + val.ToString(CultureInfo.InvariantCulture));\n                    break;\n                }\n                case "FLOAT":\n                {\n                    byte[] arr = arrays[parts[2]];\n                    float enc = BitConverter.ToSingle(arr, int.Parse(parts[3], CultureInfo.InvariantCulture));\n                    float val = DecryptFloat(vm, enc, int.Parse(parts[4], CultureInfo.InvariantCulture), int.Parse(parts[5], CultureInfo.InvariantCulture));\n                    outLines.Add(parts[1] + "\\t" + Hex(BitConverter.GetBytes(val)));\n                    break;\n                }\n                case "DOUBLE":\n                {\n                    byte[] arr = arrays[parts[2]];\n                    double enc = BitConverter.ToDouble(arr, int.Parse(parts[3], CultureInfo.InvariantCulture));\n                    double val = DecryptDouble(vm, enc, int.Parse(parts[4], CultureInfo.InvariantCulture), int.Parse(parts[5], CultureInfo.InvariantCulture));\n                    outLines.Add(parts[1] + "\\t" + Hex(BitConverter.GetBytes(val)));\n                    break;\n                }\n                case "STRING":\n                {\n                    byte[] arr = arrays[parts[2]];\n                    string val = DecryptString(vm, arr, int.Parse(parts[3], CultureInfo.InvariantCulture), int.Parse(parts[4], CultureInfo.InvariantCulture), int.Parse(parts[5], CultureInfo.InvariantCulture), int.Parse(parts[6], CultureInfo.InvariantCulture));\n                    outLines.Add(parts[1] + "\\t" + Convert.ToBase64String(Encoding.UTF8.GetBytes(val)));\n                    break;\n                }\n                case "BYTES":\n                {\n                    byte[] arr = arrays[parts[2]];\n                    byte[] data = DecryptBytes(vm, arr, int.Parse(parts[3], CultureInfo.InvariantCulture), int.Parse(parts[4], CultureInfo.InvariantCulture), int.Parse(parts[5], CultureInfo.InvariantCulture), int.Parse(parts[6], CultureInfo.InvariantCulture));\n                    outLines.Add(parts[1] + "\\t" + Hex(data));\n                    break;\n                }\n            }\n        }\n        File.WriteAllLines(args[2], outLines, new UTF8Encoding(false));\n    }\n}\n'

def _rva_to_off(data: bytes, rva: int) -> int:
    if data[:2] != b'MZ':
        raise ValueError('not MZ')
    pe = struct.unpack_from('<I', data, 60)[0]
    if data[pe:pe + 4] != b'PE\x00\x00':
        raise ValueError('not PE')
    nsec = struct.unpack_from('<H', data, pe + 6)[0]
    optsz = struct.unpack_from('<H', data, pe + 20)[0]
    opt = pe + 24
    magic = struct.unpack_from('<H', data, opt)[0]
    dd_off = opt + (96 if magic == 267 else 112)
    sec = opt + optsz
    for i in range(nsec):
        vsize, vaddr, rsize, roff = struct.unpack_from('<IIII', data, sec + i * 40 + 8)
        if vaddr <= rva < vaddr + max(vsize, rsize):
            return roff + (rva - vaddr)
    raise ValueError(f'RVA {rva:#x} not in section')

def _parse_rebuilt_meta(dll_path: Path) -> Tuple[bytes, Dict[str, int]]:
    from VirtualCircleHotfix import Meta, parse_metadata_streams
    data = dll_path.read_bytes()
    idx = data.find(b'BSJB')
    if idx < 0:
        raise ValueError('metadata BSJB not found')
    streams = parse_metadata_streams(data, idx, 0)

    def get(name: str) -> bytes:
        st = streams.get(name)
        return data[st['off']:st['off'] + st['size']] if st else b''
    meta = Meta(get('#~'), get('#Strings'), get('#Blob'), get('#US'), {})
    field_rva_rows: List[Tuple[int, int]] = []
    for i in range(meta.counts.get(29, 0)):
        rva, field_rid = meta.parse_row(29, meta.rows(29)[i])
        field_rva_rows.append((rva, field_rid))
    if not field_rva_rows:
        return (data, {})
    needed_rids = {rid for _, rid in field_rva_rows}
    fields: Dict[int, str] = {}
    for rid in needed_rids:
        if 1 <= rid <= meta.counts.get(4, 0):
            row = meta.parse_row(4, meta.rows(4)[rid - 1])
            fields[rid] = row[1]
    import bisect
    td: List[Tuple[int, str, str]] = []
    for i in range(meta.counts.get(2, 0)):
        row = meta.parse_row(2, meta.rows(2)[i])
        td.append((row[4], row[1], row[2]))
    fls = [x[0] for x in td]

    def owner_of(rid: int) -> str:
        pos = bisect.bisect_right(fls, rid) - 1
        if pos < 0:
            return ''
        _, name, ns = td[pos]
        return (ns + '.' if ns else '') + name
    rvas: Dict[str, int] = {}
    for rva, field_rid in field_rva_rows:
        if field_rid in fields:
            rvas[owner_of(field_rid) + '.' + fields[field_rid]] = rva
    return (data, rvas)

def _extract_cctors(src: str) -> Tuple[Dict[str, Tuple[str, int, int, int]], Dict[str, Tuple[str, str, str, int, int, int]]]:
    arrays: Dict[str, Tuple[str, int, int, int]] = {}
    for m in re.finditer('byte\\[\\] (\\w+) = new byte\\[(\\d+)\\];\\s*RuntimeHelpers\\.InitializeArray\\(\\$RVA_Value(\\d+) = \\1, __ldtoken\\((\\$Obfuz\\$RVA\\$\\d+(?:\\.\\d+)?)\\.(\\$RVA_Data\\d+)\\)\\);\\s*EncryptionService<[^>]+>\\.DecryptBlock\\(\\1, (-?\\d+), (-?\\d+)\\);', src):
        var, size, valnum, owner, fld, ops, salt = m.groups()
        arrays[owner + '.$RVA_Value' + valnum] = (owner + '.' + fld, int(size), int(ops), int(salt))
    consts: Dict[str, Tuple[str, str, str, int, int, int]] = {}
    holder_re = re.compile('internal class (\\$Obfuz\\$ConstFieldHolder\\$\\d+)\\s*\\{')
    for hm in holder_re.finditer(src):
        holder = hm.group(1)
        brace = src.find('{', hm.start())
        close = _find_matching(src, brace, '{', '}')
        if close < 0:
            continue
        block = src[brace + 1:close]
        types: Dict[str, str] = {}
        for tm in re.finditer('public static ([\\w\\[\\]\\.<>?]+) (\\$Obfuz\\$RVA_Value\\d+);', block):
            types[tm.group(2)] = tm.group(1)
        for am in re.finditer('(\\$Obfuz\\$RVA_Value\\d+) = EncryptionService<([^>]+)>\\.DecryptFromRva(Int|Long|Float|Double|String|Bytes)\\((\\$Obfuz\\$RVA\\$\\d+\\.\\$RVA_Value\\d+), ([-0-9, ]+)\\);', block):
            var, scope, kind, arr, argstr = am.groups()
            args = [int(x.strip()) for x in argstr.split(',') if x.strip()]
            if len(args) < 3:
                continue
            consts[holder + '.' + var] = (types.get(var, 'int'), scope, arr, args[0], args[1], args[2] if len(args) > 2 else 0)
    return (arrays, consts)

def _format_literal(kind: str, value: Any) -> str:
    if kind in ('Int', 'int', 'Bool', 'bool'):
        return str(int(value))
    if kind in ('Long', 'long'):
        return f'{int(value)}L'
    if kind in ('Float', 'float'):
        v = float(value)
        if math.isnan(v):
            return 'float.NaN'
        if math.isinf(v):
            return 'float.PositiveInfinity' if v > 0 else 'float.NegativeInfinity'
        t = f'{v:.9g}'
        if 'e' not in t and '.' not in t:
            t += '.0'
        return t + 'f'
    if kind in ('Double', 'double'):
        v = float(value)
        if math.isnan(v):
            return 'double.NaN'
        if math.isinf(v):
            return 'double.PositiveInfinity' if v > 0 else 'double.NegativeInfinity'
        t = repr(v)
        if 'e' not in t and '.' not in t:
            t += '.0'
        return t + 'd'
    if kind in ('String', 'string'):
        return _csharp_quote(str(value))
    return str(value)

def _csharp_quote(s: str) -> str:
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"').replace('\n', '\\n').replace('\r', '\\r').replace('\t', '\\t') + '"'

def _signed32(x: int) -> int:
    x &= 4294967295
    return x - 4294967296 if x >= 2147483648 else x
_INT_OPS = {'*': lambda a, b: _signed32(a * b), '^': lambda a, b: _signed32(a & 4294967295 ^ b & 4294967295), '&': lambda a, b: _signed32(a & 4294967295 & (b & 4294967295)), '|': lambda a, b: _signed32(a & 4294967295 | b & 4294967295), '+': lambda a, b: _signed32(a + b)}

def _fold_int_ops(src: str) -> Tuple[str, int]:
    total = 0
    for op in ('*', '^', '&', '|', '+'):
        pat = re.compile('(?<![\\w\\.\\)])(-?\\d+)\\s*' + re.escape(op) + '\\s*(-?\\d+)(?![\\w\\.\\(])')
        while True:
            ns, n = pat.subn(lambda m, op=op: str(_INT_OPS[op](int(m.group(1)), int(m.group(2)))), src)
            if n == 0:
                break
            src = ns
            total += n
    return (src, total)

def _remove_class_block(src: str, class_pattern: str) -> Tuple[str, int]:
    removed = 0
    while True:
        m = re.search(class_pattern, src)
        if not m:
            break
        start = m.start()
        brace = src.find('{', m.end() - 1)
        if brace < 0:
            break
        depth = 0
        end = None
        for i in range(brace, len(src)):
            ch = src[i]
            if ch == '{':
                depth += 1
            elif ch == '}':
                depth -= 1
                if depth == 0:
                    end = i + 1
                    break
        if end is None:
            break
        while end < len(src) and src[end] in '\r\n':
            end += 1
        src = src[:start] + src[end:]
        removed += 1
    return (src, removed)

def _find_matching(text: str, start: int, open_ch: str, close_ch: str) -> int:
    depth = 0
    i = start
    in_str = None
    while i < len(text):
        ch = text[i]
        if in_str:
            if ch == '\\':
                i += 2
                continue
            if ch == in_str:
                in_str = None
        elif ch in ('"', "'"):
            in_str = ch
        elif ch == open_ch:
            depth += 1
        elif ch == close_ch:
            depth -= 1
            if depth == 0:
                return i
        i += 1
    return -1

def _looks_like_generic(text: str, pos: int) -> bool:
    i = pos + 1
    depth = 0
    paren = 0
    inner: List[str] = []
    while i < len(text):
        ch = text[i]
        if ch == '<':
            depth += 1
            inner.append(ch)
        elif ch == '>':
            if depth == 0:
                s = ''.join(inner)
                if paren != 0 or not s.strip():
                    return False
                if not re.fullmatch('[A-Za-z0-9_\\.\\?\\[\\]<>,(): ]+', s):
                    return False
                if not re.search('[A-Za-z_]', s):
                    return False
                return True
            depth -= 1
            inner.append(ch)
        elif ch == '(':
            paren += 1
            inner.append(ch)
        elif ch == ')':
            if paren == 0:
                return False
            paren -= 1
            inner.append(ch)
        elif ch in '{};=&|+-*/"\'':
            return False
        elif ch == ',':
            inner.append(ch)
        else:
            inner.append(ch)
        i += 1
    return False

def _split_top_level(text: str, sep: str=',') -> List[str]:
    out: List[str] = []
    depth = 0
    angle = 0
    last = 0
    in_str = None
    i = 0
    while i < len(text):
        ch = text[i]
        if in_str:
            if ch == '\\':
                i += 2
                continue
            if ch == in_str:
                in_str = None
        elif ch in ('"', "'"):
            in_str = ch
        elif ch in '([{':
            depth += 1
        elif ch in ')]}':
            depth -= 1
        elif ch == '<':
            if _looks_like_generic(text, i):
                angle += 1
            elif i + 1 < len(text) and text[i + 1] == '>':
                i += 1
        elif ch == '>':
            if angle > 0:
                angle -= 1
        elif ch == sep and depth == 0 and (angle == 0):
            out.append(text[last:i])
            last = i + 1
        i += 1
    out.append(text[last:])
    return out

def _strip_outer_parens(s: str) -> str:
    s = s.strip()
    if s.startswith('(') and _find_matching(s, 0, '(', ')') == len(s) - 1:
        return s[1:-1].strip()
    return s

def _parse_int_literal(s: str) -> Optional[int]:
    t = s.strip()
    while True:
        t2 = re.sub('^\\((?:int|Int32|byte|sbyte|short|ushort|long|uint|ulong|byte)\\)\\s*', '', t).strip()
        t3 = _strip_outer_parens(t2)
        if t3 != t2:
            t = t3
            continue
        t = t2
        break
    m = re.fullmatch('(-?\\d+)(?:u|U|L|l|null)?', t)
    if m:
        return int(m.group(1))
    return None

def _qualify_dispatch_calls(text: str) -> str:
    return re.sub('(?<![\\.\\w$])\\$Obfuz\\$Dispatch_(?=[\\w$]+\\s*\\()', '$Obfuz$ProxyCall.$Obfuz$Dispatch_', text)

def _pointer_arg_inner(arg: str) -> Optional[str]:
    arg = arg.strip()
    m = re.fullmatch('\\(UIntPtr\\)\\s*System\\.Runtime\\.CompilerServices\\.Unsafe\\.AsPointer\\(ref\\s+(.+)\\)', arg)
    if m:
        return m.group(1).strip()
    m = re.fullmatch('\\(UIntPtr\\)\\s*\\(\\s*&\\s*(.+?)\\s*\\)', arg)
    if m:
        return m.group(1).strip()
    return None

def _format_local_block(local_funcs_text: str, call_stmt: str, indent: str) -> str:
    inner = indent + '\t'
    lines = local_funcs_text.rstrip().splitlines()
    nonempty = [l for l in lines if l.strip()]
    common = min((len(l) - len(l.lstrip(' \t')) for l in nonempty)) if nonempty else 0
    out = ['{']
    for l in lines:
        if not l.strip():
            out.append('')
        else:
            out.append(inner + l[common:])
    out.append(inner + call_stmt.rstrip(';').strip() + ';')
    out.append(indent + '}')
    return '\n'.join(out)

class DispatchDef:

    def __init__(self, name: str, params: List[str], sel_idx: int, kind: str, cases: Dict[Optional[int], str], pre_locals: Dict[str, str], complex: bool=False, local_funcs: str=''):
        self.name = name
        self.params = params
        self.sel_idx = sel_idx
        self.kind = kind
        self.cases = cases
        self.pre_locals = pre_locals
        self.complex = complex
        self.local_funcs = local_funcs

def _parse_dispatch_class(src: str) -> Tuple[Dict[str, DispatchDef], Optional[Tuple[int, int]]]:
    m = re.search('internal sealed class \\$Obfuz\\$ProxyCall\\s*\\{', src)
    if not m:
        return ({}, None)
    brace = src.find('{', m.start())
    close = _find_matching(src, brace, '{', '}')
    if close < 0:
        return ({}, None)
    block = src[brace:close + 1]
    defs: Dict[str, DispatchDef] = {}
    pos = 0
    header_re = re.compile('public\\s+(?:unsafe\\s+)?static\\s+(.+?)\\s+(\\$Obfuz\\$Dispatch_[\\w$]+)\\s*\\(')
    while True:
        hm = header_re.search(block, pos)
        if not hm:
            break
        ret_type = hm.group(1).strip()
        name = hm.group(2)
        popen = hm.end() - 1
        pclose = _find_matching(block, popen, '(', ')')
        if pclose < 0:
            break
        params_raw = block[popen + 1:pclose].strip()
        after = block[pclose + 1:]
        brace_m = re.match('\\s*\\{', after)
        if not brace_m:
            pos = pclose + 1
            continue
        bopen = pclose + 1 + brace_m.end() - 1
        bclose = _find_matching(block, bopen, '{', '}')
        if bclose < 0:
            break
        body = block[bopen + 1:bclose]
        pos = bclose + 1
        params: List[str] = []
        ok = True
        if params_raw:
            for p in _split_top_level(params_raw):
                pm = re.search('(P_\\d+)\\s*$', p.strip())
                if not pm:
                    ok = False
                    break
                params.append(pm.group(1))
        if not ok or not params:
            continue
        sel_idx = len(params) - 1
        kind = 'stmt'
        cases: Dict[Optional[int], str] = {}
        pre_locals: Dict[str, str] = {}
        complex_flag = False
        local_funcs_text = ''
        sm = re.search('return\\s+(P_\\d+)\\s+switch\\s*\\{', body)
        if sm:
            kind = 'expr'
            sopen = sm.end() - 1
            sclose = _find_matching(body, sopen, '{', '}')
            if sclose < 0:
                continue
            entries = body[sopen + 1:sclose]
            for ent in _split_top_level(entries):
                ent = ent.strip()
                if not ent:
                    continue
                arrow = ent.find('=>')
                if arrow < 0:
                    continue
                key_s = _strip_outer_parens(ent[:arrow].strip())
                expr = ent[arrow + 2:].strip()
                if key_s == '_':
                    cases[None] = expr
                else:
                    kv = _parse_int_literal(key_s)
                    if kv is not None:
                        cases[kv] = expr
        else:
            sm = re.search('switch\\s*\\((P_\\d+)\\)\\s*\\{', body)
            if sm:
                sopen = body.find('{', sm.start())
                sclose = _find_matching(body, sopen, '{', '}')
                if sclose < 0:
                    continue
                switch_body = body[sopen + 1:sclose]
                label_re = re.compile('(?m)^\\s*(case\\s+(-?\\d+)\\s*:|default\\s*:)')
                matches = list(label_re.finditer(switch_body))
                if not matches:
                    pre = body[:sm.start()].strip()
                    if pre:
                        for line in pre.splitlines():
                            line = line.strip()
                            if not line:
                                continue
                            lm = re.match('(?:byte|sbyte|short|ushort|int|uint|long|ulong|float|double|bool|var)\\s+(\\w+)\\s*=\\s*(.+?);$', line)
                            if lm:
                                pre_locals[lm.group(1)] = lm.group(2).strip()
                            else:
                                complex_flag = True
                    after = body[sclose + 1:].strip()
                    semi = after.find(';')
                    if semi >= 0:
                        direct = after[:semi].strip()
                        rest = after[semi + 1:].strip()
                    else:
                        direct = after.strip()
                        rest = ''
                    if direct.startswith('return '):
                        direct = direct[7:].strip()
                    if rest:
                        if direct and '{' in rest and ('}' in rest):
                            local_funcs_text = rest
                            cases[None] = direct
                        else:
                            complex_flag = True
                    elif direct and ';' not in direct and ('\n\t\t\t\t' not in direct):
                        cases[None] = direct
                    else:
                        complex_flag = True
                for idx, lm in enumerate(matches):
                    seg_end = matches[idx + 1].start() if idx + 1 < len(matches) else len(switch_body)
                    seg = switch_body[lm.end():seg_end].strip()
                    if seg.startswith('{') and _find_matching(seg, 0, '{', '}') == len(seg) - 1:
                        seg = seg[1:-1].strip()
                    seg = re.sub('\\bbreak\\s*;\\s*$', '', seg).strip()
                    key = None if lm.group(2) is None else int(lm.group(2))
                    if seg.endswith(';'):
                        seg = seg[:-1].strip()
                    if not seg or '\n\t\t\t\t' in seg or ';' in seg:
                        if len(seg) > 0:
                            complex_flag = True
                        continue
                    if seg.startswith('return '):
                        seg = seg[7:].strip()
                    if seg.startswith('return ref '):
                        seg = seg[11:].strip()
                    cases[key] = seg
                pre = body[:sm.start()].strip()
                if pre:
                    for line in pre.splitlines():
                        line = line.strip()
                        if not line:
                            continue
                        lm = re.match('(?:byte|sbyte|short|ushort|int|uint|long|ulong|float|double|bool|var)\\s+(\\w+)\\s*=\\s*(.+?);$', line)
                        if lm:
                            pre_locals[lm.group(1)] = lm.group(2).strip()
                        else:
                            complex_flag = True
        if kind == 'expr' and sm:
            pre = body[:sm.start()].strip()
            if pre:
                for line in pre.splitlines():
                    line = line.strip()
                    if not line:
                        continue
                    lm = re.match('(?:byte|sbyte|short|ushort|int|uint|long|ulong|float|double|bool|var)\\s+(\\w+)\\s*=\\s*(.+?);$', line)
                    if lm:
                        pre_locals[lm.group(1)] = lm.group(2).strip()
                    else:
                        complex_flag = True
        if ret_type.strip() == 'void':
            kind = 'stmt' if kind != 'expr' else kind
        defs[name] = DispatchDef(name, params, sel_idx, kind, cases, pre_locals, complex_flag, local_funcs_text)
    return (defs, (m.start(), close + 1))

class ObfuzTransformer:

    def __init__(self, src: str, dll_path: Path, key_static: bytes, key_dynamic: Optional[bytes], vm_exe: Path, work_dir: Path, verbose: bool=True):
        self.src = src
        self.dll_path = dll_path
        self.key_static = key_static
        self.key_dynamic = key_dynamic
        self.vm_exe = vm_exe
        self.work_dir = work_dir
        self.verbose = verbose
        self.stats: Dict[str, int] = {'const_total': 0, 'const_subst': 0, 'int_folds': 0, 'dispatch_defs': 0, 'proxy_calls': 0, 'proxy_resolved': 0, 'proxy_unresolved': 0, 'classes_removed': 0, 'flattened': 0}

    def log(self, *args: Any) -> None:
        if self.verbose:
            print(*args, flush=True)

    def decrypt_constants(self) -> Dict[str, str]:
        arrays, consts = _extract_cctors(self.src)
        if not consts:
            return {}
        data, rvas = _parse_rebuilt_meta(self.dll_path)
        req: List[str] = []
        used_key = 'static'
        for arrref, (fieldfull, size, ops, salt) in arrays.items():
            rva = rvas.get(fieldfull)
            if rva is None:
                continue
            off = _rva_to_off(data, rva)
            req.append(f'ARRAY\t{arrref}\t{ops}\t{salt}\t{data[off:off + size].hex()}')
        keymap = {'DefaultStaticEncryptionScope': ('static', self.key_static), 'DefaultDynamicEncryptionScope': ('dynamic', self.key_dynamic)}
        for fullref, (typ, scope, arrref, off, ops, salt) in consts.items():
            kind = consts.get(fullref)
            kind_name = kind[0] if False else None
        const_kinds: Dict[str, str] = {}
        for m in re.finditer('(\\$Obfuz\\$ConstFieldHolder\\$\\d+\\.\\$Obfuz\\$RVA_Value\\d+) = EncryptionService<([^>]+)>\\.DecryptFromRva(Int|Long|Float|Double|String|Bytes)\\(', self.src):
            const_kinds[m.group(1)] = m.group(3)
        for fullref, (typ, scope, arrref, off, ops, salt) in consts.items():
            kind = const_kinds.get(fullref, 'Int')
            code = {'Int': 'INT', 'Long': 'LONG', 'Float': 'FLOAT', 'Double': 'DOUBLE'}.get(kind)
            if not code:
                continue
            req.append(f'{code}\t{fullref}\t{arrref}\t{off}\t{ops}\t{salt}')
        self.work_dir.mkdir(parents=True, exist_ok=True)
        req_path = self.work_dir / 'obfuz_req.txt'
        out_path = self.work_dir / 'obfuz_out.txt'
        key_path = self.work_dir / 'obfuz_key.txt'
        key_path.write_text(self.key_static.hex(), encoding='ascii')
        req_path.write_text('\n'.join(req), encoding='utf-8')
        subprocess.run(['mono', str(self.vm_exe), str(key_path), str(req_path), str(out_path)], check=True, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE)
        vals: Dict[str, str] = {}
        for line in out_path.read_text(encoding='utf-8').splitlines():
            name, val = line.split('\t', 1)
            kind = const_kinds.get(name, 'Int')
            if kind in ('Int',):
                vals[name] = _format_literal('Int', int(val))
            elif kind == 'Long':
                vals[name] = _format_literal('Long', int(val))
            elif kind == 'Float':
                vals[name] = _format_literal('Float', struct.unpack('<f', bytes.fromhex(val))[0])
            elif kind == 'Double':
                vals[name] = _format_literal('Double', struct.unpack('<d', bytes.fromhex(val))[0])
        self.stats['const_total'] = len(consts)
        self.stats['const_decrypted'] = len(vals)
        return vals

    def substitute_constants(self, vals: Dict[str, str]) -> None:
        if not vals:
            return
        pat = re.compile('\\$Obfuz\\$ConstFieldHolder\\$\\d+\\.\\$Obfuz\\$RVA_Value\\d+')
        before = len(self.src)
        n = 0

        def rep(m: re.Match) -> str:
            nonlocal n
            v = vals.get(m.group(0))
            if v is None:
                return m.group(0)
            n += 1
            return v
        self.src = pat.sub(rep, self.src)
        self.stats['const_subst'] = n

    def resolve_proxies(self) -> None:
        defs, span = _parse_dispatch_class(self.src)
        self.stats['dispatch_defs'] = len(defs)
        if not defs:
            return
        pre = _qualify_dispatch_calls(self.src[:span[0]])
        mid = self.src[span[0]:span[1]]
        post = _qualify_dispatch_calls(self.src[span[1]:])
        resolved = 0
        unresolved = 0
        total_calls = 0
        prefix = '$Obfuz$ProxyCall.$Obfuz$Dispatch_'

        def transform(text: str, depth: int=0) -> str:
            nonlocal resolved, unresolved, total_calls
            if depth > 6:
                return text
            out: List[str] = []
            i = 0
            while True:
                idx = text.find(prefix, i)
                if idx < 0:
                    out.append(text[i:])
                    break
                out.append(text[i:idx])
                j = idx + len(prefix)
                while j < len(text) and (text[j].isalnum() or text[j] in '_$'):
                    j += 1
                name = '$Obfuz$Dispatch_' + text[idx + len(prefix):j]
                if j >= len(text) or text[j] != '(':
                    out.append(text[idx:j])
                    i = j
                    continue
                close = _find_matching(text, j, '(', ')')
                if close < 0:
                    out.append(text[idx:j + 1])
                    i = j + 1
                    continue
                arg_text = text[j + 1:close]
                total_calls += 1
                arg_text2 = transform(_qualify_dispatch_calls(arg_text), depth + 1)
                args = _split_top_level(arg_text2)
                d = defs.get(name)
                repl: Optional[str] = None
                consume_semi = False
                consume_pos = close + 1
                if d is not None and len(args) == len(d.params):
                    sel = _parse_int_literal(args[d.sel_idx])
                    target: Optional[str] = None
                    if sel is not None and sel in d.cases:
                        target = d.cases[sel]
                    elif None in d.cases:
                        target = d.cases[None]
                    if target is not None:
                        tgt = target
                        for lname, rhs in d.pre_locals.items():
                            tgt = re.sub('\\b' + re.escape(lname) + '\\b', lambda m, rhs=rhs: '(' + rhs + ')', tgt)
                        handled_params: set = set()
                        for pi, pname in enumerate(d.params):
                            if pi == d.sel_idx:
                                continue
                            for patstr in ['ref \\*\\(([^)]+)\\*\\)' + re.escape(pname), 'out \\*\\(([^)]+)\\*\\)' + re.escape(pname)]:
                                pm = re.search(patstr, tgt)
                                if pm:
                                    arg = args[pi].strip()
                                    inner = _pointer_arg_inner(arg)
                                    if inner is not None:
                                        prefix_kw = 'out' if patstr.startswith('out') else 'ref'
                                        tgt = re.sub(patstr, lambda m, s=prefix_kw + ' ' + inner: s, tgt)
                                        handled_params.add(pi)
                        for pi, pname in enumerate(d.params):
                            if pi == d.sel_idx or pi in handled_params:
                                continue
                            arg = args[pi].strip()
                            if arg.startswith(('ref ', 'out ', 'in ')):
                                handled_params.add(-888)
                                break
                            if not arg:
                                repl = None
                                break
                            tgt = re.sub('\\b' + re.escape(pname) + '\\b', lambda m, arg=arg: '(' + arg + ')', tgt)
                        if -888 not in handled_params:
                            tgt = tgt.strip()
                            if tgt.startswith('ref '):
                                tgt = tgt[4:].strip()
                            if tgt.startswith('return '):
                                tgt = tgt[7:].strip()
                            if tgt.endswith(';'):
                                tgt = tgt[:-1].strip()
                            if tgt:
                                if d.local_funcs:
                                    line_start = text.rfind('\n', 0, idx) + 1
                                    line_prefix = text[line_start:idx]
                                    k = close + 1
                                    while k < len(text) and text[k] in ' \t':
                                        k += 1
                                    has_semi = k < len(text) and text[k] == ';'
                                    if line_prefix.strip() == '' and has_semi:
                                        lf = d.local_funcs
                                        lf_ok = True
                                        for lname, rhs in d.pre_locals.items():
                                            lf = re.sub('\\b' + re.escape(lname) + '\\b', lambda m, rhs=rhs: '(' + rhs + ')', lf)
                                        for pi, pname in enumerate(d.params):
                                            arg_lf = args[pi].strip()
                                            if not arg_lf or arg_lf.startswith(('ref ', 'out ', 'in ')):
                                                lf_ok = False
                                                break
                                            lf = re.sub('\\b' + re.escape(pname) + '\\b', lambda m, a=arg_lf: '(' + a + ')', lf)
                                        if lf_ok:
                                            lf = _qualify_dispatch_calls(lf)
                                            tgt = _qualify_dispatch_calls(tgt)
                                            if prefix in lf:
                                                lf = transform(lf, depth + 1)
                                            if prefix in tgt:
                                                tgt = transform(tgt, depth + 1)
                                            repl = _format_local_block(lf, tgt, line_prefix)
                                            consume_semi = True
                                            consume_pos = k
                                        else:
                                            repl = None
                                    else:
                                        repl = None
                                else:
                                    tgt2 = _qualify_dispatch_calls(tgt)
                                    if prefix in tgt2:
                                        tgt2 = transform(tgt2, depth + 1)
                                    repl = tgt2
                if repl is not None:
                    out.append(repl)
                    resolved += 1
                else:
                    out.append(text[idx:j] + '(' + arg_text2 + ')')
                    unresolved += 1
                i = consume_pos + 1 if consume_semi else close + 1
            return ''.join(out)
        pre2 = transform(pre)
        post2 = transform(post)
        self.src = pre2 + mid + post2
        self.src, folds = _fold_int_ops(self.src)
        self.stats['int_folds'] += folds
        self.stats['proxy_calls'] = total_calls
        self.stats['proxy_resolved'] = resolved
        self.stats['proxy_unresolved'] = unresolved

    def cleanup_classes(self) -> None:
        removed = 0
        ch_refs = self.src.count('$Obfuz$ConstFieldHolder') - len(re.findall('(?:class|static) \\$Obfuz\\$ConstFieldHolder\\$\\d+', self.src))
        if ch_refs <= 0:
            self.src, n = _remove_class_block(self.src, 'internal class \\$Obfuz\\$ConstFieldHolder\\$\\d+\\s*\\{')
            removed += n
        backup = self.src
        self.src, n = _remove_class_block(self.src, 'internal class \\$Obfuz\\$RVA\\$\\d+\\s*\\{')
        if '$Obfuz$RVA$' in self.src:
            self.src = backup
        else:
            removed += n
        backup = self.src
        self.src, n = _remove_class_block(self.src, 'internal sealed class \\$Obfuz\\$ProxyCall\\s*\\{')
        if re.search('\\$Obfuz\\$ProxyCall\\.\\$Obfuz\\$Dispatch_[\\w$]+\\s*\\(', self.src) or re.search('\\$Obfuz\\$Dispatch_[\\w$]+\\s*\\(', self.src):
            self.src = backup
        else:
            removed += n
        self.stats['classes_removed'] = removed

    def run(self) -> Tuple[str, Dict[str, int]]:
        vals = self.decrypt_constants()
        self.substitute_constants(vals)
        self.src, folds = _fold_int_ops(self.src)
        self.stats['int_folds'] += folds
        self.resolve_proxies()
        try:
            from VirtualCircleObfuzFlatten import flatten_state_machines
            self.src, flat, flat_skipped = flatten_state_machines(self.src)
            self.stats['flattened'] = flat
            self.stats['flatten_skipped'] = flat_skipped
        except Exception:
            pass
        self.cleanup_classes()
        return (self.src, self.stats)

def _ensure_vm_exe(master_dir: Path, work_dir: Path) -> Path:
    work_dir.mkdir(parents=True, exist_ok=True)
    exe = work_dir / 'obfuz_vm.exe'
    if exe.is_file():
        return exe
    cands = [master_dir / 'HotfixDecompiled' / 'Obfuz.Runtime' / 'Obfuz.Runtime.cs', master_dir / 'HotfixDecompiled' / 'Obfuz.Runtime' / 'Obfuz.Runtime.decompiled.cs']
    src_path = next((p for p in cands if p.is_file()), None)
    src = ''
    if src_path is not None:
        src = src_path.read_text(encoding='utf-8', errors='replace')
    else:
        rt_dir = master_dir / 'HotfixDecompiled' / 'Obfuz.Runtime'
        if rt_dir.is_dir():
            for p in sorted(rt_dir.rglob('*.cs')):
                txt = p.read_text(encoding='utf-8', errors='replace')
                if 'class GeneratedEncryptionVirtualMachine' in txt:
                    src = txt
                    src_path = p
                    break
    if src_path is None:
        raise FileNotFoundError('无法找到 Obfuz.Runtime 反编译源以生成解密 VM')
    idx = src.find('namespace Obfuz.EncryptionVM')
    if idx < 0:
        raise ValueError('Obfuz.Runtime 中未找到 GeneratedEncryptionVirtualMachine')
    vm = src[idx:]
    vm = re.sub('\\bvalue >>> (\\d+)', lambda m: f'(int)((uint)value >> {m.group(1)})', vm)
    prog = work_dir / 'Program.cs'
    prog.write_text(VM_BASE_HEADER + '\n' + vm + '\n' + VM_PROGRAM_BODY, encoding='utf-8')
    mcs = shutil.which('mcs')
    if not mcs:
        raise RuntimeError('需要 mcs 编译 Obfuz VM helper')
    r = subprocess.run([mcs, '-unsafe', '-optimize+', f'-out:{exe}', str(prog)], capture_output=True, text=True)
    if r.returncode != 0:
        raise RuntimeError('mcs 编译失败: ' + (r.stdout + r.stderr)[:2000])
    return exe

def _find_key(master_dir: Path, name: str) -> bytes:
    cands = [master_dir / 'ExtraConfigs' / 'bin_Data' / 'raw' / f'{name}.bytes', master_dir / 'ExtraConfigs' / 'bin_Data' / f'{name}.json']
    for p in cands:
        if p.is_file():
            return p.read_bytes()
    for p in (master_dir / 'ExtraConfigs').rglob(f'{name}*'):
        if p.is_file():
            return p.read_bytes()
    raise FileNotFoundError(f'未找到 Obfuz 密钥文件 {name}（请先导出 ExtraConfigs）')

def deobfuscate_file(cs_path: Path, dll_path: Path, vm_exe: Path, work_dir: Path, key_static: bytes, key_dynamic: Optional[bytes], verbose: bool=True) -> Tuple[Dict[str, int], str]:
    src = cs_path.read_text(encoding='utf-8', errors='replace')
    if '$Obfuz$' not in src:
        stats = {'const_total': 0, 'const_subst': 0, 'int_folds': 0, 'dispatch_defs': 0, 'proxy_calls': 0, 'proxy_resolved': 0, 'proxy_unresolved': 0, 'classes_removed': 0, 'flattened': 0, 'flatten_skipped': 0, 'const_decrypted': 0, 'skipped_no_obfuz': 1}
        return (stats, src)
    tr = ObfuzTransformer(src, dll_path, key_static, key_dynamic, vm_exe, work_dir, verbose=verbose)
    out, stats = tr.run()
    return (stats, out)

def _deobf_worker(task: Tuple[str, str, str, str, str, bytes, Optional[bytes], str, bool]):
    asm, cs_path_s, dll_path_s, vm_exe_s, work_dir_s, key_static, key_dynamic, out_path_s, remove_old = task
    try:
        stats, out = deobfuscate_file(Path(cs_path_s), Path(dll_path_s), Path(vm_exe_s), Path(work_dir_s), key_static, key_dynamic, verbose=False)
        out_path = Path(out_path_s)
        out_path.parent.mkdir(parents=True, exist_ok=True)
        out_path.write_text(out, encoding='utf-8')
        cs_path = Path(cs_path_s)
        if remove_old and cs_path != out_path and cs_path.exists():
            cs_path.unlink()
        return (asm, stats, None)
    except Exception as exc:
        return (asm, None, f'{type(exc).__name__}: {exc}')

def main(argv: Optional[Sequence[str]]=None) -> int:
    from VirtualCircleCommon import ensure_assets
    ensure_assets()
    ap = argparse.ArgumentParser(description='Obfuz 反编译 C# 去混淆后处理')
    ap.add_argument('--master', default=str(ROOT_DIR / 'MasterData'))
    ap.add_argument('--hotfix-dir', default='')
    ap.add_argument('--decompiled-dir', default='')
    ap.add_argument('--only', default='', help='逗号分隔的程序集名')
    ap.add_argument('--work-dir', default=str(Path(tempfile.gettempdir()) / 'vc_obfuz_work'))
    ap.add_argument('--keep-decompiled-suffix', action='store_true')
    ap.add_argument('--dry-run', action='store_true')
    ap.add_argument('-j', '--jobs', type=int, default=3, help='并行进程数（默认 3）')
    args = ap.parse_args(argv)
    master = Path(args.master).resolve()
    hotfix_dir = Path(args.hotfix_dir).resolve() if args.hotfix_dir else master / 'HotfixDLLs'
    decomp_dir = Path(args.decompiled_dir).resolve() if args.decompiled_dir else master / 'HotfixDecompiled'
    work_dir = Path(args.work_dir)
    only = [x.strip() for x in args.only.split(',') if x.strip()]
    started = time.time()
    total: Dict[str, Any] = {'assemblies': {}, 'totals': {}}
    tasks = []
    for asm_dir in sorted(decomp_dir.iterdir()) if decomp_dir.is_dir() else []:
        if not asm_dir.is_dir():
            continue
        asm = asm_dir.name
        if only and asm not in only:
            continue
        cs_plain = asm_dir / f'{asm}.cs'
        cs_dec = asm_dir / f'{asm}.decompiled.cs'
        cs_path = cs_plain if cs_plain.is_file() else cs_dec if cs_dec.is_file() else None
        if cs_path is None:
            continue
        dll_path = hotfix_dir / f'{asm}.dll'
        if not dll_path.is_file():
            print(f'[skip] {asm}: 无热更 DLL', flush=True)
            continue
        out_path = asm_dir / f'{asm}.cs'
        remove_old = cs_path != out_path
        tasks.append((asm, str(cs_path), str(dll_path), '', str(work_dir / asm), b'', None, str(out_path), remove_old))
    if not tasks:
        print('[skip] 无可处理的单文件 C#（可能已拆分）', flush=True)
        return 0
    has_obfuz = False
    for task in tasks:
        try:
            if b'$Obfuz$' in Path(task[1]).read_bytes():
                has_obfuz = True
                break
        except OSError:
            continue
    if not has_obfuz:
        print('[skip] 无 Obfuz 残留', flush=True)
        return 0
    vm_exe = _ensure_vm_exe(master, work_dir)
    key_static = _find_key(master, 'defaultStaticSecretKey')
    try:
        key_dynamic = _find_key(master, 'defaultDynamicSecretKey')
    except FileNotFoundError:
        key_dynamic = None
    tasks = [(t[0], t[1], t[2], str(vm_exe), t[4], key_static, key_dynamic, t[7], t[8]) for t in tasks]
    if args.dry_run:
        print(f'[dry-run] {len(tasks)} 个程序集待处理', flush=True)
        return 0
    results = []
    jobs = max(1, int(args.jobs or 1))
    if jobs > 1 and len(tasks) > 1:
        from concurrent.futures import ProcessPoolExecutor
        with ProcessPoolExecutor(max_workers=jobs) as ex:
            for res in ex.map(_deobf_worker, tasks):
                results.append(res)
                asm, stats, err = res
                if err:
                    print(f'[ERR] {asm}: {err}', flush=True)
                else:
                    print(f"[ok] {asm}: const {stats.get('const_subst', 0)}/{stats.get('const_total', 0)} proxy {stats.get('proxy_resolved', 0)}/{stats.get('proxy_calls', 0)} unresolved {stats.get('proxy_unresolved', 0)} flatten {stats.get('flattened', 0)}", flush=True)
    else:
        for task in tasks:
            res = _deobf_worker(task)
            results.append(res)
            asm, stats, err = res
            if err:
                print(f'[ERR] {asm}: {err}', flush=True)
            else:
                print(f"[ok] {asm}: const {stats.get('const_subst', 0)}/{stats.get('const_total', 0)} proxy {stats.get('proxy_resolved', 0)}/{stats.get('proxy_calls', 0)} unresolved {stats.get('proxy_unresolved', 0)} flatten {stats.get('flattened', 0)}", flush=True)
    for asm, stats, err in results:
        total['assemblies'][asm] = {'error': err} if err else stats
    agg: Dict[str, int] = {}
    for st in total['assemblies'].values():
        if isinstance(st, dict):
            for k, v in st.items():
                if isinstance(v, int):
                    agg[k] = agg.get(k, 0) + v
    total['totals'] = agg
    total['elapsed_sec'] = round(time.time() - started, 1)
    if not args.dry_run:
        (decomp_dir / '_obfuz_deobf.json').write_text(json.dumps(total, ensure_ascii=False, indent=2), encoding='utf-8')
    print('DONE', json.dumps(agg, ensure_ascii=False), 'elapsed', total['elapsed_sec'], flush=True)
    return 0
if __name__ == '__main__':
    raise SystemExit(main())
