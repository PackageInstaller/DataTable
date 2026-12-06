"""《少女前线2：追放》配置常量与路径定义。"""

from __future__ import annotations

from pathlib import Path
from typing import Any

GAME_TITLE = "少女前线2：追放"
GAME_PACKAGE = "com.Sunborn.SnqxExilium"

SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
MASTER_DIR = SCRIPT_DIR / "MasterData"
TABLES_DIR = MASTER_DIR / "Tables"
LUA_DIR = MASTER_DIR / "Lua"
CODES_DIR = MASTER_DIR / "Codes"
HOTFIX_DIR = MASTER_DIR / "Hotfix"
BT_DIR = MASTER_DIR / "BT"
CONFIG_DIR = MASTER_DIR / "Config"
PAINTING_DIR = SCRIPT_DIR / "Painting"
REFERENCE_DIR = SCRIPT_DIR / "dll"
CACHE_DIR = SCRIPT_DIR / ".cache_gf2"

# 服务端配置接口
ZONEINFO_HOST = "https://gf2-zoneinfo.sunborngame.com"
CLIENT_RES_API = f"{ZONEINFO_HOST}/zone/client_res_v1"
SERVER_CONFIG_API = f"{ZONEINFO_HOST}/config"
DEFAULT_CHANNEL_ID = 5

# LuaScripts zip 名称 = MD5("LuaScripts").upper()
LUA_ZIP_NAME = "A5CFF04BAF8EAC27EF4D4716C075F344.zip"
CODES_ZIP_NAME = "Codes.zip"
STC_ZIP_NAME = "bk_stc_pb.zip"
BT_ZIP_NAME = "BT.zip"

# UnityCN 密钥（来自 Assembly-CSharp SetAssetBundleDecryptKey，备用）
UNITYCN_KEY = b"dTRdLUK*L21fdHRT"

DEFAULT_PLATFORM = "pc"
DEFAULT_JOBS = 256
DEFAULT_DECRYPT_JOBS = 8
DEFAULT_RETRIES = 4
HTTP_TIMEOUT = 30

PLATFORMS: dict[str, dict[str, Any]] = {
    "pc": {
        "key": "pc",
        "label": "PC (Windows)",
        "type_id": 3,
        "default_version": "4.0.5171.0.0",
        "ab_dir": "AssetBundles_Windows",
        "cr_dir": "ClientRes_Windows",
    },
    "android": {
        "key": "android",
        "label": "Android",
        "type_id": 1,
        "default_version": "4.0.5137.0.0",
        "ab_dir": "AssetBundles_Android",
        "cr_dir": "ClientRes_Android",
    },
    "ios": {
        "key": "ios",
        "label": "iOS",
        "type_id": 2,
        "default_version": "4.0.5213.0.0",
        "ab_dir": "AssetBundles_IOS",
        "cr_dir": "ClientRes_iOS",
    },
}

PLATFORM_CHOICES = tuple(PLATFORMS.keys())

HTTP_HEADERS = {
    "User-Agent": "UnityPlayer/2019.4.29f1 (UnityWebRequest/1.0, libcurl/7.52.0-DEV)",
    "Accept": "*/*",
    "X-Unity-Version": "2019.4.29f1",
}


def get_platform_info(platform_key: str) -> dict[str, Any]:
    key = (platform_key or DEFAULT_PLATFORM).lower()
    if key not in PLATFORMS:
        raise ValueError(f"不支持的平台: {platform_key}，可选: {', '.join(PLATFORM_CHOICES)}")
    return PLATFORMS[key]
