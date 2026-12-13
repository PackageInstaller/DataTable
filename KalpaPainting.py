#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》立绘（HeroPainting）分件拼接与数据表命名还原模块。"""
from __future__ import annotations

import functools
import json
import os
import re
import struct
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import UnityPy
from rich.progress import BarColumn, Progress, TextColumn

from KalpaCommon import (
    ASSETS_DIR,
    MASTER_DIR,
    PAINTING_BUNDLE_KEYWORD,
    ROOT_DIR,
    TABLES_SUBDIR,
    TARGET_BUNDLE_NAME,
    assets_platform_dir,
    console,
    mode_root,
)
from KalpaDownload import sync_bundles
from KalpaMasterData import get_textasset_bytes


# ---------------------------------------------------------------------------
# 立绘模式
#
# 真机逻辑（热更 DLL BlackJack.ProjectU.UI.DestinyUIHeroImgItem.ShowChr /
# ShareCardTenHeroShowItem.Show / GDTribulationSpListItemUIController.UpdateChar）：
#     cfg.GetCharacterShowInfo().HeroPainting
#         -> AssetUtility.GetAsset<GameObject>(prefab) -> Instantiate(prefab)
# 也就是直接实例化 ConfigDataCharacterShowInfo.HeroPainting 指向的 prefab。
#
# prefab 里立绘是多个 Image 节点：主图 + 超出 2048 画布的“边缘分件”
# （例如 Hero1016_Img_1 + Hero1016_img_02..04）。布局写在 RectTransform 里，
# 但美术在 Unity 编辑器手拖摆位常留有 0.5~4 Unity 单位的亚像素/数像素误差，
# 在 2048 原图分辨率（约 2.6x~3x 放大）下会暴露成 1~2px 透明缝或数像素错位。
# 还原流程：
#   1. 按 prefab RectTransform（含 preserveAspect）计算浮点起止坐标并做端点取整，
#      消除独立宽高取整制造的 1px 缝隙；
#   2. 以主图为基准，对紧邻四边的分件识别 Tight Sprite 透明边距并执行鲁棒像素
#      连续性微调（闭合缝隙、按需校正 2% 内微拉伸及切向偏移），无接缝实像素的
#      独立悬浮件则保持 prefab 原位不动。
# ---------------------------------------------------------------------------

GAME_TITLE = "天地劫"
PAINTING_DIR = os.path.join(ROOT_DIR, "Painting")
HERO_PAINTING_PREFAB_BUNDLE = "ui_uiprefab_heropaintingprefab_abs.b"
HERO_PAINTING_IMAGE_PREFIX = "ui_uiimage_heropainting_abs"


def _safe_fs_name(text: str) -> str:
    """文件名里不能出现的字符换成全角。"""
    table = str.maketrans({
        "/": "／", "\\": "＼", ":": "：", "*": "＊", "?": "？",
        '"': "'", "<": "＜", ">": "＞", "|": "｜",
        "\n": "", "\r": "", "\t": " ",
    })
    out = str(text or "").translate(table).strip()
    return out or "未知"


def _resolve_tables_dir(master_dir: Optional[Path] = None) -> Path:
    """优先使用 MasterData/Tables/，向下兼容旧布局 MasterData/。"""
    root = Path(master_dir) if master_dir else Path(MASTER_DIR)
    tables = root / TABLES_SUBDIR
    if tables.is_dir() and any(tables.glob("*.json")):
        return tables
    return root


def load_cn_string_table(master_dir: Optional[Path] = None) -> Dict[int, str]:
    """MasterData/Tables/configdatast_cn_*.json -> {字符串ID: 文本}。"""
    table: Dict[int, str] = {}
    root = _resolve_tables_dir(master_dir)
    for path in sorted(root.glob("configdatast_cn_*.json")):
        try:
            rows = json.loads(path.read_text(encoding="utf-8"))
        except Exception:
            continue
        for row in rows:
            key = row.get("ID")
            if isinstance(key, int):
                table[key] = row.get("Value")
    return table


def _str_key_text(key: str, table: Dict[int, str]) -> str:
    m = re.match(r"ST:(\d+)", str(key or ""))
    if not m:
        return str(key or "")
    return table.get(int(m.group(1)), "") or ""


# ConfigDataCharacterShowInfo / ConfigDataCharacterInfo /
# ConfigDataCharacterSkinInfo / configdatast_cn_* 的 protobuf 字段号
# （取自重建后的热更 DLL：XxxFieldNumber 常量，例如 HeroPaintingFieldNumber = 32、
#   configdatast_cn_* 的 IDFieldNumber = 2 / ValueFieldNumber = 3）
# 注意：皮肤表（CharacterSkinInfo）的主键就是 ShowInfo 的 ID（例如 251000），
# 不是 ShowInfo 里的 SkinId 字段（字段号 6，那是另一套编号）。
_SHOWINFO_FIELD_ID = 2
_SHOWINFO_FIELD_OWNER = 5
_SHOWINFO_FIELD_HERO_PAINTING = 32
_CHARINFO_FIELD_ID = 2
_CHARINFO_FIELD_NAME_KEY = 31
_SKININFO_FIELD_ID = 2
_SKININFO_FIELD_NAME_KEY = 21
_ST_FIELD_ID = 2
_ST_FIELD_VALUE = 3


def _pb_read_varint(buf: bytes, pos: int) -> Tuple[int, int]:
    value = 0
    shift = 0
    while True:
        b = buf[pos]
        pos += 1
        value |= (b & 0x7F) << shift
        shift += 7
        if not (b & 0x80):
            return value, pos


