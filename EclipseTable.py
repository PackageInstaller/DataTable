from __future__ import annotations

import json
import re
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

from EclipseByteBuf import ByteBuf

# 配置表代码由导表工具生成，结构非常规整：
#   CfgXxx        -> 一行数据（构造函数里按顺序 _buf.ReadXxx()）
#   _TbCommonXxx  -> 共享数据池（字符串表 / 数组表，行数据用下标引用）
#   TbCfgXxx      -> 整张表（共享数据 + 行数组 + 若干二级索引）
# 因此直接解析 ilspycmd 反编译出来的构造函数，再用解释器还原数据。

IDENT = r"[A-Za-z_][A-Za-z0-9_]*"
CAST_RE = re.compile(r"^\(([A-Za-z_][\w.<>\[\], ]*)\)(.*)$", re.S)
READ_METHODS = {
    "ReadInt": "read_int",
    "ReadInt32": "read_int",
    "ReadUint": "read_uint",
    "ReadSize": "read_size",
    "ReadBool": "read_bool",
    "ReadByte": "read_byte",
    "ReadString": "read_string",
    "ReadFloat": "read_float",
    "ReadLong": "read_long",
    "ReadUlong": "read_ulong",
}


@dataclass
class ClassDef:
    name: str
    properties: list[str]
    body: list[tuple]


@dataclass
class TableDef:
    table_class: str
    row_class: str
    file_name: str
    common_class: str
    properties: list[str] = field(default_factory=list)


@dataclass
class _Frame:
    buf: ByteBuf
    env: dict[str, Any]
    common: dict[str, Any] | None
    i18n: "I18NTable | None"

    def read_i18n(self) -> str:
        key = self.buf.read_int()
        if self.i18n is None:
            return str(key)
        return self.i18n.get(key)


class I18NTable:
    """CfgI18N 文本池，GetI18NText 会沿 RefId 递归取真正的文本。"""

    def __init__(self, entries: list[dict[str, Any]]):
        self._raw = {item["Id"]: item for item in entries}
        self._cache: dict[int, str] = {}

    def get(self, key: int, depth: int = 0) -> str:
        if key in self._cache:
            return self._cache[key]
        item = self._raw.get(key)
        text = ""
        if item is not None:
            ref = int(item.get("RefId") or 0)
            if ref > 0 and ref != key and depth < 8:
                text = self.get(ref, depth + 1)
            else:
                text = str(item.get("Str") or "")
        self._cache[key] = text
        return text


def _strip_parens(text: str) -> str:
    text = text.strip()
    if text.startswith("(") and text.endswith(")"):
        return text[1:-1].strip()
    return text


def _split_lines(body: str) -> list[str]:
    return [line.strip() for line in body.splitlines() if line.strip()]


def _parse_block(lines: list[str], index: int = 0) -> tuple[list[tuple], int]:
    """把构造函数体解析成语句树，支持 for / if / 普通语句。"""
    nodes: list[tuple] = []
    while index < len(lines):
        line = lines[index]
        if line == "}":
            return nodes, index + 1
        if line.startswith("for (") or line.startswith("if ("):
            name = "for" if line.startswith("for (") else "if"
            header = _strip_parens(line[len(name):].strip().rstrip("{").strip())
            index += 1
            if index < len(lines) and lines[index] == "{":
                index += 1
            body, index = _parse_block(lines, index)
            nodes.append((name, header, body))
            continue
        if line == "{" or line.endswith("{"):
            body, index = _parse_block(lines, index + 1)
            nodes.append(("block", body))
            continue
        if not line.startswith("//"):
            nodes.append(("stmt", line))
        index += 1
    return nodes, index


def _extract_ctor_body(text: str, class_name: str) -> str | None:
    pattern = re.compile(
        r"(?:private|internal|public)\s+" + re.escape(class_name) + r"\s*\(\s*ByteBuf\s+_buf[^)]*\)\s*\{(.*?)\n\t\}",
        re.S,
    )
    match = pattern.search(text)
    return match.group(1) if match else None


