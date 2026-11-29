from __future__ import annotations

import json
from pathlib import Path
from typing import Any

GAME_TITLE = "シノビネクサス / Shinovi Nexus X"
GAME_PACKAGE = "jp.hpgames.Nexus"
APP_ID = "20228"
DEFAULT_APP_VERSION = "1.0.2"
PLATFORM_ID_IOS = 1
PLATFORM_ID_ANDROID = 2
PLATFORM_ID_DMM = 3

# 平台配置映射（默认使用 PC / DMM 源）
DEFAULT_PLATFORM = "pc"
PLATFORM_CONFIGS: dict[str, dict[str, Any]] = {
    "pc": {
        "key": "pc",
        "platform_id": PLATFORM_ID_DMM,
        "platform_dir": "StandaloneWindows64",
        "label": "PC (DMM / StandaloneWindows64)",
    },
    "android": {
        "key": "android",
        "platform_id": PLATFORM_ID_ANDROID,
        "platform_dir": "Android",
        "label": "Android",
    },
    "ios": {
        "key": "ios",
        "platform_id": PLATFORM_ID_IOS,
        "platform_dir": "iOS",
        "label": "iOS",
    },
}
PLATFORM_CHOICES = tuple(PLATFORM_CONFIGS.keys())

# 服务端 API 与 CDN 配置（来源：Neon.NetworkConstants）
SERVER_API_BASE = "https://shinovi-nexus-game.marv-games.jp/api"
DEFAULT_CDN_BASE = "https://shinovi-nexus-cdn.marv-games.jp/production"
DEFAULT_PLATFORM_DIR = PLATFORM_CONFIGS[DEFAULT_PLATFORM]["platform_dir"]

# 版本认证码映射（来源：Neon.NetworkConstants..cctor）
CERTIFICATION_CODES: dict[str, str] = {
    "0.0.0": "4fpqugXKRGXtN2Gy",
    "0.0.1": "GAN6yjYUzwA0Izay",
    "0.9.0": "2PGjw3kzeBBGSN3L",
    "0.9.1": "0O0G3PIBLqw70GX8",
    "0.9.2": "VjuTCKcs2ooJy6Wr",
    "1.0.0": "GHqn97vP2ePBBu86",
    "1.0.1": "ulL5b9GbsHJzX5O1",
    "1.0.2": "X4DljLAYXW59QT7A",
}

# .pak 加密密钥与 HMAC 密钥（来源：Bullets.Neon.Cipher.CryptoUtil / Neon.MessagePackDataManager）
PAK_AES_KEY = b"sq4S6&(V4j27NKZt"
PAK_AES_IV = b"caJ#xk!Ts%!vx6SF"
PAK_HMAC_KEY = b"sczK%)Xz#+vQR9vqT3rG9y!d&yu&gs!7"

# 服务端响应 JWE 共享密钥（来源：Neon.NetworkCryptography..cctor）
API_JWE_SHARED_KEY = bytes.fromhex(
    "db3936533399aec9368cd61b2e77024f8fdc6bb7ca35192f7ac158e1617e914d"
)

# CriWare Atom/Mana 解密密钥（来源：Neon.SoundManager.SetDecrypterKey）
CRIWARE_DECRYPTER_KEY_INT = 0x0149BC840CBC3F74
CRIWARE_DECRYPTER_KEY_STR = str(CRIWARE_DECRYPTER_KEY_INT)
CRIWARE_DECRYPTER_KEY_HEX = f"0x{CRIWARE_DECRYPTER_KEY_INT:016X}"

