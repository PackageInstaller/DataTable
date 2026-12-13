#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《天地劫：幽城再临》UnityFS 完整性检测与 UnityCN 原地解密模块。"""
from __future__ import annotations

import json
import os
import re
import struct
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import List, Optional, Tuple

import UnityPy
from rich.progress import BarColumn, Progress, TextColumn, TimeRemainingColumn

try:
    from UnityPy.enums.BundleFile import CompressionFlags
    from UnityPy.helpers.CompressionHelper import DECOMPRESSION_MAP as UNITYFS_DECOMPRESSION_MAP
except Exception:
    CompressionFlags = None
    UNITYFS_DECOMPRESSION_MAP = None

from KalpaCommon import DEFAULT_JOBS, UNITY_BUNDLE_MAGICS, console


def unityfs_is_complete(path: Path) -> bool:
    """UnityFS 结构自洽（块表能解析、压缩数据不超出文件）。

    清单里的 size 偶尔和实际文件差几个字节（例如包里那个名为 StandaloneWindows64 的
    清单包，且它的 hash 是全 0 占位），这时用它兜底判断文件是否完整。
    """
    if not is_unity_bundle_file(path):
        return False
    blocks = get_unityfs_blocks(Path(path))
    if not blocks:
        return False
    try:
        file_size = os.path.getsize(path)
    except OSError:
        return False
    total_compressed = sum(compressed for _uncompressed, compressed, _flags in blocks)
    return 0 < total_compressed <= file_size



UNITYFS_FLAG_BLOCK_INFO_AT_END = 0x80  # BlockInfoAtTheEnd：compressedBlockInfo 在文件末尾
UNITYFS_COMPRESSION_MASK = 0x3F
UNITYFS_COMPRESSION_NONE = 0
UNITYFS_BLOCK_ENCRYPTED = 0x100  # block flags 上的 UnityCN 加密位
UNITYFS_ENCRYPTION_FLAGS = 0x1400  # 头部 flags 上的 UnityCN 加密位（旧 0x400 / 新 0x1000）


def is_unity_bundle_file(path: Path) -> bool:
    """注意：UnityFS 后跟的是 \0，不能直接和 b"UnityFS" 比较。"""
    try:
        with open(path, "rb") as f:
            magic = f.read(8)
        return magic.rstrip(b"\0") in UNITY_BUNDLE_MAGICS
    except OSError:
        return False


def get_unityfs_flags(path: Path) -> Optional[int]:
    """快速读取 UnityFS 头部的 flags（仅作为 compressedBlockInfo 解析失败时的兜底）。"""
    try:
        with open(path, "rb") as f:
            head = f.read(0x100)
        if not head.startswith(b"UnityFS\0"):
            return None
        off = 8
        off += 4  # version
        # unityVersion + unityRevision 两个 C 字符串
        off = head.index(b"\0", off) + 1
        off = head.index(b"\0", off) + 1
        off += 8  # size
        off += 8  # compressedBlockInfoSize + decompressedBlockInfoSize
        return struct.unpack_from(">I", head, off)[0]
    except Exception:
        return None


def _read_cstring(buf: bytes, off: int) -> Tuple[bytes, int]:
    end = buf.index(b"\0", off)
    return buf[off:end], end + 1


def _unityfs_needs_block_align(version: int, unity_revision: bytes) -> bool:
    """version >= 7 或 Unity 2019.4.15+ 时，block 数据前会做 16 字节对齐。"""
    if version >= 7:
        return True
    m = re.match(rb"(\d+)\.(\d+)\.(\d+)", unity_revision)
    if not m:
        return False
    return tuple(int(g) for g in m.groups()) >= (2019, 4, 15)


def _decompress_unityfs_block_info(
    blob: bytes, uncompressed_size: int, flags: int
) -> Optional[bytes]:
    """按头部 flags 的压缩方式解压 compressedBlockInfo；失败返回 None。"""
    comp = flags & UNITYFS_COMPRESSION_MASK
    if comp == UNITYFS_COMPRESSION_NONE:
        return blob
    if UNITYFS_DECOMPRESSION_MAP is None:
        return None
    try:
        data = UNITYFS_DECOMPRESSION_MAP[CompressionFlags(comp)](blob, uncompressed_size)
    except Exception:
        return None
    return data if len(data) == uncompressed_size else None


def get_unityfs_blocks(path: Path) -> Optional[List[Tuple[int, int, int]]]:
    """解析 UnityFS 的 compressedBlockInfo，返回 [(uncompressedSize, compressedSize, flags), ...]。

    加密包与已解密的包，compressedBlockInfo 本身都是普通压缩数据（UnityCN 只加密
    数据块，加密位写在 block flags 的 0x100 上），所以两种包都能在这里解出来。
    解析/解压失败（文件截断、压缩方式不支持等）返回 None。
    """
    try:
        with open(path, "rb") as f:
            file_size = os.fstat(f.fileno()).st_size
            head = f.read(0x100)
            if not head.startswith(b"UnityFS\0"):
                return None
            off = 8
            version = struct.unpack_from(">I", head, off)[0]
            off += 4
            _, off = _read_cstring(head, off)  # unityVersion
            unity_revision, off = _read_cstring(head, off)  # unityRevision
            off += 8  # size
            compressed_size = struct.unpack_from(">I", head, off)[0]
            off += 4
            uncompressed_size = struct.unpack_from(">I", head, off)[0]
            off += 4
            flags = struct.unpack_from(">I", head, off)[0]
            off += 4

            if flags & UNITYFS_FLAG_BLOCK_INFO_AT_END:
                positions = [file_size - compressed_size]
            else:
                # UnityCN 加密包在 flags 之后多了 70 字节解密表，compressedBlockInfo 在其后
                positions = [off, off + 70]
                if _unityfs_needs_block_align(version, unity_revision):
                    positions = [(p + 15) & ~15 for p in positions]

            block_info = None
            for pos in positions:
                if pos < 0 or pos + compressed_size > file_size:
                    continue
                f.seek(pos)
                block_info = _decompress_unityfs_block_info(
                    f.read(compressed_size), uncompressed_size, flags
                )
                if block_info is not None:
                    break
            if block_info is None or len(block_info) < 20:
                return None

            # compressedBlockInfo 结构：16 字节 hash + u32 blockCount + blockCount * (u32, u32, u16)
            count = struct.unpack_from(">I", block_info, 16)[0]
            blocks = []
            pos = 20
            for _ in range(count):
                if pos + 10 > len(block_info):
                    return None
                uncompressed, compressed, block_flags = struct.unpack_from(">IIH", block_info, pos)
                pos += 10
                blocks.append((uncompressed, compressed, block_flags))
            return blocks
    except Exception:
        return None