def _parse_properties(text: str) -> list[str]:
    names: list[str] = []
    for match in re.finditer(
        r"(?:public|internal|private|protected)\s+[^\n{};]+?\s+(" + IDENT + r")\s*\{\s*get;\s*(?:private\s+|internal\s+|protected\s+)?set;\s*\}",
        text,
    ):
        names.append(match.group(1))
    return names


class CfgSchema:
    def __init__(self) -> None:
        self.commons: dict[str, ClassDef] = {}
        self.rows: dict[str, ClassDef] = {}
        self.tables: dict[str, TableDef] = {}
        self.table_bodies: dict[str, list[tuple]] = {}

    @classmethod
    def from_directory(cls, cfg_dir: Path) -> "CfgSchema":
        schema = cls()
        if not cfg_dir.is_dir():
            raise FileNotFoundError(f"未找到 CfgTable 反编译目录: {cfg_dir}")

        for path in sorted(cfg_dir.glob("_TbCommon*.cs")):
            text = path.read_text(encoding="utf-8", errors="replace")
            body = _extract_ctor_body(text, path.stem)
            if body is None:
                raise ValueError(f"无法解析共享数据类构造函数: {path.name}")
            nodes, _ = _parse_block(_split_lines(body))
            schema.commons[path.stem] = ClassDef(name=path.stem, properties=[], body=nodes)

        for path in sorted(cfg_dir.glob("Cfg*.cs")):
            name = path.stem
            if name.startswith("Tb"):
                continue
            text = path.read_text(encoding="utf-8", errors="replace")
            body = _extract_ctor_body(text, name)
            if body is None:
                continue
            nodes, _ = _parse_block(_split_lines(body))
            schema.rows[name] = ClassDef(name=name, properties=_parse_properties(text), body=nodes)

        for path in sorted(cfg_dir.glob("TbCfg*.cs")):
            text = path.read_text(encoding="utf-8", errors="replace")
            file_match = re.search(r'TableFileName\s*\{\s*get;\s*\}\s*=\s*"([^"]+)"', text)
            row_match = re.search(r"Dictionary<int,\s*(Cfg\w+)>", text)
            if not file_match or not row_match:
                continue
            name = path.stem
            row_class = row_match.group(1)
            body = _extract_ctor_body(text, name) or ""
            nodes, _ = _parse_block(_split_lines(body))
            table = TableDef(
                table_class=name,
                row_class=row_class,
                file_name=file_match.group(1),
                common_class="_TbCommon" + row_class[3:],
                properties=_parse_properties(text),
            )
            schema.tables[table.file_name] = table
            schema.table_bodies[name] = nodes
        return schema

    # -- 解释器 -------------------------------------------------------------
    def _exec_block(self, nodes: list[tuple], frame: _Frame) -> None:
        for node in nodes:
            kind = node[0]
            if kind == "stmt":
                self._exec_stmt(node[1], frame)
            elif kind == "block":
                self._exec_block(node[1], frame)
            elif kind == "for":
                self._exec_for(node[1], node[2], frame)
            elif kind == "if":
                self._exec_if(node[1], node[2], frame)

    def _exec_for(self, header: str, body: list[tuple], frame: _Frame) -> None:
        match = re.match(r"int\s+(" + IDENT + r")\s*=\s*(.+?);\s*\1\s*<\s*(.+?);", header)
        if not match:
            raise ValueError(f"未知 for 循环: {header}")
        var = match.group(1)
        start = self._eval(match.group(2), frame)
        limit = self._eval(match.group(3), frame)
        for index in range(int(start), int(limit)):
            frame.env[var] = index
            self._exec_block(body, frame)

    def _exec_if(self, cond: str, body: list[tuple], frame: _Frame) -> None:
        if re.match(r"_buf\.ReadSize\(\)\s*>\s*0$", cond.strip()):
            if frame.buf.read_size() > 0:
                self._exec_block(body, frame)
            return
        raise ValueError(f"未知 if 条件: {cond}")

    def _exec_stmt(self, stmt: str, frame: _Frame) -> None:
        text = stmt.rstrip(";").strip()
        add = re.match(r"^(.+?)\.Add\((.*)\)$", text)
        if add:
            values = [self._eval(arg, frame) for arg in self._split_args(add.group(2))]
            container = frame.env.get(add.group(1))
            if isinstance(container, dict) and len(values) == 2:
                if values[0] is not None:
                    container[values[0]] = values[1]
            elif isinstance(container, list) and values:
                container.append(values[0])
            return
        split = self._split_assignment(text)
        if split is None:
            return
        self._assign(split[0], split[1], frame)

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
        target = target.strip()
        subscript = re.match(r"^(" + IDENT + r")\[(.+)\]$", target)
        if subscript:
            container = frame.env.get(subscript.group(1))
            index = int(self._eval(subscript.group(2), frame))
            value = self._eval(rhs, frame)
            if isinstance(container, list):
                if index >= len(container):
                    container.extend([None] * (index + 1 - len(container)))
                container[index] = value
            return
        name_match = re.search(IDENT + r"$", target)
        if not name_match:
            return
        name = name_match.group(0)
        # 形如 string[] array = (string[])(_field0 = new string[num]);
        nested = re.match(r"^\([A-Za-z_][\w.<>\[\], ]*\)\s*\((" + IDENT + r")\s*=\s*(.*)\)$", rhs, re.S)
        if nested:
            value = self._eval(nested.group(2), frame)
            frame.env[nested.group(1)] = value
            frame.env[name] = value
            return
        frame.env[name] = self._eval(rhs, frame)

    def _eval(self, expr: str, frame: _Frame) -> Any:
        text = expr.strip()
        if not text:
            return None
        cast = CAST_RE.match(text)
        if cast:
            return self._eval(cast.group(2), frame)
        if text in ("null", "default"):
            return None
        read = re.fullmatch(r"_buf\.(\w+)\(\)", text)
        if read:
            method = READ_METHODS.get(read.group(1))
            if method is None:
                raise ValueError(f"未知读取方法: {text}")
            return getattr(frame.buf, method)()
        if re.fullmatch(r"TableCenter\.GetI18NText\(_buf\.ReadInt\(\)\)", text):
            return frame.read_i18n()
        row_call = re.fullmatch(r"(" + IDENT + r")\.Deserialize\w+\(_buf,\s*(" + IDENT + r")\)", text)
        if row_call:
            row = self.decode_row(row_call.group(1), frame.buf, frame.env.get(row_call.group(2)), frame.i18n)
            rows = frame.env.get("__rows__")
            if isinstance(rows, list):
                rows.append(row)
            return row
        common_new = re.fullmatch(r"new\s+(_TbCommon\w+)\(_buf\)", text)
        if common_new:
            return self.decode_common(common_new.group(1), frame.buf, frame.i18n)
        if re.fullmatch(r"new\s+IntFloatKvList\(_buf\)", text):
            return self._read_kv_list(frame.buf)
        if re.fullmatch(r"new\s+Dictionary<.*>\(.*\)", text, re.S):
            return {}
        if re.fullmatch(r"new\s+List<.*>\(.*\)", text, re.S):
            return []
        array = re.fullmatch(r"new\s+[A-Za-z_][\w.<>]*(?:\[\])*\s*\[([^\[\]]+)\]\s*(?:\[\])*", text, re.S)
        if array:
            return [None] * int(self._eval(array.group(1), frame))
        get_item = re.fullmatch(r"_commonData\.(" + IDENT + r")\.get_Item\((.+)\)", text)
        if get_item:
            return self._pick_common(get_item.group(1), get_item.group(2), frame)
        indexer = re.fullmatch(r"_commonData\.(" + IDENT + r")\[(.+)\]", text)
        if indexer:
            return self._pick_common(indexer.group(1), indexer.group(2), frame)
        binary = re.fullmatch(r"(.+?)\s*([-*/+])\s*(\d+)", text, re.S)
        if binary:
            left = int(self._eval(binary.group(1), frame) or 0)
            right = int(binary.group(3))
            operator = binary.group(2)
            if operator == "-":
                return left - right
            if operator == "+":
                return left + right
            if operator == "*":
                return left * right
            return left // right if right else 0
        if re.fullmatch(r"-?\d+", text):
            return int(text)
        if re.fullmatch(r"-?\d+\.\d+f?", text):
            return float(text.rstrip("f"))
        if re.fullmatch(IDENT, text):
            return frame.env.get(text)
        return None

    def _pick_common(self, field_name: str, index_expr: str, frame: _Frame) -> Any:
        values = (frame.common or {}).get(field_name)
        index = int(self._eval(index_expr, frame))
        if isinstance(values, list) and 0 <= index < len(values):
            return values[index]
        return None

    @staticmethod
    def _read_kv_list(buf: ByteBuf) -> dict[int, float]:
        keys = [buf.read_int() for _ in range(buf.read_size())]
        values = [buf.read_float() for _ in range(buf.read_size())]
        return dict(zip(keys, values))

    # -- 对外解码接口 -------------------------------------------------------
    def decode_common(self, class_name: str, buf: ByteBuf, i18n: I18NTable | None = None) -> dict[str, Any]:
        frame = _Frame(buf=buf, env={}, common=None, i18n=i18n)
        self._exec_block(self.commons[class_name].body, frame)
        return {key: value for key, value in frame.env.items() if key.startswith("_field")}

    def decode_row(
        self,
        row_class: str,
        buf: ByteBuf,
        common: dict[str, Any] | None,
        i18n: I18NTable | None,
    ) -> dict[str, Any]:
        definition = self.rows[row_class]
        frame = _Frame(buf=buf, env={}, common=common, i18n=i18n)
        self._exec_block(definition.body, frame)
        return {name: frame.env.get(name) for name in definition.properties}

    def decode_table(self, name: str, data: bytes, i18n: I18NTable | None = None) -> dict[str, Any]:
        table = self.tables[name]
        buf = ByteBuf(data)
        rows: list[dict[str, Any]] = []
        frame = _Frame(buf=buf, env={"__rows__": rows}, common=None, i18n=i18n)
        self._exec_block(self.table_bodies[table.table_class], frame)
        if buf.remaining:
            raise ValueError(f"{name} 解析后仍剩余 {buf.remaining} 字节，配置表结构可能已更新")
        result: dict[str, Any] = {}
        for prop in table.properties:
            if prop in ("DataMap", "DataList", "TableFileName"):
                continue
            if prop in frame.env:
                result[prop] = frame.env[prop]
        result["rows"] = rows
        return result


