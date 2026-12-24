from __future__ import annotations
import re
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple
_TYPE_KEYWORDS = {'class', 'struct', 'interface', 'enum', 'delegate', 'record'}
_MODIFIERS = {'public', 'internal', 'private', 'protected', 'static', 'sealed', 'abstract', 'partial', 'unsafe', 'readonly', 'ref', 'file', 'new', 'extern'}

def _skip_string(src: str, i: int) -> int:
    n = len(src)
    if src.startswith('$@"', i) or src.startswith('@$"', i):
        i += 3
        while i < n:
            if src[i] == '"':
                if i + 1 < n and src[i + 1] == '"':
                    i += 2
                    continue
                return i + 1
            i += 1
        return n
    if src.startswith('@"', i):
        i += 2
        while i < n:
            if src[i] == '"':
                if i + 1 < n and src[i + 1] == '"':
                    i += 2
                    continue
                return i + 1
            i += 1
        return n
    if src.startswith('$"', i):
        i += 2
        while i < n:
            if src[i] == '\\':
                i += 2
                continue
            if src[i] == '"':
                return i + 1
            i += 1
        return n
    if src[i] == '"':
        if src.startswith('"""', i):
            end = src.find('"""', i + 3)
            return n if end < 0 else end + 3
        i += 1
        while i < n:
            if src[i] == '\\':
                i += 2
                continue
            if src[i] == '"':
                return i + 1
            i += 1
        return n
    if src[i] == "'":
        i += 1
        while i < n:
            if src[i] == '\\':
                i += 2
                continue
            if src[i] == "'":
                return i + 1
            i += 1
        return n
    return i + 1

def _tokenize(src: str) -> List[Dict[str, Any]]:
    tokens: List[Dict[str, Any]] = []
    i = 0
    n = len(src)
    while i < n:
        ch = src[i]
        if ch in ' \t\r\n':
            i += 1
            continue
        if ch == '/' and i + 1 < n and (src[i + 1] == '/'):
            j = src.find('\n', i + 2)
            i = n if j < 0 else j + 1
            continue
        if ch == '/' and i + 1 < n and (src[i + 1] == '*'):
            j = src.find('*/', i + 2)
            i = n if j < 0 else j + 2
            continue
        if ch == '#':
            j = src.find('\n', i)
            i = n if j < 0 else j + 1
            continue
        if ch == '"' or ch == "'" or (ch in '$@' and i + 1 < n and (src[i + 1] in '"@$' or src[i + 1] == '"')):
            j = _skip_string(src, i)
            if j > i:
                i = j
                continue
        if ch.isalpha() or ch == '_' or (ch == '@' and i + 1 < n and (src[i + 1].isalpha() or src[i + 1] == '_')):
            j = i + 1
            while j < n and (src[j].isalnum() or src[j] == '_'):
                j += 1
            tokens.append({'kind': 'id', 'text': src[i:j], 'start': i, 'end': j})
            i = j
            continue
        tokens.append({'kind': 'punct', 'text': ch, 'start': i, 'end': i + 1})
        i += 1
    return tokens

def _match_brackets(tokens: List[Dict[str, Any]]) -> Dict[int, int]:
    pairs: Dict[int, int] = {}
    stacks = {'{': [], '[': []}
    for idx, tok in enumerate(tokens):
        t = tok['text']
        if t in stacks:
            stacks[t].append(idx)
        elif t == '}' and stacks['{']:
            o = stacks['{'].pop()
            pairs[o] = idx
            pairs[idx] = o
        elif t == ']' and stacks['[']:
            o = stacks['['].pop()
            pairs[o] = idx
            pairs[idx] = o
    return pairs

def _dedent(text: str) -> str:
    lines = text.splitlines()
    indents = [len(l) - len(l.lstrip(' \t')) for l in lines if l.strip()]
    common = min(indents) if indents else 0
    return '\n'.join((l[common:] if l.strip() else '' for l in lines)).strip('\n')

def _sanitize_name(name: str) -> str:
    s = re.sub('[^A-Za-z0-9_.-]+', '_', name).strip('.')
    return s or 'Type'

