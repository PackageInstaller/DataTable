#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《湮灭：边境线》（Trinity Gears: Perimeter）立绘提取与数据表命名还原模块。

参考 CatFantasy 立绘模式规范：
- 命名格式：湮灭边境线_<角色名>_<皮肤/变体名>[_备注1_备注2...].png
- 数据表映射来源 (MasterData/Tables/cn/)：
  1. t_card.json      : id -> number_normal (角色全名)
  2. t_card_file.json : cardid -> name / action (角色档案名兜底)
  3. t_monster.json   : id -> number_normal (敌方单位名称兜底)
  4. t_card_skin.json : (cardId, skinId) -> aide_picture_name (皮肤/变体名)
- 立绘路径规则 (源自热更代码 SkinInfo.cs / CardDevelopSceneCtrl.cs)：
  * 武装立绘 (RoleImgType.Armoured):
    assets/resourceshot/textures/card/<cardId>/rwzjm-lh-<cardId>_<skinId>[_<extra>].png
    所在 Bundle: hot_textures_card.ab
  * 常规立绘 (CardPaint):
    assets/resourceshot/textures/cardpaint/<cardId>/rw-demo-<cardId>_<skinId>[_f].png
    所在 Bundle: hot_textures_cardpaint.ab / cardpaint_*.ab (cardpaint*.zip)
