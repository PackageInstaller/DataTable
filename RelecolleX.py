#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《リリコレX》（RelecolleX）多模块命令行主入口。

模块划分：
  RelecolleXCommon.py     - 公共常量、路径解析、HTTP 会话与原子文件工具
  RelecolleXCrypto.py     - EnvData.txt (ENV\\x01) HMAC-SHA512 校验、AES-256-CBC 解密与 FlatBuffer 解析
  RelecolleXAssets.py     - Addressables Catalog 解析、热更 Bundle 增量下载与逻辑路径还原
  RelecolleXMasterData.py - 静态配置表拆表、IL2CPP 静态数值表、预注册表与 Spine TextAsset 导出
  UnityCatalogReader.py   - Unity Addressables 二进制/JSON Catalog 解析器
"""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path
from typing import Any, Dict, List, Optional

from rich.table import Table

from RelecolleXAssets import add_assets_arguments, inspect_remote_status, sync_assets
from RelecolleXCommon import (
    ASSETS_DIR,
    DEFAULT_ENV_FILENAME,
    DEFAULT_PLATFORM,
    GAME_TITLE,
    MASTER_DIR,
    MASTER_STATE_FILE,
    SUPPORTED_PLATFORMS,
    console,
    fmt_bytes,
    load_json_file,
    master_dir,
    resolve_apk_path,
    resolve_input_file,
    write_json_atomic,
)
from RelecolleXCrypto import (
    decode_jwt_unverified,
    decrypt_env_data,
    extract_apk_text_assets,
    verify_env_tag,
)
from RelecolleXMasterData import add_masterdata_arguments, sync_masterdata


def cmd_env(args: argparse.Namespace) -> int:
    """解密 EnvData.txt（或 APK 内置 EnvData），输出 JSON 并写入 MasterData/EnvData.json。"""
    source_desc = None
    raw: Optional[bytes] = None

    env_path = resolve_input_file(DEFAULT_ENV_FILENAME, explicit_path=args.input)
    if env_path is not None:
        raw = env_path.read_bytes()
        source_desc = str(env_path)
    else:
        apk = resolve_apk_path(args.apk)
        if apk is not None:
            texts = extract_apk_text_assets(apk, target_names=("EnvData",))
            if "EnvData" in texts:
                raw = texts["EnvData"]
                source_desc = f"apk:{apk}:EnvData"

    if raw is None:
        console.print("[red]✗ 未找到 EnvData.txt，且无法从 APK 提取 EnvData TextAsset。[/red]")
        return 1

    tag_ok = verify_env_tag(raw)
    data = decrypt_env_data(raw, verify_tag=not args.no_verify)

    out_path = Path(args.out_json).expanduser() if args.out_json else (master_dir(args.out) / "EnvData.json")
    write_json_atomic(out_path, data, indent=2)

    if args.json:
        print(json.dumps(data, ensure_ascii=False, indent=2))
        return 0

    console.print(f"[bold cyan]=== 《{GAME_TITLE}》EnvData.txt 解密结果 ===[/bold cyan]\n")
    console.print(f"[green]✓ 输入来源:[/green] {source_desc}")
    console.print(f"[green]✓ HMAC-SHA512 校验:[/green] {'通过' if tag_ok else '失败 (已跳过)'}")
    console.print(f"[green]✓ 输出文件:[/green] {out_path}\n")

    tbl = Table(title="Moana.Common.EnvData 字段明细")
    tbl.add_column("字段", style="cyan")
    tbl.add_column("值", style="green")
    for k, v in data.items():
        display = str(v) if v is not None else "[dim]null[/dim]"
        if k == "iap_token" and isinstance(v, str) and len(v) > 72 and not args.full_token:
            display = f"{v[:36]}...{v[-20:]} ({len(v)} chars)"
        tbl.add_row(k, display)
    console.print(tbl)

    if args.show_jwt and data.get("iap_token"):
        jwt_info = decode_jwt_unverified(data["iap_token"])
        if jwt_info:
            console.print("\n[cyan]iap_token JWT Claims:[/cyan]")
            console.print_json(json.dumps(jwt_info, ensure_ascii=False))
    return 0


def cmd_status(args: argparse.Namespace) -> int:
    """查询 CDN 版本、远端 Bundle 状态与本地导出统计。"""
    console.print(f"[bold cyan]=== 《{GAME_TITLE}》热更清单与本地导出状态 ===[/bold cyan]\n")
    info = inspect_remote_status(
        platform=args.platform,
        out_root=args.out,
        apk_path=args.apk,
        proxy=args.proxy,
    )

    gate = info.get("gate") or {}
    gate_text = (
        f"maintenance_flg={gate['maintenance_flg']}"
        if "maintenance_flg" in gate
        else str(gate)
    )
    console.print(f"[green]✓ 目标平台:[/green] {info['platform']}")
    console.print(f"[green]✓ Gate 状态:[/green] {gate_text}")
    console.print(f"[green]✓ Catalog Hash:[/green] {info['catalog_hash']}")
    console.print(f"[green]✓ Build Hash:[/green]   {info['build_result_hash']}")
    console.print(
        f"[green]✓ Catalog 资源:[/green] {info['resource_keys']:,} 键 / {info['total_locations']:,} 位置"
    )
    console.print(
        f"[green]✓ Bundle 清单:[/green] 总计 {info['bundle_count']} 个 "
        f"(远端 {info['remote_bundles']} 个 / {fmt_bytes(info['total_remote_bytes'])}，"
        f"APK内置 {info['local_bundles']} 个)"
    )
    if info["apk_path"]:
        console.print(f"[green]✓ 本地 APK:[/green] {info['apk_path']}")

    tbl = Table(title="资源分类与本地缓存情况")
    tbl.add_column("项目", style="cyan")
    tbl.add_column("详情", style="magenta", justify="right")
    cats = info.get("categories") or {}
    for k in ("spine", "chara", "audio", "ui", "other"):
        tbl.add_row(f"Bundle 分类: {k}", str(cats.get(k, 0)))
    tbl.add_row(
        f"本地已缓存 Bundle ({info['platform']})",
        f"{info['downloaded_bundles']} / {info['bundle_count']} ({fmt_bytes(info['downloaded_bytes'])})",
    )
    tbl.add_row("已还原逻辑文件数 (Extracted/)", str(info["extracted_files"]))

    mdir = master_dir(args.out)
    mstate = load_json_file(mdir / MASTER_STATE_FILE)
    json_cnt = len(list(mdir.rglob("*.json"))) if mdir.is_dir() else 0
    tbl.add_row("MasterData JSON 数", str(json_cnt))
    if mstate.get("catalog_hash"):
        tbl.add_row("MasterData Catalog Hash", str(mstate["catalog_hash"]))
    console.print(tbl)
    return 0


def cmd_assets(args: argparse.Namespace) -> int:
    """下载或更新 Addressables 热更资产并按需解包。"""
    res = sync_assets(
        platform=args.platform,
        out_root=args.out,
        apk_path=args.apk,
        jobs=args.jobs,
        proxy=args.proxy,
        only=args.only,
        limit=args.limit,
        verify=not args.no_verify,
        extract=args.extract,
        extract_only=args.extract_only,
    )
    return 0 if res.get("failed", 0) == 0 else 1


def cmd_masterdata(args: argparse.Namespace) -> int:
    """解密 EnvData.txt 并导出静态配置表、硬编码数值表与 Spine 数据。"""
    sync_masterdata(
        platform=args.platform,
        out_root=args.out,
        apk_path=args.apk,
        env_file=args.env_file,
        consts_file=args.consts_file,
        billing_file=args.billing_file,
        proxy=args.proxy,
        with_spine_bundles=args.with_spine_bundles,
        probe_api=args.probe_api,
        dmm_token=args.dmm_token,
        viewer_id=args.viewer_id,
    )
    return 0


def cmd_all(args: argparse.Namespace) -> int:
    """一键依次执行 MasterData 导出与热更资产同步。"""
    sync_masterdata(
        platform=args.platform,
        out_root=args.out,
        apk_path=args.apk,
        proxy=args.proxy,
        with_spine_bundles=args.with_spine_bundles,
        probe_api=args.probe_api,
    )
    res = sync_assets(
        platform=args.platform,
        out_root=args.out,
        apk_path=args.apk,
        jobs=args.jobs,
        proxy=args.proxy,
        only=args.only,
        limit=args.limit,
        verify=not args.no_verify,
        extract=args.extract,
    )
    return 0 if res.get("failed", 0) == 0 else 1


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(
        prog="RelecolleX.py",
        description=f"《{GAME_TITLE}》EnvData 解密、Addressables 热更资产与 MasterData 提取工具",
    )
    sub = parser.add_subparsers(dest="command", required=True)

    # env
    p_env = sub.add_parser("env", help="解密 EnvData.txt (ENV\\x01) 为明文 JSON")
    p_env.add_argument("-i", "--input", default=None, help="EnvData.txt 路径（默认自动查找）")
    p_env.add_argument("--apk", default=None, help="可选，从 APK 内提取 EnvData")
    p_env.add_argument("--out", default=None, help="指定输出根目录（默认写入 MasterData/EnvData.json）")
    p_env.add_argument("--out-json", default=None, help="直接指定输出 EnvData.json 路径")
    p_env.add_argument("--no-verify", action="store_true", help="跳过 HMAC-SHA512 完整性校验")
    p_env.add_argument("--show-jwt", action="store_true", help="解码并展示 iap_token 的 JWT Claims")
    p_env.add_argument("--full-token", action="store_true", help="在终端表格中完整打印 iap_token")
    p_env.add_argument("--json", action="store_true", help="仅向标准输出打印纯 JSON")
    p_env.set_defaults(func=cmd_env)

    # status
    p_status = sub.add_parser("status", help="查看远端 Catalog 与本地缓存状态")
    p_status.add_argument(
        "-p",
        "--platform",
        default=DEFAULT_PLATFORM,
        choices=SUPPORTED_PLATFORMS,
        help=f"目标平台（默认 {DEFAULT_PLATFORM}）",
    )
    p_status.add_argument("--apk", default=None, help="可选 APK 路径")
    p_status.add_argument("--out", default=None, help="指定工作根目录")
    p_status.add_argument("--proxy", default=None, help="可选 HTTP/HTTPS 代理")
    p_status.set_defaults(func=cmd_status)

    # assets
    p_assets = sub.add_parser("assets", help="同步远端 Addressables 热更包并按需解包")
    add_assets_arguments(p_assets)
    p_assets.set_defaults(func=cmd_assets)

    # masterdata
    p_master = sub.add_parser("masterdata", help="解析导出全部静态表、预注册表与 Spine TextAsset")
    add_masterdata_arguments(p_master)
    p_master.set_defaults(func=cmd_masterdata)

    # all
    p_all = sub.add_parser("all", help="依次执行 masterdata 与 assets 全流程")
    add_assets_arguments(p_all)
    p_all.add_argument(
        "--with-spine-bundles",
        action="store_true",
        help="在 masterdata 阶段拉取并提取全部 SpineHome 骨骼文本",
    )
    p_all.add_argument(
        "--probe-api",
        action="store_true",
        help="额外探测预注册后端接口",
    )
    p_all.set_defaults(func=cmd_all)

    return parser


def main(argv: Optional[List[str]] = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    return int(args.func(args))


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
