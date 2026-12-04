from __future__ import annotations

import json
import re
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

from FireControlByteBuf import ByteBuf

# 《少女前线：火力控制》的配置表由 Luban 生成：
#   cfg.Tables        通过 _loader("表名") 加载 assets/gameres/configs/bin/<表名>.bytes
#   cfg.TbXxx         表对象（构造函数里 for (int num = _buf.ReadSize(); ...) 逐条读记录）
#   cfg.Xxx           Luban 记录（BeanBase 子类，构造函数里按字段顺序 _buf.ReadXxx()）
# 因此这里直接解析 ilspycmd 反编译出的构造函数，按语句顺序还原二进制，游戏版本变化后仍可复用。

IDENT = r"[A-Za-z_][A-Za-z0-9_]*"
CAST_RE = re.compile(r"^\(([A-Za-z_][\w.<>\[\], .]*)\)(.*)$", re.S)
READ_METHODS = {
    "ReadInt": "read_int",
    "ReadInt32": "read_int",
    "ReadUint": "read_uint",
    "ReadSize": "read_size",
    "ReadBool": "read_bool",
    "ReadByte": "read_byte",
    "ReadShort": "read_short",
    "ReadString": "read_string",
    "ReadFloat": "read_float",
    "ReadDouble": "read_double",
    "ReadLong": "read_long",
    "ReadUlong": "read_ulong",
    "ReadBytes": "read_bytes",
}
VECTOR_TYPES = {"vec2": ("x", "y"), "vec3": ("x", "y", "z"), "vec4": ("x", "y", "z", "w")}
VECTOR_CLASSES = {"Vec2": ("x", "y"), "Vec3": ("x", "y", "z"), "Vec4": ("x", "y", "z", "w")}


@dataclass
class RecordDef:
    name: str
    fields: list[str]
    body: list[tuple]
    base: str = ""


@dataclass
class TableDef:
    table_class: str
    loader_key: str
    record_class: str | None = None


def _strip_parens(text: str) -> str:
    text = text.strip()
    if text.startswith("(") and text.endswith(")"):
        return text[1:-1].strip()
    return text


def _split_statements(lines: list[str], index: int = 0) -> tuple[list[tuple], int]:
    nodes: list[tuple] = []
    while index < len(lines):
        line = lines[index]
        if line == "}":
            return nodes, index + 1
        if line == "else":
            index += 1
            continue
        if line.startswith(("for (", "if (", "foreach (")):
            kind = "if" if line.startswith("if (") else ("foreach" if line.startswith("foreach (") else "for")
            header = _strip_parens(line[line.index("("):].rstrip("{").strip())
            index += 1
            if index < len(lines) and lines[index] == "{":
                index += 1
            body, index = _split_statements(lines, index)
            else_body: list[tuple] | None = None
            if index < len(lines) and lines[index] == "else":
                index += 1
                if index < len(lines) and lines[index] == "{":
                    index += 1
                else_body, index = _split_statements(lines, index)
            nodes.append((kind, header, body, else_body))
            continue
        if line == "{" or line.endswith("{"):
            body, index = _split_statements(lines, index + 1)
            nodes.append(("block", "", body, None))
            continue
        if not line.startswith("//"):
            nodes.append(("stmt", line, [], None))
        index += 1
    return nodes, index


def _match_brace(text: str, start: int) -> int:
    depth = 0
    index = start
    while index < len(text):
        if text[index] == "{":
            depth += 1
        elif text[index] == "}":
            depth -= 1
            if depth == 0:
                return index + 1
        index += 1
    return len(text)


def _iter_classes(text: str):
    """一个生成文件里可能同时有表类和记录类，需要全部收集。"""
    for match in re.finditer(
        r"(?:public|internal)\s+(?:sealed\s+|abstract\s+|partial\s+)*class\s+(\w+)\s*(?::\s*([\w.]+))?",
        text,
    ):
        start = text.find("{", match.end())
        if start < 0:
            continue
        end = _match_brace(text, start)
        yield match.group(1), (match.group(2) or ""), text[start:end]


