#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《リリコレX》（RelecolleX）公共常量、路径配置与网络/文件工具模块。"""
from __future__ import annotations

import json
import os
import re
import threading
import time
from pathlib import Path
from typing import Any, Dict, Iterable, Optional, Tuple

import requests
from requests.adapters import HTTPAdapter
from rich.console import Console
from rich.progress import ProgressColumn
from rich.text import Text

GAME_TITLE = "リリコレX / RelecolleX"

ROOT_DIR = Path(__file__).resolve().parent
DEFAULT_GAME_DIR = Path("/home/rikka/Games/RelecolleX")
ASSETS_DIR = ROOT_DIR / "Assets"
MASTER_DIR = ROOT_DIR / "MasterData"

DEFAULT_ENV_FILENAME = "EnvData.txt"
DEFAULT_CONSTS_FILENAME = "Consts.txt"
DEFAULT_BILLING_FILENAME = "BillingMode.txt"
DEFAULT_APK_NAMES = ("リリコレX_0.0.5.apk", "base.apk")

# 服务端与 Addressables CDN 配置（源自 MoanaApi.GetEnvUrls / EnvData）
DEFAULT_BASE_URL = "https://game.relecolle.jp"
DEFAULT_SERVER_URL = "https://game.relecolle.jp"
SERVER_DATA_BASE = f"{DEFAULT_BASE_URL}/client/pre/server_data"
GATE_INIT_URL = f"{DEFAULT_SERVER_URL}/pre/gate/init"
PRE_GACHA_API_URL = f"{DEFAULT_SERVER_URL}/api/pre/v1"

DEFAULT_PLATFORM = "StandaloneWindows64"
SUPPORTED_PLATFORMS: Tuple[str, ...] = ("StandaloneWindows64", "Android", "WebGL")
CATALOG_FILENAME = "catalog_0.bin"
CATALOG_HASH_FILENAME = "catalog_0.hash"
UNITY_RUNTIME_PATH_TOKEN = "{UnityEngine.AddressableAssets.Addressables.RuntimePath}"

DEFAULT_JOBS = 128
DEFAULT_RETRIES = 4
DEFAULT_TIMEOUT = 60
CHUNK_SIZE = 128 * 1024
HTTP_USER_AGENT = "UnityPlayer/6000.3.28f1"

UNITY_BUNDLE_MAGICS: Tuple[bytes, ...] = (
    b"UnityFS",
    b"UnityRaw",
    b"UnityWeb",
    b"UnityNEt",
)

ASSETS_MANIFEST_FILE = "assets_manifest.json"
ASSETS_STATE_FILE = ".assets_state.json"
MASTER_STATE_FILE = ".masterdata_state.json"

console = Console()
_thread_local = threading.local()


def mode_root(out_root: Optional[str | Path]) -> Path:
    """返回命令行输出根目录，默认为当前脚本所在目录。"""
    return Path(out_root).expanduser().resolve() if out_root else ROOT_DIR


def assets_platform_dir(
    out_root: Optional[str | Path] = None,
    platform: str = DEFAULT_PLATFORM,
) -> Path:
    """返回指定平台在 Assets/ 下的根目录。"""
    return mode_root(out_root) / "Assets" / platform


def master_dir(out_root: Optional[str | Path] = None) -> Path:
    """返回 MasterData 输出目录。"""
    return mode_root(out_root) / "MasterData"


def platform_catalog_url(platform: str = DEFAULT_PLATFORM, base_url: str = SERVER_DATA_BASE) -> str:
    return f"{base_url.rstrip('/')}/{platform}/{CATALOG_FILENAME}"


def platform_catalog_hash_url(platform: str = DEFAULT_PLATFORM, base_url: str = SERVER_DATA_BASE) -> str:
    return f"{base_url.rstrip('/')}/{platform}/{CATALOG_HASH_FILENAME}"


def resolve_input_file(filename: str, explicit_path: Optional[str | Path] = None) -> Optional[Path]:
    """按显式路径 -> 脚本目录 -> 默认游戏目录顺序查找输入文件。"""
    candidates = []
    if explicit_path:
        candidates.append(Path(explicit_path).expanduser())
    candidates.append(ROOT_DIR / filename)
    candidates.append(DEFAULT_GAME_DIR / filename)
    for path in candidates:
        if path.is_file():
            return path
    return None


