from __future__ import annotations
import re
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Tuple
ROOT_DIR = Path(__file__).resolve().parent
DEFAULT_CS_PATH = ROOT_DIR / 'cs' / 'il2cpp.cs'
_PRIMITIVES = {'bool': ('bool', 1), 'byte': ('byte', 1), 'sbyte': ('sbyte', 1), 'short': ('short', 2), 'ushort': ('ushort', 2), 'int': ('int', 4), 'uint': ('uint', 4), 'long': ('long', 8), 'ulong': ('ulong', 8), 'float': ('float', 4), 'double': ('double', 8), 'char': ('char', 2), 'decimal': ('decimal', 16), 'string': ('string', -1), 'object': ('object', -1), 'void': ('void', 0), 'FP': ('FP', 8)}
_ATTR_RE = re.compile('\\[([^\\]]+)\\]')

def strip_literals(line: str) -> str:
    out: List[str] = []
    i = 0
    n = len(line)
    in_str = False
    in_char = False
    verbatim = False
    while i < n:
        c = line[i]
        if in_str:
            if verbatim:
                if c == '"' and i + 1 < n and (line[i + 1] == '"'):
                    i += 2
                    continue
                if c == '"':
                    in_str = False
                    verbatim = False
            else:
                if c == '\\' and i + 1 < n:
                    i += 2
                    continue
                if c == '"':
                    in_str = False
            i += 1
            continue
        if in_char:
            if c == '\\' and i + 1 < n:
                i += 2
                continue
            if c == "'":
                in_char = False
            i += 1
            continue
        if c == '"':
            in_str = True
            verbatim = i > 0 and line[i - 1] == '@'
            i += 1
            continue
        if c == "'":
            in_char = True
            i += 1
            continue
        if c == '/' and i + 1 < n and (line[i + 1] == '/'):
            break
        out.append(c)
        i += 1
    return ''.join(out)

@dataclass
class MemberInfo:
    name: str
    type_name: str
    attrs: List[str] = field(default_factory=list)
    order: Optional[int] = None
    include: bool = False
    ignore: bool = False
    is_field: bool = True
    is_property: bool = False
    is_static: bool = False
    is_const: bool = False
    is_readonly: bool = False
    is_public: bool = False
    decl_index: int = 0
    decl_line: int = 0

    def attr_contains(self, needle: str) -> bool:
        return any((needle in a for a in self.attrs))

@dataclass
class ClassInfo:
    name: str
    full_name: str
    namespace: str
    kind: str
    bases: str
    attrs: List[str]
    fields: List[MemberInfo] = field(default_factory=list)
    properties: List[MemberInfo] = field(default_factory=list)
    enum_values: Dict[str, int] = field(default_factory=dict)
    enum_underlying: str = 'int'
    line: int = 0
    typedef_index: Optional[int] = None
    parent: Optional[str] = None

    def attr_contains(self, needle: str) -> bool:
        return any((needle in a for a in self.attrs))

    @property
    def short_name(self) -> str:
        return self.name

    def members(self) -> List[MemberInfo]:
        return sorted(self.fields + self.properties, key=lambda m: m.decl_index)

@dataclass
class TypeRef:
    kind: str
    raw: str
    name: str = ''
    full_name: str = ''
    cls: Optional[ClassInfo] = None
    args: List['TypeRef'] = field(default_factory=list)

