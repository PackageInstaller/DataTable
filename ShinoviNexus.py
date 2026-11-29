from __future__ import annotations

import argparse
import time
from pathlib import Path
from typing import Any

from rich.console import Console
from rich.markup import escape
from rich.table import Table

import ShinoviNexusApi as Api
import ShinoviNexusAssets as Assets
import ShinoviNexusCatalog as Catalog
import ShinoviNexusConfig as C
import ShinoviNexusMasterData as MasterData

GAME_TITLE = C.GAME_TITLE
console = Console()


def _resolve_apk(args: argparse.Namespace) -> Path | None:
    apk_arg = getattr(args, "apk", None)
    if apk_arg:
        p = Path(apk_arg).expanduser().resolve()
        return p if p.exists() else None
    return C.find_default_apk()


def _resolve_platform(args: argparse.Namespace) -> dict[str, Any]:
    plat = getattr(args, "platform", C.DEFAULT_PLATFORM) or C.DEFAULT_PLATFORM
    return C.get_platform_info(plat)


def _fetch_remote_context(
    args: argparse.Namespace,
) -> tuple[dict[str, Any], Api.ServerBootstrapInfo, list[Api.DownloadEntry]]:
    plat_info = _resolve_platform(args)
    app_ver = getattr(args, "version", C.DEFAULT_APP_VERSION) or C.DEFAULT_APP_VERSION
    custom_cdn = getattr(args, "cdn", None)
    custom_rv = getattr(args, "rv", None)
    refresh = bool(getattr(args, "refresh", False))

    if custom_cdn and custom_rv:
        bootstrap = Api.ServerBootstrapInfo(
            app_version=app_ver,
            resource_version=custom_rv,
            api_domain="",
            cdn_base=custom_cdn.rstrip("/"),
            webview_domain="",
            contact_url="",
            microservice_endpoint="",
            server_time="",
            raw_connection={},
            raw_version=None,
        )
    else:
        console.print(
            f"[cyan]正在请求服务端启动配置 (platform={plat_info['label']}, appVersion={app_ver})...[/cyan]"
        )
        bootstrap = Api.fetch_server_bootstrap(
            app_version=app_ver, platform_id=plat_info["platform_id"]
        )
        if custom_cdn:
            bootstrap = Api.ServerBootstrapInfo(
                **{**bootstrap.__dict__, "cdn_base": custom_cdn.rstrip("/")}
            )
        if custom_rv:
            bootstrap = Api.ServerBootstrapInfo(
                **{**bootstrap.__dict__, "resource_version": custom_rv}
            )

    console.print(
        f"[green]✓ 服务端配置:[/green] rv=[bold]{bootstrap.resource_version}[/bold]  "
        f"CDN={bootstrap.cdn_base}"
    )
    entries, pak_path = Api.fetch_index_manifest(
        cdn_base=bootstrap.cdn_base,
        resource_version=bootstrap.resource_version,
        platform_dir=plat_info["platform_dir"],
        cache_dir=C.get_cache_platform_dir(plat_info["key"]),
        refresh=refresh,
    )
    master_cnt = sum(1 for e in entries if e.is_master)
    res_cnt = len(entries) - master_cnt
    console.print(
        f"[green]✓ 索引清单 ({plat_info['platform_dir']}/{pak_path.name}):[/green] "
        f"总计 {len(entries)} 项 (MasterData {master_cnt} / {plat_info['platform_dir']} 资源 {res_cnt})"
    )
    return plat_info, bootstrap, entries


