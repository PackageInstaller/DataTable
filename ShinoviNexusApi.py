from __future__ import annotations

import threading
import time
from dataclasses import dataclass
from pathlib import Path
from typing import Any

import requests

import ShinoviNexusXConfig as C
import ShinoviNexusXCrypto as Crypto

_tls = threading.local()


def get_session() -> requests.Session:
    """获取线程隔离的 requests.Session。"""
    sess = getattr(_tls, "session", None)
    if sess is None:
        sess = requests.Session()
        sess.headers.update({"User-Agent": C.USER_AGENT})
        _tls.session = sess
    return sess


@dataclass(frozen=True)
class ServerBootstrapInfo:
    """服务端启动连接信息（来自 /api/connection 与 /api/version）。"""

    app_version: str
    resource_version: str
    api_domain: str
    cdn_base: str
    webview_domain: str
    contact_url: str
    microservice_endpoint: str
    server_time: str
    raw_connection: dict[str, Any]
    raw_version: dict[str, Any] | None = None


@dataclass(frozen=True)
class DownloadEntry:
    """CDN 索引 `.pak` 中的单条文件记录。"""

    name: str
    path: str
    size: int
    hash: str

    @property
    def is_master(self) -> bool:
        return "/Master" in self.path

    def build_url(self, cdn_base: str) -> str:
        """按 Neon.DownloadFileInfo.GetDownloadFilePath 规则拼接 CDN 下载地址。"""
        base = cdn_base.rstrip("/")
        rel_path = self.path if self.path.startswith("/") else f"/{self.path}"
        return f"{base}/resources{rel_path}/{self.name}.{self.hash}"


def post_api(
    endpoint: str,
    payload: dict[str, Any],
    api_base: str = C.SERVER_API_BASE,
    retries: int = C.MAX_RETRIES,
) -> dict[str, Any]:
    """向游戏服务端发送 JSON POST 请求并解密 JWE 响应。"""
    url = f"{api_base.rstrip('/')}/{endpoint.lstrip('/')}"
    sess = get_session()
    last_err: Exception | None = None
    for attempt in range(retries):
        try:
            resp = sess.post(
                url,
                json=payload,
                headers={
                    "Accept": "application/json",
                    "Content-Type": "application/json",
                },
                timeout=C.HTTP_TIMEOUT,
            )
            resp.raise_for_status()
            return Crypto.decrypt_api_jwe(resp.text)
        except Exception as exc:  # noqa: BLE001
            last_err = exc
            if attempt + 1 < retries:
                time.sleep(1.0 * (attempt + 1))
    raise RuntimeError(f"请求接口 {url} 失败: {last_err}") from last_err


def fetch_server_bootstrap(
    app_version: str = C.DEFAULT_APP_VERSION,
    platform_id: int = C.PLATFORM_ID_ANDROID,
    api_base: str = C.SERVER_API_BASE,
) -> ServerBootstrapInfo:
    """调用 /connection 与 /version 获取最新 CDN 域名与资源版本号 (rv)。"""
    cc = C.get_certification_code(app_version)
    conn_data = post_api(
        "/connection",
        {"av": app_version, "pf": platform_id, "cc": cc},
        api_base=api_base,
    )
    ver_data: dict[str, Any] | None = None
    try:
        ver_data = post_api(
            "/version",
            {"av": app_version, "pf": platform_id},
            api_base=api_base,
        )
    except Exception:  # noqa: BLE001
        ver_data = None

    rv = str((ver_data or {}).get("rv") or conn_data.get("rv") or "").strip()
    if not rv:
        raise RuntimeError(f"服务端响应缺少资源版本号 (rv): {conn_data}")

    cdn_base = str(conn_data.get("rdd") or C.DEFAULT_CDN_BASE).rstrip("/")
    return ServerBootstrapInfo(
        app_version=str((ver_data or {}).get("av") or app_version),
        resource_version=rv,
        api_domain=str(conn_data.get("ad") or ""),
        cdn_base=cdn_base,
        webview_domain=str(conn_data.get("wd") or ""),
        contact_url=str(conn_data.get("cu") or ""),
        microservice_endpoint=str(conn_data.get("msd") or ""),
        server_time=str((ver_data or {}).get("t") or conn_data.get("t") or ""),
        raw_connection=conn_data,
        raw_version=ver_data,
    )


