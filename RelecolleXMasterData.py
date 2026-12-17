#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《リリコレX》（RelecolleX）MasterData 静态配置、硬编码数值表与资源表提取模块。"""
from __future__ import annotations

import argparse
import json
import re
import time
import zipfile
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

import UnityPy

from RelecolleXAssets import (
    BUNDLE_SUBDIR,
    build_catalog_summary,
    extract_bundle_entries,
    fetch_catalog,
)
from RelecolleXCommon import (
    DEFAULT_BILLING_FILENAME,
    DEFAULT_CONSTS_FILENAME,
    DEFAULT_ENV_FILENAME,
    DEFAULT_PLATFORM,
    DEFAULT_RETRIES,
    GATE_INIT_URL,
    MASTER_STATE_FILE,
    PRE_GACHA_API_URL,
    SERVER_DATA_BASE,
    SUPPORTED_PLATFORMS,
    assets_platform_dir,
    console,
    download_stream_to_file,
    http_get_text,
    master_dir,
    resolve_apk_path,
    resolve_input_file,
    safe_rel_path,
    write_bytes_atomic,
    write_json_atomic,
)
from RelecolleXCrypto import decrypt_env_data, extract_apk_text_assets

# ---------------------------------------------------------------------------
# 从 libil2cpp.so 逆向还原的静态数值表与预注册兜底配置表
# 来源：
#   - Moana.Common.PlayerStaticTable..cctor (0x02B23EEC)
#   - Moana.Outgame.PetStaticTable..cctor (0x02A89FD8)
#   - Moana.Common.ItemType (TypeDefIndex: 10531)
#   - Moana.Common.MoanaApi.PreGachaGetGameDataFallbackSettings (0x02AFA874 / 0x02AFC82C)
# ---------------------------------------------------------------------------

ITEM_TYPE_ENUM: Dict[str, int] = {
    "None": 0,
    "Cost": 1,
    "Jewel": 2,
    "Lvup": 3,
    "Rankup": 4,
    "Awake": 5,
    "Skill": 6,
    "Weapon": 7,
    "Chara": 8,
    "Gold": 9,
    "PetLvup": 10,
    "PetAwake": 11,
    "Pet": 12,
    "Stamina": 101,
}

PLAYER_STATIC_TABLE: Dict[str, Any] = {
    "LevelExp": [
        56, 149, 247, 349, 456, 568, 686, 810, 940, 1076,
        1218, 1368, 1525, 1690, 1862, 2043, 2233, 2432, 2641, 2860,
        3089, 3330, 3583, 3848, 4125, 4417, 4722, 5043, 5379, 5731,
        6101, 6488, 6895, 7321, 7768, 8237, 8729, 9245, 9786, 10353,
        10948, 11572, 12226, 12913, 13632, 14387, 15179, 16009, 16880, 17793,
        18750, 19755, 20808, 21913, 23071, 24286, 25560, 26897, 28298, 29768,
        31309, 32926, 34621, 36399, 38264, 40220, 42271, 44421, 46677, 49043,
        51524, 54126, 56855, 59717, 62719, 65866, 69168, 72630, 76261, 80069,
        84063, 88251, 92644, 97250, 102082, 107148, 112462, 118035, 123880, 130009,
        136437, 143179, 150249, 157664, 165441, 173596, 182150, 191120, 200527, 207675,
        212989, 218562, 224407, 230536, 236964, 243706, 250776, 258191, 265968, 274123,
        282677, 291647, 301054, 310921, 321268, 332119, 343500, 355435, 367953, 381080,
        394848, 409286, 424429, 440309, 456964, 474431, 492750, 511961, 532109, 553240,
        575400, 598641, 623015, 648577, 675385, 703500, 732986, 763909, 796340, 830352,
        866022, 903431, 942663, 983809, 1026960, 1072215, 1119676, 1169450, 1221652, 1276398,
        1333813, 1394028, 1457177, 1523406, 1592863, 1665706, 1742100, 1822219, 1906243, 1994364,
        2086781, 2183703, 2285351, 2391953, 2503753, 2621003, 2743969, 2872930, 3008178, 3150019,
        3298775, 3454784, 3618397, 3789988, 3790988, 3845734, 3903149, 3963364, 4026513, 4092742,
        4162199, 4235042, 4311436, 4391555, 4475579, 4563700, 4656117, 4753039, 4854687, 4961289,
        5073089, 5190339, 5313305, 5442266, 5577514, 5719355, 5868111, 6024120, 6187733,
    ],
    "LevelStamina": [
        60, 60, 61, 61, 62, 62, 63, 63, 64, 64,
        65, 65, 66, 66, 67, 68, 70, 75, 80, 85,
        90, 95, 100, 110, 120, 125, 125, 126, 126, 127,
        127, 127, 128, 128, 128, 129, 129, 129, 130, 130,
        130, 131, 131, 131, 132, 132, 132, 133, 133, 133,
        134, 134, 134, 135, 135, 135, 136, 136, 136, 137,
        137, 137, 138, 138, 138, 139, 139, 139, 140, 140,
        140, 141, 141, 141, 142, 142, 142, 143, 143, 143,
        144, 144, 144, 145, 145, 145, 146, 146, 146, 147,
        147, 147, 148, 148, 148, 149, 149, 149, 150, 150,
        150, 151, 151, 151, 152, 152, 152, 153, 153, 153,
        154, 154, 154, 155, 155, 155, 156, 156, 156, 157,
        157, 157, 158, 158, 158, 159, 159, 159, 160, 160,
        160, 161, 161, 161, 162, 162, 162, 163, 163, 163,
        164, 164, 164, 165, 165, 165, 166, 166, 166, 167,
        167, 167, 168, 168, 168, 169, 169, 169, 170, 170,
        170, 171, 171, 171, 172, 172, 172, 173, 173, 173,
        174, 174, 174, 175, 175, 175, 176, 176, 176, 177,
        177, 177, 178, 178, 178, 179, 179, 179, 180, 180,
        180, 181, 181, 181, 182, 182, 182, 183, 183, 183,
    ],
    "StaminaRecoveryInterval": 300,
    "StaminaItemValue": [40, 80, 120],
    "SkillEnhanceRate": [10, 10, 10, 10, 10, 10, 10, 10],
    "BluePrintRequired": [0, 0, 0, 16, 10, 4],
    "GuildHunterScoreRate": [1, 5, 15, 20],
    "GuildHunterUseEnergyForOneChallenge": [100, 200, 300],
    "DifficultyName": ["NORMAL", "HARD", "VERY HARD", "EXTREME"],
    "DifficultyNameJp": ["ノーマル", "ハード", "ベリーハード", "エクストリーム"],
    "ContentOpenClan": [1, 2, 11],
}