def _load_remote_or_local_catalog(
    entries: list[Api.DownloadEntry],
    cdn_base: str,
    platform_key: str,
    apk_path: Path | None,
    refresh: bool = False,
) -> Catalog.ParsedCatalog | None:
    """优先拉取并解析对应平台的远端 catalog_0.0.0.bin，失败时回退至本地 Assets/ 或 APK 内置 catalog.bin。"""
    cat_entry = next(
        (e for e in entries if not e.is_master and e.name == "catalog_0.0.0.bin"),
        None,
    )
    assets_plat_dir = C.get_assets_platform_dir(platform_key)
    local_remote_cat = assets_plat_dir / "catalog_0.0.0.bin"

    if cat_entry is not None:
        need_dl = refresh or not local_remote_cat.exists()
        if not need_dl and cat_entry.size > 0 and local_remote_cat.stat().st_size != cat_entry.size:
            need_dl = True
        if need_dl:
            console.print(
                f"[cyan]正在拉取远端 Addressables catalog_0.0.0.bin ({assets_plat_dir.name})...[/cyan]"
            )
            Api.download_to_file(
                cat_entry.build_url(cdn_base),
                local_remote_cat,
                expected_size=cat_entry.size,
                expected_sha1=cat_entry.hash,
            )
        if local_remote_cat.exists():
            return Catalog.parse_catalog_file(local_remote_cat, quiet=True)

    local_apk_cat = C.ASSETS_DIR / "catalog.bin"
    if local_apk_cat.exists():
        return Catalog.parse_catalog_file(local_apk_cat, quiet=True)

    if apk_path and apk_path.exists():
        with Assets._open_base_apk_zip(apk_path) as bz:
            if "assets/aa/catalog.bin" in bz.namelist():
                return Catalog.parse_catalog_bytes(bz.read("assets/aa/catalog.bin"), quiet=True)

    return None


def cmd_status(args: argparse.Namespace) -> int:
    """查看 APK、服务端版本、CDN 索引与本地导出状态。"""
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》客户端与远端状态 ===[/bold cyan]\n")

    apk_path = _resolve_apk(args)
    if apk_path:
        info = Assets.inspect_apk_assets(apk_path)
        console.print(
            f"[green]✓ 本地安装包:[/green] {apk_path.name} "
            f"({C.human_size(apk_path.stat().st_size)}, 内置 AA 资产 {info['total_aa_files']} 个 / "
            f"{C.human_size(info['total_bytes'])})"
        )
    else:
        console.print("[yellow]! 本地安装包: 未找到 (*.apks / *.apk)[/yellow]")

    plat_info, bootstrap, entries = _fetch_remote_context(args)
    plat_dir_name = plat_info["platform_dir"]
    assets_plat_dir = C.get_assets_platform_dir(plat_info["key"])
    master_entries = [e for e in entries if e.is_master]
    res_entries = [e for e in entries if not e.is_master]

    table = Table(title="远端清单与本地输出概览", header_style="bold cyan")
    table.add_column("项目", style="cyan")
    table.add_column("详情", style="white")
    table.add_row("目标平台", plat_info["label"])
    table.add_row("App Version", bootstrap.app_version)
    table.add_row("Resource Version (rv)", bootstrap.resource_version)
    table.add_row("CDN 根地址", bootstrap.cdn_base)
    table.add_row(
        "CriWare 解密密钥",
        f"{C.CRIWARE_DECRYPTER_KEY_STR} ({C.CRIWARE_DECRYPTER_KEY_HEX})",
    )
    table.add_row(
        "远端 MasterData (.pak)",
        f"{len(master_entries)} 个 / {C.human_size(sum(e.size for e in master_entries))}",
    )
    table.add_row(
        f"远端 {plat_dir_name} 资源",
        f"{len(res_entries)} 个 / {C.human_size(sum(e.size for e in res_entries))}",
    )

    local_bundles = (
        sum(1 for p in (assets_plat_dir / "Bundles").iterdir() if p.is_file())
        if (assets_plat_dir / "Bundles").exists()
        else 0
    )
    local_audio = (
        sum(1 for p in (assets_plat_dir / "Audio").iterdir() if p.is_file())
        if (assets_plat_dir / "Audio").exists()
        else 0
    )
    local_video = (
        sum(1 for p in (assets_plat_dir / "Video").iterdir() if p.is_file())
        if (assets_plat_dir / "Video").exists()
        else 0
    )
    local_tables = (
        sum(1 for p in C.MASTER_TABLES_DIR.glob("*.json"))
        if C.MASTER_TABLES_DIR.exists()
        else 0
    )
    local_stories = (
        sum(1 for p in C.MASTER_STORIES_DIR.glob("*.json"))
        if C.MASTER_STORIES_DIR.exists()
        else 0
    )
    local_loc = (
        sum(1 for p in C.MASTER_LOCALIZATION_DIR.glob("*.json"))
        if C.MASTER_LOCALIZATION_DIR.exists()
        else 0
    )
    table.add_row(
        f"本地 Assets/{plat_dir_name}",
        f"Bundles {local_bundles} / Audio {local_audio} / Video {local_video}",
    )
    table.add_row("本地 MasterData/Tables", f"{local_tables} 张 JSON 表")
    table.add_row("本地 MasterData/Stories", f"{local_stories} 篇剧情 JSON")
    table.add_row("本地 MasterData/Localization", f"{local_loc} 张文本 JSON")
    local_ai = (
        sum(1 for p in C.MASTER_BATTLE_AI_DIR.glob("*.json"))
        if C.MASTER_BATTLE_AI_DIR.exists()
        else 0
    )
    local_inter = (
        sum(1 for p in C.MASTER_INTERACTION_DIR.glob("*.json"))
        if C.MASTER_INTERACTION_DIR.exists()
        else 0
    )
    local_so = (
        sum(1 for p in C.MASTER_SCRIPTABLE_DIR.glob("*.json"))
        if C.MASTER_SCRIPTABLE_DIR.exists()
        else 0
    )
    local_map = (
        sum(1 for p in C.MASTER_MAP_LAYOUT_DIR.glob("*.json"))
        if C.MASTER_MAP_LAYOUT_DIR.exists()
        else 0
    )
    table.add_row(
        "本地 MasterData 扩展表",
        f"BattleAI {local_ai} / Interaction {local_inter} / Scriptable {local_so} / MapLayout {local_map}",
    )
    console.print(table)
    return 0


