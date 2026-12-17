from __future__ import annotations

import hashlib
import json
import os
import threading
import time
import zlib
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Tuple
from urllib.parse import urljoin

import requests
from requests.adapters import HTTPAdapter
from rich.console import Console
from rich.progress import ProgressColumn
from rich.text import Text

GAME_TITLE = "芙娅之魂 / FyorasSouls"

SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
MASTER_DIR = SCRIPT_DIR / "MasterData"
MAPS_DIR = SCRIPT_DIR / "Maps"
ASSETS_MANIFEST_PATH = ASSETS_DIR / ".manifest.json"
RESPACK_STATE_PATH = ASSETS_DIR / ".respack_state.json"
MASTER_STATE_PATH = MASTER_DIR / ".masterdata_state.json"

DEFAULT_OS = "android"
DEFAULT_PLATFORM = "taptap"
DEFAULT_JOBS = 128
DEFAULT_RETRIES = 4
DEFAULT_TIMEOUT = 30
CHUNK_SIZE = 128 * 1024

HOT_CONFIG_URL_TMPL = "https://fyzhcdn.hicnhm.com/fyzh/config5/{os_name}/{platform}/config.json"
CDN_ROOT_DEFAULT = "https://fyzhcdn.hicnhm.com/fyzh/slm2pixels/"
RESPACK_BASE_URL = CDN_ROOT_DEFAULT + "respack/"
RESPACK_MANIFEST_URL = RESPACK_BASE_URL + "respack_manifest.json"
REMOTE_CONFIG_BIN_URL = CDN_ROOT_DEFAULT + "config/config.bin"
REMOTE_CONFIG_MSG_URL = CDN_ROOT_DEFAULT + "config/config_msg.json"

HOT_GROUPS: Tuple[str, ...] = ("build-in", "slm2pixels", "px-import")
ALL_ASSET_GROUPS: Tuple[str, ...] = ("build-in", "slm2pixels", "px-import", "respack")

console = Console()

_thread_local = threading.local()


def get_session() -> requests.Session:
    """获取当前线程复用的 HTTP Keep-Alive Session。"""
    sess: Optional[requests.Session] = getattr(_thread_local, "session", None)
    if sess is None:
        sess = requests.Session()
        sess.headers.update({"User-Agent": "Mozilla/5.0 (Linux; Android 13) AppleWebKit/537.36"})
        adapter = HTTPAdapter(pool_connections=64, pool_maxsize=64)
        sess.mount("https://", adapter)
        sess.mount("http://", adapter)
        _thread_local.session = sess
    return sess


def http_get_bytes(url: str, timeout: int = DEFAULT_TIMEOUT, retries: int = DEFAULT_RETRIES) -> bytes:
    """带重试的 GET 请求，返回完整响应字节（若服务器提供非分片 ETag 则校验 MD5）。"""
    last_err: Optional[Exception] = None
    for attempt in range(max(1, retries)):
        try:
            resp = get_session().get(url, timeout=timeout)
            resp.raise_for_status()
            data = resp.content
            etag = (resp.headers.get("ETag") or "").strip().strip('"')
            if len(etag) == 32 and all(c in "0123456789abcdefABCDEF" for c in etag):
                if hashlib.md5(data).hexdigest().lower() != etag.lower():
                    raise RuntimeError(f"ETag MD5 校验失败: {url}")
            return data
        except Exception as exc:
            last_err = exc
            if attempt + 1 >= retries:
                break
            time.sleep(0.4 * (attempt + 1))
    raise RuntimeError(f"GET 失败: {url} ({last_err})")


def http_get_json(url: str, timeout: int = DEFAULT_TIMEOUT, retries: int = DEFAULT_RETRIES) -> Any:
    """带重试的 JSON GET 请求。"""
    raw = http_get_bytes(url, timeout=timeout, retries=retries)
    return json.loads(raw.decode("utf-8"))


def download_stream_to_file(
    url: str,
    dest: Path,
    timeout: int = DEFAULT_TIMEOUT,
    retries: int = DEFAULT_RETRIES,
    progress_cb=None,
) -> Tuple[int, str]:
    """流式下载到大临时文件并返回 (bytes_written, md5_hex)。"""
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp_path = dest.with_name(dest.name + ".tmp")
    last_err: Optional[Exception] = None
    for attempt in range(max(1, retries)):
        try:
            h = hashlib.md5()
            written = 0
            with get_session().get(url, stream=True, timeout=timeout) as resp:
                resp.raise_for_status()
                with open(tmp_path, "wb") as f:
                    for chunk in resp.iter_content(chunk_size=CHUNK_SIZE):
                        if not chunk:
                            continue
                        f.write(chunk)
                        h.update(chunk)
                        written += len(chunk)
                        if progress_cb is not None:
                            progress_cb(len(chunk))
            os.replace(tmp_path, dest)
            return written, h.hexdigest()
        except Exception as exc:
            last_err = exc
            try:
                tmp_path.unlink(missing_ok=True)
            except OSError:
                pass
            if attempt + 1 >= retries:
                break
    raise RuntimeError(f"流式下载失败: {url} ({last_err})")


