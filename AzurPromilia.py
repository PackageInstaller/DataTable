#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《蓝色星原：旅谣》（Azur Promilia）资源还原与数据提取主入口（公测 OBT 版）。

子命令：
  catalog    - 查看公测 Package 清单信息
  masterdata - 一键提取全部配置表、脚本、行为树、热更 C# 与 Schema 至 MasterData/
  assets     - 下载/热更并解密 Unity 资产至 Assets/
  decrypt    - 对本地已下载的 Bundle / 元数据 / CDPH 文件就地解密
  all        - 默认完整流程（masterdata + assets）
"""
from __future__ import annotations

import argparse
import queue
import threading
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Dict, List, Optional, Tuple

import requests
from rich.console import Console
from rich.progress import (
    BarColumn,
    DownloadColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)
from rich.table import Table

import AzurPromiliaCatalog as Catalog
import AzurPromiliaDecrypt as Decrypt
import AzurPromiliaMasterData as MasterData
import AzurPromiliaSchema as Schema

GAME_TITLE = "蓝色星原：旅谣 / Azur Promilia (公测 OBT)"
ROOT = Path(__file__).resolve().parent
ASSETS_DIR = ROOT / "Assets"
MASTER_DIR = ROOT / "MasterData"
MANIFEST_DIR = ROOT / "manifests"

# 公测 CDN 配置（支持 windows / android）
DEFAULT_PLATFORM = "windows"
DEFAULT_VERSION = "3217420"
CDN_BASE_TEMPLATE = "https://prod-patch-all-p3-cn.manjuu.com/project-3/chs/{platform}"

PACKAGES = [
    "raw_base_package",
    "raw_nostreaming_package",
    "raw_streaming_package",
    "default_package",
]

DEFAULT_JOBS = 16
DEFAULT_DECRYPT_JOBS = 4
TIMEOUT = 30

console = Console()
_tls = threading.local()


def get_session() -> requests.Session:
    sess = getattr(_tls, "session", None)
    if sess is None:
        sess = requests.Session()
        sess.headers.update({"User-Agent": "UnityPlayer/2022.3.21f1 (Windows)"})
        _tls.session = sess
    return sess


def get_cdn_base(args: argparse.Namespace) -> str:
    custom = getattr(args, "cdn", None)
    if custom:
        return custom.rstrip("/")
    platform = getattr(args, "platform", DEFAULT_PLATFORM) or DEFAULT_PLATFORM
    return CDN_BASE_TEMPLATE.format(platform=platform)


def ensure_manifests(
    args: argparse.Namespace,
    packages: Optional[List[str]] = None,
    resolve_paths: bool = True,
) -> Tuple[Dict[str, Catalog.ManifestInfo], Optional[MasterData.VStringReader]]:
    """拉取并解析公测 Package 清单；若清单省略名称池，在内存中加载 VString 还原真实路径（不留二进制）。"""
    platform = getattr(args, "platform", DEFAULT_PLATFORM) or DEFAULT_PLATFORM
    version = getattr(args, "version", DEFAULT_VERSION) or DEFAULT_VERSION
    force_refresh = getattr(args, "refresh", False)
    cdn_base = get_cdn_base(args)

    pkg_list = list(packages or PACKAGES)
    if resolve_paths and "raw_base_package" not in pkg_list:
        pkg_list.insert(0, "raw_base_package")

    plat_manifest_dir = MANIFEST_DIR / platform
    plat_manifest_dir.mkdir(parents=True, exist_ok=True)
    results: Dict[str, Catalog.ManifestInfo] = {}

    for pkg in pkg_list:
        manifest_filename = f"00_{pkg}_{version}.bytes"
        local_path = plat_manifest_dir / manifest_filename
        url = f"{cdn_base}/{manifest_filename}"

        if force_refresh or not local_path.exists():
            console.print(f"拉取清单: {manifest_filename}")
            try:
                r = requests.get(url, timeout=TIMEOUT)
                if r.status_code == 200:
                    local_path.write_bytes(r.content)
                else:
                    console.print(f"清单失败 {r.status_code}: {url}")
                    continue
            except Exception as e:
                console.print(f"清单异常: {e}")
                continue

        results[pkg] = Catalog.load_manifest(local_path)

    vs_reader: Optional[MasterData.VStringReader] = None
    if resolve_paths and any(m.name_pool_omitted for m in results.values()):
        base_info = results.get("raw_base_package")
        if base_info:
            vs_bundle = base_info.find_vstring_bundle()
            if vs_bundle is not None:
                vs_reader = MasterData.load_vstring_in_memory(vs_bundle, cdn_base)
                if vs_reader is not None:
                    for info in results.values():
                        if info.name_pool_omitted:
                            info.resolve_vstring_paths(vs_reader)

    return results, vs_reader


def cmd_catalog(args: argparse.Namespace) -> None:
    """打印公测清单摘要信息。"""
    manifests, _ = ensure_manifests(args, resolve_paths=False)
    platform = getattr(args, "platform", DEFAULT_PLATFORM)
    table = Table(title=f"{GAME_TITLE} ({platform})")
    table.add_column("包名称", style="cyan")
    table.add_column("版本", justify="center")
    table.add_column("资产总数", justify="right")
    table.add_column("Bundle 数量", justify="right")
    table.add_column("PackRes 容器数", justify="right")
    table.add_column("名称池", justify="center")

    for pkg, info in manifests.items():
        table.add_row(
            pkg,
            info.package_version,
            f"{info.asset_count:,}",
            f"{info.bundle_count:,}",
            f"{info.pack_res_count:,}",
            "VString" if info.name_pool_omitted else "内嵌",
        )
    console.print(table)


def cmd_masterdata(args: argparse.Namespace) -> None:
    """一键解密并反序列化全量数据表、深度配置、任务、GM、剧情/UI/世界配置、行为树、Lua、热更 C# 与 Schema。"""
    cdn_base = get_cdn_base(args)
    manifests, vs_reader = ensure_manifests(
        args,
        packages=["raw_base_package", "raw_streaming_package", "raw_nostreaming_package", "default_package"],
    )
    force = getattr(args, "force", False)
    limit = getattr(args, "limit", 0)
    jobs = getattr(args, "jobs", DEFAULT_JOBS)

    # 1. 基础 MMap 与音频索引 (AzurConfig / SOData / SoundbanksInfo)
    base_info = manifests.get("raw_base_package")
    if base_info:
        out_cfg = MASTER_DIR / "Config"
        MasterData.extract_configs(base_info.bundles, cdn_base, out_cfg, force=force, vs=vs_reader)

    # 2. 总管业务表 table_data、任务系统 AST/Lua 与 GM 资产清单 (raw_streaming_package)
    streaming_info = manifests.get("raw_streaming_package")
    if streaming_info:
        out_cfg = MASTER_DIR / "Config"
        MasterData.extract_streaming_configs(
            streaming_info.bundles,
            cdn_base,
            out_cfg,
            limit=limit,
            force=force,
            max_workers=jobs,
            vs=vs_reader,
        )

    # 3. Lua 业务脚本、PB 协议与世界行为树 (raw_nostreaming_package)
    nostream_info = manifests.get("raw_nostreaming_package")
    if nostream_info:
        out_lua = MASTER_DIR / "Lua"
        lua_bundles = [
            b for b in nostream_info.bundles
            if (
                "/lua/" in b.bundle_name.lower()
                or b.bundle_name.lower().endswith(".lua.bytes")
                or b.bundle_name.lower().endswith("_lua_bytes")
                or "pb_bytes" in b.bundle_name.lower()
                or "/pb/" in b.bundle_name.lower()
            )
        ]
        MasterData.extract_and_decompile_lua(
            lua_bundles,
            cdn_base,
            out_lua,
            max_workers=jobs,
            limit=limit,
            force=force,
        )
        MasterData.extract_behavior_trees(
            nostream_info.bundles,
            cdn_base,
            MASTER_DIR / "BehaviorTree",
            limit=limit,
            force=force,
            max_workers=jobs,
        )

    # 4. 剧情对话 / 语音标记 / UI 时间轴 / 世界战斗 Lua (default_package)
    default_info = manifests.get("default_package")
    if default_info:
        MasterData.extract_default_json_configs(
            default_info.bundles,
            cdn_base,
            MASTER_DIR / "Config",
            limit=limit,
            force=force,
            max_workers=jobs,
        )

    # 5. HybridCLR 元数据版本文件 (*.mv) 与 CDPH 热更 DLL
    out_mv = MASTER_DIR / "MetaVersions"
    MasterData.extract_meta_versions(
        cdn_base,
        out_mv,
        force=force,
        base_bundles=base_info.bundles if base_info else None,
    )
    if base_info:
        MasterData.extract_hotfix_dlls(
            base_info.bundles,
            cdn_base,
            MASTER_DIR / "HotfixDlls",
            force=force,
        )

    # 6. 反编译热更 DLL（dll/ 仅作为 -r 引用目录，避免误反编译依赖 DLL）
    out_csharp = MASTER_DIR / "CSharp"
    MasterData.decompile_csharp_dlls(MASTER_DIR / "HotfixDlls", out_csharp, force=force, ref_dir=ROOT / "dll")

    # 7. 导出离线 Schema (.proto / ProtoContract / AzurConfig / SOData)
    Schema.export_all_schemas(ROOT, MASTER_DIR / "Schemas")


