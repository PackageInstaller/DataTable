from __future__ import annotations

import json
import math
import shutil
import time
import zipfile
from collections.abc import Callable
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path

import requests
from rich.console import Console
from rich.progress import Progress

from EclipseCrypto import md5_bytes, restore_payload, stored_size
from EclipseManifest import FileInfo, parse_binary_manifest, parse_text_manifest

CDN_ROOT = "http://cdn-onigao-4.iqigame.com/Onigao/Update"
CDN_PLATFORM = "Android"
VERSION_PATH = "version-Android.txt"
MANIFEST_PATH = "{res_version}/patch/{res_version}_patch_manifest.bytes"
MANIFEST_HASH_PATH = "{res_version}/patch/{res_version}_patch_manifest.bytes.hash"
ASSET_PREFIXES = ("assets/bundles/", "assets/Media/")
DEFAULT_TIMEOUT = (15, 180)
PART_MIN_SIZE = 16 * 1024 * 1024
PART_SIZE = 4 * 1024 * 1024
MAX_PARTS = 24
PART_WORKERS = 6
RETRIES = 5
RETRY_BACKOFF = 1.5
STATE_FILE = ".assets_state.json"


class AssetManager:
    """把 APK 内置资产与 CDN 热更资产合并、去干扰头后还原到 Assets/ 目录。"""

    def __init__(
        self,
        assets_dir: Path,
        apk_path: Path | None = None,
        cdn_root: str = CDN_ROOT,
        platform: str = CDN_PLATFORM,
        cache_dir: Path | None = None,
        console: Console | None = None,
    ):
        self.assets_dir = Path(assets_dir)
        self.apk_path = Path(apk_path) if apk_path else None
        self.cdn_root = cdn_root.rstrip("/")
        self.platform = platform
        self.cache_dir = Path(cache_dir) if cache_dir else None
        self.console = console or Console()
        self.assets_dir.mkdir(parents=True, exist_ok=True)
        if self.cache_dir is not None:
            self.cache_dir.mkdir(parents=True, exist_ok=True)
        self.state_file = self.assets_dir / STATE_FILE
        self.state: dict[str, str] = self._load_state()
        self.session = requests.Session()
        self.session.headers.update({"User-Agent": "UnityPlayer/2021.3.34f1 (UnityWebRequest/1.0, libcurl/8.4.0-DEV)"})
        adapter = requests.adapters.HTTPAdapter(pool_connections=32, pool_maxsize=64, max_retries=0)
        self.session.mount("http://", adapter)
        self.session.mount("https://", adapter)

    # -- 状态 ---------------------------------------------------------------
    def _load_state(self) -> dict[str, str]:
        if not self.state_file.exists():
            return {}
        try:
            payload = json.loads(self.state_file.read_text(encoding="utf-8"))
            return {str(key): str(value) for key, value in payload.items()}
        except Exception:  # noqa: BLE001 - 状态文件损坏时直接重建
            return {}

    def save_state(self) -> None:
        try:
            self.state_file.write_text(json.dumps(self.state, ensure_ascii=False, indent=0), encoding="utf-8")
        except Exception:  # noqa: BLE001
            pass

    # -- CDN ---------------------------------------------------------------
    def url_for(self, rel_path: str, res_version: str) -> str:
        return f"{self.cdn_root}/{self.platform}/{res_version}/{rel_path}"

    def _read_cache(self, name: str) -> bytes | None:
        if self.cache_dir is None:
            return None
        path = self.cache_dir / name
        if not path.exists():
            return None
        return path.read_bytes()

    def _write_cache(self, name: str, payload: bytes) -> None:
        if self.cache_dir is None:
            return
        try:
            (self.cache_dir / name).write_bytes(payload)
        except Exception:  # noqa: BLE001 - 缓存失败不影响主流程
            pass

    def fetch_remote_version(self) -> dict[str, str]:
        try:
            response = self.session.get(f"{self.cdn_root}/{VERSION_PATH}", timeout=DEFAULT_TIMEOUT)
            response.raise_for_status()
            payload = response.json()
        except Exception:  # noqa: BLE001 - CDN 不可用时回落到本地缓存
            cached = self._read_cache("version-Android.json")
            if cached is None:
                raise
            return json.loads(cached.decode("utf-8"))
        self._write_cache("version-Android.json", json.dumps(payload).encode("utf-8"))
        return payload

    def fetch_remote_manifest(self, res_version: str) -> tuple[str, list[FileInfo]]:
        cache_name = f"patch_manifest_{res_version}.bytes"
        url = f"{self.cdn_root}/{self.platform}/" + MANIFEST_PATH.format(res_version=res_version)
        try:
            response = self.session.get(url, timeout=DEFAULT_TIMEOUT)
            response.raise_for_status()
            payload = response.content
            try:
                hash_url = f"{self.cdn_root}/{self.platform}/" + MANIFEST_HASH_PATH.format(res_version=res_version)
                expected = self.session.get(hash_url, timeout=DEFAULT_TIMEOUT).text.strip().lower()
            except Exception:  # noqa: BLE001 - hash 文件缺失时跳过校验
                expected = ""
            if expected and md5_bytes(payload) != expected:
                raise ValueError(f"清单 md5 校验失败: {url}")
        except Exception:  # noqa: BLE001 - CDN 不可用时回落到本地缓存
            cached = self._read_cache(cache_name)
            if cached is None:
                raise
            payload = cached
        else:
            self._write_cache(cache_name, payload)
        return parse_binary_manifest(payload)

    # -- APK ---------------------------------------------------------------
    def apk_members(self) -> dict[str, zipfile.ZipInfo]:
        if self.apk_path is None or not self.apk_path.exists():
            return {}
        members: dict[str, zipfile.ZipInfo] = {}
        with zipfile.ZipFile(self.apk_path, "r") as archive:
            for info in archive.infolist():
                if info.is_dir() or not info.filename.startswith(ASSET_PREFIXES):
                    continue
                members[info.filename[len("assets/"):]] = info
        return members

    def load_builtin_manifest(self) -> dict[str, FileInfo]:
        """读取 APK 内置的 patch_manifest，用于判断哪些热更文件可以直接复用 APK 版本。"""
        if self.apk_path is None or not self.apk_path.exists():
            return {}
        with zipfile.ZipFile(self.apk_path, "r") as archive:
            names = archive.namelist()
            candidates = [
                name for name in names
                if name.startswith("assets/patch/") and name.endswith("_patch_manifest_text.json")
            ]
            if not candidates:
                candidates = [
                    name for name in names
                    if name.startswith("assets/patch/") and name.endswith("_patch_manifest.bytes")
                ]
            if not candidates:
                return {}
            payload = archive.read(sorted(candidates)[0])
        if payload[:3] == b"PMD":
            _, entries = parse_binary_manifest(payload)
        else:
            _, entries = parse_text_manifest(payload)
        return {item.path: item for item in entries}

    # -- 主流程 -------------------------------------------------------------
    def sync(
        self,
        manifest: list[FileInfo],
        res_version: str,
        jobs: int = 12,
        force: bool = False,
        verify: bool = False,
        limit: int = 0,
        allow_apk: bool = True,
        progress: Progress | None = None,
        filter_fn: Callable[[str], bool] | None = None,
    ) -> dict[str, int]:
        members = self.apk_members() if allow_apk else {}
        builtin = self.load_builtin_manifest() if allow_apk else {}
        stats = {"apk": 0, "download": 0, "skip": 0, "fail": 0}

        pending: list[FileInfo] = []
        for info in manifest:
            if filter_fn is not None and not filter_fn(info.path):
                continue
            target = self.assets_dir / info.path
            expected_size = stored_size(info.size, info.path)
            cached = self.state.get(info.path)
            if (
                not force
                and target.exists()
                and target.stat().st_size == expected_size
                and (cached == info.md5.lower() or (cached is None and not verify))
            ):
                stats["skip"] += 1
                continue
            pending.append(info)
            if 0 < limit <= len(pending):
                break

        task = None
        if progress is not None:
            task = progress.add_task("[cyan]整合资产 (APK 内置 + CDN 热更)...", total=len(pending))

        apk_queue = [
            info for info in pending
            if info.path in members
            and builtin.get(info.path) is not None
            and builtin[info.path].md5.lower() == info.md5.lower()
        ]
        apk_paths = {info.path for info in apk_queue}
        download_queue = [info for info in pending if info.path not in apk_paths]

        if apk_queue:
            with zipfile.ZipFile(self.apk_path, "r") as archive:
                for info in apk_queue:
                    raw = archive.read(members[info.path])
                    stats["apk" if self._write_asset(info, raw) else "fail"] += 1
                    if progress is not None and task is not None:
                        progress.advance(task)

        if download_queue:
            def worker(info: FileInfo) -> tuple[FileInfo, bool, str]:
                try:
                    self._download_asset(info, res_version)
                    return info, True, ""
                except Exception as ex:  # noqa: BLE001 - 逐条反馈失败原因
                    return info, False, f"{type(ex).__name__}: {ex}"

            with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
                futures = [pool.submit(worker, info) for info in download_queue]
                for future in as_completed(futures):
                    info, ok, message = future.result()
                    stats["download" if ok else "fail"] += 1
                    if not ok:
                        self.console.print(f"[yellow]下载失败[/yellow] {info.path}: {message}")
                    if progress is not None and task is not None:
                        progress.advance(task)

        self.save_state()
        return stats

    def _write_asset(self, info: FileInfo, raw: bytes) -> bool:
        if info.md5 and md5_bytes(raw) != info.md5.lower():
            self.console.print(f"[yellow]md5 不匹配，已跳过[/yellow] {info.path}")
            return False
        payload = restore_payload(raw, info.path)
        target = self.assets_dir / info.path
        target.parent.mkdir(parents=True, exist_ok=True)
        temp = target.with_name(target.name + ".tmp")
        temp.write_bytes(payload)
        temp.replace(target)
        self.state[info.path] = info.md5.lower()
        return True

    def _download_asset(self, info: FileInfo, res_version: str) -> None:
        url = self.url_for(info.path, res_version)
        target = self.assets_dir / info.path
        if info.size <= PART_MIN_SIZE:
            last_error: Exception | None = None
            for attempt in range(RETRIES):
                try:
                    response = self.session.get(url, timeout=DEFAULT_TIMEOUT)
                    response.raise_for_status()
                    if not self._write_asset(info, response.content):
                        raise ValueError("md5 校验失败")
                    return
                except Exception as ex:  # noqa: BLE001
                    last_error = ex
                    time.sleep(RETRY_BACKOFF ** attempt)
            raise RuntimeError(f"下载失败: {last_error}")

        # 大文件单连接会被 CDN 限速，拆成多段 Range 并发拉取
        parts = min(MAX_PARTS, max(2, math.ceil(info.size / PART_SIZE)))
        part_size = math.ceil(info.size / parts)
        bucket = target.parent / f".{target.name}.parts"
        bucket.mkdir(parents=True, exist_ok=True)
        try:
            def fetch_part(index: int) -> Path:
                start = index * part_size
                end = min(info.size, start + part_size) - 1
                part_path = bucket / f"{index:03d}"
                last_error: Exception | None = None
                for attempt in range(RETRIES):
                    try:
                        response = self.session.get(
                            url,
                            headers={"Range": f"bytes={start}-{end}"},
                            timeout=(15, 300),
                        )
                        response.raise_for_status()
                        payload = response.content
                        if len(payload) != end - start + 1:
                            raise ValueError(f"分段长度不符 ({len(payload)} != {end - start + 1})")
                        part_path.write_bytes(payload)
                        return part_path
                    except Exception as ex:  # noqa: BLE001
                        last_error = ex
                        time.sleep(RETRY_BACKOFF ** attempt)
                raise RuntimeError(f"分段 {index} 下载失败: {last_error}")

            with ThreadPoolExecutor(max_workers=min(PART_WORKERS, parts)) as pool:
                paths = sorted(pool.map(fetch_part, range(parts)))
            merged = bucket / "merged"
            with open(merged, "wb") as handle:
                for path in paths:
                    with open(path, "rb") as part:
                        shutil.copyfileobj(part, handle)
            raw = merged.read_bytes()
            if not self._write_asset(info, raw):
                raise ValueError("md5 校验失败")
        finally:
            shutil.rmtree(bucket, ignore_errors=True)

    # -- 便捷 ---------------------------------------------------------------
    def ensure_asset(self, rel_path: str, res_version: str, force: bool = False) -> Path:
        """确保单个资源已还原到 Assets/，供数据表与程序集抽取使用。"""
        target = self.assets_dir / rel_path
        if not force and target.exists() and target.stat().st_size > 0:
            return target
        _, entries = self.fetch_remote_manifest(res_version)
        info = next((item for item in entries if item.path == rel_path), None)
        if info is None:
            raise FileNotFoundError(f"CDN 清单中不存在 {rel_path}")
        expected_size = stored_size(info.size, rel_path)
        if not force and target.exists() and target.stat().st_size == expected_size:
            return target

        members = self.apk_members()
        builtin = self.load_builtin_manifest()
        local = builtin.get(rel_path)
        if rel_path in members and local is not None and local.md5.lower() == info.md5.lower():
            with zipfile.ZipFile(self.apk_path, "r") as archive:
                raw = archive.read(members[rel_path])
            if self._write_asset(info, raw):
                self.save_state()
                return target
        self._download_asset(info, res_version)
        self.save_state()
        return target