def download_bytes(
    url: str,
    expected_size: int | None = None,
    expected_sha1: str | None = None,
    retries: int = C.MAX_RETRIES,
) -> bytes:
    """下载单个 CDN 文件并进行可选大小与 SHA-1 校验。"""
    sess = get_session()
    last_err: Exception | None = None
    for attempt in range(retries):
        try:
            resp = sess.get(url, timeout=C.HTTP_TIMEOUT)
            resp.raise_for_status()
            content = resp.content
            if expected_size is not None and expected_size > 0 and len(content) != expected_size:
                raise ValueError(f"文件大小不匹配: 期望 {expected_size}，实际 {len(content)}")
            if expected_sha1:
                actual_sha1 = Crypto.sha1_bytes(content)
                if actual_sha1.lower() != expected_sha1.lower():
                    raise ValueError(f"SHA-1 不匹配: 期望 {expected_sha1}，实际 {actual_sha1}")
            return content
        except Exception as exc:  # noqa: BLE001
            last_err = exc
            if attempt + 1 < retries:
                time.sleep(0.8 * (attempt + 1))
    raise RuntimeError(f"下载失败 {url}: {last_err}") from last_err


def download_to_file(
    url: str,
    dest: Path,
    expected_size: int | None = None,
    expected_sha1: str | None = None,
    retries: int = C.MAX_RETRIES,
) -> int:
    """流式下载文件到磁盘并执行原子替换与校验。"""
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp_path = dest.with_name(dest.name + ".dl.tmp")
    sess = get_session()
    last_err: Exception | None = None
    for attempt in range(retries):
        try:
            with sess.get(url, stream=True, timeout=C.HTTP_TIMEOUT) as resp:
                resp.raise_for_status()
                hasher = Crypto.hashlib.sha1()
                written = 0
                with open(tmp_path, "wb") as fp:
                    for chunk in resp.iter_content(chunk_size=1 << 18):
                        if not chunk:
                            continue
                        fp.write(chunk)
                        hasher.update(chunk)
                        written += len(chunk)
            if expected_size is not None and expected_size > 0 and written != expected_size:
                raise ValueError(f"文件大小不匹配: 期望 {expected_size}，实际 {written}")
            if expected_sha1:
                actual_sha1 = hasher.hexdigest()
                if actual_sha1.lower() != expected_sha1.lower():
                    raise ValueError(f"SHA-1 不匹配: 期望 {expected_sha1}，实际 {actual_sha1}")
            tmp_path.replace(dest)
            return written
        except Exception as exc:  # noqa: BLE001
            last_err = exc
            try:
                if tmp_path.exists():
                    tmp_path.unlink()
            except OSError:
                pass
            if attempt + 1 < retries:
                time.sleep(0.8 * (attempt + 1))
    raise RuntimeError(f"下载失败 {url}: {last_err}") from last_err


def fetch_index_manifest(
    cdn_base: str,
    resource_version: str,
    platform_dir: str = C.DEFAULT_PLATFORM_DIR,
    cache_dir: Path = C.CACHE_DIR,
    refresh: bool = False,
) -> tuple[list[DownloadEntry], Path]:
    """拉取并解密 `{rv}.pak` 索引清单（支持本地缓存）。"""
    cache_dir.mkdir(parents=True, exist_ok=True)
    local_pak = cache_dir / f"{resource_version}.pak"
    url = f"{cdn_base.rstrip('/')}/fileLists/{platform_dir}/{resource_version}.pak"

    if refresh or not local_pak.exists():
        raw = download_bytes(url)
        local_pak.write_bytes(raw)
    else:
        raw = local_pak.read_bytes()

    unpacked = Crypto.unpack_pak_msgpack(raw, verify_hmac=True)
    if not isinstance(unpacked, list):
        raise ValueError(f"索引清单结构异常，期望 list，实际 {type(unpacked).__name__}")

    entries: list[DownloadEntry] = []
    for item in unpacked:
        if not isinstance(item, dict):
            continue
        entries.append(
            DownloadEntry(
                name=str(item.get("name", "")),
                path=str(item.get("path", "")),
                size=int(item.get("size", 0)),
                hash=str(item.get("hash", "")),
            )
        )
    return entries, local_pak
