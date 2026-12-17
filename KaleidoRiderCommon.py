#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《追逐卡蕾多》（KaleidoRIDER）公共常量、路径配置与工具函数。"""

from __future__ import annotations

import json
import os
import tempfile
import threading
from pathlib import Path
from typing import Any, Dict, List, Optional

from rich.console import Console

GAME_TITLE = "追逐卡蕾多 / KaleidoRIDER"
ROOT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = ROOT_DIR / "Assets"
MASTER_DIR = ROOT_DIR / "MasterData"
PAKS_CACHE_DIR = ASSETS_DIR / ".paks_cache"
MANIFEST_PATH = ASSETS_DIR / ".manifest.json"
MASTER_STATE_PATH = MASTER_DIR / ".masterdata_state.json"
VERSION_STATE_PATH = ROOT_DIR / "version_state.json"

DEFAULT_OBB_APK = ROOT_DIR / "split_obbassets.apk"
OBB_INNER_NAME = "assets/main.obb.png"

# 来自 KaleidoRIDER/Config/DefaultGameOnline.ini & BaseVersion.txt / Version.txt
GAME_ID = 925012801
DOLPHIN_CHANNEL = 1241084448
PUFFER_CHANNEL = 1847668084
PATCH_PUFFER_CHANNEL = 775957350
APPDIFF_PUFFER_CHANNEL = 335591306

DEFAULT_APP_VERSION = "1.21057.101.0"
DEFAULT_RES_VERSION = "1.21057.101.1"
DEFAULT_ENV = "prod"
DEFAULT_PLATFORM = "auto"
DEFAULT_PC_REGION = "global"
DEFAULT_LANG = "zh-CN"

# Level Infinite / WeGame PC Miniloader & Repo Manifest 常量（自 Miniloader0.0.6.506.exe & VersionService.exe 逆向）
MINI_TEA_KEY = b"3.14159265358979"
TEA_DELTA = 0x9E3779B9
PC_REPO_API_BASE = "https://sg-launcher.playerinfinite.com/api/v1"
PC_REPO_REFERER = "https://sg-launcher.playerinfinite.com/"

PC_REPO_ENDPOINTS: Dict[str, Dict[str, Any]] = {
    "global": {
        "launcher_game_id": 7000070,
        "game_id": 6000070,
        "branch_id": 1,
        "region_id": 10001,
        "channel_id": 1,
        "api_base": PC_REPO_API_BASE,
        "referer": PC_REPO_REFERER,
        "miniloader_url": "https://launcher.kaleidorider.com/PC/Miniloader0.0.6.506.exe",
        "label": "PC Global (Level Infinite)",
    },
    "tw": {
        "launcher_game_id": 7000071,
        "game_id": 6000071,
        "branch_id": 1,
        "region_id": 10001,
        "channel_id": 1,
        "api_base": PC_REPO_API_BASE,
        "referer": PC_REPO_REFERER,
        "miniloader_url": "https://launcher.kaleidorider.com/PC/TW_Miniloader0.0.6.507.exe",
        "label": "PC TW (Level Infinite)",
    },
}

ENV_ENDPOINTS: Dict[str, Dict[str, Any]] = {
    "prod": {
        "dolphin_host": "download.925012801-1-1.dmpplat.com",
        "dolphin_service": 1,
        "dolphin_unit": 1,
        "puffer_host": "puffer.925012801-11-1.dmpplat.com",
        "puffer_service": 11,
        "puffer_unit": 1,
        "port": 8085,
        "app_version": DEFAULT_APP_VERSION,
        "res_version": DEFAULT_RES_VERSION,
        "dolphin_channel": DOLPHIN_CHANNEL,
        "puffer_channel": PUFFER_CHANNEL,
        "patch_puffer_channel": PATCH_PUFFER_CHANNEL,
        "appdiff_puffer_channel": APPDIFF_PUFFER_CHANNEL,
        "label": "Prod 正式服 (Global)",
    },
    "pre-intl": {
        "dolphin_host": "pre-download.925012801-1-2.dmpplat.com",
        "dolphin_service": 1,
        "dolphin_unit": 2,
        "puffer_host": "pre-puffer.925012801-11-2.dmpplat.com",
        "puffer_service": 11,
        "puffer_unit": 2,
        "port": 8085,
        "app_version": DEFAULT_APP_VERSION,
        "res_version": DEFAULT_RES_VERSION,
        "dolphin_channel": DOLPHIN_CHANNEL,
        "puffer_channel": PUFFER_CHANNEL,
        "patch_puffer_channel": PATCH_PUFFER_CHANNEL,
        "appdiff_puffer_channel": APPDIFF_PUFFER_CHANNEL,
        "label": "Pre-Intl 海外预发布",
    },
    "cn": {
        "dolphin_host": "download.925012801-1-1.gcloudsvcs.com",
        "dolphin_service": 1,
        "dolphin_unit": 1,
        "puffer_host": "puffer.925012801-11-1.gcloudsvcs.com",
        "puffer_service": 11,
        "puffer_unit": 1,
        "port": 8085,
        "app_version": "1.11057.101.0",
        "res_version": "1.11057.101.0",
        "dolphin_channel": 766498061,
        "puffer_channel": 909579019,
        "patch_puffer_channel": 1986185304,
        "appdiff_puffer_channel": 949115437,
        "label": "CN 国服 (Android 1.11057)",
    },
    "pre-cn": {
        "dolphin_host": "pre-download.925012801-1-2.gcloudsvcs.com",
        "dolphin_service": 1,
        "dolphin_unit": 2,
        "puffer_host": "pre-puffer.925012801-11-2.gcloudsvcs.com",
        "puffer_service": 11,
        "puffer_unit": 2,
        "port": 8085,
        "app_version": "1.11057.101.0",
        "res_version": "1.11057.101.0",
        "dolphin_channel": 766498061,
        "puffer_channel": 909579019,
        "patch_puffer_channel": 1986185304,
        "appdiff_puffer_channel": 949115437,
        "label": "Pre-CN 国内预发布",
    },
}