"""
from __future__ import annotations

import json
import re
import warnings
from concurrent.futures import ThreadPoolExecutor, as_completed
from dataclasses import dataclass
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Set, Tuple

import UnityPy
from rich.console import Console
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
)

console = Console()

GAME_PREFIX = "湮灭边境线"

# 匹配立绘容器路径：
#   assets/resourceshot/textures/card/1098/rwzjm-lh-1098_106.png
#   assets/resourceshot/textures/cardpaint/1001/rw-demo-1001_1.png
#   assets/resourceshot/textures/cardpaint/1094/rw-demo-1094_1_f.png
_PORTRAIT_PATH_RE = re.compile(
    r"^assets/resourceshot/textures/(card|cardpaint)/([^/]+)/([^/]+)\.(?:png|jpg|jpeg|tga)$",
    re.IGNORECASE,
)

# 匹配立绘文件主名中的 (card_id, skin_id, suffix)
_STEM_ID_RE = re.compile(
    r"^(?:rwzjm-lh-|rw-demo-)?(\d+)[_-](\d+)(.*)$",
    re.IGNORECASE,
)

_FS_TRANS = str.maketrans(
    {
        "/": "／",
        "\\": "＼",
        ":": "：",
        "*": "＊",
        "?": "？",
        '"': "＂",
        "<": "＜",
        ">": "＞",
        "|": "｜",
        "\r": "",
        "\n": "",
        "\t": " ",
    }
)


def _safe_fs_name(text: str) -> str:
    """清理文件名中的非法文件系统字符。"""
    cleaned = text.translate(_FS_TRANS).strip().strip(".")
    return cleaned or "未知"


def painting_filename(
    cha: str,
    skin: str,
    used: Set[str],
    notes: Optional[Iterable[str]] = None,
) -> str:
    """生成规范化立绘文件名：游戏名_角色名_皮肤名[_备注...].png（自动去重）。"""
    parts = [GAME_PREFIX, _safe_fs_name(cha), _safe_fs_name(skin)]
    for note in notes or []:
        cleaned = _safe_fs_name(str(note))
        if cleaned and cleaned != "未知":
            parts.append(cleaned)
    base = "_".join(parts) + ".png"
    if base not in used:
        used.add(base)
        return base
    n = 2
    while True:
        cand = "_".join(parts + [str(n)]) + ".png"
        if cand not in used:
            used.add(cand)
            return cand
        n += 1


@dataclass
class PaintingTables:
    """立绘名称解析所需的内存索引表。"""
    card_names: Dict[str, str]
    file_names: Dict[str, str]
    monster_names: Dict[str, str]
    skin_names: Dict[Tuple[str, str], str]
    skin_count: int = 0

    def resolve_character_name(self, card_id: str) -> Tuple[str, bool]:
        """根据 cardId 解析角色名称，返回 (名称, 是否命中数据表)。"""
        for mapping in (self.card_names, self.file_names, self.monster_names):
            name = mapping.get(card_id, "").strip()
            if name:
                return name, True
        return f"角色{card_id}", False

    def resolve_skin_name(self, card_id: str, skin_id: str) -> Tuple[str, bool]:
        """根据 (cardId, skinId) 解析皮肤/变体名称，返回 (名称, 是否命中数据表)。"""
        name = self.skin_names.get((card_id, skin_id), "").strip()
        if name:
            return name, True
        return f"皮肤{skin_id}", False


def _read_json_list(path: Path) -> List[Dict[str, Any]]:
    if not path.is_file():
        return []
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
        return data if isinstance(data, list) else []
    except Exception:
        return []


def load_painting_tables(tables_dir: Path, lang: str = "cn") -> PaintingTables:
    """从 MasterData/Tables/<lang>/ 加载立绘名称还原所需数据表。"""
    lang_dir = tables_dir / lang
    card_names: Dict[str, str] = {}
    for row in _read_json_list(lang_dir / "t_card.json"):
        cid = str(row.get("id", "")).strip()
        name = str(row.get("number_normal", "")).strip()
        if cid.isdigit() and name:
            card_names[cid] = name

    file_names: Dict[str, str] = {}
    for row in _read_json_list(lang_dir / "t_card_file.json"):
        cid = str(row.get("cardid", "")).strip()
        name = str(row.get("name", "") or row.get("action", "")).strip()
        if cid.isdigit() and name:
            file_names[cid] = name

    monster_names: Dict[str, str] = {}
    for row in _read_json_list(lang_dir / "t_monster.json"):
        mid = str(row.get("id", "")).strip()
        name = str(row.get("number_normal", "") or row.get("name", "")).strip()
        if mid.isdigit() and name:
            monster_names[mid] = name

    skin_names: Dict[Tuple[str, str], str] = {}
    for row in _read_json_list(lang_dir / "t_card_skin.json"):
        cid = str(row.get("cardId", "")).strip()
        sid = str(row.get("skinId", "")).strip()
        sname = str(row.get("aide_picture_name", "")).strip()
        if cid.isdigit() and sid.isdigit() and sname:
            skin_names[(cid, sid)] = sname

    return PaintingTables(
        card_names=card_names,
        file_names=file_names,
        monster_names=monster_names,
        skin_names=skin_names,
        skin_count=len(skin_names),
    )


def resolve_portrait_meta(
    container_path: str,
    tables: PaintingTables,
) -> Optional[Dict[str, Any]]:
    """
    解析立绘容器路径并结合数据表还原角色名、皮肤名与备注标签。
    示例输入:
      assets/resourceshot/textures/card/1098/rwzjm-lh-1098_106.png
      assets/resourceshot/textures/cardpaint/1001/rw-demo-1001_1.png
    """
    m = _PORTRAIT_PATH_RE.match(container_path.replace("\\", "/"))
    if not m:
        return None

    kind = m.group(1).lower()  # "card" (武装立绘) 或 "cardpaint" (常规立绘)
    dir_card_id = m.group(2).strip()
    stem = m.group(3).strip()

    card_id = dir_card_id
    skin_id = ""
    extra_suffix = ""

    ms = _STEM_ID_RE.match(stem)
    if ms:
        card_id = ms.group(1)
        skin_id = ms.group(2)
        extra_suffix = ms.group(3) or ""

    cha, cha_hit = tables.resolve_character_name(card_id)
    if skin_id:
        skin, skin_hit = tables.resolve_skin_name(card_id, skin_id)
    else:
        skin, skin_hit = stem, False

    notes: List[str] = []
    if kind == "card":
        notes.append("武装")

    low_suffix = extra_suffix.lower()
    if "_f" in low_suffix or low_suffix == "f":
        notes.append("女")
    if "hexie" in low_suffix or "hexie" in stem.lower():
        notes.append("和谐")
    # 保留除 _f / _hexie 外的其他特殊后缀备注
    rem = re.sub(r"[_-]?(?:f|hexie)\b", "", extra_suffix, flags=re.IGNORECASE).strip("_- ")
    if rem:
        notes.append(rem)

    return {
        "container_path": container_path,
        "kind": kind,
        "card_id": card_id,
        "skin_id": skin_id,
        "stem": stem,
        "character_name": cha,
        "skin_name": skin,
        "notes": notes,
        "hit": cha_hit and skin_hit,
        "cha_hit": cha_hit,
        "skin_hit": skin_hit,
    }


def collect_portrait_bundles(bundles_dir: Path, portrait_type: str = "all") -> List[Path]:
    """
    从本地 Assets/Bundles/ 目录收集有效立绘 Bundle：
    - card      -> hot_textures_card.ab
    - cardpaint -> hot_textures_cardpaint.ab + cardpaint_*.ab
    （自动排除 version_118 废弃损坏的 card_*.ab）
    """
    if not bundles_dir.is_dir():
        return []
    out: List[Path] = []
    ptype = portrait_type.lower()
    for p in sorted(bundles_dir.glob("*.ab")):
        low = p.name.lower()
        if ptype in ("all", "card") and low == "hot_textures_card.ab":
            out.append(p)
        elif ptype in ("all", "cardpaint") and (
            low == "hot_textures_cardpaint.ab" or low.startswith("cardpaint_")
        ):
            out.append(p)
    return out


def export_portraits_from_bundles(
    bundle_paths: List[Path],
    tables: PaintingTables,
    out_dir: Path,
    force: bool = False,
    limit: int = 0,
    jobs: int = 8,
) -> Dict[str, Any]:
    """
    从指定 Bundle 列表提取全部立绘 Texture2D 并依据数据表名称保存为 PNG。
    同时写出 Painting/painting_index.json (indent=2)。
    """
    warnings.filterwarnings("ignore", message="No valid Unity version found")
    out_dir.mkdir(parents=True, exist_ok=True)

    used_names: Set[str] = set()
    records: List[Dict[str, Any]] = []
    written = skipped = failed = 0
    cha_hits = skin_hits = full_hits = 0

    for bundle_path in bundle_paths:
        console.print(f"[cyan]正在解析立绘包:[/cyan] {bundle_path.name} ({bundle_path.stat().st_size / (1024*1024):.2f} MB)")
        try:
            env = UnityPy.load(str(bundle_path))
        except Exception as exc:
            console.print(f"[red]✗ 无法加载 Bundle {bundle_path.name}: {exc}[/red]")
            failed += 1
            continue

        # 1. 从 AssetBundle.m_Container 建立 PathID -> container_path 映射
        pid_to_container: Dict[int, str] = {}
        for obj in env.objects:
            if obj.type.name == "AssetBundle":
                ab = obj.read()
                for cpath, asset_info in ab.m_Container:
                    pid = getattr(asset_info.asset, "path_id", 0)
                    if pid and cpath:
                        pid_to_container[pid] = cpath

        # 2. 筛选所有命中立绘路径规范的 Texture2D 对象
        tex_tasks: List[Tuple[Any, Dict[str, Any], Path]] = []
        for obj in env.objects:
            if obj.type.name != "Texture2D":
                continue
            cpath = pid_to_container.get(obj.path_id, "")
            if not cpath:
                continue
            meta = resolve_portrait_meta(cpath, tables)
            if not meta:
                continue

            fname = painting_filename(meta["character_name"], meta["skin_name"], used_names, meta["notes"])
            dest = out_dir / fname
            meta["filename"] = fname
            meta["bundle"] = bundle_path.name

            if meta["cha_hit"]:
                cha_hits += 1
            if meta["skin_hit"]:
                skin_hits += 1
            if meta["hit"]:
                full_hits += 1

            tex_tasks.append((obj, meta, dest))
            if limit > 0 and (len(records) + len(tex_tasks)) >= limit:
                break

        if not tex_tasks:
            console.print(f"  [dim]{bundle_path.name} 中未发现符合路径规则的立绘 Texture2D。[/dim]")
            continue

        # 3. 并发解码并导出 PNG
        progress = Progress(
            SpinnerColumn(),
            TextColumn("[bold blue]{task.description}"),
            BarColumn(),
            MofNCompleteColumn(),
            TimeElapsedColumn(),
            TimeRemainingColumn(),
            console=console,
        )

        def _export_one(task_item: Tuple[Any, Dict[str, Any], Path]) -> Tuple[str, Dict[str, Any], Optional[str]]:
            obj, meta, dest = task_item
            if dest.is_file() and dest.stat().st_size > 0 and not force:
                return "skip", meta, None
            try:
                data = obj.read()
                img = data.image
                if img is None:
                    return "skip", meta, None
                meta["width"] = img.width
                meta["height"] = img.height
                img.save(dest, "PNG")
                return "ok", meta, None
            except Exception as exc:
                dest.unlink(missing_ok=True)
                return "fail", meta, str(exc)

        with progress:
            tid = progress.add_task(f"导出 {bundle_path.name}", total=len(tex_tasks))
            with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
                futs = [pool.submit(_export_one, item) for item in tex_tasks]
                for fut in as_completed(futs):
                    status, meta, err = fut.result()
                    if status == "ok":
                        written += 1
                        records.append(meta)
                    elif status == "skip":
                        skipped += 1
                        records.append(meta)
                    else:
                        failed += 1
                        if err:
                            console.print(f"  [red]✗ {meta['filename']}: {err}[/red]")
                    progress.advance(tid, 1)

        if limit > 0 and len(records) >= limit:
            break

    records.sort(key=lambda r: (r["card_id"], r["skin_id"], r["kind"], r["filename"]))
    index_data = {
        "total": len(records),
        "written": written,
        "skipped": skipped,
        "failed": failed,
        "character_hit": cha_hits,
        "skin_hit": skin_hits,
        "full_hit": full_hits,
        "items": records,
    }
    index_path = out_dir / "painting_index.json"
    index_path.write_text(json.dumps(index_data, indent=2, ensure_ascii=False), encoding="utf-8")

    console.print(
        f"[bold green]★ 立绘导出完成！[/bold green]写出: {written}，跳过: {skipped}，失败: {failed} | "
        f"角色命中: {cha_hits}/{len(records)}，皮肤全命中: {full_hits}/{len(records)} -> {out_dir}"
    )
    return index_data
