#!/usr/bin/env python3
"""《飞跃虹镜》APK 底包 + 热更资产整合、MasterData / Lua 导出与立绘提取工具。"""

from __future__ import annotations

import argparse
import json
import time
from pathlib import Path

from rich.console import Console
from rich.markup import escape
from rich.table import Table

import LeapOverTheRainbowApi as Api
import LeapOverTheRainbowAssets as Assets
import LeapOverTheRainbowConfig as C
import LeapOverTheRainbowDll as Dll
import LeapOverTheRainbowMasterData as MasterData
import LeapOverTheRainbowPainting as Painting

console = Console()


def _write_json(path: Path, payload: object) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def _resolve_apk(args: argparse.Namespace) -> Path | None:
    apk = getattr(args, "apk", None)
    if apk:
        p = Path(apk)
        return p if p.is_absolute() else (C.SCRIPT_DIR / p)
    return C.DEFAULT_APK_PATH if C.DEFAULT_APK_PATH.is_file() else None


def _resolve_ref_dir(args: argparse.Namespace) -> Path:
    ref = getattr(args, "ref_dir", None)
    if ref:
        p = Path(ref)
        return p if p.is_absolute() else (C.SCRIPT_DIR / p)
    return C.REFERENCE_DIR


def _fetch_context(args: argparse.Namespace) -> tuple[Api.ServerInfo, list[Api.BundleEntry], dict]:
    platform = getattr(args, "platform", C.DEFAULT_PLATFORM) or C.DEFAULT_PLATFORM
    version = getattr(args, "version", None)
    server = getattr(args, "server", C.DEFAULT_SERVER_NAME) or C.DEFAULT_SERVER_NAME
    custom_cdn = getattr(args, "cdn", None)
    refresh = bool(getattr(args, "refresh", False))
    retries = int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES)

    info = Api.fetch_server_info(
        platform_key=platform,
        version=version,
        server_name=server,
        custom_cdn=custom_cdn,
    )
    entries, raw_rbi, _ = Api.fetch_res_bundle_info(info, refresh=refresh, retries=retries)
    return info, entries, raw_rbi


