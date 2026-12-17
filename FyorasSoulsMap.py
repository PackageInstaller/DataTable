#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《芙娅之魂》（FyorasSouls）ASTC 地图瓦片解码、区域 1:1 PNG 拼接与大世界总图缩放合并模块。"""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import struct
import threading
import time
import zlib
from collections import deque
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Sequence, Tuple
from urllib.parse import urljoin

import numpy as np
import texture2ddecoder
from PIL import Image
from rich.progress import (
    BarColumn,
    DownloadColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TransferSpeedColumn,
)
from rich.table import Table

from CocosAssetRestore import build_mapping, parse_cc_config, resolve_manifest_relpath
from FyorasSoulsAssets import _extract_respack_zip
from FyorasSoulsCommon import (
    ASSETS_DIR,
    DEFAULT_JOBS,
    DEFAULT_OS,
    DEFAULT_PLATFORM,
    MAPS_DIR,
    MASTER_DIR,
    RESPACK_BASE_URL,
    RESPACK_MANIFEST_URL,
    console,
    download_stream_to_file,
    fetch_group_project_manifest,
    fetch_platform_config,
    fmt_bytes,
    fmt_dur,
    http_get_bytes,
    http_get_json,
    load_json_safe,
    save_json_atomic,
    write_bytes_atomic,
)
from FyorasSoulsMasterData import sync_masterdata

Image.MAX_IMAGE_PIXELS = None

TILE_SIZE = 512
AREA_COLS = 26
AREA_ROWS = 16
AREA_WIDTH = AREA_COLS * TILE_SIZE   # 13312
AREA_HEIGHT = AREA_ROWS * TILE_SIZE  # 8192
STEP_X = 5120                        # MapData.mapPrefabWidth / 2
STEP_Y = 2560                        # MapData.mapPrefabHeight / 2

# 22 个 mapResManifest bundle 对应的中文区域名称
BUNDLE_CN_NAMES: Dict[str, str] = {
    "zhucheng": "避难所",
    "shenqizhidi": "神弃之地",
    "aitongjinyu": "哀恸禁域",
    "lamunuodeer": "拉姆·诺德尔遗址",
    "mingyunhuilang": "塔克拉·命运回廊",
    "jinjisenlin": "希芙妮·史黛拉",
    "bingcun": "病村",
    "xiagu": "拉蒂弥亚峡谷",
    "wangting": "烬灭王庭_1",
    "wangting-1": "烬灭王庭_2",
    "pingyuan": "伊芙洛特魔法之都",
    "baita": "日月遗迹",
    "xuweizhiyue": "空想回廊·伪月摇篮",
    "sanhunxunli": "三魂巡礼",
    "dmjrongyan": "无昼回响_熔岩",
    "xueyu": "无昼回响_雪域",
    "senlin": "无昼回响_森林",
    "xingkong": "永夜裂缝",
    "xingkongboss": "永夜裂缝_Boss",
    "boss": "隐藏空间_Boss",
    "caibaofangjian": "隐藏空间_财宝",
    "zhiyufangjian": "隐藏空间_治愈",
}


class _StreamingPngWriter:
    """基于行条带的流式 PNG 编码器（峰值内存 < 300 MB，可无损写出 100k+ px 大图）。"""

    _SIG = b"\x89PNG\r\n\x1a\n"

    def __init__(self, path: Path, width: int, height: int, compress_level: int = 3) -> None:
        self.final_path = Path(path)
        self.final_path.parent.mkdir(parents=True, exist_ok=True)
        self.tmp_path = self.final_path.with_name(
            f".{self.final_path.name}.{os.getpid()}.{threading.get_ident()}.tmp"
        )
        self.width = int(width)
        self.height = int(height)
        self.rows_written = 0
        self._fp = open(self.tmp_path, "wb")
        self._comp = zlib.compressobj(level=max(1, min(9, int(compress_level))))
        self._fp.write(self._SIG)
        # color_type=6 (RGBA), bit_depth=8
        ihdr = struct.pack(">IIBBBBB", self.width, self.height, 8, 6, 0, 0, 0)
        self._write_chunk(b"IHDR", ihdr)

    def _write_chunk(self, ctype: bytes, data: bytes) -> None:
        self._fp.write(struct.pack(">I", len(data)))
        self._fp.write(ctype)
        self._fp.write(data)
        crc = zlib.crc32(ctype)
        crc = zlib.crc32(data, crc) & 0xFFFFFFFF
        self._fp.write(struct.pack(">I", crc))

    def write_band(self, band_rgba: np.ndarray) -> None:
        """写入形状为 (rows, width, 4) uint8 RGBA 的连续扫描行。"""
        h, w, c = band_rgba.shape
        if w != self.width or c != 4:
            raise ValueError(f"band shape mismatch: got {(h, w, c)}, expected (*, {self.width}, 4)")
        raw = np.empty((h, 1 + w * 4), dtype=np.uint8)
        raw[:, 0] = 0  # PNG filter type None
        raw[:, 1:] = band_rgba.reshape((h, w * 4))
        comp_data = self._comp.compress(raw.tobytes())
        if comp_data:
            self._write_chunk(b"IDAT", comp_data)
        self.rows_written += h

    def close(self) -> None:
        try:
            if self.rows_written != self.height:
                raise RuntimeError(
                    f"PNG 写入行数不一致 {self.final_path}: written={self.rows_written} expected={self.height}"
                )
            tail = self._comp.flush()
            if tail:
                self._write_chunk(b"IDAT", tail)
            self._write_chunk(b"IEND", b"")
            self._fp.close()
            os.replace(self.tmp_path, self.final_path)
        except Exception:
            try:
                self._fp.close()
            except Exception:
                pass
            try:
                self.tmp_path.unlink(missing_ok=True)
            except OSError:
                pass
            raise