def is_bundle_complete(out_path: Path, b: Catalog.BundleInfo) -> bool:
    """检查本地是否已经完整下载并解密了该 Bundle。"""
    if not out_path.exists() or not out_path.is_file():
        return False
    sz = out_path.stat().st_size
    if sz <= 0:
        return False
    try:
        with open(out_path, 'rb') as fp:
            head = fp.read(64)
        if head.startswith(b'UnityFS'):
            idx = 12
            idx = head.find(b'\x00', idx) + 1
            idx = head.find(b'\x00', idx) + 1
            idx += 8 + 4 + 4
            if idx + 4 <= len(head):
                flags = int.from_bytes(head[idx : idx + 4], 'big')
                if flags & 0x700 != 0:
                    return False  # 仍包含 0x100 / 0x200 / 0x400 加密位，需解密
            return True
        return True
    except Exception:
        return False


def _decrypt_worker_job(args_tuple: Tuple[str, str, bool]) -> str:
    """子进程执行单个 Bundle 的 UnityPy 加载并重构打包。"""
    tmp_path_str, out_path_str, no_decrypt = args_tuple
    tmp_p = Path(tmp_path_str)
    out_p = Path(out_path_str)
    try:
        if no_decrypt:
            out_p.parent.mkdir(parents=True, exist_ok=True)
            tmp_p.replace(out_p)
            return "raw"
        res = Decrypt.decrypt_unitycn_file(tmp_p, out_p)
        if tmp_p.exists():
            try:
                tmp_p.unlink()
            except OSError:
                pass
        return res
    except Exception as e:
        if tmp_p.exists():
            tmp_p.replace(out_p)
        return f"err: {e}"