def _pb_walk(msg: bytes) -> Dict[int, Any]:
    """极简 protobuf 解析：{字段号: 值}（重复字段取第一个）。"""
    out: Dict[int, Any] = {}
    pos = 0
    size = len(msg)
    while pos < size:
        tag, pos = _pb_read_varint(msg, pos)
        field, wire = tag >> 3, tag & 7
        if wire == 0:
            value, pos = _pb_read_varint(msg, pos)
        elif wire == 2:
            length, pos = _pb_read_varint(msg, pos)
            value = msg[pos:pos + length]
            pos += length
        elif wire == 5:
            value = msg[pos:pos + 4]
            pos += 4
        elif wire == 1:
            value = msg[pos:pos + 8]
            pos += 8
        else:
            break
        out.setdefault(field, value)
    return out


def _configdata_rows(raw: bytes) -> List[Dict[int, Any]]:
    """configdata TextAsset 容器： [u32BE count][ (u32BE len)(protobuf) ]*。"""
    if len(raw) < 8:
        return []
    count = struct.unpack_from(">I", raw, 0)[0]
    pos = 4
    rows: List[Dict[int, Any]] = []
    while pos + 4 <= len(raw) and len(rows) < count:
        length = struct.unpack_from(">I", raw, pos)[0]
        pos += 4
        if length <= 0 or pos + length > len(raw):
            break
        rows.append(_pb_walk(raw[pos:pos + length]))
        pos += length
    return rows


def _bundle_text_assets(bundle_path: Path, prefixes: Tuple[str, ...]) -> Dict[str, bytes]:
    """从 configdata_abs.b 取需要的 TextAsset（当前版本原始表）。"""
    env = UnityPy.load(str(bundle_path))
    out: Dict[str, bytes] = {}
    for path, obj in env.container.items():
        if obj.type.name != "TextAsset":
            continue
        name = str(path).replace("\\", "/").rsplit("/", 1)[-1].lower()
        if name.endswith(".bytes") and name.startswith(prefixes):
            try:
                out[name[:-6]] = get_textasset_bytes(obj, obj.read())
            except Exception:
                continue
    return out


def _load_painting_entries_from_bundle(bundle_path: Path) -> List[Dict[str, str]]:
    """直接从当前 configdata_abs.b 的原始 protobuf 表解析立绘命名条目。

    MasterData/*.json 可能是旧版本导出（少掉新英雄的行、字符串表缺新条目），
    所以优先用原始表；字段号与 JSON 表一致。返回每个 HeroPainting 行一条：
    {stem(角色+皮肤), char, skin, owner, show_id}。
    """
    assets = _bundle_text_assets(bundle_path, ("configdatacharactershowinfo",
                                               "configdatacharacterinfo",
                                               "configdatacharacterskininfo",
                                               "configdatast_cn_"))
    show_raw = assets.get("configdatacharactershowinfo")
    char_raw = assets.get("configdatacharacterinfo")
    if not show_raw or not char_raw:
        return []

    st: Dict[int, str] = {}
    for name, raw in assets.items():
        if not name.startswith("configdatast_cn_"):
            continue
        for row in _configdata_rows(raw):
            sid = row.get(_ST_FIELD_ID)
            val = row.get(_ST_FIELD_VALUE)
            if isinstance(sid, int) and isinstance(val, bytes):
                st[sid] = val.decode("utf-8", "replace")

    char_name_key = {
        row.get(_CHARINFO_FIELD_ID): row.get(_CHARINFO_FIELD_NAME_KEY)
        for row in _configdata_rows(char_raw)
        if isinstance(row.get(_CHARINFO_FIELD_ID), int)
    }
    skin_name_key = {}
    skin_raw = assets.get("configdatacharacterskininfo")
    if skin_raw:
        for row in _configdata_rows(skin_raw):
            if isinstance(row.get(_SKININFO_FIELD_ID), int):
                skin_name_key[row[_SKININFO_FIELD_ID]] = row.get(_SKININFO_FIELD_NAME_KEY)

    def text(key) -> str:
        if not isinstance(key, bytes):
            return ""
        m = re.match(rb"ST:(\d+)", key)
        return st.get(int(m.group(1)), "") if m else key.decode("utf-8", "replace")

    entries: List[Dict[str, str]] = []
    for row in _configdata_rows(show_raw):
        hp = row.get(_SHOWINFO_FIELD_HERO_PAINTING)
        if not isinstance(hp, bytes) or b"HeroPaintingPrefab_ABS" not in hp:
            continue
        stem = re.sub(r"\.prefab$", "", hp.decode("utf-8", "replace").rsplit("/", 1)[-1], flags=re.I)
        entries.append({
            "stem": stem,
            "char": text(char_name_key.get(row.get(_SHOWINFO_FIELD_OWNER))),
            "skin": text(skin_name_key.get(row.get(_SHOWINFO_FIELD_ID))),
            "owner": str(row.get(_SHOWINFO_FIELD_OWNER) or ""),
            "show_id": str(row.get(_SHOWINFO_FIELD_ID) or ""),
        })
    return entries


@functools.lru_cache(maxsize=4)
def _painting_entries_cached(bundle_path: str, mtime: float) -> Tuple[Dict[str, str], ...]:
    del mtime  # 仅用于缓存失效
    return tuple(_load_painting_entries_from_bundle(Path(bundle_path)))


def load_painting_entries(
    assets_dir: Optional[Path] = None, master_dir: Optional[Path] = None
) -> List[Dict[str, str]]:
    """当前立绘命名条目（优先原始 configdata_abs.b，其次旧 MasterData JSON）。

    命名表必须用当前版本的数据表，否则新英雄（例如 Hero2510）不在表里，
    贴图包里就算有 Hero2510_Img 也不会被导出。
    """
    bundle_path = Path(assets_dir or ASSETS_DIR) / TARGET_BUNDLE_NAME
    if bundle_path.is_file():
        try:
            entries = list(_painting_entries_cached(str(bundle_path), bundle_path.stat().st_mtime))
            if entries:
                return entries
        except Exception:
            pass
    return _entries_from_json(master_dir)