def alpha_composite_inplace(dst: np.ndarray, src: np.ndarray) -> None:
    """将直通 Alpha (straight-alpha) RGBA `src` 按 Porter-Duff Over 精确叠加到 `dst` 上。"""
    sa = src[:, :, 3]
    if not sa.any():
        return
    if (sa == 255).all():
        dst[:, :, :] = src
        return

    opaque = sa == 255
    if opaque.any():
        dst[opaque] = src[opaque]

    semi = (sa > 0) & (~opaque)
    if not semi.any():
        return

    da = dst[:, :, 3]
    semi_empty = semi & (da == 0)
    if semi_empty.any():
        dst[semi_empty] = src[semi_empty]

    blend = semi & (da > 0)
    if not blend.any():
        return

    a_s = sa[blend].astype(np.float32) * (1.0 / 255.0)
    a_d = da[blend].astype(np.float32) * (1.0 / 255.0)
    inv_a_s = 1.0 - a_s
    a_out = a_s + a_d * inv_a_s

    src_rgb = src[blend][:, :3].astype(np.float32)
    dst_rgb = dst[blend][:, :3].astype(np.float32)
    out_rgb = (src_rgb * a_s[:, None] + dst_rgb * (a_d * inv_a_s)[:, None]) / a_out[:, None]

    out_px = np.empty((out_rgb.shape[0], 4), dtype=np.uint8)
    out_px[:, :3] = np.clip(np.rint(out_rgb), 0, 255).astype(np.uint8)
    out_px[:, 3] = np.clip(np.rint(a_out * 255.0), 0, 255).astype(np.uint8)
    dst[blend] = out_px


def decode_map_tile(path: Path) -> np.ndarray:
    """解码单块 512x512 地图瓦片（ASTC / PNG / JPG），并对齐 mapPrefab 的垂直翻转。"""
    ext = path.suffix.lower()
    if ext == ".astc":
        raw = path.read_bytes()
        if len(raw) < 16 or struct.unpack_from("<I", raw, 0)[0] != 0x5CA1AB13:
            raise ValueError(f"非法 ASTC 文件头: {path}")
        bx, by = raw[4], raw[5]
        w = raw[7] | (raw[8] << 8) | (raw[9] << 16)
        h = raw[10] | (raw[11] << 8) | (raw[12] << 16)
        bgra = np.frombuffer(
            texture2ddecoder.decode_astc(raw[16:], w, h, bx, by),
            dtype=np.uint8,
        ).reshape((h, w, 4))
        # texture2ddecoder 返回 BGRA，转为 RGBA 并按 mapPrefab scale=(1, -1, 1) 垂直翻转
        return bgra[::-1, :, [2, 1, 0, 3]].copy()

    with Image.open(path) as im:
        arr = np.asarray(im.convert("RGBA"), dtype=np.uint8)
    return arr[::-1].copy()


def _parse_mapkey(mk: str) -> Tuple[int, int]:
    xs, ys = mk.split("_", 1)
    return int(xs), int(ys)


def mapkey_world_origin(mk: str) -> Tuple[int, int, int, int]:
    """返回 `(wx, wy, ox, oy)`：Cocos 世界坐标与向下 PNG 像素原点。"""
    x, y = _parse_mapkey(mk)
    wx = (x - y) * STEP_X
    wy = (x + y) * STEP_Y
    ox = wx
    oy = -wy
    return wx, wy, ox, oy


def _ensure_map_metadata(
    os_name: str,
    platform: str,
    master_dir: Path,
    assets_dir: Path,
    jobs: int,
    no_download: bool,
) -> Tuple[Dict[str, Any], Dict[str, Any]]:
    """确保 mapResManifest.json、respack_manifest.json 与 mapJsons 已就绪。"""
    mrm_path = master_dir / "manifests" / "mapResManifest.json"
    rpm_path = master_dir / "manifests" / "respack_manifest.json"
    maps_dir = master_dir / "mapJsons"
    if not mrm_path.is_file() or not rpm_path.is_file() or not maps_dir.is_dir():
        if no_download:
            raise FileNotFoundError(
                f"缺少 {mrm_path} / {rpm_path} / {maps_dir}，请先执行 python FyorasSouls.py masterdata"
            )
        sync_masterdata(
            os_name=os_name,
            platform=platform,
            master_dir=master_dir,
            assets_dir=assets_dir,
            jobs=jobs,
            with_maps=True,
        )
    return load_json_safe(mrm_path, {}), load_json_safe(rpm_path, {})


def _match_bundle_respack_volumes(bundle: str, rpm: Dict[str, Any]) -> List[Dict[str, Any]]:
    """精确匹配属于该 bundle 的 map respack 分卷（避免 wangting 误匹配 wangting-1）。"""
    out: List[Dict[str, Any]] = []
    prefix = f"map_{bundle}"
    for v in rpm.get("volumes") or []:
        if v.get("kind") != "map":
            continue
        vid = str(v.get("id") or "")
        if vid == prefix:
            out.append(v)
        elif vid.startswith(prefix + "_"):
            tail = vid[len(prefix) + 1 :]
            if tail.isdigit():
                out.append(v)
    return out


