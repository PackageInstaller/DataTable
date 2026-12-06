"""《飞跃虹镜》区服版本接口、ResBundleInfo.json 清单解析与带重试/断点续传的并发下载器。"""

from __future__ import annotations

import hashlib
import json
import threading
import time
from dataclasses import dataclass
from pathlib import Path
from typing import Any

import requests
from requests.adapters import HTTPAdapter

import LeapOverTheRainbowConfig as C

_TLS = threading.local()


def _get_session() -> requests.Session:
    sess = getattr(_TLS, "session", None)
    if sess is None:
        sess = requests.Session()
        sess.headers.update(C.HTTP_HEADERS)
        adapter = HTTPAdapter(pool_connections=64, pool_maxsize=64)
        sess.mount("http://", adapter)
        sess.mount("https://", adapter)
        _TLS.session = sess
    return sess


@dataclass(frozen=True)
class ServerInfo:
    platform_key: str
    platform_label: str
    server_name: str
    game_version: str
    res_addr: str
    cdn_base: str
    raw: dict[str, Any]

    @property
    def res_version(self) -> str:
        tail = self.res_addr.rstrip("/").rsplit("/", 1)[-1]
        return tail.split("-", 1)[-1] if "-" in tail else tail

    def build_url(self, rel_path: str) -> str:
        rel = rel_path.lstrip("/")
        return f"{self.cdn_base.rstrip('/')}/{self.res_addr.strip('/')}/{rel}"

    def res_bundle_info_url(self) -> str:
        return self.build_url("ResBundleInfo.json")


@dataclass(frozen=True)
class BundleEntry:
    section: str
    name: str
    path: str
    md5: str
    crc: int
    length: int
    in_package: bool

    def build_url(self, info: ServerInfo) -> str:
        return info.build_url(self.path)


def fetch_server_info(
    platform_key: str = C.DEFAULT_PLATFORM,
    version: str | None = None,
    server_name: str = C.DEFAULT_SERVER_NAME,
    custom_cdn: str | None = None,
) -> ServerInfo:
    """请求 dir.os.vr.prod.ceeyoo.net/get/servers 获取最新热更资源路径。"""
    pinfo = C.get_platform_info(platform_key)
    req_ver = version or C.DEFAULT_GAME_VERSION
    params = {
        "c": pinfo["package"],
        "v": req_ver,
        "device": C.DEFAULT_DEVICE_ID,
        "channel": "0",
        "pchannel": "NA",
        "os": pinfo["os"],
    }
    resp = _get_session().post(C.DIR_SERVERS_API, params=params, timeout=C.HTTP_TIMEOUT)
    resp.raise_for_status()
    payload = resp.json()
    if payload.get("RESULT") != 1:
        raise RuntimeError(f"get/servers 返回异常: {payload}")

    dir_list = payload.get("DATA", {}).get("dirList") or []
    chosen = next((d for d in dir_list if d.get("server_name") == server_name), None)
    if chosen is None and dir_list:
        chosen = dir_list[0]
    if chosen is None:
        raise RuntimeError("get/servers 未返回有效区服信息")

    res_addr = str(chosen.get(pinfo["res_addr_field"]) or "").strip()
    if not res_addr:
        raise RuntimeError(f"区服 {chosen.get('server_name')} 缺少 {pinfo['res_addr_field']} 字段")

    cdn_base = (custom_cdn or chosen.get("cdn") or C.CDN_BASE_URL).strip().rstrip("/")
    return ServerInfo(
        platform_key=pinfo["key"],
        platform_label=pinfo["label"],
        server_name=str(chosen.get("server_name") or server_name),
        game_version=str(chosen.get("version") or req_ver),
        res_addr=res_addr,
        cdn_base=cdn_base,
        raw=payload,
    )


def download_bytes(
    urls: list[str] | str,
    expected_md5: str | None = None,
    retries: int = C.DEFAULT_RETRIES,
) -> bytes:
    """带指数退避重试的字节下载。"""
    url_list = [urls] if isinstance(urls, str) else list(urls)
    sess = _get_session()
    max_attempts = max(1, retries)
    last_err: Exception | None = None

    for attempt in range(1, max_attempts + 1):
        for url in url_list:
            try:
                resp = sess.get(url, timeout=C.HTTP_TIMEOUT)
                resp.raise_for_status()
                data = resp.content
                if expected_md5:
                    actual = hashlib.md5(data).hexdigest().lower()
                    if actual != expected_md5.lower():
                        raise ValueError(f"MD5 不匹配: 期望 {expected_md5}, 实际 {actual}")
                return data
            except Exception as exc:  # noqa: BLE001
                last_err = exc
        if attempt < max_attempts:
            time.sleep(min(0.5 * (2 ** (attempt - 1)), 8.0))

    raise RuntimeError(f"下载失败（已重试 {max_attempts} 次）({url_list[0]}): {last_err}")


