from __future__ import annotations

import argparse
import json
import time
import zipfile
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

from EclipseAsset import AssetManager
from EclipseDll import AOT_BUNDLE, HOT_BUNDLE, decompile_assembly, decompile_directory, extract_assemblies
from EclipseManifest import manifest_to_json
from EclipseStory import ACTION_BUNDLE, STORY_DIR_PREFIX, StorySchema, export_stories, load_text_assets
from EclipseTable import CfgSchema, export_tables

GAME_TITLE = "灵魂潮汐：蚀月"
SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
MASTER_DIR = SCRIPT_DIR / "MasterData"
TABLES_DIR = MASTER_DIR / "Tables"
DLL_DIR = MASTER_DIR / "Dll"
HOTFIX_DIR = MASTER_DIR / "Hotfix"
AOT_DIR = MASTER_DIR / "Aot"
STORY_DIR = MASTER_DIR / "Story"
MANIFEST_DIR = MASTER_DIR / "Manifest"
REFERENCE_DIR = SCRIPT_DIR / "dll"
TABLE_BUNDLE = "bundles/res/11_tables.ab"
GAME_PLAY_ASSEMBLY = "IQIGameGamePlayAssembly"
DEFAULT_JOBS = 12

console = Console()


def find_default_apk() -> Path | None:
    for candidate in sorted(SCRIPT_DIR.glob("*.apk")):
        return candidate
    return None


def resolve_apk(args: argparse.Namespace) -> Path | None:
    if getattr(args, "apk", None):
        candidate = Path(args.apk)
        if not candidate.is_absolute():
            candidate = SCRIPT_DIR / candidate
        return candidate if candidate.exists() else None
    return find_default_apk()


def make_manager(args: argparse.Namespace) -> AssetManager:
    return AssetManager(
        assets_dir=ASSETS_DIR,
        apk_path=resolve_apk(args),
        cache_dir=MANIFEST_DIR,
        console=console,
    )


def remote_version(manager: AssetManager) -> str:
    version = manager.fetch_remote_version()
    res_version = str(version.get("resVersion") or "")
    if not res_version:
        raise RuntimeError("未能从 CDN 获取资源版本号")
    return res_version


def ensure_bundle(manager: AssetManager, rel_path: str, res_version: str, force: bool = False) -> Path:
    console.print(f"[cyan]正在准备资源[/cyan] {rel_path}")
    return manager.ensure_asset(rel_path, res_version, force=force)


