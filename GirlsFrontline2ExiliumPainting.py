"""《少女前线2：追放》角色立绘导出模块（参考 CatFantasy 立绘模式，基于数据表与 Addressables Catalog 按需提取）。"""

from __future__ import annotations

import hashlib
import json
import os
import re
from collections import defaultdict
from concurrent.futures import ThreadPoolExecutor, as_completed
from dataclasses import dataclass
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
    TimeRemainingColumn,
)

import GirlsFrontline2ExiliumApi as Api
import GirlsFrontline2ExiliumAssets as Assets
import GirlsFrontline2ExiliumConfig as C
import GirlsFrontline2ExiliumMasterData as MasterData

AVATAR_PREFIX = "Assets/_UI/UIRes/Atlas/Icon/Avatar/"

# 立绘变体定义：key -> (资源前缀, 输出中文备注；留空则不追加后缀)
PAINTING_KINDS: dict[str, tuple[str, str]] = {
    "whole": ("Avatar_Whole_", ""),
    # "gacha": ("Avatar_Gacha_", "抽卡"),
    # "half": ("Avatar_Half_", "半身"),
    # "bust": ("Avatar_Bust_", "胸像"),
    # "head": ("Avatar_Head_", "头像"),
}

DEFAULT_PAINTING_KINDS = ("whole",)

_ILLEGAL_FS_RE = re.compile(r'[\\/:*?"<>|\r\n\t]+')


@dataclass(frozen=True)
class PaintingTarget:
    gun_id: int
    gun_name: str
    clothes_id: int
    skin_name: str
    code: str
    kind: str
    kind_label: str
    tex_name: str
    asset_path: str
    catalog_key: str
    bundle_name: str = ""
    out_filename: str = ""


def _safe_filename_part(text: str) -> str:
    """清理文件名非法字符（对齐 CatFantasy.py 命名规范）。"""
    s = _ILLEGAL_FS_RE.sub("_", (text or "").strip())
    s = re.sub(r"\s+", " ", s).strip(" ._")
    return s


def _addressable_key(asset_path: str) -> str:
    """复现 AHLDGDCHIPA.cs 的 Addressables Key 哈希：MD5(UTF-16LE) 大写连字符十六进制。"""
    digest = hashlib.md5(asset_path.encode("utf-16le")).digest()
    return "-".join(f"{b:02X}" for b in digest)


def parse_kinds(kinds_arg: str | None) -> list[str]:
    """解析 --kinds 参数（逗号分隔，支持 all）。"""
    if not kinds_arg:
        return list(DEFAULT_PAINTING_KINDS)
    raw = [k.strip().lower() for k in kinds_arg.split(",") if k.strip()]
    if not raw:
        return list(DEFAULT_PAINTING_KINDS)
    if "all" in raw:
        return list(PAINTING_KINDS.keys())
    result: list[str] = []
    for k in raw:
        if k not in PAINTING_KINDS:
            raise ValueError(f"不支持的立绘类型: {k}，可选: {', '.join(PAINTING_KINDS.keys())}, all")
        if k not in result:
            result.append(k)
    return result


def _load_json_table(tables_dir: Path, name: str) -> list[dict[str, Any]]:
    path = tables_dir / f"{name}.json"
    if not path.is_file():
        raise FileNotFoundError(f"缺少数据表文件: {path}（请先执行 tables 或 masterdata 子命令）")
    data = json.loads(path.read_text(encoding="utf-8"))
    if not isinstance(data, list):
        raise ValueError(f"数据表格式异常（期望 list）: {path}")
    return data


def _extract_lang_id(field: Any) -> int | None:
    if isinstance(field, dict):
        val = field.get("1")
        if isinstance(val, int):
            return val
    elif isinstance(field, int):
        return field
    return None


