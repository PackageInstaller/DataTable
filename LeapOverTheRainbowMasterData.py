"""《飞跃虹镜》MasterData 导出模块：181 张二进制 GameData 表、多语言 CSV、Lua 脚本、剧情消息与行为树。"""

from __future__ import annotations

import csv
import io
import json
import os
import re
import shutil
import struct
import subprocess
import tempfile
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any

from rich.console import Console
from rich.markup import escape
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
)

import LeapOverTheRainbowApi as Api
import LeapOverTheRainbowAssets as Assets
import LeapOverTheRainbowConfig as C

LUA_MAGIC = b"\x1bLua"

# 经 libil2cpp.so Decode(MemoryStream) 实测验证的 20 张含定长/交错数组字段表的精确读取顺序
ARRAY_FIELD_OVERRIDES: dict[str, list[str]] = {
    "GameData_Buff": [
        "ID", "name", "desc", "icon", "buffAlias", "font", "_rankshow",
        "life", "maxLife", "maxCount", "levelSource", "buffTransfer", "buffEffectTarget",
        "tickType", "overlyingType", "effectAlias",
        "_effectName", "_bindPoint", "_effectName", "_bindPoint", "_effectName", "_bindPoint",
        "matMod", "matMod2", "type", "show", "qteType", "instant", "cycle",
        "intParam", "intParam", "intParam", "intParam",
        "floatParam", "floatParam", "floatParam", "floatParam",
        "_stringParam", "_stringParam", "_stringParam", "_stringParam",
    ],
    "GameData_BuffGroup": (
        ["ID", "buffDesc", "buffGroupAlias", "levelSource"] + ["buffID", "buffTime"] * 10
    ),
    "GameData_Bullet": [
        "ID", "target", "type", "result", "supressArmorLevel", "supressInvincibleLevel",
        "hitStrikeTrigger", "auxInvokeCounter", "damageType",
        "atkType", "_atkParam", "atkFactor", "atkType", "_atkParam", "atkFactor",
        "elementEndureType", "elementEndureValue", "toughnessFactor",
        "buffID", "buffTime", "buffID", "buffTime", "buffID", "buffTime", "buffID", "buffTime",
        "buffGroupId", "buffGroupTime",
        "attackRpInc", "attackStaminiaInc", "attackSlpInc", "attackCombatRankInc",
        "hitRpInc", "hitQpInc", "hitSlpInc", "hitHpInc",
        "summonAttribTransRatio", "shieldBreakRatio", "mechId", "rageBalls", "checksum",
    ],
    "GameData_CatalogHistory": ["ID", "_tag", "time", "_des", "texture", "cond"] + ["_context"] * 5,
    "GameData_CatalogMap": ["ID", "_name", "nameEn", "texture"] + ["_context"] * 10,
    "GameData_CatalogNouns": ["ID", "_name", "texture", "chara"] + ["_context"] * 8,
    "GameData_Character": (
        [
            "ID", "skillGroupId", "_name", "_nameSub", "alias", "desc", "DevelopNotes",
            "hate", "icon", "model", "type", "story", "noShowHp", "fakeValue", "bossHpBar",
            "attributeId", "level", "weight", "weakTime", "elementEndure",
            "toughnessEndure", "toughnessArmorLevel", "toughnessRecover", "toughnessWeakTime",
            "toughnessAtk", "toughnessDef", "supplyBallTrigger",
            "AILoopCD", "AIattackCD", "AISupportDodgeCD", "behavior", "attackType", "element_type",
            "hp", "stamina", "rp", "startRp", "attack", "defence", "critical", "criticalEffect",
            "shieldPoint", "shieldPointAddAfterBreak", "shieldBreak",
            "damageResist", "physicResist", "fireResist", "thunderResist", "iceResist", "windResist",
            "buffFireDamageBonus", "buffThunderDamageBonus", "buffWindDamageBonus",
            "switchCD", "elementMaster", "elementReactionBonus", "defenceIgnore",
            "hpBonus", "attackBonus", "defenceBonus", "damageBonus",
            "normalSkillDamageBonus", "holdSkillDamageBonus", "teamSkillDamageBonus",
            "ougiSkillDamageBonus", "switchSkillDamageBonus",
            "physicDamageBonus", "fireDamageBonus", "thunderDamageBonus", "iceDamageBonus", "windDamageBonus",
            "fireIgnore", "thunderIgnore", "iceIgnore", "windIgnore",
            "burningResist", "shockingResist", "freezingResist", "blowingResist", "fixingResist",
            "recoverBonus", "healBonus", "staminaBonus", "rpBonus", "slpBonus", "slpBase", "slpMax",
            "speedRatio", "collisionRange", "hitRange", "searchRange", "searchAngle", "searchTime", "QTERange",
        ]
        + ["hitAction"] * 9
        + ["markPriorRange", "markPriorAngle", "markRange", "markAngle", "replaceAttributeId"]
    ),
    "GameData_CharacterPlayer": (
        ["ID", "startAwaken", "buddyStar", "weapon", "sortValue", "gender", "equip"]
        + ["_suits"] * 6
        + ["opposed"]
    ),
    "GameData_CharacterSMS": (
        ["ID", "type", "from", "cond", "activityId", "order", "_title", "show", "drama", "finishReward"]
        + ["_gift"] * 5
    ),
    "GameData_DungeonEnemy": ["ID", "icon", "type", "_name"] + ["_desc"] * 3,
    "GameData_EquipSuitGroup": [
        "ID", "_name", "type", "_desc", "icon",
        "_trait", "_trait", "_skillId", "_skillId", "_bulletMechId", "_bulletMechId",
        "synthetic_item", "show_item",
    ],
    "GameData_EquipSuitMain": ["ID", "entryId", "attrType", "level"] + ["rare"] * 5,
    "GameData_ExploreDialog": (
        ["ID", "group", "self", "_name", "portrait", "effect", "_content", "next"] + ["_select"] * 3
    ),
    "GameData_Reaction": ["ID"] + ["reaction"] * 16,
    "GameData_RogueEffect": ["ID", "Type", "IntParam", "IntParam", "_StringParam"],
    "GameData_Skill": (
        [
            "ID", "_name", "desc", "_descEffect", "descEffect2", "icon", "showType", "alias",
            "type", "pressType", "resultType", "unlock", "auxUnlockParam",
        ]
        + ["action"] * 10
        + [
            "coolDownType", "cd", "launchRp", "rp", "slp", "maxUsageCount",
            "ConsumeItemId", "ConsumeItemNum", "ConsumeItemId", "ConsumeItemNum", "ConsumeItemId", "ConsumeItemNum",
            "aloneConsumeItemId", "aloneConsumeItemNum", "tutorialId", "videoName", "factorTotal",
        ]
    ),
    "GameData_SkillAction": (
        [
            "ID", "name", "icon", "auxID", "actionName", "targetScheme", "turnScheme",
            "turnSmooth", "turnSmoothLerp", "turnBindpointName", "turnBindpointSmooth",
            "turnBindpointAngleLimit", "targetPriorRange", "targetPriorRangeAngle",
            "targetRange", "attackAngle", "shiftSpeed", "priority",
        ]
        + ["_opHint"] * 3
    ),
    "GameData_SkillAux": (
        [
            "ID", "desc", "triggerConditionInstant", "triggerConditionStatus", "effect_target",
            "odd", "levelSource", "actionFlag", "buffID", "buffTime", "buffGroupID", "buffGroupTime",
        ]
        + ["_effectName", "_effectAlias", "_effectBindPoint"] * 3
        + [
            "bulletName", "bulletAlias", "bulletLifeTime", "bulletType", "bulletBindPoint",
            "bulletFollowPos", "bulletFollowRot", "bulletID", "bulletSpeed", "bulletSkillId",
            "auxControlBehavior",
        ]
    ),
    "GameData_Tutorial": ["ID", "name", "updateCheck", "_startCondition", "_startCondition", "autoNextId", "priority"],
    "GameData_World": [
        "ID", "name", "desc", "icon", "playerSync", "city", "cityName",
        "iconPosition", "iconDotPosition", "iconNamePosition", "type", "charLightAngle",
        "_mainScene", "_mainScene", "_gameScene", "_gameScene",
        "playerMarker", "loadingTex", "bgm", "bgmVol", "quitType", "scenePic",
    ],
}


