from __future__ import annotations

import argparse
import sys
from pathlib import Path
from typing import List, Optional

from rich.table import Table

from FyorasSoulsAssets import (
    add_assets_arguments,
    inspect_remote_status,
    run_assets,
    run_restore,
)
from FyorasSoulsCommon import (
    ASSETS_DIR,
    DEFAULT_JOBS,
    DEFAULT_OS,
    DEFAULT_PLATFORM,
    GAME_TITLE,
    MAPS_DIR,
    MASTER_DIR,
    console,
    fmt_bytes,
    load_json_safe,
)
from FyorasSoulsMap import add_map_arguments, run_map
from FyorasSoulsMasterData import (
    add_masterdata_arguments,
    parse_cfg_entries,
    parse_json_combo,
    parse_table,
    raw_inflate,
    run_masterdata,
)

__all__ = [
    "raw_inflate",
    "parse_cfg_entries",
    "parse_json_combo",
    "parse_table",
    "main",
]


def cmd_status(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》热更版本与本地导出状态 ===[/bold cyan]\n")
    info = inspect_remote_status(
        os_name=args.os_name,
        platform=args.platform,
        include_manifests=not args.quick,
        include_respack=not args.quick,
    )
    console.print(f"[green]✓ 目标平台:[/green] {info['os']}/{info['platform']}")
    console.print(f"[green]✓ 入口配置:[/green] {info['config'].get('_config_url')}")
    console.print(f"[green]✓ 热更地址:[/green] {info['hot_url']}")
    if info["config"].get("serverList_url"):
        console.print(f"[green]✓ 区服列表:[/green] {info['config']['serverList_url']}")

    remote_tbl = Table(title="远端资源清单")
    remote_tbl.add_column("分组", style="cyan")
    remote_tbl.add_column("版本 / 指纹", style="green")
    remote_tbl.add_column("文件数", justify="right", style="magenta")
    remote_tbl.add_column("大小", justify="right", style="yellow")

    versions = info.get("versions") or {}
    projects = info.get("projects") or {}
    for g in ("build-in", "slm2pixels"):
        pinfo = projects.get(g)
        vinfo = versions.get(g) or {}
        ver = str((pinfo or {}).get("version") or vinfo.get("version") or vinfo.get("error") or "-")
        fcnt = f"{pinfo['files']:,}" if pinfo and "files" in pinfo else "-"
        fbytes = fmt_bytes(pinfo["bytes"]) if pinfo and "bytes" in pinfo else "-"
        remote_tbl.add_row(g, ver, fcnt, fbytes)

    px = versions.get("px-import") or {}
    remote_tbl.add_row(
        "px-import.zip",
        str(px.get("version") or px.get("error") or "-"),
        "~30,123",
        fmt_bytes(int(px.get("zip_file_bytes") or 0)) if px.get("zip_file_bytes") else "-",
    )

    rp = info.get("respack")
    if isinstance(rp, dict) and "volumes" in rp:
        remote_tbl.add_row(
            f"respack ({len(rp['volumes'])} vols)",
            str(rp.get("generatedAt") or "-"),
            f"{int(rp.get('totalFiles') or 0):,}",
            fmt_bytes(int(rp.get("totalBytes") or 0)),
        )
    console.print(remote_tbl)

    mani = load_json_safe(ASSETS_DIR / ".manifest.json", {})
    rp_state = load_json_safe(ASSETS_DIR / ".respack_state.json", {})
    md_state = load_json_safe(MASTER_DIR / ".masterdata_state.json", {})

    def _count(path: Path, pattern: str) -> int:
        return sum(1 for p in path.rglob(pattern) if p.is_file() and not p.name.startswith(".")) if path.exists() else 0

    local_tbl = Table(title="本地同步与导出统计")
    local_tbl.add_column("目录 / 项", style="cyan")
    local_tbl.add_column("数量 / 状态", justify="right", style="magenta")
    local_tbl.add_row("Assets/ (全部文件)", f"{_count(ASSETS_DIR, '*'):,}")
    local_tbl.add_row("Assets/ 清单记录 version", str((mani.get("versions") or {}).get("build-in") or "无"))
    local_tbl.add_row("Assets/ FullResPack 已完成分卷", str(len((rp_state.get("done") or {}))))
    local_tbl.add_row("MasterData/config (*.json)", f"{_count(MASTER_DIR / 'config', '*.json'):,}")
    local_tbl.add_row("MasterData/cfg_skill (*.json)", f"{_count(MASTER_DIR / 'cfg_skill', '*.json'):,}")
    local_tbl.add_row("MasterData/language (*.json)", f"{_count(MASTER_DIR / 'language', '*.json'):,}")
    local_tbl.add_row("MasterData/mapJsons (*.json)", f"{_count(MASTER_DIR / 'mapJsons', '*.json'):,}")
    local_tbl.add_row("MasterData/manifests (*.json)", f"{_count(MASTER_DIR / 'manifests', '*.json'):,}")
    local_tbl.add_row("MasterData/ 清单版本", str(md_state.get("build_in_version") or "无"))
    local_tbl.add_row("Maps/regions (*.png)", f"{_count(MAPS_DIR / 'regions', '*.png'):,}")
    local_tbl.add_row("Maps/world (*.png)", f"{_count(MAPS_DIR / 'world', '*.png'):,}")
    console.print(local_tbl)
    return 0


def cmd_all(args: argparse.Namespace) -> int:
    rc = run_assets(args)
    if rc != 0:
        return rc
    return run_masterdata(args)


def build_parser() -> argparse.ArgumentParser:
    ap = argparse.ArgumentParser(
        prog="FyorasSouls.py",
        description=f"《{GAME_TITLE}》热更资产下载、Cocos 逻辑路径还原与 MasterData 解析工具",
    )
    sub = ap.add_subparsers(dest="command", title="子命令")

    p_status = sub.add_parser("status", help="查看远端版本/FullResPack 清单与本地统计")
    p_status.add_argument("--os", dest="os_name", default=DEFAULT_OS, help=f"平台系统 android/ios (默认 {DEFAULT_OS})")
    p_status.add_argument("--platform", default=DEFAULT_PLATFORM, help=f"渠道名 (默认 {DEFAULT_PLATFORM})")
    p_status.add_argument("--quick", action="store_true", help="仅拉取轻量 .version.manifest，跳过大清单统计")
    p_status.set_defaults(func=cmd_status)

    p_assets = sub.add_parser("assets", help="增量下载热更分组与 FullResPack，并还原逻辑路径到 Assets/")
    add_assets_arguments(p_assets)
    p_assets.set_defaults(func=run_assets)

    p_md = sub.add_parser("masterdata", help="拉取并解析配置表、技能脚本、多语言字典与地图 JSON 到 MasterData/")
    add_masterdata_arguments(p_md)
    p_md.set_defaults(func=run_masterdata)

    p_rest = sub.add_parser("restore", help="离线还原已解包的本地 Cocos Bundle 目录")
    p_rest.add_argument("target", help="包含 cc.config.json 的 bundle 目录或其父目录 (如 apk assets/assets)")
    p_rest.add_argument("-o", "--output", default=None, help="还原输出根目录 (默认 <bundle>_restored)")
    p_rest.set_defaults(func=run_restore)

    p_map = sub.add_parser("map", help="解码 ASTC 地图瓦片，拼接各区域 1:1 完整 PNG 与缩放总地图")
    add_map_arguments(p_map)
    p_map.set_defaults(func=run_map)

    p_all = sub.add_parser("all", help="依次执行 assets 与 masterdata")
    add_assets_arguments(p_all)
    p_all.add_argument("--no-maps", action="store_true", help="masterdata 阶段跳过 762 个 mapJsons 拉取")
    p_all.add_argument("--remote-config", action="store_true", help="masterdata 阶段额外拉取 legacy config.bin")
    p_all.add_argument("--keep-cleanup-row", action="store_true", help="保留 id == -1 的清理标记行")
    p_all.add_argument("--local_dirs", default=None, help=argparse.SUPPRESS)
    p_all.set_defaults(func=cmd_all, no_download=False)

    return ap


def main(argv: Optional[List[str]] = None) -> int:
    ap = build_parser()
    args = ap.parse_args(argv)
    if not getattr(args, "command", None):
        ap.print_help()
        return 0
    return int(args.func(args))


if __name__ == "__main__":
    sys.exit(main())