# 目录结构
SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
ASSETS_ANDROID_DIR = ASSETS_DIR / DEFAULT_PLATFORM_DIR
MASTER_DIR = SCRIPT_DIR / "MasterData"
MASTER_TABLES_DIR = MASTER_DIR / "Tables"
MASTER_STORIES_DIR = MASTER_DIR / "Stories"
MASTER_LOCALIZATION_DIR = MASTER_DIR / "Localization"
MASTER_BATTLE_AI_DIR = MASTER_DIR / "BattleAI"
MASTER_INTERACTION_DIR = MASTER_DIR / "Interaction"
MASTER_SCRIPTABLE_DIR = MASTER_DIR / "ScriptableTables"
MASTER_MAP_LAYOUT_DIR = MASTER_DIR / "MapLayout"
MASTER_CONFIG_DIR = MASTER_DIR / "Config"
CACHE_DIR = SCRIPT_DIR / "Cache"

DEFAULT_JOBS = 16
HTTP_TIMEOUT = (15, 60)
MAX_RETRIES = 4
USER_AGENT = "UnityPlayer/6000.3.0f1 (UnityWebRequest/1.0, libcurl/8.5.0-DEV)"


def get_platform_info(platform: str = DEFAULT_PLATFORM) -> dict[str, Any]:
    """获取平台对应的 platform_id 与 CDN 目录名。"""
    key = (platform or DEFAULT_PLATFORM).strip().lower()
    if key not in PLATFORM_CONFIGS:
        raise ValueError(f"不支持的平台: {platform}（可选: {', '.join(PLATFORM_CHOICES)}）")
    return PLATFORM_CONFIGS[key]


def get_assets_platform_dir(platform: str = DEFAULT_PLATFORM) -> Path:
    """获取指定平台的 Assets 子目录（如 Assets/StandaloneWindows64）。"""
    return ASSETS_DIR / get_platform_info(platform)["platform_dir"]


def get_cache_platform_dir(platform: str = DEFAULT_PLATFORM) -> Path:
    """获取指定平台的缓存目录（避免不同平台的 .pak 索引互相覆盖）。"""
    return CACHE_DIR / get_platform_info(platform)["platform_dir"]


def ensure_dirs(platform: str = DEFAULT_PLATFORM) -> None:
    """确保所有输出与缓存目录已创建。"""
    for directory in (
        ASSETS_DIR,
        get_assets_platform_dir(platform),
        MASTER_DIR,
        MASTER_TABLES_DIR,
        MASTER_STORIES_DIR,
        MASTER_LOCALIZATION_DIR,
        MASTER_BATTLE_AI_DIR,
        MASTER_INTERACTION_DIR,
        MASTER_SCRIPTABLE_DIR,
        MASTER_MAP_LAYOUT_DIR,
        MASTER_CONFIG_DIR,
        CACHE_DIR,
        get_cache_platform_dir(platform),
    ):
        directory.mkdir(parents=True, exist_ok=True)


def find_default_apk(search_dir: Path | None = None) -> Path | None:
    """在指定目录（默认为脚本目录）自动查找 .apks 或 .apk 文件。"""
    base = search_dir or SCRIPT_DIR
    for pattern in ("*.apks", "*.apk"):
        candidates = sorted(base.glob(pattern))
        if candidates:
            return candidates[0]
    return None


def get_certification_code(app_version: str) -> str:
    """获取指定客户端版本号对应的认证码，未命中时回退至默认版本认证码。"""
    return CERTIFICATION_CODES.get(
        app_version, CERTIFICATION_CODES[DEFAULT_APP_VERSION]
    )


def write_json(path: Path, data: Any) -> None:
    """统一以 indent=2、UTF-8 格式写入 JSON 文件。"""
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(
        json.dumps(data, ensure_ascii=False, indent=2) + "\n",
        encoding="utf-8",
    )


def human_size(size: float) -> str:
    """将字节数格式化为人类可读字符串。"""
    value = float(size)
    for unit in ("B", "KB", "MB", "GB", "TB"):
        if abs(value) < 1024.0 or unit == "TB":
            return f"{value:.0f} B" if unit == "B" else f"{value:.2f} {unit}"
        value /= 1024.0
    return f"{value:.2f} TB"