def _entries_from_json(master_dir: Optional[Path] = None) -> List[Dict[str, str]]:
    root = _resolve_tables_dir(master_dir)
    st = load_cn_string_table(master_dir)

    def load(name: str) -> List[Dict[str, Any]]:
        path = root / name
        if not path.is_file():
            return []
        try:
            data = json.loads(path.read_text(encoding="utf-8"))
        except Exception:
            return []
        return data if isinstance(data, list) else []

    char_info = {r.get("ID"): r for r in load("ConfigDataCharacterInfo.json")}
    skin_info = {r.get("ID"): r for r in load("ConfigDataCharacterSkinInfo.json")}
    entries: List[Dict[str, str]] = []
    for row in load("ConfigDataCharacterShowInfo.json"):
        hp = str(row.get("HeroPainting") or "")
        m = re.search(r"/([^/]+)\.prefab$", hp, re.I)
        if not m:
            continue
        char = char_info.get(row.get("OwnerCharId"), {})
        skin = skin_info.get(row.get("ID"), {})
        entries.append({
            "stem": m.group(1),
            "char": _str_key_text(char.get("NameStrKey"), st)
            or _str_key_text(row.get("NamePingYingStrKey"), st),
            "skin": _str_key_text(skin.get("NameStrKey"), st),
            "owner": str(row.get("OwnerCharId") or ""),
            "show_id": str(row.get("ID") or ""),
        })
    return entries


def load_painting_name_map(
    assets_dir: Optional[Path] = None, master_dir: Optional[Path] = None
) -> Dict[str, Dict[str, str]]:
    """HeroPainting prefab 名 -> {角色名, 皮肤名, OwnerCharId, ShowId}。
    """
    result: Dict[str, Dict[str, str]] = {}
    for entry in load_painting_entries(assets_dir, master_dir):
        stem = entry["stem"]
        old = result.get(stem)
        if old is None or (not old.get("skin") and entry["skin"]) or (
            not old.get("char") and entry["char"]
        ):
            result[stem] = dict(entry)
    if result:
        return result
    return _load_painting_name_map_from_json(master_dir)


def _load_painting_name_map_from_json(
    master_dir: Optional[Path] = None,
) -> Dict[str, Dict[str, str]]:
    """MasterData/Tables JSON 版本（旧导出的兜底）。"""
    root = _resolve_tables_dir(master_dir)
    st = load_cn_string_table(master_dir)

    def load(name: str) -> List[Dict[str, Any]]:
        path = root / name
        if not path.is_file():
            return []
        try:
            data = json.loads(path.read_text(encoding="utf-8"))
        except Exception:
            return []
        return data if isinstance(data, list) else []

    char_info = {r.get("ID"): r for r in load("ConfigDataCharacterInfo.json")}
    skin_info = {r.get("ID"): r for r in load("ConfigDataCharacterSkinInfo.json")}
    result: Dict[str, Dict[str, str]] = {}
    for row in load("ConfigDataCharacterShowInfo.json"):
        hp = str(row.get("HeroPainting") or "")
        m = re.search(r"/([^/]+)\.prefab$", hp, re.I)
        if not m:
            continue
        stem = m.group(1)
        char = char_info.get(row.get("OwnerCharId"), {})
        skin = skin_info.get(row.get("ID"), {})
        entry = {
            "char": _str_key_text(char.get("NameStrKey"), st)
            or _str_key_text(row.get("NamePingYingStrKey"), st),
            "skin": _str_key_text(skin.get("NameStrKey"), st),
            "pinyin": _str_key_text(row.get("NamePingYingStrKey"), st),
            "owner": str(row.get("OwnerCharId") or ""),
            "show_id": str(row.get("ID") or ""),
        }
        old = result.get(stem)
        if old is None or (not old.get("skin") and entry["skin"]) or (
            not old.get("char") and entry["char"]
        ):
            result[stem] = entry
    return result


def painting_filename(
    char: str, used: set, notes: Optional[List[str]] = None
) -> str:
    """游戏名_角色名_皮肤名[_备注...].png，重名自动追加序号。"""
    parts = [GAME_TITLE, _safe_fs_name(char)]
    for note in notes or []:
        cleaned = _safe_fs_name(note)
        if cleaned and cleaned != "未知":
            parts.append(cleaned)
    base = "_".join(p for p in parts if p) + ".png"
    if base not in used:
        used.add(base)
        return base
    n = 2
    while f"{'_'.join(parts)}_{n}.png" in used:
        n += 1
    name = "_".join(parts) + f"_{n}.png"
    used.add(name)
    return name


def _hero_painting_assets(assets_dir: Path):
    """载入 prefab 包 + 贴图包。

    返回 (prefab env, serialized file, cab->bundle, sprite 索引, 缺失的 CAB 列表)。

    prefab 内的 m_Sprite 用 m_FileID 指向 externals[CAB]，这里把它映射回
    磁盘上的 ui_uiimage_heropainting_abs_*.b（不依赖 UnityPy 跨包解析）。
    缺失的 CAB 说明对应的 ui_uiimage_heropainting_abs_*.b 没下载，会把
    立绘导成残缺图，调用方据此给出提示。
    """
    prefab_path = assets_dir / HERO_PAINTING_PREFAB_BUNDLE
    if not prefab_path.is_file():
        return None
    env = UnityPy.load(str(prefab_path))
    bf = env.file
    sf = bf.files[list(bf.files.keys())[0]]
    cab2bundle: Dict[str, Path] = {}
    sprite_index: Dict[Tuple[str, int], Any] = {}
    for path in sorted(assets_dir.glob(HERO_PAINTING_IMAGE_PREFIX + "*.b")):
        env2 = UnityPy.load(str(path))
        sf2 = env2.file.files[list(env2.file.files.keys())[0]]
        cab2bundle[sf2.name] = path
        for pid, obj in sf2.objects.items():
            if obj.type.name == "Sprite":
                sprite_index[(path.name, pid)] = obj
    wanted = {
        str(ext.path).rsplit("/", 1)[-1] for ext in (sf.externals or [])
    }
    missing_cabs = sorted(c for c in wanted if c not in cab2bundle)
    return env, sf, cab2bundle, sprite_index, missing_cabs


