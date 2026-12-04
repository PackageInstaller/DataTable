from __future__ import annotations

import json
import re
from dataclasses import dataclass
from pathlib import Path
from typing import Any

from EclipseByteBuf import ByteBuf

# 《灵魂潮汐：蚀月》的 AVG 剧情（StoryConfig）是一棵「节点图」：
#   StoryConfig
#     └ List<StoryNodeConfig>          每行一个节点（id / guid / 跳转 / 自动等待）
#         └ SortedDictionary<EStoryNodeType, SerializeCustomConfig>
#             具体节点类型由 EStoryNodeType 决定（Normal/Option/Timeline/...）
# 节点与行为的字段顺序全部写死在 C# 的 DeSerialize 里，因此这里直接解析
# ilspycmd 反编译出的 C#，按方法体顺序还原二进制结构，游戏更新后仍可复用。

STORY_DIR_PREFIX = "bundles/res/12_modulecfg/story"
ACTION_BUNDLE = "bundles/res/12_modulecfg/storyaction.ab"
READ_METHODS = {
    "ReadInt": "read_int",
    "ReadInt32": "read_int",
    "ReadUint": "read_uint",
    "ReadString": "read_string",
    "ReadFloat": "read_float",
    "ReadBool": "read_bool",
    "ReadLong": "read_long",
    "ReadByte": "read_byte",
}
VALUE_TYPES = frozenset(
    {"Vector2", "Vector3", "Vector4", "Vector2Int", "Vector3Int", "Color", "RectInt", "Quaternion"}
)
IDENT = r"[A-Za-z_][A-Za-z0-9_]*"


@dataclass
class StoryClass:
    name: str
    base: str
    fields: dict[str, str]
    ops: list[tuple]


def _class_blocks(text: str):
    for match in re.finditer(
        r"(?:public|internal|protected|private)\s+(?:(?:sealed|abstract|partial|static)\s+)*class\s+(\w+)"
        r"\s*(?:<[^>]*>)?\s*(?::\s*([^\n{]+))?\s*\{",
        text,
    ):
        name = match.group(1)
        base = re.sub(r"<.*", "", (match.group(2) or "").strip().split(",")[0]).strip()
        start = match.end() - 1
        depth = 0
        index = start
        while index < len(text):
            if text[index] == "{":
                depth += 1
            elif text[index] == "}":
                depth -= 1
                if depth == 0:
                    break
            index += 1
        yield name, base, text[start:index + 1]


def _method_body(block: str, signature: str) -> str | None:
    index = block.find(signature)
    if index < 0:
        return None
    start = block.find("{", index)
    depth = 0
    cursor = start
    while cursor < len(block):
        if block[cursor] == "{":
            depth += 1
        elif block[cursor] == "}":
            depth -= 1
            if depth == 0:
                break
        cursor += 1
    return block[start + 1:cursor]


def _field_types(block: str) -> dict[str, str]:
    fields: dict[str, str] = {}
    for match in re.finditer(
        r"^\s*(?:public|protected|private|internal)\s+(?!static|const|readonly)"
        r"([A-Za-z_][\w.<>\[\], ]*)\s+(\w+)\s*(?:=[^;]*)?;",
        block,
        re.M,
    ):
        fields[match.group(2)] = re.sub(r"\s+", "", match.group(1))
    return fields


def _split_statements(lines: list[str], index: int = 0) -> tuple[list[tuple], int]:
    """把方法体切成语句树（语句 / 块），用于跳过只做簿记的 for、try 块。"""
    nodes: list[tuple] = []
    while index < len(lines):
        line = lines[index]
        if line == "}":
            return nodes, index + 1
        if line.startswith(("for (", "if (", "try", "foreach (")):
            index += 1
            if index < len(lines) and lines[index] == "{":
                index += 1
            body, index = _split_statements(lines, index)
            nodes.append(("block", line, body))
            continue
        if line == "{" or line.endswith("{"):
            body, index = _split_statements(lines, index + 1)
            nodes.append(("block", line, body))
            continue
        if line and not line.startswith("//"):
            nodes.append(("stmt", line, []))
        index += 1
    return nodes, index