PET_STATIC_TABLE: Dict[str, Any] = {
    "PetLevelExp": [
        56, 149, 247, 349, 456, 568, 686, 810, 940, 1076,
        1218, 1368, 1525, 1690, 1862, 2043, 2233, 2432, 2641, 2860,
        3089, 3330, 3583, 3848, 4125, 4417, 4722, 5043, 5379, 5731,
        6101, 6488, 6895, 7321, 7768, 8237, 8729, 9245, 9786, 10353,
        10948, 11572, 12226, 12913, 13632, 14387, 15179, 16009, 16880, 17793,
        18750, 19755, 20808, 21913, 23071, 24286, 25560, 26897, 28298, 29768,
        31309, 32926, 34621, 36399, 38264, 40220, 42271, 44421, 46677, 49043,
        51524, 54126, 56855, 59717, 62719, 65866, 69168, 72630, 76261, 80069,
        84063, 1,
    ],
    "PetLevelItemExp": [400, 2000, 10000],
    "PetAwakeItemNum": [30, 100, 120, 150],
    "PetAwakeGold": [15000, 30000, 45000, 60000],
    "PetAwakeExchangeRate": [
        {"step": 1, "num": 20},
        {"step": 2, "num": 40},
        {"step": 3, "num": 60},
        {"step": 4, "num": 80},
        {"step": 5, "num": 400},
    ],
    "PetAwakeConversionItem": "IPA001",
    "PetAwakeConversionRate": [0, 0, 1, 10, 50],
}

