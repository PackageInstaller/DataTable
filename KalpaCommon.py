#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》（Kalpa of Universe）公共常量与工具函数模块。"""
from __future__ import annotations

import hashlib
import json
import os
import warnings
from pathlib import Path
from typing import Any, Dict, Optional

import UnityPy
import UnityPy.config
from rich.console import Console

warnings.filterwarnings("ignore", category=UserWarning, module="UnityPy")

console = Console()

ROOT_DIR = os.path.dirname(os.path.abspath(__file__))
MASTER_DIR = os.path.join(ROOT_DIR, "MasterData")
DLL_DIR = os.path.join(ROOT_DIR, "dll")
# 原生 FileDescriptorSet 缓存目录
SCHEMA_CACHE_DIR = os.path.join(MASTER_DIR, "schema")
CS_SCHEMA_NAMESPACE = "BlackJack.ConfigData"

# PC 端平台标识与 ServerSetting（来自 PC 客户端 StreamingAssets/Config/GameConfig.txt）
PLATFORM_NAME = "StandaloneWindows64"
SETTING_URL = (
    "http://tdjclient.zlongame.com/TDJ/android/android_gf_serversetting.txt"
)
UNITYCN_KEY_HEX = "426C61636B4A61636B54444A50726F6A"
TARGET_BUNDLE_NAME = "configdata_abs.b"
MANIFEST_BUNDLE_NAME = (
    "assets_gameproject_runtimeassets_bundledatastandalonewindows64_asset.b"
)

ASSETS_DIR = os.path.join(ROOT_DIR, "Assets")
HOT_UPDATE_DIR = os.path.join(ROOT_DIR, "HotUpdate")
HOT_UPDATE_REMOTE_DIR = f"HotUpdateDatas/Default/{PLATFORM_NAME}"
# hotupdate 模式下需要自动原地解密的 UnityCN AssetBundle
HOTUPDATE_AUTO_DECRYPT_BUNDLES = ("gameentryres.b", "gameentryscene.b")
HOTUPDATE_MAIN_DLL_NAME = "Assembly-CSharp.dll.bytes"
TABLES_SUBDIR = "Tables"
HOTFIX_DLL_SUBDIR = "HotFix"
HOTFIX_CSHARP_SUBDIR = "Assembly-CSharp"
HOTFIX_STATE_FILE = ".hotfix_dll_state.json"
ASSET_STATE_FILE = "assets_state.json"
ASSET_MANIFEST_FILE = "asset_manifest.json"
MASTER_STATE_FILE = ".master_state.json"
PAINTING_BUNDLE_KEYWORD = "heropainting"
UNITY_BUNDLE_MAGICS = (b"UnityFS", b"UnityRaw", b"UnityWeb", b"UnityNEt")
DEFAULT_JOBS = 64
DEFAULT_RETRIES = 3

os.makedirs(MASTER_DIR, exist_ok=True)

decrypt_key = bytes.fromhex(UNITYCN_KEY_HEX)
try:
    UnityPy.set_assetbundle_decrypt_key(decrypt_key)
except AttributeError:
    pass
try:
    UnityPy.config.UNITYCN_KEY = decrypt_key
except AttributeError:
    pass


def file_md5(path: Path) -> str:
    h = hashlib.md5()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest().upper()



def load_json_file(path: Path) -> Dict[str, Any]:
    """读一个 JSON 文件，失败返回 {}（状态文件损坏时按“没有状态”处理）。"""
    try:
        data = json.loads(Path(path).read_text(encoding="utf-8"))
    except Exception:
        return {}
    return data if isinstance(data, dict) else {}


def save_json_file(path: Path, data: Any) -> None:
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=1), encoding="utf-8")



def mode_root(out_root: Optional[str]) -> Path:
    return Path(out_root) if out_root else Path(ROOT_DIR)


def assets_platform_dir(out_root: Optional[str]) -> Path:
    return mode_root(out_root) / "Assets" / PLATFORM_NAME


def hotupdate_platform_dir(out_root: Optional[str]) -> Path:
    return mode_root(out_root) / "HotUpdate" / "Default" / PLATFORM_NAME