def _painting_prefab_roots(sf) -> List[Tuple[int, str]]:
    objs = sf.objects

    def tt(obj):
        try:
            return obj.read_typetree()
        except Exception:
            return {}

    roots: List[Tuple[int, str]] = []
    for pid, obj in objs.items():
        if obj.type.name != "RectTransform":
            continue
        node = tt(obj)
        if node.get("m_Father", {}).get("m_PathID", 0) != 0:
            continue
        go = objs.get(node.get("m_GameObject", {}).get("m_PathID"))
        if go is None:
            continue
        name = str(tt(go).get("m_Name", ""))
        if name.startswith("Hero") or name.startswith("Boss"):
            roots.append((pid, name))
    return roots


def _collect_painting_nodes(sf, root_pid: int, cab2bundle, sprite_index):
    """按 Unity UI 规则遍历 prefab，返回每个 Image 节点。

    每个节点：{name, depth, sprite_obj, rect_min, size, sprite_rect, mesh_bounds, sprite_pivot}
      rect_min/size   : 节点 RectTransform 在 prefab 单位下的位置/尺寸（y 向上）
      sprite_rect     : Sprite.m_Rect（px）
      mesh_bounds     : 网格顶点范围（px，相对 sprite 轴心，y 向上）
      sprite_pivot    : Sprite.m_Pivot

    关键点：anchoredPosition 定位的是**轴心(pivot)**而不是矩形中心；
    Image(Simple) 会把 sprite 的 m_Rect 拉伸到 RectTransform 的 sizeDelta。
    """
    from UnityPy.helpers.MeshHelper import MeshHandler

    objs = sf.objects

    def tt(obj):
        try:
            return obj.read_typetree()
        except Exception:
            return {}

    nodes: List[Dict[str, Any]] = []

    def num(obj, key, default):
        """注意不能用 `value or default`：0.0 是合法取值（pivot/anchor 可能正好为 0）。"""
        if obj is None:
            return default
        value = obj.get(key) if isinstance(obj, dict) else getattr(obj, key, None)
        try:
            return float(value)
        except (TypeError, ValueError):
            return default

    # prefab 根节点名（Hero2022 / Boss240709...）用于识别残留的跨角色节点
    root_name = ""
    root_pid_obj = objs.get(root_pid)
    if root_pid_obj is not None:
        root_go = objs.get(tt(root_pid_obj).get("m_GameObject", {}).get("m_PathID"))
        if root_go is not None:
            root_name = str(tt(root_go).get("m_Name", ""))
    m_hero = re.search(r"(\d{3,})", root_name)
    root_hero_id = m_hero.group(1) if m_hero else None

    def walk(pid, depth, parent_rect_min, parent_rect_size):
        node = tt(objs[pid])
        go = objs.get(node.get("m_GameObject", {}).get("m_PathID"))
        if go is None:
            return
        go_tt = tt(go)
        name = str(go_tt.get("m_Name", ""))
        pos = node.get("m_AnchoredPosition") or {}
        delta = node.get("m_SizeDelta") or {}
        scale = node.get("m_LocalScale") or {}
        amin = node.get("m_AnchorMin") or {}
        amax = node.get("m_AnchorMax") or {}
        pivot = node.get("m_Pivot") or {}
        sx = num(scale, "x", 1.0)
        sy = num(scale, "y", 1.0)
        w = num(delta, "x", 0.0) * abs(sx)
        h = num(delta, "y", 0.0) * abs(sy)
        px = num(pivot, "x", 0.5)
        py = num(pivot, "y", 0.5)
        # 锚点参考位置（anchorMin==anchorMax 时为中心点）
        ax = (num(amin, "x", 0.0) + num(amax, "x", 0.5)) / 2.0
        ay = (num(amin, "y", 0.0) + num(amax, "y", 0.5)) / 2.0
        anchor = (
            parent_rect_min[0] + ax * parent_rect_size[0],
            parent_rect_min[1] + ay * parent_rect_size[1],
        )
        # 轴心对齐 anchor + anchoredPosition
        center = (anchor[0] + num(pos, "x", 0.0) * sx,
                  anchor[1] + num(pos, "y", 0.0) * sy)
        rect_min = (center[0] - px * w, center[1] - py * h)

        for comp in go_tt.get("m_Component", []) or []:
            co = objs.get(comp.get("component", {}).get("m_PathID"))
            if co is None or co.type.name != "MonoBehaviour":
                continue
            mb = tt(co)
            sprite_ptr = mb.get("m_Sprite")
            if not isinstance(sprite_ptr, dict) or not sprite_ptr.get("m_PathID"):
                continue
            fid = sprite_ptr.get("m_FileID") or 0
            cab = "*"
            if fid and fid - 1 < len(sf.externals):
                cab = sf.externals[fid - 1].path.rsplit("/", 1)[-1]
            bundle = cab2bundle.get(cab)
            if bundle is None:
                continue
            sprite_obj = sprite_index.get((bundle.name, sprite_ptr["m_PathID"]))
            if sprite_obj is None:
                continue
            sprite = sprite_obj.read()
            # 过滤从别的角色 prefab 复制粘贴后残留的节点
            # （如 Hero2022/白骨夫人 prefab 里残留了 Hero2004 的贴图节点）
            if depth > 0 and root_hero_id:
                m_sp = re.search(r"(?:[Hh]ero|[Hh]reo)(\d{3,})", str(sprite.m_Name))
                if m_sp and m_sp.group(1) != root_hero_id:
                    continue
            mesh = MeshHandler(sprite.m_RD, sf.version)
            mesh.process()
            verts = mesh.m_Vertices or []
            if not verts:
                continue
            ppu = float(getattr(sprite, "m_PixelsToUnits", 100.0) or 100.0)
            xs = [v[0] * ppu for v in verts]
            ys = [v[1] * ppu for v in verts]
            sp = sprite.m_Pivot
            sp_pivot = (num(sp, "x", 0.5), num(sp, "y", 0.5))
            rw = float(sprite.m_Rect.width)
            rh = float(sprite.m_Rect.height)
            node_rect_min = rect_min
            node_size = (w, h)
            # 按 Unity UI.Image.PreserveSpriteAspectRatio 处理 m_PreserveAspect=1
            if mb.get("m_PreserveAspect") and rw > 0 and rh > 0 and w > 0 and h > 0:
                sp_ratio = rw / rh
                if w / h > sp_ratio:
                    new_w = h * sp_ratio
                    node_rect_min = (rect_min[0] + (w - new_w) * px, rect_min[1])
                    node_size = (new_w, h)
                else:
                    new_h = w / sp_ratio
                    node_rect_min = (rect_min[0], rect_min[1] + (h - new_h) * py)
                    node_size = (w, new_h)
            nodes.append({
                "name": name,
                "depth": depth,
                "sprite_obj": sprite_obj,
                "rect_min": node_rect_min,
                "size": node_size,
                "sprite_rect": (rw, rh),
                "mesh_bounds": (min(xs), max(xs), min(ys), max(ys)),
                "sprite_pivot": sp_pivot,
                "ppu": ppu,
            })
        for child in node.get("m_Children", []) or []:
            walk(child.get("m_PathID"), depth + 1, rect_min, (w, h))

    walk(root_pid, 0, (0.0, 0.0), (0.0, 0.0))
    return nodes