def _contains_buf_read(nodes: list[tuple]) -> bool:
    for kind, source, body in nodes:
        if kind == "stmt" and "_buf." in source:
            return True
        if _contains_buf_read(body):
            return True
    return False


def _parse_enum(source_dir: Path, name: str) -> dict[str, int]:
    for path in source_dir.rglob(name + ".cs"):
        text = path.read_text(encoding="utf-8", errors="replace")
        match = re.search(r"public enum " + name + r"\s*\{(.*?)\n\}", text, re.S)
        if not match:
            continue
        values: dict[str, int] = {}
        current = 0
        for line in match.group(1).splitlines():
            line = line.strip().rstrip(",")
            if not line or line.startswith("[") or line.startswith("//"):
                continue
            explicit = re.match(r"(\w+)\s*=\s*(-?\d+)", line)
            key = line.split("=")[0].strip()
            if explicit:
                current = int(explicit.group(2))
            values[key] = current
            current += 1
        return values
    return {}


class StorySchema:
    """从反编译源码还原剧情节点图的二进制结构。"""

    def __init__(self) -> None:
        self.registry: dict[str, tuple[str, str]] = {}
        self.classes: dict[str, StoryClass] = {}
        self.pods: dict[str, tuple[str, list[tuple[str, str]]]] = {}
        self.node_types: dict[int, str] = {}
        self.node_type_names: dict[int, str] = {}
        self.action_types: dict[int, str] = {}
        self.action_type_names: dict[int, str] = {}

    @classmethod
    def from_directory(cls, source_dir: Path) -> "StorySchema":
        if not source_dir.is_dir():
            raise FileNotFoundError(f"未找到剧情模型源码目录: {source_dir}")
        schema = cls()
        for path in source_dir.rglob("*.cs"):
            text = path.read_text(encoding="utf-8", errors="replace")
            for name, base, block in _class_blocks(text):
                schema.registry.setdefault(name, (base, block))

        factory_path = source_dir / "IQIGame.Onigao.GamePlay" / "StoryFactory.cs"
        client_path = source_dir / "IQIGame.Onigao.GamePlay" / "StoryFactoryClient.cs"
        node_map: dict[str, str] = {}
        action_map: dict[str, str] = {}
        if factory_path.exists():
            node_map = dict(re.findall(r"EStoryNodeType\.(\w+) => new (\w+)\(\)", factory_path.read_text(encoding="utf-8", errors="replace")))
        if client_path.exists():
            action_map = dict(re.findall(r"EStoryAction\.(\w+) => new (\w+)\(\)", client_path.read_text(encoding="utf-8", errors="replace")))

        node_enum = _parse_enum(source_dir, "EStoryNodeType")
        action_enum = _parse_enum(source_dir, "EStoryAction")
        schema.node_types = {node_enum[key]: value for key, value in node_map.items() if key in node_enum}
        schema.node_type_names = {value: key for key, value in node_enum.items()}
        schema.action_types = {action_enum[key]: value for key, value in action_map.items() if key in action_enum}
        schema.action_type_names = {value: key for key, value in action_enum.items()}

        schema._parse_pods(source_dir)
        for class_name in list(schema.node_types.values()) + list(schema.action_types.values()):
            schema._ensure_class(class_name)
        return schema

    # -- 结构解析 -----------------------------------------------------------
    def _parse_pods(self, source_dir: Path) -> None:
        for path in source_dir.rglob("*_Extend.cs"):
            text = path.read_text(encoding="utf-8", errors="replace")
            for match in re.finditer(
                r"public static (\w+) Deserialize\(this \1 _, ByteBuf _buf\)\s*\{(.*?)\n\t\}",
                text,
                re.S,
            ):
                name, body = match.group(1), match.group(2)
                initializer = re.search(r"return new " + re.escape(name) + r"\s*\{(.*?)\};", body, re.S)
                if initializer:
                    pairs = [
                        (item.group(1), item.group(2))
                        for item in re.finditer(r"(\w+) = (_buf\.\w+\(\))", initializer.group(1))
                    ]
                    self.pods[name] = ("fields", pairs)
                elif "return default;" in body:
                    self.pods[name] = ("empty", [])

    def _ensure_class(self, class_name: str) -> StoryClass:
        if class_name in self.classes:
            return self.classes[class_name]
        if class_name not in self.registry:
            raise KeyError(f"未找到剧情类: {class_name}")
        base, block = self.registry[class_name]
        info = StoryClass(name=class_name, base=base, fields=_field_types(block), ops=[])
        self.classes[class_name] = info
        if base in self.registry and base != "SerializeCustomConfig":
            info.ops.extend(self._ensure_class(base).ops)
        body = _method_body(block, "DeSerialize(ByteBuf _buf)") or ""
        info.ops.extend(self._parse_ops(class_name, block, info.fields, body, set()))
        return info

    def _parse_ops(
        self,
        class_name: str,
        block: str,
        fields: dict[str, str],
        body: str,
        visited: set[str],
    ) -> list[tuple]:
        lines = [line.strip() for line in body.splitlines() if line.strip()]
        nodes, _ = _split_statements(lines)
        ops: list[tuple] = []
        for kind, source, children in nodes:
            if kind == "block":
                # for / try / if 块：剧情类里只用于建立索引等簿记，不读字节
                if _contains_buf_read(children):
                    raise ValueError(f"{class_name}: 循环体中出现未支持的字节读取: {source}")
                continue
            ops.extend(self._parse_statement(class_name, block, fields, source.strip(), visited))
        return ops

    def _parse_statement(
        self,
        class_name: str,
        block: str,
        fields: dict[str, str],
        line: str,
        visited: set[str],
    ) -> list[tuple]:
        if not line or line in ("{", "}") or line.startswith("//"):
            return []
        match = re.fullmatch(r"(\w+) = _buf\.(\w+)\(\);", line)
        if match and match.group(2) in READ_METHODS:
            return [(match.group(1), match.group(2), None)]
        match = re.fullmatch(r"(\w+) = \([A-Za-z0-9_.]+\)_buf\.ReadInt\(\);", line)
        if match:
            return [(match.group(1), "ReadInt", "enum")]
        match = re.fullmatch(r"(\w+) = _buf\.DeSerializeList<(\w+)>\(\);", line)
        if match:
            return [(match.group(1), "DeSerializeList", match.group(2))]
        match = re.fullmatch(r"(\w+) = _buf\.(DeSerializeListInt|DeSerializeListString|DeSerializeListFloat)\(\);", line)
        if match:
            return [(match.group(1), match.group(2), None)]
        match = re.fullmatch(r"(\w+) = _buf\.DeSerializeObject<(\w+)>\(\);", line)
        if match:
            return [(match.group(1), "DeSerializeObject", match.group(2))]
        if re.fullmatch(r"(\w+) = default;", line):
            return []
        match = re.fullmatch(r"(\w+) = (\w+)\.Deserialize\(_buf\);", line)
        if match and match.group(1) == match.group(2):
            return [(match.group(1), "POD", fields.get(match.group(1)))]
        match = re.fullmatch(r"(\w+) = new (\w+)\((.*)\);", line)
        if match:
            args = [item.strip() for item in match.group(3).split(",") if item.strip()]
            return [(match.group(1), "NEW", (match.group(2), args))]
        if line.startswith(("base.DeSerialize", "LogGame", "customConfig.Add", "id2Index")):
            return []
        if line.startswith("OnDeSerialize"):
            return self._parse_hook(class_name, block, fields, visited)
        raise ValueError(f"{class_name}: 无法识别的反序列化语句 {line}")

    def _parse_hook(self, class_name: str, block: str, fields: dict[str, str], visited: set[str]) -> list[tuple]:
        if class_name in visited:
            return []
        hook = _method_body(block, "OnDeSerialize(ByteBuf _buf)")
        if not hook:
            return []
        lines = [item.strip() for item in hook.splitlines() if item.strip()]
        nodes, _ = _split_statements(lines)
        ops: list[tuple] = []
        for kind, source, children in nodes:
            if kind == "block":
                if _contains_buf_read(children):
                    raise ValueError(f"{class_name}: OnDeSerialize 中存在未支持的字节读取")
                continue
            ops.extend(self._parse_statement(class_name, block, fields, source.strip(), visited | {class_name}))
        return ops

    # -- 解码 ---------------------------------------------------------------
    def read_object(self, class_name: str | None, buf: ByteBuf) -> dict[str, Any]:
        if class_name is None:
            return {}
        info = self._ensure_class(class_name)
        result: dict[str, Any] = {}
        for name, method, arg in info.ops:
            result[name] = self._read_value(method, arg, buf)
        return result

    def _read_value(self, method: str, arg: Any, buf: ByteBuf) -> Any:
        if method in READ_METHODS:
            return getattr(buf, READ_METHODS[method])()
        if method == "DeSerializeList":
            count = buf.read_int()
            if arg in VALUE_TYPES:
                return [self._read_pod(arg, buf) for _ in range(count)]
            return [self.read_object(arg, buf) if buf.read_bool() else None for _ in range(count)]
        if method == "DeSerializeListInt":
            return [buf.read_int() for _ in range(buf.read_int())]
        if method == "DeSerializeListString":
            return [buf.read_string() for _ in range(buf.read_int())]
        if method == "DeSerializeListFloat":
            return [buf.read_float() for _ in range(buf.read_int())]
        if method == "DeSerializeObject":
            return self.read_object(arg, buf) if buf.read_bool() else None
        if method == "POD":
            return self._read_pod(arg, buf)
        if method == "NEW":
            type_name, expressions = arg
            values = [self._read_expr(expr, buf) for expr in expressions]
            if type_name == "Vector3":
                return {"x": values[0], "y": values[1], "z": values[2]}
            if type_name == "Vector2":
                return {"x": values[0], "y": values[1]}
            if type_name == "Vector4":
                return {"x": values[0], "y": values[1], "z": values[2], "w": values[3]}
            return values
        raise ValueError(f"未知读取方式: {method}")

    def _read_expr(self, expression: str, buf: ByteBuf) -> Any:
        match = re.fullmatch(r"_buf\.(\w+)\(\)", expression)
        if not match or match.group(1) not in READ_METHODS:
            raise ValueError(f"无法识别的表达式: {expression}")
        return getattr(buf, READ_METHODS[match.group(1)])()

    def _read_pod(self, type_name: str | None, buf: ByteBuf) -> Any:
        if type_name is None:
            raise ValueError("POD 字段缺少类型信息")
        kind, pairs = self.pods.get(type_name, ("empty", []))
        if kind == "empty":
            return None
        return {name: self._read_expr(expr, buf) for name, expr in pairs}

    # -- 对外接口 -----------------------------------------------------------
    def read_story(self, data: bytes) -> dict[str, Any] | None:
        buf = ByteBuf(data)
        if not buf.read_bool():
            return None
        count = buf.read_int()
        nodes: list[dict[str, Any] | None] = []
        for _ in range(count):
            if not buf.read_bool():
                nodes.append(None)
                continue
            node: dict[str, Any] = {
                "id": buf.read_int(),
                "guid": buf.read_long(),
                "remark": buf.read_string(),
                "directJumpID": buf.read_int(),
                "autoWait": buf.read_float(),
                "forceNext": buf.read_float(),
            }
            config_count = buf.read_int()
            configs: dict[str, Any] = {}
            for _ in range(config_count):
                node_type = buf.read_int()
                type_name = self.node_type_names.get(node_type, f"Type{node_type}")
                if not buf.read_bool():
                    configs[type_name] = None
                    continue
                configs[type_name] = self.read_object(self.node_types.get(node_type), buf)
            node["customConfig"] = configs
            nodes.append(node)
        story: dict[str, Any] = {"nodes": nodes}
        story["storyType"] = buf.read_int()
        story["hasService"] = buf.read_bool()
        story["has3D"] = buf.read_bool()
        story["synopsis"] = buf.read_string()
        story["cameraMoveTime"] = buf.read_float()
        story["endMainPos"] = {"x": buf.read_float(), "y": buf.read_float(), "z": buf.read_float()}
        story["endMainRot"] = buf.read_float()
        story["dontSwitchPhasing"] = buf.read_bool()
        trailing = data[buf.pos:]
        if any(trailing):
            raise ValueError(
                f"剧情解析后仍有 {len(trailing)} 字节非零数据，结构可能已变更（可执行 dll --force 重新反编译后重试）"
            )
        return story

    def read_action_table(self, data: bytes) -> list[dict[str, Any] | None]:
        buf = ByteBuf(data)
        count = buf.read_int()
        actions: list[dict[str, Any] | None] = []
        for _ in range(count):
            if not buf.read_bool():
                actions.append(None)
                continue
            action: dict[str, Any] = {
                "id": buf.read_int(),
                "remark": buf.read_string(),
            }
            action_type = buf.read_int()
            action["actionType"] = action_type
            action["actionTypeName"] = self.action_type_names.get(action_type, f"Type{action_type}")
            present = buf.read_bool()
            action["data"] = self.read_object(self.action_types.get(action_type), buf) if present else None
            actions.append(action)
        trailing = data[buf.pos:]
        if any(trailing):
            raise ValueError(
                f"剧情行为表解析后仍有 {len(trailing)} 字节非零数据（可执行 dll --force 重新反编译后重试）"
            )
        return actions


