from __future__ import annotations

import argparse
import json
import time
from pathlib import Path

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
from rich.table import Table

from FireControlBundle import ASSEMBLY_PATH_MARKER, CONFIG_PATH_MARKER, DATA_DIR, LANGUAGE_PATH_MARKER, BundleManager
from FireControlConfig import LubanSchema, export_languages, export_tables
from FireControlDll import decompile_directory, extract_assemblies

GAME_TITLE = "少女前线：火力控制"
SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
MASTER_DIR = SCRIPT_DIR / "MasterData"
TABLES_DIR = MASTER_DIR / "Tables"
LANGUAGE_DIR = MASTER_DIR / "Language"
DLL_DIR = MASTER_DIR / "Dll"
ASSEMBLY_DIR = DLL_DIR / "Assemblies"
HOTFIX_DIR = MASTER_DIR / "Hotfix"
REFERENCE_DIR = SCRIPT_DIR / "dll"
DEFAULT_JOBS = 8

console = Console()


def make_manager(args: argparse.Namespace) -> BundleManager:
    return BundleManager(SCRIPT_DIR, ASSETS_DIR, MASTER_DIR, console=console)


def progress_bar():
    return Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=console,
    )


def ensure_decrypted(manager: BundleManager, force: bool = False) -> None:
    if force or not manager.has_bundles():
        console.print("[cyan]正在解密 AssetBundle...[/cyan]")
        with progress_bar() as progress:
            stats = manager.decrypt_all(force=force, progress=progress)
        console.print(
            f"[green]解密完成:[/green] 写入 {stats['ok']}  跳过 {stats['skip']}  失败 {stats['fail']}"
        )


def ensure_decompiled(args: argparse.Namespace, manager: BundleManager, force: bool = False) -> None:
    if not force and (HOTFIX_DIR / "Luban").is_dir():
        return
    ensure_decrypted(manager)
    bundle = manager.locate_bundle(ASSEMBLY_PATH_MARKER)
    extract_assemblies(bundle, ASSEMBLY_DIR, console=console)
    ok, fail = decompile_directory(
        ASSEMBLY_DIR, HOTFIX_DIR, reference_dir=REFERENCE_DIR, force=force, console=console
    )
    console.print(f"[green]程序集反编译:[/green] 成功 {ok}  失败 {fail} → {HOTFIX_DIR}")