def cmd_assets(args: argparse.Namespace) -> None:
    """
    资产热更与全量下载：
    双轨道生产者-消费者架构，具备智能本地已有文件校验与增量热更能力。
    """
    cdn_base = get_cdn_base(args)
    target_pkg = getattr(args, "package", None) or "default_package"
    manifests, _ = ensure_manifests(args, packages=["raw_base_package", target_pkg])

    if target_pkg not in manifests:
        console.print(f"[red]未找到包: {target_pkg}，可选: {', '.join(manifests.keys())}[/red]")
        return

    info = manifests[target_pkg]
    bundles = info.bundles
    limit = getattr(args, "limit", 0)
    if limit > 0:
        bundles = bundles[:limit]

    force = getattr(args, "force", False)
    if not force:
        pending_bundles = []
        skipped_count = 0
        skipped_bytes = 0
        for b in bundles:
            out_path = ASSETS_DIR / b.relative_path
            if is_bundle_complete(out_path, b):
                skipped_count += 1
                skipped_bytes += b.file_size
            else:
                pending_bundles.append(b)

        if skipped_count > 0:
            console.print(f"跳过已存在: {skipped_count:,} ({skipped_bytes / (1024*1024):.1f} MB)")
        if not pending_bundles:
            console.print("资产已最新")
            return
        bundles = pending_bundles

    total_bytes = sum(b.file_size for b in bundles)
    console.print(f"资产下载 {target_pkg}: {len(bundles):,} ({total_bytes / (1024*1024):.1f} MB)")

    Decrypt.install_unitycn()

    decrypt_queue: queue.Queue = queue.Queue(maxsize=0)
    stop_token = object()
    no_decrypt = getattr(args, "no_decrypt", False)
    threads = getattr(args, "threads", DEFAULT_JOBS)
    dec_workers = getattr(args, "decrypt_workers", DEFAULT_DECRYPT_JOBS)

    with Progress(
        SpinnerColumn(),
        TextColumn("[bold]{task.description}"),
        BarColumn(),
        TransferSpeedColumn(),
        DownloadColumn(),
        TimeRemainingColumn(),
        console=console,
    ) as progress:
        task_down = progress.add_task("[bold blue]云端资产下载[/bold blue]", total=total_bytes)
        task_dec = progress.add_task("[bold green]标准重构解密[/bold green]", total=len(bundles))

        dec_futures = []

        def decrypt_consumer(executor: ProcessPoolExecutor):
            while True:
                item = decrypt_queue.get()
                if item is stop_token:
                    decrypt_queue.task_done()
                    break
                bundle_info, tmp_path = item
                out_path = ASSETS_DIR / bundle_info.relative_path
                out_path.parent.mkdir(parents=True, exist_ok=True)
                fut = executor.submit(_decrypt_worker_job, (str(tmp_path), str(out_path), no_decrypt))
                fut.add_done_callback(lambda _: progress.advance(task_dec, 1))
                dec_futures.append(fut)
                decrypt_queue.task_done()

        with ProcessPoolExecutor(max_workers=dec_workers) as dec_executor:
            dec_thread = threading.Thread(target=decrypt_consumer, args=(dec_executor,), daemon=True)
            dec_thread.start()

            def download_item(b: Catalog.BundleInfo):
                sess = get_session()
                url = f"{cdn_base}/{b.pack_res_name}"
                headers = {}
                if b.file_size > 0:
                    headers["Range"] = f"bytes={b.file_offset}-{b.file_offset + b.file_size - 1}"
                for _ in range(3):
                    try:
                        r = sess.get(url, headers=headers, timeout=TIMEOUT)
                        if r.status_code in (200, 206):
                            progress.advance(task_down, b.file_size)
                            out_path = ASSETS_DIR / b.relative_path
                            out_path.parent.mkdir(parents=True, exist_ok=True)
                            tmp_path = out_path.with_name(out_path.name + ".dl.tmp")
                            tmp_path.write_bytes(r.content)
                            decrypt_queue.put((b, tmp_path))
                            return True
                    except Exception:
                        pass
                return False

            with ThreadPoolExecutor(max_workers=threads) as pool:
                futures = [pool.submit(download_item, b) for b in bundles]
                for fut in as_completed(futures):
                    fut.result()

            decrypt_queue.put(stop_token)
            decrypt_queue.join()
            dec_thread.join()
            for fut in as_completed(dec_futures):
                fut.result()

    console.print(f"资产完成: {ASSETS_DIR}")