def write_json(path: Path, payload) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(payload, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def cmd_status(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》客户端与热更状态 ===[/bold cyan]\n")

    apk_path = resolve_apk(args)
    if apk_path is not None:
        with zipfile.ZipFile(apk_path, "r") as archive:
            bundles = [name for name in archive.namelist() if name.startswith("assets/bundles/")]
        console.print(
            f"[green]✓ 本地 APK:[/green] {apk_path.name} "
            f"({apk_path.stat().st_size / 1024 ** 3:.2f} GB, 内置 AssetBundle {len(bundles)} 个)"
        )
    else:
        console.print("[yellow]! 本地 APK: 未找到[/yellow]")

    manager = make_manager(args)
    try:
        version = manager.fetch_remote_version()
        res_version = str(version.get("resVersion") or "")
        console.print(
            f"[green]✓ CDN 版本:[/green] appVersion={version.get('appVersion')}  resVersion={res_version}"
        )
        _, entries = manager.fetch_remote_manifest(res_version)
        total = sum(item.size for item in entries)
        builtin = manager.load_builtin_manifest()
        reuse = sum(1 for item in entries if item.path in builtin and builtin[item.path].md5.lower() == item.md5.lower())
        missing = sum(
            item.size for item in entries
            if not (item.path in builtin and builtin[item.path].md5.lower() == item.md5.lower())
        )
        console.print(
            f"[green]✓ 热更清单:[/green] {len(entries)} 个文件, 共 {total / 1024 ** 3:.2f} GB "
            f"(可复用 APK {reuse} 个, 需下载 {missing / 1024 ** 3:.2f} GB)"
        )
    except Exception as ex:  # noqa: BLE001 - 状态命令需要容纳网络异常
        console.print(f"[yellow]! CDN 状态获取失败:[/yellow] {type(ex).__name__}: {ex}")

    def dir_stats(path: Path, pattern: str = "*") -> tuple[int, int]:
        if not path.exists():
            return 0, 0
        files = [item for item in path.rglob(pattern) if item.is_file()]
        return len(files), sum(item.stat().st_size for item in files)

    assets_count, assets_size = dir_stats(ASSETS_DIR)
    tables_count, tables_size = dir_stats(TABLES_DIR, "*.json")
    story_count, story_size = dir_stats(STORY_DIR, "*.json")
    hotfix_count, _ = dir_stats(HOTFIX_DIR, "*.cs")
    aot_count, _ = dir_stats(AOT_DIR, "*.cs")

    table = Table(title="本地导出结果")
    table.add_column("目录", style="cyan")
    table.add_column("数量", style="magenta", justify="right")
    table.add_column("大小", style="green", justify="right")
    table.add_row("Assets/", str(assets_count), f"{assets_size / 1024 ** 3:.2f} GB")
    table.add_row("MasterData/Tables/", str(tables_count), f"{tables_size / 1024 ** 2:.1f} MB")
    table.add_row("MasterData/Story/", str(story_count), f"{story_size / 1024 ** 2:.1f} MB")
    table.add_row("MasterData/Hotfix/", f"{hotfix_count} 个 .cs", "-")
    table.add_row("MasterData/Aot/", f"{aot_count} 个 .cs", "-")
    console.print(table)
    return 0


def cmd_assets(args: argparse.Namespace) -> int:
    jobs = getattr(args, "jobs", DEFAULT_JOBS)
    force = getattr(args, "force", False)
    verify = getattr(args, "verify", False)
    limit = getattr(args, "limit", 0)
    skip_media = getattr(args, "skip_media", False)
    allow_apk = not getattr(args, "skip_apk", False)

    console.print(f"[bold cyan]=== 开始整合 APK 与热更资产到 {ASSETS_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    res_version = remote_version(manager)
    _, entries = manager.fetch_remote_manifest(res_version)
    console.print(
        f"[cyan]热更清单:[/cyan] {len(entries)} 个文件, 共 {sum(item.size for item in entries) / 1024 ** 3:.2f} GB"
    )
    write_json(MANIFEST_DIR / f"patch_manifest_{res_version}.json", manifest_to_json(res_version, entries))

    filter_fn = (lambda path: not path.startswith("Media/")) if skip_media else None
    started = time.time()
    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=console,
    ) as progress:
        stats = manager.sync(
            entries,
            res_version,
            jobs=jobs,
            force=force,
            verify=verify,
            limit=limit,
            allow_apk=allow_apk,
            progress=progress,
            filter_fn=filter_fn,
        )
    elapsed = time.time() - started
    console.print(
        f"[bold green]资产整合完成:[/bold green] APK 内置 {stats['apk']}  CDN 下载 {stats['download']}  "
        f"跳过 {stats['skip']}  失败 {stats['fail']}  耗时 {elapsed:.1f}s → {ASSETS_DIR}"
    )
    return 0 if stats["fail"] == 0 else 1


def ensure_gameplay_source(manager: AssetManager, res_version: str, force: bool = False) -> Path:
    """保证游戏逻辑程序集已解包并反编译，返回反编译输出目录。"""
    target = HOTFIX_DIR / GAME_PLAY_ASSEMBLY
    if not force and (target / "CfgTable").is_dir() and any((target / "CfgTable").glob("Cfg*.cs")):
        return target
    bundle = ensure_bundle(manager, HOT_BUNDLE, res_version, force=force)
    extract_assemblies(bundle, DLL_DIR / "Hot", console=console)
    if not decompile_assembly(
        DLL_DIR / "Hot" / f"{GAME_PLAY_ASSEMBLY}.dll",
        target,
        reference_dir=REFERENCE_DIR,
        force=force,
        console=console,
    ):
        raise RuntimeError("游戏逻辑程序集反编译失败，无法解析配置表与剧情结构")
    return target


def prepare_schema(manager: AssetManager, res_version: str, schema_arg: str | None) -> CfgSchema:
    if schema_arg:
        return CfgSchema.from_directory(Path(schema_arg))
    return CfgSchema.from_directory(ensure_gameplay_source(manager, res_version) / "CfgTable")


def cmd_tables(args: argparse.Namespace) -> int:
    force = getattr(args, "force", False)
    console.print(f"[bold cyan]=== 开始导出数据表到 {TABLES_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    res_version = remote_version(manager)
    table_path = ensure_bundle(manager, TABLE_BUNDLE, res_version, force=force)
    schema = prepare_schema(manager, res_version, getattr(args, "schema", None))

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        console=console,
    ) as progress:
        ok, skip, fail = export_tables(
            bundle_path=table_path,
            schema=schema,
            output_dir=TABLES_DIR,
            force=force,
            console=console,
            progress=progress,
        )
    console.print(
        f"[bold green]数据表导出完成:[/bold green] 成功 {ok}  跳过 {skip}  失败 {fail} → {TABLES_DIR}"
    )
    return 0 if fail == 0 else 1


def cmd_story(args: argparse.Namespace) -> int:
    force = getattr(args, "force", False)
    console.print(f"[bold cyan]=== 开始导出 AVG 剧情节点图到 {STORY_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    res_version = remote_version(manager)
    _, entries = manager.fetch_remote_manifest(res_version)
    story_entries = [
        item for item in entries
        if item.path.startswith(STORY_DIR_PREFIX + "/") and item.path.endswith(".ab")
    ]
    if not story_entries:
        console.print("[red]热更清单中未找到剧情资源[/red]")
        return 1
    console.print(f"[cyan]剧情资源包:[/cyan] {len(story_entries)} 个")

    bundle_paths = [ensure_bundle(manager, item.path, res_version, force=force) for item in story_entries]
    schema = StorySchema.from_directory(ensure_gameplay_source(manager, res_version))

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        console=console,
    ) as progress:
        ok, skip, fail = export_stories(
            bundle_paths=bundle_paths,
            schema=schema,
            output_dir=STORY_DIR,
            force=force,
            console=console,
            progress=progress,
        )

    action_bundle = ensure_bundle(manager, ACTION_BUNDLE, res_version, force=force)
    action_assets = load_text_assets(action_bundle)
    action_target = STORY_DIR / "StoryAction.json"
    if action_assets and (force or not action_target.exists()):
        actions = schema.read_action_table(next(iter(action_assets.values())))
        write_json(action_target, actions)
        console.print(f"[green]剧情行为表:[/green] {len(actions)} 条 → {action_target}")

    console.print(
        f"[bold green]剧情导出完成:[/bold green] 成功 {ok}  跳过 {skip}  失败 {fail} → {STORY_DIR}"
    )
    return 0 if fail == 0 else 1


def cmd_dll(args: argparse.Namespace) -> int:
    force = getattr(args, "force", False)
    aot_mode = getattr(args, "aot", "auto")
    console.print(f"[bold cyan]=== 开始提取并反编译程序集到 {MASTER_DIR} ===[/bold cyan]")
    manager = make_manager(args)
    res_version = remote_version(manager)

    hot_bundle = ensure_bundle(manager, HOT_BUNDLE, res_version, force=force)
    hot_dir = DLL_DIR / "Hot"
    extract_assemblies(hot_bundle, hot_dir, console=console)
    ok, fail = decompile_directory(
        hot_dir,
        HOTFIX_DIR,
        reference_dir=REFERENCE_DIR,
        force=force,
        only_game=False,
        console=console,
    )
    console.print(f"[green]热更程序集反编译:[/green] 成功 {ok}  失败 {fail} → {HOTFIX_DIR}")

    if aot_mode != "none":
        aot_bundle = ensure_bundle(manager, AOT_BUNDLE, res_version, force=force)
        aot_dir = DLL_DIR / "Aot"
        extract_assemblies(aot_bundle, aot_dir, console=console)
        aot_ok, aot_fail = decompile_directory(
            aot_dir,
            AOT_DIR,
            reference_dir=REFERENCE_DIR,
            force=force,
            only_game=(aot_mode == "auto"),
            console=console,
        )
        console.print(f"[green]AOT 程序集反编译:[/green] 成功 {aot_ok}  失败 {aot_fail} → {AOT_DIR}")
        fail += aot_fail
    return 0 if fail == 0 else 1


def cmd_all(args: argparse.Namespace) -> int:
    console.print("[bold green]=== 执行全量导出流程 (assets → tables → dll) ===[/bold green]")
    codes = [cmd_assets(args), cmd_tables(args), cmd_story(args), cmd_dll(args)]
    return 0 if all(code == 0 for code in codes) else 1


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument("--apk", help="APK 文件路径，默认自动匹配项目目录下的 *.apk")
    shared.add_argument("--jobs", type=int, default=DEFAULT_JOBS, help=f"并行下载线程数，默认 {DEFAULT_JOBS}")
    shared.add_argument("--force", action="store_true", help="忽略本地已有文件强制重新处理")

    parser = argparse.ArgumentParser(
        description=f"《{GAME_TITLE}》资源整合、数据表 / AVG 剧情导出与程序集反编译工具链",
        parents=[shared],
    )
    sub = parser.add_subparsers(dest="command")

    sub.add_parser("status", parents=[shared], help="查看 APK、CDN 版本与本地导出状态")

    p_assets = sub.add_parser("assets", parents=[shared], help="整合 APK 内置资产与 CDN 热更资产到 Assets/")
    p_assets.add_argument("--skip-apk", action="store_true", help="不从 APK 复用文件，全部走 CDN 下载")
    p_assets.add_argument("--skip-media", action="store_true", help="跳过 Media/ 下的音频与视频")
    p_assets.add_argument("--limit", type=int, default=0, help="限制单次处理的文件数量（0 为不限制）")
    p_assets.add_argument("--verify", action="store_true", help="对本地已有文件重新做 md5 校验")

    p_tables = sub.add_parser("tables", parents=[shared], help="导出 11_tables.ab 中的数据表为 indent=2 的 JSON")
    p_tables.add_argument(
        "--schema",
        help="自定义 CfgTable 反编译目录，默认使用 MasterData/Hotfix/IQIGameGamePlayAssembly/CfgTable",
    )

    sub.add_parser("story", parents=[shared], help="解析 12_modulecfg/story 下的 AVG 剧情节点图为 JSON")

    p_dll = sub.add_parser("dll", parents=[shared], help="提取 10_dlls.ab、aotmetadata.ab 并用 ilspycmd 反编译")
    p_dll.add_argument(
        "--aot",
        choices=["auto", "all", "none"],
        default="auto",
        help="AOT 程序集反编译范围: auto=仅游戏程序集, all=全部, none=跳过 (默认 auto)",
    )

    p_all = sub.add_parser("all", parents=[shared], help="依次执行 assets、tables、story、dll")
    p_all.add_argument("--skip-apk", action="store_true", help="不从 APK 复用文件")
    p_all.add_argument("--skip-media", action="store_true", help="跳过 Media/ 下的音频与视频")
    p_all.add_argument("--limit", type=int, default=0, help="限制单次处理的文件数量")
    p_all.add_argument("--verify", action="store_true", help="对本地已有文件重新做 md5 校验")
    p_all.add_argument("--schema", help="自定义 CfgTable 反编译目录")
    p_all.add_argument("--aot", choices=["auto", "all", "none"], default="auto", help="AOT 程序集反编译范围")
    return parser


def main() -> int:
    parser = build_parser()
    args = parser.parse_args()
    command = getattr(args, "command", None)
    if not command:
        parser.print_help()
        return 1
    if command == "status":
        return cmd_status(args)
    if command == "assets":
        return cmd_assets(args)
    if command == "tables":
        return cmd_tables(args)
    if command == "story":
        return cmd_story(args)
    if command == "dll":
        return cmd_dll(args)
    if command == "all":
        return cmd_all(args)
    parser.error(f"未知子命令: {command}")
    return 2


if __name__ == "__main__":
    raise SystemExit(main())