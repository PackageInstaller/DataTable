from __future__ import annotations

import io
import zipfile
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any

from rich.console import Console
from rich.progress import (
    BarColumn,
    DownloadColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
    TransferSpeedColumn,
)

import ShinoviNexusXApi as Api
import ShinoviNexusXConfig as C
import ShinoviNexusXCriWare as CriWare
import ShinoviNexusXCrypto as Crypto

_AUDIO_EXTS = (".acb", ".awb", ".acf")
_VIDEO_EXTS = (".usm",)


def _open_base_apk_zip(apk_path: Path) -> zipfile.ZipFile:
    """打开 .apk 或从 .apks 中读取嵌套的 base.apk ZipFile。"""
    outer = zipfile.ZipFile(apk_path, "r")
    if "base.apk" in outer.namelist():
        base_bytes = outer.read("base.apk")
        outer.close()
        return zipfile.ZipFile(io.BytesIO(base_bytes), "r")
    return outer


def read_apk_settings_json(apk_path: Path) -> dict[str, Any] | None:
    """从 APK/APKS 中读取 assets/aa/settings.json。"""
    try:
        with _open_base_apk_zip(apk_path) as bz:
            if "assets/aa/settings.json" in bz.namelist():
                import json

                return json.loads(bz.read("assets/aa/settings.json").decode("utf-8"))
    except Exception:  # noqa: BLE001
        return None
    return None


def inspect_apk_assets(apk_path: Path) -> dict[str, Any]:
    """统计 APK 内置 Addressables 资产数量与体积。"""
    with _open_base_apk_zip(apk_path) as bz:
        aa_files = [
            info
            for info in bz.infolist()
            if info.filename.startswith("assets/aa/") and not info.is_dir()
        ]
        android_files = [
            info for info in aa_files if info.filename.startswith("assets/aa/Android/")
        ]
        return {
            "total_aa_files": len(aa_files),
            "android_files": len(android_files),
            "total_bytes": sum(i.file_size for i in aa_files),
            "has_catalog_bin": any(i.filename == "assets/aa/catalog.bin" for i in aa_files),
        }


def _route_target_path(platform_root: Path, filename: str, head_bytes: bytes) -> tuple[Path, str]:
    """根据文件名与头部魔数决定最终存放路径与分类（Bundles / Audio / Video / root）。"""
    lower = filename.lower()
    if lower.endswith(".bundle"):
        return platform_root / "Bundles" / filename, "Bundles"

    # 已有音视频后缀直接归类
    for ext in _AUDIO_EXTS:
        if lower.endswith(ext):
            return platform_root / "Audio" / filename, "Audio"
    for ext in _VIDEO_EXTS:
        if lower.endswith(ext):
            return platform_root / "Video" / filename, "Video"

    # 无后缀文件按 CriWare 魔数自动补全后缀并归类
    if "." not in filename:
        cri_ext = CriWare.detect_criware_ext(head_bytes)
        if cri_ext in _AUDIO_EXTS:
            return platform_root / "Audio" / f"{filename}{cri_ext}", "Audio"
        if cri_ext in _VIDEO_EXTS:
            return platform_root / "Video" / f"{filename}{cri_ext}", "Video"

    return platform_root / filename, "root"


def _find_existing_asset(platform_root: Path, entry: Api.DownloadEntry) -> tuple[Path | None, str]:
    """查找该索引条目在本地是否已存在（兼容 Bundles/Audio/Video 与旧版平铺路径）。"""
    name = entry.name
    if name.lower().endswith(".bundle"):
        p = platform_root / "Bundles" / name
        if p.exists():
            return p, "Bundles"
        legacy = platform_root / name
        if legacy.exists():
            return legacy, "legacy"
        return None, ""

    if "." not in name:
        for ext in _AUDIO_EXTS:
            p = platform_root / "Audio" / f"{name}{ext}"
            if p.exists():
                return p, "Audio"
        for ext in _VIDEO_EXTS:
            p = platform_root / "Video" / f"{name}{ext}"
            if p.exists():
                return p, "Video"
        legacy = platform_root / name
        if legacy.exists():
            return legacy, "legacy"
        return None, ""

    p = platform_root / name
    if p.exists():
        return p, "root"
    return None, ""