def load_table_payloads(bundle_path: Path) -> dict[str, bytes]:
    """读取 11_tables.ab 中的全部配置表字节流。"""
    import UnityPy

    environment = UnityPy.load(bundle_path.read_bytes())
    payloads: dict[str, bytes] = {}
    for obj in environment.objects:
        if obj.type.name != "TextAsset":
            continue
        resource = obj.read()
        raw = resource.m_Script
        data = raw.encode("utf-8", "surrogateescape") if isinstance(raw, str) else bytes(raw)
        payloads[resource.m_Name] = data
    return payloads


def export_tables(
    bundle_path: Path,
    schema: "CfgSchema",
    output_dir: Path,
    force: bool = False,
    console=None,
    progress=None,
) -> tuple[int, int, int]:
    """把 11_tables.ab 里的序列化配置表解码为 indent=2 的 JSON。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    payloads = load_table_payloads(bundle_path)
    if not payloads:
        raise ValueError(f"未从 {bundle_path} 读取到任何配置表")
    if "i18n" not in payloads:
        raise ValueError("配置表包中缺少 i18n 文本表")

    i18n = I18NTable(schema.decode_table("i18n", payloads["i18n"])["rows"])

    task = None
    if progress is not None:
        task = progress.add_task("[cyan]解码配置表...", total=len(schema.tables))

    ok = skip = fail = 0
    for name in sorted(schema.tables):
        target = output_dir / f"{name}.json"
        if target.exists() and not force:
            skip += 1
            if progress is not None and task is not None:
                progress.advance(task)
            continue
        try:
            data = schema.decode_table(name, payloads[name], i18n)
        except Exception as ex:  # noqa: BLE001 - 单表失败不影响整体导出
            fail += 1
            if console is not None:
                console.print(f"[red]配置表解码失败[/red] {name}: {type(ex).__name__}: {ex}")
            if progress is not None and task is not None:
                progress.advance(task)
            continue
        rows = data.pop("rows")
        payload = rows if not data else {**data, "rows": rows}
        target.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        ok += 1
        if progress is not None and task is not None:
            progress.advance(task)
    return ok, skip, fail