MASTER_CHUNK_IDS = (1, 6, 400)

# UE4.26 Pak v11 Index & Encrypted Block AES-256-ECB 密钥（自 libUE4.so 还原）
PAK_AES_KEY = bytes.fromhex(
    "c8a777a149e96faaa6fd914da5e5e390f6182b61068d7330a6b06ac330c38a0f"
)

LIBOOZ_CANDIDATES: List[str] = [
    os.environ.get("KALEIDO_LIBOOZ", ""),
    "/home/rikka/UnpackTools/UnityLive2DExtractor/UnityLive2DExtractorMod_net9_linux64/libooz.so",
    str(ROOT_DIR / "libooz.so"),
]

DEFAULT_JOBS = 128
DEFAULT_TIMEOUT = 30

console = Console()
_tls = threading.local()


def fmt_bytes(n: int) -> str:
    val = float(n)
    for unit in ("B", "KiB", "MiB", "GiB", "TiB"):
        if abs(val) < 1024.0 or unit == "TiB":
            return f"{val:.2f} {unit}" if unit != "B" else f"{int(val)} B"
        val /= 1024.0
    return f"{n} B"


def load_json_safe(path: Path, default: Any = None) -> Any:
    try:
        if path.is_file():
            return json.loads(path.read_text(encoding="utf-8"))
    except Exception:
        pass
    return default


def write_bytes_atomic(path: Path, data: bytes) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    fd, tmp_name = tempfile.mkstemp(prefix=".tmp_", dir=str(path.parent))
    try:
        with os.fdopen(fd, "wb") as f:
            f.write(data)
        os.replace(tmp_name, path)
    except Exception:
        try:
            os.unlink(tmp_name)
        except OSError:
            pass
        raise


def write_json_atomic(path: Path, payload: Any) -> None:
    text = json.dumps(payload, ensure_ascii=False, indent=2) + "\n"
    write_bytes_atomic(path, text.encode("utf-8"))


def normalize_pak_relpath(mount_point: str, rel_path: str) -> str:
    """将 UE4 MountPoint（如 ../../../ 或 ../../../KaleidoRIDER/）与 Pak 内相对路径合并为规范逻辑路径。"""
    mp = mount_point.replace("\\", "/").strip()
    while mp.startswith("../"):
        mp = mp[3:]
    while mp.startswith("./"):
        mp = mp[2:]
    mp = mp.strip("/")
    rp = rel_path.replace("\\", "/").lstrip("/")
    return f"{mp}/{rp}" if mp else rp


def ver_str_to_u64(ver: str) -> int:
    parts = [int(x) for x in ver.strip().split(".")]
    while len(parts) < 4:
        parts.append(0)
    return (
        ((parts[0] & 0xFFFF) << 48)
        | ((parts[1] & 0xFFFF) << 32)
        | ((parts[2] & 0xFFFF) << 16)
        | (parts[3] & 0xFFFF)
    )


def u64_to_ver_str(val: int) -> str:
    if val <= 0:
        return "0.0.0.0"
    return (
        f"{(val >> 48) & 0xFFFF}."
        f"{(val >> 32) & 0xFFFF}."
        f"{(val >> 16) & 0xFFFF}."
        f"{val & 0xFFFF}"
    )


def parse_ver_tuple(ver: str) -> Tuple[int, ...]:
    parts: List[int] = []
    for p in str(ver or "").strip().split("."):
        try:
            parts.append(int(p))
        except ValueError:
            parts.append(0)
    while len(parts) < 4:
        parts.append(0)
    return tuple(parts)


def pick_max_version(*versions: str) -> str:
    cands = [str(v).strip() for v in versions if str(v or "").strip() and str(v).strip() != "0.0.0.0"]
    if not cands:
        return "0.0.0.0"
    return max(cands, key=parse_ver_tuple)


def update_version_state(env: str, updates: Dict[str, Any], path: Path = VERSION_STATE_PATH) -> Dict[str, Any]:
    state = load_json_safe(path, {})
    if not isinstance(state, dict):
        state = {}
    envs = state.setdefault("envs", {})
    cur_env = envs.setdefault(env, {})
    for k, v in updates.items():
        if isinstance(v, dict) and isinstance(cur_env.get(k), dict):
            cur_env[k].update(v)
        else:
            cur_env[k] = v
    write_json_atomic(path, state)
    return state
