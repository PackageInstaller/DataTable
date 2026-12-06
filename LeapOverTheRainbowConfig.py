"""《飞跃虹镜》配置常量与路径定义。"""

from __future__ import annotations

from pathlib import Path
from typing import Any

GAME_TITLE = "飞跃虹镜"
GAME_PACKAGE = "com.vaneplus.wonderworld"

SCRIPT_DIR = Path(__file__).resolve().parent
DEFAULT_APK_PATH = SCRIPT_DIR / "base.apk"
IL2CPP_CS_PATH = SCRIPT_DIR / "cs" / "il2cpp.cs"

ASSETS_DIR = SCRIPT_DIR / "Assets"
MASTER_DIR = SCRIPT_DIR / "MasterData"
TABLES_DIR = MASTER_DIR / "Tables"
STRINGS_DIR = MASTER_DIR / "Strings"
LUA_DIR = MASTER_DIR / "Lua"
MESSAGE_DIR = MASTER_DIR / "Message"
BEHAVIAC_DIR = MASTER_DIR / "Behaviac"
DHAO_DIR = MASTER_DIR / "Dhao"
HOTFIX_DIR = MASTER_DIR / "Hotfix"
CONFIG_DIR = MASTER_DIR / "Config"
PAINTING_DIR = SCRIPT_DIR / "Painting"
REFERENCE_DIR = SCRIPT_DIR / "dll"
CACHE_DIR = SCRIPT_DIR / ".cache_ww"

# 服务端区服与热更清单接口
DIR_SERVERS_API = "https://dir.os.vr.prod.ceeyoo.net/get/servers"
CDN_BASE_URL = "https://cdn.vr.ceeyoo.net"
DEFAULT_SERVER_NAME = "os-prod"
DEFAULT_GAME_VERSION = "1.3.1"
DEFAULT_DEVICE_ID = "c29fd4a6861b6910bf13f14585836be4"

# ResBundleInfo.json 的五个资源分区
ASSET_SECTIONS = ("main", "video", "audio", "data", "dhao")

# 角色全身立绘所在 Bundle（container 如 assets/arts/resources/ui/texture/characterview/古河诗音_01.png）
CHARACTERVIEW_BUNDLES = (
    "Main/ui_texture_characterview@.bundle",
    "Main/ui_texture_characterview_split@.bundle",
)
GACHA_PAINTING_BUNDLE = "Main/ui_texture_gachapainting@.bundle"

DEFAULT_PLATFORM = "android"
DEFAULT_JOBS = 32
DEFAULT_RETRIES = 4
HTTP_TIMEOUT = 30

PLATFORMS: dict[str, dict[str, Any]] = {
    "android": {
        "key": "android",
        "label": "Android",
        "os": "android",
        "package": "com.vaneplus.wonderworld",
        "res_addr_field": "res_addr_and",
        "audio_apk_prefix": "assets/Audio/GeneratedSoundBanks/Android",
    },
    "ios": {
        "key": "ios",
        "label": "iOS",
        "os": "ios",
        "package": "com.vaneplus.wonderworld.ios",
        "res_addr_field": "res_addr",
        "audio_apk_prefix": "assets/Audio/GeneratedSoundBanks/iOS",
    },
}

PLATFORM_CHOICES = tuple(PLATFORMS.keys())

HTTP_HEADERS = {
    "User-Agent": "UnityPlayer/2021.3.32f1 (UnityWebRequest/1.0, libcurl/7.84.0-DEV)",
    "Accept": "*/*",
    "X-Unity-Version": "2021.3.32f1",
}


def get_platform_info(platform_key: str) -> dict[str, Any]:
    key = (platform_key or DEFAULT_PLATFORM).lower()
    if key not in PLATFORMS:
        raise ValueError(f"不支持的平台: {platform_key}，可选: {', '.join(PLATFORM_CHOICES)}")
    return PLATFORMS[key]