def extract_apk_assets(
    apk_path: Path,
    assets_dir: Path = C.ASSETS_DIR,
    force: bool = False,
    decrypt_media: bool = True,
    console: Console | None = None,
) -> dict[str, int]:
    """将 APK 内置的 assets/aa/ 文件按 Bundles/Audio/Video 分类提取至 Assets/Android/ 并解密。"""
    stats = {"extracted": 0, "skipped": 0, "decrypted": 0, "bytes": 0}
    assets_dir.mkdir(parents=True, exist_ok=True)
    android_root = assets_dir / "Android"

    with _open_base_apk_zip(apk_path) as bz:
        targets = [
            info
            for info in bz.infolist()
            if info.filename.startswith("assets/aa/") and not info.is_dir()
        ]
        for info in targets:
            rel = info.filename[len("assets/aa/") :]
            data = bz.read(info.filename)
            if rel.startswith("Android/"):
                fname = rel[len("Android/") :]
                out_path, category = _route_target_path(android_root, fname, data[:512])
            else:
                out_path, category = assets_dir / rel, "root"

            if not force and out_path.exists() and out_path.stat().st_size == info.file_size:
                stats["skipped"] += 1
                continue

            out_path.parent.mkdir(parents=True, exist_ok=True)
            out_path.write_bytes(data)
            stats["extracted"] += 1
            stats["bytes"] += len(data)
            if decrypt_media and category in ("Audio", "Video"):
                _kind, n = CriWare.decrypt_criware_file_inplace(out_path)
                if n > 0:
                    stats["decrypted"] += 1

    if console:
        console.print(
            f"[green]✓ APK 内置资产提取完成:[/green] 新增 {stats['extracted']}  "
            f"跳过 {stats['skipped']}  解密 {stats['decrypted']}  "
            f"写入 {C.human_size(stats['bytes'])}"
        )
    return stats


def organize_and_decrypt_local_assets(
    platform_root: Path,
    decrypt_media: bool = True,
    jobs: int = C.DEFAULT_JOBS,
    console: Console | None = None,
) -> dict[str, Any]:
    """整理本地已有目录：将平铺文件分拣至 Bundles/Audio/Video、补全 CriWare 后缀并就地解密。"""
    con = console or Console()
    if not platform_root.exists():
        return {"moved": 0, "decrypted": 0, "tracks_or_chunks": 0, "skipped": 0, "failed": 0}

    # 1. 收集根目录待分拣文件 + Audio/Video 中待检查解密文件
    root_files = [
        p
        for p in platform_root.iterdir()
        if p.is_file() and not p.name.endswith((".dl.tmp", ".dec.tmp"))
    ]
    media_files: list[Path] = []
    for sub_name in ("Audio", "Video"):
        sub_dir = platform_root / sub_name
        if sub_dir.exists():
            media_files.extend(
                p
                for p in sub_dir.iterdir()
                if p.is_file() and not p.name.endswith((".dl.tmp", ".dec.tmp"))
            )

    stats: dict[str, Any] = {
        "moved": 0,
        "decrypted": 0,
        "tracks_or_chunks": 0,
        "skipped": 0,
        "failed": 0,
        "failures": [],
    }

    # 先快速分拣根目录文件
    newly_placed_media: list[Path] = []
    for p in root_files:
        try:
            with open(p, "rb") as fp:
                head = fp.read(512)
            target, category = _route_target_path(platform_root, p.name, head)
            if target != p:
                target.parent.mkdir(parents=True, exist_ok=True)
                p.replace(target)
                stats["moved"] += 1
                if category in ("Audio", "Video"):
                    newly_placed_media.append(target)
            elif category in ("Audio", "Video"):
                newly_placed_media.append(p)
        except Exception as exc:  # noqa: BLE001
            stats["failed"] += 1
            stats["failures"].append(f"{p.name}: {exc}")

    if not decrypt_media:
        return stats

    # 2. 对全部 Audio / Video 文件执行幂等解密
    all_media = sorted(set(media_files) | set(newly_placed_media))
    if not all_media:
        return stats

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(compact=True),
        console=con,
    ) as progress:
        task_id = progress.add_task("检查/解密 CriWare 音视频", total=len(all_media))

        def _dec_worker(path: Path) -> tuple[str, int, str]:
            try:
                _kind, n = CriWare.decrypt_criware_file_inplace(path)
                return ("decrypted" if n > 0 else "skipped", n, "")
            except Exception as exc:  # noqa: BLE001
                return ("failed", 0, f"{path.name}: {exc}")

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futures = [pool.submit(_dec_worker, p) for p in all_media]
            for fut in as_completed(futures):
                status, n, err = fut.result()
                if status == "decrypted":
                    stats["decrypted"] += 1
                    stats["tracks_or_chunks"] += n
                elif status == "skipped":
                    stats["skipped"] += 1
                else:
                    stats["failed"] += 1
                    stats["failures"].append(err)
                progress.advance(task_id, 1)

    return stats


def _is_existing_up_to_date(
    existing_path: Path,
    category: str,
    entry: Api.DownloadEntry,
    decrypt_media: bool,
) -> bool:
    """检查本地文件是否已是最新。

    - Bundles / root（未修改内容）：校验文件大小 + SHA-1；
    - Audio / Video（解密后长度不变但哈希改变）：校验文件大小（且按需补全解密）。
    """
    if not existing_path.exists():
        return False
    if entry.size > 0 and existing_path.stat().st_size != entry.size:
        return False
    if category in ("Audio", "Video") and decrypt_media:
        return True
    if entry.hash:
        return Crypto.sha1_file(existing_path).lower() == entry.hash.lower()
    return True


