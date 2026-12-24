from __future__ import annotations
import re
from typing import List, Optional, Tuple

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

def _strip_line_for_braces(line: str) -> str:
    out: List[str] = []
    i = 0
    in_str = None
    while i < len(line):
        ch = line[i]
        if in_str:
            if ch == '\\':
                i += 2
                continue
            if ch == in_str:
                in_str = None
        else:
            if ch == '/' and i + 1 < len(line) and (line[i + 1] == '/'):
                break
            if ch in ('"', "'"):
                in_str = ch
            else:
                out.append(ch)
        i += 1
    return ''.join(out)

def _dedent_reindent(text: str, base_indent: str) -> str:
    lines = text.splitlines()
    indents = [len(l) - len(l.lstrip(' \t')) for l in lines if l.strip()]
    common = min(indents) if indents else 0
    res = []
    for l in lines:
        if not l.strip():
            res.append('')
        else:
            res.append(base_indent + '\t' + l[common:])
    return '\n'.join(res)

def _state_label(prefix: int, state: int) -> str:
    return f"__obf_state_{prefix}_{('m' if state < 0 else '')}{abs(state)}"

def _compute_flatten_edits(src: str, m_start: int, counter: int):
    m = re.match('while\\s*\\(\\s*true\\s*\\)\\s*\\{', src[m_start:])
    if not m:
        return None
    while_brace = m_start + m.end() - 1
    while_close = _find_matching(src, while_brace, '{', '}')
    if while_close < 0:
        return None
    body = src[while_brace + 1:while_close]
    sm = re.match('\\s*switch\\s*\\(\\s*(\\w+)\\s*\\)\\s*\\{', body)
    if not sm:
        return None
    var = sm.group(1)
    switch_brace = while_brace + 1 + sm.end() - 1
    switch_close = _find_matching(src, switch_brace, '{', '}')
    if switch_close < 0 or switch_close > while_close:
        return None
    if src[switch_close + 1:while_close].strip():
        return None
    switch_inner = src[switch_brace + 1:switch_close]
    if re.search('\\bwhile\\s*\\(\\s*true\\s*\\)', switch_inner) or re.search('\\bswitch\\s*\\(', switch_inner):
        return None
    decl_pat = re.compile('(?m)^([ \\t]*)(?:int|uint|short|ushort|long|byte|sbyte|var)\\s+' + re.escape(var) + '\\s*=\\s*(-?\\d+)\\s*;[ \\t]*$')
    dm = None
    window_start = max(0, m_start - 6000)
    for mm in decl_pat.finditer(src, window_start, m_start):
        dm = mm
    if dm is None or m_start - dm.end() > 6000:
        return None
    init_state = int(dm.group(2))
    blocks = []
    cur_kind = None
    cur_key = None
    cur_lines: List[str] = []
    depth = 0
    label_re = re.compile('^(case\\s+(-?\\d+)\\s*:|default\\s*:|(IL_[A-Za-z0-9_]+)\\s*:)(.*)$')
    for line in switch_inner.splitlines(keepends=True):
        stripped = line.lstrip(' \t')
        lm = label_re.match(stripped) if depth == 0 else None
        if lm:
            if cur_kind is not None:
                blocks.append((cur_kind, cur_key, cur_lines))
            if lm.group(2) is not None:
                cur_kind, cur_key = ('case', int(lm.group(2)))
            elif lm.group(3) is not None:
                cur_kind, cur_key = ('label', lm.group(3))
            else:
                cur_kind, cur_key = ('default', None)
            rest = lm.group(4)
            cur_lines = [rest + '\n'] if rest.strip() else []
            code = _strip_line_for_braces(rest)
            depth += code.count('{') - code.count('}')
            if depth < 0:
                return None
        else:
            if cur_kind is None:
                if stripped.strip() == '':
                    continue
                return None
            cur_lines.append(line)
            code = _strip_line_for_braces(line)
            depth += code.count('{') - code.count('}')
            if depth < 0:
                return None
    if depth != 0 or not blocks:
        return None
    if cur_kind is not None:
        blocks.append((cur_kind, cur_key, cur_lines))
    state_block = {}
    default_idx = None
    label_block = {}
    for bi, (kind, key, lines_) in enumerate(blocks):
        if kind == 'case':
            if key in state_block:
                return None
            state_block[key] = bi
        elif kind == 'default':
            if default_idx is not None:
                return None
            default_idx = bi
        else:
            if key in label_block:
                return None
            label_block[key] = bi
    emitted = {}
    for bi, (kind, key, lines_) in enumerate(blocks):
        if kind == 'case':
            emitted[bi] = _state_label(counter, key)
        elif kind == 'default':
            emitted[bi] = f'__obf_state_{counter}_default'
        else:
            emitted[bi] = key
    if init_state in state_block:
        initial_label = emitted[state_block[init_state]]
    elif default_idx is not None:
        initial_label = emitted[default_idx]
    else:
        return None
    new_blocks = []
    assign_re = re.compile('\\b' + re.escape(var) + '\\s*=\\s*(-?\\d+)\\s*;\\s*break\\s*;')
    for bi, (kind, key, lines_) in enumerate(blocks):
        text = ''.join(lines_)

        def repl(mm):
            st = int(mm.group(1))
            if st in state_block:
                return f'goto {emitted[state_block[st]]};'
            if default_idx is not None:
                return f'goto {emitted[default_idx]};'
            raise ValueError('no target')
        try:
            text2 = assign_re.sub(repl, text)
        except ValueError:
            return None
        if re.search('\\bbreak\\s*;', text2) or re.search('\\bcontinue\\s*;', text2):
            return None
        if re.search('\\b' + re.escape(var) + '\\b', text2):
            return None
        for gm in re.finditer('\\bgoto\\s+(IL_[A-Za-z0-9_]+)\\s*;', text2):
            if gm.group(1) not in label_block:
                return None
        new_blocks.append((kind, key, text2, emitted[bi]))
    base_line_start = src.rfind('\n', 0, m_start) + 1
    base_indent = re.match('[ \\t]*', src[base_line_start:]).group(0)
    out_lines = [f'{base_indent}goto {initial_label};']
    for kind, key, text2, label in new_blocks:
        out_lines.append(f'{base_indent}{label}:')
        body_txt = _dedent_reindent(text2.rstrip('\n'), base_indent)
        if body_txt:
            out_lines.append(body_txt)
    generated = '\n'.join(out_lines) + '\n'
    decl_start = dm.start()
    decl_end = dm.end()
    if decl_end + 1 < len(src) and src[decl_end:decl_end + 2] == '\r\n':
        decl_end += 2
    elif decl_end < len(src) and src[decl_end] == '\n':
        decl_end += 1
    edits = [(decl_start, decl_end, ''), (m_start, while_close + 1, generated)]
    return (edits, counter + 1)

def flatten_state_machines(src: str) -> Tuple[str, int, int]:
    flattened = 0
    skipped = 0
    counter = 0
    matches = list(re.finditer('while\\s*\\(\\s*true\\s*\\)\\s*\\{\\s*switch\\s*\\(', src))
    edits = []
    for m in matches:
        res = _compute_flatten_edits(src, m.start(), counter)
        if res is None:
            skipped += 1
            continue
        new_edits, counter = res
        edits.extend(new_edits)
        flattened += 1
    if not edits:
        return (src, 0, skipped)
    edits.sort(key=lambda e: e[0])
    out = []
    pos = 0
    for start, end, repl in edits:
        if start < pos:
            skipped += 1
            continue
        out.append(src[pos:start])
        out.append(repl)
        pos = end
    out.append(src[pos:])
    return (''.join(out), flattened, skipped)