def resolve_apk_path(explicit_apk: Optional[str | Path] = None) -> Optional[Path]:
    """自动定位游戏 APK 文件。"""
    candidates = []
    if explicit_apk:
        candidates.append(Path(explicit_apk).expanduser())
    for directory in (ROOT_DIR, DEFAULT_GAME_DIR):
        for name in DEFAULT_APK_NAMES:
            candidates.append(directory / name)
        if directory.is_dir():
            for p in sorted(directory.glob("*.apk")):
                candidates.append(p)
    for path in candidates:
        if path.is_file():
            return path
    return None


def is_unity_bundle_bytes(data: bytes) -> bool:
    """检查字节流前部是否符合 Unity AssetBundle 魔数。"""
    return any(data.startswith(m) for m in UNITY_BUNDLE_MAGICS)


def is_unity_bundle(path: Path) -> bool:
    """检查磁盘文件头部是否为有效的 Unity AssetBundle。"""
    try:
        with open(path, "rb") as f:
            head = f.read(16)
        return is_unity_bundle_bytes(head)
    except OSError:
        return False


def safe_rel_path(rel: str) -> str:
    """规范化并清洗相对路径，去除空白与不安全字符。"""
    parts = [p for p in str(rel).replace("\\", "/").split("/") if p not in ("", ".", "..")]
    cleaned = [re.sub(r'[<>:"|?*\x00-\x1f]+', "_", p).strip() for p in parts]
    return "/".join(p or "unnamed" for p in cleaned)


def write_bytes_atomic(path: Path, data: bytes) -> None:
    """原子写入二进制文件，防止中断产生损坏文件。"""
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_name(f".{path.name}.{os.getpid()}.{threading.get_ident()}.tmp")
    with open(tmp, "wb") as f:
        f.write(data)
    os.replace(tmp, path)


def write_json_atomic(path: Path, payload: Any, indent: Optional[int] = 2) -> None:
    """原子写出 UTF-8 JSON 文件（indent=2，末尾保留换行）。"""
    text = json.dumps(payload, ensure_ascii=False, indent=indent) + "\n"
    write_bytes_atomic(path, text.encode("utf-8"))


def load_json_file(path: Path) -> Dict[str, Any]:
    """读取 JSON 对象文件，缺失或损坏时返回空字典。"""
    try:
        data = json.loads(Path(path).read_text(encoding="utf-8-sig"))
    except Exception:
        return {}
    return data if isinstance(data, dict) else {}


def load_json_any(path: Path) -> Any:
    """读取任意 UTF-8 (含 BOM) JSON 文件。"""
    return json.loads(Path(path).read_text(encoding="utf-8-sig"))


def build_session(proxy: Optional[str] = None) -> requests.Session:
    """创建配置好连接池的 requests.Session。"""
    sess = requests.Session()
    sess.headers.update({"User-Agent": HTTP_USER_AGENT})
    if proxy:
        sess.proxies.update({"http": proxy, "https": proxy})
    adapter = HTTPAdapter(pool_connections=64, pool_maxsize=64)
    sess.mount("https://", adapter)
    sess.mount("http://", adapter)
    return sess


def get_session(proxy: Optional[str] = None) -> requests.Session:
    """获取当前线程复用的 HTTP Keep-Alive Session。"""
    sess: Optional[requests.Session] = getattr(_thread_local, "session", None)
    cur_proxy = getattr(_thread_local, "proxy", None)
    if sess is None or cur_proxy != proxy:
        sess = build_session(proxy=proxy)
        _thread_local.session = sess
        _thread_local.proxy = proxy
    return sess


def http_get_bytes(
    url: str,
    timeout: int = DEFAULT_TIMEOUT,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
) -> bytes:
    """带重试的 GET 请求，返回完整响应字节。"""
    last_err: Optional[Exception] = None
    for attempt in range(max(1, retries)):
        try:
            resp = get_session(proxy=proxy).get(url, timeout=timeout)
            resp.raise_for_status()
            return resp.content
        except Exception as exc:
            last_err = exc
            if attempt + 1 >= retries:
                break
            time.sleep(0.4 * (attempt + 1))
    raise RuntimeError(f"GET 失败: {url} ({last_err})")