def _make_progress(con: Console) -> Progress:
    return Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        console=con,
    )


def _read_textasset_bytes(obj: Any) -> bytes:
    script = obj.m_Script
    if isinstance(script, str):
        return script.encode("utf-8", "surrogateescape")
    return bytes(script)


def _ensure_data_bundle(
    rel_path: str,
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path,
    apk_path: Path | None,
    force: bool,
    retries: int,
    con: Console,
) -> Path:
    """获取最新 Data/*.bundle（优先 Assets/ -> APK 哈希匹配解包 -> CDN 热更下载）。"""
    target = assets_dir / rel_path
    ve = next((e for e in entries if e.path == rel_path), None)

    if not force and target.is_file() and (ve is None or ve.length <= 0 or target.stat().st_size == ve.length):
        return target

    if ve is not None:
        apk_index = Assets.ApkIndex(apk_path)
        if apk_index.can_supply(ve):
            raw = apk_index.read_entry_bytes(ve)
            if raw is not None:
                target.parent.mkdir(parents=True, exist_ok=True)
                target.write_bytes(raw)
                return target
        con.print(f"[cyan]正在下载最新热更数据包: {rel_path} ({ve.length / 1024:.1f} KB)...[/cyan]")
        return Api.download_file(
            ve.build_url(info),
            target,
            expected_size=ve.length,
            force=True,
            retries=retries,
        )

    if target.is_file():
        return target
    raise FileNotFoundError(f"未在清单或本地找到数据包: {rel_path}")