def cmd_assets(args: argparse.Namespace) -> int:
    """整合内置资产与 CDN 热更资源至 Assets/<Platform>/。"""
    plat_info = _resolve_platform(args)
    plat_key = plat_info["key"]
    plat_dir = plat_info["platform_dir"]
    C.ensure_dirs(plat_key)
    apk_path = _resolve_apk(args)
    force = bool(getattr(args, "force", False))
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)
    limit = int(getattr(args, "limit", 0) or 0)
    skip_apk = bool(getattr(args, "skip_apk", False))
    skip_cdn = bool(getattr(args, "skip_cdn", False))
    decrypt_media = not bool(getattr(args, "no_decrypt", False))

    if not skip_apk and plat_key == "android":
        if apk_path:
            console.print(f"[cyan]正在提取 APK 内置资产: {apk_path.name}[/cyan]")
            Assets.extract_apk_assets(
                apk_path,
                C.ASSETS_DIR,
                force=force,
                decrypt_media=decrypt_media,
                console=console,
            )
        else:
            console.print("[yellow]! 未找到本地 APK/APKS，跳过内置资产提取[/yellow]")

    if skip_cdn:
        console.print("[yellow]已指定 --skip-cdn，跳过 CDN 热更下载[/yellow]")
        return 0

    plat_info, bootstrap, entries = _fetch_remote_context(args)
    assets_plat_dir = C.get_assets_platform_dir(plat_key)
    stats = Assets.sync_cdn_assets(
        entries=entries,
        cdn_base=bootstrap.cdn_base,
        assets_dir=C.ASSETS_DIR,
        platform_dir=plat_dir,
        jobs=jobs,
        force=force,
        limit=limit,
        decrypt_media=decrypt_media,
        console=console,
    )
    console.print(
        f"[bold green]✓ 资产同步完成 ({plat_dir}):[/bold green] 下载 {stats['downloaded']}  "
        f"跳过 {stats['skipped']}  迁移 {stats['migrated']}  解密 {stats['decrypted']}  "
        f"失败 {stats['failed']}  写入 {C.human_size(stats['bytes'])} → {assets_plat_dir}"
    )
    if stats["failures"]:
        for msg in stats["failures"][:10]:
            console.print(f"  [red]✗ {escape(msg)}[/red]")
    return 0 if stats["failed"] == 0 else 1


