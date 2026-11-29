from __future__ import annotations

import json
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any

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

import ShinoviNexusApi as Api
import ShinoviNexusAssets as Assets
import ShinoviNexusCatalog as Catalog
import ShinoviNexusConfig as C
import ShinoviNexusCrypto as Crypto


def _ensure_bundle_bytes(
    bundle_name: str,
    entry_map: dict[str, Api.DownloadEntry],
    cdn_base: str,
    assets_android_dir: Path = C.ASSETS_ANDROID_DIR,
    apk_path: Path | None = None,
) -> bytes | None:
    """优先从本地 Assets/<Platform>/Bundles/（兼容旧版根目录）读取 bundle，其次从 CDN 下载，最后回退至 APK。"""
    bundles_path = assets_android_dir / "Bundles" / bundle_name
    legacy_path = assets_android_dir / bundle_name
    entry = entry_map.get(bundle_name)
    for local_path in (bundles_path, legacy_path):
        if local_path.exists():
            if entry is None or entry.size <= 0 or local_path.stat().st_size == entry.size:
                return local_path.read_bytes()
    if entry is not None:
        url = entry.build_url(cdn_base)
        raw = Api.download_bytes(url, expected_size=entry.size, expected_sha1=entry.hash)
        bundles_path.parent.mkdir(parents=True, exist_ok=True)
        bundles_path.write_bytes(raw)
        return raw
    if apk_path and apk_path.exists():
        apk_member = f"assets/aa/Android/{bundle_name}"
        with Assets._open_base_apk_zip(apk_path) as bz:
            if apk_member in bz.namelist():
                raw = bz.read(apk_member)
                return raw
    return None


def export_master_tables(
    entries: list[Api.DownloadEntry],
    cdn_base: str,
    out_dir: Path = C.MASTER_TABLES_DIR,
    jobs: int = C.DEFAULT_JOBS,
    force: bool = False,
    limit: int = 0,
    console: Console | None = None,
) -> dict[str, Any]:
    """下载、AES-128-CBC+HMAC-SHA256 解密并转换全部 MasterData `.pak` 为 indent=2 JSON。"""
    con = console or Console()
    master_entries = sorted([e for e in entries if e.is_master], key=lambda x: x.name)
    if limit > 0:
        master_entries = master_entries[:limit]

    out_dir.mkdir(parents=True, exist_ok=True)
    cache_master_dir = C.CACHE_DIR / "MasterPak"
    cache_master_dir.mkdir(parents=True, exist_ok=True)

    stats: dict[str, Any] = {
        "total": len(master_entries),
        "written": 0,
        "skipped": 0,
        "failed": 0,
        "rows": 0,
        "failures": [],
    }

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(compact=True),
        console=con,
    ) as progress:
        task_id = progress.add_task("导出 MasterData 数据表", total=len(master_entries))

        def _worker(entry: Api.DownloadEntry) -> tuple[str, int, str]:
            stem = entry.name[:-4] if entry.name.endswith(".pak") else entry.name
            json_path = out_dir / f"{stem}.json"
            pak_cache = cache_master_dir / entry.name

            try:
                # 若缓存的 .pak 哈希一致且 JSON 已存在且非 force，跳过
                if (
                    not force
                    and json_path.exists()
                    and pak_cache.exists()
                    and (entry.size <= 0 or pak_cache.stat().st_size == entry.size)
                    and (not entry.hash or Crypto.sha1_file(pak_cache).lower() == entry.hash.lower())
                ):
                    return ("skipped", 0, "")

                if (
                    not force
                    and pak_cache.exists()
                    and (entry.size <= 0 or pak_cache.stat().st_size == entry.size)
                    and (not entry.hash or Crypto.sha1_file(pak_cache).lower() == entry.hash.lower())
                ):
                    raw = pak_cache.read_bytes()
                else:
                    url = entry.build_url(cdn_base)
                    raw = Api.download_bytes(
                        url, expected_size=entry.size, expected_sha1=entry.hash
                    )
                    pak_cache.write_bytes(raw)

                obj = Crypto.unpack_pak_msgpack(raw, verify_hmac=True)
                clean = Crypto.sanitize_json_obj(obj)
                C.write_json(json_path, clean)
                row_count = len(clean) if isinstance(clean, (dict, list)) else 1
                return ("written", row_count, "")
            except Exception as exc:  # noqa: BLE001
                return ("failed", 0, f"{entry.name}: {exc}")

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futures = [pool.submit(_worker, e) for e in master_entries]
            for fut in as_completed(futures):
                status, row_count, err = fut.result()
                if status == "written":
                    stats["written"] += 1
                    stats["rows"] += row_count
                elif status == "skipped":
                    stats["skipped"] += 1
                else:
                    stats["failed"] += 1
                    stats["failures"].append(err)
                progress.advance(task_id, 1)

    return stats