def fetch_platform_config(
    os_name: str = DEFAULT_OS,
    platform: str = DEFAULT_PLATFORM,
) -> Dict[str, Any]:
    """拉取 config.json（入口定义 hot_url 与 serverList_url）。"""
    url = HOT_CONFIG_URL_TMPL.format(os_name=os_name, platform=platform)
    cfg = http_get_json(url)
    hot_url = str(cfg.get("hot_url") or cfg.get("url") or "").rstrip("/") + "/"
    if not hot_url or hot_url == "/":
        raise RuntimeError(f"config.json 缺少 hot_url: {cfg}")
    cfg["hot_url"] = hot_url
    cfg["_config_url"] = url
    return cfg


def fetch_group_version_manifest(hot_url: str, group: str) -> Dict[str, Any]:
    url = urljoin(hot_url.rstrip("/") + "/", f"{group}.version.manifest")
    return http_get_json(url)


def fetch_group_project_manifest(hot_url: str, group: str) -> Dict[str, Any]:
    url = urljoin(hot_url.rstrip("/") + "/", f"{group}.project.manifest")
    return http_get_json(url)


def raw_inflate(data: bytes) -> bytes:
    """原样 raw-deflate (wbits=-15) 解压。"""
    return zlib.decompress(data, -15)


def unwrap_cc_asset(raw: bytes) -> Tuple[str, Any]:
    """解包 Cocos Creator 3.x import JSON (`cc.JsonAsset` / `cc.TextAsset`) 壳。"""
    doc = json.loads(raw.decode("utf-8"))
    if (
        isinstance(doc, list)
        and len(doc) >= 6
        and isinstance(doc[5], list)
        and doc[5]
        and isinstance(doc[5][0], list)
        and len(doc[5][0]) >= 3
    ):
        name = str(doc[5][0][1])
        payload = doc[5][0][2]
        return name, payload
    return "", doc


def safe_rel_path(name: str) -> str:
    """过滤危险路径片段并统一为 POSIX 相对路径。"""
    parts = [p for p in str(name).replace("\\", "/").split("/") if p not in ("", ".", "..")]
    return "/".join(parts) if parts else "unnamed"


def file_md5(path: Path) -> str:
    h = hashlib.md5()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(CHUNK_SIZE), b""):
            h.update(chunk)
    return h.hexdigest()


def load_json_safe(path: Path, default: Any = None) -> Any:
    if not path.is_file():
        return {} if default is None else default
    try:
        with open(path, "r", encoding="utf-8") as f:
            return json.load(f)
    except Exception:
        return {} if default is None else default


def write_bytes_atomic(path: Path, data: bytes) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_name(f".{path.name}.{os.getpid()}.{threading.get_ident()}.tmp")
    with open(tmp, "wb") as f:
        f.write(data)
    os.replace(tmp, path)


def write_json_atomic(path: Path, obj: Any, indent: Optional[int] = 2) -> None:
    text = json.dumps(obj, ensure_ascii=False, indent=indent)
    write_bytes_atomic(path, text.encode("utf-8"))


def save_json_atomic(path: Path, obj: Any) -> None:
    write_json_atomic(path, obj, indent=2)


def fmt_bytes(n: int | float) -> str:
    val = float(max(0, n))
    for unit in ("B", "KiB", "MiB", "GiB", "TiB"):
        if val < 1024.0 or unit == "TiB":
            return f"{val:.2f} {unit}" if unit != "B" else f"{int(val)} B"
        val /= 1024.0
    return f"{val:.2f} TiB"


def fmt_dur(seconds: float) -> str:
    s = max(0, int(seconds))
    m, sec = divmod(s, 60)
    h, m = divmod(m, 60)
    if h:
        return f"{h}h{m:02d}m{sec:02d}s"
    if m:
        return f"{m}m{sec:02d}s"
    return f"{sec}s"


def clean_stale_json_files(directory: Path, expected_rel_paths: Iterable[str]) -> int:
    """清理目录下已不在最新清单中的陈旧 .json 文件（忽略隐藏状态文件）。"""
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
            p.unlink()
            removed += 1
    # 清理空目录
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
