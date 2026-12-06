#!/usr/bin/env python3
"""《少女前线2：追放》热更资产整合还原与 MasterData / Lua 导出工具。"""

from __future__ import annotations

import argparse
import json
import time
from pathlib import Path

from rich.console import Console
from rich.markup import escape
from rich.table import Table

import GirlsFrontline2ExiliumApi as Api
import GirlsFrontline2ExiliumAssets as Assets
import GirlsFrontline2ExiliumConfig as C
import GirlsFrontline2ExiliumDll as Dll
import GirlsFrontline2ExiliumMasterData as MasterData
import GirlsFrontline2ExiliumPainting as Painting

console = Console()


def _write_json(path: Path, payload: object) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def _fetch_context(args: argparse.Namespace) -> tuple[Api.ClientResInfo, list[Api.VersionEntry]]:
    platform = getattr(args, "platform", C.DEFAULT_PLATFORM) or C.DEFAULT_PLATFORM
    version = getattr(args, "version", None)
    channel = getattr(args, "channel", C.DEFAULT_CHANNEL_ID)
    custom_cdn = getattr(args, "cdn", None)
    refresh = bool(getattr(args, "refresh", False))

    info = Api.fetch_client_res(
        platform_key=platform,
        version=version,
        channel_id=channel,
        custom_cdn=custom_cdn,
    )
    entries, _ = Api.fetch_version_manifest(info, refresh=refresh)
    return info, entries