def _extract_story_from_bundle(story_id: str, bundle_bytes: bytes) -> dict[str, Any]:
    """从单个 ADV TimelineAsset Bundle 中提取剧情对白与选项分支。"""
    env = UnityPy.load(bundle_bytes)
    cue_sheet_name = ""
    text_asset_name = ""
    dialogues: list[dict[str, Any]] = []
    choices: list[dict[str, Any]] = []

    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue
        try:
            tree = obj.read_typetree()
        except Exception:  # noqa: BLE001
            continue

        # 1. Text_ADV_* 对白主体表
        if "_text" in tree and isinstance(tree.get("_text"), list):
            text_asset_name = str(tree.get("m_Name", ""))
            cue_sheet_name = str(tree.get("_cueSheetName", ""))
            for row in tree["_text"]:
                if isinstance(row, dict):
                    dialogues.append(row)

        # 2. ADVChoiceMarker 选项分支
        elif "_message1" in tree and "Label1" in tree:
            choices.append(
                {
                    "index": tree.get("_index"),
                    "time": tree.get("m_Time"),
                    "choiceNumber": tree.get("_choiceNumber"),
                    "label1": tree.get("Label1", ""),
                    "message1": tree.get("_message1", ""),
                    "label2": tree.get("Label2", ""),
                    "message2": tree.get("_message2", ""),
                }
            )

    choices.sort(key=lambda c: (c.get("time") or 0.0, c.get("index") or 0))
    return {
        "story_id": story_id,
        "text_asset_name": text_asset_name,
        "cue_sheet_name": cue_sheet_name,
        "dialogue_count": len(dialogues),
        "choice_count": len(choices),
        "dialogues": dialogues,
        "choices": choices,
    }


