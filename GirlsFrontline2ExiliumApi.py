"""《少女前线2：追放》服务端版本接口与 CDN 下载模块。"""

from __future__ import annotations

import hashlib
import threading
import time
from dataclasses import dataclass
from pathlib import Path
from typing import Any

import requests
from requests.adapters import HTTPAdapter

import GirlsFrontline2ExiliumConfig as C

_tls = threading.local()


def get_session() -> requests.Session:
    sess = getattr(_tls, "session", None)
    if sess is None:
        sess = requests.Session()
        adapter = HTTPAdapter(pool_connections=64, pool_maxsize=64)
        sess.mount("http://", adapter)
        sess.mount("https://", adapter)
        sess.headers.update(C.HTTP_HEADERS)
        _tls.session = sess
    return sess


@dataclass(frozen=True)
class ClientResInfo:
    platform_key: str
    platform_label: str
    type_id: int
    ab_dir: str
    cr_dir: str
    res_version: str
    client_res_ver: str
    ab_ver: str
    stc_version: str
    binary_version: str
    cdn_base: str
    oss_base: str
    raw: dict[str, Any]

    @property
    def bases(self) -> list[str]:
        out = [self.cdn_base.rstrip("/")]
        if self.oss_base and self.oss_base.rstrip("/") != out[0]:
            out.append(self.oss_base.rstrip("/"))
        return out

    def version_txt_urls(self) -> list[str]:
        return [f"{b}/{self.ab_dir}/{self.ab_ver}/Version.txt" for b in self.bases]

    def codes_zip_urls(self) -> list[str]:
        return [f"{b}/{self.cr_dir}/{self.client_res_ver}/{C.CODES_ZIP_NAME}" for b in self.bases]

    def lua_zip_urls(self) -> list[str]:
        return [f"{b}/{self.cr_dir}/{self.client_res_ver}/{C.LUA_ZIP_NAME}" for b in self.bases]

    def stc_zip_urls(self) -> list[str]:
        return [f"{b}/data/{self.stc_version}/{C.STC_ZIP_NAME}" for b in self.bases]

    def bt_zip_urls(self) -> list[str]:
        if not self.binary_version:
            return []
        bin_num = self.binary_version.split(".")[-1]
        return [f"{b}/BinFile/{bin_num}/{C.BT_ZIP_NAME}" for b in self.bases]


@dataclass(frozen=True)
class VersionEntry:
    rel_path: str
    md5: str
    size: int
    file_ver: str

    @property
    def ext(self) -> str:
        return Path(self.rel_path).suffix.lower()

    @property
    def is_bundle(self) -> bool:
        return self.ext == ".bundle"

    @property
    def is_gf(self) -> bool:
        return self.ext == ".gf"

    @property
    def is_catalog(self) -> bool:
        return self.ext == ".bin" and "catalog" in self.rel_path.lower()

    def build_urls(self, info: ClientResInfo) -> list[str]:
        return [f"{b}/{info.ab_dir}/{self.file_ver}/{self.rel_path}" for b in info.bases]


def _parse_res_version(res_version: str) -> tuple[str, str]:
    """解析 '4.0.5171.15428.29758' -> ('15428', '29758')"""
    parts = [p for p in res_version.strip().split(".") if p]
    if len(parts) < 5:
        raise ValueError(f"无法解析 ResVersion: {res_version}")
    return parts[-2], parts[-1]


def fetch_client_res(
    platform_key: str = C.DEFAULT_PLATFORM,
    version: str | None = None,
    channel_id: int = C.DEFAULT_CHANNEL_ID,
    custom_cdn: str | None = None,
) -> ClientResInfo:
    """请求 /zone/client_res_v1 获取指定平台最新资源版本与 CDN 地址。"""
    plat = C.get_platform_info(platform_key)
    ver = version or plat["default_version"]
    params = {
        "type_id": plat["type_id"],
        "version": ver,
        "game_channel_id": channel_id,
    }
    resp = get_session().get(C.CLIENT_RES_API, params=params, timeout=C.HTTP_TIMEOUT)
    resp.raise_for_status()
    payload = resp.json()
    if payload.get("code") != 0 or not payload.get("data"):
        raise RuntimeError(f"client_res_v1 返回异常: {payload}")
    data = payload["data"]

    res_ver = str(data.get("ResVersion") or "")
    cr_ver, ab_ver = _parse_res_version(res_ver)
    stc_ver = str(data.get("StcVersion") or "")
    bin_ver = str(data.get("BinaryVersion") or "")

    # PC / iOS 接口的 BinaryVersion 可能为空，自动从 Android 接口补全以便获取 BT.zip
    if not bin_ver and platform_key != "android":
        try:
            and_plat = C.PLATFORMS["android"]
            r2 = get_session().get(
                C.CLIENT_RES_API,
                params={
                    "type_id": and_plat["type_id"],
                    "version": and_plat["default_version"],
                    "game_channel_id": channel_id,
                },
                timeout=C.HTTP_TIMEOUT,
            )
            if r2.status_code == 200:
                bin_ver = str((r2.json().get("data") or {}).get("BinaryVersion") or "")
        except Exception:
            pass

    cdn_base = (custom_cdn or data.get("ResUrlCdn") or "").rstrip("/")
    oss_base = str(data.get("ResUrlOss") or "").rstrip("/")

    return ClientResInfo(
        platform_key=plat["key"],
        platform_label=plat["label"],
        type_id=plat["type_id"],
        ab_dir=plat["ab_dir"],
        cr_dir=plat["cr_dir"],
        res_version=res_ver,
        client_res_ver=cr_ver,
        ab_ver=ab_ver,
        stc_version=stc_ver,
        binary_version=bin_ver,
        cdn_base=cdn_base,
        oss_base=oss_base,
        raw=data,
    )