# PreGachaGetGameDataFallbackSettings.GetCharaData (0x02AFA874)
PRE_GACHA_CHARA_TUPLES: Tuple[Tuple[str, str], ...] = (
    ("CPC0001TLP", "ゼウス"),
    ("CPC0002RLR", "デウスエクスマキナ"),
    ("CPC0003PWZ", "ヴェルダンディ"),
    ("CPC0004I9U", "ヘラ"),
    ("CPC0005WWY", "ヴァルキリー"),
    ("CPC0006B22", "アテナ"),
    ("CPC0007MBW", "バハムート"),
    ("CPC0008MUA", "フェニックス"),
    ("CPC0009RBI", "ヘルメス"),
    ("CPC0010ETI", "アポロン"),
    ("CPC0011Y5Y", "イシス"),
    ("CPC0012VF8", "タケミカヅチ"),
    ("CPC0013B2W", "ラクシュミ"),
    ("CPC0014VWE", "イズン"),
    ("CPC0015OV0", "ユニコーン"),
    ("CPC0016ESY", "ケルベロス"),
    ("CPC0017YWB", "アイリス"),
    ("CPC0018LHZ", "アヌビス"),
    ("CPC0019A7J", "アレス"),
    ("CPC0020FIZ", "パールヴァティ"),
    ("CPC0021SS9", "ヘイムダル"),
    ("CPC0022SDJ", "猫将軍"),
    ("CPC0023AGZ", "メドゥーサ"),
    ("CPC0024JQ5", "ドリアード"),
    ("CPC0025M2D", "アリエス"),
    ("CPC0026UQU", "イシュタル"),
    ("CPC0027O20", "ヘスティア"),
    ("CNC0031PJS", "エーデルワイス"),
    ("CNC0032EFA", "パパイヤ"),
    ("CNC0033S72", "巴御前"),
    ("CNC0034JM0", "サクラ"),
    ("CNC0035K5T", "アーサー"),
    ("CNC0036I2W", "ソロモン"),
    ("CNC0037Y9W", "カーミラ"),
    ("CNC0038K9P", "カモミール"),
    ("CNC0039BVE", "シトラス"),
    ("CNC0040KP6", "ティアラ"),
    ("CNC0041NE3", "ラピスラズリ"),
    ("CNC0042BQI", "ティラミス"),
    ("CNC0043HUG", "ミルフィーユ"),
    ("CNC0044CAU", "リンゴ"),
    ("CNC0045K4C", "ユリ"),
    ("CNC0046INZ", "風魔小太郎"),
    ("CNC0047BWH", "かんざし"),
    ("CNC0048MX8", "ペルセウス"),
    ("CNC0049JBP", "カエサル"),
    ("CNC0050I23", "ローレライ"),
    ("CNC0051A3L", "ファム・ファタール"),
    ("CNC0052JTF", "メタトロン"),
    ("CNC0053SYB", "ペパーミント"),
    ("CNC0054NPK", "ラベンダー"),
    ("CNC0055YQB", "イヤリング"),
    ("CNC0056YKV", "トパーズ"),
    ("CNC0057LDA", "ドーナッツ"),
    ("CNC0058Q42", "ショートケーキ"),
    ("CNC0059DA7", "アクアマリン"),
    ("CNC0060QKN", "ヒナギク"),
    ("CNC0061NE8", "マモン(元魔王)"),
    ("CNC0062ST1", "ドクダミ"),
    ("CNC0063O5U", "風鈴"),
    ("CNC0064Y9K", "手毬"),
    ("CNC0065WH6", "コロンブス"),
    ("CNC0066EET", "ロビンフッド"),
    ("CNC0067Q87", "ホムンクルス"),
    ("CNC0068QBX", "シダーウッド"),
    ("CNC0069BO2", "クローブ"),
    ("CNC0070LU6", "ターコイズ"),
    ("CNC0071XG6", "ビスケット"),
    ("CNC0072DNA", "アイスクリーム"),
    ("CNC0117TX6", "ヒナギク(記念)"),
    ("CNC0118HUZ", "狐火"),
    ("CNC0119IUN", "ドミニオン"),
    ("CNC0120YAF", "プディング"),
    ("CNC0121W70", "シロツメクサ"),
)


def build_pre_gacha_chara_list() -> List[Dict[str, Any]]:
    """构造与 MoanaApi.PreGachaGetGameDataFallbackSettings.GetCharaData 等价的角色列表。"""
    rarity = 5
    items: List[Dict[str, Any]] = []
    for order_idx, (chara_id, name) in enumerate(PRE_GACHA_CHARA_TUPLES, start=1):
        items.append(
            {
                "chara_id": chara_id,
                "category": 2,
                "name": name,
                "kana": name,
                "order": order_idx,
                "rarity": rarity,
                "tribe_type": 1,
                "ele_type": 1,
                "height": "150",
                "bwh_size": "Dummy",
                "cv_name": "Dummy",
                "il_name": "Dummy",
                "like": "Dummy",
                "dislike": "Dummy",
                "flavor": f"{name}のフレーバーテキスト",
            }
        )
        if chara_id == "CNC0043HUG":
            rarity = 4
        elif chara_id == "CNC0058Q42":
            rarity = 3
    return items