def build_painting_targets(
    tables_dir: Path = C.TABLES_DIR,
    kinds: list[str] | None = None,
) -> list[PaintingTarget]:
    """从 GunData / ClothesData / LangPackageTableCnData 构建角色与皮肤立绘目标清单。"""
    selected_kinds = kinds or list(DEFAULT_PAINTING_KINDS)

    lang_rows = _load_json_table(tables_dir, "LangPackageTableCnData")
    lang_map: dict[int, str] = {}
    for row in lang_rows:
        lid = row.get("id")
        content = row.get("content")
        if isinstance(lid, int) and isinstance(content, str):
            lang_map[lid] = content

    gun_rows = _load_json_table(tables_dir, "GunData")
    gun_by_id: dict[int, tuple[str, str]] = {}
    gun_by_code: dict[str, tuple[int, str]] = {}
    for row in gun_rows:
        gid = row.get("1")
        if not isinstance(gid, int):
            continue
        name_id = _extract_lang_id(row.get("2"))
        gun_name = lang_map.get(name_id, "") if name_id is not None else ""
        code = row.get("5") if isinstance(row.get("5"), str) else ""
        gun_by_id[gid] = (gun_name, code)
        if code:
            gun_by_code[code] = (gid, gun_name)

    clothes_rows = _load_json_table(tables_dir, "ClothesData")
    targets: list[PaintingTarget] = []
    seen_codes: set[str] = set()

    for row in clothes_rows:
        cid = row.get("1")
        code = row.get("7")
        if not isinstance(cid, int) or not isinstance(code, str) or not code.strip():
            continue
        code = code.strip()
        seen_codes.add(code)

        gid = row.get("21") if isinstance(row.get("21"), int) else 0
        skin_id = _extract_lang_id(row.get("9"))
        skin_name = lang_map.get(skin_id, "") if skin_id is not None else ""

        gun_name = gun_by_id.get(gid, ("", ""))[0]
        if not gun_name:
            # 兜底按 code 前缀反查角色名
            for gcode, (fgid, fgname) in gun_by_code.items():
                if code.startswith(gcode) and fgname:
                    gid = gid or fgid
                    gun_name = fgname
                    break
        if not gun_name:
            gun_name = code

        for kind in selected_kinds:
            prefix, label = PAINTING_KINDS[kind]
            tex_name = f"{prefix}{code}"
            asset_path = f"{AVATAR_PREFIX}{tex_name}.png"
            targets.append(
                PaintingTarget(
                    gun_id=gid,
                    gun_name=gun_name,
                    clothes_id=cid,
                    skin_name=skin_name,
                    code=code,
                    kind=kind,
                    kind_label=label,
                    tex_name=tex_name,
                    asset_path=asset_path,
                    catalog_key=_addressable_key(asset_path),
                )
            )

    # 补充 GunData 中未被 ClothesData 覆盖的基础 code
    for gid, (gun_name, code) in gun_by_id.items():
        if not code or code in seen_codes:
            continue
        for kind in selected_kinds:
            prefix, label = PAINTING_KINDS[kind]
            tex_name = f"{prefix}{code}"
            asset_path = f"{AVATAR_PREFIX}{tex_name}.png"
            targets.append(
                PaintingTarget(
                    gun_id=gid,
                    gun_name=gun_name or code,
                    clothes_id=0,
                    skin_name="默认",
                    code=code,
                    kind=kind,
                    kind_label=label,
                    tex_name=tex_name,
                    asset_path=asset_path,
                    catalog_key=_addressable_key(asset_path),
                )
            )

    return targets


def _resolve_catalog_bundles(
    targets: list[PaintingTarget],
    catalog_bin: Path,
) -> tuple[list[PaintingTarget], list[PaintingTarget]]:
    """通过 UnityCatalogReader 将逻辑立绘路径解析为对应的 .bundle 文件名。"""
    from UnityCatalogReader import UnityCatalogReader

    reader = UnityCatalogReader(str(catalog_bin))
    resources = reader.get_resources_dict()

    matched: list[PaintingTarget] = []
    unmatched: list[PaintingTarget] = []

    for t in targets:
        entries = resources.get(t.catalog_key)
        bundle_name = ""
        if entries:
            for item in entries:
                if not isinstance(item, dict):
                    continue
                for dep in item.get("dependencies") or ():
                    pk = dep.get("primary_key", "") if isinstance(dep, dict) else ""
                    if isinstance(pk, str) and pk.lower().endswith(".bundle"):
                        bundle_name = Path(pk).name
                        break
                if bundle_name:
                    break
        if bundle_name:
            matched.append(
                PaintingTarget(
                    gun_id=t.gun_id,
                    gun_name=t.gun_name,
                    clothes_id=t.clothes_id,
                    skin_name=t.skin_name,
                    code=t.code,
                    kind=t.kind,
                    kind_label=t.kind_label,
                    tex_name=t.tex_name,
                    asset_path=t.asset_path,
                    catalog_key=t.catalog_key,
                    bundle_name=bundle_name,
                )
            )
        else:
            unmatched.append(t)

    return matched, unmatched


