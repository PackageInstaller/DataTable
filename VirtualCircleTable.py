from __future__ import annotations
import argparse
import json
import re
import struct
from dataclasses import dataclass
from pathlib import Path
from typing import Any, Callable, Dict, Iterable, Iterator, List, Mapping, Optional, Sequence, Tuple, Union
from VirtualCircleSchema import DEFAULT_CS_PATH, ClassInfo, MemberInfo, Schema, TypeRef, load_schema
ROOT_DIR = Path(__file__).resolve().parent
DEFAULT_MASTER_DIR = ROOT_DIR / 'MasterData'
TABLES_SUBDIR = 'Tables'
ENUMS_FILENAME = 'Enums.json'
INDEX_FILENAME = '_index.json'
VGCE_MAGIC = b'VGCE\x01\x00\x00\x00'
VGCE_HEADER_SIZE = 16
VGCE_KEYSTREAM_SIZE = 128
FP_FRACTIONAL_PLACES = 32
FP_ONE = 1 << FP_FRACTIONAL_PLACES
TABLE_FILE_OVERRIDES: Dict[str, str] = {'cfg.common.TbText': 'common_tbtext_result.bytes'}
NULLABLE_FIELDS: Dict[Tuple[str, str], bool] = {('cfg.Loading.CStoryLoading', 'OpenParam'): True}
_PRIMITIVE_CODES: Dict[str, str] = {'bool': 'bool', 'byte': 'byte', 'sbyte': 'sbyte', 'short': 'short', 'ushort': 'ushort', 'int': 'int', 'uint': 'uint', 'long': 'long', 'ulong': 'ulong', 'float': 'float', 'double': 'double', 'string': 'string', 'FP': 'fp'}
_ENUM_CODES: Dict[str, str] = {'int': 'int', 'uint': 'uint', 'long': 'long', 'ulong': 'ulong', 'short': 'short', 'ushort': 'ushort', 'byte': 'byte', 'sbyte': 'sbyte'}
_BEAN_ID_RE = re.compile('__ID__\\s*=\\s*(-?\\d+)')
_WS_RE = re.compile('\\s+')

class LubanDecodeError(ValueError):
    pass

def build_vgce_keystream(main_key: int) -> bytes:
    out = bytearray(VGCE_KEYSTREAM_SIZE)
    pos = 0
    mask64 = (1 << 64) - 1
    for v5 in range(4):
        shift_a = 8 * v5
        mask_a = 255 << shift_a
        byte_a = main_key & mask_a
        rest_a = main_key & ~mask_a
        for v7 in range(4):
            shift_b = 8 * (7 - v7)
            mask_b = 255 << shift_b
            diff = 8 * (7 - v7 - v5)
            swapped = byte_a << diff | rest_a & ~mask_b | (main_key & mask_b) >> diff
            struct.pack_into('<Q', out, pos, swapped & mask64)
            pos += 8
    return bytes(out)

def is_vgce(data: bytes) -> bool:
    return len(data) >= VGCE_HEADER_SIZE and data[:8] == VGCE_MAGIC

def decrypt_vgce(data: bytes) -> bytes:
    if len(data) < VGCE_HEADER_SIZE:
        raise ValueError(f'VGCE 数据过短: {len(data)} 字节')
    if data[:4] != b'VGCE':
        raise ValueError('不是 VGCE 加密数据（缺少 VGCE 魔数）')
    main_key = struct.unpack_from('<Q', data, 8)[0]
    keystream = build_vgce_keystream(main_key)
    payload = data[VGCE_HEADER_SIZE:]
    return bytes((byte ^ keystream[index % VGCE_KEYSTREAM_SIZE] for index, byte in enumerate(payload)))

def ensure_plain_table_data(data: bytes) -> bytes:
    return decrypt_vgce(data) if is_vgce(data) else data