def cmd_status(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 《{C.GAME_TITLE}》热更版本、APK 差异与本地导出状态 ===[/bold cyan]\n")
    info, entries, _ = _fetch_context(args)
    apk_path = _resolve_apk(args)
    apk_idx = Assets.ApkIndex(apk_path)

    total_size = sum(e.length for e in entries)
    apk_same = sum(1 for e in entries if apk_idx.can_supply(e))
    hotfix_size = sum(e.length for e in entries if not apk_idx.can_supply(e))

    console.print(f"[green]✓ 目标平台:[/green] {info.platform_label}  区服=[bold]{info.server_name}[/bold]")
    console.print(
        f"[green]✓ 远端版本:[/green] GameVer=[bold]{info.game_version}[/bold]  "
        f"ResVersion=[bold]{info.res_version}[/bold]  ({info.res_addr})"
    )
    console.print(f"[green]✓ CDN 根路径:[/green] {info.cdn_base}")
    if apk_idx.available:
        console.print(
            f"[green]✓ 本地底包:[/green] {apk_idx.apk_path.name} (version={apk_idx.apk_version or 'N/A'})，"
            f"可直提 {apk_same}/{len(entries)} 项，需热更下载 {len(entries) - apk_same} 项（{hotfix_size / 1024**2:.1f} MB）"
        )
    else:
        console.print("[yellow]! 未找到本地 base.apk，所有资产将从 CDN 下载[/yellow]")
    console.print(f"[green]✓ 清单总计:[/green] {len(entries)} 项，总大小 {total_size / 1024**3:.2f} GB\n")

    def _count(path: Path, pattern: str) -> int:
        return len(list(path.rglob(pattern))) if path.exists() else 0

    table = Table(title="本地导出统计")
    table.add_column("目录", style="cyan")
    table.add_column("数量", style="magenta", justify="right")
    table.add_row("Assets/Main/ (.bundle)", str(_count(C.ASSETS_DIR / "Main", "*.bundle")))
    table.add_row("Assets/Video/ (.bundle)", str(_count(C.ASSETS_DIR / "Video", "*.bundle")))
    table.add_row("Assets/Audio/ (.wem/.bnk)", str(_count(C.ASSETS_DIR / "Audio", "*.*")))
    table.add_row("Assets/Data/ (.bundle)", str(_count(C.ASSETS_DIR / "Data", "*.bundle")))
    table.add_row("MasterData/Tables/ (.json)", str(_count(C.TABLES_DIR, "*.json")))
    table.add_row("MasterData/Strings/ (.json)", str(_count(C.STRINGS_DIR, "*.json")))
    table.add_row("MasterData/Lua/ (.lua)", str(_count(C.LUA_DIR, "*.lua")))
    table.add_row("MasterData/Message/ (.txt)", str(_count(C.MESSAGE_DIR, "*.txt")))
    table.add_row("MasterData/Behaviac/ (.bytes)", str(_count(C.BEHAVIAC_DIR, "*.bytes")))
    table.add_row("MasterData/Dhao/ (热更程序集)", str(_count(C.DHAO_DIR, "*.*")))
    table.add_row("MasterData/Hotfix/ (.cs)", str(_count(C.HOTFIX_DIR, "*.cs")))
    table.add_row("Painting/ (.png)", str(_count(C.PAINTING_DIR, "*.png")))
    console.print(table)
    return 0


def cmd_assets(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, _ = _fetch_context(args)
    sections = Assets.resolve_sections(getattr(args, "sections", None))
    console.print(
        f"[bold cyan]=== 整合《{C.GAME_TITLE}》APK 底包 + {info.platform_label} 热更资产到 {C.ASSETS_DIR} ===[/bold cyan]"
    )
    stats = Assets.sync_assets(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        apk_path=_resolve_apk(args),
        sections=sections,
        hotfix_only=bool(getattr(args, "hotfix_only", False)),
        apk_only=bool(getattr(args, "apk_only", False)),
        force=bool(getattr(args, "force", False)),
        limit=int(getattr(args, "limit", 0) or 0),
        jobs=int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]资产同步完成:[/bold green] APK解包 {stats['apk_ok']}  CDN热更 {stats['cdn_ok']}  "
        f"跳过 {stats['skip']}  失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_tables(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, _ = _fetch_context(args)
    console.print(f"[bold cyan]=== 解码 GameData 数据表到 {C.TABLES_DIR} ===[/bold cyan]")
    stats = MasterData.export_tables(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        apk_path=_resolve_apk(args),
        out_dir=C.TABLES_DIR,
        force=bool(getattr(args, "force", False)),
        limit=int(getattr(args, "limit", 0) or 0),
        jobs=int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]数据表导出完成:[/bold green] 写入 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_strings(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, _ = _fetch_context(args)
    console.print(f"[bold cyan]=== 导出多语言与音频事件表到 {C.STRINGS_DIR} ===[/bold cyan]")
    stats = MasterData.export_strings(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        apk_path=_resolve_apk(args),
        out_dir=C.STRINGS_DIR,
        force=bool(getattr(args, "force", False)),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]多语言表导出完成:[/bold green] 写入 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_lua(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, _ = _fetch_context(args)
    console.print(f"[bold cyan]=== 导出 Lua 脚本到 {C.LUA_DIR} ===[/bold cyan]")
    stats = MasterData.export_lua_scripts(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        apk_path=_resolve_apk(args),
        out_dir=C.LUA_DIR,
        force=bool(getattr(args, "force", False)),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]Lua 导出完成:[/bold green] 成功 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_dll(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, _ = _fetch_context(args)
    force = bool(getattr(args, "force", False))
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)
    retries = int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES)
    ref_dir = _resolve_ref_dir(args)
    all_dhao = bool(getattr(args, "all_dhao", False))

    if force or not any(C.DHAO_DIR.glob("*.dll.bytes")):
        MasterData.export_extra_masterdata(
            info=info, entries=entries, assets_dir=C.ASSETS_DIR, apk_path=_resolve_apk(args),
            force=force, retries=retries, console=console,
        )

    console.print(
        f"[bold cyan]=== 解密 CDPH 并使用 ilspycmd 反编译 Dhao → {C.HOTFIX_DIR} (依赖目录: {ref_dir}) ===[/bold cyan]"
    )
    stats = Dll.decompile_dhao(
        dhao_dir=C.DHAO_DIR,
        output_root=C.HOTFIX_DIR,
        reference_dir=ref_dir,
        all_dhao=all_dhao,
        force=force,
        jobs=min(jobs, 4),
        console=console,
    )
    console.print(
        f"[bold green]热更程序集反编译完成:[/bold green] 成功 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_painting(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, _ = _fetch_context(args)
    console.print(f"[bold cyan]=== 导出《{C.GAME_TITLE}》角色立绘到 {C.PAINTING_DIR} ===[/bold cyan]")
    stats = Painting.export_paintings(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        apk_path=_resolve_apk(args),
        out_dir=C.PAINTING_DIR,
        include_gacha=bool(getattr(args, "include_gacha", False)),
        no_download=bool(getattr(args, "no_download", False)),
        force=bool(getattr(args, "force", False)),
        limit=int(getattr(args, "limit", 0) or 0),
        jobs=int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]立绘导出完成:[/bold green] 导出 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_masterdata(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries, raw_rbi = _fetch_context(args)
    console.print(f"[bold cyan]=== 导出《{C.GAME_TITLE}》MasterData 到 {C.MASTER_DIR} ===[/bold cyan]")

    _write_json(C.CONFIG_DIR / f"ServerInfo_{info.platform_key}.json", info.raw)
    _write_json(C.CONFIG_DIR / f"ResBundleInfo_{info.platform_key}_{info.res_version}.json", raw_rbi)

    apk_path = _resolve_apk(args)
    force = bool(getattr(args, "force", False))
    limit = int(getattr(args, "limit", 0) or 0)
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)
    retries = int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES)

    ok_all = True
    if not getattr(args, "skip_tables", False):
        t_stats = MasterData.export_tables(
            info=info, entries=entries, assets_dir=C.ASSETS_DIR, apk_path=apk_path,
            out_dir=C.TABLES_DIR, force=force, limit=limit, jobs=jobs, retries=retries, console=console,
        )
        console.print(f"[green]✓ 数据表:[/green] 写入 {t_stats['ok']}  跳过 {t_stats['skip']}  失败 {t_stats['fail']}")
        ok_all = ok_all and t_stats["fail"] == 0

    if not getattr(args, "skip_strings", False):
        s_stats = MasterData.export_strings(
            info=info, entries=entries, assets_dir=C.ASSETS_DIR, apk_path=apk_path,
            out_dir=C.STRINGS_DIR, force=force, retries=retries, console=console,
        )
        console.print(f"[green]✓ 多语言/音频表:[/green] 写入 {s_stats['ok']}  跳过 {s_stats['skip']}  失败 {s_stats['fail']}")
        ok_all = ok_all and s_stats["fail"] == 0

    if not getattr(args, "skip_lua", False):
        l_stats = MasterData.export_lua_scripts(
            info=info, entries=entries, assets_dir=C.ASSETS_DIR, apk_path=apk_path,
            out_dir=C.LUA_DIR, force=force, retries=retries, console=console,
        )
        console.print(f"[green]✓ Lua 脚本:[/green] 成功 {l_stats['ok']}  跳过 {l_stats['skip']}  失败 {l_stats['fail']}")
        ok_all = ok_all and l_stats["fail"] == 0

    if not getattr(args, "skip_extra", False):
        e_stats = MasterData.export_extra_masterdata(
            info=info, entries=entries, assets_dir=C.ASSETS_DIR, apk_path=apk_path,
            force=force, retries=retries, console=console,
        )
        console.print(
            f"[green]✓ 扩展数据:[/green] 角色消息 {e_stats['message']} 个 / "
            f"行为树 {e_stats['behaviac']} 个 / Dhao 程序集 {e_stats['dhao']} 个"
        )
        if not getattr(args, "skip_decompile", False):
            ref_dir = _resolve_ref_dir(args)
            d_stats = Dll.decompile_dhao(
                dhao_dir=C.DHAO_DIR,
                output_root=C.HOTFIX_DIR,
                reference_dir=ref_dir,
                all_dhao=bool(getattr(args, "all_dhao", False)),
                force=force,
                jobs=min(jobs, 4),
                console=console,
            )
            console.print(
                f"[green]✓ 热更程序集反编译:[/green] 成功 {d_stats['ok']}  跳过 {d_stats['skip']}  失败 {d_stats['fail']}"
            )
            ok_all = ok_all and d_stats["fail"] == 0

    console.print(f"[bold green]MasterData 导出完成，耗时 {time.time() - started:.1f}s[/bold green]")
    return 0 if ok_all else 1


def cmd_all(args: argparse.Namespace) -> int:
    console.print("[bold green]=== 执行全量导出流程 (masterdata → assets → painting) ===[/bold green]")
    rc1 = cmd_masterdata(args)
    rc2 = cmd_assets(args)
    rc3 = cmd_painting(args)
    return 0 if (rc1 == 0 and rc2 == 0 and rc3 == 0) else 1


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument(
        "--platform", "-p",
        choices=list(C.PLATFORM_CHOICES),
        default=C.DEFAULT_PLATFORM,
        help=f"目标平台（android / ios），默认 {C.DEFAULT_PLATFORM}",
    )
    shared.add_argument("--version", default=None, help=f"客户端版本号，默认 {C.DEFAULT_GAME_VERSION}")
    shared.add_argument("--server", default=C.DEFAULT_SERVER_NAME, help=f"区服名称，默认 {C.DEFAULT_SERVER_NAME}")
    shared.add_argument("--cdn", default=None, help="自定义 CDN 根路径（覆盖默认值）")
    shared.add_argument("--apk", default=None, help=f"本地底包 APK 路径，默认 {C.DEFAULT_APK_PATH.name}")
    shared.add_argument("--jobs", "-j", type=int, default=C.DEFAULT_JOBS, help=f"并发线程数，默认 {C.DEFAULT_JOBS}")
    shared.add_argument("--retries", type=int, default=C.DEFAULT_RETRIES, help=f"下载重试次数，默认 {C.DEFAULT_RETRIES}")
    shared.add_argument("--force", "-f", action="store_true", help="忽略本地缓存强制重新提取与转换")
    shared.add_argument("--refresh", action="store_true", help="强制重新拉取远端 ResBundleInfo.json")
    shared.add_argument("--limit", type=int, default=0, help="限制处理条目数（0 为不限制，用于调试）")

    parser = argparse.ArgumentParser(
        prog="LeapOverTheRainbow.py",
        description=f"《{C.GAME_TITLE}》APK 底包 + 热更资产整合、MasterData / Lua 导出与立绘提取工具",
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )
    sub = parser.add_subparsers(dest="command", metavar="<子命令>", title="子命令", required=True)

    sub.add_parser("status", parents=[shared], help="查看远端版本、APK 差异与本地导出统计")

    p_assets = sub.add_parser("assets", parents=[shared], help="整合解包 APK 底包与下载 CDN 热更资产到 Assets/")
    p_assets.add_argument("--sections", default="all", help="资源分区（逗号分隔：main,video,audio,data,dhao 或 all）")
    p_assets.add_argument("--hotfix-only", action="store_true", help="仅下载热更新增/变更资产（跳过 APK 内已有资产）")
    p_assets.add_argument("--apk-only", action="store_true", help="仅从本地 APK 解包资产（不联网下载）")

    p_master = sub.add_parser("masterdata", parents=[shared], help="导出数据表、多语言、Lua、消息、行为树与 Dhao 到 MasterData/")
    p_master.add_argument("--skip-tables", action="store_true", help="跳过 GameData 二进制表解码")
    p_master.add_argument("--skip-strings", action="store_true", help="跳过多语言 CSV 转换")
    p_master.add_argument("--skip-lua", action="store_true", help="跳过 Lua 脚本导出")
    p_master.add_argument("--skip-extra", action="store_true", help="跳过角色消息、行为树与 Dhao 导出")
    p_master.add_argument("--skip-decompile", action="store_true", help="跳过解密与 ilspycmd 反编译 Dhao 热更程序集")
    p_master.add_argument("--ref-dir", default=None, help=f"ilspycmd -r 依赖目录（不反编译），默认 {C.REFERENCE_DIR}")
    p_master.add_argument("--all-dhao", action="store_true", help="同时反编译 metaManifest.txt 中的 AOT 补充元数据 DLL")

    sub.add_parser("tables", parents=[shared], help="仅解码 181 张 GameData_*.bytes 为 indent=2 JSON 到 MasterData/Tables/")
    sub.add_parser("strings", parents=[shared], help="仅导出多语言与音频事件 CSV 为 JSON 到 MasterData/Strings/")
    sub.add_parser("lua", parents=[shared], help="仅导出 Lua 脚本到 MasterData/Lua/")

    p_dll = sub.add_parser("dll", parents=[shared], help="解密 CDPH 并用 ilspycmd -r 反编译热更程序集到 MasterData/Hotfix/")
    p_dll.add_argument("--ref-dir", default=None, help=f"ilspycmd -r 依赖目录（不反编译），默认 {C.REFERENCE_DIR}")
    p_dll.add_argument("--all-dhao", action="store_true", help="同时反编译 metaManifest.txt 中的 AOT 补充元数据 DLL")

    p_paint = sub.add_parser("painting", parents=[shared], help="立绘模式：提取 characterview 角色全身立绘为 PNG 到 Painting/")
    p_paint.add_argument("--include-gacha", action="store_true", help="额外导出 ui_texture_gachapainting@.bundle 抽卡立绘")
    p_paint.add_argument("--no-download", action="store_true", help="仅从本地 Assets/ 与 base.apk 提取，不联网下载")

    p_all = sub.add_parser("all", parents=[shared], help="依次执行 masterdata、assets 与 painting 完整流程")
    p_all.add_argument("--sections", default="all", help="assets 阶段：资源分区（默认 all）")
    p_all.add_argument("--hotfix-only", action="store_true", help="assets 阶段：仅下载热更资产")
    p_all.add_argument("--apk-only", action="store_true", help="assets 阶段：仅解包 APK")
    p_all.add_argument("--skip-tables", action="store_true", help="masterdata 阶段：跳过数据表")
    p_all.add_argument("--skip-strings", action="store_true", help="masterdata 阶段：跳过多语言")
    p_all.add_argument("--skip-lua", action="store_true", help="masterdata 阶段：跳过 Lua")
    p_all.add_argument("--skip-extra", action="store_true", help="masterdata 阶段：跳过消息/行为树/Dhao")
    p_all.add_argument("--skip-decompile", action="store_true", help="masterdata 阶段：跳过 ilspycmd 反编译")
    p_all.add_argument("--ref-dir", default=None, help=f"ilspycmd -r 依赖目录（不反编译），默认 {C.REFERENCE_DIR}")
    p_all.add_argument("--all-dhao", action="store_true", help="masterdata 阶段：同时反编译 AOT 补充元数据 DLL")
    p_all.add_argument("--include-gacha", action="store_true", help="painting 阶段：额外导出抽卡立绘")
    p_all.add_argument("--no-download", action="store_true", help="painting 阶段：不联网下载")

    return parser


def main(argv: list[str] | None = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    handlers = {
        "status": cmd_status,
        "assets": cmd_assets,
        "tables": cmd_tables,
        "strings": cmd_strings,
        "lua": cmd_lua,
        "dll": cmd_dll,
        "painting": cmd_painting,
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