def _assign_output_filenames(targets: list[PaintingTarget]) -> list[PaintingTarget]:
    """按 CatFantasy 风格分配去重后的 PNG 文件名：游戏名_角色名_皮肤名_变体.png。"""
    used: set[str] = set()
    assigned: list[PaintingTarget] = []
    game_part = _safe_filename_part(C.GAME_TITLE)

    for t in targets:
        gun_part = _safe_filename_part(t.gun_name) or _safe_filename_part(t.code)
        skin_part = _safe_filename_part(t.skin_name)
        parts = [game_part, gun_part]
        if skin_part and skin_part != gun_part:
            parts.append(skin_part)
        if t.kind_label:
            parts.append(t.kind_label)

        stem = "_".join(p for p in parts if p)
        candidate = f"{stem}.png"
        idx = 2
        while candidate.lower() in used:
            candidate = f"{stem}_{idx}.png"
            idx += 1
        used.add(candidate.lower())

        assigned.append(
            PaintingTarget(
                gun_id=t.gun_id,
                gun_name=t.gun_name,
                clothes_id=t.clothes_id,
                skin_name=t.skin_name,
                code=t.code,
                kind=t.kind,
                kind_label=t.kind_label,
                tex_name=t.tex_name,
                asset_path=t.asset_path,
                catalog_key=t.catalog_key,
                bundle_name=t.bundle_name,
                out_filename=candidate,
            )
        )

    return assigned


def _extract_bundle_paintings(
    bundle_path: Path,
    bundle_targets: list[PaintingTarget],
    out_dir: Path,
    force: bool,
) -> tuple[int, int, int, list[str]]:
    """打开单个解密后的 .bundle，提取其中所有命中的立绘 Texture2D 并保存为 PNG。"""
    import UnityPy

    ok = 0
    skip = 0
    fail = 0
    errors: list[str] = []

    pending: list[PaintingTarget] = []
    for t in bundle_targets:
        out_path = out_dir / t.out_filename
        if not force and out_path.is_file() and out_path.stat().st_size > 0:
            skip += 1
        else:
            pending.append(t)

    if not pending:
        return ok, skip, fail, errors

    if not bundle_path.is_file():
        for t in pending:
            fail += 1
            errors.append(f"{t.out_filename}: 缺少 bundle 文件 {bundle_path.name}")
        return ok, skip, fail, errors

    try:
        env = UnityPy.load(str(bundle_path))
    except Exception as exc:  # noqa: BLE001
        for t in pending:
            fail += 1
            errors.append(f"{t.out_filename}: 加载 {bundle_path.name} 失败: {exc}")
        return ok, skip, fail, errors

    # 收集该 bundle 内所有 Texture2D（按小写名称索引）
    tex_by_name: dict[str, Any] = {}
    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        try:
            data = obj.read()
        except Exception:  # noqa: BLE001
            continue
        tname = getattr(data, "m_Name", "") or ""
        if tname:
            tex_by_name[tname.lower()] = data

    for t in pending:
        tex = tex_by_name.get(t.tex_name.lower())
        if tex is None:
            fail += 1
            errors.append(f"{t.out_filename}: 在 {bundle_path.name} 中未找到 Texture2D '{t.tex_name}'")
            continue
        try:
            img = tex.image
            out_path = out_dir / t.out_filename
            tmp_path = out_dir / f".{t.out_filename}.tmp"
            img.save(tmp_path, format="PNG")
            tmp_path.replace(out_path)
            ok += 1
        except Exception as exc:  # noqa: BLE001
            fail += 1
            errors.append(f"{t.out_filename}: 导出 PNG 失败: {exc}")

    return ok, skip, fail, errors