def build_pre_gacha_rewards() -> Dict[str, List[Dict[str, Any]]]:
    """构造与 MoanaApi.PreGachaGetGameDataFallbackSettings.GetRewardData 等价的奖励里程碑。"""
    def _step(step_num: int, item_type: int, item_id: str, num: int) -> Dict[str, Any]:
        return {
            "step_num": step_num,
            "reward": {
                "type": item_type,
                "id": item_id,
                "num": num,
            },
        }

    return {
        "register": [_step(s, ITEM_TYPE_ENUM["Jewel"], "IGM002", 750) for s in (10000, 30000, 50000)],
        "follower": [_step(s, ITEM_TYPE_ENUM["Jewel"], "IGM002", 500) for s in (5000, 10000)],
        "gacha_total": [_step(s, ITEM_TYPE_ENUM["Jewel"], "IGM002", 200) for s in (500, 1000, 1500)],
        "gacha_individual": [
            _step(10, ITEM_TYPE_ENUM["Jewel"], "IGM002", 100),
            _step(20, ITEM_TYPE_ENUM["Gold"], "IGG001", 100),
            _step(30, ITEM_TYPE_ENUM["Jewel"], "IGM002", 200),
            _step(40, ITEM_TYPE_ENUM["Lvup"], "ISP001", 3),
            _step(50, ITEM_TYPE_ENUM["Jewel"], "IGM002", 200),
            _step(60, ITEM_TYPE_ENUM["Rankup"], "R1AP31", 20),
            _step(70, ITEM_TYPE_ENUM["Rankup"], "R1AM31", 20),
            _step(80, ITEM_TYPE_ENUM["Gold"], "IGG001", 200),
            _step(90, ITEM_TYPE_ENUM["Lvup"], "ISP001", 6),
            _step(100, ITEM_TYPE_ENUM["Jewel"], "IGM002", 200),
        ],
    }


def _load_source_bytes(
    filename: str,
    explicit_path: Optional[str | Path],
    apk_texts: Dict[str, bytes],
    apk_asset_name: str,
) -> Tuple[Optional[bytes], Optional[str]]:
    """优先从显式路径或磁盘读取，缺失时回退到 APK TextAsset。"""
    resolved = resolve_input_file(filename, explicit_path=explicit_path)
    if resolved is not None:
        return resolved.read_bytes(), str(resolved)
    if apk_asset_name in apk_texts:
        return apk_texts[apk_asset_name], f"apk:assets/bin/Data:{apk_asset_name}"
    return None, None


def _extract_spine_textassets_from_bundle(
    bundle_path: Path,
    dest_dir: Path,
) -> List[str]:
    """从单个 AssetBundle 中提取 Spine/TextAsset 文件到指定目录。"""
    env = UnityPy.load(str(bundle_path))
    path_map: Dict[int, str] = {}
    for obj in env.objects:
        if obj.type.name == "AssetBundle":
            ab = obj.read()
            for cpath, ptr in getattr(ab, "m_Container", []) or []:
                asset_ref = getattr(ptr, "asset", ptr)
                pid = int(getattr(asset_ref, "path_id", 0) or 0)
                if cpath and pid:
                    path_map[pid] = cpath

    written: List[str] = []
    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        ta = obj.read()
        obj_name = getattr(ta, "m_Name", "") or f"TextAsset_{obj.path_id}"
        script = getattr(ta, "m_Script", b"")
        raw = (
            script.encode("utf-8", errors="surrogateescape")
            if isinstance(script, str)
            else bytes(script)
        )

        cpath = path_map.get(int(obj.path_id))
        if cpath:
            rel = safe_rel_path(cpath)
            if rel.startswith("Assets/UI/Animation/UI/Common/GlobalNavi/"):
                rel = "GlobalNavi/" + rel[len("Assets/UI/Animation/UI/Common/GlobalNavi/") :]
            elif rel.startswith("Assets/"):
                rel = rel[len("Assets/") :]
            out_path = dest_dir / rel
        else:
            # SpineHome 内嵌依赖
            stem = bundle_path.stem
            m = re.search(r"spinehome_assets_spinehome_([a-z0-9]+)_(chara|back)_", stem, re.I)
            if m:
                cid = m.group(1).upper()
                part = m.group(2).lower()
                ext = ".atlas.txt" if obj_name.endswith(".atlas") else ".json"
                base_name = obj_name[:-6] if obj_name.endswith(".atlas") else obj_name
                out_path = dest_dir / "Home" / cid / part / f"{base_name}{ext}"
            else:
                ext = ".atlas.txt" if obj_name.endswith(".atlas") else (".json" if raw.lstrip().startswith((b"{", b"[")) else ".txt")
                base_name = obj_name[:-6] if obj_name.endswith(".atlas") else obj_name
                out_path = dest_dir / "Misc" / f"{base_name}{ext}"

        write_bytes_atomic(out_path, raw)
        written.append(out_path.relative_to(dest_dir).as_posix())
    return written


