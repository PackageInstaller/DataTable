#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《湮灭：边境线》（Trinity Gears: Perimeter）全自动热更资产提取与数据表反序列化工具。

子命令：
  version    - 获取并打印 gate.json 最新版本信息（StaticLib / DLL / Bundle）
  catalog    - 拉取并导出远端资源清单 (ab_remote / bundle_config / map_dependencies)
  assets     - 并发增量下载热更资产、自动解压 ZIP 与解密至 Assets/
  masterdata - 解密并导出全部静态数据表 (indent=2 JSON)、配置包与热更 DLL 至 MasterData/
  painting   - 立绘模式：依据数据表名称还原导出武装/常规立绘 PNG 至 Painting/
  decrypt    - 独立解密本地 WMUtilEncrypt 加密文件 (.wmbundle / .dll / .bytes)
  all        - 默认完整流程（masterdata + assets）
"""
from __future__ import annotations

import argparse
import hashlib
import io
import json
import shutil
import threading
import zipfile
from collections import Counter
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, List, Optional, Set, Tuple

import requests
from rich.console import Console
from rich.progress import (
    BarColumn,
    DownloadColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)
from rich.table import Table

import TrinityGearsCatalog as Catalog
import TrinityGearsDecrypt as Decrypt
import TrinityGearsMasterData as MasterData
import TrinityGearsPainting as Painting

GAME_TITLE = "湮灭：边境线 / Trinity Gears: Perimeter"
ROOT = Path(__file__).resolve().parent
ASSETS_DIR = ROOT / "Assets"
MASTER_DIR = ROOT / "MasterData"
PAINTING_DIR = ROOT / "Painting"
CACHE_DIR = ROOT / "Cache"
APK_DEFAULT = ROOT / "base.apk"

CONCURRENT = 8
RETRY = 4
TIMEOUT = 120

console = Console()
_tls = threading.local()


def get_session() -> requests.Session:
    """线程局部 requests.Session，复用 HTTP Keep-Alive 连接。"""
    sess = getattr(_tls, "session", None)
    if sess is None:
        sess = requests.Session()
        adapter = requests.adapters.HTTPAdapter(pool_connections=16, pool_maxsize=16)
        sess.mount("http://", adapter)
        sess.mount("https://", adapter)
        _tls.session = sess
    return sess


def _target_subdir_for_file(filename: str) -> str:
    """根据最终落盘文件扩展名决定 Assets/ 下的逻辑分类子目录。"""
    low = filename.lower()
    if low.endswith((".pck", ".bnk", ".wem", ".xml")):
        return "Audio"
    if low.endswith(".mp4"):
        return "Video"
    if low.endswith(".ab"):
        return "Bundles"
    return "Misc"


def _load_asset_state(state_path: Path) -> Dict[str, Dict[str, Any]]:
    if state_path.is_file():
        try:
            return json.loads(state_path.read_text(encoding="utf-8"))
        except Exception:
            return {}
    return {}


def _save_asset_state(state_path: Path, state: Dict[str, Dict[str, Any]]) -> None:
    state_path.parent.mkdir(parents=True, exist_ok=True)
    tmp = state_path.with_suffix(".tmp")
    tmp.write_text(json.dumps(state, indent=2, ensure_ascii=False), encoding="utf-8")
    tmp.replace(state_path)


def _is_asset_up_to_date(item: Catalog.RemoteAssetItem, state: Dict[str, Dict[str, Any]], assets_dir: Path) -> bool:
    """判断远端资产是否已在本地完整下载/解压且版本一致。"""
    rec = state.get(item.name)
    if not rec:
        return False
    if rec.get("url") != item.url:
        return False
    if item.md5 and rec.get("md5") and rec.get("md5") != item.md5:
        return False
    files = rec.get("files") or []
    if not files:
        return False
    for rel in files:
        p = assets_dir / rel
        if not p.is_file() or p.stat().st_size == 0:
            return False
    return True


def _download_with_retry(url: str, timeout: int = TIMEOUT, retries: int = RETRY) -> bytes:
    """带重试机制的字节下载。"""
    last_exc: Optional[Exception] = None
    sess = get_session()
    for _ in range(retries):
        try:
            resp = sess.get(url, headers=Catalog.HTTP_HEADERS, timeout=timeout)
            resp.raise_for_status()
            return resp.content
        except Exception as exc:
            last_exc = exc
    raise RuntimeError(f"下载失败 ({url}): {last_exc}")


def _process_single_asset(
    item: Catalog.RemoteAssetItem,
    assets_dir: Path,
    keep_zip: bool = False,
) -> Tuple[str, Dict[str, Any], int]:
    """下载单个资产，按需自动解压 ZIP 与检测 WMUtilEncrypt 解密，落盘至 Assets/。"""
    raw = _download_with_retry(item.url)
    dl_size = len(raw)
    if item.size > 0 and dl_size != item.size:
        raise ValueError(f"文件大小不匹配: 期望 {item.size}, 实际 {dl_size}")
    actual_md5 = hashlib.md5(raw).hexdigest().lower()

    written_rel: List[str] = []

    if item.is_zip:
        if keep_zip:
            zip_dst = assets_dir / "Zips" / item.name
            zip_dst.parent.mkdir(parents=True, exist_ok=True)
            zip_dst.write_bytes(raw)
            written_rel.append(str(zip_dst.relative_to(assets_dir)))

        with zipfile.ZipFile(io.BytesIO(raw)) as zf:
            for zi in zf.infolist():
                if zi.is_dir():
                    continue
                inner_name = Path(zi.filename).name
                if not inner_name:
                    continue
                sub = _target_subdir_for_file(inner_name)
                dst = assets_dir / sub / inner_name
                dst.parent.mkdir(parents=True, exist_ok=True)
                data = zf.read(zi.filename)
                if Decrypt.is_wm_encrypted_zlib(data):
                    data = Decrypt.try_wm_decrypt(data, decompress=True)
                dst.write_bytes(data)
                written_rel.append(str(dst.relative_to(assets_dir)))
    else:
        data = raw
        if Decrypt.is_wm_encrypted_zlib(data):
            data = Decrypt.try_wm_decrypt(data, decompress=True)
        sub = _target_subdir_for_file(item.name)
        dst = assets_dir / sub / item.name
        dst.parent.mkdir(parents=True, exist_ok=True)
        dst.write_bytes(data)
        written_rel.append(str(dst.relative_to(assets_dir)))

    rec = {
        "url": item.url,
        "md5": item.md5 or actual_md5,
        "size": dl_size,
        "category": item.category,
        "files": written_rel,
    }
    return item.name, rec, dl_size


def extract_apk_base_audio(apk_path: Path, assets_dir: Path, force: bool = False) -> int:
    """从 base.apk 提取内置的基础 Wwise 音频 Bank (Common.bnk / Init.bnk / SoundbanksInfo.xml)。"""
    if not apk_path.is_file():
        return 0
    audio_dir = assets_dir / "Audio"
    audio_dir.mkdir(parents=True, exist_ok=True)
    extracted = 0
    prefix = "assets/Audio/GeneratedSoundBanks/Android/"
    with zipfile.ZipFile(apk_path) as zf:
        for name in zf.namelist():
            if not name.startswith(prefix) or name.endswith("/"):
                continue
            fname = name[len(prefix) :]
            dst = audio_dir / fname
            if not force and dst.is_file() and dst.stat().st_size == zf.getinfo(name).file_size:
                continue
            dst.write_bytes(zf.read(name))
            extracted += 1
    if extracted:
        console.print(f"[green]✓ 已从 {apk_path.name} 提取 {extracted} 个基础 Wwise 音频文件 -> {audio_dir}[/green]")
    return extracted


# ==============================================================
# 子命令实现
# ==============================================================


def cmd_version(args: argparse.Namespace) -> None:
    """获取并打印 gate.json 版本与热更信息。"""
    gate = Catalog.fetch_gate(
        gate_url=args.gate_url,
        session=get_session(),
        cache_path=CACHE_DIR / "gate.json",
        force=True,
    )
    table = Table(title=f"{GAME_TITLE} — 远端版本概览", show_lines=True)
    table.add_column("项目", style="bold cyan")
    table.add_column("值", style="white")
    table.add_row("Gate State", gate.state)
    table.add_row("SDK Address", gate.address)
    table.add_row("StaticLib Version", str(gate.static_lib_version))
    table.add_row("StaticLib URL", gate.static_lib_url)
    for plat, hc in sorted(gate.hot_confs.items()):
        table.add_row(f"[{plat}] Bundle Ver", str(hc.bundle_ver))
        table.add_row(f"[{plat}] Remote Manifest", hc.bundle_remote_url)
        table.add_row(f"[{plat}] HotFix DLL Ver", f"{hc.dll_version} (MD5: {hc.dll_md5})")
        table.add_row(f"[{plat}] HotFix DLL URL", hc.dll_url)
    console.print(table)


def cmd_catalog(args: argparse.Namespace) -> None:
    """拉取并统计远端资产清单。"""
    sess = get_session()
    gate = Catalog.fetch_gate(args.gate_url, session=sess, cache_path=CACHE_DIR / "gate.json", force=args.refresh or args.force)
    hot_conf = gate.get_hot_conf(args.platform)
    ab_remote, bcfg_bundles, map_deps = Catalog.fetch_remote_manifests(
        hot_conf, CACHE_DIR, session=sess, force=args.refresh or args.force
    )
    items = Catalog.build_asset_list(ab_remote, bcfg_bundles)

    by_cat = Counter(i.category for i in items)
    core_cnt = sum(1 for i in items if i.is_core)
    zip_cnt = sum(1 for i in items if i.is_zip)
    known_size = sum(i.size for i in items)

    table = Table(title=f"资产清单统计 ({hot_conf.platform} / bundleVer={hot_conf.bundle_ver})")
    table.add_column("分类", style="cyan")
    table.add_column("数量", justify="right", style="green")
    for cat, cnt in sorted(by_cat.items(), key=lambda kv: -kv[1]):
        table.add_row(cat, str(cnt))
    table.add_row("合计可下载资产", str(len(items)), style="bold yellow")
    table.add_row("其中核心包 (bundle_config)", f"{core_cnt} ({known_size / (1024*1024):.1f} MB)")
    table.add_row("其中 ZIP 归档包", str(zip_cnt))
    table.add_row("地图依赖记录 (map_dependencies)", str(len(map_deps)))
    console.print(table)


def cmd_masterdata(args: argparse.Namespace) -> None:
    """提取全量静态数据表、配置包 JSON 与热更 DLL 至 MasterData/。"""
    sess = get_session()
    force = args.force
    gate = Catalog.fetch_gate(
        args.gate_url,
        session=sess,
        cache_path=CACHE_DIR / "gate.json",
        force=args.refresh or force,
    )
    hot_conf = gate.get_hot_conf(args.platform)
    ab_remote, bcfg_bundles, map_deps = Catalog.fetch_remote_manifests(
        hot_conf, CACHE_DIR, session=sess, force=args.refresh or force
    )

    # 1. 静态数据表 (staticlib_<ver>.wmbundle -> MasterData/Tables/)
    langs: Optional[Set[str]] = None
    if args.lang and args.lang.lower() != "all":
        langs = {x.strip().lower() for x in args.lang.split(",") if x.strip()}
        langs.add("none")  # 始终保留语言无关核心表
    MasterData.extract_staticlib(
        gate=gate,
        out_dir=MASTER_DIR / "Tables",
        cache_dir=CACHE_DIR,
        session=sess,
        languages=langs,
        force=force,
    )

    # 2. 核心配置类 Bundle & 清单 (MasterData/Config/)
    MasterData.extract_bundle_configs(
        gate=gate,
        ab_remote=ab_remote,
        bcfg_bundles=bcfg_bundles,
        map_deps=map_deps,
        out_dir=MASTER_DIR / "Config",
        session=sess,
        force=force,
    )

    # 3. 热更 DLL 解密与可选 C# 反编译 (MasterData/HotFix/ & MasterData/CSharp/)
    dll_ref_dir = Path(args.dll_ref_dir) if getattr(args, "dll_ref_dir", None) else (ROOT / "dll")
    MasterData.extract_hotfix_dll(
        hot_conf=hot_conf,
        hotfix_dir=MASTER_DIR / "HotFix",
        csharp_dir=MASTER_DIR / "CSharp",
        cache_dir=CACHE_DIR,
        session=sess,
        force=force,
        decompile=not args.no_decompile,
        ref_dir=dll_ref_dir if dll_ref_dir.is_dir() else None,
    )


def cmd_assets(args: argparse.Namespace) -> None:
    """并发增量下载热更资产并解压/解密至 Assets/。"""
    sess = get_session()
    force = args.force
    gate = Catalog.fetch_gate(
        args.gate_url,
        session=sess,
        cache_path=CACHE_DIR / "gate.json",
        force=args.refresh or force,
    )
    hot_conf = gate.get_hot_conf(args.platform)
    ab_remote, bcfg_bundles, _ = Catalog.fetch_remote_manifests(
        hot_conf, CACHE_DIR, session=sess, force=args.refresh or force
    )
    items = Catalog.build_asset_list(ab_remote, bcfg_bundles)

    # 按分类筛选
    cat = (args.category or "all").lower()
    if cat == "core":
        items = [i for i in items if i.is_core]
    elif cat != "all":
        allowed = {x.strip() for x in cat.split(",") if x.strip()}
        items = [i for i in items if i.category in allowed]

    if args.limit and args.limit > 0:
        items = items[: args.limit]

    ASSETS_DIR.mkdir(parents=True, exist_ok=True)
    if args.apk:
        extract_apk_base_audio(Path(args.apk), ASSETS_DIR, force=force)
    elif APK_DEFAULT.is_file() and cat in ("all", "audio"):
        extract_apk_base_audio(APK_DEFAULT, ASSETS_DIR, force=force)

    state_path = ASSETS_DIR / ".asset_state.json"
    state = {} if force else _load_asset_state(state_path)

    pending = [i for i in items if not _is_asset_up_to_date(i, state, ASSETS_DIR)]
    skipped = len(items) - len(pending)
    if skipped:
        console.print(f"[green]✓ 本地已存在且完整: {skipped} 个资产，直接跳过[/green]")
    if not pending:
        console.print("[bold green]★ 所有目标资产均已是最新状态！[/bold green]")
        return

    console.print(
        f"[bold cyan]开始下载与还原热更资产 ({hot_conf.platform} v{hot_conf.bundle_ver})："
        f"待处理 {len(pending)} 个，并发线程 {args.jobs}[/bold cyan]"
    )

    state_lock = threading.Lock()
    done_ok = 0
    done_err = 0
    total_bytes = 0

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[bold blue]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=console,
    )

    with progress:
        task_id = progress.add_task("热更资产同步", total=len(pending))
        with ThreadPoolExecutor(max_workers=args.jobs) as pool:
            futs = {
                pool.submit(_process_single_asset, item, ASSETS_DIR, args.keep_zip): item
                for item in pending
            }
            for fut in as_completed(futs):
                item = futs[fut]
                try:
                    name, rec, sz = fut.result()
                    with state_lock:
                        state[name] = rec
                        done_ok += 1
                        total_bytes += sz
                        if done_ok % 25 == 0:
                            _save_asset_state(state_path, state)
                except Exception as exc:
                    done_err += 1
                    console.print(f"[red]✗ {item.name}: {exc}[/red]")
                finally:
                    progress.advance(task_id, 1)

    _save_asset_state(state_path, state)
    console.print(
        f"[bold green]★ 热更资产同步完成！成功: {done_ok}，跳过: {skipped}，失败: {done_err}，"
        f"本次下载: {total_bytes / (1024*1024):.2f} MB -> {ASSETS_DIR}[/bold green]"
    )


def cmd_decrypt(args: argparse.Namespace) -> None:
    """独立解密本地 WMUtilEncrypt 加密文件或目录。"""
    target = Path(args.target)
    if not target.exists():
        console.print(f"[red]路径不存在: {target}[/red]")
        return

    files = [target] if target.is_file() else [p for p in target.rglob("*") if p.is_file()]
    ok = 0
    for f in files:
        raw = f.read_bytes()
        if f.suffix.lower() == ".wmbundle":
            out_dir = Path(args.output) if args.output else f.with_suffix("")
            entries = MasterData.parse_wmbundle(raw)
            for name, payload in entries:
                prefix, tname = MasterData._split_table_prefix(name)
                dec = Decrypt.wm_decrypt(payload, decompress=True)
                MasterData._save_text_asset(f"{tname}.json", dec, out_dir / prefix)
            console.print(f"[green]✓ 已解包 wmbundle ({len(entries)} 张表) -> {out_dir}[/green]")
            ok += 1
        elif Decrypt.is_wm_encrypted_zlib(raw):
            dst = Path(args.output) if (args.output and target.is_file()) else f.with_suffix(".dec" + f.suffix)
            dec = Decrypt.wm_decrypt(raw, decompress=True)
            dst.parent.mkdir(parents=True, exist_ok=True)
            dst.write_bytes(dec)
            console.print(f"[green]✓ 解密成功: {f.name} -> {dst.name} ({len(dec)} bytes)[/green]")
            ok += 1
    console.print(f"[cyan]处理完成，共解密 {ok} 个文件。[/cyan]")


def cmd_painting(args: argparse.Namespace) -> None:
    """立绘模式：依据数据表 (t_card / t_card_skin / t_card_file / t_monster) 名称还原导出立绘至 Painting/。"""
    tables_dir = MASTER_DIR / "Tables"
    lang = (args.lang or "cn").strip().lower()
    if not (tables_dir / lang / "t_card.json").is_file() or not (tables_dir / lang / "t_card_skin.json").is_file():
        console.print(f"[red]缺少数据表 {tables_dir / lang}/t_card*.json，请先执行 masterdata 子命令。[/red]")
        return

    bundles_dir = Path(args.path) if args.path else (ASSETS_DIR / "Bundles")
    out_dir = Path(args.output) if args.output else PAINTING_DIR
    ptype = (args.type or "all").lower()

    # 若未禁用自动下载，自动补齐所需立绘 Bundle (hot_textures_card.ab / hot_textures_cardpaint.ab / cardpaint*.zip)
    if not args.no_download:
        sess = get_session()
        gate = Catalog.fetch_gate(
            args.gate_url,
            session=sess,
            cache_path=CACHE_DIR / "gate.json",
            force=args.refresh,
        )
        hot_conf = gate.get_hot_conf(args.platform)
        ab_remote, bcfg_bundles, _ = Catalog.fetch_remote_manifests(
            hot_conf, CACHE_DIR, session=sess, force=args.refresh
        )
        all_items = Catalog.build_asset_list(ab_remote, bcfg_bundles)
        wanted: List[Catalog.RemoteAssetItem] = []
        for it in all_items:
            low = it.name.lower()
            if ptype in ("all", "card") and low == "hot_textures_card.ab":
                wanted.append(it)
            elif ptype in ("all", "cardpaint") and (
                low == "hot_textures_cardpaint.ab" or (low.startswith("cardpaint") and low.endswith(".zip"))
            ):
                wanted.append(it)

        ASSETS_DIR.mkdir(parents=True, exist_ok=True)
        state_path = ASSETS_DIR / ".asset_state.json"
        state = _load_asset_state(state_path)
        pending = [it for it in wanted if args.force or not _is_asset_up_to_date(it, state, ASSETS_DIR)]
        if pending:
            console.print(f"[cyan]自动同步缺失的立绘资源包 ({len(pending)} 个) -> {ASSETS_DIR} ...[/cyan]")
            state_lock = threading.Lock()
            with ThreadPoolExecutor(max_workers=args.jobs) as pool:
                futs = {pool.submit(_process_single_asset, it, ASSETS_DIR, False): it for it in pending}
                for fut in as_completed(futs):
                    it = futs[fut]
                    try:
                        name, rec, sz = fut.result()
                        with state_lock:
                            state[name] = rec
                        console.print(f"  [green]✓ 已就绪:[/green] {name} ({sz / (1024*1024):.2f} MB)")
                    except Exception as exc:
                        console.print(f"  [red]✗ {it.name}: {exc}[/red]")
            _save_asset_state(state_path, state)

    bundle_paths = Painting.collect_portrait_bundles(bundles_dir, portrait_type=ptype)
    if not bundle_paths:
        console.print(f"[yellow]在 {bundles_dir} 中未找到立绘 Bundle（类型: {ptype}）。[/yellow]")
        return

    tables = Painting.load_painting_tables(tables_dir, lang=lang)
    console.print(
        f"[cyan]数据表索引已加载 ({lang}):[/cyan] 角色 {len(tables.card_names)} / 档案 {len(tables.file_names)} / "
        f"皮肤 {tables.skin_count} / 敌方 {len(tables.monster_names)}，立绘包 {len(bundle_paths)} 个 -> {out_dir}"
    )
    Painting.export_portraits_from_bundles(
        bundle_paths=bundle_paths,
        tables=tables,
        out_dir=out_dir,
        force=args.force,
        limit=args.limit,
        jobs=args.jobs,
    )


def cmd_all(args: argparse.Namespace) -> None:
    """默认完整流程：先执行 masterdata，再执行 assets。"""
    cmd_masterdata(args)
    cmd_assets(args)


# ==============================================================
# CLI 参数解析
# ==============================================================


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument("--gate-url", default=Catalog.DEFAULT_GATE_URL, help="自定义 gate.json 地址")
    shared.add_argument(
        "--platform",
        default=Catalog.DEFAULT_PLATFORM,
        choices=["ANDROID_IL2CPP", "IOS_IL2CPP"],
        help="目标热更平台（默认 ANDROID_IL2CPP）",
    )
    shared.add_argument("--refresh", action="store_true", help="强制刷新远端 gate 与清单缓存")
    shared.add_argument("--force", action="store_true", help="忽略本地缓存强制重新下载与覆盖")
    shared.add_argument("-j", "--jobs", type=int, default=CONCURRENT, help=f"并发下载线程数（默认 {CONCURRENT}）")
    shared.add_argument("--limit", type=int, default=0, help="仅处理前 N 个资产（调试用，0 表示全部）")

    parser = argparse.ArgumentParser(
        prog="TRINITYGEARSPERIMETER.py",
        description=f"{GAME_TITLE} 热更资产与 MasterData 提取工具",
    )
    sub = parser.add_subparsers(dest="command")

    sub.add_parser("version", parents=[shared], help="获取并打印远端版本与热更信息")
    sub.add_parser("catalog", parents=[shared], help="拉取并统计远端资产清单")

    p_assets = sub.add_parser("assets", parents=[shared], help="并发增量下载并解压/解密热更资产至 Assets/")
    p_assets.add_argument(
        "--category",
        default="all",
        help="资产分类筛选: all / core / ab / audio / map / spine / video（可逗号分隔）",
    )
    p_assets.add_argument("--keep-zip", action="store_true", help="解压后仍保留原始 .zip 到 Assets/Zips/")
    p_assets.add_argument("--apk", default=None, help="指定 base.apk 路径以同步提取内置音频 Bank")

    p_master = sub.add_parser(
        "masterdata",
        aliases=["data", "config"],
        parents=[shared],
        help="解密导出全部数据表 (indent=2 JSON)、配置包与热更 DLL 至 MasterData/",
    )
    p_master.add_argument(
        "--lang",
        default="all",
        help="导出语言表筛选: all 或逗号分隔 (cn,tw,jp,en)，默认导出全部",
    )
    p_master.add_argument("--no-decompile", action="store_true", help="跳过热更 DLL 的 ilspycmd 反编译")
    p_master.add_argument(
        "--dll-ref-dir",
        default=str(ROOT / "dll"),
        help="ilspycmd 反编译热更 DLL 时使用的依赖程序集目录（默认 ./dll）",
    )

    p_dec = sub.add_parser("decrypt", help="独立解密本地 WMUtilEncrypt 加密文件 (.wmbundle/.dll/.bytes)")
    p_dec.add_argument("target", help="待解密文件或目录路径")
    p_dec.add_argument("-o", "--output", default=None, help="输出文件或目录路径")

    p_paint = sub.add_parser(
        "painting",
        aliases=["illustration"],
        parents=[shared],
        help="立绘模式：依据数据表名称还原导出武装/常规立绘至 Painting/",
    )
    p_paint.add_argument(
        "--type",
        default="all",
        choices=["all", "card", "cardpaint"],
        help="导出立绘类型: all(全部) / card(武装立绘 rwzjm-lh-*) / cardpaint(常规立绘 rw-demo-*)",
    )
    p_paint.add_argument("--lang", default="cn", choices=["cn", "tw", "jp", "en"], help="角色/皮肤名称所用数据表语言（默认 cn）")
    p_paint.add_argument("--path", default=None, help="自定义本地 Bundle 目录（默认 ./Assets/Bundles）")
    p_paint.add_argument("-o", "--output", default=None, help="立绘输出目录（默认 ./Painting）")
    p_paint.add_argument("--no-download", action="store_true", help="仅从本地 Assets/Bundles 提取，不自动下载缺失立绘包")

    p_all = sub.add_parser("all", parents=[shared], help="完整执行 masterdata + assets")
    p_all.add_argument("--category", default="all", help="assets 阶段分类筛选")
    p_all.add_argument("--keep-zip", action="store_true", help="解压后仍保留原始 .zip")
    p_all.add_argument("--apk", default=None, help="指定 base.apk 路径")
    p_all.add_argument("--lang", default="all", help="masterdata 阶段导出语言筛选")
    p_all.add_argument("--no-decompile", action="store_true", help="跳过热更 DLL 的 ilspycmd 反编译")
    p_all.add_argument(
        "--dll-ref-dir",
        default=str(ROOT / "dll"),
        help="ilspycmd 反编译热更 DLL 时使用的依赖程序集目录（默认 ./dll）",
    )

    return parser


def main() -> None:
    parser = build_parser()
    args = parser.parse_args()
    cmd = args.command or "all"

    # 若未指定子命令默认走 all，补齐子命令特有参数默认值
    if args.command is None:
        args.gate_url = Catalog.DEFAULT_GATE_URL
        args.platform = Catalog.DEFAULT_PLATFORM
        args.refresh = False
        args.force = False
        args.jobs = CONCURRENT
        args.limit = 0
        args.category = "all"
        args.keep_zip = False
        args.apk = None
        args.lang = "all"
        args.no_decompile = False
        args.dll_ref_dir = str(ROOT / "dll")

    if cmd == "version":
        cmd_version(args)
    elif cmd == "catalog":
        cmd_catalog(args)
    elif cmd in ("masterdata", "data", "config"):
        cmd_masterdata(args)
    elif cmd == "assets":
        cmd_assets(args)
    elif cmd in ("painting", "illustration"):
        cmd_painting(args)
    elif cmd == "decrypt":
        cmd_decrypt(args)
    elif cmd == "all":
        cmd_all(args)
    else:
        parser.error(f"未知子命令: {cmd}")


if __name__ == "__main__":
    main()