def export_paintings(
    info: Api.ClientResInfo,
    entries: list[Api.VersionEntry],
    tables_dir: Path = C.TABLES_DIR,
    assets_dir: Path = C.ASSETS_DIR,
    out_dir: Path = C.PAINTING_DIR,
    kinds: list[str] | None = None,
    no_download: bool = False,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """
    立绘模式总入口：
    1. 读取 GunData / ClothesData / LangPackageTableCnData 获取角色名、皮肤名与立绘代码；
    2. 确保最新 Addressables catalog_main_*.bin 已下载，解析每个立绘对应的 .bundle；
    3. 按需下载并解密缺失的立绘 .bundle（无需全量下载整个游戏资产）；
    4. 使用 UnityPy 并发提取 Texture2D 为 PNG 到 Painting/，并生成 PaintingIndex.json。
    """
    con = console or Console()
    selected_kinds = kinds or list(DEFAULT_PAINTING_KINDS)

    # 若数据表尚未导出，自动先导出数据表
    required_tables = ("GunData.json", "ClothesData.json", "LangPackageTableCnData.json")
    if any(not (tables_dir / name).is_file() for name in required_tables):
        con.print("[cyan]检测到本地缺少角色/皮肤数据表，正在自动导出数据表...[/cyan]")
        MasterData.export_tables(info=info, out_dir=tables_dir, force=False, jobs=jobs, console=con)

    targets = build_painting_targets(tables_dir=tables_dir, kinds=selected_kinds)
    con.print(
        f"[cyan]数据表解析完成:[/cyan] 共构建 {len(targets)} 个立绘目标（类型: {', '.join(selected_kinds)}）"
    )

    # 确保最新 Catalog 已下载
    cat_entry = next((e for e in entries if e.is_catalog), None)
    if cat_entry is None:
        raise RuntimeError("资产清单中未找到 catalog_main_*.bin，无法映射立绘 Bundle")

    cat_bin = assets_dir / "Catalog" / Path(cat_entry.rel_path).name
    if force or not cat_bin.is_file() or (cat_entry.size > 0 and cat_bin.stat().st_size != cat_entry.size):
        con.print(f"[cyan]正在下载 Addressables Catalog: {cat_entry.rel_path}...[/cyan]")
        Api.download_file(
            cat_entry.build_urls(info),
            cat_bin,
            expected_size=cat_entry.size,
            expected_md5=cat_entry.md5,
            force=force,
            retries=retries,
        )

    con.print(f"[cyan]正在使用 UnityCatalogReader 匹配立绘 Bundle ({cat_bin.name})...[/cyan]")
    matched, unmatched = _resolve_catalog_bundles(targets, cat_bin)
    matched = _assign_output_filenames(matched)

    if limit > 0:
        matched = matched[:limit]

    # 统计 AB 分布情况（单皮肤是否同 AB / 跨皮肤是否分 AB）
    bundles_by_skin: dict[str, set[str]] = defaultdict(set)
    targets_by_bundle: dict[str, list[PaintingTarget]] = defaultdict(list)
    for t in matched:
        bundles_by_skin[t.code].add(t.bundle_name)
        targets_by_bundle[t.bundle_name].append(t)

    multi_ab_skins = sum(1 for bs in bundles_by_skin.values() if len(bs) > 1)
    con.print(
        f"[green]✓ Catalog 匹配完成:[/green] 命中 {len(matched)} 项 / 未命中 {len(unmatched)} 项，"
        f"分布在 [bold]{len(targets_by_bundle)}[/bold] 个独立 .bundle 中"
        f"（单皮肤跨多 AB 数: {multi_ab_skins}）"
    )

    stats = {"ok": 0, "skip": 0, "fail": 0, "unmatched": len(unmatched)}
    if not matched:
        return stats

    # 按需下载并解密缺失的立绘 .bundle（若当前平台清单不含底包内置 Bundle，自动回退 Android 清单补齐）
    entry_by_name = {Path(e.rel_path).name: e for e in entries if e.is_bundle}
    bundles_dir = assets_dir / "Bundles"
    missing_entries: list[Api.VersionEntry] = []
    unlisted_bundles: list[str] = []
    for bname in sorted(targets_by_bundle.keys()):
        bpath = bundles_dir / bname
        ve = entry_by_name.get(bname)
        if ve is None:
            if force or not bpath.is_file() or bpath.stat().st_size == 0:
                unlisted_bundles.append(bname)
            continue
        if force or not bpath.is_file() or (ve.size > 0 and bpath.stat().st_size != ve.size):
            missing_entries.append(ve)

    if missing_entries:
        if no_download:
            con.print(
                f"[yellow]有 {len(missing_entries)} 个立绘 Bundle 本地缺失（已指定 --no-download，将跳过这些立绘）[/yellow]"
            )
        else:
            dl_mb = sum(e.size for e in missing_entries) / (1024 * 1024)
            con.print(
                f"[cyan]按需下载并解密 {len(missing_entries)} 个立绘 Bundle（共 {dl_mb:.1f} MB）...[/cyan]"
            )
            Assets.sync_assets(
                info=info,
                entries=missing_entries,
                assets_dir=assets_dir,
                only_bundles=True,
                decrypt_bundles=True,
                force=force,
                jobs=jobs,
                retries=retries,
                console=con,
            )

    if unlisted_bundles:
        if no_download:
            con.print(
                f"[yellow]有 {len(unlisted_bundles)} 个底包内置立绘 Bundle 不在 {info.platform_label} 清单且本地缺失（已指定 --no-download）[/yellow]"
            )
        elif info.platform_key != "android":
            con.print(
                f"[cyan]检测到 {len(unlisted_bundles)} 个立绘 Bundle 不在 {info.platform_label} 热更清单中，"
                f"正在回退 Android 清单按需补齐...[/cyan]"
            )
            try:
                fb_info = Api.fetch_client_res(platform_key="android")
                fb_entries, _ = Api.fetch_version_manifest(fb_info)
                fb_by_name = {Path(e.rel_path).name: e for e in fb_entries if e.is_bundle}
                fb_missing = [fb_by_name[b] for b in unlisted_bundles if b in fb_by_name]
                if fb_missing:
                    fb_mb = sum(e.size for e in fb_missing) / (1024 * 1024)
                    con.print(
                        f"[cyan]从 Android 端补齐下载并解密 {len(fb_missing)}/{len(unlisted_bundles)} 个立绘 Bundle"
                        f"（共 {fb_mb:.1f} MB）...[/cyan]"
                    )
                    Assets.sync_assets(
                        info=fb_info,
                        entries=fb_missing,
                        assets_dir=assets_dir,
                        only_bundles=True,
                        decrypt_bundles=True,
                        force=force,
                        jobs=jobs,
                        retries=retries,
                        console=con,
                    )
            except Exception as exc:  # noqa: BLE001
                con.print(f"[yellow]回退 Android 清单补齐失败（已忽略）: {escape(str(exc))}[/yellow]")

    # 并发提取 Texture2D 为 PNG
    out_dir.mkdir(parents=True, exist_ok=True)
    extract_workers = max(1, min(jobs, os.cpu_count() or 8))

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=con,
    )
    with progress:
        task = progress.add_task(f"导出立绘 PNG ({extract_workers} 线程)", total=len(targets_by_bundle))
        with ThreadPoolExecutor(max_workers=extract_workers, thread_name_prefix="paint") as pool:
            futs = {
                pool.submit(_extract_bundle_paintings, bundles_dir / bname, btargets, out_dir, force): bname
                for bname, btargets in targets_by_bundle.items()
            }
            for fut in as_completed(futs):
                ok, skip, fail, errors = fut.result()
                stats["ok"] += ok
                stats["skip"] += skip
                stats["fail"] += fail
                for err in errors:
                    con.print(f"[red]立绘导出失败:[/red] {escape(err)}")
                progress.advance(task)

    # 写入立绘索引表，方便外部程序查询
    C.CONFIG_DIR.mkdir(parents=True, exist_ok=True)
    index_path = C.CONFIG_DIR / "PaintingIndex.json"
    index_payload = [
        {
            "gun_id": t.gun_id,
            "gun_name": t.gun_name,
            "clothes_id": t.clothes_id,
            "skin_name": t.skin_name,
            "code": t.code,
            "kind": t.kind,
            "kind_label": t.kind_label,
            "tex_name": t.tex_name,
            "asset_path": t.asset_path,
            "bundle": t.bundle_name,
            "output_file": t.out_filename,
        }
        for t in matched
    ]
    index_path.write_text(json.dumps(index_payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    return stats