def http_get_text(
    url: str,
    timeout: int = DEFAULT_TIMEOUT,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
) -> str:
    """带重试的 GET 文本请求。"""
    return http_get_bytes(url, timeout=timeout, retries=retries, proxy=proxy).decode("utf-8-sig")


def download_stream_to_file(
    url: str,
    dest: Path,
    timeout: int = DEFAULT_TIMEOUT,
    retries: int = DEFAULT_RETRIES,
    proxy: Optional[str] = None,
    progress_cb=None,
) -> int:
    """流式下载到大临时文件后原子替换到目标路径，返回写入字节数。"""
    dest = Path(dest)
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp_path = dest.with_name(f".{dest.name}.{os.getpid()}.{threading.get_ident()}.tmp")
    last_err: Optional[Exception] = None
    for attempt in range(max(1, retries)):
        try:
            written = 0
            with get_session(proxy=proxy).get(url, stream=True, timeout=timeout) as resp:
                resp.raise_for_status()
                with open(tmp_path, "wb") as f:
                    for chunk in resp.iter_content(chunk_size=CHUNK_SIZE):
                        if not chunk:
                            continue
                        f.write(chunk)
                        written += len(chunk)
                        if progress_cb is not None:
                            progress_cb(len(chunk))
            os.replace(tmp_path, dest)
            return written
        except Exception as exc:
            last_err = exc
            tmp_path.unlink(missing_ok=True)
            if attempt + 1 >= retries:
                break
            time.sleep(0.5 * (attempt + 1))
    raise RuntimeError(f"流式下载失败: {url} ({last_err})")


def fmt_bytes(n: int | float) -> str:
    """格式化字节数为可读单位。"""
    val = float(max(0, n))
    for unit in ("B", "KiB", "MiB", "GiB", "TiB"):
        if val < 1024.0 or unit == "TiB":
            return f"{val:.2f} {unit}" if unit != "B" else f"{int(val)} B"
        val /= 1024.0
    return f"{val:.2f} TiB"


def fmt_dur(seconds: float) -> str:
    """格式化秒数为紧凑耗时字符串。"""
    s = max(0, int(seconds))
    m, sec = divmod(s, 60)
    h, m = divmod(m, 60)
    if h:
        return f"{h}h{m:02d}m{sec:02d}s"
    if m:
        return f"{m}m{sec:02d}s"
    return f"{sec}s"


def clean_stale_json_files(directory: Path, expected_rel_paths: Iterable[str]) -> int:
    """清理目录下已不在最新集合中的陈旧 .json 文件（忽略隐藏文件）。"""
    if not directory.is_dir():
        return 0
    keep = {safe_rel_path(r) for r in expected_rel_paths}
    removed = 0
    for p in list(directory.rglob("*.json")):
        if not p.is_file():
            continue
        rel = p.relative_to(directory).as_posix()
        if rel.startswith("."):
            continue
        if rel not in keep:
            p.unlink(missing_ok=True)
            removed += 1
    for d in sorted((x for x in directory.rglob("*") if x.is_dir()), reverse=True):
        try:
            d.rmdir()
        except OSError:
            pass
    return removed


class TaskSpeedColumn(ProgressColumn):
    """基于 task.fields['dl_bytes'] 的字节速率显示列。"""

    def render(self, task) -> Text:
        elapsed = task.elapsed or 0.0
        dl_bytes = task.fields.get("dl_bytes", 0)
        if elapsed <= 0 or dl_bytes <= 0:
            return Text("  -- MiB/s", style="cyan")
        speed = dl_bytes / elapsed
        if speed >= 1024 * 1024:
            return Text(f"{speed / (1024 * 1024):5.1f} MiB/s", style="cyan")
        if speed >= 1024:
            return Text(f"{speed / 1024:5.1f} KiB/s", style="cyan")
        return Text(f"{speed:5.0f} B/s", style="cyan")
