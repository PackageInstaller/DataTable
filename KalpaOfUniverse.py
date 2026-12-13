#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》（Kalpa of Universe）多模块命令行主入口。

模块划分：
  KalpaCommon.py     - 公共常量、UnityCN 密钥初始化与通用文件/JSON 工具
  KalpaDecrypt.py    - UnityFS 完整性检测与 UnityCN 原地解密
  KalpaCdph.py       - CodePhil (CDPH) 热更程序集解密、PE 重建与 ilspycmd 反编译
  KalpaDownload.py   - 资产清单拉取、AssetBundle 同步与 HotUpdate 自动解密下载
  KalpaSchema.py     - 热更 *Reflection.cs 原生 Protobuf 描述符加载与缓存
  KalpaMasterData.py - ConfigData 反序列化与 MasterData/Tables JSON 导出
  KalpaPainting.py   - HeroPainting 分件拼接与数据表名称还原
"""
from __future__ import annotations

import argparse
import re
from pathlib import Path
from typing import Any, Dict, List

from KalpaCdph import decrypt_and_decompile_hotupdate_dll
from KalpaCommon import (
    DEFAULT_JOBS,
    DEFAULT_RETRIES,
    DLL_DIR,
    HOTFIX_CSHARP_SUBDIR,
    HOTFIX_DLL_SUBDIR,
    PLATFORM_NAME,
    ROOT_DIR,
    TABLES_SUBDIR,
    TARGET_BUNDLE_NAME,
    assets_platform_dir,
    console,
    hotupdate_platform_dir,
    mode_root,
)
from KalpaDecrypt import decrypt_asset_dir
from KalpaDownload import (
    asset_entry_hash,
    download_asset_bundles,
    download_hotupdate_files,
    ensure_hotupdate_dll,
    fetch_bundle_entries,
)
from KalpaMasterData import (
    datatable_is_exported,
    ensure_datatable,
    export_datatable,
    sync_master_state,
)
from KalpaPainting import (
    _hero_painting_assets,
    _painting_prefab_roots,
    ensure_painting_assets,
    export_hero_paintings,
    load_painting_entries,
    load_painting_name_map,
    plan_painting_jobs,
)


def cmd_painting(args) -> int:
    """立绘模式：自动补齐依赖（数据表 + 立绘包）后拼接到 <out>/Painting/。

    - 没有数据表就下数据表，没有立绘资产就下立绘资产，远端有更新则更新；
    - 不需要额外的输出参数，立绘固定写到 <out>/Painting/（默认脚本旁）。
    """
    try:
        root = mode_root(args.out)
        painting_dir = root / "Painting"
        assets_dir = assets_platform_dir(args.out)

        # 清单只拉一次，数据表/立绘资产共用
        manifest = None
        try:
            manifest = fetch_bundle_entries(
                str(root), int(getattr(args, "retries", DEFAULT_RETRIES) or DEFAULT_RETRIES)
            )
        except Exception as e:  # noqa: BLE001
            console.print(f"[yellow]⚠ 获取资源清单失败，改用本地已有文件: {e}[/yellow]")
        for label, ensure in (
            ("数据表", ensure_datatable),
            ("立绘资产", ensure_painting_assets),
        ):
            try:
                ensure(args.out, args, manifest)
            except Exception as e:  # noqa: BLE001
                console.print(
                    f"[yellow]⚠ {label}检查/下载失败，改用本地已有文件: {e}[/yellow]"
                )

        if not assets_dir.is_dir():
            console.print(f"[red]缺资产目录[/red] {assets_dir}")
            return 1
        if (
            not (assets_dir / TARGET_BUNDLE_NAME).is_file()
            and not (root / "MasterData" / TABLES_SUBDIR / "ConfigDataCharacterShowInfo.json").is_file()
            and not (root / "MasterData" / "ConfigDataCharacterShowInfo.json").is_file()
        ):
            console.print(
                "[red]缺数据表（configdata_abs.b / MasterData/Tables），无法确定立绘命名[/red]"
            )
            return 1

        ok, skip, fail = export_hero_paintings(
            assets_dir,
            painting_dir,
            master_dir=root / "MasterData",
            force=bool(getattr(args, "force", False)),
            include_all=bool(getattr(args, "all", False)),
            limit=int(getattr(args, "limit", 0) or 0),
        )
        console.print(
            f"[green]立绘完成[/green] 写出={ok} 跳过={skip} 失败={fail} → {painting_dir}"
        )
        return 1 if fail else 0
    except Exception as e:
        console.print(f"[bold red]❌ 立绘导出失败: {e}[/]")
        return 1


def cmd_master(args) -> int:
    """数据表模式：
    1. 检查/更新 HotUpdate/Default/StandaloneWindows64/Assembly-CSharp.dll.bytes，解密重建为标准 .NET DLL，
       并使用 ilspycmd -r <dll_dir> 反编译到 MasterData/Assembly-CSharp/；
    2. 检查/下载 configdata_abs.b 并导出全部 JSON 配置表到 MasterData/Tables/。
    """
    try:
        root = mode_root(args.out)
        master_root = root / "MasterData"
        master_root.mkdir(parents=True, exist_ok=True)
        assets_dir = assets_platform_dir(args.out)

        # 1. 热更 Assembly-CSharp.dll.bytes 解密重建 + ilspycmd 反编译
        try:
            hot_dll_bytes = ensure_hotupdate_dll(args.out, args)
            dll_ref_arg = getattr(args, "dll_ref_dir", None)
            dll_ref_dir = Path(dll_ref_arg) if dll_ref_arg else Path(DLL_DIR)
            decrypt_and_decompile_hotupdate_dll(
                hot_dll_bytes,
                master_root,
                dll_ref_dir=dll_ref_dir,
                force=bool(args.force),
                decompile=not bool(getattr(args, "no_decompile", False)),
            )
        except Exception as e:  # noqa: BLE001
            console.print(f"[yellow]⚠ 热更 Assembly-CSharp.dll.bytes 处理失败: {e}[/yellow]")

        # 2. 数据表 configdata_abs.b 检查更新并导出到 MasterData/Tables/
        dest, report = ensure_datatable(args.out, args)
        entry = report["manifest"].get(TARGET_BUNDLE_NAME) or {}
        remote_hash = asset_entry_hash(entry)
        console.print(
            f"[cyan]数据表[/cyan] {TARGET_BUNDLE_NAME} "
            f"version={entry.get('version')} size={entry.get('size')}"
        )
        if not args.force and datatable_is_exported(master_root, remote_hash):
            console.print(
                f"[bold green]✔ 数据表已是最新，跳过导出[/bold green] ({master_root / TABLES_SUBDIR})"
            )
            return 0

        export_datatable(
            assets_dir,
            master_root,
            refresh_schema=bool(args.force),
        )
        sync_master_state(assets_dir, master_root, entry)
        return 0
    except Exception as e:
        console.print(f"[bold red]❌ 执行过程中发生严重错误: {e}[/]")
        return 1


def cmd_assets(args) -> int:
    """全资产模式（合并原 assets / hotupdate / update / decrypt）：
    1. 检查并下载/更新全部 AssetBundle，独立解密进程池边下边解（含自动清理本地遗留未解密包）；
    2. 检查并下载/更新 HotUpdate 热更文件，自动解密 gameentryres.b 与 gameentryscene.b。
    """
    decrypt_flag = not args.no_decrypt
    dec_workers = int(getattr(args, "decrypt_workers", 0) or 0)
    rc = 0
    try:
        report = download_asset_bundles(
            out_root=args.out,
            jobs=args.jobs,
            force=args.force,
            retries=args.retries,
            decrypt=decrypt_flag,
            verify=bool(getattr(args, "verify", False)),
            label="资产",
            decrypt_workers=dec_workers,
        )
        if report["failed"]:
            rc = 1
    except Exception as e:
        console.print(f"[bold red]❌ AssetBundle 同步失败: {e}[/]")
        return 1

    try:
        _total, _skipped, hot_fail = download_hotupdate_files(
            out_root=args.out,
            jobs=args.jobs,
            force=args.force,
            retries=args.retries,
            verify=bool(getattr(args, "verify", False)),
            decrypt=decrypt_flag,
            decrypt_workers=dec_workers,
        )
        if hot_fail:
            rc = 1
    except Exception as e:
        console.print(f"[bold red]❌ 热更文件同步失败: {e}[/]")
        return 1

    return rc


def cmd_status(args) -> int:
    root = mode_root(args.out)
    for label, p in (
        (f"Assets/{PLATFORM_NAME}", assets_platform_dir(args.out)),
        (f"HotUpdate/Default/{PLATFORM_NAME}", hotupdate_platform_dir(args.out)),
        ("MasterData/Tables", root / "MasterData" / TABLES_SUBDIR),
        ("MasterData/HotFix", root / "MasterData" / HOTFIX_DLL_SUBDIR),
        ("MasterData/Assembly-CSharp", root / "MasterData" / HOTFIX_CSHARP_SUBDIR),
        ("Painting", root / "Painting"),
    ):
        if not p.exists():
            console.print(f"{label}: (无)")
            continue
        if p.is_dir():
            n = sum(1 for f in p.rglob("*") if f.is_file())
            console.print(f"{label}: {n} 个文件")
        else:
            console.print(f"{label}: {p.stat().st_size} 字节")
    return 0


def cmd_find(args) -> int:
    """排障用：查某个立绘（内部名 / 角色名 / 皮肤名）到底会不会导出、叫什么。

    例：python3 tdj.py find Hero2510
    """
    keyword = str(getattr(args, "keyword", "") or "").strip()
    if not keyword:
        console.print("[red]用法: tdj.py find <Hero2510|角色名|皮肤名>[/red]")
        return 1
    low = keyword.lower()
    root = mode_root(args.out)
    assets_dir = assets_platform_dir(args.out)
    painting_dir = root / "Painting"

    entries = load_painting_entries(assets_dir, root / "MasterData")
    if not entries:
        console.print("[yellow]没有可用的数据表，无法确定立绘命名[/yellow]")
        return 1
    seen: set = set()
    matches: List[Dict[str, str]] = []
    for e in entries:
        if e["stem"] in seen:
            continue
        hay = " ".join(
            str(e.get(k) or "") for k in ("stem", "char", "skin", "owner", "show_id")
        ).lower()
        if low in hay:
            seen.add(e["stem"])
            matches.append(e)

    jobs: Dict[str, Dict[str, Any]] = {}
    pid_of: Dict[str, int] = {}
    sprite_names: Dict[str, List[str]] = {}
    assets = _hero_painting_assets(assets_dir) if assets_dir.is_dir() else None
    if assets is not None:
        _env, sf, _cab2bundle, sprite_index, _missing = assets
        pid_of = {name: pid for pid, name in _painting_prefab_roots(sf)}
        for obj in sprite_index.values():
            try:
                nm = str(obj.read().m_Name)
            except Exception:
                continue
            m = re.match(r"^(.*?)(?:_img)(?:_\d+)?$", nm, re.I)
            sprite_names.setdefault((m.group(1) if m else nm), []).append(nm)
        for job in plan_painting_jobs(
            load_painting_name_map(assets_dir, root / "MasterData"), pid_of, sprite_index
        ):
            jobs[job["stem"]] = job

    if not matches:
        console.print(f"[yellow]数据表里没有匹配 “{keyword}” 的立绘条目[/yellow]")
        for stem, names in sprite_names.items():
            if low in stem.lower() or any(low in n.lower() for n in names):
                console.print(
                    f"  贴图包里存在 {stem}: {', '.join(sorted(names))}"
                    "（没有被 HeroPainting 配置引用，不会导出）"
                )
        return 1

    for e in matches:
        stem = e["stem"]
        job = jobs.get(stem)
        console.print(
            f"[bold cyan]{stem}[/bold cyan] 角色={e.get('char') or '(未命名)'} "
            f"皮肤={e.get('skin') or '(未命名)'} "
            f"owner={e.get('owner') or '-'} show={e.get('show_id') or '-'}"
        )
        names = sorted(sprite_names.get(stem) or [])
        console.print(f"  prefab: {'有' if stem in pid_of else '没有（配置里有条目但包里缺 prefab）'}")
        if names:
            console.print(f"  贴图分件: {', '.join(names)}")
        if job is None:
            console.print(
                "  [yellow]不会导出：缺少 prefab 且贴图不是单张整图（无法确定布局）[/yellow]"
            )
            continue
        dest = painting_dir / job["file"]
        mark = "[green]已存在[/green]" if dest.is_file() else "[yellow]尚未导出[/yellow]"
        console.print(f"  输出: {dest} [{mark}]")
    return 0


def add_common_args(p: argparse.ArgumentParser) -> None:
    p.add_argument("--out", default=ROOT_DIR, help="输出根目录")
    p.add_argument("--jobs", type=int, default=DEFAULT_JOBS, help="并发下载线程数")
    p.add_argument(
        "--decrypt-workers",
        type=int,
        default=0,
        help="独立解密进程池并发数（默认 0 自动按 CPU 核心数取 1~8，不阻塞下载线程）",
    )
    p.add_argument("--retries", type=int, default=DEFAULT_RETRIES, help="单文件重试次数")
    p.add_argument("--force", action="store_true", help="强制重新下载（忽略本地状态）")
    p.add_argument(
        "--verify",
        action="store_true",
        help="下载后/跳过前额外校验文件完整性（热更文件按 MD5，资源包按 UnityFS 结构）",
    )
    p.add_argument("--no-decrypt", action="store_true", help="下载后不执行 UnityCN 原地解密")


def main() -> int:
    parser = argparse.ArgumentParser(
        description=(
            "天地劫下载更新工具\n"
            "  assets     全资产模式：AssetBundle + HotUpdate 同步，独立进程池边下边解\n"
            "  masterdata 数据表模式：导出配置表至 MasterData/Tables/ 并解密反编译热更 DLL\n"
            "  painting   立绘模式：自动检查更新依赖，拼回立绘到 Painting/"
        ),
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )
    sub = parser.add_subparsers(dest="command")

    p_assets = sub.add_parser(
        "assets",
        help="全资产模式：同步全部 AssetBundle 与 HotUpdate 文件，并自动边下边解（含 gameentryres.b / gameentryscene.b）",
    )
    add_common_args(p_assets)

    p_master = sub.add_parser(
        "masterdata",
        help="数据表模式：导出配置表至 MasterData/Tables/，并解密反编译 Assembly-CSharp.dll.bytes 至 MasterData/Assembly-CSharp/",
    )
    add_common_args(p_master)
    p_master.add_argument(
        "--dll-ref-dir",
        default=DLL_DIR,
        help="ilspycmd -r 依赖 DLL 目录（默认 dll/）",
    )
    p_master.add_argument(
        "--no-decompile",
        action="store_true",
        help="仅解密重建 Assembly-CSharp.dll，不调用 ilspycmd 反编译",
    )

    p_status = sub.add_parser("status", help="查看本地 Assets/HotUpdate/MasterData 状态")
    add_common_args(p_status)

    p_paint = sub.add_parser(
        "painting",
        help=(
            "立绘模式：自动补齐数据表/立绘资产后，按 HeroPainting prefab 拼回分件，"
            "输出到 Painting/（文件名=天地劫_角色）"
        ),
    )
    add_common_args(p_paint)
    p_paint.add_argument(
        "--all", action="store_true", help="导出 prefab 包内全部立绘（含配置未引用的旧资源）"
    )
    p_paint.add_argument("--limit", type=int, default=0, help="只导出前 N 个")

    p_find = sub.add_parser(
        "find", help="排障：查某个立绘（内部名/角色名/皮肤名）会不会导出、叫什么"
    )
    add_common_args(p_find)
    p_find.add_argument("keyword", help="例如 Hero2510 / 妖佑宇韶容")

    args = parser.parse_args()
    if not args.command:
        parser.print_help()
        return 0

    handlers = {
        "assets": cmd_assets,
        "masterdata": cmd_master,
        "status": cmd_status,
        "painting": cmd_painting,
        "find": cmd_find,
    }
    return handlers[args.command](args)


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except KeyboardInterrupt:
        console.print("\n[yellow]已中断[/yellow]")
        raise SystemExit(130)
