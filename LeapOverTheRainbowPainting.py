"""《飞跃虹镜》角色立绘导出模块（解析 characterview / characterview_split 资产并导出为规范命名 PNG）。"""

from __future__ import annotations

import json
import os
import re
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any

from rich.console import Console
from rich.markup import escape
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
)

import LeapOverTheRainbowApi as Api
import LeapOverTheRainbowAssets as Assets
import LeapOverTheRainbowConfig as C

_ILLEGAL_FS_RE = re.compile(r'[\\/:*?"<>|\r\n\t]+')
# 跳过拆分包里的非人物背景/卡池标题横幅
_SKIP_SPLIT_KEYWORDS = ("_背景", "卡池标题", "up_")


def _safe_filename_part(text: str) -> str:
    s = _ILLEGAL_FS_RE.sub("_", (text or "").strip())
    s = re.sub(r"\s+", " ", s).strip(" ._")
    return s


def _normalize_character_stem(stem: str) -> str:
    """
    将容器文件名规范化为干净的角色/皮肤名：
    - '古河诗音_01' -> '古河诗音'
    - '霞01_人物'   -> '霞'
    - '古河诗音_02' -> '古河诗音_02'（非默认皮肤保留编号）
    """
    s = stem.strip()
    if s.endswith("_人物"):
        s = s[: -len("_人物")]
    m = re.match(r"^(.+?)(?:_)?01$", s)
    if m:
        s = m.group(1)
    return _safe_filename_part(s) or _safe_filename_part(stem)


def _ensure_bundle(
    rel_path: str,
    info: Api.ServerInfo,
    entry_by_path: dict[str, Api.BundleEntry],
    apk_index: Assets.ApkIndex,
    assets_dir: Path,
    no_download: bool,
    force: bool,
    retries: int,
    con: Console,
) -> Path | None:
    """确保指定立绘 Bundle 已就绪（优先 Assets/ -> APK 解包 -> CDN 下载）。"""
    target = assets_dir / rel_path
    ve = entry_by_path.get(rel_path)

    if not force and target.is_file() and (ve is None or ve.length <= 0 or target.stat().st_size == ve.length):
        return target

    if ve is not None and apk_index.can_supply(ve):
        raw = apk_index.read_entry_bytes(ve)
        if raw is not None:
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(raw)
            return target

    if no_download or ve is None:
        return target if target.is_file() else None

    con.print(f"[cyan]正在从 CDN 下载立绘 Bundle: {rel_path} ({ve.length / 1024 / 1024:.1f} MB)...[/cyan]")
    Api.download_file(
        ve.build_url(info),
        target,
        expected_size=ve.length,
        force=force,
        retries=retries,
    )
    return target


