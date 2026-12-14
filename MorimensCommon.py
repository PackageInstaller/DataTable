#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《忘却前夜》（Morimens）公共配置、路径常量与通用工具。"""

from __future__ import annotations

import hashlib
import json
import threading
import time
from pathlib import Path
from typing import Any, Dict

import requests
from rich.console import Console
from rich.progress import DownloadColumn, Progress, ProgressColumn, TransferSpeedColumn
from rich.text import Text

GAME_TITLE = "忘却前夜 / Morimens"

SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
LUAC_DIR = SCRIPT_DIR / "Luac"
MASTER_DIR = SCRIPT_DIR / "MasterData"
PAINTING_DIR = SCRIPT_DIR / "Painting"
MANIFEST_PATH = ASSETS_DIR / ".manifest.json"

CARBON_URL = (
    "https://ww-hk-carbon-api.qookkagames.com/client/api.config.query"
    "?ver=1.3&df=json&gt=ng&cver=3.12.0&os={os}"
)
CDN_LIST = [
    "https://qz-z1g-cdn.qookkagames.com",
    "https://qz-z1g-alicdn.qookkagames.com",
]
DEFAULT_CHANNEL = "Z1G_2025_11_OB"
DEFAULT_PLATFORM = "windows"
DEFAULT_JOBS = 16
DEFAULT_DECRYPT_JOBS = 2
RETRY_COUNT = 5
CHUNK_SIZE = 1 << 20

GAME_ID = "10000245"
PRODUCT_CODE = "p11222"
STEAM_PKG = "com.lingxigames.z1.steam.global"
ANDROID_PKG = "com.qookkagames.z1.gp.hk"

UNITYCN_PASSWORD = b"514/wedsjjhfb#0v"
UNITY3D_SIGNATURE = b"#$unity3dchina!@"
LUASCRIPT_ARCHIVE_KEY = hashlib.md5(b"[];1dzoi3zutre3c8~w").digest()

# MasterData 脚本归属的组/文件标识
SCRIPT_GROUPS = ("Scripts",)
LANG_GROUP_PREFIX = "Lang_Text_"
ARCHIVE_ASSET_TO = "luascript_update.archive"
DEBUG_CONFIG_ASSET_TO = "config_debug.ab"
PORTRAIT_FULL_PREFIX = "artres/portraits/full/"

console = Console()
_tls = threading.local()


class TaskStatsColumn(ProgressColumn):
    """字节任务显示 MB/GB，文件任务显示个数。"""

    def render(self, task) -> Text:
        if task.fields.get("kind") == "files":
            completed = int(task.completed)
            total = int(task.total) if task.total is not None else 0
            width = len(str(total)) if total else 1
            return Text(f"{completed:{width}d}/{total} 个", style="progress.download")
        return DownloadColumn().render(task)


class TaskSpeedColumn(ProgressColumn):
    def render(self, task) -> Text:
        if task.fields.get("kind") == "files":
            return Text("")
        return TransferSpeedColumn().render(task)


class ProgressPump:
    """下载线程只改计数，单独线程定时刷新 Rich Progress 避免争锁卡顿。"""

    def __init__(self, progress: Progress, t_bytes, t_files):
        self.progress = progress
        self.t_bytes = t_bytes
        self.t_files = t_files
        self._bytes = 0
        self._files = 0
        self._lock = threading.Lock()
        self._stop = threading.Event()
        self._thr = threading.Thread(
            target=self._run, name="progress-pump", daemon=True
        )

    def add_bytes(self, n: int) -> None:
        if not n:
            return
        with self._lock:
            self._bytes = max(0, self._bytes + n)

    def add_file(self, n: int = 1) -> None:
        with self._lock:
            self._files += n

    def start(self) -> None:
        self._thr.start()

    def close(self) -> None:
        self._stop.set()
        self._thr.join(timeout=2)
        self._flush()

    def _run(self) -> None:
        while not self._stop.wait(0.15):
            self._flush()
        self._flush()

    def _flush(self) -> None:
        with self._lock:
            b, f = self._bytes, self._files
        self.progress.update(self.t_bytes, completed=b)
        self.progress.update(self.t_files, completed=f)


def session() -> requests.Session:
    s = getattr(_tls, "session", None)
    if s is None:
        s = requests.Session()
        s.headers.update({"User-Agent": "EjoySDK-http-client"})
        _tls.session = s
    return s


def md5_file(path: Path, chunk: int = CHUNK_SIZE) -> str:
    h = hashlib.md5()
    with path.open("rb") as f:
        while True:
            b = f.read(chunk)
            if not b:
                break
            h.update(b)
    return h.hexdigest()


def load_manifest(manifest_path: Path = MANIFEST_PATH) -> Dict[str, Any]:
    if not manifest_path.exists():
        return {}
    try:
        return json.loads(manifest_path.read_text(encoding="utf-8"))
    except Exception:
        return {}


def save_manifest(mani: Dict[str, Any], manifest_path: Path = MANIFEST_PATH) -> None:
    manifest_path.parent.mkdir(parents=True, exist_ok=True)
    tmp = manifest_path.with_suffix(".json.tmp")
    tmp.write_text(json.dumps(mani, ensure_ascii=False, indent=2), encoding="utf-8")
    tmp.replace(manifest_path)


def write_bytes_atomic(dest: Path, data: bytes) -> None:
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp = dest.with_name(dest.name + ".tmp")
    tmp.write_bytes(data)
    tmp.replace(dest)


def file_nonempty(path: Path) -> bool:
    try:
        return path.is_file() and path.stat().st_size > 0
    except OSError:
        return False


def is_luat0_bytes(data: bytes) -> bool:
    return len(data) >= 162 and data[:6] == b"\x1bLuaT0"


def is_luat0(path: Path) -> bool:
    try:
        with path.open("rb") as f:
            return f.read(6) == b"\x1bLuaT0"
    except OSError:
        return False


def fmt_dur(seconds: float) -> str:
    if seconds < 0:
        seconds = 0.0
    if seconds < 10:
        return f"{seconds:.2f}s"
    if seconds < 60:
        return f"{seconds:.1f}s"
    m, sec = divmod(int(seconds), 60)
    if m < 60:
        return f"{m}m{sec:02d}s"
    h, m = divmod(m, 60)
    return f"{h}h{m:02d}m"


def now_str() -> str:
    return time.strftime("%Y-%m-%d %H:%M:%S")
