#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《湮灭：边境线》（Trinity Gears: Perimeter）MasterData 提取与反序列化模块。

功能：
1. 下载并解包 staticlib_<ver>.wmbundle（UncompressStaticLibBundle.UncompressWMBundle 协议）：
   - 文件头 uint32 == 100
   - 循环条目 (uint32 name_len, utf8 name, uint32 payload_len, payload)
   - 每条负载经 WMUtilEncrypt.WMDecrypt(payload, needDecompress=True) 解密解压为 UTF-8 JSON
   - 按语言前缀 (none / cn / tw / jp / en) 分目录导出为 indent=2 格式 JSON 至 MasterData/Tables/
2. 提取 CDN 配置类 AssetBundle 内的核心战术/地图/语言 JSON 配置至 MasterData/Config/：
   - hot_languageconfig.ab -> LanguageImageConfig.json
   - hot_others.ab -> RoleTimelineRecord.json
   - hot_others_cardconfig.ab -> CardConfig/*.json (角色移动/攻击范围格配置)
   - hot_scenes_battlemapdata.ab -> BattleMapData/*.json (关卡地图逻辑与美术配置)
   - hot_txt.ab -> Text/*.txt (协议与文本)
   - gate.json / bundle_config.json / ab_remote.json / map_dependengcies.json
3. 下载并解密最新 ILRuntime 热更程序集 WMHotRelease_<ver>.dll 至 MasterData/HotFix/，
   若环境已安装 ilspycmd 则可选反编译为 C# 源码至 MasterData/CSharp/。
"""
from __future__ import annotations

import hashlib
import json
import shutil
import struct
import subprocess
from collections import Counter
from pathlib import Path
from typing import Dict, Iterable, List, Optional, Set, Tuple
from urllib.parse import quote

import requests
import UnityPy
from rich.console import Console

from TrinityGearsCatalog import HTTP_HEADERS, GateInfo, HotConfInfo
from TrinityGearsDecrypt import is_wm_encrypted_zlib, wm_decrypt

console = Console()

WMBUNDLE_VERSION = 100
KNOWN_LANG_PREFIXES = ("none", "cn", "tw", "jp", "en")

# 需要提取 TextAsset 配置的 AssetBundle 列表: (bundle_name, 输出子目录或 None 表示直接放 Config 根)
CONFIG_BUNDLES: List[Tuple[str, Optional[str]]] = [
    ("hot_languageconfig.ab", None),
    ("hot_others.ab", None),
    ("hot_others_cardconfig.ab", "CardConfig"),
    ("hot_scenes_battlemapdata.ab", "BattleMapData"),
    ("hot_txt.ab", "Text"),
]


def _split_table_prefix(raw_name: str) -> Tuple[str, str]:
    """将形如 'cn_t_card' 拆分为 ('cn', 't_card')；未知前缀归入 'other'。"""
    if "_" in raw_name:
        prefix, rest = raw_name.split("_", 1)
        if prefix in KNOWN_LANG_PREFIXES:
            return prefix, rest
    return "other", raw_name


def parse_wmbundle(raw: bytes) -> List[Tuple[str, bytes]]:
    """
    解析 staticlib.wmbundle 容器。
    返回 [(table_name, encrypted_payload), ...]。
    """
    if len(raw) < 8:
        raise ValueError(f"wmbundle 文件过小: {len(raw)} bytes")
    ver = struct.unpack_from("<I", raw, 0)[0]
    if ver != WMBUNDLE_VERSION:
        raise ValueError(f"不支持的 wmbundle 版本号: {ver} (期望 {WMBUNDLE_VERSION})")

    entries: List[Tuple[str, bytes]] = []
    pos = 4
    limit = len(raw) - 4
    while pos < limit:
        if pos + 4 > len(raw):
            break
        nlen = struct.unpack_from("<I", raw, pos)[0]
        pos += 4
        if pos + nlen + 4 > len(raw):
            break
        name = raw[pos : pos + nlen].decode("utf-8", errors="replace")
        pos += nlen
        plen = struct.unpack_from("<I", raw, pos)[0]
        pos += 4
        if pos + plen > len(raw):
            break
        payload = raw[pos : pos + plen]
        pos += plen
        entries.append((name, payload))
    return entries


def extract_staticlib(
    gate: GateInfo,
    out_dir: Path,
    cache_dir: Path,
    session: Optional[requests.Session] = None,
    languages: Optional[Set[str]] = None,
    force: bool = False,
) -> Dict[str, int]:
    """
    下载并全量反序列化 staticlib_<ver>.wmbundle 至 MasterData/Tables/。
    所有 JSON 均以 indent=2, ensure_ascii=False 格式化输出。
    """
    sess = session or requests.Session()
    cache_dir.mkdir(parents=True, exist_ok=True)
    out_dir.mkdir(parents=True, exist_ok=True)

    ver = gate.static_lib_version
    url = gate.static_lib_url
    raw_cache = cache_dir / f"staticlib_{ver}.wmbundle"
    index_path = out_dir / "tables_index.json"

    # 若缓存索引已匹配当前版本且未强制刷新，直接跳过
    if not force and index_path.is_file():
        try:
            old_idx = json.loads(index_path.read_text(encoding="utf-8"))
            if old_idx.get("static_lib_version") == ver and (
                languages is None or set(old_idx.get("languages", [])) >= languages
            ):
                console.print(
                    f"[green]✓ 静态数据表已是最新版本 (v{ver}, 共 {old_idx.get('total_tables', 0)} 张表)，跳过解包。[/green]"
                )
                return old_idx.get("counts", {})
        except Exception:
            pass

    if not force and raw_cache.is_file() and raw_cache.stat().st_size > 0:
        console.print(f"[green]✓ 使用本地缓存静态库:[/green] {raw_cache.name} ({raw_cache.stat().st_size / (1024*1024):.2f} MB)")
        raw_bytes = raw_cache.read_bytes()
    else:
        console.print(f"[bold cyan]正在下载静态数据表包: staticlib_{ver}.wmbundle ...[/bold cyan]")
        resp = sess.get(url, headers=HTTP_HEADERS, timeout=120)
        resp.raise_for_status()
        raw_bytes = resp.content
        raw_cache.write_bytes(raw_bytes)
        console.print(f"[green]✓ 下载完成:[/green] {raw_cache.name} ({len(raw_bytes) / (1024*1024):.2f} MB)")

    entries = parse_wmbundle(raw_bytes)
    console.print(f"[cyan]正在解密并格式化导出 {len(entries)} 张数据表至 {out_dir} ...[/cyan]")

    counts: Counter = Counter()
    exported_tables: Dict[str, List[str]] = {}
    errors: List[str] = []

    for raw_name, payload in entries:
        prefix, table_name = _split_table_prefix(raw_name)
        if languages and prefix not in languages:
            continue

        try:
            dec = wm_decrypt(payload, decompress=True)
            text = dec.decode("utf-8")
            sub_dir = out_dir / prefix
            sub_dir.mkdir(parents=True, exist_ok=True)

            # 尝试解析 JSON 并以 indent=2 格式化输出
            try:
                obj = json.loads(text)
                dst = sub_dir / f"{table_name}.json"
                dst.write_text(json.dumps(obj, indent=2, ensure_ascii=False), encoding="utf-8")
            except json.JSONDecodeError:
                dst = sub_dir / f"{table_name}.txt"
                dst.write_text(text, encoding="utf-8")

            counts[prefix] += 1
            exported_tables.setdefault(prefix, []).append(table_name)
        except Exception as exc:
            errors.append(f"{raw_name}: {exc}")

    index_data = {
        "static_lib_version": ver,
        "source_url": url,
        "total_tables": sum(counts.values()),
        "languages": sorted(counts.keys()),
        "counts": dict(counts),
        "tables": {k: sorted(v) for k, v in sorted(exported_tables.items())},
    }
    index_path.write_text(json.dumps(index_data, indent=2, ensure_ascii=False), encoding="utf-8")

    summary = ", ".join(f"{k}: {v}" for k, v in sorted(counts.items()))
    console.print(f"[bold green]★ 静态数据表导出完成: 共 {sum(counts.values())} 张 ({summary})[/bold green]")
    if errors:
        console.print(f"[yellow]⚠ 解析异常条目 ({len(errors)}): {errors[:5]}[/yellow]")
    return dict(counts)


def _save_text_asset(name: str, raw_bytes: bytes, target_dir: Path) -> Path:
    """将 Unity TextAsset 保存为格式化 JSON（若合法）或纯文本。"""
    target_dir.mkdir(parents=True, exist_ok=True)
    # 清理文件名末尾重复扩展名（如 card_config_1001.json）
    stem = name[:-5] if name.lower().endswith(".json") else name
    text = raw_bytes.decode("utf-8", errors="replace").lstrip("\ufeff")
    try:
        obj = json.loads(text)
        dst = target_dir / f"{stem}.json"
        dst.write_text(json.dumps(obj, indent=2, ensure_ascii=False), encoding="utf-8")
        return dst
    except json.JSONDecodeError:
        ext = ".txt" if "." not in name else ""
        dst = target_dir / f"{name}{ext}"
        dst.write_text(text, encoding="utf-8")
        return dst


def extract_bundle_configs(
    gate: GateInfo,
    ab_remote: Dict[str, str],
    bcfg_bundles: Dict[str, List],
    map_deps: Dict[str, List],
    out_dir: Path,
    session: Optional[requests.Session] = None,
    force: bool = False,
) -> Dict[str, int]:
    """
    提取并格式化保存核心清单与配置类 AssetBundle 内的全部 JSON/文本配置至 MasterData/Config/。
    """
    sess = session or requests.Session()
    out_dir.mkdir(parents=True, exist_ok=True)

    # 1. 保存核心远端清单为格式化 JSON
    manifests_to_save = {
        "gate.json": gate.raw,
        "ab_remote.json": ab_remote,
        "bundle_config.json": bcfg_bundles,
        "map_dependencies.json": map_deps,
    }
    for fname, obj in manifests_to_save.items():
        if obj:
            (out_dir / fname).write_text(json.dumps(obj, indent=2, ensure_ascii=False), encoding="utf-8")

    # 2. 提取配置类 AssetBundle 中的 TextAsset
    marker_path = out_dir / ".config_bundles_state.json"
    state: Dict[str, str] = {}
    if marker_path.is_file() and not force:
        try:
            state = json.loads(marker_path.read_text(encoding="utf-8"))
        except Exception:
            state = {}

    extracted_counts: Dict[str, int] = {}
    for ab_name, subdir in CONFIG_BUNDLES:
        if ab_name not in ab_remote:
            continue
        url = ab_remote[ab_name].rstrip("/") + "/" + quote(ab_name, safe="/-_.")
        meta = bcfg_bundles.get(ab_name)
        ver_tag = meta[0] if isinstance(meta, list) and meta else url

        if not force and state.get(ab_name) == ver_tag:
            console.print(f"[green]✓ 配置包已是最新，跳过:[/green] {ab_name}")
            continue

        console.print(f"[cyan]正在提取配置包: {ab_name} ...[/cyan]")
        try:
            resp = sess.get(url, headers=HTTP_HEADERS, timeout=60)
            resp.raise_for_status()
            env = UnityPy.load(resp.content)
            target_dir = out_dir / subdir if subdir else out_dir
            cnt = 0
            for obj in env.objects:
                if obj.type.name != "TextAsset":
                    continue
                ta = obj.read()
                script = ta.m_Script
                raw = script.encode("utf-8", "surrogateescape") if isinstance(script, str) else bytes(script)
                if is_wm_encrypted_zlib(raw):
                    raw = wm_decrypt(raw, decompress=True)
                _save_text_asset(ta.m_Name, raw, target_dir)
                cnt += 1
            extracted_counts[ab_name] = cnt
            state[ab_name] = ver_tag
            console.print(f"  [green]✓ 已导出 {cnt} 个配置文件 -> {target_dir}[/green]")
        except Exception as exc:
            console.print(f"  [red]✗ 配置包 {ab_name} 提取失败: {exc}[/red]")

    marker_path.write_text(json.dumps(state, indent=2, ensure_ascii=False), encoding="utf-8")
    return extracted_counts


def extract_hotfix_dll(
    hot_conf: HotConfInfo,
    hotfix_dir: Path,
    csharp_dir: Path,
    cache_dir: Path,
    session: Optional[requests.Session] = None,
    force: bool = False,
    decompile: bool = True,
    ref_dir: Optional[Path] = None,
) -> Optional[Path]:
    """
    下载并解密最新 ILRuntime 热更程序集 WMHotRelease_<ver>.dll。
    若检测到 ilspycmd 且 decompile=True，则自动反编译 C# 源码至 MasterData/CSharp/。
    """
    if not hot_conf.dll_url:
        return None

    sess = session or requests.Session()
    hotfix_dir.mkdir(parents=True, exist_ok=True)
    cache_dir.mkdir(parents=True, exist_ok=True)

    dll_filename = hot_conf.dll_url.rsplit("/", 1)[-1]
    raw_cache = cache_dir / dll_filename
    dec_path = hotfix_dir / f"WMHotRelease_{hot_conf.dll_version}.dll"

    if not force and dec_path.is_file() and dec_path.stat().st_size > 0:
        console.print(f"[green]✓ 热更 DLL 已存在 (v{hot_conf.dll_version}):[/green] {dec_path.name}")
    else:
        if not force and raw_cache.is_file() and raw_cache.stat().st_size > 0:
            raw = raw_cache.read_bytes()
        else:
            console.print(f"[bold cyan]正在下载热更 DLL (v{hot_conf.dll_version}): {dll_filename} ...[/bold cyan]")
            resp = sess.get(hot_conf.dll_url, headers=HTTP_HEADERS, timeout=120)
            resp.raise_for_status()
            raw = resp.content
            if hot_conf.dll_md5:
                actual_md5 = hashlib.md5(raw).hexdigest().lower()
                if actual_md5 != hot_conf.dll_md5.lower():
                    console.print(f"[yellow]⚠ DLL MD5 校验差异: 期望 {hot_conf.dll_md5}, 实际 {actual_md5}[/yellow]")
            raw_cache.write_bytes(raw)

        dec = wm_decrypt(raw, decompress=True) if is_wm_encrypted_zlib(raw) else raw
        dec_path.write_bytes(dec)
        magic = dec[:2].decode("ascii", errors="replace")
        console.print(
            f"[bold green]✓ 热更 DLL 解密完成:[/bold green] {dec_path.name} "
            f"({len(dec) / (1024*1024):.2f} MB, magic={magic!r})"
        )

    if decompile:
        ilspy = shutil.which("ilspycmd")
        if not ilspy:
            console.print("[dim]未检测到 ilspycmd，跳过热更 DLL 的 C# 反编译（已保留明文 .dll）。[/dim]")
        else:
            out_proj = csharp_dir / f"WMHotRelease_{hot_conf.dll_version}"
            if not force and out_proj.is_dir() and any(out_proj.glob("*.csproj")):
                console.print(f"[green]✓ 热更 C# 工程已反编译:[/green] {out_proj}")
            else:
                if force and out_proj.is_dir():
                    shutil.rmtree(out_proj, ignore_errors=True)
                out_proj.mkdir(parents=True, exist_ok=True)
                cmd = [ilspy, "-p", "--nested-directories", "--disable-updatecheck"]
                if ref_dir and ref_dir.is_dir():
                    cmd.extend(["-r", str(ref_dir)])
                    console.print(
                        f"[cyan]正在调用 ilspycmd 反编译 {dec_path.name} (依赖目录: {ref_dir}) -> {out_proj} ...[/cyan]"
                    )
                else:
                    console.print(f"[cyan]正在调用 ilspycmd 反编译 {dec_path.name} -> {out_proj} ...[/cyan]")
                cmd.extend(["-o", str(out_proj), str(dec_path)])
                res = subprocess.run(
                    cmd,
                    stdout=subprocess.PIPE,
                    stderr=subprocess.PIPE,
                    text=True,
                    check=False,
                )
                if res.returncode == 0:
                    cs_count = sum(1 for _ in out_proj.rglob("*.cs"))
                    console.print(f"[bold green]★ 热更 C# 源码反编译完成: {cs_count} 个 .cs 文件 -> {out_proj}[/bold green]")
                else:
                    console.print(f"[yellow]⚠ ilspycmd 返回非零 ({res.returncode}): {res.stderr[:240]}[/yellow]")

    return dec_path