class Schema:

    def __init__(self, classes: List[ClassInfo]):
        self.classes = classes
        self.by_full: Dict[str, ClassInfo] = {c.full_name: c for c in classes}
        self.by_name: Dict[str, List[ClassInfo]] = {}
        for c in classes:
            self.by_name.setdefault(c.name, []).append(c)
        self._memcache: Dict[str, List[MemberInfo]] = {}
        self._luban_cache: Dict[str, List[MemberInfo]] = {}

    def find(self, name: str, context: Optional[str]=None) -> List[ClassInfo]:
        name = name.strip()
        if not name:
            return []
        if name in self.by_full:
            return [self.by_full[name]]
        base = name.split('<', 1)[0]
        if base in self.by_full:
            return [self.by_full[base]]
        if context:
            parts = context.split('.')
            for i in range(len(parts), 0, -1):
                cand = '.'.join(parts[:i]) + '.' + base
                if cand in self.by_full:
                    return [self.by_full[cand]]
            ns = '.'.join(parts[:-1])
            cand = f'{ns}.{base}' if ns else base
            if cand in self.by_full:
                return [self.by_full[cand]]
            for i in range(len(parts), 0, -1):
                prefix = '.'.join(parts[:i])
                hits = [c for c in self.classes if c.full_name.startswith(prefix + '.') and c.name == base]
                if hits:
                    return hits
        return self.by_name.get(base, [])

    def resolve(self, type_name: str, context: Optional[str]=None) -> TypeRef:
        raw = re.sub('\\s+', '', type_name)
        raw = raw.replace('global::', '')
        raw = raw.rstrip('?')
        if raw.endswith('[]'):
            inner = self.resolve(raw[:-2], context)
            return TypeRef('array', raw, args=[inner], name=raw)
        if raw.startswith('List<') or raw.startswith('IList<') or raw.startswith('HashSet<') or raw.startswith('IReadOnlyList<'):
            inner = raw[raw.find('<') + 1:-1]
            return TypeRef('generic', raw, name=raw.split('<', 1)[0], args=[self.resolve(inner, context)])
        if raw.startswith('Dictionary<'):
            inner = raw[raw.find('<') + 1:-1]
            depth = 0
            split = -1
            for i, ch in enumerate(inner):
                if ch == '<':
                    depth += 1
                elif ch == '>':
                    depth -= 1
                elif ch == ',' and depth == 0:
                    split = i
                    break
            if split > 0:
                return TypeRef('generic', raw, name='Dictionary', args=[self.resolve(inner[:split], context), self.resolve(inner[split + 1:], context)])
        if raw.startswith('ValueTuple<'):
            inner = raw[raw.find('<') + 1:-1]
            return TypeRef('generic', raw, name='ValueTuple', args=[self.resolve(x, context) for x in split_top_level(inner)])
        if raw in _PRIMITIVES:
            return TypeRef('primitive', raw, name=raw)
        hits = self.find(raw, context)
        if hits:
            c = hits[0]
            return TypeRef(c.kind if c.kind in ('enum', 'struct') else 'class', raw, name=c.name, full_name=c.full_name, cls=c)
        if raw.startswith('System.'):
            return TypeRef('unknown', raw, name=raw)
        return TypeRef('unknown', raw, name=raw)

    def memorypack_fields(self, cls: ClassInfo) -> List[MemberInfo]:
        if cls.full_name in self._memcache:
            return self._memcache[cls.full_name]
        members: List[MemberInfo] = []
        seen = set()
        for c in self._inheritance_chain(cls):
            for m in c.members():
                key = (m.name, m.is_property)
                if key in seen:
                    continue
                seen.add(key)
                members.append(m)
        ordered = [m for m in members if m.order is not None]
        if ordered:
            result = [m for m in members if m.order is not None]
            result.sort(key=lambda m: (m.order, m.decl_index))
        else:
            result = [m for m in members if m.is_public and (not m.is_static) and (not m.is_const) and (not m.ignore) and (not m.attr_contains('NonSerialized')) and (not m.attr_contains('CompilerGenerated')) and (m.is_field or m.is_property)]
        self._memcache[cls.full_name] = result
        return result

    def has_explicit_layout(self, cls: ClassInfo) -> bool:
        return any((m.order is not None for c in self._inheritance_chain(cls) for m in c.members()))

    def _inheritance_chain(self, cls: ClassInfo) -> List[ClassInfo]:
        chain: List[ClassInfo] = [cls]
        cur = cls
        guard = 0
        while guard < 16:
            guard += 1
            base_name = cur.bases.split(',', 1)[0].strip() if cur.bases else ''
            base_name = base_name.split('<', 1)[0].strip()
            if not base_name or base_name in ('object', 'ValueType', 'Enum', 'BeanBase'):
                break
            hits = self.find(base_name, context=cur.full_name)
            if not hits:
                break
            nxt = hits[0]
            if nxt in chain:
                break
            chain.append(nxt)
            cur = nxt
        chain.reverse()
        return chain

    def luban_fields(self, cls: ClassInfo) -> List[MemberInfo]:
        if cls.full_name in self._luban_cache:
            return self._luban_cache[cls.full_name]
        result: List[MemberInfo] = []
        for m in cls.fields:
            if not m.name.startswith('__'):
                continue
            if m.name == '__ID__':
                continue
            if 'static' in m.attrs or m.is_static or m.is_const:
                continue
            if m.name.endswith('_k__BackingField'):
                continue
            result.append(m)
        self._luban_cache[cls.full_name] = result
        return result

    def table_classes(self) -> List[Tuple[ClassInfo, ClassInfo]]:
        out: List[Tuple[ClassInfo, ClassInfo]] = []
        for c in self.classes:
            if not c.bases.startswith('TableBase<'):
                continue
            inner = c.bases[c.bases.find('<') + 1:c.bases.rfind('>')]
            row = self.resolve(inner, context=c.full_name)
            if row.cls:
                out.append((c, row.cls))
        return out

