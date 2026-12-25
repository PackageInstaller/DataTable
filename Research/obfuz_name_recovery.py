#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从 ilspycmd 反编译树中，用“薄包装类 -> 接口”的镜像方法恢复 Obfuz 混淆后的接口方法名。

原理：Obfuz 3.x 会重命名接口方法及其实现，但会保留部分公开包装类的方法名（例如
ProjectU.BT.AIAgent.CanCastSkill 调用 m_impl.$aAC）。若包装方法体只有一条对接口字段
的委派调用，且包装方法签名与接口声明完全一致，则可高置信度推出 $aAC 的原始名。

用法：python3 obfuz_name_recovery.py [反编译目录] [输出 json]
"""
from __future__ import annotations

import collections
import json
import pathlib
import re
import sys


IFACE_HEAD = re.compile(r'^(?:(?:public|internal)\s+)*interface\s+(\w+)(?:<[^>]+>)?(?:\s*:\s*([^\n]+))?')
IFACE_DECL = re.compile(
    r'^\s*(?:(?:new|virtual|abstract|static|public|protected|internal|private)\s+)*'
    r'([A-Za-z_][\w<>,.\[\] ]*?)\s+(_0024\w+)\s*\(([^)]*)\)\s*;'
)
FIELD_RE = re.compile(
    r'^\t(?:private|protected|public|internal)\s+(?:readonly\s+|static\s+)*'
    r'([A-Za-z_][\w<>,.\[\] ]*?)\s+(m_\w+|_\w+)\s*(?:=|;)'
)
METHOD_RE = re.compile(
    r'^\t(?:public|protected|private|internal)\s+'
    r'(?:(?:static|virtual|override|sealed|abstract|new|extern|unsafe)\s+)*'
    r'([A-Za-z_][\w<>,.\[\] ]*?)\s+(\w+)\s*\(([^)]*)\)\s*$'
)


def split_params(s: str):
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


def norm_params(s: str):
    out = []
    for p in split_params(s):
        p = re.sub(r'^\s*(ref|out|in|params)\s+', lambda m: m.group(1) + ' ', p.strip())
        m = re.match(r'^(.*\S)\s+\w+$', p)
        if m:
            p = m.group(1)
        out.append(re.sub(r'\s+', '', p))
    return out


def norm_ret(s: str) -> str:
    return re.sub(r'\s+', '', s.strip())


def main() -> int:
    root = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else 'MasterData/Assembly-CSharp')
    out_path = pathlib.Path(sys.argv[2] if len(sys.argv) > 2 else 'Research/recovered_names.json')
    if not root.is_dir():
        print('反编译目录不存在:', root)
        return 1

    texts = {}
    iface_names = set()
    iface_bases = collections.defaultdict(set)
    iface_decl = collections.defaultdict(list)  # _0024xxx -> [(ret, params, iface)]
    for p in root.rglob('*.cs'):
        try:
            txt = p.read_text(encoding='utf-8')
        except Exception:
            continue
        texts[p] = txt
        cur = None
        for ln in txt.splitlines():
            mi = IFACE_HEAD.match(ln)
            if mi:
                cur = mi.group(1)
                iface_names.add(cur)
                for b in (mi.group(2) or '').split(','):
                    b = b.strip().split('<')[0].split('.')[-1]
                    if b:
                        iface_bases[cur].add(b)
            m = IFACE_DECL.match(ln)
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

    cand = collections.defaultdict(set)   # target -> {wrapper method names}
    evidence = collections.defaultdict(list)
    for p, txt in texts.items():
        lines = txt.splitlines()
        fields = {}
        for ln in lines:
            m = FIELD_RE.match(ln)
            if m:
                typ, fld = m.group(1).strip(), m.group(2)
                base = typ.split('<')[0].split('.')[-1]
                if base in iface_names:
                    fields[fld] = base
        if not fields:
            continue
        i = 0
        while i < len(lines):
            m = METHOD_RE.match(lines[i])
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
                # 严格模式：方法体必须是唯一一条对接口字段的委派，且直接返回/调用。
                mm = re.match(r'^(?:return\s+)?' + re.escape(fld) + r'\.(_0024\w+)\((.*)\);$', b, re.S)
                if not mm:
                    continue
                call = mm.group(1)
                for dret, dparams, diface in iface_decl.get(call, []):
                    if (is_subiface(field_iface, diface)
                            and norm_ret(dret) == norm_ret(ret)
                            and norm_params(dparams) == norm_params(params)):
                        cand[call].add(name)
                        evidence[call].append({
                            'wrapper': name,
                            'file': str(p.relative_to(root)),
                            'field_type': field_iface,
                            'declaring_interface': diface,
                        })
                        break
            i = j

    names = {}
    conflicts = {}
    for call, wrappers in cand.items():
        if len(wrappers) == 1:
            names[call.replace('_0024', '$')] = next(iter(wrappers))
        else:
            conflicts[call.replace('_0024', '$')] = sorted(wrappers)

    out = {
        'source': str(root),
        'method': 'thin wrapper delegation + exact signature match',
        'count': len(names),
        'names': dict(sorted(names.items())),
        'conflicts': conflicts,
        'evidence': {k: evidence[k] for k in sorted(evidence)},
    }
    out_path.parent.mkdir(parents=True, exist_ok=True)
    out_path.write_text(json.dumps(out, ensure_ascii=False, indent=1), encoding='utf-8')
    print(f'恢复方法名: {len(names)} 个; 冲突跳过: {len(conflicts)} 个 -> {out_path}')
    for k in list(sorted(names))[:10]:
        print(' ', k, '->', names[k])
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