def _build_chara_asset_index(
    pre_gacha_charas: List[Dict[str, Any]],
    bundle_entries: List[Dict[str, Any]],
) -> Dict[str, Any]:
    """合并角色静态表与 Addressables Catalog 中的立绘/Spine 资源映射。"""
    gravure_by_cid: Dict[str, Dict[str, Any]] = {}
    spine_by_cid: Dict[str, Dict[str, Any]] = {}

    for b in bundle_entries:
        fname = b["filename"]
        mg = re.match(r"externalcharagravure_([a-z0-9]+)_assets_all_", fname, re.I)
        if mg:
            cid = mg.group(1).upper()
            gravure_by_cid[cid] = {
                "bundle": fname,
                "size": b["bundle_size"],
                "hash": b["hash"],
            }
            continue
        ms = re.match(r"spinehome_assets_spinehome_([a-z0-9]+)_(chara|back)_", fname, re.I)
        if ms:
            cid = ms.group(1).upper()
            part = ms.group(2).lower()
            spine_by_cid.setdefault(cid, {})[part] = {
                "bundle": fname,
                "size": b["bundle_size"],
                "hash": b["hash"],
            }

    seen_cids = set()
    rows: List[Dict[str, Any]] = []
    for ch in pre_gacha_charas:
        cid = ch["chara_id"].upper()
        seen_cids.add(cid)
        rows.append(
            {
                "chara_id": cid,
                "name": ch["name"],
                "order": ch["order"],
                "rarity": ch["rarity"],
                "in_pre_gacha_fallback": True,
                "gravure": gravure_by_cid.get(cid),
                "spine_home": spine_by_cid.get(cid),
            }
        )

    extra_cids = sorted((set(gravure_by_cid) | set(spine_by_cid)) - seen_cids)
    for cid in extra_cids:
        rows.append(
            {
                "chara_id": cid,
                "name": None,
                "order": None,
                "rarity": None,
                "in_pre_gacha_fallback": False,
                "gravure": gravure_by_cid.get(cid),
                "spine_home": spine_by_cid.get(cid),
            }
        )

    return {
        "total_characters": len(rows),
        "pre_gacha_count": len(pre_gacha_charas),
        "catalog_only_characters": extra_cids,
        "characters": rows,
    }


def _probe_live_api(
    dmm_token: Optional[str] = None,
    viewer_id: Optional[str] = None,
    proxy: Optional[str] = None,
) -> Dict[str, Any]:
    """查询网关与预注册接口快照。"""
    import requests

    sess = requests.Session()
    sess.headers.update({"User-Agent": "UnityPlayer/6000.3.28f1"})
    if proxy:
        sess.proxies.update({"http": proxy, "https": proxy})

    snapshot: Dict[str, Any] = {
        "probed_at_unix": int(time.time()),
        "gate_init_url": GATE_INIT_URL,
    }
    try:
        resp = sess.get(GATE_INIT_URL, timeout=15)
        snapshot["gate_init_status"] = resp.status_code
        snapshot["gate_init_body"] = resp.json()
    except Exception as exc:
        snapshot["gate_init_error"] = str(exc)

    if dmm_token or viewer_id:
        for ep_name, path in (
            ("get_game_data", "/Gacha/getGameData"),
            ("get_status", "/Gacha/getStatus"),
        ):
            headers = {
                "Content-Type": "application/json",
                "Accept": "application/json",
            }
            if dmm_token:
                headers["Authorization"] = f"Bearer {dmm_token}"
            body = {"attr": {"seq": 1}, "params": {}}
            if viewer_id:
                body["attr"]["viewer_id"] = viewer_id
            try:
                r = sess.post(f"{PRE_GACHA_API_URL}{path}", headers=headers, json=body, timeout=20)
                try:
                    parsed = r.json()
                except Exception:
                    parsed = r.text
                snapshot[ep_name] = {"status": r.status_code, "body": parsed}
            except Exception as exc:
                snapshot[ep_name] = {"error": str(exc)}
    return snapshot