def _extract_ctor(block: str, class_name: str) -> str | None:
    match = re.search(
        r"public\s+" + re.escape(class_name) + r"\s*\(\s*ByteBuf\s+_buf\s*\)\s*(?::\s*base\s*\([^)]*\)\s*)?\{",
        block,
    )
    if not match:
        return None
    start = match.end() - 1
    depth = 0
    index = start
    while index < len(block):
        if block[index] == "{":
            depth += 1
        elif block[index] == "}":
            depth -= 1
            if depth == 0:
                break
        index += 1
    return block[start + 1:index]


def _parse_fields(block: str) -> list[str]:
    return [
        match.group(1)
        for match in re.finditer(
            r"public\s+(?:readonly\s+)?[A-Za-z_][\w.<>\[\], ]*\s+(" + IDENT + r")\s*(?:=[^;]*)?;",
            block,
        )
    ]


@dataclass
class _Frame:
    buf: ByteBuf
    env: dict[str, Any] = field(default_factory=dict)


class LubanSchema:
    """从 Luban 生成的 C# 代码还原配置表结构。"""

    def __init__(self) -> None:
        self.records: dict[str, RecordDef] = {}
        self.tables: dict[str, TableDef] = {}
        self._table_bodies: dict[str, list[tuple]] = {}

    @classmethod
    def from_directory(cls, source_dir: Path) -> "LubanSchema":
        return cls.from_directories([source_dir])

    @classmethod
    def from_directories(cls, source_dirs: list[Path]) -> "LubanSchema":
        dirs = [Path(item) for item in source_dirs if Path(item).is_dir()]
        if not dirs:
            raise FileNotFoundError(f"未找到 Luban 生成代码目录: {source_dirs}")
        schema = cls()
        files = [p for d in dirs for p in d.rglob("*.cs") if p.parts[-2] != "Luban"]
        for path in files:
            file_text = path.read_text(encoding="utf-8", errors="replace")
            for class_name, base, block in _iter_classes(file_text):
                ctor = _extract_ctor(block, class_name)
                if ctor is None:
                    continue
                lines = [line.strip() for line in ctor.splitlines() if line.strip()]
                nodes, _ = _split_statements(lines)
                if base == "BaseTable" or ("_dataList" in block and "BaseTable" in base):
                    record = re.search(r"(\w+)\.Deserialize\w+\(_buf\)", ctor) or re.search(r"new\s+(\w+)\(_buf\)", ctor)
                    table = TableDef(table_class=class_name, loader_key="", record_class=record.group(1) if record else None)
                    schema.tables[class_name] = table
                    schema._table_bodies[class_name] = nodes
                else:
                    schema.records[class_name] = RecordDef(
                        name=class_name,
                        fields=_parse_fields(block),
                        body=nodes,
                        base=base if base not in ("BeanBase", "") else "",
                    )

        for source_dir in dirs:
            tables_path = source_dir / "cfg" / "Tables.cs"
            if not tables_path.exists():
                continue
            text = tables_path.read_text(encoding="utf-8", errors="replace")
            for class_name, key in re.findall(r'new\s+(\w+)\(_loader\("([^"]+)"\)\)', text):
                if class_name in schema.tables:
                    schema.tables[class_name].loader_key = key
        return schema

    # -- 解释器 -------------------------------------------------------------
    def _exec(self, nodes: list[tuple], frame: _Frame) -> None:
        for kind, text, body, else_body in nodes:
            if kind == "stmt":
                self._exec_stmt(text, frame)
            elif kind == "block":
                self._exec(body, frame)
            elif kind == "for":
                self._exec_for(text, body, frame)
            elif kind == "foreach":
                # 表对象里的 foreach 只用于建立二级索引，不读字节
                if self._contains_buf_read(body):
                    raise ValueError(f"foreach 中出现未支持的字节读取: {text}")
            elif kind == "if":
                self._exec_if(text, body, else_body, frame)

    def _contains_buf_read(self, nodes: list[tuple]) -> bool:
        for kind, text, body, else_body in nodes:
            if kind == "stmt" and "_buf." in text:
                return True
            if self._contains_buf_read(body):
                return True
            if else_body and self._contains_buf_read(else_body):
                return True
        return False

    def _exec_for(self, header: str, body: list[tuple], frame: _Frame) -> None:
        parts = [item.strip() for item in header.split(";")]
        if len(parts) < 3:
            raise ValueError(f"未知 for 循环: {header}")
        self._exec_stmt(parts[0], frame)
        condition, update = parts[1], parts[2]
        match = re.fullmatch(r"(\w+)(\+\+|--)", update)
        if not match:
            raise ValueError(f"未知 for 更新表达式: {update}")
        var, delta = match.group(1), (1 if match.group(2) == "++" else -1)
        guard = 0
        while self._eval_condition(condition, frame):
            self._exec(body, frame)
            frame.env[var] = int(frame.env.get(var) or 0) + delta
            guard += 1
            if guard > 5_000_000:
                raise ValueError(f"for 循环疑似死循环: {header}")

    def _exec_if(self, condition: str, body: list[tuple], else_body: list[tuple] | None, frame: _Frame) -> None:
        if re.fullmatch(r"_buf\.ReadBool\(\)", condition.strip()):
            hit = frame.buf.read_bool()
        else:
            hit = self._eval_condition(condition, frame)
        if hit:
            self._exec(body, frame)
        elif else_body is not None:
            self._exec(else_body, frame)

    def _eval_condition(self, condition: str, frame: _Frame) -> bool:
        match = re.match(r"(.+?)\s*(==|!=|<=|>=|<|>)\s*(.+)$", condition)
        if not match:
            raise ValueError(f"未知条件表达式: {condition}")
        left = self._eval(match.group(1), frame)
        right = self._eval(match.group(3), frame)
        op = match.group(2)
        if op == "==":
            return left == right
        if op == "!=":
            return left != right
        if op == "<":
            return left < right
        if op == ">":
            return left > right
        if op == "<=":
            return left <= right
        return left >= right

    def _exec_stmt(self, stmt: str, frame: _Frame) -> None:
        text = stmt.strip().rstrip(";").strip()
        if not text or text.startswith("//"):
            return
        add = re.match(r"^(.+?)\.Add\((.*)\)$", text)
        if add:
            values = [self._eval(item, frame) for item in self._split_args(add.group(2))]
            target = frame.env.get(add.group(1).strip())
            if isinstance(target, list) and values:
                target.append(values[0])
            elif isinstance(target, dict) and len(values) == 2 and values[0] is not None:
                target[values[0]] = values[1]
            return
        assignment = self._split_assignment(text)
        if assignment is None:
            return
        self._assign(assignment[0], assignment[1], frame)

    @staticmethod
    def _split_assignment(text: str) -> tuple[str, str] | None:
        depth = 0
        for index, char in enumerate(text):
            if char in "([{<":
                depth += 1
            elif char in ")]}>":
                depth = max(depth - 1, 0)
            elif char == "=" and depth == 0 and index > 0 and text[index - 1] not in "<>!=" and text[index + 1] != "=":
                return text[:index].strip(), text[index + 1:].strip()
        return None

    @staticmethod
    def _split_args(text: str) -> list[str]:
        args: list[str] = []
        depth = 0
        current = ""
        for char in text:
            if char in "([<":
                depth += 1
            elif char in ")]>":
                depth = max(depth - 1, 0)
            if char == "," and depth == 0:
                args.append(current.strip())
                current = ""
            else:
                current += char
        if current.strip():
            args.append(current.strip())
        return args

    def _assign(self, target: str, rhs: str, frame: _Frame) -> None:
        index_match = re.match(r"^(" + IDENT + r")\[(.+)\]$", target)
        if index_match:
            container = frame.env.get(index_match.group(1))
            index = self._eval(index_match.group(2), frame)
            value = self._eval(rhs, frame)
            if isinstance(container, list):
                index = int(index)
                if index >= len(container):
                    container.extend([None] * (index + 1 - len(container)))
                container[index] = value
            elif isinstance(container, dict) and index is not None:
                container[index] = value
            return
        name_match = re.search(IDENT + r"$", target)
        if not name_match:
            return
        frame.env[name_match.group(0)] = self._eval(rhs, frame)

    def _eval(self, expr: str, frame: _Frame) -> Any:
        text = expr.strip()
        if not text:
            return None
        if text == "null":
            return None
        cast = CAST_RE.match(text)
        if cast and not re.match(r"^[A-Za-z_][\w.\[\]]*\(", text):
            return self._eval(cast.group(2), frame)
        read = re.fullmatch(r"_buf\.(\w+)\(\)", text)
        if read:
            method = READ_METHODS.get(read.group(1))
            if method is None:
                raise ValueError(f"未知读取方法: {text}")
            return getattr(frame.buf, method)()
        if re.fullmatch(r"Math\.Min\(_buf\.ReadSize\(\),\s*_buf\.Size\)", text):
            return frame.buf.read_size()
        if re.fullmatch(r"new\s+List<.*>\(.*\)", text, re.S):
            return []
        if re.fullmatch(r"new\s+Dictionary<.*>\(.*\)", text, re.S):
            return {}
        if re.fullmatch(r"new\s+HashSet<.*>\(.*\)", text, re.S):
            return []
        vector = re.fullmatch(
            r"ExternalTypeUtil\.NewVector(\d)\((\w+)\.Deserialize\w+\(_buf\)\)", text
        )
        if vector:
            cls = vector.group(2)
            names = VECTOR_TYPES.get(cls, VECTOR_CLASSES.get(cls, ("x", "y", "z")))
            values = [frame.buf.read_float() for _ in range(len(names))]
            return dict(zip(names, values))
        array = re.fullmatch(r"new\s+[A-Za-z_][\w.<>]*(?:\[\])*\s*\[([^\[\]]+)\]\s*(?:\[\])*", text, re.S)
        if array:
            return [None] * int(self._eval(array.group(1), frame))
        nested = re.fullmatch(r"(" + IDENT + r")\.Deserialize\w+\(_buf\)", text)
        if nested:
            return self.decode_record(nested.group(1), frame.buf)
        ctor = re.fullmatch(r"new\s+(" + IDENT + r")\(_buf\)", text)
        if ctor:
            return self.decode_record(ctor.group(1), frame.buf)
        member = re.fullmatch(r"(" + IDENT + r")\.(" + IDENT + r")", text)
        if member:
            container = frame.env.get(member.group(1))
            return container.get(member.group(2)) if isinstance(container, dict) else None
        if re.fullmatch(r"-?\d+", text):
            return int(text)
        if re.fullmatch(r"-?\d+\.\d+[fF]?", text):
            return float(text.rstrip("fF"))
        if re.fullmatch(IDENT, text):
            return frame.env.get(text)
        return None

    # -- 解码 ---------------------------------------------------------------
    def decode_record(self, class_name: str, buf: ByteBuf) -> dict[str, Any]:
        chain: list[RecordDef] = []
        cursor = class_name
        while cursor:
            definition = self.records.get(cursor)
            if definition is None:
                if not chain:
                    raise KeyError(f"未找到 Luban 记录类: {class_name}")
                break
            chain.append(definition)
            cursor = definition.base
        frame = _Frame(buf=buf)
        merged: dict[str, Any] = {}
        for definition in reversed(chain):
            self._exec(definition.body, frame)
            for name in definition.fields:
                if name in frame.env:
                    merged[name] = frame.env[name]
        for name, value in frame.env.items():
            if name not in merged and not name.startswith("_") and re.fullmatch(IDENT, name):
                merged[name] = value
        return merged

    def decode_table(self, table_class: str, data: bytes) -> list[dict[str, Any]]:
        buf = ByteBuf(data)
        frame = _Frame(buf=buf)
        frame.env["_dataList"] = []
        self._exec(self._table_bodies[table_class], frame)
        if buf.remaining:
            raise ValueError(f"{table_class} 解析后仍剩余 {buf.remaining} 字节，结构可能已变更")
        rows = frame.env.get("_dataList") or []
        return rows