def cmd_decrypt(args: argparse.Namespace) -> int:
    """整理本地 Assets/<Platform>/ 平铺文件至 Bundles/Audio/Video、补全后缀并就地解密 CriWare 音视频。"""
    plat_info = _resolve_platform(args)
    plat_key = plat_info["key"]
    plat_dir = plat_info["platform_dir"]
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)
    decrypt_media = not bool(getattr(args, "no_decrypt", False))
    assets_plat_dir = C.get_assets_platform_dir(plat_key)

    console.print(f"[cyan]正在整理并解密本地资产目录: {assets_plat_dir}[/cyan]")
    stats = Assets.organize_and_decrypt_local_assets(
        platform_root=assets_plat_dir,
        decrypt_media=decrypt_media,
        jobs=jobs,
        console=console,
    )
    console.print(
        f"[bold green]✓ 本地整理/解密完成 ({plat_dir}):[/bold green] "
        f"归类移动 {stats['moved']}  解密文件 {stats['decrypted']}（{stats['tracks_or_chunks']} 音轨/视频块）  "
        f"跳过 {stats['skipped']}  失败 {stats['failed']}"
    )
    if stats.get("failures"):
        for msg in stats["failures"][:10]:
            console.print(f"  [red]✗ {escape(msg)}[/red]")
    return 0 if stats["failed"] == 0 else 1


def cmd_masterdata(args: argparse.Namespace) -> int:
    """导出全部 MasterData 数据表、ADV 剧情对话、本地化文本与重要配置至 MasterData/。"""
    plat_info = _resolve_platform(args)
    plat_key = plat_info["key"]
    C.ensure_dirs(plat_key)
    apk_path = _resolve_apk(args)
    force = bool(getattr(args, "force", False))
    refresh = bool(getattr(args, "refresh", False))
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)
    limit = int(getattr(args, "limit", 0) or 0)
    skip_stories = bool(getattr(args, "skip_stories", False))
    skip_localization = bool(getattr(args, "skip_localization", False))

    plat_info, bootstrap, entries = _fetch_remote_context(args)
    assets_plat_dir = C.get_assets_platform_dir(plat_key)

    table_stats = MasterData.export_master_tables(
        entries=entries,
        cdn_base=bootstrap.cdn_base,
        out_dir=C.MASTER_TABLES_DIR,
        jobs=jobs,
        force=force,
        limit=limit,
        console=console,
    )
    console.print(
        f"[green]✓ MasterData 数据表完成:[/green] 写入 {table_stats['written']}  "
        f"跳过 {table_stats['skipped']}  失败 {table_stats['failed']}  "
        f"总记录 {table_stats['rows']:,} → {C.MASTER_TABLES_DIR}"
    )

    parsed_catalog = _load_remote_or_local_catalog(
        entries=entries,
        cdn_base=bootstrap.cdn_base,
        platform_key=plat_key,
        apk_path=apk_path,
        refresh=refresh,
    )
    if parsed_catalog:
        console.print(
            f"[green]✓ Catalog 解析完成:[/green] 资源键 {parsed_catalog.total_keys:,}  "
            f"ADV 剧情 {len(parsed_catalog.adv_story_bundles)} 篇  "
            f"本地化表 {len(parsed_catalog.text_sheet_bundles)} 项"
        )

    story_stats: dict[str, Any] = {"written": 0, "skipped": 0, "failed": 0, "lines": 0, "failures": []}
    if not skip_stories and parsed_catalog:
        story_stats = MasterData.export_adv_stories(
            parsed_catalog=parsed_catalog,
            entries=entries,
            cdn_base=bootstrap.cdn_base,
            out_dir=C.MASTER_STORIES_DIR,
            assets_android_dir=assets_plat_dir,
            apk_path=apk_path,
            jobs=jobs,
            force=force,
            limit=limit,
            console=console,
        )
        console.print(
            f"[green]✓ ADV 剧情对话完成:[/green] 写入 {story_stats['written']}  "
            f"跳过 {story_stats['skipped']}  失败 {story_stats['failed']}  "
            f"对白 {story_stats['lines']:,} 句 → {C.MASTER_STORIES_DIR}"
        )

    loc_stats: dict[str, Any] = {"written": 0, "skipped": 0, "failed": 0, "failures": []}
    if not skip_localization and parsed_catalog:
        loc_stats = MasterData.export_localization_sheets(
            parsed_catalog=parsed_catalog,
            entries=entries,
            cdn_base=bootstrap.cdn_base,
            out_dir=C.MASTER_LOCALIZATION_DIR,
            assets_android_dir=assets_plat_dir,
            apk_path=apk_path,
            jobs=jobs,
            force=force,
            console=console,
        )
        console.print(
            f"[green]✓ 本地化文本表完成:[/green] 写入 {loc_stats['written']}  "
            f"跳过 {loc_stats['skipped']}  失败 {loc_stats['failed']} → {C.MASTER_LOCALIZATION_DIR}"
        )

    extra_stats: dict[str, Any] = {
        "battle_ai": 0,
        "interaction": 0,
        "scriptable": 0,
        "map_layout": 0,
        "skipped": 0,
        "failed": 0,
        "failures": [],
    }
    if parsed_catalog:
        extra_stats = MasterData.export_extra_game_data(
            parsed_catalog=parsed_catalog,
            entries=entries,
            cdn_base=bootstrap.cdn_base,
            assets_android_dir=assets_plat_dir,
            apk_path=apk_path,
            jobs=jobs,
            force=force,
            console=console,
        )
        console.print(
            f"[green]✓ 扩展逻辑数据表完成:[/green] "
            f"BattleAI {extra_stats['battle_ai']}  "
            f"Interaction {extra_stats['interaction']}  "
            f"Scriptable {extra_stats['scriptable']}  "
            f"MapLayout {extra_stats['map_layout']}  "
            f"跳过 {extra_stats['skipped']}  失败 {extra_stats['failed']} → {C.MASTER_DIR}"
        )

    cfg_written = MasterData.export_important_configs(
        bootstrap=bootstrap,
        entries=entries,
        parsed_catalog=parsed_catalog,
        apk_path=apk_path,
        platform=plat_key,
        out_dir=C.MASTER_CONFIG_DIR,
    )
    console.print(
        f"[green]✓ 重要配置已写入:[/green] {', '.join(cfg_written.keys())} → {C.MASTER_CONFIG_DIR}"
    )

    total_fail = (
        table_stats["failed"]
        + story_stats["failed"]
        + loc_stats["failed"]
        + extra_stats["failed"]
    )
    if total_fail > 0:
        for msg in (
            table_stats["failures"]
            + story_stats["failures"]
            + loc_stats["failures"]
            + extra_stats["failures"]
        )[:10]:
            console.print(f"  [red]✗ {escape(msg)}[/red]")
    return 0 if total_fail == 0 else 1