def export_paintings(
    info: Api.ServerInfo,
    entries: list[Api.BundleEntry],
    assets_dir: Path = C.ASSETS_DIR,
    apk_path: Path | None = C.DEFAULT_APK_PATH,
    out_dir: Path = C.PAINTING_DIR,
    include_gacha: bool = False,
    no_download: bool = False,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    retries: int = C.DEFAULT_RETRIES,
    console: Console | None = None,
) -> dict[str, int]:
    """
    立绘模式：
    - 扫描 ui_texture_characterview@.bundle（全身立绘，如 assets/arts/resources/ui/texture/characterview/古河诗音_01.png）
      以及 ui_texture_characterview_split@.bundle（拆分人物立绘，如 霞01_人物.png）；
    - 可选 --include-gacha 额外导出 ui_texture_gachapainting@.bundle（抽卡立绘）；
    - 自动优先使用 Assets/ 与 base.apk，若热更有更新则从 CDN 按需下载；
    - 输出到 Painting/，命名格式：飞跃虹镜_<角色名>.png，并生成 PaintingIndex.json。
    """
    import UnityPy

    con = console or Console()
    entry_by_path = {e.path: e for e in entries}
    apk_index = Assets.ApkIndex(apk_path)

    bundle_specs: list[tuple[str, str]] = [
        (C.CHARACTERVIEW_BUNDLES[0], ""),
        (C.CHARACTERVIEW_BUNDLES[1], ""),
    ]
    if include_gacha:
        bundle_specs.append((C.GACHA_PAINTING_BUNDLE, "抽卡"))

    ready_bundles: list[tuple[Path, str, str]] = []
    for rel_path, suffix in bundle_specs:
        bpath = _ensure_bundle(
            rel_path=rel_path,
            info=info,
            entry_by_path=entry_by_path,
            apk_index=apk_index,
            assets_dir=assets_dir,
            no_download=no_download,
            force=force,
            retries=retries,
            con=con,
        )
        if bpath is not None and bpath.is_file():
            ready_bundles.append((bpath, rel_path, suffix))
        else:
            con.print(f"[yellow]未找到立绘 Bundle: {rel_path}（已跳过）[/yellow]")

    # 收集待导出的立绘任务
    tasks: list[dict[str, Any]] = []
    used_names: set[str] = set()
    game_part = _safe_filename_part(C.GAME_TITLE)

    for bpath, rel_path, suffix in ready_bundles:
        env = UnityPy.load(str(bpath))
        is_split = "characterview_split" in rel_path.lower()
        for container, ptr in sorted(env.container.items()):
            if ptr.type.name != "Texture2D":
                continue
            stem = Path(container).stem
            if is_split and any(kw in stem.lower() for kw in _SKIP_SPLIT_KEYWORDS):
                continue

            char_part = _normalize_character_stem(stem)
            parts = [game_part, char_part]
            if suffix:
                parts.append(suffix)
            out_stem = "_".join(p for p in parts if p)
            out_name = f"{out_stem}.png"
            idx = 2
            while out_name.lower() in used_names:
                out_name = f"{out_stem}_{idx}.png"
                idx += 1
            used_names.add(out_name.lower())

            tasks.append(
                {
                    "bundle": rel_path,
                    "container": container,
                    "character": char_part,
                    "output_file": out_name,
                    "ptr": ptr,
                }
            )

    if limit > 0:
        tasks = tasks[:limit]

    stats = {"ok": 0, "skip": 0, "fail": 0}
    if not tasks:
        return stats

    out_dir.mkdir(parents=True, exist_ok=True)
    workers = max(1, min(jobs, os.cpu_count() or 8))

    def _export_one(item: dict[str, Any]) -> tuple[str, str]:
        out_path = out_dir / item["output_file"]
        if not force and out_path.is_file() and out_path.stat().st_size > 0:
            return "skip", item["output_file"]
        try:
            tex = item["ptr"].read()
            img = tex.image
            tmp = out_dir / f".{item['output_file']}.tmp"
            img.save(tmp, format="PNG")
            tmp.replace(out_path)
            return "ok", item["output_file"]
        except Exception as exc:  # noqa: BLE001
            return "fail", f"{item['output_file']}: {exc}"

    progress = Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        console=con,
    )
    with progress:
        ptask = progress.add_task(f"导出立绘 PNG ({workers} 线程)", total=len(tasks))
        with ThreadPoolExecutor(max_workers=workers, thread_name_prefix="paint") as pool:
            futs = [pool.submit(_export_one, it) for it in tasks]
            for fut in as_completed(futs):
                st, msg = fut.result()
                stats[st] += 1
                if st == "fail":
                    con.print(f"[red]立绘导出失败:[/red] {escape(msg)}")
                progress.advance(ptask)

    # 写入立绘索引表
    C.CONFIG_DIR.mkdir(parents=True, exist_ok=True)
    index_payload = [
        {
            "character": it["character"],
            "bundle": it["bundle"],
            "container": it["container"],
            "output_file": it["output_file"],
        }
        for it in tasks
    ]
    (C.CONFIG_DIR / "PaintingIndex.json").write_text(
        json.dumps(index_payload, ensure_ascii=False, indent=2) + "\n",
        encoding="utf-8",
    )
    return stats