def _parse_types(src: str) -> Tuple[List[str], List[str], List[Tuple[str, str, str]]]:
    tokens = _tokenize(src)
    pairs = _match_brackets(tokens)
    usings: List[str] = []
    assembly_attrs: List[str] = []
    declarations: List[Tuple[str, str, str]] = []
    ntok = len(tokens)

    def skip_to_semicolon(i: int, end: int) -> int:
        while i < end and tokens[i]['text'] != ';':
            i += 1
        return min(i + 1, end)

    def is_attr_start(i: int, end: int) -> bool:
        if i + 2 >= end or tokens[i]['text'] != '[':
            return False
        if tokens[i + 1]['text'] not in ('assembly', 'module'):
            return False
        return tokens[i + 2]['text'] == ':'
    i = 0
    while i < ntok:
        t = tokens[i]['text']
        if t == 'using':
            j = skip_to_semicolon(i, ntok)
            usings.append(src[tokens[i]['start']:tokens[j - 1]['end']] if j - 1 >= i else src[tokens[i]['start']:tokens[i]['end']] + ';')
            i = j
            continue
        if is_attr_start(i, ntok):
            close = pairs.get(i)
            if close is None:
                break
            assembly_attrs.append(src[tokens[i]['start']:tokens[close]['end']])
            i = close + 1
            continue
        break

    def parse_region(start: int, end: int, namespace: str) -> None:
        idx = start
        while idx < end:
            tok = tokens[idx]
            t = tok['text']
            if t == 'using':
                idx = skip_to_semicolon(idx, end)
                continue
            if t == 'namespace':
                j = idx + 1
                while j < end and tokens[j]['text'] not in ('{', ';'):
                    j += 1
                if j >= end:
                    return
                ns_text = src[tokens[idx]['end']:tokens[j]['start']].strip() if j > idx + 1 else ''
                if tokens[j]['text'] == '{':
                    close = pairs.get(j)
                    if close is None or close > end:
                        return
                    parse_region(j + 1, close, ns_text)
                    idx = close + 1
                else:
                    parse_region(j + 1, end, ns_text)
                    return
                continue
            start_idx = idx
            j = idx
            while j < end and tokens[j]['text'] == '[':
                close = pairs.get(j)
                if close is None or close >= end:
                    break
                j = close + 1
            while j < end and tokens[j]['text'] in _MODIFIERS:
                j += 1
            if j < end and tokens[j]['text'] in _TYPE_KEYWORDS:
                kw = tokens[j]['text']
                k = j + 1
                if kw == 'record' and k < end and (tokens[k]['text'] in ('class', 'struct')):
                    k += 1
                while k < end and tokens[k]['kind'] != 'id':
                    k += 1
                if k >= end:
                    return
                name = tokens[k]['text'].lstrip('@')
                p = k + 1
                while p < end and tokens[p]['text'] not in ('{', ';'):
                    p += 1
                if p >= end:
                    return
                if tokens[p]['text'] == '{':
                    close = pairs.get(p)
                    if close is None or close >= end:
                        return
                    end_idx = close
                else:
                    end_idx = p
                line_start = src.rfind('\n', 0, tokens[start_idx]['start']) + 1
                raw = src[line_start:tokens[end_idx]['end']]
                declarations.append((namespace, _dedent(raw), name))
                idx = end_idx + 1
                continue
            if t == '{':
                close = pairs.get(idx)
                idx = close + 1 if close is not None and close < end else idx + 1
                continue
            idx += 1
    parse_region(i, ntok, '')
    return (usings, assembly_attrs, declarations)

def split_assembly_file(cs_file: Path, out_dir: Optional[Path]=None, delete_source: bool=True) -> Dict[str, Any]:
    cs_file = Path(cs_file)
    out_dir = Path(out_dir) if out_dir else cs_file.parent
    src = cs_file.read_text(encoding='utf-8', errors='replace')
    usings, assembly_attrs, declarations = _parse_types(src)
    out_dir.mkdir(parents=True, exist_ok=True)
    global_usings = []
    for line in usings:
        line = line.strip()
        if not line:
            continue
        if line.startswith('global using'):
            global_usings.append(line)
        else:
            global_usings.append('global ' + line)
    if global_usings:
        (out_dir / 'GlobalUsings.cs').write_text('\n'.join(global_usings) + '\n', encoding='utf-8')
    if assembly_attrs:
        ai = out_dir / 'Properties' / 'AssemblyInfo.cs'
        ai.parent.mkdir(parents=True, exist_ok=True)
        ai.write_text('\n'.join(assembly_attrs) + '\n', encoding='utf-8')
    written: List[str] = []
    used: set = set()
    for namespace, type_text, name in declarations:
        rel_dir = Path(namespace) if namespace else Path('.')
        base = _sanitize_name(name)
        target = out_dir / rel_dir / (base + '.cs')
        k = 2
        while target in used or target.exists():
            target = out_dir / rel_dir / (base + f'_{k}.cs')
            k += 1
        used.add(target)
        target.parent.mkdir(parents=True, exist_ok=True)
        if namespace:
            indented = '\n'.join(('\t' + line if line.strip() else '' for line in type_text.splitlines()))
            body = f'namespace {namespace}\n{{\n{indented}\n}}\n'
        else:
            body = type_text + '\n'
        content = body
        target.write_text(content, encoding='utf-8')
        written.append(str(target))
    if delete_source and cs_file.is_file():
        cs_file.unlink()
    return {'types': len(declarations), 'files': len(written), 'written': written}