def fetch_server_config(
    platform_key: str = C.DEFAULT_PLATFORM,
    version: str | None = None,
    channel_id: int = C.DEFAULT_CHANNEL_ID,
) -> dict[str, Any]:
    """请求 POST /config 获取服务端公共配置。"""
    plat = C.get_platform_info(platform_key)
    body = {
        "game_channel_id": channel_id,
        "version": version or plat["default_version"],
        "type_id": plat["type_id"],
    }
    resp = get_session().post(C.SERVER_CONFIG_API, json=body, timeout=C.HTTP_TIMEOUT)
    resp.raise_for_status()
    return resp.json()


def download_bytes(
    urls: list[str],
    timeout: int = C.HTTP_TIMEOUT,
    retries: int = C.DEFAULT_RETRIES,
) -> bytes:
    """按顺序尝试从主/备 URL 下载内容到内存，失败自动指数退避重试。"""
    last_err: Exception | None = None
    sess = get_session()
    attempts = max(1, retries)
    for attempt in range(1, attempts + 1):
        for url in urls:
            try:
                r = sess.get(url, timeout=timeout)
                if r.status_code == 200:
                    return r.content
                last_err = RuntimeError(f"HTTP {r.status_code}: {url}")
            except Exception as exc:  # noqa: BLE001
                last_err = exc
        if attempt < attempts:
            time.sleep(min(0.5 * (2 ** (attempt - 1)), 8.0))
    raise RuntimeError(f"下载失败（已重试 {attempts} 次）: {last_err}")


def download_file(
    urls: list[str],
    dest: Path,
    expected_size: int = 0,
    expected_md5: str = "",
    force: bool = False,
    timeout: int = C.HTTP_TIMEOUT,
    retries: int = C.DEFAULT_RETRIES,
) -> Path:
    """流式下载文件到本地，支持 Range 断点续传、主备 CDN 切换、指数退避重试与 MD5 校验。"""
    dest.parent.mkdir(parents=True, exist_ok=True)
    if not force and dest.is_file():
        if expected_size <= 0 or dest.stat().st_size == expected_size:
            if not expected_md5:
                return dest
            if file_md5(dest).lower() == expected_md5.lower():
                return dest

    last_err: Exception | None = None
    sess = get_session()
    tmp = dest.with_suffix(dest.suffix + ".part")
    attempts = max(1, retries)

    for attempt in range(1, attempts + 1):
        for url in urls:
            try:
                headers: dict[str, str] = {}
                existing = tmp.stat().st_size if tmp.is_file() else 0
                if expected_size > 0 and existing >= expected_size:
                    tmp.unlink(missing_ok=True)
                    existing = 0
                if existing > 0:
                    headers["Range"] = f"bytes={existing}-"

                with sess.get(url, headers=headers, stream=True, timeout=timeout) as r:
                    if r.status_code == 416:
                        tmp.unlink(missing_ok=True)
                        existing = 0
                        continue
                    if existing > 0 and r.status_code == 200:
                        tmp.unlink(missing_ok=True)
                        existing = 0
                    if r.status_code not in (200, 206):
                        last_err = RuntimeError(f"HTTP {r.status_code}: {url}")
                        continue

                    mode = "ab" if (existing > 0 and r.status_code == 206) else "wb"
                    with open(tmp, mode) as f:
                        for chunk in r.iter_content(chunk_size=128 * 1024):
                            if chunk:
                                f.write(chunk)

                total = tmp.stat().st_size if tmp.is_file() else 0
                if expected_size > 0 and total != expected_size:
                    last_err = RuntimeError(f"文件大小不匹配 ({total} != {expected_size}): {url}")
                    if total > expected_size:
                        tmp.unlink(missing_ok=True)
                    continue
                if expected_md5:
                    actual_md5 = file_md5(tmp)
                    if actual_md5.lower() != expected_md5.lower():
                        last_err = RuntimeError(f"MD5 不匹配 ({actual_md5} != {expected_md5}): {url}")
                        tmp.unlink(missing_ok=True)
                        continue

                tmp.replace(dest)
                return dest
            except Exception as exc:  # noqa: BLE001
                last_err = exc

        if attempt < attempts:
            time.sleep(min(0.5 * (2 ** (attempt - 1)), 8.0))

    tmp.unlink(missing_ok=True)
    raise RuntimeError(f"下载失败 {dest.name}（已重试 {attempts} 次）: {last_err}")


def file_md5(path: Path) -> str:
    h = hashlib.md5()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def fetch_version_manifest(
    info: ClientResInfo,
    cache_dir: Path = C.CACHE_DIR,
    refresh: bool = False,
) -> tuple[list[VersionEntry], Path]:
    """拉取并解析对应平台的 Version.txt 清单。"""
    cache_path = cache_dir / info.platform_key / f"Version_{info.ab_ver}.txt"
    if refresh or not cache_path.is_file():
        download_file(info.version_txt_urls(), cache_path, force=True)

    entries: list[VersionEntry] = []
    for raw_line in cache_path.read_text(encoding="utf-8", errors="replace").splitlines():
        line = raw_line.strip()
        if not line or "#" not in line:
            continue
        parts = line.split("#")
        if len(parts) < 4:
            continue
        rel = parts[0].replace("{0}/", "").lstrip("/")
        md5 = parts[1].strip()
        try:
            size = int(parts[2].strip())
        except ValueError:
            size = 0
        file_ver = parts[3].strip()
        entries.append(VersionEntry(rel_path=rel, md5=md5, size=size, file_ver=file_ver))

    return entries, cache_path