def load_gamedata_schemas(il2cpp_cs_path: Path = C.IL2CPP_CS_PATH) -> dict[str, tuple[str, list[tuple[str, str, bool]]]]:
    """从 cs/il2cpp.cs 解析所有 GameData_* : DataBase 的二进制字段序列化顺序。"""
    if not il2cpp_cs_path.is_file():
        raise FileNotFoundError(f"缺少 il2cpp.cs 结构定义文件: {il2cpp_cs_path}")

    text = il2cpp_cs_path.read_text(encoding="utf-8", errors="replace")
    pat = re.compile(r"public class (GameData_\w+) : DataBase[^\n]*\n\t\{(.*?)\n\t\}", re.S)
    field_re = re.compile(r"\s*public\s+(?:readonly\s+)?([\w\[\]]+)\s+(\w+);\s*//")

    schemas: dict[str, tuple[str, list[tuple[str, str, bool]]]] = {}
    for m in pat.finditer(text):
        cls = m.group(1)
        body = m.group(2)
        fm = re.search(r"// Fields\n(.*?)(?:\n\t\t// |\Z)", body, re.S)
        fmap: dict[str, str] = {}
        flist: list[tuple[str, str]] = []
        if fm:
            for line in fm.group(1).splitlines():
                f = field_re.match(line)
                if f:
                    fmap[f.group(2)] = f.group(1)
                    flist.append((f.group(1), f.group(2)))
        if cls in ARRAY_FIELD_OVERRIDES:
            seq = [
                (fmap[fn].rstrip("[]"), fn, fmap[fn].endswith("[]"))
                for fn in ARRAY_FIELD_OVERRIDES[cls]
                if fn in fmap
            ]
        else:
            seq = [(ft, fn, False) for ft, fn in flist]
        schemas[cls.lower()] = (cls, seq)

    return schemas


