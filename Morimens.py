#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《忘却前夜》（Morimens）多模块命令行主入口。

模块划分：
  MorimensCommon.py     - 公共常量、路径配置、Manifest 与进度条辅助
  MorimensDecrypt.py    - UnityCN 团结引擎解密、archive 解包与 LuaT0 纯离线解密
  MorimensAssets.py     - QZ CDN 清单查询与多线程边下边解同步流水线
  MorimensMasterData.py - LuaT0 批量离线解密导出 .luac 并经 unluac 反编译至 MasterData/
  MorimensPainting.py   - 觉醒体 / 时装 / 剧情立绘提取与数据表名称还原
"""

from __future__ import annotations

import argparse
import os
import sys
from concurrent.futures import ProcessPoolExecutor, as_completed
from pathlib import Path
from typing import List, Tuple

from rich.markup import escape
from rich.table import Table

from MorimensAssets import fetch_remote_index, run_assets
from MorimensCommon import (
    ASSETS_DIR,
    DEFAULT_CHANNEL,
    DEFAULT_DECRYPT_JOBS,
    DEFAULT_JOBS,
    DEFAULT_PLATFORM,
    GAME_TITLE,
    MASTER_DIR,
    PAINTING_DIR,
    console,
    is_luat0,
    load_manifest,
    write_bytes_atomic,
)
from MorimensDecrypt import (
    _decrypt_process_init,
    decrypt_unitycn,
    extract_luascript_archive,
    luat0_to_luac,
)
from MorimensMasterData import chunk_relpath, run_masterdata
from MorimensPainting import run_painting


def cmd_status(args: argparse.Namespace) -> int:
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》热更版本与本地导出状态 ===[/bold cyan]\n")
    info, file_list = fetch_remote_index(args.platform, args.channel)
    origin = info.get("origin") or {}
    cdns = info.get("_cdns") or []
    total_remote_cnt = sum(len(g.get("items") or []) for g in file_list)
    total_remote_sz = sum(
        int(it.get("size") or 0) for g in file_list for it in (g.get("items") or [])
    )

    mani = load_manifest(ASSETS_DIR / ".manifest.json")
    console.print(
        f"[green]✓ 目标平台:[/green] {args.platform}  [green]频道:[/green] {args.channel}"
    )
    console.print(
        f"[green]✓ 远程版本:[/green] [bold]{info.get('version')}[/bold]  "
        f"packKey={info.get('packKey') or args.platform}"
    )
    console.print(f"[green]✓ CDN 根路径:[/green] {cdns[0] if cdns else '-'}")
    console.print(
        f"[green]✓ 远程清单:[/green] 共 {total_remote_cnt} 个文件，"
        f"约 {total_remote_sz / 1024 ** 3:.2f} GiB  "
        f"(本地清单版本: {mani.get('version') or '无'})"
    )
    if origin.get("indexFile"):
        console.print(f"[green]✓ 清单文件:[/green] {origin.get('indexFile')}\n")

    def _count(path: Path, pattern: str) -> int:
        return sum(1 for p in path.rglob(pattern) if p.is_file()) if path.exists() else 0

    table = Table(title="本地导出统计")
    table.add_column("目录", style="cyan")
    table.add_column("数量", style="magenta", justify="right")
    table.add_row("Assets/ (.ab)", str(_count(ASSETS_DIR, "*.ab")))
    table.add_row("Assets/ (全部文件)", str(_count(ASSETS_DIR, "*")))
    table.add_row("MasterData/ (.lua)", str(_count(MASTER_DIR, "*.lua")))
    table.add_row("Painting/ (.png)", str(_count(PAINTING_DIR, "*.png")))
    console.print(table)
    return 0


def _decrypt_one_local(task: Tuple[str, str, str]) -> Tuple[str, str, str]:
    src_str, out_base_str, root_str = task
    src = Path(src_str)
    root = Path(root_str)
    out_base = Path(out_base_str) if out_base_str else None
    rel = src.name if src == root else src.relative_to(root).as_posix()

    try:
        if src.suffix.lower() == ".archive":
            items = extract_luascript_archive(src.read_bytes(), prefix="local/")
            target_dir = out_base if out_base else (src.parent / f"{src.stem}_extracted")
            for k, v in items.items():
                write_bytes_atomic(target_dir / k, v)
            return "ok", rel, f"archive ({len(items)} files)"
        with src.open("rb") as f:
            head = f.read(8)
        if head.startswith(b"UnityFS"):
            dst = (out_base / rel) if out_base else src
            res = decrypt_unitycn(src, dst, move_src=(dst == src))
            return "ok", rel, f"unitycn:{res}"
        if head[:6] == b"\x1bLuaT0":
            luac, insns, _ = luat0_to_luac(src.read_bytes(), rel)
            if out_base:
                dst = out_base / f"{chunk_relpath(rel)}.luac"
            else:
                dst = src.with_suffix(".luac")
            write_bytes_atomic(dst, luac)
            return "ok", rel, f"luat0→luac ({insns} insns)"
        return "skip", rel, "未识别格式"
    except Exception as exc:  # noqa: BLE001
        return "err", rel, str(exc)


def cmd_decrypt(args: argparse.Namespace) -> int:
    target = Path(args.path).expanduser().resolve()
    if not target.exists():
        raise FileNotFoundError(f"路径不存在: {target}")
    out_dir = Path(args.out).expanduser().resolve() if args.out else None
    jobs = args.jobs if args.jobs > 0 else max(1, os.cpu_count() or 1)

    if target.is_file():
        files = [target]
        root = target
    else:
        files = sorted(
            p
            for p in target.rglob("*")
            if p.is_file()
            and (
                p.suffix.lower() in (".ab", ".archive")
                or is_luat0(p)
            )
        )
        root = target

    if not files:
        console.print("[yellow]未发现可解密的 UnityFS / LuaT0 / archive 文件[/yellow]")
        return 0

    tasks = [(str(p), str(out_dir) if out_dir else "", str(root)) for p in files]
    ok = skip = err = 0
    if len(tasks) == 1 or jobs == 1:
        for t in tasks:
            st, rel, msg = _decrypt_one_local(t)
            if st == "ok":
                ok += 1
                console.print(f"  [green]✓[/green] {rel} ({msg})")
            elif st == "skip":
                skip += 1
            else:
                err += 1
                console.print(f"  [red]✗[/red] {rel}: {msg}")
    else:
        import multiprocessing

        ctx = multiprocessing.get_context("spawn")
        with ProcessPoolExecutor(
            max_workers=min(jobs, len(tasks)),
            mp_context=ctx,
            initializer=_decrypt_process_init,
        ) as pool:
            futs = [pool.submit(_decrypt_one_local, t) for t in tasks]
            for fut in as_completed(futs):
                st, rel, msg = fut.result()
                if st == "ok":
                    ok += 1
                elif st == "skip":
                    skip += 1
                else:
                    err += 1
                    console.print(f"  [red]✗[/red] {rel}: {msg}")

    console.print(f"[bold]解密完成[/bold] 成功={ok} 跳过={skip} 失败={err}")
    return 1 if err else 0


def cmd_all(args: argparse.Namespace) -> int:
    rc = run_assets(args)
    if rc:
        return rc
    # assets 阶段已同步脚本包，masterdata 阶段直接从本地 Assets/ 提取即可
    args.no_download = True
    args.dir = ""
    args.file = ""
    return run_masterdata(args)


def build_parser() -> argparse.ArgumentParser:
    p = argparse.ArgumentParser(
        prog="Morimens.py",
        description=(
            f"《{GAME_TITLE}》热更下载、UnityCN / LuaT0 离线解密与 MasterData / 立绘还原工具\n"
            "  status     查看远程 CDN 版本与本地 Assets / MasterData / Painting 统计\n"
            "  assets     多线程同步全量热更资产到 Assets/ 并实时解密 UnityCN\n"
            "  masterdata 离线解密 LuaT0 → .luac 并用 unluac 反编译到 MasterData/\n"
            "  painting   根据 MasterData 还原立绘命名到 Painting/\n"
            "  decrypt    对本地 UnityFS (.ab) / LuaT0 / .archive 执行离线解密\n"
            "  all        完整执行 assets → masterdata"
        ),
        formatter_class=argparse.RawDescriptionHelpFormatter,
    )

    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument(
        "--platform",
        choices=("windows", "android"),
        default=DEFAULT_PLATFORM,
        help=f"目标平台（windows=Steam，android=手机，默认 {DEFAULT_PLATFORM}）",
    )
    shared.add_argument("--channel", default=DEFAULT_CHANNEL, help=f"QZ 资源频道（默认 {DEFAULT_CHANNEL}）")
    shared.add_argument("--assets-dir", default="", help=f"Assets 目录，默认 {ASSETS_DIR}")
    shared.add_argument("--threads", type=int, default=DEFAULT_JOBS, help=f"下载线程数，默认 {DEFAULT_JOBS}")
    shared.add_argument(
        "--decrypt-threads",
        type=int,
        default=DEFAULT_DECRYPT_JOBS,
        help=f"UnityCN 并发解密进程数，默认 {DEFAULT_DECRYPT_JOBS}",
    )
    shared.add_argument("--fresh", action="store_true", help="忽略本地缓存/清单，强制重做")
    shared.add_argument("--limit", type=int, default=0, help="限制处理文件数量（调试用）")

    sub = p.add_subparsers(dest="command", required=False)

    sub.add_parser("status", parents=[shared], help="查看远程版本与本地导出状态")

    p_assets = sub.add_parser("assets", parents=[shared], help="同步热更资产并解密到 Assets/")
    p_assets.add_argument("--groups", default="", help="只下这些组，逗号分隔，如 Scripts,Lang_Text_CN")
    p_assets.add_argument("--skip-debug", action="store_true", help="排除 Debug 组")
    p_assets.add_argument("--no-decrypt", action="store_true", help="只下载，不执行 UnityCN 解密")

    p_master = sub.add_parser(
        "masterdata",
        parents=[shared],
        help="纯离线解密 LuaT0 并反编译到 MasterData/（默认自动拉取并提取脚本包）",
    )
    p_master.add_argument("file", nargs="?", default="", help="可选：单个 LuaT0 文件路径")
    p_master.add_argument("--dir", default="", help="本地 LuaT0 目录（传入则跳过资产包提取）")
    p_master.add_argument("--luac", default="", help="保存中间 .luac 文件的目标目录（默认使用临时目录）")
    p_master.add_argument("--master", default="", help=f"MasterData 输出目录，默认 {MASTER_DIR}")
    p_master.add_argument("--lua-dir", default="", help="从 Assets 提取的原始 LuaT0 保存目录（可选）")
    p_master.add_argument("--langs", default="", help="仅同步/提取指定语言（如 cn,en,jp），留空为全语言")
    p_master.add_argument("--skip-debug", action="store_true", help="排除 Debug 组（config_debug.ab）")
    p_master.add_argument("--no-download", action="store_true", help="仅使用本地已有 Assets/，不联网拉取")
    p_master.add_argument("--skip-lua", action="store_true", help="只解密生成 .luac，不调用 unluac")
    p_master.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"并发进程数，默认 {DEFAULT_JOBS}")
    p_master.add_argument("--jsonl", "--out", dest="jsonl", default="", help="可选：同时导出 Proto 结构 JSONL")
    p_master.add_argument("--so", default="", help=argparse.SUPPRESS)  # 兼容旧版 --so 参数

    p_paint = sub.add_parser(
        "painting",
        parents=[shared],
        help="立绘提取与数据表命名还原至 Painting/",
    )
    p_paint.add_argument("--src", "--portraits", dest="src", default="", help="本地已导出的立绘图片目录")
    p_paint.add_argument("--master", default="", help=f"MasterData 目录，默认 {MASTER_DIR}")
    p_paint.add_argument("--painting", default="", help=f"立绘输出目录，默认 {PAINTING_DIR}")
    p_paint.add_argument("--no-download", action="store_true", help="不自动同步缺失的立绘 .ab 包")

    p_dec = sub.add_parser("decrypt", help="对本地 UnityFS (.ab) / LuaT0 / .archive 离线解密")
    p_dec.add_argument("path", help="待解密文件或目录路径")
    p_dec.add_argument("--out", default="", help="输出目录（留空则 UnityFS 原地解密，LuaT0 同目录写 .luac）")
    p_dec.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"并发进程数，默认 {DEFAULT_JOBS}")

    p_all = sub.add_parser("all", parents=[shared], help="完整执行 assets 与 masterdata")
    p_all.add_argument("--groups", default="", help="assets 阶段：只下指定组")
    p_all.add_argument("--skip-debug", action="store_true", help="排除 Debug 组")
    p_all.add_argument("--no-decrypt", action="store_true", help="assets 阶段：只下载不解密")
    p_all.add_argument("--luac", default="", help="masterdata 阶段：保存 .luac 目录")
    p_all.add_argument("--master", default="", help=f"MasterData 输出目录，默认 {MASTER_DIR}")
    p_all.add_argument("--lua-dir", default="", help="保存提取出的原始 LuaT0 目录")
    p_all.add_argument("--langs", default="", help="限制导出语言")
    p_all.add_argument("--skip-lua", action="store_true", help="只解密导出 .luac")
    p_all.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"并发进程数，默认 {DEFAULT_JOBS}")
    p_all.add_argument("--jsonl", "--out", dest="jsonl", default="", help="导出 Proto JSONL")

    return p


def main(argv: List[str] | None = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    if not args.command:
        parser.print_help()
        return 0

    handlers = {
        "status": cmd_status,
        "assets": run_assets,
        "masterdata": run_masterdata,
        "painting": run_painting,
        "decrypt": cmd_decrypt,
        "all": cmd_all,
    }
    try:
        return handlers[args.command](args)
    except KeyboardInterrupt:
        console.print("\n[yellow]已中断[/yellow]")
        return 130
    except Exception as exc:  # noqa: BLE001
        console.print(f"[red]执行失败:[/red] {type(exc).__name__}: {escape(str(exc))}")
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