def sync_masterdata(
    platform: str = DEFAULT_PLATFORM,
    out_root: Optional[str | Path] = None,
    apk_path: Optional[str | Path] = None,
    env_file: Optional[str | Path] = None,
    consts_file: Optional[str | Path] = None,
    billing_file: Optional[str | Path] = None,
    base_url: str = SERVER_DATA_BASE,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    with_spine_bundles: bool = False,
    probe_api: bool = False,
    dmm_token: Optional[str] = None,
    viewer_id: Optional[str] = None,
) -> Dict[str, Any]:
    """完整解析、解密并导出 RelecolleX 静态配置表、预注册数据、Catalog 与 Spine TextAsset。"""
    t0 = time.monotonic()
    out_dir = master_dir(out_root)
    out_dir.mkdir(parents=True, exist_ok=True)
    resolved_apk = resolve_apk_path(apk_path)

    console.print(f"[bold cyan]正在导出 《リリコレX》 MasterData -> {out_dir}[/bold cyan]")

    # 若本地缺省配置文件或用于提取 Misc TextAssets，则读取 APK 内嵌 TextAsset
    apk_texts: Dict[str, bytes] = {}
    if resolved_apk and resolved_apk.is_file():
        try:
            apk_texts = extract_apk_text_assets(resolved_apk)
        except Exception as exc:
            console.print(f"[yellow]! 读取 APK TextAssets 失败: {exc}[/yellow]")

    exported_files: List[str] = []

    # 1. EnvData.txt 解密 -> MasterData/EnvData.json
    env_bytes, env_src = _load_source_bytes(DEFAULT_ENV_FILENAME, env_file, apk_texts, "EnvData")
    env_data: Dict[str, Any] = {}
    if env_bytes:
        env_data = decrypt_env_data(env_bytes, verify_tag=True)
        write_json_atomic(out_dir / "EnvData.json", env_data, indent=2)
        exported_files.append("EnvData.json")
        console.print(f"  [green]✓[/green] EnvData 解密导出: EnvData.json ({len(env_data)} 字段, 来源={env_src})")
    else:
        console.print("  [yellow]![/yellow] 未找到 EnvData.txt 或 APK，跳过 EnvData.json")

    # 2. BillingMode.txt -> MasterData/BillingMode.json
    billing_bytes, billing_src = _load_source_bytes(
        DEFAULT_BILLING_FILENAME, billing_file, apk_texts, "BillingMode"
    )
    if billing_bytes:
        billing_json = json.loads(billing_bytes.decode("utf-8-sig"))
        write_json_atomic(out_dir / "BillingMode.json", billing_json, indent=2)
        exported_files.append("BillingMode.json")
        console.print(f"  [green]✓[/green] BillingMode.json (来源={billing_src})")

    # 3. Consts.txt -> MasterData/Consts.json + MasterData/Consts/*.json
    consts_bytes, consts_src = _load_source_bytes(
        DEFAULT_CONSTS_FILENAME, consts_file, apk_texts, "Consts"
    )
    consts_counts: Dict[str, int] = {}
    if consts_bytes:
        consts_json = json.loads(consts_bytes.decode("utf-8-sig"))
        write_json_atomic(out_dir / "Consts.json", consts_json, indent=2)
        exported_files.append("Consts.json")
        consts_sub = out_dir / "Consts"
        consts_sub.mkdir(parents=True, exist_ok=True)
        if isinstance(consts_json, dict):
            for key, val in consts_json.items():
                rel = f"Consts/{key}.json"
                write_json_atomic(out_dir / rel, val, indent=2)
                exported_files.append(rel)
                consts_counts[key] = len(val) if hasattr(val, "__len__") else 1
        console.print(
            f"  [green]✓[/green] Consts 拆表完成 ({len(consts_counts)} 张子表, 来源={consts_src})"
        )

    # 4. 其余 APK TextAssets -> MasterData/Misc/
    misc_dir = out_dir / "Misc"
    for name in (
        "PerformanceTestRunInfo",
        "PerformanceTestRunSettings",
        "LineBreaking Following Characters",
        "LineBreaking Leading Characters",
    ):
        disk_name = "PerformanceTestRunInfo.txt" if name == "PerformanceTestRunInfo" else f"{name}.txt"
        raw, _src = _load_source_bytes(disk_name, None, apk_texts, name)
        if raw is None:
            continue
        text = raw.decode("utf-8-sig")
        if name.startswith("PerformanceTestRun"):
            write_json_atomic(misc_dir / f"{name}.json", json.loads(text), indent=2)
            exported_files.append(f"Misc/{name}.json")
        else:
            write_bytes_atomic(misc_dir / f"{name}.txt", raw)
            exported_files.append(f"Misc/{name}.txt")

    # 5. 硬编码静态表 -> MasterData/StaticTables/
    static_dir = out_dir / "StaticTables"
    write_json_atomic(static_dir / "PlayerStaticTable.json", PLAYER_STATIC_TABLE, indent=2)
    write_json_atomic(static_dir / "PetStaticTable.json", PET_STATIC_TABLE, indent=2)
    write_json_atomic(static_dir / "ItemTypeEnum.json", ITEM_TYPE_ENUM, indent=2)
    exported_files.extend(
        [
            "StaticTables/PlayerStaticTable.json",
            "StaticTables/PetStaticTable.json",
            "StaticTables/ItemTypeEnum.json",
        ]
    )
    console.print("  [green]✓[/green] 静态数值表: StaticTables/PlayerStaticTable.json, PetStaticTable.json, ItemTypeEnum.json")

    # 6. PreGacha 回退配置表 -> MasterData/PreGacha/
    pre_charas = build_pre_gacha_chara_list()
    pre_rewards = build_pre_gacha_rewards()
    pregacha_dir = out_dir / "PreGacha"
    write_json_atomic(pregacha_dir / "CharaList.json", pre_charas, indent=2)
    write_json_atomic(pregacha_dir / "Rewards.json", pre_rewards, indent=2)
    exported_files.extend(["PreGacha/CharaList.json", "PreGacha/Rewards.json"])
    console.print(f"  [green]✓[/green] 预抽卡配置表: PreGacha/CharaList.json ({len(pre_charas)} 角色), PreGacha/Rewards.json")

    # 7. CDN Catalog + 角色资源索引 + Spine TextAsset 提取
    catalog_hash = ""
    bundle_entries: List[Dict[str, Any]] = []
    spine_extracted: List[str] = []
    try:
        catalog_hash, _cat_bytes, reader, _cat_dir = fetch_catalog(
            platform=platform,
            base_url=base_url,
            out_root=out_root,
            retries=retries,
            proxy=proxy,
        )
        bundle_entries = extract_bundle_entries(reader, platform=platform, base_url=base_url)
        summary = build_catalog_summary(reader, bundle_entries, platform=platform, remote_hash=catalog_hash)
        cat_out = out_dir / "Catalog"
        write_json_atomic(cat_out / "CatalogSummary.json", summary, indent=2)
        write_json_atomic(cat_out / "CatalogBundles.json", bundle_entries, indent=2)
        exported_files.extend(["Catalog/CatalogSummary.json", "Catalog/CatalogBundles.json"])

        chara_index = _build_chara_asset_index(pre_charas, bundle_entries)
        write_json_atomic(pregacha_dir / "CharaAssetIndex.json", chara_index, indent=2)
        exported_files.append("PreGacha/CharaAssetIndex.json")
        console.print(
            f"  [green]✓[/green] Catalog 映射导出 ({platform}): "
            f"{len(bundle_entries)} Bundles / 角色索引 {chara_index['total_characters']} 名"
        )

        # 提取 Spine / TextAsset:
        # a) 本地 preregist_scenes（从对应平台 APK 提取，或回退到磁盘 / Android APK 内置文本）
        spine_dir = out_dir / "Spine"
        bundle_cache = assets_platform_dir(out_root, platform=platform) / BUNDLE_SUBDIR

        matched_platform_local = False
        if resolved_apk and resolved_apk.is_file():
            with zipfile.ZipFile(resolved_apk, "r") as zf:
                for member in zf.namelist():
                    if member.startswith(f"assets/aa/{platform}/") and member.endswith(".bundle"):
                        matched_platform_local = True
                        local_bp = bundle_cache / Path(member).name
                        if not local_bp.is_file():
                            write_bytes_atomic(local_bp, zf.read(member))
                        spine_extracted.extend(_extract_spine_textassets_from_bundle(local_bp, spine_dir))

        if not matched_platform_local:
            glow_atlas = resolve_input_file("HA_CE_Glow01.atlas")
            glow_json = resolve_input_file("HA_CE_Glow01.txt")
            if glow_atlas and glow_json:
                write_bytes_atomic(spine_dir / "Misc" / "HA_CE_Glow01.atlas.txt", glow_atlas.read_bytes())
                write_bytes_atomic(spine_dir / "Misc" / "HA_CE_Glow01.json", glow_json.read_bytes())
                spine_extracted.extend(["Misc/HA_CE_Glow01.atlas.txt", "Misc/HA_CE_Glow01.json"])
            elif resolved_apk and resolved_apk.is_file():
                with zipfile.ZipFile(resolved_apk, "r") as zf:
                    for member in zf.namelist():
                        if member.startswith("assets/aa/") and "preregist_scenes_" in member and member.endswith(".bundle"):
                            env_local = UnityPy.load(zf.read(member))
                            for obj in env_local.objects:
                                if obj.type.name != "TextAsset":
                                    continue
                                ta = obj.read()
                                obj_name = getattr(ta, "m_Name", "") or ""
                                if not obj_name:
                                    continue
                                script = getattr(ta, "m_Script", b"")
                                raw = (
                                    script.encode("utf-8", errors="surrogateescape")
                                    if isinstance(script, str)
                                    else bytes(script)
                                )
                                ext = ".atlas.txt" if obj_name.endswith(".atlas") else ".json"
                                base_name = obj_name[:-6] if obj_name.endswith(".atlas") else obj_name
                                out_rel = f"Misc/{base_name}{ext}"
                                write_bytes_atomic(spine_dir / out_rel, raw)
                                spine_extracted.append(out_rel)

        # b) 自动确保轻量 commonanimation bundle 存在（包含 7 个 GlobalNavi Spine .atlas.txt/.json）
        for b in bundle_entries:
            low = b["filename"].lower()
            is_common_anim = low.startswith("commonanimation_")
            is_spine_home = low.startswith("spinehome_")
            if not (is_common_anim or is_spine_home):
                continue
            bp = bundle_cache / b["filename"]
            if not bp.is_file() and (is_common_anim or with_spine_bundles) and b.get("url"):
                download_stream_to_file(b["url"], bp, retries=retries, proxy=proxy)
            if bp.is_file():
                spine_extracted.extend(_extract_spine_textassets_from_bundle(bp, spine_dir))

        if spine_extracted:
            console.print(f"  [green]✓[/green] Spine/TextAsset 提取: {len(spine_extracted)} 文件 -> MasterData/Spine/")
    except Exception as exc:
        console.print(f"  [yellow]![/yellow] Catalog/Spine 处理失败: {exc}")

    # 8. 网关 & 预抽卡接口探测快照
    api_snapshot = _probe_live_api(
        dmm_token=dmm_token if probe_api else None,
        viewer_id=viewer_id if probe_api else None,
        proxy=proxy,
    )
    write_json_atomic(out_dir / "ApiSnapshot.json", api_snapshot, indent=2)
    exported_files.append("ApiSnapshot.json")
    if probe_api:
        gd = api_snapshot.get("get_game_data") or {}
        if gd.get("status") == 200 and isinstance(gd.get("body"), dict):
            write_json_atomic(pregacha_dir / "LiveGameData.json", gd["body"], indent=2)
            exported_files.append("PreGacha/LiveGameData.json")

    state_payload = {
        "platform": platform,
        "catalog_hash": catalog_hash,
        "generated_at_unix": int(time.time()),
        "env_source": env_src,
        "consts_tables": consts_counts,
        "pre_gacha_chara_count": len(pre_charas),
        "spine_textassets_count": len(spine_extracted),
        "files": exported_files,
    }
    write_json_atomic(out_dir / MASTER_STATE_FILE, state_payload, indent=2)

    console.print(
        f"[bold green]✓ MasterData 导出完成[/bold green] "
        f"共 {len(exported_files)} 份文件 (+ {len(spine_extracted)} Spine/TextAsset)，"
        f"耗时={time.monotonic() - t0:.2f}s -> {out_dir}"
    )
    return state_payload