def download_file(
    urls: list[str] | str,
    dest: Path,
    expected_size: int | None = None,
    expected_md5: str | None = None,
    force: bool = False,
    retries: int = C.DEFAULT_RETRIES,
) -> Path:
    """流式下载文件，支持断点续传、失败自动指数退避重试、MD5/大小校验与原子替换。"""
    url_list = [urls] if isinstance(urls, str) else list(urls)
    dest.parent.mkdir(parents=True, exist_ok=True)
    if not force and dest.is_file():
        if expected_size is None or expected_size <= 0 or dest.stat().st_size == expected_size:
            return dest

    sess = _get_session()
    tmp = dest.with_name(dest.name + ".part")
    max_attempts = max(1, retries)
    last_err: Exception | None = None

    for attempt in range(1, max_attempts + 1):
        for url in url_list:
            try:
                existing = tmp.stat().st_size if tmp.is_file() else 0
                if expected_size and existing > expected_size:
                    tmp.unlink(missing_ok=True)
                    existing = 0

                headers = {"Range": f"bytes={existing}-"} if existing > 0 else {}
                with sess.get(url, headers=headers, stream=True, timeout=C.HTTP_TIMEOUT) as resp:
                    if resp.status_code == 416:
                        tmp.unlink(missing_ok=True)
                        existing = 0
                        raise RuntimeError("HTTP 416 断点范围无效，重新下载")
                    resp.raise_for_status()
                    resumed = existing > 0 and resp.status_code == 206
                    mode = "ab" if resumed else "wb"
                    with open(tmp, mode) as f:
                        for chunk in resp.iter_content(chunk_size=256 * 1024):
                            if chunk:
                                f.write(chunk)

                if expected_size and expected_size > 0 and tmp.stat().st_size != expected_size:
                    got = tmp.stat().st_size
                    tmp.unlink(missing_ok=True)
                    raise ValueError(f"文件大小不匹配: 期望 {expected_size}, 实际 {got}")

                if expected_md5:
                    h = hashlib.md5()
                    with open(tmp, "rb") as f:
                        for chunk in iter(lambda: f.read(1024 * 1024), b""):
                            h.update(chunk)
                    actual = h.hexdigest().lower()
                    if actual != expected_md5.lower():
                        tmp.unlink(missing_ok=True)
                        raise ValueError(f"MD5 不匹配: 期望 {expected_md5}, 实际 {actual}")

                tmp.replace(dest)
                return dest
            except Exception as exc:  # noqa: BLE001
                last_err = exc
        if attempt < max_attempts:
            time.sleep(min(0.5 * (2 ** (attempt - 1)), 8.0))

    tmp.unlink(missing_ok=True)
    raise RuntimeError(f"下载失败（已重试 {max_attempts} 次）({url_list[0]}): {last_err}")


def parse_res_bundle_info(payload: dict[str, Any]) -> list[BundleEntry]:
    """解析 ResBundleInfo.json 的五个资源分区为扁平 BundleEntry 列表。"""
    entries: list[BundleEntry] = []
    for sec in C.ASSET_SECTIONS:
        for item in payload.get(sec) or ():
            path = str(item.get("path") or "").strip().replace("\\", "/")
            if not path:
                continue
            entries.append(
                BundleEntry(
                    section=sec,
                    name=str(item.get("name") or Path(path).name),
                    path=path,
                    md5=str(item.get("hash") or "").strip().lower(),
                    crc=int(item.get("crc") or 0),
                    length=int(item.get("length") or 0),
                    in_package=bool(item.get("inPackage", False)),
                )
            )
    return entries


def fetch_res_bundle_info(
    info: ServerInfo,
    cache_dir: Path = C.CACHE_DIR,
    refresh: bool = False,
    retries: int = C.DEFAULT_RETRIES,
) -> tuple[list[BundleEntry], dict[str, Any], Path]:
    """下载或读取缓存的远端 ResBundleInfo.json。"""
    cache_path = cache_dir / info.platform_key / f"ResBundleInfo_{info.res_version}.json"
    if refresh or not cache_path.is_file() or cache_path.stat().st_size == 0:
        download_file(info.res_bundle_info_url(), cache_path, force=True, retries=retries)
    payload = json.loads(cache_path.read_text(encoding="utf-8"))
    return parse_res_bundle_info(payload), payload, cache_path