class _BundleTileSource:
    """按需检查本地 `Assets/slm2pixels/slm2_map/`，缺失时从 respack 或 slm2pixels 热更清单元补齐。"""

    def __init__(
        self,
        os_name: str,
        platform: str,
        assets_dir: Path,
        rpm: Dict[str, Any],
        jobs: int,
        no_download: bool,
    ) -> None:
        self.os_name = os_name
        self.platform = platform
        self.assets_dir = Path(assets_dir)
        self.rpm = rpm
        self.jobs = jobs
        self.no_download = no_download
        self._hot_url: Optional[str] = None
        self._sp_tiles_by_bundle: Optional[Dict[str, List[Tuple[str, str, str, int]]]] = None
        self._respack_state_path = self.assets_dir / ".respack_state.json"
        self._manifest_state_path = self.assets_dir / ".manifest.json"

    def _init_slm2pixels_index(self) -> None:
        if self._sp_tiles_by_bundle is not None:
            return
        cfg = fetch_platform_config(self.os_name, self.platform)
        self._hot_url = cfg["hot_url"]
        sp_proj = fetch_group_project_manifest(self._hot_url, "slm2pixels")
        sp_assets = sp_proj.get("assets") or {}

        local_cfg = self.assets_dir / "slm2pixels" / "cc.config.json"
        cfg_meta = sp_assets.get("assets/slm2pixels/cc.config.json") or {}
        cfg_size = int(cfg_meta.get("size") or 0)
        if local_cfg.is_file() and (cfg_size <= 0 or local_cfg.stat().st_size == cfg_size):
            cc_raw = local_cfg.read_bytes()
        else:
            cc_raw = http_get_bytes(urljoin(self._hot_url, "assets/slm2pixels/cc.config.json"))
            write_bytes_atomic(local_cfg, cc_raw)
        cc_cfg = parse_cc_config(json.loads(cc_raw.decode("utf-8")))
        bundle_map = {"slm2pixels": (cc_cfg, build_mapping(cc_cfg))}

        by_bundle: Dict[str, List[Tuple[str, str, str, int]]] = {}
        for remote_rel, meta in sp_assets.items():
            if "/native/" not in remote_rel:
                continue
            dest_rel, kind = resolve_manifest_relpath(remote_rel, bundle_map, separate_import_meta=True)
            if kind != "native" or not dest_rel.startswith("slm2pixels/slm2_map/"):
                continue
            parts = dest_rel.split("/")
            if len(parts) < 5 or parts[2] == "thumb":
                continue
            b = parts[2]
            by_bundle.setdefault(b, []).append(
                (remote_rel, dest_rel, str(meta.get("md5") or ""), int(meta.get("size") or 0))
            )
        self._sp_tiles_by_bundle = by_bundle

    def local_tile_map(self, bundle: str, mapkeys: Sequence[str]) -> Dict[str, Dict[int, Path]]:
        """扫描本地磁盘 `Assets/slm2pixels/slm2_map/<bundle>/<mk>/` 下的已就绪瓦片。"""
        bdir = self.assets_dir / "slm2pixels" / "slm2_map" / bundle
        result: Dict[str, Dict[int, Path]] = {}
        for mk in mapkeys:
            mdir = bdir / mk
            if not mdir.is_dir():
                continue
            tdict: Dict[int, Path] = {}
            for p in mdir.iterdir():
                if not p.is_file() or p.suffix.lower() not in (".astc", ".png", ".jpg"):
                    continue
                stem = p.stem
                try:
                    tid = int(stem.rsplit("_", 1)[-1])
                except ValueError:
                    continue
                # 优先 .astc
                if tid not in tdict or p.suffix.lower() == ".astc":
                    tdict[tid] = p
            if tdict:
                result[mk] = tdict
        return result

    def ensure_bundle_tiles(self, bundle: str, mapkeys: Sequence[str], expected_total: int) -> Dict[str, Dict[int, Path]]:
        local = self.local_tile_map(bundle, mapkeys)
        local_cnt = sum(len(v) for v in local.values())
        if local_cnt >= expected_total and expected_total > 0:
            return local
        if self.no_download:
            return local

        # 1. 拉取该 bundle 缺失的 respack 地图分卷
        vols = _match_bundle_respack_volumes(bundle, self.rpm)
        rp_state = load_json_safe(self._respack_state_path, {"done": {}})
        rp_done: Dict[str, str] = rp_state.setdefault("done", {})
        pending_vols = [
            v for v in vols if not (v.get("fp") and rp_done.get(str(v["id"])) == str(v["fp"]))
        ]
        # 若 respack_state 未标记但本地部分存在而数量不足，也补拉未标记分卷
        if pending_vols:
            tmp_dir = self.assets_dir / ".respack_tmp"
            tmp_dir.mkdir(parents=True, exist_ok=True)
            total_b = sum(int(v.get("bytes") or 0) for v in pending_vols)
            with Progress(
                SpinnerColumn(),
                TextColumn("[progress.description]{task.description}"),
                BarColumn(),
                DownloadColumn(),
                TransferSpeedColumn(),
                TimeElapsedColumn(),
                console=console,
            ) as progress:
                task_dl = progress.add_task(f"拉取地图资源包 {bundle}", total=total_b or None)
                for vol in pending_vols:
                    vfile = str(vol["file"])
                    vzip = tmp_dir / vfile
                    download_stream_to_file(
                        urljoin(RESPACK_BASE_URL, vfile),
                        vzip,
                        progress_cb=lambda n: progress.advance(task_dl, n),
                    )
                    _extract_respack_zip(vzip, self.assets_dir, int(vol.get("ubytes") or 0))
                    rp_done[str(vol["id"])] = str(vol.get("fp") or "")
                    save_json_atomic(self._respack_state_path, rp_state)
            try:
                tmp_dir.rmdir()
            except OSError:
                pass

        local = self.local_tile_map(bundle, mapkeys)
        local_cnt = sum(len(v) for v in local.values())
        if local_cnt >= expected_total:
            return local

        # 2. 对 sanhunxunli / shenqizhidi 补齐 slm2pixels.project.manifest 内剩余瓦片
        self._init_slm2pixels_index()
        assert self._sp_tiles_by_bundle is not None and self._hot_url is not None
        sp_items = self._sp_tiles_by_bundle.get(bundle) or []
        if sp_items:
            mani = load_json_safe(self._manifest_state_path, {"versions": {}, "files": {}, "px_import": {}})
            mfiles: Dict[str, Any] = mani.setdefault("files", {})
            todo = []
            for remote_rel, dest_rel, exp_md5, exp_sz in sp_items:
                dpath = self.assets_dir / dest_rel
                if dpath.is_file() and (exp_sz <= 0 or dpath.stat().st_size == exp_sz):
                    continue
                todo.append((remote_rel, dest_rel, dpath, exp_md5, exp_sz))
            if todo:
                console.print(f"[cyan][*] 从 slm2pixels 补齐 {bundle} 缺失瓦片:[/cyan] {len(todo)} 个...")

                def _dl_one(item: Tuple[str, str, Path, str, int]) -> Tuple[str, str, str, int, str]:
                    r_rel, d_rel, dpath, exp_md5, exp_sz = item
                    data = http_get_bytes(urljoin(self._hot_url, r_rel))
                    if exp_sz > 0 and len(data) != exp_sz:
                        raise RuntimeError(f"瓦片大小校验失败 {r_rel}: {len(data)} != {exp_sz}")
                    write_bytes_atomic(dpath, data)
                    return r_rel, d_rel, exp_md5, len(data), hashlib.md5(data).hexdigest()

                with Progress(
                    SpinnerColumn(),
                    TextColumn("[progress.description]{task.description}"),
                    BarColumn(),
                    MofNCompleteColumn(),
                    TimeElapsedColumn(),
                    console=console,
                ) as progress:
                    t_sp = progress.add_task(f"下载 {bundle} 热更瓦片", total=len(todo))
                    with ThreadPoolExecutor(max_workers=self.jobs) as ex:
                        futs = [ex.submit(_dl_one, it) for it in todo]
                        for fut in as_completed(futs):
                            r_rel, d_rel, exp_md5, sz, act_md5 = fut.result()
                            mfiles[r_rel] = {
                                "manifest_md5": exp_md5,
                                "md5": act_md5,
                                "size": sz,
                                "dest": d_rel,
                            }
                            progress.advance(t_sp, 1)
                save_json_atomic(self._manifest_state_path, mani)

        return self.local_tile_map(bundle, mapkeys)