def add_masterdata_arguments(parser: argparse.ArgumentParser) -> None:
    """为 CLI 注入 masterdata 子命令参数。"""
    parser.add_argument(
        "-p",
        "--platform",
        default=DEFAULT_PLATFORM,
        choices=SUPPORTED_PLATFORMS,
        help=f"Addressables 目标平台（默认 {DEFAULT_PLATFORM}）",
    )
    parser.add_argument("--out", default=None, help="指定输出根目录（默认写入脚本同级目录 MasterData/）")
    parser.add_argument("--apk", default=None, help="指定 APK 路径（缺少本地 .txt 时自动提取）")
    parser.add_argument("--env-file", default=None, help="指定 EnvData.txt 路径")
    parser.add_argument("--consts-file", default=None, help="指定 Consts.txt 路径")
    parser.add_argument("--billing-file", default=None, help="指定 BillingMode.txt 路径")
    parser.add_argument(
        "--with-spine-bundles",
        action="store_true",
        help="若本地尚无 SpineHome Bundle，则额外从 CDN 拉取并提取全部角色 Spine 骨骼文本",
    )
    parser.add_argument(
        "--probe-api",
        action="store_true",
        help="额外探测预注册后端接口（/api/pre/v1/Gacha/*）",
    )
    parser.add_argument("--dmm-token", default=None, help="可选，与 --probe-api 联用的认证 Bearer Token")
    parser.add_argument("--viewer-id", default=None, help="可选，与 --probe-api 联用的 DMM viewerId")
    parser.add_argument("--proxy", default=None, help="可选 HTTP/HTTPS 代理")