class ByteBuf:
    __slots__ = ('data', 'pos')

    def __init__(self, data: bytes):
        self.data = bytes(data)
        self.pos = 0

    @property
    def remaining(self) -> int:
        return len(self.data) - self.pos

    def _require(self, size: int) -> int:
        start = self.pos
        if start + size > len(self.data):
            raise LubanDecodeError(f'ByteBuf 越界读取: 需要 {size} 字节, position={start}, size={len(self.data)}')
        return start

    def read_byte(self) -> int:
        start = self._require(1)
        self.pos = start + 1
        return self.data[start]

    def read_sbyte(self) -> int:
        value = self.read_byte()
        return value - 256 if value >= 128 else value

    def read_bool(self) -> bool:
        return self.read_byte() != 0

    def read_uint(self) -> int:
        data = self.data
        i = self.pos
        if i >= len(data):
            raise LubanDecodeError(f'ByteBuf 越界读取: position={i}, size={len(data)}')
        b0 = data[i]
        if b0 < 128:
            self.pos = i + 1
            return b0
        if b0 < 192:
            self._require(2)
            self.pos = i + 2
            return (b0 & 63) << 8 | data[i + 1]
        if b0 < 224:
            self._require(3)
            self.pos = i + 3
            return (b0 & 31) << 16 | data[i + 1] << 8 | data[i + 2]
        if b0 < 240:
            self._require(4)
            self.pos = i + 4
            return (b0 & 15) << 24 | data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3]
        self._require(5)
        value = data[i + 1] << 24 | data[i + 2] << 16 | data[i + 3] << 8 | data[i + 4]
        self.pos = i + 5
        return value & 4294967295

    def read_int(self) -> int:
        value = self.read_uint()
        return value - 4294967296 if value >= 2147483648 else value

    def read_ulong(self) -> int:
        data = self.data
        i = self.pos
        if i >= len(data):
            raise LubanDecodeError(f'ByteBuf 越界读取: position={i}, size={len(data)}')
        b0 = data[i]
        if b0 < 128:
            self.pos = i + 1
            return b0
        if b0 < 192:
            self._require(2)
            self.pos = i + 2
            return (b0 & 63) << 8 | data[i + 1]
        if b0 < 224:
            self._require(3)
            self.pos = i + 3
            return (b0 & 31) << 16 | data[i + 1] << 8 | data[i + 2]
        if b0 < 240:
            self._require(4)
            self.pos = i + 4
            return (b0 & 15) << 24 | data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3]
        if b0 < 248:
            self._require(5)
            low = data[i + 1] << 24 | data[i + 2] << 16 | data[i + 3] << 8 | data[i + 4]
            high = b0 & 7
            self.pos = i + 5
            return high << 32 | low & 4294967295
        if b0 < 252:
            self._require(6)
            low = data[i + 2] << 24 | data[i + 3] << 16 | data[i + 4] << 8 | data[i + 5]
            high = (b0 & 3) << 8 | data[i + 1]
            self.pos = i + 6
            return high << 32 | low & 4294967295
        if b0 < 254:
            self._require(7)
            low = data[i + 3] << 24 | data[i + 4] << 16 | data[i + 5] << 8 | data[i + 6]
            high = (b0 & 1) << 16 | data[i + 1] << 8 | data[i + 2]
            self.pos = i + 7
            return high << 32 | low & 4294967295
        if b0 < 255:
            self._require(8)
            low = data[i + 4] << 24 | data[i + 5] << 16 | data[i + 6] << 8 | data[i + 7]
            high = data[i + 1] << 16 | data[i + 2] << 8 | data[i + 3]
            self.pos = i + 8
            return (high & 4294967295) << 32 | low & 4294967295
        self._require(9)
        low = data[i + 5] << 24 | data[i + 6] << 16 | data[i + 7] << 8 | data[i + 8]
        high = data[i + 1] << 24 | data[i + 2] << 16 | data[i + 3] << 8 | data[i + 4]
        self.pos = i + 9
        return (high & 4294967295) << 32 | low & 4294967295

    def read_long(self) -> int:
        value = self.read_ulong()
        return value - 18446744073709551616 if value >= 9223372036854775808 else value

    def read_short(self) -> int:
        data = self.data
        i = self._require(1)
        b0 = data[i]
        if b0 < 128:
            self.pos = i + 1
            return b0 - 256 if b0 >= 128 else b0
        if b0 < 192:
            self._require(2)
            value = (b0 & 63) << 8 | data[i + 1]
            self.pos = i + 2
            return value - 65536 if value >= 32768 else value
        if b0 == 255:
            self._require(3)
            value = data[i + 1] << 8 | data[i + 2]
            self.pos = i + 3
            return value - 65536 if value >= 32768 else value
        raise LubanDecodeError(f'非法的 ReadShort 编码: 0x{b0:02X} at {i}')

    def read_ushort(self) -> int:
        data = self.data
        i = self._require(1)
        b0 = data[i]
        if b0 < 128:
            self.pos = i + 1
            return b0
        if b0 < 192:
            self._require(2)
            value = (b0 & 63) << 8 | data[i + 1]
            self.pos = i + 2
            return value
        if b0 == 255:
            self._require(3)
            value = data[i + 1] << 8 | data[i + 2]
            self.pos = i + 3
            return value
        raise LubanDecodeError(f'非法的 ReadUshort 编码: 0x{b0:02X} at {i}')

    def read_size(self) -> int:
        return self.read_uint()

    def read_float(self) -> float:
        start = self._require(4)
        value = struct.unpack_from('<f', self.data, start)[0]
        self.pos = start + 4
        return value

    def read_double(self) -> float:
        start = self._require(8)
        value = struct.unpack_from('<d', self.data, start)[0]
        self.pos = start + 8
        return value

    def read_fp_raw(self) -> int:
        start = self._require(8)
        value = struct.unpack_from('<q', self.data, start)[0]
        self.pos = start + 8
        return value

    def read_bytes(self) -> bytes:
        length = self.read_size()
        if length <= 0:
            return b''
        start = self._require(length)
        self.pos = start + length
        return self.data[start:start + length]

    def read_string(self) -> str:
        length = self.read_size()
        if length <= 0:
            return ''
        start = self._require(length)
        self.pos = start + length
        return self.data[start:start + length].decode('utf-8', 'replace')
