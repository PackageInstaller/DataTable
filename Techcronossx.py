#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《テクロノス》（Techcronossx）多模块命令行主入口。

模块划分：
  TechcronossxCommon.py     - 公共常量、XorInPlace / HMAC-SHA256 与文件工具
  TechcronossxRpc.py        - 无鉴权 WebSocket MessagePack RPC 客户端（自动获取版本/Key/OB_KEYS）
  TechcronossxMasterData.py - all.ebin 下载、AES-CBC 解密、混淆表合并与按表拆分输出 MasterData/
  TechcronossxAssets.py     - Addressables catalog 解析与热更资源包增量下载
  UnityCatalogReader.py     - Unity Addressables 二进制/JSON Catalog 解析器
"""
from __future__ import annotations

import argparse
import json
import sys

from TechcronossxAssets import sync_assets
from TechcronossxCommon import (
    DEFAULT_ENV,
    DEFAULT_JOBS,
    DEFAULT_PLATFORM,
    DEFAULT_RETRIES,
    MASTER_STATE_FILE,
    ROOT_DIR,
    SUPPORTED_ENVS,
    SUPPORTED_PLATFORMS,
    assets_platform_dir,
    console,
    load_json_file,
    master_dir,
    mode_root,
    version_file_path,
)
from TechcronossxMasterData import sync_masterdata
from TechcronossxRpc import (
    fetch_app_version_json,
    fetch_master_version_info,
    load_version_file,
    save_version_file,
)


def cmd_version(args) -> int:
    """通过 WebSocket RPC 探测最新 MasterData 版本、DecryptKey 与全部 OB_KEYS，并同步写入 version.json。"""
    try:
        env = args.env
        info = fetch_master_version_info(
            proxy=args.proxy, retries=args.retries, env=env
        )
        app_info = None
        try:
            app_info = fetch_app_version_json(env=env)
        except Exception:
            pass

        ver_path = version_file_path(args.out, env=env)
        updated = save_version_file(ver_path, info, app_version=app_info)

        if args.json:
            payload = info.to_dict(app_version=app_info)
            payload["env"] = env
            print(json.dumps(payload, ensure_ascii=False, indent=2))
            return 0

        console.print(f"[bold cyan]Env[/bold cyan]:           {env}")
        console.print(f"[bold cyan]MasterVersion[/bold cyan]: {info.version}")
        console.print(f"[bold cyan]DecryptKey[/bold cyan]:    {info.decrypt_key}")
        console.print(f"[bold cyan]OB_KEYS[/bold cyan]:       {len(info.ob_keys)} 个")
        console.print(f"[bold cyan]ServerTime[/bold cyan]:    {info.server_time}")
        if app_info:
            console.print(
                f"[bold cyan]AppVersion[/bold cyan]:    target={app_info.get('targetVersion')} "
                f"review={app_info.get('reviewVersion')} "
                f"assetVersion={app_info.get('assetVersion')} "
                f"maintenance={app_info.get('maintenance')}"
            )
        status_txt = "已更新" if updated else "已是最新"
        console.print(f"[green]✔ {ver_path.name} {status_txt}[/green] -> {ver_path}")
        return 0
    except Exception as exc:  # noqa: BLE001
        console.print(f"[bold red]❌ 获取版本信息失败: {exc}[/bold red]")
        return 1


def cmd_masterdata(args) -> int:
    """数据表模式：自动通过 RPC 获取版本/密钥写入 version.json，并按表名拆分输出到 MasterData/<表名>.json。"""
    try:
        sync_masterdata(
            out_root=args.out,
            force=bool(args.force),
            retries=int(args.retries),
            proxy=args.proxy,
            indent=int(args.indent),
            use_local_version=bool(args.offline),
            env=args.env,
        )
        return 0
    except Exception as exc:  # noqa: BLE001
        console.print(f"[bold red]❌ MasterData 同步失败: {exc}[/bold red]")
        return 1


def cmd_assets(args) -> int:
    """热更资产模式：解析 Addressables catalog 并增量下载全部远端资源包。"""
    try:
        report = sync_assets(
            out_root=args.out,
            platform=args.platform,
            only=args.only,
            jobs=int(args.jobs),
            retries=int(args.retries),
            force=bool(args.force),
            verify=bool(args.verify),
            limit=int(args.limit),
            proxy=args.proxy,
            env=args.env,
        )
        return 1 if report["failed"] else 0
    except Exception as exc:  # noqa: BLE001
        console.print(f"[bold red]❌ 资产同步失败: {exc}[/bold red]")
        return 1


def cmd_status(args) -> int:
    """查看本地 version.json、MasterData 与 Assets 状态。"""
    env = args.env
    root = mode_root(args.out)
    ver_path = version_file_path(args.out, env=env)
    ver_info = load_version_file(ver_path)
    console.print(f"[bold cyan]\\[{env}][/bold cyan]")
    if ver_info is not None:
        console.print(
            f"  {ver_path.name}: version={ver_info.version}, OB_KEYS={len(ver_info.ob_keys)} 个 -> {ver_path}"
        )
    else:
        console.print(f"  {ver_path.name}: (无)")

    m_dir = master_dir(args.out, env=env)
    state = load_json_file(m_dir / MASTER_STATE_FILE)
    if m_dir.is_dir():
        n_tables = sum(1 for p in m_dir.glob("*.json") if not p.name.startswith("."))
        ver = state.get("version") or "未知"
        ob_cnt = state.get("ob_keys_count") or 0
        console.print(f"  {m_dir.name}: {n_tables} 张表 (version={ver}, OB_KEYS={ob_cnt}) -> {m_dir}")
    else:
        console.print(f"  {m_dir.name}: (无)")

    assets_root_name = "Assets" if env == DEFAULT_ENV else f"Assets_{env}"
    has_assets = False
    for plat in SUPPORTED_PLATFORMS:
        a_dir = assets_platform_dir(args.out, plat, env=env)
        if a_dir.is_dir():
            has_assets = True
            counts = []
            for sub in ("Bundle", "Video", "Audio", "Cri"):
                sd = a_dir / sub
                if sd.is_dir():
                    c = sum(1 for f in sd.iterdir() if f.is_file())
                    if c:
                        counts.append(f"{sub}={c}")
            total_f = sum(1 for f in a_dir.rglob("*") if f.is_file())
            detail = f" ({', '.join(counts)})" if counts else ""
            console.print(f"  {assets_root_name}/{plat}: {total_f} 个文件{detail} -> {a_dir}")
    if not has_assets:
        console.print(f"  {assets_root_name}: (无)")
    return 0


def build_parser() -> argparse.ArgumentParser:
    def _make_shared(suppress_defaults: bool) -> argparse.ArgumentParser:
        p = argparse.ArgumentParser(add_help=False)
        p.add_argument(
            "--env",
            default=argparse.SUPPRESS if suppress_defaults else DEFAULT_ENV,
            choices=SUPPORTED_ENVS,
            help=f"目标服务器环境：prod（正式服）/ review（送审服），默认 {DEFAULT_ENV}",
        )
        p.add_argument(
            "--out",
            default=argparse.SUPPRESS if suppress_defaults else ROOT_DIR,
            help="输出根目录（默认脚本所在目录）",
        )
        p.add_argument(
            "--retries",
            type=int,
            default=argparse.SUPPRESS if suppress_defaults else DEFAULT_RETRIES,
            help="失败重试次数",
        )
        p.add_argument(
            "--proxy",
            default=argparse.SUPPRESS if suppress_defaults else None,
            help="可选 HTTP/HTTPS 代理地址（默认优先直连）",
        )
        return p

    shared_root = _make_shared(suppress_defaults=False)
    shared = _make_shared(suppress_defaults=True)

    parser = argparse.ArgumentParser(
        description=(
            "《テクロノス》（Techcronossx）数据表与热更资产工具\n"
            "  masterdata 自动通过 RPC 获取版本/Key/OB_KEYS，下载解密并按表拆分到 MasterData/\n"
            "  assets     解析 Addressables catalog 并增量下载远端热更资源包到 Assets/\n"
            "  version    查询线上最新 MasterData 版本、DecryptKey 与 OB_KEYS\n"
            "  status     查看本地 MasterData 与 Assets 状态"
        ),
        formatter_class=argparse.RawDescriptionHelpFormatter,
        parents=[shared_root],
    )
    sub = parser.add_subparsers(dest="command")

    p_master = sub.add_parser(
        "masterdata",
        aliases=["data"],
        parents=[shared],
        help="自动获取最新版本号/Key/OB_KEYS 并拆分导出到 MasterData/<表名>.json",
    )
    p_master.add_argument("--force", action="store_true", help="忽略本地版本缓存强制重新导出")
    p_master.add_argument("--indent", type=int, default=2, help="输出 JSON 缩进空格数（默认 2）")
    p_master.add_argument(
        "--offline",
        action="store_true",
        help="不连接 RPC，直接读取本地 version.json 内的版本号/Key/OB_KEYS",
    )

    p_ver = sub.add_parser(
        "version",
        parents=[shared],
        help="直连 WebSocket RPC 查询最新版本号、DecryptKey 与 OB_KEYS",
    )
    p_ver.add_argument("--json", action="store_true", help="以 JSON 格式输出完整版本与 OB_KEYS")

    p_assets = sub.add_parser(
        "assets",
        parents=[shared],
        help="同步 Addressables 远端热更资源包（AssetBundle + CRI）",
    )
    p_assets.add_argument(
        "--platform",
        default=DEFAULT_PLATFORM,
        choices=SUPPORTED_PLATFORMS,
        help=f"目标平台（默认 {DEFAULT_PLATFORM}）",
    )
    p_assets.add_argument(
        "--only",
        default="all",
        choices=("all", "bundle", "cri"),
        help="筛选下载类别：all / bundle / cri（默认 all）",
    )
    p_assets.add_argument("--jobs", type=int, default=DEFAULT_JOBS, help="并发下载线程数")
    p_assets.add_argument("--limit", type=int, default=0, help="仅下载前 N 个文件（测试用）")
    p_assets.add_argument("--force", action="store_true", help="忽略本地已有文件强制重新下载")
    p_assets.add_argument("--verify", action="store_true", help="额外校验 UnityFS 资源包头")

    sub.add_parser("status", parents=[shared], help="查看本地 MasterData 与 Assets 状态")
    return parser


def main() -> int:
    parser = build_parser()
    args = parser.parse_args()
    if not args.command:
        parser.print_help()
        return 0

    handlers = {
        "masterdata": cmd_masterdata,
        "data": cmd_masterdata,
        "version": cmd_version,
        "assets": cmd_assets,
        "status": cmd_status,
    }
    return handlers[args.command](args)


if __name__ == "__main__":
    try:
        sys.exit(main())
    except KeyboardInterrupt:
        console.print("\n[yellow]已中断[/yellow]")
        sys.exit(130)