def export_adv_stories(
    parsed_catalog: Catalog.ParsedCatalog,
    entries: list[Api.DownloadEntry],
    cdn_base: str,
    out_dir: Path = C.MASTER_STORIES_DIR,
    assets_android_dir: Path = C.ASSETS_ANDROID_DIR,
    apk_path: Path | None = None,
    jobs: int = C.DEFAULT_JOBS,
    force: bool = False,
    limit: int = 0,
    console: Console | None = None,
) -> dict[str, Any]:
    """提取全部 ADV_* 剧情对话脚本为 indent=2 JSON 到 MasterData/Stories/。"""
    con = console or Console()
    story_items = sorted(parsed_catalog.adv_story_bundles.items())
    if limit > 0:
        story_items = story_items[:limit]

    out_dir.mkdir(parents=True, exist_ok=True)
    entry_map = {e.name: e for e in entries if not e.is_master}

    stats: dict[str, Any] = {
        "total": len(story_items),
        "written": 0,
        "skipped": 0,
        "failed": 0,
        "lines": 0,
        "failures": [],
    }

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(compact=True),
        console=con,
    ) as progress:
        task_id = progress.add_task("导出 ADV 剧情对话", total=len(story_items))

        def _worker(story_id: str, bundle_name: str) -> tuple[str, int, str]:
            json_path = out_dir / f"{story_id}.json"
            if not force and json_path.exists():
                return ("skipped", 0, "")
            try:
                bundle_bytes = _ensure_bundle_bytes(
                    bundle_name, entry_map, cdn_base, assets_android_dir, apk_path=apk_path
                )
                if bundle_bytes is None:
                    return ("failed", 0, f"{story_id}: 未找到资源包 {bundle_name}")
                story_data = _extract_story_from_bundle(story_id, bundle_bytes)
                story_data["bundle"] = bundle_name
                C.write_json(json_path, story_data)
                return ("written", story_data["dialogue_count"], "")
            except Exception as exc:  # noqa: BLE001
                return ("failed", 0, f"{story_id} ({bundle_name}): {exc}")

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futures = [pool.submit(_worker, sid, bname) for sid, bname in story_items]
            for fut in as_completed(futures):
                status, lines, err = fut.result()
                if status == "written":
                    stats["written"] += 1
                    stats["lines"] += lines
                elif status == "skipped":
                    stats["skipped"] += 1
                else:
                    stats["failed"] += 1
                    stats["failures"].append(err)
                progress.advance(task_id, 1)

    return stats


def export_localization_sheets(
    parsed_catalog: Catalog.ParsedCatalog,
    entries: list[Api.DownloadEntry],
    cdn_base: str,
    out_dir: Path = C.MASTER_LOCALIZATION_DIR,
    assets_android_dir: Path = C.ASSETS_ANDROID_DIR,
    apk_path: Path | None = None,
    jobs: int = C.DEFAULT_JOBS,
    force: bool = False,
    console: Console | None = None,
) -> dict[str, Any]:
    """提取全部 UI/文本本地化表（MessagePack LZ4BlockArray 与 SheetList）到 MasterData/Localization/。"""
    con = console or Console()
    out_dir.mkdir(parents=True, exist_ok=True)
    entry_map = {e.name: e for e in entries if not e.is_master}

    # 按 bundle 去重，仅处理 CDN 索引中存在的远端本地化表（跳过客户端本体内置包）
    bundle_to_sheets: dict[str, list[str]] = {}
    for sheet_name, bundle_name in parsed_catalog.text_sheet_bundles.items():
        if sheet_name.startswith("GachaDirectionMovie_"):
            continue
        if bundle_name not in entry_map:
            continue
        bundle_to_sheets.setdefault(bundle_name, []).append(sheet_name)

    bundle_items = sorted(bundle_to_sheets.items())
    stats: dict[str, Any] = {
        "bundles": len(bundle_items),
        "written": 0,
        "skipped": 0,
        "failed": 0,
        "failures": [],
    }

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(compact=True),
        console=con,
    ) as progress:
        task_id = progress.add_task("导出本地化文本表", total=len(bundle_items))

        def _worker(bundle_name: str, expected_sheets: list[str]) -> tuple[int, int, list[str]]:
            written = 0
            skipped = 0
            errs: list[str] = []
            if not force and all((out_dir / f"{s}.json").exists() for s in expected_sheets):
                return (0, len(expected_sheets), [])
            try:
                bundle_bytes = _ensure_bundle_bytes(
                    bundle_name, entry_map, cdn_base, assets_android_dir, apk_path=apk_path
                )
                if bundle_bytes is None:
                    return (0, 0, [f"{bundle_name}: 缺失资源包"])
                env = UnityPy.load(bundle_bytes)
                for obj in env.objects:
                    if obj.type.name != "TextAsset":
                        continue
                    data = obj.read()
                    name = str(data.m_Name or "").strip()
                    if not name or name.startswith("LineBreaking "):
                        continue
                    json_path = out_dir / f"{name}.json"
                    if not force and json_path.exists():
                        skipped += 1
                        continue
                    raw = (
                        data.m_Script.encode("utf-8", "surrogateescape")
                        if isinstance(data.m_Script, str)
                        else bytes(data.m_Script)
                    )
                    # 优先尝试 JSON，其次尝试 MessagePack (含 LZ4BlockArray)
                    parsed_obj: Any = None
                    try:
                        parsed_obj = json.loads(raw.decode("utf-8-sig"))
                    except Exception:  # noqa: BLE001
                        try:
                            parsed_obj = Crypto.sanitize_json_obj(Crypto.decode_msgpack_bytes(raw))
                        except Exception:  # noqa: BLE001
                            parsed_obj = {"raw_text": raw.decode("utf-8", errors="replace")}
                    C.write_json(json_path, parsed_obj)
                    written += 1
            except Exception as exc:  # noqa: BLE001
                errs.append(f"{bundle_name}: {exc}")
            return (written, skipped, errs)

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futures = [pool.submit(_worker, bname, sheets) for bname, sheets in bundle_items]
            for fut in as_completed(futures):
                w, s, errs = fut.result()
                stats["written"] += w
                stats["skipped"] += s
                stats["failed"] += len(errs)
                stats["failures"].extend(errs)
                progress.advance(task_id, 1)

    return stats