_PRIMITIVE_READERS: Dict[str, Callable[[ByteBuf], Any]] = {'bool': ByteBuf.read_bool, 'byte': ByteBuf.read_byte, 'sbyte': ByteBuf.read_sbyte, 'short': ByteBuf.read_short, 'ushort': ByteBuf.read_ushort, 'int': ByteBuf.read_int, 'uint': ByteBuf.read_uint, 'long': ByteBuf.read_long, 'ulong': ByteBuf.read_ulong, 'float': ByteBuf.read_float, 'double': ByteBuf.read_double, 'string': ByteBuf.read_string}

@dataclass(frozen=True)
class TableSpec:
    table_cls: ClassInfo
    row_cls: ClassInfo
    file_name: str
    json_name: str

    @property
    def table_name(self) -> str:
        return self.table_cls.full_name

def table_file_name(table_cls: ClassInfo) -> str:
    override = TABLE_FILE_OVERRIDES.get(table_cls.full_name)
    if override:
        return override
    namespace = (table_cls.namespace or '').lower()
    if namespace.startswith('cfg.'):
        namespace = namespace[4:]
    table_name = table_cls.name.lower()
    return f'{namespace}_{table_name}.bytes' if namespace else f'{table_name}.bytes'

def json_file_name(table_file: str) -> str:
    if table_file.endswith('.bytes'):
        return table_file[:-len('.bytes')] + '.json'
    return table_file + '.json'
HOTFIX_LUBAN_OVERLAY = 'hotfix_luban_tables.json'

def load_hotfix_luban_classes(master_dir: Union[Path, str]) -> List[ClassInfo]:
    path = Path(master_dir) / 'HotfixSchema' / HOTFIX_LUBAN_OVERLAY
    if not path.is_file():
        return []
    try:
        payload = json.loads(path.read_text(encoding='utf-8'))
    except Exception:
        return []
    classes: List[ClassInfo] = []
    for spec in payload.get('tables', []):
        if not isinstance(spec, dict):
            continue
        table_full = str(spec.get('table_class') or '')
        row_full = str(spec.get('row_class') or '')
        if not table_full or not row_full:
            continue
        namespace = str(spec.get('namespace') or table_full.rsplit('.', 1)[0])
        row_name = row_full.rsplit('.', 1)[-1]
        table_name = table_full.rsplit('.', 1)[-1]
        fields: List[MemberInfo] = []
        for index, field in enumerate(spec.get('fields') or []):
            if not isinstance(field, dict) or not field.get('name') or (not field.get('type')):
                continue
            luban_name = str(field.get('luban_name') or field['name'].lstrip('_'))
            fields.append(MemberInfo(name=str(field['name']), type_name=str(field['type']), attrs=[f'LubanName("{luban_name}")'], decl_index=index))
        classes.append(ClassInfo(name=row_name, full_name=row_full, namespace=namespace, kind='class', bases=str(spec.get('row_base') or 'Bright.Config.BeanBase'), attrs=[], fields=fields))
        classes.append(ClassInfo(name=table_name, full_name=table_full, namespace=namespace, kind='class', bases=f'TableBase<{row_full}>', attrs=[]))
    return classes

def table_specs(schema: Schema) -> List[TableSpec]:
    specs: List[TableSpec] = []
    for table_cls, row_cls in schema.table_classes():
        file_name = table_file_name(table_cls)
        specs.append(TableSpec(table_cls=table_cls, row_cls=row_cls, file_name=file_name, json_name=json_file_name(file_name)))
    specs.sort(key=lambda spec: spec.file_name)
    return specs

def _output_field_name(field_name: str) -> str:
    return field_name[2:] if field_name.startswith('__') else field_name