def is_unityfs_encrypted(path: Path) -> bool:
    """判断 AssetBundle 是否仍处于 UnityCN 加密状态（也就是还没解密）。

    UnityCN 加密包的 compressedBlockInfo 本身可以正常解压，但其中每个数据块
    的 flags 都带 0x100 加密位（UnityPy 正是按该位决定是否 decrypt_block）；
    解密后由 UnityPy 重新打包，flags 只剩普通压缩类型，加密位被清掉。
    """
    blocks = get_unityfs_blocks(path)
    if blocks is None:
        # compressedBlockInfo 解析失败时，退回头部 flags 判断
        flags = get_unityfs_flags(path)
        return bool(flags & UNITYFS_ENCRYPTION_FLAGS) if flags is not None else False
    return any(block_flags & UNITYFS_BLOCK_ENCRYPTED for _, _, block_flags in blocks)


def decrypt_asset_file_inplace(path: Path, force: bool = False) -> bool:
    """用 UnityCN key 原地解密一个 AssetBundle。"""
    tmp = path.with_suffix(path.suffix + ".dec.tmp")
    try:
        env = UnityPy.load(str(path))
        # 用 lz4 packer 重新打包，输出标准 UnityFS，BlockInfoAtTheEnd 会置位，
        # 也就是 compressedBlockInfo 位于文件末尾。
        data = env.file.save("lz4")
        if not data:
            return False
        with open(tmp, "wb") as f:
            f.write(data)
        os.replace(tmp, path)
        return True
    except Exception:
        if tmp.exists():
            tmp.unlink()
        return False


def decrypt_bundle_worker(path_str: str) -> Tuple[str, bool]:
    """供独立 ProcessPoolExecutor 调用的 UnityCN 解密 Worker（规避 GIL，不拖慢下载线程）。"""
    p = Path(path_str)
    if not p.is_file() or not is_unity_bundle_file(p):
        return path_str, True
    if not is_unityfs_encrypted(p):
        return path_str, True
    return path_str, decrypt_asset_file_inplace(p, force=True)


def load_decrypt_state(state_path: Path) -> set:
    if not state_path.exists():
        return set()
    try:
        return set(json.loads(state_path.read_text(encoding="utf-8")))
    except Exception:
        return set()


def save_decrypt_state(state_path: Path, state: set) -> None:
    state_path.parent.mkdir(parents=True, exist_ok=True)
    state_path.write_text(
        json.dumps(sorted(state), ensure_ascii=False, indent=2),
        encoding="utf-8",
    )


def decrypt_asset_dir(
    root,
    jobs: int = DEFAULT_JOBS,
    force: bool = False,
    state_path: Optional[Path] = None,
) -> Tuple[int, int]:
    """原地解密目录下所有 UnityCN AssetBundle；state 避免重复解密。"""
    root = Path(root)
    if not root.exists():
        return 0, 0
    if state_path is None:
        state_path = root / ".unitycn_decrypted.json"

    state = load_decrypt_state(state_path)
    files = [
        p for p in root.rglob("*")
        if p.is_file() and p.suffix != ".tmp" and is_unity_bundle_file(p)
    ]

    targets = []
    for p in files:
        rel = str(p.relative_to(root))
        if force or rel not in state or is_unityfs_encrypted(p):
            targets.append((p, rel))

    if not targets:
        return 0, 0

    console.print(f"[cyan]UnityCN 原地解密[/cyan] {len(targets)} 个 AssetBundle")
    ok = fail = 0
    with Progress(
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        TextColumn("{task.completed}/{task.total}"),
        console=console,
    ) as progress:
        task = progress.add_task("[cyan]解密", total=len(targets))

        def one(item: Tuple[Path, str]) -> bool:
            path, _ = item
            return decrypt_asset_file_inplace(path, force=force)

        with ThreadPoolExecutor(max_workers=max(1, jobs)) as pool:
            futs = {pool.submit(one, t): t for t in targets}
            for fut in as_completed(futs):
                path, rel = futs[fut]
                if fut.result():
                    ok += 1
                    state.add(rel)
                else:
                    fail += 1
                    console.print(f"[red]✗ 解密失败: {path}[/red]")
                progress.advance(task)

    save_decrypt_state(state_path, state)
    console.print(f"[green]UnityCN 解密完成[/green] 成功={ok} 失败={fail}")
    return ok, fail



