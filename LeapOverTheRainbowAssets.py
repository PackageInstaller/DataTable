"""《飞跃虹镜》APK 底包 + CDN 热更资产整合同步模块。"""

from __future__ import annotations

import json
import zipfile
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path

from rich.console import Console
from rich.markup import escape
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
)

import LeapOverTheRainbowApi as Api
import LeapOverTheRainbowConfig as C


class ApkIndex:
    """索引 base.apk 内的 ResBundleInfo.json 与资产条目，用于优先本地解包避免重复下载。"""

    def __init__(self, apk_path: Path | None) -> None:
        self.apk_path = apk_path if (apk_path and apk_path.is_file()) else None
        self.hash_by_path: dict[str, str] = {}
        self.zip_member_by_path: dict[str, str] = {}
        self.apk_version: str = ""
        if self.apk_path is not None:
            self._build_index()

    @property
    def available(self) -> bool:
        return self.apk_path is not None

    def _build_index(self) -> None:
        assert self.apk_path is not None
        with zipfile.ZipFile(self.apk_path, "r") as zf:
            namelist = zf.namelist()
            name_set = set(namelist)
            audio_by_fname: dict[str, str] = {}
            for n in namelist:
                if n.startswith("assets/Audio/GeneratedSoundBanks/") and not n.endswith("/"):
                    audio_by_fname.setdefault(Path(n).name, n)

            rbi_member = "assets/Bundle/ResBundleInfo.json"
            if rbi_member in name_set:
                payload = json.loads(zf.read(rbi_member).decode("utf-8"))
                self.apk_version = str(payload.get("version") or "")
                for e in Api.parse_res_bundle_info(payload):
                    self.hash_by_path[e.path] = e.md5

            for path in self.hash_by_path:
                cand = f"assets/Bundle/{path}"
                if cand in name_set:
                    self.zip_member_by_path[path] = cand
                elif path.startswith("Audio/"):
                    m = audio_by_fname.get(Path(path).name)
                    if m:
                        self.zip_member_by_path[path] = m

    def can_supply(self, entry: Api.BundleEntry) -> bool:
        """判断 APK 内是否存在与远端哈希完全一致的资产。"""
        if not self.available:
            return False
        if entry.path not in self.zip_member_by_path:
            return False
        apk_hash = self.hash_by_path.get(entry.path, "")
        return bool(apk_hash and entry.md5 and apk_hash == entry.md5)

    def read_entry_bytes(self, entry: Api.BundleEntry) -> bytes | None:
        if not self.can_supply(entry) or self.apk_path is None:
            return None
        member = self.zip_member_by_path[entry.path]
        with zipfile.ZipFile(self.apk_path, "r") as zf:
            return zf.read(member)


def resolve_sections(sections_arg: str | None) -> tuple[str, ...]:
    if not sections_arg or sections_arg.strip().lower() == "all":
        return C.ASSET_SECTIONS
    parts = [s.strip().lower() for s in sections_arg.split(",") if s.strip()]
    result: list[str] = []
    for p in parts:
        if p not in C.ASSET_SECTIONS:
            raise ValueError(f"不支持的资源分区: {p}，可选: {', '.join(C.ASSET_SECTIONS)}, all")
        if p not in result:
            result.append(p)
    return tuple(result) or C.ASSET_SECTIONS


def _is_synced(entry: Api.BundleEntry, assets_dir: Path) -> bool:
    target = assets_dir / entry.path
    return target.is_file() and (entry.length <= 0 or target.stat().st_size == entry.length)


def _download_one(
    entry: Api.BundleEntry,
    info: Api.ServerInfo,
    assets_dir: Path,
    retries: int,
) -> tuple[bool, str]:
    target = assets_dir / entry.path
    try:
        Api.download_file(
            entry.build_url(info),
            target,
            expected_size=entry.length,
            force=True,
            retries=retries,
        )
        return True, entry.path
    except Exception as exc:  # noqa: BLE001
        return False, f"{entry.path}: {exc}"