def _find_opaque_edge_inset(arr, side: str, max_inset: int = 8, min_pixels: int = 12) -> int:
    """找出 Tight Sprite 面向接缝那一侧的纯透明外扩边距（仅跳过像素数 <=5% 峰值的空边）。"""
    h, w = arr.shape[:2]
    limit = min(max_inset, (w if side in ("L", "R") else h) // 4)
    counts: List[int] = []
    for k in range(limit + 1):
        if side == "R":
            line = arr[:, w - 1 - k, 3]
        elif side == "L":
            line = arr[:, k, 3]
        elif side == "B":
            line = arr[h - 1 - k, :, 3]
        else:
            line = arr[k, :, 3]
        counts.append(int((line > 64).sum()))
    peak = max(counts) if counts else 0
    if peak < min_pixels:
        return 0
    empty_thresh = max(2, int(peak * 0.05))
    for k, c in enumerate(counts):
        if c > empty_thresh:
            return k
    return 0


def _eval_seam_pm_union(r_line, c_line, base_t: int, dt: int):
    """用 Premultiplied-RGBA 并集截断 L1 误差 + Alpha IoU 评估接缝连续性。

    在实色接缝（如暗曜阳寰/赤妭韩无砂）等价于色彩截断 L1；
    在透明抠图接缝（如连环/紫炁/焕心）能精确对齐所有跨缝轮廓（剑刃、飘带、衣角）。
    """
    import numpy as np

    t = base_t + dt
    r_s = max(0, t)
    r_e = min(len(r_line), t + len(c_line))
    if r_e - r_s < 16:
        return None
    ra = r_line[r_s:r_e]
    ca = c_line[r_s - t : r_e - t]
    union = (ra[:, 3] > 20) | (ca[:, 3] > 20)
    n_u = int(union.sum())
    if n_u < 12:
        return None
    ra_u = ra[union]
    ca_u = ca[union]
    ra_pm = np.concatenate([ra_u[:, :3] * (ra_u[:, 3:4] / 255.0), ra_u[:, 3:4]], axis=1)
    ca_pm = np.concatenate([ca_u[:, :3] * (ca_u[:, 3:4] / 255.0), ca_u[:, 3:4]], axis=1)
    diff = np.abs(ra_pm - ca_pm).mean(axis=1)
    robust = float(np.minimum(diff, 35.0).mean())
    raw_err = float(diff.mean())
    inter128 = int(((ra[:, 3] > 128) & (ca[:, 3] > 128)).sum())
    union128 = int(((ra[:, 3] > 128) | (ca[:, 3] > 128)).sum())
    iou = inter128 / max(1, union128)
    return robust, raw_err, iou, n_u


def _align_child_to_root(
    root_arr,
    r_box: Tuple[int, int, int, int],
    child_img,
    c_box: Tuple[int, int, int, int],
    ppu: float,
    root_res_ratio: float = 1.0,
):
    """以主图四边为基准，对相邻分件做双侧边距裁切、原生比例校正与像素级接缝对齐。"""
    import numpy as np
    from PIL import Image as PILImage

    rx0, ry0, rx1, ry1 = r_box
    cx0, cy0, cx1, cy1 = c_box
    cw, ch = max(1, cx1 - cx0), max(1, cy1 - cy0)
    resized = (
        child_img.resize((cw, ch), PILImage.LANCZOS)
        if child_img.size != (cw, ch)
        else child_img
    )

    side = None
    if abs(cx1 - rx0) <= 30:
        side = "LEFT"
    elif abs(cx0 - rx1) <= 30:
        side = "RIGHT"
    elif abs(cy1 - ry0) <= 30:
        side = "TOP"
    elif abs(cy0 - ry1) <= 30:
        side = "BOTTOM"
    if side is None:
        return resized, cx0, cy0, cw, ch

    # 检测主图接缝侧是否存在 1~2px 透明边距（如 Hero1093 连环主图最右列为空）
    r_border_side = {"LEFT": "L", "RIGHT": "R", "TOP": "T", "BOTTOM": "B"}[side]
    c_border_side = {"LEFT": "R", "RIGHT": "L", "TOP": "B", "BOTTOM": "T"}[side]
    r_inset = _find_opaque_edge_inset(root_arr, r_border_side, max_inset=2, min_pixels=32)

    if side == "LEFT":
        r_line = root_arr[:, r_inset, :]
    elif side == "RIGHT":
        r_line = root_arr[:, root_arr.shape[1] - 1 - r_inset, :]
    elif side == "TOP":
        r_line = root_arr[r_inset, :, :]
    else:
        r_line = root_arr[root_arr.shape[0] - 1 - r_inset, :, :]

    if int((r_line[:, 3] > 64).sum()) < 12:
        return resized, cx0, cy0, cw, ch

    # 候选尺寸：1) prefab sizeDelta 尺寸；2) 按主图分辨率比例 * (100/ppu) 还原的原生切图尺寸
    candidates = [(cw, ch, resized, "prefab")]
    if ppu > 0 and root_res_ratio > 0:
        nat_s = (100.0 / ppu) * root_res_ratio
        pw = max(1, int(round(child_img.width * nat_s)))
        ph = max(1, int(round(child_img.height * nat_s)))
        if (
            (abs(pw - cw) >= 1 or abs(ph - ch) >= 1)
            and 0.45 <= pw / cw <= 1.50
            and 0.45 <= ph / ch <= 1.50
        ):
            p_img = (
                child_img
                if child_img.size == (pw, ph)
                else child_img.resize((pw, ph), PILImage.LANCZOS)
            )
            candidates.append((pw, ph, p_img, "native"))

    best = None
    base_prefab = None
    prefab_gap_orig = 0

    for tw, th, img_cand, tag in candidates:
        carr = np.asarray(img_cand, dtype=np.float32)
        c_inset = _find_opaque_edge_inset(carr, c_border_side, max_inset=8, min_pixels=16)
        if side == "LEFT":
            gap = (rx0 + r_inset) - (cx1 - c_inset)
            base_t = (cy0 + (ch - th) // 2) - ry0
            get_cl = lambda k, ca=carr, w=tw: ca[:, w - 1 - k, :]  # noqa: E731
            t_diff = abs(th - ch)
        elif side == "RIGHT":
            gap = (cx0 + c_inset) - (rx1 - r_inset)
            base_t = (cy0 + (ch - th) // 2) - ry0
            get_cl = lambda k, ca=carr: ca[:, k, :]  # noqa: E731
            t_diff = abs(th - ch)
        elif side == "TOP":
            gap = (ry0 + r_inset) - (cy1 - c_inset)
            base_t = (cx0 + (cw - tw) // 2) - rx0
            get_cl = lambda k, ca=carr, h=th: ca[h - 1 - k, :, :]  # noqa: E731
            t_diff = abs(tw - cw)
        else:
            gap = (cy0 + c_inset) - (ry1 - r_inset)
            base_t = (cx0 + (cw - tw) // 2) - rx0
            get_cl = lambda k, ca=carr: ca[k, :, :]  # noqa: E731
            t_diff = abs(tw - cw)

        ev0 = _eval_seam_pm_union(r_line, get_cl(c_inset), base_t, 0)
        if tag == "prefab":
            base_prefab = ev0
            prefab_gap_orig = gap

        # 切向搜索半径：常规 ±20px；若基线严重错位或测试原生尺寸，自动拓宽以覆盖起止锚点漂移
        if tag == "native":
            dt_max = min(60, max(25, t_diff // 2 + 22))
        elif ev0 is not None and (ev0[2] < 0.85 or ev0[1] > 25.0):
            dt_max = 42
        else:
            dt_max = 20

        k_lo = c_inset
        k_hi = c_inset + (min(6, max(0, -gap) + 1) if gap < 0 else 2)
        k_hi = min(k_hi, (tw if side in ("LEFT", "RIGHT") else th) - 2)
        for k in range(k_lo, k_hi + 1):
            cl = get_cl(k)
            for dt in range(-dt_max, dt_max + 1):
                ev = _eval_seam_pm_union(r_line, cl, base_t, dt)
                if ev is None:
                    continue
                robust, raw_err, iou, _nu = ev
                # 综合截断误差与轮廓重合度，小幅惩罚偏离 prefab 的偏移与裁切
                pen = 0.02 * abs(dt) + 0.12 * abs(k - c_inset) + (0.15 if tag == "native" else 0.0)
                key = robust + pen
                if best is None or key < best[0]:
                    best = (key, robust, raw_err, iou, tw, th, img_cand, tag, c_inset, k, dt, base_t, gap)

    if best is None or base_prefab is None:
        return resized, cx0, cy0, cw, ch

    _key, robust, raw_err, iou, tw, th, img_cand, tag, c_inset, best_k, best_dt, base_t, gap = best
    base_robust, base_raw, base_iou, _base_nu = base_prefab

    # 若接缝本身在 prefab 里存在较大间隙（>6px）且重合度低，视为独立悬浮件不强行贴合
    if prefab_gap_orig > 6 and base_iou < 0.5:
        return resized, cx0, cy0, cw, ch

    # 严格验收门槛，避免在纯色/稀疏噪点区域误改尺寸或误漂移
    use_best = False
    if tag == "native":
        if (
            robust < base_robust * 0.85
            and (base_robust - robust) >= 0.8
            and raw_err < base_raw
            and iou >= max(0.75, base_iou - 0.02)
        ):
            use_best = True
    else:
        if (
            (best_dt != 0 or best_k != c_inset)
            and robust < base_robust * 0.88
            and (base_robust - robust) >= 0.5
            and iou >= max(0.65, base_iou - 0.02)
        ):
            use_best = True

    if not use_best:
        img_cand = resized
        tw, th = cw, ch
        best_dt = 0
        best_k = _find_opaque_edge_inset(
            np.asarray(resized, dtype=np.float32), c_border_side, max_inset=8, min_pixels=16
        )
        base_t = (cy0 - ry0) if side in ("LEFT", "RIGHT") else (cx0 - rx0)
        # 若原始接缝重合度极低且本身无微缝，保持 prefab 原位不强行贴合
        if base_iou < 0.40 and prefab_gap_orig <= 0:
            return resized, cx0, cy0, cw, ch

    out_img = img_cand
    if side == "LEFT":
        if best_k > 0:
            out_img = img_cand.crop((0, 0, tw - best_k, th))
        nx0 = rx0 + r_inset - out_img.width
        ny0 = ry0 + base_t + best_dt
    elif side == "RIGHT":
        if best_k > 0:
            out_img = img_cand.crop((best_k, 0, tw, th))
        nx0 = rx1 - r_inset
        ny0 = ry0 + base_t + best_dt
    elif side == "TOP":
        if best_k > 0:
            out_img = img_cand.crop((0, 0, tw, th - best_k))
        nx0 = rx0 + base_t + best_dt
        ny0 = ry0 + r_inset - out_img.height
    else:
        if best_k > 0:
            out_img = img_cand.crop((0, best_k, tw, th))
        nx0 = rx0 + base_t + best_dt
        ny0 = ry1 - r_inset

    return out_img, nx0, ny0, out_img.width, out_img.height


def compose_painting(sf, root_pid: int, cab2bundle, sprite_index):
    """把 prefab 里的立绘节点按游戏渲染方式拼回完整 PNG，并自动消除接缝缝隙与错位。

    每个节点在画布中的绘制范围（prefab 单位）：
      sx = sizeDelta.x / m_Rect.width, sy = sizeDelta.y / m_Rect.height
      X = rect_min.x + (sprite_pivot.x * m_Rect.width + mesh_x) * sx
    换算成主图像素坐标后用端点取整避免 1px 取整裂缝，并对相邻分件做双侧边距裁切与像素级对齐。
    """
    from PIL import Image as PILImage
    from UnityPy.export.SpriteHelper import get_image_from_sprite

    nodes = _collect_painting_nodes(sf, root_pid, cab2bundle, sprite_index)
    if not nodes:
        return None
    root = nodes[0]
    root_sprite = root["sprite_obj"].read()
    root_w = float(root_sprite.m_Rect.width) or 1.0
    root_delta_w = root["size"][0] or root_w
    scale = root_w / root_delta_w  # prefab 单位 -> 画布像素
    root_res_ratio = root_w / 2048.0

    def _node_box(node) -> Tuple[int, int, int, int]:
        rw = node["sprite_rect"][0] or 1.0
        rh = node["sprite_rect"][1] or 1.0
        kx, ky = node["size"][0] / rw, node["size"][1] / rh
        spx, spy = node["sprite_pivot"]
        min_x, max_x, min_y, max_y = node["mesh_bounds"]
        x0 = (node["rect_min"][0] + (spx * rw + min_x) * kx) * scale
        x1 = (node["rect_min"][0] + (spx * rw + max_x) * kx) * scale
        y0 = -(node["rect_min"][1] + (spy * rh + max_y) * ky) * scale
        y1 = -(node["rect_min"][1] + (spy * rh + min_y) * ky) * scale
        ix0 = int(round(x0))
        iy0 = int(round(y0))
        ix1 = max(ix0 + 1, int(round(x1)))
        iy1 = max(iy0 + 1, int(round(y1)))
        return ix0, iy0, ix1, iy1

    try:
        import numpy as np
    except ImportError:
        np = None

    placed = []
    root_img = get_image_from_sprite(root_sprite)
    if root_img is None:
        return None
    r_box = _node_box(root)
    rw_px, rh_px = r_box[2] - r_box[0], r_box[3] - r_box[1]
    if root_img.size != (rw_px, rh_px):
        root_img = root_img.resize((rw_px, rh_px), PILImage.LANCZOS)
    placed.append((root_img, r_box[0], r_box[1], rw_px, rh_px))
    root_arr = np.asarray(root_img, dtype=np.float32) if np is not None else None

    for node in nodes[1:]:
        image = get_image_from_sprite(node["sprite_obj"].read())
        if image is None:
            continue
        c_box = _node_box(node)
        if root_arr is not None:
            aligned_img, ax, ay, aw, ah = _align_child_to_root(
                root_arr,
                r_box,
                image,
                c_box,
                float(node.get("ppu") or 100.0),
                root_res_ratio=root_res_ratio,
            )
            placed.append((aligned_img, ax, ay, aw, ah))
        else:
            cw_px, ch_px = c_box[2] - c_box[0], c_box[3] - c_box[1]
            if image.size != (cw_px, ch_px):
                image = image.resize((cw_px, ch_px), PILImage.LANCZOS)
            placed.append((image, c_box[0], c_box[1], cw_px, ch_px))

    if not placed:
        return None

    left = min(p[1] for p in placed)
    top = min(p[2] for p in placed)
    right = max(p[1] + p[3] for p in placed)
    bottom = max(p[2] + p[4] for p in placed)
    canvas = PILImage.new("RGBA", (max(1, right - left), max(1, bottom - top)), (0, 0, 0, 0))
    for image, x, y, w, h in placed:
        if image.size != (w, h):
            image = image.resize((w, h), PILImage.LANCZOS)
        canvas.alpha_composite(image, (x - left, y - top))
    return canvas


def orphan_single_sprite(stem: str, sprite_index):
    """prefab 缺失时，若该角色在贴图包里只有一张 <stem>_Img 整图则直接用。

    有分件（<stem>_Img_02...）时无法确定布局，跳过以免导出残缺图。
    """
    hits = []
    pat = re.compile(rf"{re.escape(stem)}_", re.I)
    for o in sprite_index.values():
        try:
            nm = str(o.read().m_Name)
        except Exception:
            continue
        if pat.match(nm):
            hits.append(nm)
    if len(hits) == 1 and re.fullmatch(rf"{re.escape(stem)}_img", hits[0], re.I):
        for o in sprite_index.values():
            try:
                if str(o.read().m_Name) == hits[0]:
                    return o
            except Exception:
                continue
    return None


def plan_painting_jobs(
    names: Dict[str, Dict[str, str]],
    pid_of: Dict[str, int],
    sprite_index,
    include_all: bool = False,
    limit: int = 0,
) -> List[Dict[str, Any]]:
    """把数据表条目+prefab 清单变成导出任务（stem / 角色 / 皮肤 / 文件名）。

    文件名与导出顺序保持一致，find 之类的排障命令可以直接复用。
    """
    used: set = set()
    jobs: List[Dict[str, Any]] = []

    def add(stem: str, char: str, direct=None):
        info = names.get(stem) or {}
        jobs.append({
            "stem": stem,
            "char": char,
            "file": painting_filename(char, used),
            "direct": direct,
            "owner": str(info.get("owner") or ""),
            "show_id": str(info.get("show_id") or ""),
        })

    for stem, info in names.items():
        char = info.get("char") or info.get("pinyin") or stem
        if stem in pid_of:
            add(stem, char)
            continue
        obj = orphan_single_sprite(stem, sprite_index)
        if obj is not None:
            add(stem, char, direct=obj)
    if include_all:
        have = {j["stem"] for j in jobs}
        for stem in pid_of:
            if stem not in have:
                add(stem, stem)
    if limit > 0:
        jobs = jobs[:limit]
    return jobs


def export_hero_paintings(
    assets_dir: Path,
    out_dir: Path,
    master_dir: Optional[Path] = None,
    force: bool = False,
    include_all: bool = False,
    limit: int = 0,
) -> Tuple[int, int, int]:
    """导出立绘到 out_dir，返回 (写出, 跳过, 失败)。

    天地劫所有皮肤共用同一个 HeroPainting prefab（皮肤差异在 Spine/3D 模型 /
    展示视频，静态立绘没有皮肤差分资源），所以每个英雄只导出一张。
    include_all=True 时连配置未引用的旧 prefab 一起导出。
    """
    assets = _hero_painting_assets(assets_dir)
    if assets is None:
        raise FileNotFoundError(
            f"缺少立绘 prefab 包: {assets_dir / HERO_PAINTING_PREFAB_BUNDLE}"
        )
    _env, sf, cab2bundle, sprite_index, missing_cabs = assets
    if missing_cabs:
        console.print(
            f"[yellow]⚠ 有 {len(missing_cabs)} 个立绘贴图包没下载，"
            "相关立绘会缺分件（重跑本命令会自动补齐）[/yellow]"
        )
    names = load_painting_name_map(assets_dir, master_dir)
    roots = _painting_prefab_roots(sf)
    pid_of = {name: pid for pid, name in roots}
    jobs = plan_painting_jobs(names, pid_of, sprite_index, include_all, limit)
    if not jobs:
        return 0, 0, 0

    out_dir.mkdir(parents=True, exist_ok=True)
    console.print(f"[cyan]立绘[/cyan] {len(jobs)} 张 → {out_dir}")
    ok = skip = fail = 0
    composed: Dict[str, Any] = {}
    with Progress(
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        TextColumn("{task.completed}/{task.total}"),
        console=console,
    ) as progress:
        task = progress.add_task("导出立绘", total=len(jobs))
        for job in jobs:
            stem = job["stem"]
            dest = out_dir / job["file"]
            if dest.is_file() and not force:
                skip += 1
                progress.advance(task)
                continue
            try:
                canvas = composed.get(stem)
                if canvas is None:
                    if job["direct"] is not None:
                        from UnityPy.export.SpriteHelper import get_image_from_sprite as _gif
                        canvas = _gif(job["direct"].read()).convert("RGBA")
                    else:
                        canvas = compose_painting(sf, pid_of[stem], cab2bundle, sprite_index)
                    if canvas is None:
                        raise RuntimeError("prefab 内没有可用的 Image 节点")
                    composed[stem] = canvas
                canvas.save(dest, "PNG")
                ok += 1
            except Exception as exc:  # noqa: BLE001
                fail += 1
                console.print(f"[red]✗ 立绘失败[/red] {stem}: {exc}")
            progress.advance(task)
    return ok, skip, fail


# ---------------------------------------------------------------------------
# 三种模式：资产 / 数据表 / 立绘
#
# 共同点是“自动检查更新”：每次都重新拉 AssetBundleManifest，用清单里的
# hash/大小和本地状态比对，只下载新增或变化的文件，其余跳过。
#   assets   ：全部 AssetBundle（UpdateClientData）
#   master   ：只有 configdata_abs.b，下载后导出 MasterData/*.json
#   painting ：数据表 + ui_*heropainting* 包，拼回立绘写到 <out>/Painting
# ---------------------------------------------------------------------------



def ensure_painting_assets(
    out_root: Optional[str],
    args,
    manifest: Optional[Tuple[str, List[Dict[str, Any]]]] = None,
) -> Dict[str, Any]:
    """确保立绘 prefab 包与全部分件贴图包存在且是最新版本。"""
    report = sync_bundles(
        out_root,
        "立绘资产",
        lambda n: PAINTING_BUNDLE_KEYWORD in str(n).lower(),
        args,
        manifest=manifest,
    )
    assets_dir = assets_platform_dir(out_root)
    if not (assets_dir / HERO_PAINTING_PREFAB_BUNDLE).is_file():
        raise FileNotFoundError(
            f"缺少立绘 prefab 包: {assets_dir / HERO_PAINTING_PREFAB_BUNDLE}"
        )
    return report