class LubanDecoder:

    def __init__(self, schema: Schema, cs_path: Optional[Union[str, Path]]=None, *, fp_raw: bool=False):
        self.schema = schema
        self.cs_path = Path(cs_path) if cs_path else DEFAULT_CS_PATH
        self.fp_raw = fp_raw
        self._cfg_classes: Dict[str, ClassInfo] = {cls.full_name: cls for cls in schema.classes if cls.full_name.startswith('cfg.')}
        self._bean_ids: Optional[Dict[str, int]] = None
        self._children: Dict[str, List[ClassInfo]] = {}
        self._dispatch_cache: Dict[str, Dict[int, ClassInfo]] = {}
        self._field_cache: Dict[str, List[Tuple[str, Tuple[Any, ...]]]] = {}
        self._serial_field_cache: Dict[str, List[MemberInfo]] = {}
        self._classify_children()

    def _classify_children(self) -> None:
        for cls in self._cfg_classes.values():
            base = self._resolve_base(cls)
            if base is not None and base.full_name.startswith('cfg.'):
                self._children.setdefault(base.full_name, []).append(cls)

    def _resolve_base(self, cls: ClassInfo) -> Optional[ClassInfo]:
        if not cls.bases:
            return None
        raw_base = cls.bases.split(',', 1)[0].strip()
        if not raw_base or raw_base.startswith('TableBase'):
            return None
        base_name = raw_base.split('<', 1)[0].strip()
        if not base_name or base_name in ('object', 'ValueType', 'Enum'):
            return None
        by_full = self.schema.by_full
        if base_name in by_full:
            return by_full[base_name]
        if cls.namespace:
            candidate = f'{cls.namespace}.{base_name}'
            if candidate in by_full:
                return by_full[candidate]
        parts = cls.full_name.split('.')
        for index in range(len(parts) - 1, 0, -1):
            candidate = '.'.join(parts[:index]) + '.' + base_name
            if candidate in by_full:
                return by_full[candidate]
        candidates = self.schema.by_name.get(base_name, [])
        for candidate_cls in candidates:
            if candidate_cls.namespace == cls.namespace:
                return candidate_cls
        for candidate_cls in candidates:
            if candidate_cls.full_name.startswith('cfg.'):
                return candidate_cls
        return candidates[0] if candidates else None

    def _inheritance_chain(self, cls: ClassInfo) -> List[ClassInfo]:
        chain: List[ClassInfo] = []
        seen = set()
        current: Optional[ClassInfo] = cls
        while current is not None:
            if current.full_name in seen:
                break
            seen.add(current.full_name)
            chain.append(current)
            current = self._resolve_base(current)
        chain.reverse()
        return chain

    def _is_polymorphic(self, cls: ClassInfo) -> bool:
        return bool(self._children.get(cls.full_name))

    def load_bean_ids(self) -> Dict[str, int]:
        if self._bean_ids is not None:
            return self._bean_ids
        try:
            lines = self.cs_path.read_text(encoding='utf-8-sig', errors='replace').splitlines()
        except OSError as exc:
            raise LubanDecodeError(f'无法读取 cs 源文件 {self.cs_path}: {exc}') from exc
        bean_ids: Dict[str, int] = {}
        for cls in self._cfg_classes.values():
            for member in cls.fields:
                if member.name != '__ID__':
                    continue
                if 1 <= member.decl_line <= len(lines):
                    match = _BEAN_ID_RE.search(lines[member.decl_line - 1])
                    if match:
                        bean_ids[cls.full_name] = int(match.group(1))
                break
        self._bean_ids = bean_ids
        return bean_ids

    def _dispatch_map(self, base_cls: ClassInfo) -> Dict[int, ClassInfo]:
        cached = self._dispatch_cache.get(base_cls.full_name)
        if cached is not None:
            return cached
        bean_ids = self.load_bean_ids()
        result: Dict[int, ClassInfo] = {}
        base_id = bean_ids.get(base_cls.full_name)
        if base_id is not None:
            result[base_id] = base_cls
        stack = list(self._children.get(base_cls.full_name, []))
        seen = set()
        while stack:
            child = stack.pop()
            if child.full_name in seen:
                continue
            seen.add(child.full_name)
            child_id = bean_ids.get(child.full_name)
            if child_id is not None:
                existed = result.get(child_id)
                if existed is not None and existed.full_name != child.full_name:
                    raise LubanDecodeError(f'多态类型 ID 冲突: {child_id} 同时对应 {existed.full_name} 与 {child.full_name}')
                result[child_id] = child
            stack.extend(self._children.get(child.full_name, []))
        self._dispatch_cache[base_cls.full_name] = result
        return result

    def _serializable_fields(self, cls: ClassInfo) -> List[MemberInfo]:
        cached = self._serial_field_cache.get(cls.full_name)
        if cached is not None:
            return cached
        result: List[MemberInfo] = []
        for member in cls.fields:
            if member.name == '__ID__' or member.is_static or member.is_const:
                continue
            if member.name.endswith('_k__BackingField'):
                continue
            if member.attr_contains('LubanIgnore'):
                continue
            if member.name.startswith('__') or member.attr_contains('LubanName') or member.attr_contains('fsSerializeAs'):
                result.append(member)
        self._serial_field_cache[cls.full_name] = result
        return result

    def _compile_fields(self, cls: ClassInfo) -> List[Tuple[str, Tuple[Any, ...]]]:
        cached = self._field_cache.get(cls.full_name)
        if cached is not None:
            return cached
        specs: List[Tuple[str, Tuple[Any, ...]]] = []
        for ancestor in self._inheritance_chain(cls):
            for member in self._serializable_fields(ancestor):
                output_name = _output_field_name(member.name)
                try:
                    codec = self._compile_type(member.type_name, ancestor.full_name)
                except LubanDecodeError as exc:
                    raise LubanDecodeError(f'字段类型不受支持: 类 {ancestor.full_name} 字段 {member.name} 类型 {member.type_name} ({exc})') from exc
                if (ancestor.full_name, output_name) in NULLABLE_FIELDS:
                    codec = ('nullable', codec)
                specs.append((output_name, codec))
        self._field_cache[cls.full_name] = specs
        return specs

    def _compile_type(self, raw_type: str, context: str) -> Tuple[Any, ...]:
        text = _WS_RE.sub('', raw_type)
        nullable = text.endswith('?')
        if nullable:
            text = text[:-1]
        type_ref = self.schema.resolve(text, context=context)
        codec = self._compile_typeref(type_ref, raw_type)
        return ('nullable', codec) if nullable else codec

    def _compile_typeref(self, type_ref: TypeRef, raw_type: str) -> Tuple[Any, ...]:
        kind = type_ref.kind
        if kind == 'primitive':
            code = _PRIMITIVE_CODES.get(type_ref.name)
            if code is None:
                raise LubanDecodeError(f'不支持的原始类型 {type_ref.name}（{raw_type}）')
            return (code,)
        if kind == 'enum':
            if type_ref.cls is None:
                raise LubanDecodeError(f'未找到枚举定义（{raw_type}）')
            underlying = (type_ref.cls.enum_underlying or 'int').strip()
            code = _ENUM_CODES.get(underlying)
            if code is None:
                raise LubanDecodeError(f'不支持的枚举底层类型 {underlying}（{type_ref.cls.full_name}，{raw_type}）')
            return (code,)
        if kind in ('class', 'struct'):
            if type_ref.cls is None:
                raise LubanDecodeError(f'未找到类型定义（{raw_type}）')
            if self._is_polymorphic(type_ref.cls):
                return ('poly', type_ref.cls)
            return ('bean', type_ref.cls)
        if kind == 'array':
            if not type_ref.args:
                raise LubanDecodeError(f'数组类型缺少元素类型（{raw_type}）')
            return ('array', self._compile_typeref(type_ref.args[0], raw_type))
        if kind == 'generic':
            name = type_ref.name
            if name in ('List', 'IList', 'HashSet', 'IReadOnlyList', 'IEnumerable'):
                if not type_ref.args:
                    raise LubanDecodeError(f'List 类型缺少元素类型（{raw_type}）')
                return ('list', self._compile_typeref(type_ref.args[0], raw_type))
            if name == 'Dictionary':
                if len(type_ref.args) != 2:
                    raise LubanDecodeError(f'Dictionary 类型参数数量异常（{raw_type}）')
                return ('dict', self._compile_typeref(type_ref.args[0], raw_type), self._compile_typeref(type_ref.args[1], raw_type))
            raise LubanDecodeError(f'不支持的泛型类型 {name}<...>（{raw_type}）')
        raise LubanDecodeError(f'不支持的类型 {raw_type}（kind={kind}）')

    def _decode_value(self, buf: ByteBuf, codec: Tuple[Any, ...]) -> Any:
        kind = codec[0]
        reader = _PRIMITIVE_READERS.get(kind)
        if reader is not None:
            return reader(buf)
        if kind == 'fp':
            raw = buf.read_fp_raw()
            return raw if self.fp_raw else raw / FP_ONE
        if kind == 'bean':
            return self._decode_bean(buf, codec[1])
        if kind == 'poly':
            return self._decode_poly(buf, codec[1])
        if kind == 'nullable':
            if not buf.read_bool():
                return None
            return self._decode_value(buf, codec[1])
        if kind == 'list' or kind == 'array':
            element_codec = codec[1]
            length = buf.read_size()
            return [self._decode_value(buf, element_codec) for _ in range(length)]
        if kind == 'dict':
            key_codec, value_codec = (codec[1], codec[2])
            length = buf.read_size()
            result: Dict[str, Any] = {}
            for _ in range(length):
                key = self._decode_value(buf, key_codec)
                value = self._decode_value(buf, value_codec)
                result[key if isinstance(key, str) else str(key)] = value
            return result
        raise LubanDecodeError(f'未知的读取器 code: {kind!r}')

    def _decode_bean(self, buf: ByteBuf, cls: ClassInfo) -> Dict[str, Any]:
        specs = self._compile_fields(cls)
        result: Dict[str, Any] = {}
        for field_name, codec in specs:
            try:
                result[field_name] = self._decode_value(buf, codec)
            except LubanDecodeError as exc:
                raise LubanDecodeError(f'{cls.full_name}.{field_name} 解码失败（position={buf.pos}）: {exc}') from exc
        return result

    def _decode_poly(self, buf: ByteBuf, base_cls: ClassInfo) -> Dict[str, Any]:
        type_id = buf.read_int()
        dispatch = self._dispatch_map(base_cls)
        concrete = dispatch.get(type_id)
        if concrete is None:
            raise LubanDecodeError(f'未知的多态类型 ID {type_id}（基类 {base_cls.full_name}，position={buf.pos - 1}）')
        result: Dict[str, Any] = {'$type': concrete.full_name}
        result.update(self._decode_bean(buf, concrete))
        return result

    def _decode_row(self, buf: ByteBuf, row_cls: ClassInfo) -> Dict[str, Any]:
        if self._is_polymorphic(row_cls):
            return self._decode_poly(buf, row_cls)
        return self._decode_bean(buf, row_cls)

    def decode_table(self, data: bytes, row_cls: ClassInfo) -> List[Dict[str, Any]]:
        plain = ensure_plain_table_data(data)
        buf = ByteBuf(plain)
        try:
            row_count = buf.read_size()
        except LubanDecodeError as exc:
            raise LubanDecodeError(f'读取表 {row_cls.full_name} 行数失败: {exc}') from exc
        rows: List[Dict[str, Any]] = []
        for row_index in range(row_count):
            try:
                rows.append(self._decode_row(buf, row_cls))
            except LubanDecodeError as exc:
                raise LubanDecodeError(f'表 {row_cls.full_name} 第 {row_index}/{row_count} 行解码失败: {exc}') from exc
        if buf.remaining:
            raise LubanDecodeError(f'表 {row_cls.full_name} 解析完成后仍剩余 {buf.remaining} 字节（共 {len(plain)} 字节，position={buf.pos}；结构可能已变更）')
        return rows