def load_text_assets(bundle_path: Path) -> dict[str, bytes]:
    import UnityPy

    environment = UnityPy.load(bundle_path.read_bytes())
    assets: dict[str, bytes] = {}
    for obj in environment.objects:
        if obj.type.name != "TextAsset":
            continue
        resource = obj.read()
        raw = resource.m_Script
        assets[resource.m_Name] = (
            raw.encode("utf-8", "surrogateescape") if isinstance(raw, str) else bytes(raw)
        )
    return assets


def export_tables(
    bundle_path: Path,
    schema: "LubanSchema",
    output_dir: Path,
    force: bool = False,
    console=None,
    progress=None,
) -> tuple[int, int, int]:
    """把 configs/bin 下的 274 张 Luban 表解码为 indent=2 的 JSON。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    assets = load_text_assets(bundle_path)
    targets = {table.loader_key: table for table in schema.tables.values() if table.loader_key}
    task = None
    if progress is not None:
        task = progress.add_task("[cyan]解码 Luban 配置表...", total=len(targets))
    ok = skip = fail = 0
    for key in sorted(targets):
        table = targets[key]
        target = output_dir / f"{key}.json"
        if target.exists() and not force:
            skip += 1
            if progress is not None and task is not None:
                progress.advance(task)
            continue
        payload = assets.get(key)
        if payload is None:
            skip += 1
            if console is not None:
                console.print(f"[yellow]跳过[/yellow] {key}: 配置包中缺少对应 .bytes")
            if progress is not None and task is not None:
                progress.advance(task)
            continue
        try:
            rows = schema.decode_table(table.table_class, payload)
            target.write_text(json.dumps(rows, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            ok += 1
        except Exception as ex:  # noqa: BLE001 - 单表失败不影响整体
            fail += 1
            if console is not None:
                console.print(f"[red]配置表解码失败[/red] {key}: {type(ex).__name__}: {ex}")
        if progress is not None and task is not None:
            progress.advance(task)
    return ok, skip, fail

def parse_language_table(data: bytes) -> dict[int, str]:
    """configs/language/<lang>.bytes：u32 条数 + u32 索引大小 + (u64 key, i32 偏移)* + 字符串内容。"""
    import struct

    if len(data) < 8:
        return {}
    count, index_size = struct.unpack_from("<II", data, 0)
    content_index = 8 + index_size
    result: dict[int, str] = {}
    position = 8
    for _ in range(count):
        if position + 12 > content_index:
            break
        key, offset = struct.unpack_from("<qi", data, position)
        position += 12
        start = content_index + offset
        if start < 0 or start + 4 > len(data):
            continue
        (length,) = struct.unpack_from("<i", data, start)
        if length < 0 or start + 4 + length > len(data):
            continue
        result[int(key)] = data[start + 4:start + 4 + length].decode("utf-8", "replace")
    return result


def export_languages(
    bundle_path: Path,
    output_dir: Path,
    force: bool = False,
    console=None,
) -> tuple[int, int, int]:
    """导出 configs/language 下的多语言文本表。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    assets = load_text_assets(bundle_path)
    ok = skip = fail = 0
    for name in sorted(assets):
        target = output_dir / f"{name}.json"
        if target.exists() and not force:
            skip += 1
            continue
        try:
            table = parse_language_table(assets[name])
            payload = {str(key): value for key, value in sorted(table.items())}
            target.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            ok += 1
        except Exception as ex:  # noqa: BLE001
            fail += 1
            if console is not None:
                console.print(f"[red]语言表解析失败[/red] {name}: {type(ex).__name__}: {ex}")
    return ok, skip, fail
