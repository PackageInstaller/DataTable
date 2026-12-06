#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《湮灭：边境线》（Trinity Gears: Perimeter）版本网关与远端资产清单模块。

网络清单链路：
1. gate.json:
   https://cdn.trinitygears.cn/p05_gate/online_normal/gate.json
   - staticLibVersion / staticDownloadUrls -> 静态数据表包 (staticlib_<ver>.wmbundle)
   - hotConf.<PLATFORM> (ANDROID_IL2CPP / IOS_IL2CPP):
     * dllVersion / dllMD5 / dllDownloadUrls -> ILRuntime 热更 DLL (WMHotRelease_<ver>.dll)
     * bundleVer / bundleUrl / bundleRemoteUrl -> 远端资源映射表 (*_ab_remote.json)
2. ab_remote.json:
   字典结构 {filename: cdn_base_dir_url}，涵盖全部 .ab / .zip / .mp4 / .json / .dll。
3. bundle_config.json:
   核心 Bundle 校验表 {"platform": "...", "bundles": {name: [md5, size, *deps]}}。
4. map_dependengcies.json:
   地图 Bundle 校验表 {map_ab_name: [md5, size, *deps]}。
"""
from __future__ import annotations

import json
from dataclasses import dataclass, field
from pathlib import Path
from typing import Dict, List, Optional, Tuple
from urllib.parse import quote

import requests

DEFAULT_GATE_URL = "https://cdn.trinitygears.cn/p05_gate/online_normal/gate.json"
DEFAULT_PLATFORM = "ANDROID_IL2CPP"

HTTP_HEADERS = {
    "User-Agent": "UnityPlayer/2018.4.36f1 (UnityWebRequest/1.0, libcurl/7.52.0-DEV)",
    "Accept": "*/*",
}


@dataclass
class HotConfInfo:
    """单个平台的热更配置。"""
    platform: str
    dll_version: int
    dll_md5: str
    dll_url: str
    bundle_ver: int
    bundle_url: str
    bundle_remote_url: str
    inject_fix: str = ""


@dataclass
class GateInfo:
    """gate.json 解析结果。"""
    state: str
    address: str
    static_lib_version: int
    static_lib_url: str
    prepare_lib_version: int
    prepare_lib_url: str
    hot_confs: Dict[str, HotConfInfo] = field(default_factory=dict)
    raw: Dict = field(default_factory=dict)

    def get_hot_conf(self, platform: str = DEFAULT_PLATFORM) -> HotConfInfo:
        if platform not in self.hot_confs:
            avail = ", ".join(sorted(self.hot_confs.keys()))
            raise KeyError(f"gate.json 中不存在平台 {platform}，可用平台: {avail}")
        return self.hot_confs[platform]


@dataclass
class RemoteAssetItem:
    """远端可下载资产条目。"""
    name: str
    base_url: str
    category: str
    md5: str = ""
    size: int = 0
    is_core: bool = False
    is_zip: bool = False
    deps: List[str] = field(default_factory=list)

    @property
    def url(self) -> str:
        base = self.base_url if self.base_url.endswith("/") else self.base_url + "/"
        # 文件名可能含空格（如 "assets-textmesh pro.ab"），需要 URL 编码
        return base + quote(self.name, safe="/-_.")


def classify_asset(name: str) -> str:
    """按文件名归类资产类型，用于目录分流与 --category 筛选。"""
    low = name.lower()
    if low.endswith(".mp4"):
        return "video"
    if low.startswith(("audiovoice_", "audioeffect_", "v_")) and low.endswith(".zip"):
        return "audio"
    if low.startswith("map") and low.endswith(".zip"):
        return "map"
    if low.startswith(("unitspine", "cardpaint", "hot_uispine")):
        return "spine"
    if low.endswith(".zip"):
        return "zip"
    if low.endswith(".ab"):
        return "ab"
    if low.endswith(".json"):
        return "config"
    if low.endswith(".dll"):
        return "dll"
    return "other"


def fetch_json(url: str, session: Optional[requests.Session] = None, timeout: int = 30) -> Dict:
    """请求并解析远端 JSON。"""
    sess = session or requests.Session()
    resp = sess.get(url, headers=HTTP_HEADERS, timeout=timeout)
    resp.raise_for_status()
    return resp.json()


def fetch_gate(
    gate_url: str = DEFAULT_GATE_URL,
    session: Optional[requests.Session] = None,
    cache_path: Optional[Path] = None,
    force: bool = False,
) -> GateInfo:
    """获取并解析 gate.json。"""
    if cache_path and cache_path.is_file() and not force:
        raw = json.loads(cache_path.read_text(encoding="utf-8"))
    else:
        raw = fetch_json(gate_url, session=session)
        if cache_path:
            cache_path.parent.mkdir(parents=True, exist_ok=True)
            cache_path.write_text(json.dumps(raw, indent=2, ensure_ascii=False), encoding="utf-8")

    hot_confs: Dict[str, HotConfInfo] = {}
    for plat, hc in (raw.get("hotConf") or {}).items():
        if not isinstance(hc, dict):
            continue
        hot_confs[plat] = HotConfInfo(
            platform=plat,
            dll_version=int(hc.get("dllVersion", 0)),
            dll_md5=str(hc.get("dllMD5", "")),
            dll_url=str(hc.get("dllDownloadUrls", "")),
            bundle_ver=int(hc.get("bundleVer", 0)),
            bundle_url=str(hc.get("bundleUrl", "")),
            bundle_remote_url=str(hc.get("bundleRemoteUrl", "")),
            inject_fix=str(hc.get("injectFix", "")),
        )

    return GateInfo(
        state=str(raw.get("state", "")),
        address=str(raw.get("address", "")),
        static_lib_version=int(raw.get("staticLibVersion", 0)),
        static_lib_url=str(raw.get("staticDownloadUrls", "")),
        prepare_lib_version=int(raw.get("prepareLibVersion", 0)),
        prepare_lib_url=str(raw.get("prepareDownloadUrls", "")),
        hot_confs=hot_confs,
        raw=raw,
    )


def fetch_remote_manifests(
    hot_conf: HotConfInfo,
    cache_dir: Path,
    session: Optional[requests.Session] = None,
    force: bool = False,
) -> Tuple[Dict[str, str], Dict[str, List], Dict[str, List]]:
    """
    获取并缓存 ab_remote.json、bundle_config.json 与 map_dependengcies.json。
    返回: (ab_remote_map, bundle_config_bundles, map_deps_map)
    """
    cache_dir.mkdir(parents=True, exist_ok=True)
    ab_remote_path = cache_dir / f"{hot_conf.platform}_{hot_conf.bundle_ver}_ab_remote.json"
    bcfg_path = cache_dir / f"{hot_conf.platform}_{hot_conf.bundle_ver}_bundle_config.json"
    mdeps_path = cache_dir / f"{hot_conf.platform}_{hot_conf.bundle_ver}_map_dependencies.json"

    if ab_remote_path.is_file() and not force:
        ab_remote = json.loads(ab_remote_path.read_text(encoding="utf-8"))
    else:
        ab_remote = fetch_json(hot_conf.bundle_remote_url, session=session)
        ab_remote_path.write_text(json.dumps(ab_remote, indent=2, ensure_ascii=False), encoding="utf-8")

    bcfg_url = (ab_remote.get("bundle_config.json") or hot_conf.bundle_url).rstrip("/") + "/bundle_config.json"
    if bcfg_path.is_file() and not force:
        bcfg_raw = json.loads(bcfg_path.read_text(encoding="utf-8"))
    else:
        bcfg_raw = fetch_json(bcfg_url, session=session)
        bcfg_path.write_text(json.dumps(bcfg_raw, indent=2, ensure_ascii=False), encoding="utf-8")
    bcfg_bundles = bcfg_raw.get("bundles", {}) if isinstance(bcfg_raw, dict) else {}

    map_deps: Dict[str, List] = {}
    if "map_dependengcies.json" in ab_remote:
        mdeps_url = ab_remote["map_dependengcies.json"].rstrip("/") + "/map_dependengcies.json"
        if mdeps_path.is_file() and not force:
            map_deps = json.loads(mdeps_path.read_text(encoding="utf-8"))
        else:
            try:
                map_deps = fetch_json(mdeps_url, session=session)
                mdeps_path.write_text(json.dumps(map_deps, indent=2, ensure_ascii=False), encoding="utf-8")
            except Exception:
                map_deps = {}

    return ab_remote, bcfg_bundles, map_deps


def build_asset_list(
    ab_remote: Dict[str, str],
    bcfg_bundles: Dict[str, List],
    include_dll: bool = False,
    include_json: bool = False,
) -> List[RemoteAssetItem]:
    """合并 ab_remote.json 与 bundle_config.json 生成统一资产列表。"""
    items: List[RemoteAssetItem] = []
    for name in sorted(ab_remote.keys()):
        low = name.lower()
        if not include_dll and low.endswith(".dll"):
            continue
        if not include_json and low.endswith(".json"):
            continue

        base_url = ab_remote[name]
        meta = bcfg_bundles.get(name)
        md5 = ""
        size = 0
        deps: List[str] = []
        is_core = meta is not None
        if isinstance(meta, list) and len(meta) >= 2:
            md5 = str(meta[0])
            try:
                size = int(meta[1])
            except (ValueError, TypeError):
                size = 0
            deps = [str(x) for x in meta[2:]]

        items.append(
            RemoteAssetItem(
                name=name,
                base_url=base_url,
                category=classify_asset(name),
                md5=md5,
                size=size,
                is_core=is_core,
                is_zip=low.endswith(".zip"),
                deps=deps,
            )
        )
    return items