def load_text_assets(bundle_path: Path) -> dict[str, bytes]:
    import UnityPy

    environment = UnityPy.load(bundle_path.read_bytes())
    assets: dict[str, bytes] = {}
    for obj in environment.objects:
        if obj.type.name != "TextAsset":
            continue
        resource = obj.read()
        raw = resource.m_Script
        assets[resource.m_Name] = raw.encode("utf-8", "surrogateescape") if isinstance(raw, str) else bytes(raw)
    return assets


def export_stories(
    bundle_paths: list[Path],
    schema: StorySchema,
    output_dir: Path,
    force: bool = False,
    console=None,
    progress=None,
) -> tuple[int, int, int]:
    """把剧情包里的每个 StoryConfig 导出为 indent=2 的 JSON。"""
    output_dir.mkdir(parents=True, exist_ok=True)
    loaded = [(bundle_path, load_text_assets(bundle_path)) for bundle_path in bundle_paths]
    task = None
    if progress is not None:
        task = progress.add_task("[cyan]解析 AVG 剧情节点图...", total=sum(len(assets) for _, assets in loaded))

    ok = skip = fail = 0
    for bundle_path, assets in loaded:
        bundle_dir = output_dir / bundle_path.stem
        for name, payload in sorted(assets.items()):
            target = bundle_dir / f"{name}.json"
            if target.exists() and not force:
                skip += 1
                if progress is not None and task is not None:
                    progress.advance(task)
                continue
            try:
                story = schema.read_story(payload)
            except Exception as ex:  # noqa: BLE001 - 单条剧情失败不影响整体导出
                fail += 1
                if console is not None:
                    console.print(f"[red]剧情解析失败[/red] {bundle_path.stem}/{name}: {type(ex).__name__}: {ex}")
                if progress is not None and task is not None:
                    progress.advance(task)
                continue
            bundle_dir.mkdir(parents=True, exist_ok=True)
            target.write_text(json.dumps(story, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            ok += 1
            if progress is not None and task is not None:
                progress.advance(task)
    return ok, skip, fail