def sync_cdn_assets(
    entries: list[Api.DownloadEntry],
    cdn_base: str,
    assets_dir: Path = C.ASSETS_DIR,
    platform_dir: str = C.DEFAULT_PLATFORM_DIR,
    jobs: int = C.DEFAULT_JOBS,
    force: bool = False,
    limit: int = 0,
    decrypt_media: bool = True,
    console: Console | None = None,
) -> dict[str, Any]:
    """多线程同步 CDN 热更资源至 Assets/<platform_dir>/{Bundles,Audio,Video}/，自动补全后缀并解密 CriWare。"""
    con = console or Console()
    res_entries = [e for e in entries if not e.is_master]
    if limit > 0:
        res_entries = res_entries[:limit]

    platform_root = assets_dir / platform_dir
    for sub in ("Bundles", "Audio", "Video"):
        (platform_root / sub).mkdir(parents=True, exist_ok=True)

    stats: dict[str, Any] = {
        "total": len(res_entries),
        "downloaded": 0,
        "skipped": 0,
        "decrypted": 0,
        "migrated": 0,
        "failed": 0,
        "bytes": 0,
        "failures": [],
    }

    total_bytes = sum(e.size for e in res_entries)

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        DownloadColumn(),
        TransferSpeedColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(compact=True),
        console=con,
    ) as progress:
        task_id = progress.add_task(f"同步 CDN 资产 ({platform_dir})", total=total_bytes or len(res_entries))

        def _worker(entry: Api.DownloadEntry) -> tuple[str, int, bool, bool, str]:
            # 1. 检查本地是否已有目标或旧版平铺文件
            if not force:
                existing, cat = _find_existing_asset(platform_root, entry)
                if existing is not None:
                    # 若在旧版平铺目录发现，先迁移到 Bundles/Audio/Video 并按需解密
                    if cat == "legacy":
                        if _is_existing_up_to_date(existing, "root", entry, decrypt_media=False):
                            with open(existing, "rb") as fp:
                                head = fp.read(512)
                            target, new_cat = _route_target_path(platform_root, entry.name, head)
                            target.parent.mkdir(parents=True, exist_ok=True)
                            existing.replace(target)
                            dec_done = False
                            if decrypt_media and new_cat in ("Audio", "Video"):
                                _k, n = CriWare.decrypt_criware_file_inplace(target)
                                dec_done = n > 0
                            return ("skipped", entry.size, dec_done, True, "")
                    elif _is_existing_up_to_date(existing, cat, entry, decrypt_media=decrypt_media):
                        dec_done = False
                        if decrypt_media and cat in ("Audio", "Video"):
                            _k, n = CriWare.decrypt_criware_file_inplace(existing)
                            dec_done = n > 0
                        return ("skipped", entry.size, dec_done, False, "")

            # 2. 从 CDN 下载至临时文件并校验原始大小与 SHA-1
            url = entry.build_url(cdn_base)
            tmp_dest = platform_root / f".{entry.name}.stage"
            try:
                written = Api.download_to_file(
                    url,
                    tmp_dest,
                    expected_size=entry.size,
                    expected_sha1=entry.hash,
                )
                with open(tmp_dest, "rb") as fp:
                    head = fp.read(512)
                final_path, category = _route_target_path(platform_root, entry.name, head)
                final_path.parent.mkdir(parents=True, exist_ok=True)
                tmp_dest.replace(final_path)

                dec_done = False
                if decrypt_media and category in ("Audio", "Video"):
                    _k, n = CriWare.decrypt_criware_file_inplace(final_path)
                    dec_done = n > 0
                return ("downloaded", written, dec_done, False, "")
            except Exception as exc:  # noqa: BLE001
                try:
                    if tmp_dest.exists():
                        tmp_dest.unlink()
                except OSError:
                    pass
                return ("failed", 0, False, False, f"{entry.name}: {exc}")

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futures = [pool.submit(_worker, e) for e in res_entries]
            for fut in as_completed(futures):
                status, size, dec_done, migrated, err = fut.result()
                if dec_done:
                    stats["decrypted"] += 1
                if migrated:
                    stats["migrated"] += 1
                if status == "downloaded":
                    stats["downloaded"] += 1
                    stats["bytes"] += size
                    progress.advance(task_id, size if total_bytes else 1)
                elif status == "skipped":
                    stats["skipped"] += 1
                    progress.advance(task_id, size if total_bytes else 1)
                else:
                    stats["failed"] += 1
                    stats["failures"].append(err)
                    progress.advance(task_id, 0 if total_bytes else 1)

    return stats