def decode_table(data: bytes, row_cls: ClassInfo, schema: Schema, *, decoder: Optional[LubanDecoder]=None, fp_raw: bool=False, cs_path: Optional[Union[str, Path]]=None) -> List[Dict[str, Any]]:
    active = decoder if decoder is not None else LubanDecoder(schema, cs_path=cs_path, fp_raw=fp_raw)
    return active.decode_table(data, row_cls)

def _normalize_table_entry_name(name: str) -> str:
    return str(name).replace('\\', '/').rsplit('/', 1)[-1]

def _find_data_directory(path: Path) -> Path:
    if not path.is_dir():
        return path
    if any(path.glob('*.bytes')):
        return path
    for relative in ('GameCfg/Data', 'Data', 'GameCfg'):
        candidate = path / relative
        if candidate.is_dir() and any(candidate.glob('*.bytes')):
            return candidate
    return path

def _iter_data_directory(path: Path) -> Iterator[Tuple[str, bytes]]:
    data_dir = _find_data_directory(path)
    if not data_dir.is_dir():
        raise FileNotFoundError(f'未找到 Luban 数据目录: {path}')
    for entry in sorted(data_dir.iterdir()):
        if entry.is_file() and entry.suffix == '.bytes':
            yield (entry.name, entry.read_bytes())