def split_top_level(text: str) -> List[str]:
    res: List[str] = []
    depth = 0
    cur: List[str] = []
    for ch in text:
        if ch in '<([':
            depth += 1
        elif ch in '>)]':
            depth -= 1
        if ch == ',' and depth == 0:
            res.append(''.join(cur))
            cur = []
        else:
            cur.append(ch)
    if cur:
        res.append(''.join(cur))
    return res

def _parse_attrs(attr_lines: List[str]) -> List[str]:
    out: List[str] = []
    for line in attr_lines:
        s = line.strip()
        if s.startswith('[') and s.endswith(']'):
            out.append(s)
    return out

def _member_from_field(line: str, member_attrs: List[str], decl_index: int, decl_line: int) -> Optional[MemberInfo]:
    s = line.strip()
    if not s or s.startswith('//') or s.startswith('['):
        return None
    if '(' in s and ')' in s:
        return None
    if not s.endswith(';') and '//' not in s:
        return None
    code = strip_literals(s).strip()
    if not code.endswith(';'):
        code = code.split('//', 1)[0].strip()
    if not code.endswith(';'):
        return None
    body = code[:-1].strip()
    if '=' in body:
        body = body.split('=', 1)[0].strip()
    m = re.match('^(?:(public|private|internal|protected)\\s+)?(?:(static|readonly|const|new|volatile|unsafe|extern)\\s+)*([A-Za-z0-9_.<>, \\[\\]?]+?)\\s+([A-Za-z0-9_]+)$', body)
    if not m:
        return None
    access, modifiers, type_name, name = (m.group(1) or '', m.group(2) or '', m.group(3).strip(), m.group(4))
    if type_name in ('return', 'event', 'delegate'):
        return None
    modestr = body
    return MemberInfo(name=name, type_name=re.sub('\\s+', '', type_name), attrs=list(member_attrs), order=_order_of(member_attrs), include=any(('MemoryPackInclude' in a for a in member_attrs)), ignore=any(('MemoryPackIgnore' in a or 'NonSerialized' in a for a in member_attrs)), is_field=True, is_static=' static ' in f' {modestr} ' or ' static ' in f' {access} {modifiers} ', is_const='const' in modifiers, is_readonly='readonly' in modifiers, is_public=access == 'public', decl_index=decl_index, decl_line=decl_line)