def cmd_decrypt(args: argparse.Namespace) -> None:
    """本地已有文件的解密子命令。"""
    target_path = Path(args.path)
    if not target_path.exists():
        console.print(f"路径不存在: {target_path}")
        return
    if target_path.is_file():
        files = [target_path]
    else:
        files = [p for p in target_path.rglob("*") if p.is_file()]

    for f in files:
        with open(f, "rb") as fp:
            head = fp.read(32)
        if head.startswith(b"UnityFS"):
            res = Decrypt.decrypt_unitycn_file(f, f)
            console.print(f"UnityCN ({res}): {f.name}")
        elif head.startswith(b"\xda\xfe\x57\x13"):
            dec = Decrypt.decrypt_codephil_vm(f.read_bytes())
            f.write_bytes(dec)
            console.print(f"CodePhil: {f.name}")
        elif head.startswith(b"CPMV"):
            dec = Decrypt.decrypt_meta_version(f.read_bytes())
            f.write_bytes(dec)
            console.print(f"CPMV: {f.name}")
        elif head.startswith(b"CDPH"):
            dec = Decrypt.decrypt_cdph_dll(f.read_bytes())
            f.write_bytes(dec)
            console.print(f"CDPH: {f.name}")


def cmd_all(args: argparse.Namespace) -> None:
    """默认执行完整流程：先提取 MasterData，再下载资产。"""
    cmd_masterdata(args)
    cmd_assets(args)


