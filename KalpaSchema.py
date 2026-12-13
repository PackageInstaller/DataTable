#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》热更 *Reflection.cs 原生 Protobuf 描述符加载模块。

直接读取热更反编译产物 MasterData/Assembly-CSharp/BlackJack/ConfigData/*Reflection.cs
中由官方 protoc 内嵌的 Base64 FileDescriptorProto，按依赖拓扑排序后直接加载到
google.protobuf.descriptor_pool.DescriptorPool，无需 DNFBDmp 与 protoc。
"""
from __future__ import annotations

import base64
import functools
import hashlib
import re
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from KalpaCommon import (
    CS_SCHEMA_NAMESPACE,
    HOTFIX_CSHARP_SUBDIR,
    HOTFIX_STATE_FILE,
    MASTER_DIR,
    SCHEMA_CACHE_DIR,
    console,
    load_json_file,
)

_REFLECTION_B64_CALL_RE = re.compile(
    r"Convert\.FromBase64String\s*\((.*?)\)",
    re.S,
)
_CS_STRING_LITERAL_RE = re.compile(
    r'@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"',
    re.S,
)

SPECIAL_STEM_ALIASES = {
    "configdatamozicontentbossfeature": "configdatamozicontentbossfeatureinfo",
}


def _schema_cache_dir(master_root: Optional[Path] = None) -> Path:
    if master_root is not None:
        return Path(master_root) / "schema"
    return Path(SCHEMA_CACHE_DIR)


def find_reflection_cs_dir(master_root: Optional[Path] = None) -> Optional[Path]:
    """定位热更反编译产物中的 BlackJack/ConfigData（含 *Reflection.cs）目录。"""
    root = Path(master_root) if master_root is not None else Path(MASTER_DIR)
    csharp_root = root / HOTFIX_CSHARP_SUBDIR
    candidates = (
        csharp_root / Path(*CS_SCHEMA_NAMESPACE.split(".")),
        csharp_root / CS_SCHEMA_NAMESPACE,
    )
    for d in candidates:
        if d.is_dir() and any(d.rglob("*Reflection.cs")):
            return d
    return None


def _reflection_cache_key(cs_dir: Path, master_root: Optional[Path] = None) -> str:
    """根据热更 DLL 状态及 *Reflection.cs 文件指纹计算缓存键。"""
    h = hashlib.md5()
    root = Path(master_root) if master_root is not None else Path(MASTER_DIR)
    state = load_json_file(root / HOTFIX_STATE_FILE)
    if state.get("source_md5"):
        h.update(f"md5:{state.get('source_md5')};".encode())
    refl_files = sorted(cs_dir.rglob("*Reflection.cs"))
    max_mtime = 0
    for p in refl_files:
        try:
            mt = int(p.stat().st_mtime)
            if mt > max_mtime:
                max_mtime = mt
        except OSError:
            continue
    h.update(f"count:{len(refl_files)};mtime:{max_mtime};dir:{cs_dir}".encode())
    return h.hexdigest()[:16]


def _extract_b64_from_reflection_cs(src: str) -> Optional[str]:
    """从单个 *Reflection.cs 源码中提取 Convert.FromBase64String(...) 内的 Base64 文本。"""
    m = _REFLECTION_B64_CALL_RE.search(src)
    if not m:
        return None
    arg_expr = m.group(1)
    parts: List[str] = []
    for lit_m in _CS_STRING_LITERAL_RE.finditer(arg_expr):
        lit = lit_m.group(0)
        if lit.startswith('@"'):
            parts.append(lit[2:-1].replace('""', '"'))
        else:
            inner = lit[1:-1]
            # 去掉 C# 转义空白（\n / \r / \t）与代码排版空格
            inner = (
                inner.replace("\\n", "")
                .replace("\\r", "")
                .replace("\\t", "")
            )
            parts.append(inner)
    if not parts:
        return None
    cleaned = re.sub(r"\s+", "", "".join(parts))
    return cleaned or None


def extract_reflection_descriptors(cs_dir: Path) -> List[Any]:
    """解析目录下全部 *Reflection.cs，返回按依赖拓扑排序后的 FileDescriptorProto 列表。"""
    from google.protobuf.descriptor_pb2 import FileDescriptorProto

    fds_by_name: Dict[str, Any] = {}
    for path in sorted(cs_dir.rglob("*Reflection.cs")):
        try:
            src = path.read_text(encoding="utf-8", errors="replace")
        except OSError:
            continue
        b64 = _extract_b64_from_reflection_cs(src)
        if not b64:
            continue
        try:
            blob = base64.b64decode(b64)
            fd = FileDescriptorProto()
            fd.ParseFromString(blob)
            if fd.name and fd.name not in fds_by_name:
                fds_by_name[fd.name] = fd
        except Exception:
            continue

    ordered: List[Any] = []
    visited: set = set()
    visiting: set = set()

    def visit(name: str) -> None:
        if name in visited or name in visiting:
            return
        fd = fds_by_name.get(name)
        if fd is None:
            return
        visiting.add(name)
        for dep in fd.dependency:
            visit(dep)
        visiting.discard(name)
        visited.add(name)
        ordered.append(fd)

    for name in sorted(fds_by_name):
        visit(name)
    return ordered


def build_reflection_fdset(
    cs_dir: Path,
    key: str,
    master_root: Optional[Path] = None,
    refresh: bool = False,
) -> bytes:
    """从 *Reflection.cs 组装（并缓存）原生 FileDescriptorSet。"""
    from google.protobuf.descriptor_pb2 import FileDescriptorSet

    cache_dir = _schema_cache_dir(master_root)
    cache_dir.mkdir(parents=True, exist_ok=True)
    fdset_path = cache_dir / f"reflection_{key}.pb"
    if fdset_path.is_file() and not refresh:
        return fdset_path.read_bytes()

    ordered_fds = extract_reflection_descriptors(cs_dir)
    if not ordered_fds:
        raise RuntimeError(f"未能从 {cs_dir} 解析到任何有效 *Reflection.cs 描述符")
    fds = FileDescriptorSet()
    fds.file.extend(ordered_fds)
    data = fds.SerializeToString()
    fdset_path.write_bytes(data)
    console.print(
        f"[green]proto 来源[/green] 热更 *Reflection.cs 原生描述符："
        f"{len(ordered_fds)} 个 FileDescriptorProto"
    )
    return data


def build_schema_fdset(
    refresh: bool = False,
    master_root: Optional[Path] = None,
) -> Tuple[bytes, str]:
    """从热更反编译目录读取原生 *Reflection.cs 描述符集。"""
    refl_dir = find_reflection_cs_dir(master_root)
    if refl_dir is None:
        csharp_root = Path(master_root or MASTER_DIR) / HOTFIX_CSHARP_SUBDIR
        raise FileNotFoundError(
            f"未找到热更反编译 *Reflection.cs（期望位于 {csharp_root / Path(*CS_SCHEMA_NAMESPACE.split('.'))}），"
            "请先执行热更 DLL 解密反编译（不要使用 --no-decompile）"
        )
    key = _reflection_cache_key(refl_dir, master_root)
    data = build_reflection_fdset(
        refl_dir, key, master_root=master_root, refresh=refresh
    )
    console.print(
        f"[cyan]proto 来源[/cyan] 热更 *Reflection.cs 原生描述符 ({refl_dir})"
    )
    return data, "热更 *Reflection.cs 原生描述符"


@functools.lru_cache(maxsize=8)
def _load_merged_pool_and_index_cached(
    schema_key: str,
    refresh: bool,
    master_root_str: str = "",
):
    from google.protobuf.descriptor_pb2 import FileDescriptorSet
    from google.protobuf.descriptor_pool import DescriptorPool
    from google.protobuf.message_factory import GetMessageClass

    fds = FileDescriptorSet.FromString(
        build_schema_fdset(
            refresh=refresh,
            master_root=Path(master_root_str) if master_root_str else None,
        )[0]
    )
    pool = DescriptorPool()
    for fd in fds.file:
        try:
            pool.Add(fd)
        except Exception:
            pool.AddSerializedFile(fd.SerializeToString())

    simple_index: Dict[str, List[str]] = {}

    def add_index(key: str, full_name: str):
        low = key.lower()
        bucket = simple_index.setdefault(low, [])
        if full_name not in bucket:
            bucket.append(full_name)

    def walk(pkg: str, prefix: str, messages):
        for msg in messages:
            full_name = ".".join(part for part in (pkg, prefix, msg.name) if part)
            simple = full_name.split(".")[-1]
            add_index(simple, full_name)
            if simple.lower().endswith("info"):
                add_index(simple[:-4], full_name)
            walk(
                pkg,
                ".".join(part for part in (prefix, msg.name) if part),
                msg.nested_type,
            )

    for fd in fds.file:
        walk(fd.package, "", fd.message_type)

    def make_message(full_name: str):
        desc = pool.FindMessageTypeByName(full_name)
        cls = GetMessageClass(desc)
        return cls()

    return pool, make_message, simple_index


def load_merged_pool_and_index(
    refresh: bool = False,
    master_root: Optional[Path] = None,
):
    """加载基于热更 *Reflection.cs 原生描述符的 DescriptorPool 与消息名索引。"""
    root_path = Path(master_root) if master_root is not None else None
    refl_dir = find_reflection_cs_dir(root_path)
    key = _reflection_cache_key(refl_dir, root_path) if refl_dir is not None else "missing"
    return _load_merged_pool_and_index_cached(
        key,
        bool(refresh),
        str(root_path) if root_path is not None else "",
    )


def _iter_file_lookup_keys(stem: str):
    seen = set()

    def add(v: str):
        v = v.lower()
        if v and v not in seen:
            seen.add(v)
            yield v

    low = stem.lower()
    base = re.sub(r"_\d+$", "", low)
    for item in add(low):
        yield item
    if base != low:
        for item in add(base):
            yield item
    for candidate in (low, base):
        if candidate.endswith("info"):
            for item in add(candidate[:-4]):
                yield item
        else:
            for item in add(candidate + "info"):
                yield item


def resolve_message_candidates(
    stem: str,
    merged_index: Dict[str, List[str]],
) -> Tuple[Optional[str], List[str]]:
    candidates: List[str] = []
    seen_full = set()

    def add_full(full_name: str):
        if full_name not in seen_full:
            seen_full.add(full_name)
            candidates.append(full_name)

    keys = list(_iter_file_lookup_keys(stem))
    for key in list(keys):
        alias = SPECIAL_STEM_ALIASES.get(key)
        if alias and alias not in keys:
            keys.append(alias)

    for key in keys:
        for full_name in merged_index.get(key, []):
            add_full(full_name)

    canonical_schema = candidates[0].split(".")[-1] if candidates else None
    return canonical_schema, candidates