def cmd_status(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》本地状态 ===[/bold cyan]\n")
    manager = make_manager(args)
    data_dir = SCRIPT_DIR / DATA_DIR
    source = len(list(data_dir.glob("*.ab"))) if data_dir.is_dir() else 0
    decrypted = len(manager.bundle_files())
    staged = len(list(manager.output_dir.glob("*.ab"))) if manager.output_dir.exists() else 0
    console.print(f"[green]✓ 源数据目录:[/green] {data_dir} ({source} 个加密包)")
    console.print(f"[green]✓ 解密包总数:[/green] {decrypted}（未改名 {staged}，已按逻辑路径改名 {decrypted - staged}）")
    console.print(f"[green]✓ XOR 密钥:[/green] {manager.key.decode('latin-1')[:24]}... ({len(manager.key)} 字节)")

    def count(path: Path, pattern: str) -> int:
        return len(list(path.rglob(pattern))) if path.exists() else 0

    mapping = {}
    if manager.paths_file.exists():
        try:
            mapping = json.loads(manager.paths_file.read_text(encoding="utf-8"))
        except Exception:  # noqa: BLE001
            mapping = {}
    table = Table(title="本地导出结果")
    table.add_column("目录", style="cyan")
    table.add_column("数量", style="magenta", justify="right")
    table.add_row("已解密 AssetBundle", f"{decrypted}（已改名 {decrypted - staged} / 暂存 {staged}）")
    table.add_row(
        "MasterData/AssetPaths.json",
        f"{len(mapping)} 包 / {sum(len(v) for v in mapping.values())} 条" if mapping else "无",
    )
    table.add_row("MasterData/Tables/", str(count(TABLES_DIR, "*.json")))
    table.add_row("MasterData/Language/", str(count(LANGUAGE_DIR, "*.json")))
    table.add_row("MasterData/Dll/Assemblies/", str(count(ASSEMBLY_DIR, "*.dll")))
    table.add_row("MasterData/Hotfix/", f"{count(HOTFIX_DIR, '*.cs')} 个 .cs")
    console.print(table)
    return 0


def cmd_decrypt(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 解密 AssetBundle 到 {ASSETS_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    started = time.time()
    with progress_bar() as progress:
        stats = manager.decrypt_all(force=getattr(args, "force", False), progress=progress)
    console.print(
        f"[bold green]解密完成:[/bold green] 写入 {stats['ok']}  跳过 {stats['skip']}  失败 {stats['fail']}  "
        f"耗时 {time.time() - started:.1f}s → {manager.output_dir}"
    )
    return 0 if stats["fail"] == 0 else 1


def cmd_paths(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 还原 AssetBundle 逻辑路径 → {ASSETS_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    ensure_decrypted(manager, force=getattr(args, "force", False))
    started = time.time()
    if getattr(args, "mapping_only", False):
        mapping = manager.scan_asset_paths(force=getattr(args, "force", False))
    else:
        # 改名需要当前真实分布，先强制重扫一次
        manager.scan_asset_paths(force=True)
        stats = manager.rename_bundles(force=getattr(args, "force", False))
        mapping = manager.scan_asset_paths(force=False)
        console.print(
            f"[green]包重命名:[/green] 改名 {stats['renamed']}  跳过 {stats['skip']}  同名冲突处理 {stats['conflict']}"
        )
    total = sum(len(paths) for paths in mapping.values())
    console.print(
        f"[bold green]逻辑路径还原完成:[/bold green] {len(mapping)} 个包 / {total} 个资产路径  "
        f"耗时 {time.time() - started:.1f}s"
    )
    console.print(f"  → {manager.paths_file}\n  → {manager.index_file}\n  → {manager.rename_file}")
    return 0


def cmd_tables(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 解析 Luban 配置表 → {TABLES_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    force = getattr(args, "force", False)
    ensure_decompiled(args, manager, force=force)
    schema_dirs = [p for p in sorted(HOTFIX_DIR.iterdir()) if p.is_dir()] if HOTFIX_DIR.is_dir() else []
    schema = LubanSchema.from_directories(schema_dirs)
    console.print(f"[green]表结构:[/green] {len(schema.tables)} 张表 / {len(schema.records)} 个记录类")
    ensure_decrypted(manager)
    bundle = manager.locate_bundle(CONFIG_PATH_MARKER)
    with progress_bar() as progress:
        ok, skip, fail = export_tables(
            bundle_path=bundle,
            schema=schema,
            output_dir=TABLES_DIR,
            force=force,
            console=console,
            progress=progress,
        )
    console.print(f"[bold green]配置表导出完成:[/bold green] 成功 {ok}  跳过 {skip}  失败 {fail} → {TABLES_DIR}")

    try:
        language_bundle = manager.locate_bundle(LANGUAGE_PATH_MARKER)
    except FileNotFoundError:
        language_bundle = None
    if language_bundle is not None:
        lang_ok, lang_skip, lang_fail = export_languages(
            bundle_path=language_bundle, output_dir=LANGUAGE_DIR, force=force, console=console
        )
        console.print(
            f"[bold green]语言表导出完成:[/bold green] 成功 {lang_ok}  跳过 {lang_skip}  失败 {lang_fail} → {LANGUAGE_DIR}"
        )
        fail += lang_fail
    return 0 if fail == 0 else 1


def cmd_dll(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 提取程序集并反编译 → {HOTFIX_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    ensure_decrypted(manager)
    force = getattr(args, "force", False)
    bundle = manager.locate_bundle(ASSEMBLY_PATH_MARKER)
    extract_assemblies(bundle, ASSEMBLY_DIR, console=console)
    ok, fail = decompile_directory(
        ASSEMBLY_DIR, HOTFIX_DIR, reference_dir=REFERENCE_DIR, force=force, console=console
    )
    console.print(f"[bold green]程序集反编译完成:[/bold green] 成功 {ok}  失败 {fail} → {HOTFIX_DIR}")
    return 0 if fail == 0 else 1


def cmd_all(args: argparse.Namespace) -> int:
    console.print("[bold green]=== 执行全量流程 (decrypt → paths → dll → tables) ===[/bold green]")
    codes = [cmd_decrypt(args), cmd_paths(args), cmd_dll(args), cmd_tables(args)]
    return 0 if all(code == 0 for code in codes) else 1


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument("--force", action="store_true", help="忽略本地已有结果强制重做")
    parser = argparse.ArgumentParser(
        description=f"《{GAME_TITLE}》资源解密、逻辑路径还原、配置表导出与程序集反编译工具链",
        parents=[shared],
    )
    sub = parser.add_subparsers(dest="command")
    sub.add_parser("status", parents=[shared], help="查看本地数据与导出状态")
    sub.add_parser("decrypt", parents=[shared], help="解密 OuterPackage/APK 内的 AssetBundle 到 Assets/")
    p_paths = sub.add_parser("paths", parents=[shared], help="按资产逻辑路径重命名/摆放 AssetBundle，并输出映射")
    p_paths.add_argument("--mapping-only", action="store_true", help="只生成映射，不移动/重命名包文件")
    sub.add_parser("tables", parents=[shared], help="解析 Luban 配置表为 indent=2 的 JSON")
    sub.add_parser("dll", parents=[shared], help="提取 assemblies 包中的程序集并用 ilspycmd 反编译")
    sub.add_parser("all", parents=[shared], help="依次执行 decrypt、paths、dll、tables")
    return parser


def main() -> int:
    parser = build_parser()
    args = parser.parse_args()
    command = getattr(args, "command", None)
    if not command:
        parser.print_help()
        return 1
    handlers = {
        "status": cmd_status,
        "decrypt": cmd_decrypt,
        "paths": cmd_paths,
        "tables": cmd_tables,
        "dll": cmd_dll,
        "all": cmd_all,
    }
    return handlers[command](args)


if __name__ == "__main__":
    raise SystemExit(main())