_UNITY_BOILERPLATE_KEYS = {
    "m_GameObject",
    "m_Enabled",
    "m_Script",
    "m_EditorHideFlags",
    "m_EditorClassIdentifier",
}


def _clean_typetree(tree: dict[str, Any]) -> dict[str, Any]:
    """剔除 Unity MonoBehaviour 内部样板字段，保留有效数据字段。"""
    return {k: v for k, v in tree.items() if k not in _UNITY_BOILERPLATE_KEYS}


def export_extra_game_data(
    parsed_catalog: Catalog.ParsedCatalog,
    entries: list[Api.DownloadEntry],
    cdn_base: str,
    assets_android_dir: Path = C.ASSETS_ANDROID_DIR,
    apk_path: Path | None = None,
    jobs: int = C.DEFAULT_JOBS,
    force: bool = False,
    console: Console | None = None,
) -> dict[str, Any]:
    """提取 AssetBundle 内的逻辑数据表到 MasterData/：
    - BattleAI/        (Neon.BattleAIData)
    - Interaction/     (Neon.Reaction.Data.ScriptableObjects.InteractionTableSO)
    - ScriptableTables/(Neon.CharaCardDataTable / Neon.UI.ItemDetailTableAsset)
    - MapLayout/       (BG_BPLD_* 战斗地图点位布局 TextAsset)
    """
    con = console or Console()
    entry_map = {e.name: e for e in entries if not e.is_master}

    for d in (
        C.MASTER_BATTLE_AI_DIR,
        C.MASTER_INTERACTION_DIR,
        C.MASTER_SCRIPTABLE_DIR,
        C.MASTER_MAP_LAYOUT_DIR,
    ):
        d.mkdir(parents=True, exist_ok=True)

    # 聚合每个 bundle 需要提取哪些类别，避免重复读取同一 bundle
    bundle_tasks: dict[str, dict[str, set[str]]] = {}
    category_maps = [
        ("battle_ai", parsed_catalog.battle_ai_bundles),
        ("interaction", parsed_catalog.interaction_bundles),
        ("scriptable", parsed_catalog.scriptable_table_bundles),
        ("map_layout", parsed_catalog.map_layout_bundles),
    ]
    for cat_key, mapping in category_maps:
        for asset_name, bname in mapping.items():
            if bname not in entry_map:
                continue
            bundle_tasks.setdefault(bname, {}).setdefault(cat_key, set()).add(asset_name)

    items = sorted(bundle_tasks.items())
    stats: dict[str, Any] = {
        "bundles": len(items),
        "battle_ai": 0,
        "interaction": 0,
        "scriptable": 0,
        "map_layout": 0,
        "skipped": 0,
        "failed": 0,
        "failures": [],
    }
    if not items:
        return stats

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(compact=True),
        console=con,
    ) as progress:
        task_id = progress.add_task("导出扩展逻辑数据表", total=len(items))

        def _worker(
            bundle_name: str, cats: dict[str, set[str]]
        ) -> tuple[dict[str, int], int, list[str]]:
            counts = {"battle_ai": 0, "interaction": 0, "scriptable": 0, "map_layout": 0}
            skipped = 0
            errs: list[str] = []

            # 若非 force 且预期输出文件都已存在，直接跳过
            out_dir_map = {
                "battle_ai": C.MASTER_BATTLE_AI_DIR,
                "interaction": C.MASTER_INTERACTION_DIR,
                "scriptable": C.MASTER_SCRIPTABLE_DIR,
                "map_layout": C.MASTER_MAP_LAYOUT_DIR,
            }
            if not force:
                all_exist = True
                total_expected = 0
                for ckey, names in cats.items():
                    total_expected += len(names)
                    for nm in names:
                        if not (out_dir_map[ckey] / f"{nm}.json").exists():
                            all_exist = False
                            break
                    if not all_exist:
                        break
                if all_exist and total_expected > 0:
                    return (counts, total_expected, [])

            try:
                bundle_bytes = _ensure_bundle_bytes(
                    bundle_name, entry_map, cdn_base, assets_android_dir, apk_path=apk_path
                )
                if bundle_bytes is None:
                    return (counts, 0, [f"{bundle_name}: 缺失资源包"])

                env = UnityPy.load(bundle_bytes)
                for obj in env.objects:
                    if obj.type.name == "TextAsset" and "map_layout" in cats:
                        data = obj.read()
                        name = str(data.m_Name or "").strip()
                        if not name.startswith("BG_BPLD_"):
                            continue
                        json_path = C.MASTER_MAP_LAYOUT_DIR / f"{name}.json"
                        if not force and json_path.exists():
                            skipped += 1
                            continue
                        raw = (
                            data.m_Script.encode("utf-8", "surrogateescape")
                            if isinstance(data.m_Script, str)
                            else bytes(data.m_Script)
                        )
                        try:
                            parsed_obj = Crypto.sanitize_json_obj(Crypto.decode_msgpack_bytes(raw))
                        except Exception:  # noqa: BLE001
                            parsed_obj = {"raw_text": raw.decode("utf-8", errors="replace")}
                        C.write_json(json_path, parsed_obj)
                        counts["map_layout"] += 1

                    elif obj.type.name == "MonoBehaviour":
                        try:
                            tree = obj.read_typetree()
                        except Exception:  # noqa: BLE001
                            continue
                        name = str(tree.get("m_Name", "")).strip()
                        if not name:
                            continue

                        target_cat: str | None = None
                        if "battle_ai" in cats and "battleAIDataItems" in tree:
                            target_cat = "battle_ai"
                        elif (
                            "interaction" in cats
                            and "characterSheetName" in tree
                            and "rows" in tree
                        ):
                            target_cat = "interaction"
                        elif "scriptable" in cats and (
                            "rarityDatas" in tree or "dataList" in tree
                        ):
                            target_cat = "scriptable"

                        if target_cat is None:
                            continue
                        json_path = out_dir_map[target_cat] / f"{name}.json"
                        if not force and json_path.exists():
                            skipped += 1
                            continue
                        C.write_json(json_path, Crypto.sanitize_json_obj(_clean_typetree(tree)))
                        counts[target_cat] += 1
            except Exception as exc:  # noqa: BLE001
                errs.append(f"{bundle_name}: {exc}")

            return (counts, skipped, errs)

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futures = [pool.submit(_worker, bname, cats) for bname, cats in items]
            for fut in as_completed(futures):
                counts, s, errs = fut.result()
                for k, v in counts.items():
                    stats[k] += v
                stats["skipped"] += s
                stats["failed"] += len(errs)
                stats["failures"].extend(errs)
                progress.advance(task_id, 1)

    return stats