def decode_gamedata_bytes(
    raw: bytes,
    seq: list[tuple[str, str, bool]],
) -> list[dict[str, Any]]:
    """按 GameData::Decode(MemoryStream) 规则解码单张二进制表。"""
    pos = 0
    total = len(raw)
    rows: list[dict[str, Any]] = []

    while pos < total:
        row: dict[str, Any] = {}
        for ft, fn, is_arr in seq:
            if ft == "int":
                if pos + 4 > total:
                    raise ValueError(f"读取 int 字段 {fn} 越界 ({pos}/{total})")
                val: Any = struct.unpack_from("<i", raw, pos)[0]
                pos += 4
            elif ft == "float":
                if pos + 4 > total:
                    raise ValueError(f"读取 float 字段 {fn} 越界 ({pos}/{total})")
                val = round(struct.unpack_from("<f", raw, pos)[0], 6)
                pos += 4
            elif ft == "byte":
                if pos + 1 > total:
                    raise ValueError(f"读取 byte 字段 {fn} 越界 ({pos}/{total})")
                val = raw[pos]
                pos += 1
            elif ft == "string":
                if pos + 2 > total:
                    raise ValueError(f"读取 string 长度 {fn} 越界 ({pos}/{total})")
                slen = struct.unpack_from("<h", raw, pos)[0]
                pos += 2
                if slen < 0 or pos + slen * 2 > total:
                    raise ValueError(f"string 字段 {fn} 长度异常: {slen} ({pos}/{total})")
                val = raw[pos : pos + slen * 2].decode("utf-16le", errors="replace")
                pos += slen * 2
            else:
                raise ValueError(f"不支持的字段类型 {ft} ({fn})")

            if is_arr:
                row.setdefault(fn, []).append(val)
            else:
                row[fn] = val
        rows.append(row)

    return rows