def _member_from_property(line: str, member_attrs: List[str], decl_index: int, decl_line: int) -> Optional[MemberInfo]:
    s = line.strip()
    if not s or '{' not in s:
        return None
    if not (s.startswith('public') or s.startswith('private') or s.startswith('protected') or s.startswith('internal')):
        return None
    head = s.split('{', 1)[0].strip()
    if '(' in head:
        return None
    head = re.sub('\\b(override|virtual|sealed|abstract|new|static|extern|unsafe)\\b', ' ', head)
    head = re.sub('\\s+', ' ', head).strip()
    m = re.match('^(?:(public|private|internal|protected)\\s+)?(.+?)\\s+([A-Za-z0-9_]+)$', head)
    if not m:
        return None
    access, type_name, name = (m.group(1) or '', m.group(2).strip(), m.group(3))
    if ' ' in type_name and (not type_name.startswith(('System.', 'Game.', 'VGame.', 'cfg.'))):
        parts = type_name.split()
        type_name = parts[-1]
    return MemberInfo(name=name, type_name=re.sub('\\s+', '', type_name), attrs=list(member_attrs), order=_order_of(member_attrs), include=any(('MemoryPackInclude' in a for a in member_attrs)), ignore=any(('MemoryPackIgnore' in a or 'NonSerialized' in a for a in member_attrs)), is_field=False, is_property=True, is_static='static' in head, is_public=access == 'public', decl_index=decl_index, decl_line=decl_line)

def _order_of(attrs: List[str]) -> Optional[int]:
    for a in attrs:
        m = re.search('MemoryPackOrder\\((-?\\d+)\\)', a)
        if m:
            return int(m.group(1))
    return None

