from __future__ import annotations

import contextlib
import io
from collections import Counter
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any

from UnityCatalogReader import UnityCatalogReader


@dataclass
class ParsedCatalog:
    """从 catalog_0.0.0.bin / catalog.bin 解析出的结构化索引。"""

    locator_id: str
    version: int
    total_keys: int
    total_locations: int
    provider_counts: dict[str, int] = field(default_factory=dict)
    bundle_to_assets: dict[str, list[str]] = field(default_factory=dict)
    adv_story_bundles: dict[str, str] = field(default_factory=dict)
    text_sheet_bundles: dict[str, str] = field(default_factory=dict)
    battle_ai_bundles: dict[str, str] = field(default_factory=dict)
    interaction_bundles: dict[str, str] = field(default_factory=dict)
    scriptable_table_bundles: dict[str, str] = field(default_factory=dict)
    map_layout_bundles: dict[str, str] = field(default_factory=dict)

    def to_summary_dict(self) -> dict[str, Any]:
        return {
            "locator_id": self.locator_id,
            "version": self.version,
            "total_keys": self.total_keys,
            "total_locations": self.total_locations,
            "provider_counts": self.provider_counts,
            "total_bundles_mapped": len(self.bundle_to_assets),
            "adv_story_count": len(self.adv_story_bundles),
            "text_sheet_count": len(self.text_sheet_bundles),
            "battle_ai_count": len(self.battle_ai_bundles),
            "interaction_count": len(self.interaction_bundles),
            "scriptable_table_count": len(self.scriptable_table_bundles),
            "map_layout_count": len(self.map_layout_bundles),
            "adv_story_bundles": dict(sorted(self.adv_story_bundles.items())),
            "text_sheet_bundles": dict(sorted(self.text_sheet_bundles.items())),
            "battle_ai_bundles": dict(sorted(self.battle_ai_bundles.items())),
            "interaction_bundles": dict(sorted(self.interaction_bundles.items())),
            "scriptable_table_bundles": dict(sorted(self.scriptable_table_bundles.items())),
            "map_layout_bundles": dict(sorted(self.map_layout_bundles.items())),
            "bundle_to_assets": {
                k: sorted(set(v)) for k, v in sorted(self.bundle_to_assets.items())
            },
        }


def _extract_bundle_filename(internal_id_or_key: str) -> str:
    """从 internal_id 或 primary_key 提取纯文件名。"""
    text = str(internal_id_or_key or "").strip().replace("\\", "/")
    if "/" in text:
        text = text.rsplit("/", 1)[-1]
    return text


def parse_catalog_bytes(catalog_bytes: bytes, quiet: bool = True) -> ParsedCatalog:
    """使用 UnityCatalogReader 解析二进制/JSON Addressables Catalog。"""
    if quiet:
        with contextlib.redirect_stdout(io.StringIO()):
            reader = UnityCatalogReader(catalog_bytes)
    else:
        reader = UnityCatalogReader(catalog_bytes)

    provider_counts: Counter[str] = Counter()
    bundle_to_assets: dict[str, list[str]] = {}
    adv_story_bundles: dict[str, str] = {}
    text_sheet_bundles: dict[str, str] = {}
    battle_ai_bundles: dict[str, str] = {}
    interaction_bundles: dict[str, str] = {}
    scriptable_table_bundles: dict[str, str] = {}
    map_layout_bundles: dict[str, str] = {}

    total_locations = 0
    for key, loc_list in reader.resources.items():
        key_str = str(key)
        for loc in loc_list:
            total_locations += 1
            prov = str(getattr(loc, "provider_id", "") or "")
            if prov:
                provider_counts[prov] += 1

            rt_obj = getattr(loc, "resource_type", None)
            rt_name = str(getattr(rt_obj, "class_name", "") or "") if rt_obj else ""
            primary_key = str(getattr(loc, "primary_key", "") or "")
            deps = getattr(loc, "dependencies", None) or []

            # 记录 bundle -> 逻辑资源键映射（仅取非 hash 的可读 primary_key）
            if deps and primary_key and not primary_key.endswith(".bundle"):
                first_dep = deps[0]
                dep_file = _extract_bundle_filename(
                    getattr(first_dep, "primary_key", "")
                    or getattr(first_dep, "internal_id", "")
                )
                if dep_file:
                    bundle_to_assets.setdefault(dep_file, []).append(primary_key)

            # 识别 ADV 剧情时间轴包（ADV_*）
            if rt_name == "UnityEngine.Timeline.TimelineAsset" and key_str.startswith("ADV_"):
                if deps:
                    dep_file = _extract_bundle_filename(
                        getattr(deps[0], "primary_key", "")
                        or getattr(deps[0], "internal_id", "")
                    )
                    if dep_file:
                        adv_story_bundles[key_str] = dep_file

            # 识别远端 CDN 上的 UI/本地化 TextAsset 表与地图点位布局 BG_BPLD_*
            if rt_name == "UnityEngine.TextAsset" and primary_key and deps:
                dep_iid = str(getattr(deps[0], "internal_id", "") or "")
                if "RuntimePath" not in dep_iid:
                    dep_file = _extract_bundle_filename(
                        getattr(deps[0], "primary_key", "") or dep_iid
                    )
                    if dep_file:
                        if primary_key.startswith("BG_BPLD_"):
                            map_layout_bundles[primary_key] = dep_file
                        else:
                            text_sheet_bundles[primary_key] = dep_file

            # 识别 BattleAI / InteractionTableSO / CharaCardDataTable / ItemDetailTableAsset
            if deps and primary_key:
                dep_iid = str(getattr(deps[0], "internal_id", "") or "")
                if "RuntimePath" not in dep_iid:
                    dep_file = _extract_bundle_filename(
                        getattr(deps[0], "primary_key", "") or dep_iid
                    )
                    if dep_file:
                        if rt_name == "Neon.BattleAIData":
                            battle_ai_bundles[primary_key] = dep_file
                        elif rt_name == "Neon.Reaction.Data.ScriptableObjects.InteractionTableSO":
                            interaction_bundles[primary_key] = dep_file
                        elif rt_name in (
                            "Neon.CharaCardDataTable",
                            "Neon.UI.ItemDetailTableAsset",
                        ):
                            scriptable_table_bundles[primary_key] = dep_file

    return ParsedCatalog(
        locator_id=str(getattr(reader, "locator_id", "") or ""),
        version=int(getattr(reader, "version", 0) or 0),
        total_keys=len(reader.resources),
        total_locations=total_locations,
        provider_counts=dict(provider_counts.most_common()),
        bundle_to_assets={
            k: sorted(set(v)) for k, v in bundle_to_assets.items()
        },
        adv_story_bundles=adv_story_bundles,
        text_sheet_bundles=text_sheet_bundles,
        battle_ai_bundles=battle_ai_bundles,
        interaction_bundles=interaction_bundles,
        scriptable_table_bundles=scriptable_table_bundles,
        map_layout_bundles=map_layout_bundles,
    )


def parse_catalog_file(path: Path, quiet: bool = True) -> ParsedCatalog:
    """从磁盘文件解析 catalog.bin / catalog_0.0.0.bin。"""
    return parse_catalog_bytes(path.read_bytes(), quiet=quiet)