def export_tables(
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path = C.ASSETS_DIR,
    apk_path: Path | None = C.DEFAULT_APK_PATH,
    out_dir: Path = C.TABLES_DIR,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """将 Data/bytes@.bundle 中的 181 张二进制 GameData_*.bytes 转换为 indent=2 JSON。"""
    import UnityPy

    con = console or Console()
    schemas = load_gamedata_schemas()
    bundle_path = _ensure_data_bundle(
        "Data/bytes@.bundle", info, entries, assets_dir, apk_path, force, retries, con
    )

    env = UnityPy.load(str(bundle_path))
    items = sorted(env.container.items())
    if limit > 0:
        items = items[:limit]

    out_dir.mkdir(parents=True, exist_ok=True)
    stats = {"ok": 0, "skip": 0, "fail": 0}
    work: list[tuple[str, list[tuple[str, str, bool]], bytes, Path]] = []

    for container, ptr in items:
        stem = Path(container).stem.lower()
        if stem not in schemas:
            stats["fail"] += 1
            con.print(f"[red]缺少表结构定义:[/red] {container}")
            continue
        cls_name, seq = schemas[stem]
        target = out_dir / f"{cls_name}.json"
        if not force and target.is_file() and target.stat().st_size > 0:
            stats["skip"] += 1
            continue
        raw = _read_textasset_bytes(ptr.read())
        work.append((cls_name, seq, raw, target))

    def _convert_one(it: tuple[str, list[tuple[str, str, bool]], bytes, Path]) -> tuple[bool, str]:
        cls_name, seq, raw, target = it
        try:
            rows = decode_gamedata_bytes(raw, seq)
            target.write_text(json.dumps(rows, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            return True, cls_name
        except Exception as exc:  # noqa: BLE001
            return False, f"{cls_name}: {exc}"

    if work:
        workers = max(1, min(jobs, os.cpu_count() or 8))
        with _make_progress(con) as progress:
            task = progress.add_task(f"解码 GameData 数据表 ({workers} 线程)", total=len(work))
            with ThreadPoolExecutor(max_workers=workers) as pool:
                futs = [pool.submit(_convert_one, w) for w in work]
                for fut in as_completed(futs):
                    ok, msg = fut.result()
                    if ok:
                        stats["ok"] += 1
                    else:
                        stats["fail"] += 1
                        con.print(f"[red]表解码失败:[/red] {escape(msg)}")
                    progress.advance(task)

    return stats


def _csv_text_to_json(csv_text: str) -> Any:
    """将 UTF-8 CSV（自动剥离重复 BOM）转为结构化 JSON。"""
    cleaned = csv_text.lstrip("\ufeff")
    reader = csv.reader(io.StringIO(cleaned))
    rows = list(reader)
    if not rows:
        return {}
    header = [h.lstrip("\ufeff").strip() for h in rows[0]]
    # 剔除尾部空列名
    while header and not header[-1]:
        header.pop()

    # 若首列为 key，转成 {key: {lang: val}} 字典更便于查阅；否则转为对象列表
    if header and header[0].lower() == "key":
        result: dict[str, dict[str, str]] = {}
        for r in rows[1:]:
            if not r or not r[0].strip():
                continue
            k = r[0].strip()
            entry: dict[str, str] = {}
            for idx in range(1, len(header)):
                col = header[idx] or f"col_{idx}"
                entry[col] = r[idx] if idx < len(r) else ""
            result[k] = entry
        return result

    records: list[dict[str, str]] = []
    for r in rows[1:]:
        if not any(cell.strip() for cell in r):
            continue
        rec = {
            (header[idx] or f"col_{idx}"): (r[idx] if idx < len(r) else "")
            for idx in range(len(header))
        }
        records.append(rec)
    return records


def export_strings(
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path = C.ASSETS_DIR,
    apk_path: Path | None = C.DEFAULT_APK_PATH,
    out_dir: Path = C.STRINGS_DIR,
    force: bool = False,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """提取 Data/string@.bundle 与 Data/wwise@.bundle 中的 CSV 并转换为 indent=2 JSON。"""
    import UnityPy

    con = console or Console()
    out_dir.mkdir(parents=True, exist_ok=True)
    stats = {"ok": 0, "skip": 0, "fail": 0}

    for rel_path in ("Data/string@.bundle", "Data/wwise@.bundle"):
        bpath = _ensure_data_bundle(rel_path, info, entries, assets_dir, apk_path, force, retries, con)
        env = UnityPy.load(str(bpath))
        for container, ptr in sorted(env.container.items()):
            stem = Path(container).stem
            target = out_dir / f"{stem}.json"
            if not force and target.is_file() and target.stat().st_size > 0:
                stats["skip"] += 1
                continue
            try:
                raw = _read_textasset_bytes(ptr.read())
                text = raw.decode("utf-8", errors="replace")
                payload = _csv_text_to_json(text)
                target.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
                stats["ok"] += 1
            except Exception as exc:  # noqa: BLE001
                stats["fail"] += 1
                con.print(f"[red]多语言 CSV 转换失败:[/red] {container}: {escape(str(exc))}")

    return stats


def _decompile_luac_bytes(luac_bytes: bytes) -> str:
    unluac_bin = shutil.which("unluac")
    if not unluac_bin:
        raise RuntimeError("检测到已编译的 Lua 字节码，但 PATH 中未找到 unluac 命令")
    with tempfile.NamedTemporaryFile(suffix=".luac", delete=False) as tf:
        tf.write(luac_bytes)
        tmp_path = tf.name
    try:
        proc = subprocess.run([unluac_bin, tmp_path], capture_output=True, text=True, timeout=60)
        if proc.returncode != 0 or not proc.stdout.strip():
            raise RuntimeError(f"unluac rc={proc.returncode} {proc.stderr.strip()[:200]}")
        return proc.stdout
    finally:
        try:
            os.unlink(tmp_path)
        except OSError:
            pass


def export_lua_scripts(
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path = C.ASSETS_DIR,
    apk_path: Path | None = C.DEFAULT_APK_PATH,
    out_dir: Path = C.LUA_DIR,
    force: bool = False,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """提取 Data/combat@.bundle 与 Data/trigger@.bundle 中的 Lua 脚本（若遇字节码自动调用 unluac）。"""
    import UnityPy

    con = console or Console()
    out_dir.mkdir(parents=True, exist_ok=True)
    stats = {"ok": 0, "skip": 0, "fail": 0}

    for rel_path in ("Data/combat@.bundle", "Data/trigger@.bundle"):
        bpath = _ensure_data_bundle(rel_path, info, entries, assets_dir, apk_path, force, retries, con)
        env = UnityPy.load(str(bpath))
        for container, ptr in sorted(env.container.items()):
            norm = container.replace("\\", "/")
            if "resources/" in norm.lower():
                rel = norm.split("resources/", 1)[1]
            else:
                rel = Path(norm).name
            if rel.lower().endswith(".lua.txt"):
                rel = rel[:-4]
            elif not rel.lower().endswith(".lua"):
                rel = rel + ".lua"

            target = out_dir / rel
            if not force and target.is_file() and target.stat().st_size > 0:
                stats["skip"] += 1
                continue

            try:
                raw = _read_textasset_bytes(ptr.read())
                target.parent.mkdir(parents=True, exist_ok=True)
                if raw.startswith(LUA_MAGIC):
                    src = _decompile_luac_bytes(raw)
                    target.write_text(src, encoding="utf-8")
                else:
                    target.write_bytes(raw)
                stats["ok"] += 1
            except Exception as exc:  # noqa: BLE001
                stats["fail"] += 1
                con.print(f"[red]Lua 导出失败:[/red] {container}: {escape(str(exc))}")

    return stats


def export_extra_masterdata(
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path = C.ASSETS_DIR,
    apk_path: Path | None = C.DEFAULT_APK_PATH,
    message_dir: Path = C.MESSAGE_DIR,
    behaviac_dir: Path = C.BEHAVIAC_DIR,
    dhao_dir: Path = C.DHAO_DIR,
    force: bool = False,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """提取角色剧情对话（message@.bundle）、行为树（behaviac@.bundle）与热更程序集（Dhao/*）。"""
    import UnityPy

    con = console or Console()
    stats = {"message": 0, "behaviac": 0, "dhao": 0}

    # 1. message@.bundle
    msg_bundle = _ensure_data_bundle("Data/message@.bundle", info, entries, assets_dir, apk_path, force, retries, con)
    env = UnityPy.load(str(msg_bundle))
    for container, ptr in sorted(env.container.items()):
        rel = container.split("message/", 1)[1] if "message/" in container else Path(container).name
        target = message_dir / rel
        if force or not target.is_file():
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(_read_textasset_bytes(ptr.read()))
        stats["message"] += 1

    # 2. behaviac@.bundle
    bt_bundle = _ensure_data_bundle("Data/behaviac@.bundle", info, entries, assets_dir, apk_path, force, retries, con)
    env = UnityPy.load(str(bt_bundle))
    for container, ptr in sorted(env.container.items()):
        rel = container.split("behaviac/", 1)[1] if "behaviac/" in container else Path(container).name
        target = behaviac_dir / rel
        if force or not target.is_file():
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(_read_textasset_bytes(ptr.read()))
        stats["behaviac"] += 1

    # 3. Dhao/* 热更程序集
    dhao_entries = [e for e in entries if e.section == "dhao"]
    dhao_dir.mkdir(parents=True, exist_ok=True)
    for e in dhao_entries:
        target = dhao_dir / Path(e.path).name
        if force or not target.is_file() or (e.length > 0 and target.stat().st_size != e.length):
            Api.download_file(
                e.build_url(info),
                target,
                expected_size=e.length,
                force=force,
                retries=retries,
            )
        stats["dhao"] += 1

    return stats