def _compute_tight_bounds(
    mapkeys: Sequence[str],
    tiles_by_mk: Dict[str, Dict[int, Path]],
    master_dir: Path,
) -> Optional[Tuple[int, int, int, int]]:
    """根据实际可渲染瓦片（若无瓦片文件则退回 mapJsons 非空列表）计算紧致像素边框。"""
    min_x: Optional[int] = None
    min_y: Optional[int] = None
    max_x: Optional[int] = None
    max_y: Optional[int] = None

    for mk in mapkeys:
        _, _, ox, oy = mapkey_world_origin(mk)
        tids: Iterable[int] = (tiles_by_mk.get(mk) or {}).keys()
        if not tids:
            mj_path = master_dir / "mapJsons" / f"map_{mk}.json"
            if mj_path.is_file():
                empty = (load_json_safe(mj_path, {}).get("emptyTiles")) or {}
                tids = [i for i in range(AREA_COLS * AREA_ROWS) if not empty.get(str(i))]
        for tid in tids:
            row, col = divmod(tid, AREA_COLS)
            tx0 = ox + col * TILE_SIZE
            ty0 = oy + (AREA_ROWS - 1 - row) * TILE_SIZE
            min_x = tx0 if min_x is None else min(min_x, tx0)
            min_y = ty0 if min_y is None else min(min_y, ty0)
            max_x = tx0 + TILE_SIZE if max_x is None else max(max_x, tx0 + TILE_SIZE)
            max_y = ty0 + TILE_SIZE if max_y is None else max(max_y, ty0 + TILE_SIZE)

    if min_x is None or min_y is None or max_x is None or max_y is None:
        return None
    return min_x, min_y, max_x, max_y


def _region_filename(bundle: str) -> str:
    cn = BUNDLE_CN_NAMES.get(bundle, "")
    return f"{bundle}_{cn}.png" if cn else f"{bundle}.png"