def build_parser() -> argparse.ArgumentParser:
    p = argparse.ArgumentParser(
        prog="AzurPromilia.py",
        description=f"{GAME_TITLE} 资源热更下载、解密与数据反编译工具",
    )
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument("--platform", choices=["windows", "android"], default=DEFAULT_PLATFORM, help=f"目标平台，默认 {DEFAULT_PLATFORM}")
    shared.add_argument("--version", default=DEFAULT_VERSION, help=f"公测清单版本号，默认 {DEFAULT_VERSION}")
    shared.add_argument("--cdn", default=None, help="自定义 CDN 根路径（覆盖默认平台地址）")
    shared.add_argument("--refresh", action="store_true", help="强制从 CDN 刷新清单")
    shared.add_argument("--force", "-f", action="store_true", help="强制重新下载并解密/反编译，忽略本地缓存")
    shared.add_argument("--jobs", "-j", type=int, default=DEFAULT_JOBS, help=f"并发处理进程/线程数，默认 {DEFAULT_JOBS}")

    sub = p.add_subparsers(dest="command", required=False)

    sub.add_parser("catalog", parents=[shared], help="查看公测 Package 清单信息")

    p_master = sub.add_parser("masterdata", parents=[shared], help="一键提取全部配置表、脚本、行为树、热更 C# 与 Schema")
    p_master.add_argument("--limit", type=int, default=0, help="限制提取/反编译文件数量（调试用）")

    p_assets = sub.add_parser("assets", parents=[shared], help="多线程下载并解密 Unity 资产到 Assets/")
    p_assets.add_argument("--package", choices=PACKAGES, default="default_package", help="指定下载的 Package，默认 default_package")
    p_assets.add_argument("--limit", type=int, default=0, help="限制下载数量（调试用）")
    p_assets.add_argument("--threads", type=int, default=DEFAULT_JOBS, help=f"网络下载线程数，默认 {DEFAULT_JOBS}")
    p_assets.add_argument("--decrypt-workers", "--dec-jobs", dest="decrypt_workers", type=int, default=DEFAULT_DECRYPT_JOBS, help=f"后台重构解密进程数，默认 {DEFAULT_DECRYPT_JOBS}")
    p_assets.add_argument("--no-decrypt", action="store_true", help="只下载，不执行解密")

    p_dec = sub.add_parser("decrypt", help="对本地已有文件/目录就地解密 (UnityCN / global-metadata / CPMV / CDPH)")
    p_dec.add_argument("path", help="待解密文件或目录路径")

    sub.add_parser("all", parents=[shared], help="完整执行 masterdata 与 assets")

    return p


def main() -> None:
    parser = build_parser()
    args = parser.parse_args()

    if not args.command or args.command == "all":
        cmd_all(args)
    elif args.command == "catalog":
        cmd_catalog(args)
    elif args.command == "masterdata":
        cmd_masterdata(args)
    elif args.command == "assets":
        cmd_assets(args)
    elif args.command == "decrypt":
        cmd_decrypt(args)


if __name__ == "__main__":
    main()