def cmd_status(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 《{C.GAME_TITLE}》热更版本与本地导出状态 ===[/bold cyan]\n")
    info, entries = _fetch_context(args)

    bundle_entries = [e for e in entries if e.is_bundle]
    gf_entries = [e for e in entries if e.is_gf]
    total_size = sum(e.size for e in entries)

    console.print(f"[green]✓ 目标平台:[/green] {info.platform_label} (type_id={info.type_id})")
    console.print(
        f"[green]✓ 最新版本:[/green] ResVersion=[bold]{info.res_version}[/bold]  "
        f"StcVersion=[bold]{info.stc_version}[/bold]  BinaryVersion=[bold]{info.binary_version or 'N/A'}[/bold]"
    )
    console.print(f"[green]✓ CDN 根路径:[/green] {info.cdn_base}")
    console.print(
        f"[green]✓ 资产清单 ({info.ab_dir}/{info.ab_ver}):[/green] 共 {len(entries)} 项 "
        f"(Bundle {len(bundle_entries)} / GF 压缩包 {len(gf_entries)} / 其他 {len(entries) - len(bundle_entries) - len(gf_entries)})，"
        f"总大小 {total_size / 1024 ** 3:.2f} GB\n"
    )

    def _count(path: Path, pattern: str) -> int:
        return len(list(path.rglob(pattern))) if path.exists() else 0

    table = Table(title="本地导出统计")
    table.add_column("目录", style="cyan")
    table.add_column("数量", style="magenta", justify="right")
    table.add_row("Assets/Bundles/ (.bundle)", str(_count(C.ASSETS_DIR / "Bundles", "*.bundle")))
    table.add_row("Assets/ArtsResource/ (CriWare 等)", str(_count(C.ASSETS_DIR / "ArtsResource", "*.*")))
    table.add_row("Assets/Catalog/ (.bin)", str(_count(C.ASSETS_DIR / "Catalog", "*.bin")))
    table.add_row("MasterData/Tables/ (.json)", str(_count(C.TABLES_DIR, "*.json")))
    table.add_row("MasterData/Lua/ (.lua)", str(_count(C.LUA_DIR, "*.lua")))
    table.add_row("MasterData/Codes/ (.dll)", str(_count(C.CODES_DIR, "*.dll")))
    table.add_row("MasterData/Hotfix/ (.cs)", str(_count(C.HOTFIX_DIR, "*.cs")))
    table.add_row("MasterData/BT/ (.bt)", str(_count(C.BT_DIR, "*.bt")))
    table.add_row("Painting/ (.png)", str(_count(C.PAINTING_DIR, "*.png")))
    console.print(table)
    return 0


def cmd_assets(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries = _fetch_context(args)
    console.print(
        f"[bold cyan]=== 同步并还原《{C.GAME_TITLE}》{info.platform_label} 热更资产到 {C.ASSETS_DIR} ===[/bold cyan]"
    )
    stats = Assets.sync_assets(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        only_bundles=bool(getattr(args, "only_bundles", False)),
        only_gf=bool(getattr(args, "only_gf", False)),
        decrypt_bundles=not bool(getattr(args, "no_decrypt", False)),
        force=bool(getattr(args, "force", False)),
        limit=int(getattr(args, "limit", 0) or 0),
        jobs=int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]资产同步完成:[/bold green] 成功 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_tables(args: argparse.Namespace) -> int:
    started = time.time()
    info, _ = _fetch_context(args)
    console.print(f"[bold cyan]=== 导出数据表到 {C.TABLES_DIR} ===[/bold cyan]")
    stats = MasterData.export_tables(
        info=info,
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


def cmd_lua(args: argparse.Namespace) -> int:
    started = time.time()
    info, _ = _fetch_context(args)
    console.print(f"[bold cyan]=== 解密并反编译 Lua 到 {C.LUA_DIR} ===[/bold cyan]")
    stats = MasterData.export_lua_scripts(
        info=info,
        out_dir=C.LUA_DIR,
        force=bool(getattr(args, "force", False)),
        limit=int(getattr(args, "limit", 0) or 0),
        jobs=int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]Lua 反编译完成:[/bold green] 成功 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def _resolve_ref_dir(args: argparse.Namespace) -> Path:
    ref = getattr(args, "ref_dir", None)
    if ref:
        p = Path(ref)
        return p if p.is_absolute() else (C.SCRIPT_DIR / p)
    return C.REFERENCE_DIR


def cmd_dll(args: argparse.Namespace) -> int:
    started = time.time()
    info, _ = _fetch_context(args)
    force = bool(getattr(args, "force", False))
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)
    ref_dir = _resolve_ref_dir(args)

    if force or not any(C.CODES_DIR.glob("*.dll")):
        MasterData.export_codes_and_bt(
            info=info, codes_dir=C.CODES_DIR, bt_dir=C.BT_DIR, force=force, console=console
        )

    console.print(
        f"[bold cyan]=== 使用 ilspycmd 反编译 Codes/*.dll → {C.HOTFIX_DIR} (依赖目录: {ref_dir}) ===[/bold cyan]"
    )
    stats = Dll.decompile_directory(
        codes_dir=C.CODES_DIR,
        output_root=C.HOTFIX_DIR,
        reference_dir=ref_dir,
        force=force,
        jobs=min(jobs, 4),
        console=console,
    )
    console.print(
        f"[bold green]程序集反编译完成:[/bold green] 成功 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_catalog(args: argparse.Namespace) -> int:
    info, entries = _fetch_context(args)
    out = MasterData.export_catalog_json(
        info=info,
        entries=entries,
        assets_dir=C.ASSETS_DIR,
        config_dir=C.CONFIG_DIR,
        force=bool(getattr(args, "force", False)),
        console=console,
    )
    return 0 if out is not None else 1


def cmd_painting(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries = _fetch_context(args)
    kinds = Painting.parse_kinds(getattr(args, "kinds", None))
    console.print(
        f"[bold cyan]=== 导出《{C.GAME_TITLE}》角色立绘到 {C.PAINTING_DIR} ===[/bold cyan]"
    )
    stats = Painting.export_paintings(
        info=info,
        entries=entries,
        tables_dir=C.TABLES_DIR,
        assets_dir=C.ASSETS_DIR,
        out_dir=C.PAINTING_DIR,
        kinds=kinds,
        no_download=bool(getattr(args, "no_download", False)),
        force=bool(getattr(args, "force", False)),
        limit=int(getattr(args, "limit", 0) or 0),
        jobs=int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS),
        retries=int(getattr(args, "retries", C.DEFAULT_RETRIES) or C.DEFAULT_RETRIES),
        console=console,
    )
    console.print(
        f"[bold green]立绘导出完成:[/bold green] 导出 {stats['ok']}  跳过 {stats['skip']}  "
        f"失败 {stats['fail']}  未命中 {stats['unmatched']}  耗时 {time.time() - started:.1f}s"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_masterdata(args: argparse.Namespace) -> int:
    started = time.time()
    info, entries = _fetch_context(args)
    console.print(f"[bold cyan]=== 导出《{C.GAME_TITLE}》MasterData 到 {C.MASTER_DIR} ===[/bold cyan]")

    # 保存服务端版本与公共配置
    _write_json(C.CONFIG_DIR / f"ClientRes_{info.platform_key}.json", info.raw)
    try:
        srv_cfg = Api.fetch_server_config(
            platform_key=info.platform_key,
            version=getattr(args, "version", None),
            channel_id=getattr(args, "channel", C.DEFAULT_CHANNEL_ID),
        )
        _write_json(C.CONFIG_DIR / f"ServerConfig_{info.platform_key}.json", srv_cfg)
    except Exception as exc:  # noqa: BLE001
        console.print(f"[yellow]拉取 ServerConfig 失败（已忽略）: {escape(str(exc))}[/yellow]")

    force = bool(getattr(args, "force", False))
    limit = int(getattr(args, "limit", 0) or 0)
    jobs = int(getattr(args, "jobs", C.DEFAULT_JOBS) or C.DEFAULT_JOBS)

    ok_all = True
    if not getattr(args, "skip_tables", False):
        t_stats = MasterData.export_tables(
            info=info, out_dir=C.TABLES_DIR, force=force, limit=limit, jobs=jobs, console=console
        )
        console.print(
            f"[green]✓ 数据表:[/green] 写入 {t_stats['ok']}  跳过 {t_stats['skip']}  失败 {t_stats['fail']}"
        )
        ok_all = ok_all and t_stats["fail"] == 0

    if not getattr(args, "skip_lua", False):
        l_stats = MasterData.export_lua_scripts(
            info=info, out_dir=C.LUA_DIR, force=force, limit=limit, jobs=jobs, console=console
        )
        console.print(
            f"[green]✓ Lua 脚本:[/green] 成功 {l_stats['ok']}  跳过 {l_stats['skip']}  失败 {l_stats['fail']}"
        )
        ok_all = ok_all and l_stats["fail"] == 0

    if not getattr(args, "skip_codes", False):
        c_stats = MasterData.export_codes_and_bt(
            info=info, codes_dir=C.CODES_DIR, bt_dir=C.BT_DIR, force=force, console=console
        )
        console.print(f"[green]✓ 热更程序集与行为树:[/green] DLL {c_stats['codes']} 个 / BT {c_stats['bt']} 个")
        if not getattr(args, "skip_decompile", False):
            ref_dir = _resolve_ref_dir(args)
            d_stats = Dll.decompile_directory(
                codes_dir=C.CODES_DIR,
                output_root=C.HOTFIX_DIR,
                reference_dir=ref_dir,
                force=force,
                jobs=min(jobs, 4),
                console=console,
            )
            console.print(
                f"[green]✓ 热更程序集反编译:[/green] 成功 {d_stats['ok']}  跳过 {d_stats['skip']}  失败 {d_stats['fail']}"
            )

    if getattr(args, "with_catalog", False):
        MasterData.export_catalog_json(
            info=info, entries=entries, assets_dir=C.ASSETS_DIR, config_dir=C.CONFIG_DIR, force=force, console=console
        )

    console.print(f"[bold green]MasterData 导出完成，耗时 {time.time() - started:.1f}s[/bold green]")
    return 0 if ok_all else 1


def cmd_all(args: argparse.Namespace) -> int:
    console.print(f"[bold green]=== 执行全量导出流程 (masterdata → assets) ===[/bold green]")
    rc1 = cmd_masterdata(args)
    rc2 = cmd_assets(args)
    return 0 if (rc1 == 0 and rc2 == 0) else 1


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument(
        "--platform",
        "-p",
        choices=list(C.PLATFORM_CHOICES),
        default=C.DEFAULT_PLATFORM,
        help=f"目标平台（pc / android / ios），默认 {C.DEFAULT_PLATFORM}",
    )
    shared.add_argument("--version", default=None, help="覆盖请求客户端版本号（默认按平台自动选择）")
    shared.add_argument("--channel", type=int, default=C.DEFAULT_CHANNEL_ID, help=f"渠道 ID，默认 {C.DEFAULT_CHANNEL_ID}")
    shared.add_argument("--cdn", default=None, help="自定义 CDN 根路径（覆盖服务端返回值）")
    shared.add_argument("--jobs", "-j", type=int, default=C.DEFAULT_JOBS, help=f"并发线程数，默认 {C.DEFAULT_JOBS}")
    shared.add_argument(
        "--retries",
        type=int,
        default=C.DEFAULT_RETRIES,
        help=f"单个文件下载失败时的重试次数，默认 {C.DEFAULT_RETRIES}",
    )
    shared.add_argument("--force", "-f", action="store_true", help="忽略本地缓存强制重新下载与转换")
    shared.add_argument("--refresh", action="store_true", help="强制重新拉取远端 Version.txt 清单")
    shared.add_argument("--limit", type=int, default=0, help="限制处理条目数（0 为不限制，用于调试）")

    parser = argparse.ArgumentParser(
        prog="GirlsFrontline2Exilium.py",
        description=f"《{C.GAME_TITLE}》PC/移动端热更资产整合还原与 MasterData/Lua 导出工具",
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )
    sub = parser.add_subparsers(dest="command", metavar="<子命令>", title="子命令", required=True)

    sub.add_parser("status", parents=[shared], help="查看服务端最新版本、资产清单与本地导出统计")

    p_assets = sub.add_parser(
        "assets", parents=[shared], help="同步热更资产并解密 AssetBundle、解压 .gf 到 Assets/"
    )
    p_assets.add_argument("--only-bundles", action="store_true", help="仅同步并解密 .bundle 文件")
    p_assets.add_argument("--only-gf", action="store_true", help="仅同步并解压 .gf 媒体压缩包")
    p_assets.add_argument("--no-decrypt", action="store_true", help="不对 .bundle 执行 XOR 解密")

    p_master = sub.add_parser(
        "masterdata",
        parents=[shared],
        help="导出数据表 JSON、解密反编译 Lua、提取热更 DLL 与行为树到 MasterData/",
    )
    p_master.add_argument("--skip-tables", action="store_true", help="跳过静态数据表导出")
    p_master.add_argument("--skip-lua", action="store_true", help="跳过 Lua 解密与反编译")
    p_master.add_argument("--skip-codes", action="store_true", help="跳过 Codes.zip 与 BT.zip 提取")
    p_master.add_argument("--skip-decompile", action="store_true", help="跳过使用 ilspycmd 反编译 Codes/*.dll")
    p_master.add_argument("--ref-dir", default=None, help=f"ilspycmd -r 依赖目录（不反编译），默认 {C.REFERENCE_DIR}")
    p_master.add_argument("--with-catalog", action="store_true", help="同时解析 catalog_main_*.bin 为 JSON")

    sub.add_parser("tables", parents=[shared], help="仅导出静态数据表为 indent=2 JSON 到 MasterData/Tables/")
    sub.add_parser("lua", parents=[shared], help="仅解密并用 unluac 反编译 Lua 到 MasterData/Lua/")
    p_dll = sub.add_parser("dll", parents=[shared], help="使用 ilspycmd -r 反编译 MasterData/Codes/*.dll 为 .cs 到 MasterData/Hotfix/")
    p_dll.add_argument("--ref-dir", default=None, help=f"ilspycmd -r 依赖目录（不反编译），默认 {C.REFERENCE_DIR}")
    sub.add_parser("catalog", parents=[shared], help="下载并用 UnityCatalogReader 解析 Addressables Catalog")

    p_paint = sub.add_parser(
        "painting",
        parents=[shared],
        help="立绘模式：从数据表与 Catalog 匹配角色/皮肤立绘，按需下载并导出 PNG 到 Painting/",
    )
    p_paint.add_argument(
        "--kinds",
        default=",".join(Painting.DEFAULT_PAINTING_KINDS),
        help="立绘变体（当前仅启用 whole，默认 whole）",
    )
    p_paint.add_argument(
        "--no-download",
        action="store_true",
        help="仅从本地已有 Assets/Bundles/ 提取，不自动下载缺失的立绘 Bundle",
    )

    p_all = sub.add_parser("all", parents=[shared], help="依次执行 masterdata 与 assets 完整流程")
    p_all.add_argument("--only-bundles", action="store_true", help="assets 阶段：仅同步 .bundle")
    p_all.add_argument("--only-gf", action="store_true", help="assets 阶段：仅同步 .gf")
    p_all.add_argument("--no-decrypt", action="store_true", help="assets 阶段：不对 .bundle 解密")
    p_all.add_argument("--skip-tables", action="store_true", help="masterdata 阶段：跳过数据表")
    p_all.add_argument("--skip-lua", action="store_true", help="masterdata 阶段：跳过 Lua")
    p_all.add_argument("--skip-codes", action="store_true", help="masterdata 阶段：跳过 Codes/BT")
    p_all.add_argument("--skip-decompile", action="store_true", help="masterdata 阶段：跳过 ilspycmd 反编译")
    p_all.add_argument("--ref-dir", default=None, help=f"ilspycmd -r 依赖目录（不反编译），默认 {C.REFERENCE_DIR}")
    p_all.add_argument("--with-catalog", action="store_true", help="masterdata 阶段：同时导出 Catalog JSON")

    return parser


def main(argv: list[str] | None = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    handlers = {
        "status": cmd_status,
        "assets": cmd_assets,
        "tables": cmd_tables,
        "lua": cmd_lua,
        "dll": cmd_dll,
        "catalog": cmd_catalog,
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