def render_region_png(
    bundle: str,
    mapkeys: Sequence[str],
    tiles_by_mk: Dict[str, Dict[int, Path]],
    master_dir: Path,
    out_png: Path,
    scaled_png: Optional[Path],
    scale: int = 8,
    jobs: int = DEFAULT_JOBS,
    compress_level: int = 3,
    force: bool = False,
) -> Optional[Dict[str, Any]]:
    """按 512px 行条带流式拼接单区 1:1 完整 PNG，并同步生成 1:scale 区域缩略底图。"""
    bounds = _compute_tight_bounds(mapkeys, tiles_by_mk, master_dir)
    if bounds is None:
        console.print(f"[yellow]! 区域 {bundle} 无可用地图瓦片，跳过[/yellow]")
        return None

    min_x, min_y, max_x, max_y = bounds
    width = max_x - min_x
    height = max_y - min_y
    tile_count = sum(len(tiles_by_mk.get(mk) or {}) for mk in mapkeys)

    if not force and out_png.is_file() and (scaled_png is None or scaled_png.is_file()):
        console.print(f"[green]✓ 区域 {bundle} 已存在 ({width}x{height})，跳过[/green]")
        return {
            "bundle": bundle,
            "name": BUNDLE_CN_NAMES.get(bundle, bundle),
            "file": out_png.name,
            "maps": len(mapkeys),
            "tiles": tile_count,
            "min_x": min_x,
            "min_y": min_y,
            "width": width,
            "height": height,
        }

    # 按 MapManager.ts Z序排列区域内各 mapkey：先北后南 (wy 降序 -> oy 升序)，同行先左后右 (wx 升序 -> ox 升序)
    ordered_mks = sorted(
        (mk for mk in mapkeys if tiles_by_mk.get(mk)),
        key=lambda m: (mapkey_world_origin(m)[3], mapkey_world_origin(m)[2]),
    )

    # 预索引每条 512px band 需要叠加的瓦片列表 [(order_idx, rel_tx0, tile_path)]
    bands: Dict[int, List[Tuple[int, int, Path]]] = {}
    for order_idx, mk in enumerate(ordered_mks):
        _, _, ox, oy = mapkey_world_origin(mk)
        for tid, tpath in (tiles_by_mk.get(mk) or {}).items():
            row, col = divmod(tid, AREA_COLS)
            tx0 = ox + col * TILE_SIZE
            ty0 = oy + (AREA_ROWS - 1 - row) * TILE_SIZE
            bands.setdefault(ty0, []).append((order_idx, tx0 - min_x, tpath))

    num_bands = (max_y - min_y) // TILE_SIZE
    scaled_strips: List[np.ndarray] = []
    sw = max(1, width // scale) if scaled_png is not None else 0
    sh_per_band = max(1, TILE_SIZE // scale) if scaled_png is not None else 0

    writer = _StreamingPngWriter(out_png, width, height, compress_level=compress_level)
    try:
        with Progress(
            SpinnerColumn(),
            TextColumn("[progress.description]{task.description}"),
            BarColumn(),
            MofNCompleteColumn(),
            TimeElapsedColumn(),
            console=console,
        ) as progress:
            t_band = progress.add_task(
                f"拼接区域 {bundle} ({BUNDLE_CN_NAMES.get(bundle, bundle)}, {width}x{height})",
                total=num_bands,
            )
            with ThreadPoolExecutor(max_workers=jobs) as pool:
                for band_y in range(min_y, max_y, TILE_SIZE):
                    band_buf = np.zeros((TILE_SIZE, width, 4), dtype=np.uint8)
                    items = bands.get(band_y)
                    if items:
                        # 解码同一条带所有瓦片（并发 C 扩展解码），再按 Z 序叠加
                        futs = {pool.submit(decode_map_tile, tp): (ord_i, rx) for ord_i, rx, tp in items}
                        decoded: List[Tuple[int, int, np.ndarray]] = []
                        for fut in as_completed(futs):
                            ord_i, rx = futs[fut]
                            decoded.append((ord_i, rx, fut.result()))
                        decoded.sort(key=lambda x: x[0])
                        for _ord_i, rx, arr in decoded:
                            alpha_composite_inplace(band_buf[:, rx : rx + TILE_SIZE], arr)

                    writer.write_band(band_buf)
                    if scaled_png is not None:
                        small = Image.fromarray(band_buf).resize((sw, sh_per_band), Image.Resampling.BILINEAR)
                        scaled_strips.append(np.asarray(small, dtype=np.uint8))
                    progress.advance(t_band, 1)
    finally:
        pass
    writer.close()

    if scaled_png is not None and scaled_strips:
        scaled_png.parent.mkdir(parents=True, exist_ok=True)
        full_scaled = np.vstack(scaled_strips)
        tmp_s = scaled_png.with_name(f".{scaled_png.name}.{os.getpid()}.tmp")
        Image.fromarray(full_scaled).save(tmp_s, format="PNG", compress_level=compress_level)
        os.replace(tmp_s, scaled_png)

    console.print(
        f"[green]✓ 区域完成:[/green] {out_png.name}  ({width:,}x{height:,} px, {fmt_bytes(out_png.stat().st_size)})"
    )
    return {
        "bundle": bundle,
        "name": BUNDLE_CN_NAMES.get(bundle, bundle),
        "file": out_png.name,
        "maps": len(mapkeys),
        "tiles": tile_count,
        "min_x": min_x,
        "min_y": min_y,
        "width": width,
        "height": height,
    }


def _find_connected_bundle_components(mrm: Dict[str, Any]) -> List[List[str]]:
    """根据全图 762 个 mapkey 在 8 邻域上的连通性聚类各 bundle 连通大陆。"""
    bundles = mrm.get("bundles") or {}
    mk_to_b: Dict[str, str] = {}
    for b, info in bundles.items():
        for mk in info.get("maps") or []:
            mk_to_b[mk] = b

    adj: Dict[str, set[str]] = {b: set() for b in bundles}
    for mk, b in mk_to_b.items():
        x, y = _parse_mapkey(mk)
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                if dx == 0 and dy == 0:
                    continue
                nb = f"{x + dx}_{y + dy}"
                b2 = mk_to_b.get(nb)
                if b2 and b2 != b:
                    adj[b].add(b2)
                    adj[b2].add(b)

    visited = set()
    comps: List[List[str]] = []
    for b in sorted(bundles.keys()):
        if b in visited:
            continue
        q = deque([b])
        visited.add(b)
        comp = []
        while q:
            cur = q.popleft()
            comp.append(cur)
            for nxt in sorted(adj[cur]):
                if nxt not in visited:
                    visited.add(nxt)
                    q.append(nxt)
        comps.append(sorted(comp))

    comps.sort(key=lambda c: -sum(len(bundles[b].get("maps") or []) for b in c))
    return comps


def _topo_sort_bundles_north_to_south(
    comp_bundles: Sequence[str],
    mrm: Dict[str, Any],
    region_meta: Dict[str, Dict[str, Any]],
) -> List[str]:
    """按相邻边界的 MapManager 北→南 (`wy` 降序) 关系对连通区域做拓扑排序。"""
    bundles = mrm.get("bundles") or {}
    comp_set = set(comp_bundles)
    mk_to_b: Dict[str, Tuple[str, int, int]] = {}
    for b in comp_bundles:
        for mk in (bundles.get(b) or {}).get("maps") or []:
            wx, wy, _ox, _oy = mapkey_world_origin(mk)
            mk_to_b[mk] = (b, wx, wy)

    # edge u -> v 表示 u 在南偏上/v 之前绘制，即 u 更靠北 (wy_u > wy_v)
    edges: Dict[str, set[str]] = {b: set() for b in comp_bundles}
    indeg: Dict[str, int] = {b: 0 for b in comp_bundles}
    for mk, (b1, _wx1, wy1) in mk_to_b.items():
        x, y = _parse_mapkey(mk)
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                if dx == 0 and dy == 0:
                    continue
                nb = mk_to_b.get(f"{x + dx}_{y + dy}")
                if nb and nb[0] != b1 and nb[0] in comp_set:
                    b2, _wx2, wy2 = nb
                    if wy1 > wy2 and b2 not in edges[b1]:
                        # 若存在少量互锁 (仅 comp#0 副本网格)，不建立反向环
                        if b1 not in edges[b2]:
                            edges[b1].add(b2)
                            indeg[b2] += 1

    def _center_key(b: str) -> Tuple[int, int]:
        meta = region_meta.get(b) or {}
        cy = int(meta.get("min_y", 0)) + int(meta.get("height", 0)) // 2
        cx = int(meta.get("min_x", 0)) + int(meta.get("width", 0)) // 2
        return (cy, cx)

    avail = sorted((b for b in comp_bundles if indeg[b] == 0), key=_center_key)
    order: List[str] = []
    while avail:
        cur = avail.pop(0)
        order.append(cur)
        for nxt in sorted(edges[cur], key=_center_key):
            indeg[nxt] -= 1
            if indeg[nxt] == 0:
                avail.append(nxt)
        avail.sort(key=_center_key)
    if len(order) < len(comp_bundles):
        rem = [b for b in comp_bundles if b not in set(order)]
        rem.sort(key=_center_key)
        order.extend(rem)
    return order


def _world_component_filename(comp_idx: int, comp_bundles: Sequence[str], total_maps: int, scale: int) -> str:
    bset = set(comp_bundles)
    if "shenqizhidi" in bset:
        label = "大世界"
    elif "pingyuan" in bset or "baita" in bset:
        label = "西境三区"
    elif "zhucheng" in bset:
        label = "避难所与永夜"
    elif "sanhunxunli" in bset or "dmjrongyan" in bset:
        label = "无昼与副本群"
    elif len(comp_bundles) == 1:
        label = BUNDLE_CN_NAMES.get(comp_bundles[0], comp_bundles[0])
    else:
        label = f"连通区{comp_idx}"
    return f"world_{label}_{total_maps}图_1x{scale}.png"


def stitch_scaled_world_from_regions(
    label: str,
    bundle_order: Sequence[str],
    region_meta: Dict[str, Dict[str, Any]],
    scaled_cache_dir: Path,
    src_scale: int,
    out_scale: int,
    out_path: Path,
    compress_level: int = 3,
) -> Optional[Dict[str, Any]]:
    """使用各已绘制区域的缩放缓存图像，按北→南拓扑顺序流式拼接缩放总地图。"""
    usable = [b for b in bundle_order if b in region_meta and (scaled_cache_dir / f"{b}.png").is_file()]
    if not usable:
        return None

    min_x = min(region_meta[b]["min_x"] for b in usable)
    min_y = min(region_meta[b]["min_y"] for b in usable)
    max_x = max(region_meta[b]["min_x"] + region_meta[b]["width"] for b in usable)
    max_y = max(region_meta[b]["min_y"] + region_meta[b]["height"] for b in usable)

    out_w = max(1, (max_x - min_x) // out_scale)
    out_h = max(1, (max_y - min_y) // out_scale)
    ratio = out_scale / float(src_scale)

    # 加载所有子区域的 src_scale PNG（并在 ratio != 1 时再按比例缩小），流式按条带写盘
    placements: List[Tuple[int, int, int, int, np.ndarray]] = []
    for b in usable:
        meta = region_meta[b]
        with Image.open(scaled_cache_dir / f"{b}.png") as im:
            rgba_im = im.convert("RGBA")
            if abs(ratio - 1.0) > 1e-6:
                tw = max(1, meta["width"] // out_scale)
                th = max(1, meta["height"] // out_scale)
                rgba_im = rgba_im.resize((tw, th), Image.Resampling.BILINEAR)
            arr = np.asarray(rgba_im, dtype=np.uint8)
        px = (meta["min_x"] - min_x) // out_scale
        py = (meta["min_y"] - min_y) // out_scale
        placements.append((px, py, arr.shape[1], arr.shape[0], arr))

    band_h = 512
    writer = _StreamingPngWriter(out_path, out_w, out_h, compress_level=compress_level)
    try:
        for sy0 in range(0, out_h, band_h):
            bh = min(band_h, out_h - sy0)
            sy1 = sy0 + bh
            band = np.zeros((bh, out_w, 4), dtype=np.uint8)
            for px, py, pw, ph, arr in placements:
                oy0 = max(sy0, py)
                oy1 = min(sy1, py + ph)
                if oy0 >= oy1:
                    continue
                ox0 = max(0, px)
                ox1 = min(out_w, px + pw)
                if ox0 >= ox1:
                    continue
                src_slice = arr[oy0 - py : oy1 - py, ox0 - px : ox1 - px]
                dst_slice = band[oy0 - sy0 : oy1 - sy0, ox0:ox1]
                alpha_composite_inplace(dst_slice, src_slice)
            writer.write_band(band)
    finally:
        pass
    writer.close()

    console.print(
        f"[bold green]✓ 总地图完成 ({label}):[/bold green] {out_path.name}  "
        f"({out_w:,}x{out_h:,} px, 1:{out_scale}, {fmt_bytes(out_path.stat().st_size)})"
    )
    return {
        "label": label,
        "file": out_path.name,
        "bundles": list(usable),
        "scale": out_scale,
        "width": out_w,
        "height": out_h,
    }


def add_map_arguments(ap: argparse.ArgumentParser) -> None:
    ap.add_argument("--os", dest="os_name", default=DEFAULT_OS, help=f"平台系统 android/ios (默认 {DEFAULT_OS})")
    ap.add_argument("--platform", default=DEFAULT_PLATFORM, help=f"渠道名 (默认 {DEFAULT_PLATFORM})")
    ap.add_argument(
        "--bundle",
        "-b",
        nargs="+",
        default=None,
        help="仅绘制指定的区域 bundle（如 zhucheng baita；默认绘制全部 22 个区域并拼接总图）",
    )
    ap.add_argument("--scale", type=int, default=8, help="连通总地图缩放倍率，须整除 512 如 4/8/16 (默认 8)")
    ap.add_argument("--world-scale", type=int, default=16, help="全图 762 块总览图缩放倍率 (默认 16)")
    ap.add_argument("--compress", type=int, default=3, help="PNG 压缩级别 1~9 (默认 3，兼顾速度与体积)")
    ap.add_argument("--no-world", action="store_true", help="仅绘制各区域 1:1 PNG，不生成缩放总地图")
    ap.add_argument("--world-only", action="store_true", help="仅利用已生成的区域缓存重新拼接缩放总地图")
    ap.add_argument("--no-download", action="store_true", help="仅使用本地 Assets/ 已有瓦片，不联网补充")
    ap.add_argument("--list", dest="list_only", action="store_true", help="仅列出全部 22 个区域、连通群与像素尺寸估算")
    ap.add_argument("-j", "--jobs", type=int, default=DEFAULT_JOBS, help=f"并发线程数 (默认 {DEFAULT_JOBS})")
    ap.add_argument("--force", action="store_true", help="强制重绘已存在的 PNG 文件")
    ap.add_argument("--assets-dir", default=str(ASSETS_DIR), help=f"本地资产目录 (默认 {ASSETS_DIR})")
    ap.add_argument("--master-dir", default=str(MASTER_DIR), help=f"数据表目录 (默认 {MASTER_DIR})")
    ap.add_argument("-o", "--output", default=str(MAPS_DIR), help=f"地图输出目录 (默认 {MAPS_DIR})")


def run_map(args: argparse.Namespace) -> int:
    os_name = getattr(args, "os_name", DEFAULT_OS)
    platform = getattr(args, "platform", DEFAULT_PLATFORM)
    assets_dir = Path(getattr(args, "assets_dir", ASSETS_DIR))
    master_dir = Path(getattr(args, "master_dir", MASTER_DIR))
    maps_out = Path(getattr(args, "output", MAPS_DIR))
    jobs = max(1, int(getattr(args, "jobs", DEFAULT_JOBS)))
    scale = max(1, int(getattr(args, "scale", 8)))
    world_scale = max(scale, int(getattr(args, "world_scale", 16)))
    compress = int(getattr(args, "compress", 3))
    no_download = bool(getattr(args, "no_download", False))
    no_world = bool(getattr(args, "no_world", False))
    world_only = bool(getattr(args, "world_only", False))
    force = bool(getattr(args, "force", False))

    if TILE_SIZE % scale != 0:
        console.print(f"[red]--scale {scale} 必须能整除 {TILE_SIZE}（推荐 4 / 8 / 16 / 32）[/red]")
        return 1
    if TILE_SIZE % world_scale != 0:
        console.print(f"[red]--world-scale {world_scale} 必须能整除 {TILE_SIZE}（推荐 8 / 16 / 32）[/red]")
        return 1

    t0 = time.monotonic()
    mrm, rpm = _ensure_map_metadata(os_name, platform, master_dir, assets_dir, jobs, no_download)
    all_bundles: Dict[str, Any] = mrm.get("bundles") or {}
    if not all_bundles:
        console.print("[red]mapResManifest.json 中无可用地图 bundle[/red]")
        return 1

    selected = list(getattr(args, "bundle", None) or sorted(all_bundles.keys()))
    unknown = [b for b in selected if b not in all_bundles]
    if unknown:
        console.print(f"[red]未知地图区域 bundle: {unknown}[/red]")
        console.print(f"可选: {', '.join(sorted(all_bundles.keys()))}")
        return 1

    if getattr(args, "list_only", False):
        tbl = Table(title=f"《芙娅之魂》地图区域清单 ({len(all_bundles)} 个区域 / {mrm.get('totalMaps')} 分块)")
        tbl.add_column("Bundle", style="cyan")
        tbl.add_column("中文名称", style="green")
        tbl.add_column("分块数", justify="right", style="magenta")
        tbl.add_column("瓦片数", justify="right", style="yellow")
        tbl.add_column("1:1 紧致尺寸", justify="right")
        for b in sorted(selected, key=lambda k: -len(all_bundles[k]["maps"])):
            info = all_bundles[b]
            bounds = _compute_tight_bounds(info["maps"], {}, master_dir)
            dim = f"{bounds[2]-bounds[0]:,}x{bounds[3]-bounds[1]:,}" if bounds else "-"
            tbl.add_row(b, BUNDLE_CN_NAMES.get(b, "-"), str(len(info["maps"])), f"{info['tileCount']:,}", dim)
        console.print(tbl)
        return 0

    regions_dir = maps_out / "regions"
    world_dir = maps_out / "world"
    cache_dir = maps_out / ".cache" / f"regions_s{scale}"
    meta_path = maps_out / "manifest.json"
    prev_meta = load_json_safe(meta_path, {"regions": {}, "worlds": []})
    region_meta: Dict[str, Dict[str, Any]] = prev_meta.setdefault("regions", {})

    if not world_only:
        console.print(f"[bold cyan]=== 《芙娅之魂》步骤 1/2：绘制区域 1:1 完整 PNG ({len(selected)} 个区域) ===[/bold cyan]")
        tile_src = _BundleTileSource(os_name, platform, assets_dir, rpm, jobs=jobs, no_download=no_download)
        for b in selected:
            info = all_bundles[b]
            mapkeys = info["maps"]
            expected_tiles = int(info.get("tileCount") or 0)
            tiles_by_mk = tile_src.ensure_bundle_tiles(b, mapkeys, expected_tiles)
            out_png = regions_dir / _region_filename(b)
            scaled_cache = cache_dir / f"{b}.png" if not no_world else None
            res = render_region_png(
                bundle=b,
                mapkeys=mapkeys,
                tiles_by_mk=tiles_by_mk,
                master_dir=master_dir,
                out_png=out_png,
                scaled_png=scaled_cache,
                scale=scale,
                jobs=jobs,
                compress_level=compress,
                force=force,
            )
            if res is not None:
                region_meta[b] = res
                save_json_atomic(meta_path, prev_meta)

    if not no_world:
        console.print(f"\n[bold cyan]=== 《芙娅之魂》步骤 2/2：按世界坐标拼接缩放总地图 (1:{scale} / 全览 1:{world_scale}) ===[/bold cyan]")
        comps = _find_connected_bundle_components(mrm)
        world_outputs: List[Dict[str, Any]] = []
        all_ordered: List[str] = []
        for idx, comp in enumerate(comps):
            ordered = _topo_sort_bundles_north_to_south(comp, mrm, region_meta)
            all_ordered.extend(ordered)
            # 仅对多区域连通块或超过1块的大陆输出连通总图
            if len(ordered) <= 1:
                continue
            avail = [b for b in ordered if b in region_meta and (cache_dir / f"{b}.png").is_file()]
            if len(avail) <= 1:
                continue
            total_maps = sum(len((all_bundles[b]).get("maps") or []) for b in avail)
            fname = _world_component_filename(idx, avail, total_maps, scale)
            wres = stitch_scaled_world_from_regions(
                label=fname.removesuffix(".png"),
                bundle_order=avail,
                region_meta=region_meta,
                scaled_cache_dir=cache_dir,
                src_scale=scale,
                out_scale=scale,
                out_path=world_dir / fname,
                compress_level=compress,
            )
            if wres is not None:
                world_outputs.append(wres)

        # 将全部可用区域合成为全图总览
        avail_all = [b for b in _topo_sort_bundles_north_to_south(list(region_meta.keys()), mrm, region_meta) if (cache_dir / f"{b}.png").is_file()]
        if len(avail_all) >= 2:
            total_maps_all = sum(len((all_bundles[b]).get("maps") or []) for b in avail_all if b in all_bundles)
            overview_name = f"world_全图总览_{total_maps_all}图_1x{world_scale}.png"
            wres_all = stitch_scaled_world_from_regions(
                label=overview_name.removesuffix(".png"),
                bundle_order=avail_all,
                region_meta=region_meta,
                scaled_cache_dir=cache_dir,
                src_scale=scale,
                out_scale=world_scale,
                out_path=world_dir / overview_name,
                compress_level=compress,
            )
            if wres_all is not None:
                world_outputs.append(wres_all)

        prev_meta["worlds"] = world_outputs
        save_json_atomic(meta_path, prev_meta)

    console.print(f"\n[bold green]✓ 地图导出全部完成[/bold green]  耗时={fmt_dur(time.monotonic() - t0)}  输出={maps_out}")
    return 0