def _format_console(console: Any, message: str) -> None:
    if console is not None:
        console.print(message)

def _advance_progress(progress: Any, task: Any) -> None:
    if progress is not None and task is not None:
        try:
            progress.advance(task)
        except Exception:
            pass

def collect_enums(schema: Schema) -> Dict[str, Dict[str, int]]:
    enums: Dict[str, Dict[str, int]] = {}
    for cls in schema.classes:
        if cls.kind == 'enum' and cls.full_name.startswith('cfg.'):
            enums[cls.full_name] = dict(cls.enum_values)
    return dict(sorted(enums.items()))

def export_all_tables(assets_dir: Optional[Union[Path, str, Mapping[str, Any], Sequence[Union[Path, str, Mapping[str, Any]]]]], master_dir: Optional[Union[Path, str]]=None, schema: Optional[Schema]=None, force: bool=False, *, ifs_tables: Optional[Mapping[str, Any]]=None, cs_path: Optional[Union[Path, str]]=None, fp_raw: bool=False, console: Any=None, progress: Any=None) -> Dict[str, Any]:
    master_path = Path(master_dir) if master_dir is not None else DEFAULT_MASTER_DIR
    tables_dir = master_path / TABLES_SUBDIR
    active_schema = schema if schema is not None else load_schema(Path(cs_path) if cs_path else None)
    extra_classes = load_hotfix_luban_classes(master_path)
    if extra_classes:
        known = set(active_schema.by_full)
        additions = [cls for cls in extra_classes if cls.full_name not in known]
        if additions:
            active_schema = Schema(list(active_schema.classes) + additions)
    decoder = LubanDecoder(active_schema, cs_path=cs_path, fp_raw=fp_raw)
    specs = table_specs(active_schema)
    sources: Dict[str, Tuple[bytes, str]] = {}

    def add_source(name: str, data: bytes, label: str) -> None:
        file_name = _normalize_table_entry_name(name)
        if file_name.endswith('.bytes'):
            sources[file_name] = (bytes(data), label)
    if assets_dir is not None:
        entries: Sequence[Union[Path, str, Mapping[str, Any]]]
        if isinstance(assets_dir, (str, Path)) or isinstance(assets_dir, Mapping):
            entries = [assets_dir]
        else:
            entries = list(assets_dir)
        for entry in entries:
            if isinstance(entry, Mapping):
                for key, value in entry.items():
                    if isinstance(value, (bytes, bytearray, memoryview)):
                        add_source(str(key), bytes(value), 'assets')
                    else:
                        add_source(str(key), Path(value).read_bytes(), 'assets')
            else:
                for file_name, data in _iter_data_directory(Path(entry)):
                    add_source(file_name, data, 'assets')
    if ifs_tables:
        for key, value in ifs_tables.items():
            if isinstance(value, (bytes, bytearray, memoryview)):
                add_source(str(key), bytes(value), 'ifs')
            else:
                add_source(str(key), Path(value).read_bytes(), 'ifs')
    if not sources:
        raise ValueError('未找到任何 GameCfg/Data 表数据（请提供 assets_dir 或 ifs_tables）')
    tables_dir.mkdir(parents=True, exist_ok=True)
    expected_files = {spec.file_name for spec in specs}
    unmatched_files = sorted(set(sources) - expected_files)
    missing_specs = [spec for spec in specs if spec.file_name not in sources]
    ok = skip = fail = total_rows = 0
    failures: List[Dict[str, Any]] = []
    fallbacks: List[Dict[str, Any]] = []
    index_entries: List[Dict[str, Any]] = []
    table_status: Dict[str, Dict[str, Any]] = {}
    index_path = tables_dir / INDEX_FILENAME
    task = None
    if progress is not None:
        try:
            task = progress.add_task('解码 Luban 配置表...', total=len(specs))
        except Exception:
            task = None
    _format_console(console, f'Luban 数据表: 表类 {len(specs)} 张，数据文件 {len(sources)} 个' + (f'，未匹配文件 {len(unmatched_files)} 个' if unmatched_files else '') + (f'，缺失表 {len(missing_specs)} 张' if missing_specs else ''))
    if unmatched_files:
        _format_console(console, f"未匹配到表类的数据文件: {', '.join(unmatched_files)}")
    for spec in specs:
        target = tables_dir / spec.json_name
        source_entry = sources.get(spec.file_name)
        entry: Dict[str, Any] = {'table': spec.table_cls.full_name, 'namespace': spec.table_cls.namespace, 'row_class': spec.row_cls.full_name, 'file': spec.file_name, 'json': spec.json_name, 'rows': None, 'bytes': len(source_entry[0]) if source_entry is not None else None, 'source': source_entry[1] if source_entry is not None else None, 'status': 'missing'}
        if source_entry is None:
            entry['error'] = '缺少数据文件'
            index_entries.append(entry)
            table_status[spec.table_cls.full_name] = entry
            _format_console(console, f'缺失表 {spec.file_name} ({spec.table_cls.full_name})')
            _advance_progress(progress, task)
            continue
        if target.exists() and (not force):
            existing_rows: Optional[int] = None
            try:
                with target.open('r', encoding='utf-8') as handle:
                    existing = json.load(handle)
                if isinstance(existing, list):
                    existing_rows = len(existing)
            except Exception:
                existing_rows = None
            if existing_rows is not None:
                skip += 1
                total_rows += existing_rows
                entry['rows'] = existing_rows
                entry['status'] = 'skipped'
                index_entries.append(entry)
                table_status[spec.table_cls.full_name] = entry
                _advance_progress(progress, task)
                continue
        data, source_label = source_entry
        hot_error: Optional[str] = None
        rows: Optional[List[Dict[str, Any]]] = None
        failure_message: Optional[str] = None
        try:
            rows = decoder.decode_table(data, spec.row_cls)
        except Exception as exc:
            hot_error = f'{type(exc).__name__}: {exc}'
            failure_message = hot_error
        if rows is None:
            fail += 1
            message = failure_message or hot_error or '未知解码错误'
            entry['status'] = 'failed'
            entry['error'] = message
            failures.append({'table': spec.table_cls.full_name, 'row_class': spec.row_cls.full_name, 'file': spec.file_name, 'error': message})
            index_entries.append(entry)
            table_status[spec.table_cls.full_name] = entry
            _format_console(console, f'配置表解码失败 {spec.file_name} ({spec.table_cls.full_name}): {message}')
            _advance_progress(progress, task)
            continue
        target.write_text(json.dumps(rows, ensure_ascii=False, indent=2, allow_nan=True) + '\n', encoding='utf-8')
        ok += 1
        total_rows += len(rows)
        entry['rows'] = len(rows)
        entry['status'] = 'ok'
        index_entries.append(entry)
        table_status[spec.table_cls.full_name] = entry
        _advance_progress(progress, task)
    enums = collect_enums(active_schema)
    enums_path = master_path / ENUMS_FILENAME
    enums_path.write_text(json.dumps(enums, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    index_payload = {'game': '虚环 (VirtualCircle)', 'table_count': len(specs), 'exported_tables': ok + skip, 'failed_tables': fail, 'missing_tables': len(missing_specs), 'fallback_tables': len(fallbacks), 'total_rows': total_rows, 'unmatched_files': unmatched_files, 'fallbacks': fallbacks, 'tables': index_entries}
    index_path.write_text(json.dumps(index_payload, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    stats: Dict[str, Any] = {'total_tables': len(specs), 'data_files': len(sources), 'ok': ok, 'skip': skip, 'fail': fail, 'missing': len(missing_specs), 'fallback': len(fallbacks), 'total_rows': total_rows, 'failures': failures, 'fallbacks': fallbacks, 'missing_tables': [{'table': spec.table_cls.full_name, 'file': spec.file_name} for spec in missing_specs], 'unmatched_files': unmatched_files, 'tables': index_entries, 'enums': len(enums), 'master_dir': str(master_path), 'tables_dir': str(tables_dir), 'enums_file': str(enums_path), 'index_file': str(index_path)}
    _format_console(console, f'Luban 数据表导出完成: 成功 {ok}，跳过 {skip}，失败 {fail}，缺失 {len(missing_specs)}，总行数 {total_rows}，枚举 {len(enums)}')
    return stats

def _build_arg_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(prog='VirtualCircleTable.py', description='解码 Luban 数据表')
    subparsers = parser.add_subparsers(dest='command')
    export_parser = subparsers.add_parser('export', help='解码全部表并导出到 MasterData/Tables')
    export_parser.add_argument('--data-dir', action='append', default=[], help='数据目录')
    export_parser.add_argument('--master-dir', default=str(DEFAULT_MASTER_DIR), help=f'输出目录（默认 {DEFAULT_MASTER_DIR}）')
    export_parser.add_argument('--force', action='store_true', help='强制重新解码并覆盖已有 JSON')
    export_parser.add_argument('--fp-raw', action='store_true', help='FP 固定点数输出原始 int64，而不是除以 2^32 的浮点值')
    return parser

def main(argv: Optional[Sequence[str]]=None) -> int:
    from VirtualCircleCommon import ensure_assets
    ensure_assets()
    parser = _build_arg_parser()
    args = parser.parse_args(argv)
    if args.command != 'export':
        parser.print_help()
        return 2
    data_dirs: List[str] = list(args.data_dir)
    if not data_dirs:
        default_dir = ROOT_DIR / 'Assets' / 'GameCfg' / 'Data'
        if default_dir.is_dir():
            data_dirs = [str(default_dir)]
        else:
            parser.error('请通过 --data-dir 指定 GameCfg/Data 数据源')
    stats = export_all_tables(data_dirs if data_dirs else None, args.master_dir, force=args.force, fp_raw=args.fp_raw)
    print(f"Tables: ok={stats['ok']} skip={stats['skip']} fail={stats['fail']} rows={stats['total_rows']} -> {stats['tables_dir']}")
    for failure in stats['failures']:
        print(f"  失败: {failure['file']} ({failure['table']}): {failure['error']}")
    for missing in stats['missing_tables']:
        print(f"  缺失: {missing['file']} ({missing['table']})")
    return 1 if stats['fail'] or stats['missing'] else 0
if __name__ == '__main__':
    raise SystemExit(main())