def load_schema(cs_path: Optional[Path]=None) -> Schema:
    path = Path(cs_path) if cs_path else DEFAULT_CS_PATH
    lines = path.read_text(encoding='utf-8', errors='replace').splitlines()
    classes: List[ClassInfo] = []
    ns_stack: List[Tuple[str, int]] = []
    class_stack: List[Tuple[ClassInfo, int]] = []
    depth = 0
    cur_cls: Optional[ClassInfo] = None
    section: Optional[str] = None
    decl_counter = 0
    attr_buf: List[str] = []
    class_re = re.compile('^(?:(?:public|private|internal|protected|static|sealed|abstract|partial|unsafe|ref)\\s+)*(class|struct|enum|interface)\\s+([A-Za-z0-9_]+)(?:<[^>]*>)?(?:\\s*:\\s*([^{]+?))?\\s*(?://.*)?$')
    for ln, raw_line in enumerate(lines, 1):
        stripped = raw_line.strip()
        code = strip_literals(raw_line)
        open_c = code.count('{')
        close_c = code.count('}')
        if not stripped:
            continue
        if stripped.startswith('[') and stripped.endswith(']'):
            attr_buf.append(stripped)
            continue
        m_ns = re.match('^namespace\\s+([A-Za-z0-9_.]+)', stripped)
        if m_ns:
            ns_name = m_ns.group(1)
            ns_stack.append((ns_name, depth + 1))
            attr_buf = []
            if close_c > 0:
                depth += open_c - close_c
                while ns_stack and depth < ns_stack[-1][1]:
                    ns_stack.pop()
            else:
                depth += open_c
            continue
        m_cls = class_re.match(stripped) if 'TypeDefIndex' in stripped or '{' in code else None
        if m_cls and (not stripped.startswith('//')):
            kind, name, bases = (m_cls.group(1), m_cls.group(2), (m_cls.group(3) or '').strip())
            ns = ''
            for ns_name, open_depth in reversed(ns_stack):
                if open_depth <= depth:
                    ns = ns_name
                    break
            parent_full = class_stack[-1][0].full_name if class_stack else ''
            full = f'{parent_full}.{name}' if parent_full else f'{ns}.{name}' if ns else name
            m_td = re.search('TypeDefIndex:\\s*(\\d+)', stripped)
            enum_under = 'int'
            if kind == 'enum':
                me = re.match('^(?:(?:public|private|internal|protected|new|unsafe)\\s+)*enum\\s+[A-Za-z0-9_]+\\s*:\\s*([A-Za-z0-9_]+)', stripped)
                if me:
                    enum_under = me.group(1)
            cls = ClassInfo(name=name, full_name=full, namespace=ns, kind=kind, bases=bases, attrs=_parse_attrs(attr_buf), enum_underlying=enum_under, line=ln, typedef_index=int(m_td.group(1)) if m_td else None, parent=parent_full or None)
            classes.append(cls)
            class_stack.append((cls, depth + 1))
            cur_cls = cls
            section = None
            attr_buf = []
            if close_c > 0:
                depth += open_c - close_c
                while class_stack and depth < class_stack[-1][1]:
                    class_stack.pop()
                while ns_stack and depth < ns_stack[-1][1]:
                    ns_stack.pop()
            else:
                depth += open_c
            cur_cls = class_stack[-1][0] if class_stack else None
            section = None
            continue
        if cur_cls is not None:
            if stripped.startswith('// Fields'):
                section = 'fields'
                attr_buf = []
            elif stripped.startswith('// Properties'):
                section = 'properties'
                attr_buf = []
            elif stripped.startswith('// Methods'):
                section = 'methods'
                attr_buf = []
            elif stripped.startswith('// Constructors'):
                section = 'constructors'
                attr_buf = []
            elif stripped.startswith('// Nested types'):
                section = 'nested'
                attr_buf = []
            elif stripped.startswith('// Events'):
                section = 'events'
                attr_buf = []
            elif stripped.startswith('//'):
                pass
            else:
                attrs = _parse_attrs(attr_buf) if attr_buf else []
                if cur_cls.kind == 'enum':
                    me = re.match('^([A-Za-z0-9_]+)\\s*=\\s*(-?\\d+)\\s*,?$', stripped.split('//', 1)[0].strip())
                    if me:
                        cur_cls.enum_values[me.group(1)] = int(me.group(2))
                elif section == 'fields':
                    decl_counter += 1
                    mem = _member_from_field(raw_line, attrs, decl_counter, ln)
                    if mem:
                        cur_cls.fields.append(mem)
                    attr_buf = []
                elif section == 'properties':
                    decl_counter += 1
                    mem = _member_from_property(raw_line, attrs, decl_counter, ln)
                    if mem:
                        cur_cls.properties.append(mem)
                    attr_buf = []
                if section not in ('fields', 'properties'):
                    attr_buf = []
        if close_c > 0:
            depth += open_c - close_c
            while class_stack and depth < class_stack[-1][1]:
                class_stack.pop()
            while ns_stack and depth < ns_stack[-1][1]:
                ns_stack.pop()
        else:
            depth += open_c
        if class_stack:
            cur_cls = class_stack[-1][0]
        else:
            cur_cls = None
            section = None
    return Schema(classes)
if __name__ == '__main__':
    import time
    t0 = time.time()
    sc = load_schema()
    print(f'classes={len(sc.classes)} time={time.time() - t0:.2f}s')
    print('memorypackable=', sum((1 for c in sc.classes if c.attr_contains('MemoryPackable'))))
    print('table classes=', len(sc.table_classes()))
    for fn in ('VGame.Model.StoryInfo', 'VGame.Model.StoryInfo.TriggerGroupInfo', 'VGame.Battle.Model.SkillGraph'):
        c = sc.by_full.get(fn)
        print(fn, '->', bool(c), c.bases if c else '')
    st = sc.by_full.get('VGame.Model.StoryInfo')
    if st:
        print('StoryInfo mp fields:', [(m.name, m.type_name, m.order) for m in sc.memorypack_fields(st)])
    for tc, row in sc.table_classes()[:3]:
        print('table', tc.full_name, 'row', row.full_name, 'fields', [(m.name, m.type_name) for m in sc.luban_fields(row)])
