#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《蓝色星原：旅谣》（Azur Promilia）魔改 YooAsset 清单解析模块（公测 OBT + CBT3 兼容）。

包含：
1. 逆向还原的 Base64StringPool 38 字符基数变换算法（将 Hash128Key 转为云端 .r 容器名）
2. YooAsset 紧凑二进制格式（PackageAssetCompact, PackageBundleCompact, PackagePackRes）解析
3. 透明支持 Gzip 压缩清单（公测 00_ 清单）与末尾名称池省略模式（通过 VString 还原真实 Unity 资产路径）
"""
from __future__ import annotations

import gzip
import struct
from dataclasses import dataclass, field
from pathlib import Path
from typing import Dict, List, Optional, Protocol, Tuple

# Base64StringPool 字符映射表（由 libil2cpp.so 逆向还原，大小为 38）
BASE64_TO_CHARS = [
    ' ', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
    'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm',
    'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', '.'
]


class _VStringLike(Protocol):
    def read(self, key: int) -> str: ...


def _build_ulong(u: int) -> str:
    """将 uint64 数字转换为 Base64StringPool 编码字符串。"""
    if u == 0:
        return ''
    chars = []
    while True:
        chars.append(BASE64_TO_CHARS[u % 38])
        if u <= 37:
            break
        u //= 38
    chars.reverse()
    return ''.join(chars)


def hash128_to_string(u0: int, u1: int) -> str:
    """将 Hash128Key (u64_0, u64_1) 转换为字符串（对应 .r 容器文件名）。"""
    return _build_ulong(u0) + _build_ulong(u1)


def normalize_bundle_path(bundle_name: str, is_unity_path: bool = False) -> str:
    """
    将 YooAsset 打包的 bundle 名称或 VString 还原的 Unity 资产路径转为清晰的相对输出路径。
    """
    s = bundle_name.replace('\\', '/').lstrip('/')
    known_exts = (
        '.bundle', '.bytes', '.json', '.usm', '.pck', '.bin', '.lua', '.ab', '.prefab',
    )

    if is_unity_path or '/' in s:
        if s.lower().startswith('assets/'):
            s = s[7:]
        if not any(s.lower().endswith(ext) for ext in known_exts):
            s += '.bundle'
        return s

    for p in ('rd_', 'rn_', 'rs_', 'd_', 's_'):
        if s.startswith(p):
            s = s[len(p):]
            break

    has_ext = any(s.endswith(ext) for ext in known_exts)
    if s.startswith('assets_'):
        s = s[len('assets_'):]
        parts = s.split('_')
        rel_path = '/'.join(parts)
        if not has_ext:
            rel_path += '.bundle'
        return rel_path
    elif not has_ext:
        return f"{s}.bundle"
    return s


@dataclass
class BundleInfo:
    bundle_name: str
    relative_path: str
    pack_res_name: str
    file_offset: int
    file_size: int
    file_crc: int
    is_encrypted: bool  # PackageBundleCompact.Encrypted == 1
    tags: int
    pack_res_id: int
    asset_vkey: int = 0  # 公测 OBT: 关联主资产的 VString 键


@dataclass
class ManifestInfo:
    package_name: str
    package_version: str
    file_version: str
    pipeline: str
    asset_count: int
    bundle_count: int
    pack_res_count: int
    name_pool_omitted: bool = False
    bundles: List[BundleInfo] = field(default_factory=list)
    pack_res_names: Dict[int, str] = field(default_factory=dict)
    pack_res_sizes: Dict[int, int] = field(default_factory=dict)

    def resolve_vstring_paths(self, vs: _VStringLike) -> int:
        """使用 VStringReader 将所有含 asset_vkey 的 Bundle 还原为真实 Unity 资产路径。"""
        resolved = 0
        for b in self.bundles:
            if b.asset_vkey > 0:
                path = vs.read(b.asset_vkey)
                if path:
                    b.bundle_name = path
                    b.relative_path = normalize_bundle_path(path, is_unity_path=True)
                    resolved += 1
        return resolved

    def find_vstring_bundle(self) -> Optional[BundleInfo]:
        """在 raw_base_package 清单中定位 vstring.bytes 对应的 Bundle（VString key == 1）。"""
        for b in self.bundles:
            if b.asset_vkey == 1 or 'vstring' in b.bundle_name.lower():
                return b
        return None


class YooManifestParser:
    """魔改 YooAsset 清单解析器（支持公测 Gzip + 无名称池格式与 CBT3 格式）。"""

    @staticmethod
    def _read_str(data: bytes, offset: int) -> Tuple[str, int]:
        str_len = struct.unpack_from('<H', data, offset)[0]
        offset += 2
        s = data[offset : offset + str_len].decode('utf-8', errors='replace')
        return s, offset + str_len

    @classmethod
    def parse(cls, data: bytes, vstring_reader: Optional[_VStringLike] = None) -> ManifestInfo:
        # 公测 CDN 清单文件为 Gzip 压缩流（1f 8b）
        if len(data) >= 2 and data[:2] == b'\x1f\x8b':
            data = gzip.decompress(data)

        magic = struct.unpack_from('<I', data, 0)[0]
        if magic != 5853007:  # 0x00594F4F ("OOY\0")
            raise ValueError(f"无效的 YooAsset 魔改 Magic: {magic}")

        offset = 4
        file_version, offset = cls._read_str(data, offset)
        offset += 1 + 1 + 1 + 4 + 4  # enable_addressable, loc_lower, inc_guid, output_style, build_type

        pipeline, offset = cls._read_str(data, offset)
        pkg_name, offset = cls._read_str(data, offset)
        pkg_ver, offset = cls._read_str(data, offset)
        pkg_note, offset = cls._read_str(data, offset)

        # PackageAssetCompact: (BundleID:i32, AssetPath_VString:i32, DependStart:i32, DependCount:i32, AssetTags:u32, AssetIndex:i32)
        asset_cnt = struct.unpack_from('<i', data, offset)[0]
        offset += 4
        assets_offset = offset
        offset += asset_cnt * 24

        # 记录每个 BundleID 对应的第一个资产的 VString 键，用于无名称池时还原路径
        bundle_to_vkey: Dict[int, int] = {}
        for i in range(asset_cnt):
            bid, vkey = struct.unpack_from('<ii', data, assets_offset + i * 24)
            if bid not in bundle_to_vkey and vkey > 0:
                bundle_to_vkey[bid] = vkey

        dep_pool_cnt = struct.unpack_from('<i', data, offset)[0]
        offset += 4
        offset += dep_pool_cnt * 4

        bundle_cnt = struct.unpack_from('<i', data, offset)[0]
        offset += 4
        bundles_offset = offset
        offset += bundle_cnt * 56

        ref_pool_cnt = struct.unpack_from('<i', data, offset)[0]
        offset += 4
        offset += ref_pool_cnt * 4

        hash_cnt = struct.unpack_from('<i', data, offset)[0]
        offset += 4
        offset += hash_cnt * 16

        pack_res_cnt = struct.unpack_from('<i', data, offset)[0]
        offset += 4
        pack_res_offset = offset
        offset += pack_res_cnt * 48

        # 公测 00_ 清单在 PackRes 后直接结束（省略末尾名称池）
        names: List[str] = []
        name_pool_omitted = offset >= len(data)
        if not name_pool_omitted and offset + 4 <= len(data):
            name_cnt = struct.unpack_from('<i', data, offset)[0]
            offset += 4
            for _ in range(name_cnt):
                s, offset = cls._read_str(data, offset)
                names.append(s)

        pack_res_names: Dict[int, str] = {}
        pack_res_sizes: Dict[int, int] = {}
        for i in range(pack_res_cnt):
            p = data[pack_res_offset + i * 48 : pack_res_offset + (i + 1) * 48]
            h1_0, h1_1, h2_0, h2_1, p_size, p_uid, p_crc = struct.unpack('<QQQQqII', p)
            pack_res_names[i] = hash128_to_string(h1_0, h1_1)
            pack_res_sizes[i] = p_size

        bundles: List[BundleInfo] = []
        for i in range(bundle_cnt):
            b = data[bundles_offset + i * 56 : bundles_offset + (i + 1) * 56]
            (
                f_size,
                f_crc,
                name_idx,
                dep_cnt,
                ref_off,
                ref_cnt,
                main_num,
                pack_id,
                f_off,
                tags,
                bundle_idx,
                b0,
                b1,
                b2,
                b3,
            ) = struct.unpack('<qIiiiiIIqIi4B', b)

            vkey = bundle_to_vkey.get(i, 0)
            p_name = pack_res_names.get(pack_id, f'pack_{pack_id}.r')
            is_enc = b0 == 1

            if not name_pool_omitted and 0 <= name_idx < len(names):
                b_name = names[name_idx]
                rel_path = normalize_bundle_path(b_name, is_unity_path=False)
            else:
                b_name = f'bundle_{i}'
                rel_path = f'{b_name}.bundle'

            bundles.append(
                BundleInfo(
                    bundle_name=b_name,
                    relative_path=rel_path,
                    pack_res_name=p_name,
                    file_offset=f_off,
                    file_size=f_size,
                    file_crc=f_crc,
                    is_encrypted=is_enc,
                    tags=tags,
                    pack_res_id=pack_id,
                    asset_vkey=vkey,
                )
            )

        info = ManifestInfo(
            package_name=pkg_name,
            package_version=pkg_ver,
            file_version=file_version,
            pipeline=pipeline,
            asset_count=asset_cnt,
            bundle_count=bundle_cnt,
            pack_res_count=pack_res_cnt,
            name_pool_omitted=name_pool_omitted,
            bundles=bundles,
            pack_res_names=pack_res_names,
            pack_res_sizes=pack_res_sizes,
        )
        if vstring_reader is not None and name_pool_omitted:
            info.resolve_vstring_paths(vstring_reader)
        return info


def load_manifest(file_path: Path | str, vstring_reader: Optional[_VStringLike] = None) -> ManifestInfo:
    with open(file_path, 'rb') as f:
        data = f.read()
    return YooManifestParser.parse(data, vstring_reader=vstring_reader)