def export_important_configs(
    bootstrap: Api.ServerBootstrapInfo | None,
    entries: list[Api.DownloadEntry],
    parsed_catalog: Catalog.ParsedCatalog | None,
    apk_path: Path | None,
    platform: str = C.DEFAULT_PLATFORM,
    out_dir: Path = C.MASTER_CONFIG_DIR,
) -> dict[str, str]:
    """将服务端配置、加密/CriWare 密钥元信息、索引清单、Catalog 摘要与 APK settings 写入 MasterData/Config/。"""
    out_dir.mkdir(parents=True, exist_ok=True)
    written: dict[str, str] = {}
    plat_info = C.get_platform_info(platform)

    server_cfg: dict[str, Any] = {
        "game_title": C.GAME_TITLE,
        "package": C.GAME_PACKAGE,
        "app_id": C.APP_ID,
        "platform": plat_info["key"],
        "platform_dir": plat_info["platform_dir"],
        "server_api_base": C.SERVER_API_BASE,
        "default_cdn_base": C.DEFAULT_CDN_BASE,
        "criware_decrypter": {
            "key_dec": C.CRIWARE_DECRYPTER_KEY_STR,
            "key_hex": C.CRIWARE_DECRYPTER_KEY_HEX,
            "enable_atom_decryption": True,
            "enable_mana_decryption": True,
        },
        "pak_cipher": {
            "algorithm": "AES-128-CBC + PKCS7 + trailing 32-byte HMAC-SHA256(plaintext)",
            "aes_key": C.PAK_AES_KEY.decode("ascii"),
            "aes_iv": C.PAK_AES_IV.decode("ascii"),
            "hmac_key": C.PAK_HMAC_KEY.decode("ascii"),
        },
    }
    if bootstrap is not None:
        server_cfg["live_bootstrap"] = {
            "app_version": bootstrap.app_version,
            "resource_version": bootstrap.resource_version,
            "api_domain": bootstrap.api_domain,
            "cdn_base": bootstrap.cdn_base,
            "webview_domain": bootstrap.webview_domain,
            "contact_url": bootstrap.contact_url,
            "microservice_endpoint": bootstrap.microservice_endpoint,
            "server_time": bootstrap.server_time,
            "raw_connection": bootstrap.raw_connection,
            "raw_version": bootstrap.raw_version,
        }
    p_server = out_dir / "server_config.json"
    C.write_json(p_server, server_cfg)
    written["server_config"] = str(p_server)

    if entries:
        master_list = [
            {"name": e.name, "path": e.path, "size": e.size, "hash": e.hash}
            for e in entries
            if e.is_master
        ]
        res_list = [
            {"name": e.name, "path": e.path, "size": e.size, "hash": e.hash}
            for e in entries
            if not e.is_master
        ]
        p_idx = out_dir / "index_manifest.json"
        C.write_json(
            p_idx,
            {
                "resource_version": bootstrap.resource_version if bootstrap else "",
                "total_entries": len(entries),
                "master_count": len(master_list),
                "resource_count": len(res_list),
                "resource_total_bytes": sum(e["size"] for e in res_list),
                "master_total_bytes": sum(e["size"] for e in master_list),
                "master": master_list,
                "resources": res_list,
            },
        )
        written["index_manifest"] = str(p_idx)

    if parsed_catalog is not None:
        p_cat = out_dir / "catalog_summary.json"
        C.write_json(p_cat, parsed_catalog.to_summary_dict())
        written["catalog_summary"] = str(p_cat)

    if apk_path and apk_path.exists():
        apk_settings = Assets.read_apk_settings_json(apk_path)
        if apk_settings is not None:
            p_set = out_dir / "apk_settings.json"
            C.write_json(p_set, apk_settings)
            written["apk_settings"] = str(p_set)

    return written