def sync_assets(
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path = C.ASSETS_DIR,
    apk_path: Path | None = C.DEFAULT_APK_PATH,
    sections: tuple[str, ...] = C.ASSET_SECTIONS,
    hotfix_only: bool = False,
    apk_only: bool = False,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """
    整合同步《飞跃虹镜》APK 底包 + CDN 热更资产到 Assets/ 目录：
    1. 优先从 base.apk 直接解包哈希一致的底包资产；
    2. 其余新增或更新的热更资产使用多线程并发下载（支持断点续传与多轮自动重试）。
    """
    con = console or Console()
    apk_index = ApkIndex(apk_path)

    selected = [e for e in entries if e.section in sections]
    if hotfix_only:
        selected = [e for e in selected if not apk_index.can_supply(e)]
    elif apk_only:
        selected = [e for e in selected if apk_index.can_supply(e)]

    if limit > 0:
        selected = selected[:limit]

    stats = {"apk_ok": 0, "cdn_ok": 0, "skip": 0, "fail": 0}
    if not selected:
        return stats

    from_apk: list[Api.BundleEntry] = []
    from_cdn: list[Api.BundleEntry] = []

    for entry in selected:
        if not force and _is_synced(entry, assets_dir):
            stats["skip"] += 1
            continue
        if apk_index.can_supply(entry):
            from_apk.append(entry)
        else:
            from_cdn.append(entry)

    # 1. 本地从 base.apk 顺序流式提取（ZipFile 单句柄读取最高效且无线程争用）
    if from_apk and apk_index.apk_path is not None:
        apk_mb = sum(e.length for e in from_apk) / (1024 * 1024)
        con.print(f"[cyan]正在从 {apk_index.apk_path.name} 提取 {len(from_apk)} 个底包资产（{apk_mb:.1f} MB）...[/cyan]")
        progress = Progress(
            SpinnerColumn(),
            TextColumn("[progress.description]{task.description}"),
            BarColumn(),
            MofNCompleteColumn(),
            TimeElapsedColumn(),
            TimeRemainingColumn(),
            console=con,
        )
        with progress, zipfile.ZipFile(apk_index.apk_path, "r") as zf:
            task = progress.add_task("解包 APK 底包资产", total=len(from_apk))
            for entry in from_apk:
                member = apk_index.zip_member_by_path[entry.path]
                target = assets_dir / entry.path
                target.parent.mkdir(parents=True, exist_ok=True)
                tmp = target.with_name(target.name + ".tmp")
                try:
                    with zf.open(member, "r") as src, open(tmp, "wb") as dst:
                        while True:
                            chunk = src.read(512 * 1024)
                            if not chunk:
                                break
                            dst.write(chunk)
                    tmp.replace(target)
                    stats["apk_ok"] += 1
                except Exception as exc:  # noqa: BLE001
                    tmp.unlink(missing_ok=True)
                    stats["fail"] += 1
                    con.print(f"[red]APK 解包失败:[/red] {entry.path}: {escape(str(exc))}")
                progress.advance(task)

    # 2. 并发下载 CDN 热更资产（含多轮整批自动重试）
    if from_cdn and not apk_only:
        cdn_mb = sum(e.length for e in from_cdn) / (1024 * 1024)
        con.print(f"[cyan]正在从 CDN 下载 {len(from_cdn)} 个热更资产（{cdn_mb:.1f} MB）...[/cyan]")
        dl_workers = max(1, jobs)
        remaining = list(from_cdn)
        max_rounds = 3

        for round_idx in range(1, max_rounds + 1):
            failed_entries: list[Api.BundleEntry] = []
            round_label = "" if round_idx == 1 else f" [重试轮 {round_idx - 1}/{max_rounds - 1}]"
            progress = Progress(
                SpinnerColumn(),
                TextColumn("[progress.description]{task.description}"),
                BarColumn(),
                MofNCompleteColumn(),
                TimeElapsedColumn(),
                TimeRemainingColumn(),
                console=con,
            )
            with progress:
                task = progress.add_task(
                    f"下载 {info.platform_label} 热更资产 ({dl_workers} 线程){round_label}",
                    total=len(remaining),
                )
                with ThreadPoolExecutor(max_workers=dl_workers, thread_name_prefix="dl") as pool:
                    futs = {
                        pool.submit(_download_one, entry, info, assets_dir, retries): entry
                        for entry in remaining
                    }
                    for fut in as_completed(futs):
                        entry = futs[fut]
                        ok, msg = fut.result()
                        if ok:
                            stats["cdn_ok"] += 1
                        else:
                            failed_entries.append(entry)
                            if round_idx == max_rounds:
                                con.print(f"[red]热更下载失败:[/red] {escape(msg)}")
                        progress.advance(task)

            if not failed_entries:
                remaining = []
                break
            remaining = failed_entries
            if round_idx < max_rounds:
                con.print(f"[yellow]本轮有 {len(remaining)} 个资产失败，正在自动重试...[/yellow]")

        stats["fail"] += len(remaining)

    return stats