def cmd_all(args: argparse.Namespace) -> int:
    """默认完整流程：先导出 MasterData，再整合同步全部热更资产。"""
    started = time.monotonic()
    stages = [
        ("masterdata", cmd_masterdata),
        ("assets", cmd_assets),
    ]
    results: list[tuple[str, int]] = []
    for label, handler in stages:
        console.print(f"\n[bold cyan]>>> 开始执行阶段: {label}[/bold cyan]")
        try:
            rc = handler(args)
        except KeyboardInterrupt:
            raise
        except Exception as exc:  # noqa: BLE001
            console.print(f"[red]{label} 异常:[/red] {type(exc).__name__}: {escape(str(exc))}")
            rc = 1
        results.append((label, rc))

    console.print()
    table = Table(title="全量导出结果", header_style="bold cyan")
    table.add_column("阶段", style="cyan")
    table.add_column("结果", justify="right")
    for label, rc in results:
        table.add_row(label, "[green]成功[/green]" if rc == 0 else f"[red]失败 (退出码 {rc})[/red]")
    table.add_row("总耗时", f"{time.monotonic() - started:.1f}s")
    console.print(table)
    return 0 if all(rc == 0 for _, rc in results) else 1


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument(
        "--platform",
        "-p",
        choices=list(C.PLATFORM_CHOICES),
        default=C.DEFAULT_PLATFORM,
        help=f"目标资源平台（pc=StandaloneWindows64 / android=Android / ios=iOS），默认 {C.DEFAULT_PLATFORM}",
    )
    shared.add_argument(
        "--apk",
        default=None,
        help="APK / APKS 路径（省略时自动匹配脚本目录下的 *.apks / *.apk）",
    )
    shared.add_argument(
        "--version",
        default=C.DEFAULT_APP_VERSION,
        help=f"客户端版本号，默认 {C.DEFAULT_APP_VERSION}",
    )
    shared.add_argument("--cdn", default=None, help="自定义 CDN 根路径（覆盖 /api/connection 返回值）")
    shared.add_argument("--rv", default=None, help="手动指定资源版本号 (rv) 跳过 /api/connection")
    shared.add_argument(
        "--jobs",
        "-j",
        type=int,
        default=C.DEFAULT_JOBS,
        help=f"并发处理线程数，默认 {C.DEFAULT_JOBS}",
    )
    shared.add_argument("--force", "-f", action="store_true", help="忽略本地缓存强制重新下载与导出")
    shared.add_argument("--refresh", action="store_true", help="强制刷新远端索引清单与 Catalog")
    shared.add_argument("--limit", type=int, default=0, help="限制处理条目数（0 为不限制，用于调试）")

    parser = argparse.ArgumentParser(
        prog="ShinoviNexus.py",
        description=f"《{GAME_TITLE}》热更资产整合还原与数据表导出工具",
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )
    sub = parser.add_subparsers(dest="command", metavar="<子命令>", title="子命令", required=True)

    sub.add_parser("status", parents=[shared], help="查看本地 APK、服务端最新版本与本地导出统计")

    p_assets = sub.add_parser(
        "assets",
        parents=[shared],
        help="同步 CDN 热更资源并按 Bundles/Audio/Video 分拣、自动补全后缀与解密 CriWare",
    )
    p_assets.add_argument("--skip-apk", action="store_true", help="跳过 APK 内置资产提取（仅 android 生效）")
    p_assets.add_argument("--skip-cdn", action="store_true", help="跳过 CDN 热更下载")
    p_assets.add_argument("--no-decrypt", action="store_true", help="仅补全后缀与分拣目录，不对 CriWare 音视频解密")

    p_dec = sub.add_parser(
        "decrypt",
        parents=[shared],
        help="将本地 Assets/<Platform>/ 已有文件分拣至 Bundles/Audio/Video、补全后缀并就地解密 CriWare",
    )
    p_dec.add_argument("--no-decrypt", action="store_true", help="仅整理目录与补全后缀，不执行解密")

    p_master = sub.add_parser(
        "masterdata",
        parents=[shared],
        help="解密导出 MasterData 数据表、ADV 剧情对话、本地化文本与重要配置至 MasterData/",
    )
    p_master.add_argument("--skip-stories", action="store_true", help="跳过 ADV 剧情对话提取")
    p_master.add_argument("--skip-localization", action="store_true", help="跳过本地化文本表提取")

    p_all = sub.add_parser("all", parents=[shared], help="依次执行 masterdata 与 assets 完整流程")
    p_all.add_argument("--skip-apk", action="store_true", help="assets 阶段：跳过 APK 内置资产提取")
    p_all.add_argument("--skip-cdn", action="store_true", help="assets 阶段：跳过 CDN 热更下载")
    p_all.add_argument("--no-decrypt", action="store_true", help="assets 阶段：不对 CriWare 音视频解密")
    p_all.add_argument("--skip-stories", action="store_true", help="masterdata 阶段：跳过 ADV 剧情对话提取")
    p_all.add_argument("--skip-localization", action="store_true", help="masterdata 阶段：跳过本地化文本表提取")

    return parser


def main(argv: list[str] | None = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    handlers = {
        "status": cmd_status,
        "assets": cmd_assets,
        "decrypt": cmd_decrypt,
        "masterdata": cmd_masterdata,
        "all": cmd_all,
    }
    handler = handlers.get(args.command)
    if handler is None:
        parser.error(f"未知子命令: {args.command}")
        return 2
    try:
        return handler(args)
    except KeyboardInterrupt:
        console.print("\n[yellow]已中断[/yellow]")
        return 130
    except Exception as exc:  # noqa: BLE001
        console.print(f"[red]执行失败:[/red] {type(exc).__name__}: {escape(str(exc))}")
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
