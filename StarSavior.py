from __future__ import annotations

import argparse
from dataclasses import dataclass
import hashlib
import json
import os
import re
import shutil
import sys
import threading
import warnings
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Callable, Dict, Iterable, List, Optional, Tuple

SCRIPT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = SCRIPT_DIR / "Assets"
TABLE_BUNDLE_DIR = SCRIPT_DIR / "TableBundle"
MASTER_DIR = SCRIPT_DIR / "MasterData"
ILLUST_BUNDLE_DIR = SCRIPT_DIR / "IllustBundle"
PAINTING_DIR = SCRIPT_DIR / "Painting"

GAME_TITLE = "星之救援者"
START_PARAM_URL = "https://star-cdn.sbside.com/Review/StartParam.json"
DEFAULT_PLATFORM = "pc"
DEFAULT_DOWNLOAD_JOBS = 128
UNITY_FALLBACK_VERSION = "6000.0.61f1"
UNITY_USER_AGENT = (
    f"UnityPlayer/{UNITY_FALLBACK_VERSION} (UnityWebRequest/1.0, libcurl/8.5.0-DEV)"
)
# PC 端官方 CDN 目录为 StandaloneWindows64（旧的 Windows 会返回 HTTP 404）
PLATFORM_MAP = {
    "pc": ("PC", "StandaloneWindows64"),
    "aos": ("AOS", "Android"),
    "ios": ("IOS", "iOS"),
}
ADDR_REMOTE_PREFIX = "{Bs.Addressable.NKCAddressable.AddressablePath}/"
PACK_MAGIC_TYPE1 = b"\x01\xde\x21\x2b"  # 0x2B21DE01 (LE): 无 XOR，后续可选 LZ4 Frame
PACK_MAGIC_TYPE2 = b"\x02\xde\x21\x2b"  # 0x2B21DE02 (LE): MD5 XOR + 可选 LZ4 Frame
TABLE_MAGIC = PACK_MAGIC_TYPE2
LZ4_MAGIC = b"\x04\x22\x4d\x18"
TABLE_SKIP = 4
UNITYFS_MAGIC = b"UnityFS\x00"
TYPE1_XOR_KEY = bytes((0xFF, 0xBB, 0xCC, 0x21))
TYPE1_XOR_LIMIT = 128
TYPE2_XOR_LIMIT = 100 * 1024  # 102,400 字节
TABLE_KEY_SUFFIXES = (".bytes", ".txt", ".txt_KOR", ".txt_JPN")
# 仅作离线未知包兜底的旧版头部猜测常量
UNITYFS = bytes.fromhex("556E69747946530000000008352E782E")
XORED_HDR = bytes.fromhex("FFD5C3CFD3FDF9BBAABBAAB39F95D295")
HDR_KEY = bytes.fromhex("AABB")
XOR_LEN = TYPE2_XOR_LIMIT

_missing = []
try:
    import lz4.frame
    import lz4.block
except ImportError:
    _missing.append("lz4")
try:
    import requests
    from requests.adapters import HTTPAdapter
except ImportError:
    _missing.append("requests")
try:
    import UnityPy

    warnings.filterwarnings("ignore", message=".*Unity.*version.*")
    UnityPy.config.FALLBACK_UNITY_VERSION = UNITY_FALLBACK_VERSION
except ImportError:
    _missing.append("UnityPy")
try:
    from rich.console import Console
    from rich.progress import (
        Progress,
        BarColumn,
        DownloadColumn,
        MofNCompleteColumn,
        TextColumn,
        TimeElapsedColumn,
        TimeRemainingColumn,
        TransferSpeedColumn,
    )
except ImportError:
    _missing.append("rich")

if _missing:
    print("缺少依赖:", ", ".join(_missing))
    print("  pip install", " ".join(_missing))
    sys.exit(1)

try:
    import bson  # type: ignore
except ImportError:
    bson = None  # type: ignore

console = Console()
_TLS = threading.local()

try:
    from UnityCatalogReader import UnityCatalogReader
except ImportError:
    UnityCatalogReader = None  # type: ignore


# ── 基础 I/O 与 HTTP ──────────────────────────────────────────────────────────
def _http_session() -> requests.Session:
    sess = getattr(_TLS, "session", None)
    if sess is None:
        sess = requests.Session()
        adapter = HTTPAdapter(pool_connections=4, pool_maxsize=4)
        sess.mount("http://", adapter)
        sess.mount("https://", adapter)
        sess.headers.update({"User-Agent": UNITY_USER_AGENT})
        _TLS.session = sess
    return sess


def _export_workers(jobs: int) -> int:
    """UnityPy 解包/写图偏 CPU 与内存，避免 128 线程同时解码大图占满内存。"""
    cap = max(8, (os.cpu_count() or 8) * 2)
    return max(1, min(jobs, cap))


def _write_bytes_atomic(path: Path, data: bytes) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.parent / f".{path.name}.{os.getpid()}.{threading.get_ident()}.tmp"
    try:
        tmp.write_bytes(data)
        os.replace(tmp, path)
    except Exception:
        tmp.unlink(missing_ok=True)
        raise


def _write_text_atomic(path: Path, text: str, encoding: str = "utf-8") -> None:
    _write_bytes_atomic(path, text.encode(encoding))


def _save_image_atomic(path: Path, img) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.parent / f".{path.name}.{os.getpid()}.{threading.get_ident()}.tmp.png"
    try:
        img.save(str(tmp), format="PNG")
        os.replace(tmp, path)
    except Exception:
        tmp.unlink(missing_ok=True)
        raise


def _count_progress() -> Progress:
    return Progress(
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TextColumn("[progress.percentage]{task.percentage:>3.0f}%"),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=console,
        transient=False,
    )


def _download_progress() -> Progress:
    return Progress(
        TextColumn("[progress.description]{task.description}"),
        TextColumn("[dim]{task.fields[files]}[/dim]"),
        BarColumn(),
        DownloadColumn(),
        TransferSpeedColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=console,
        transient=False,
    )


# ── StudioBside Bundle 加解密与数据表解包 ────────────────────────────────────
def _xor_prefix(data: bytes, key: bytes, limit: int) -> bytes:
    n = min(len(data), limit)
    if n <= 0 or not key:
        return data
    klen = len(key)
    full_key = (key * (n // klen + 1))[:n]
    head = (
        int.from_bytes(data[:n], "big") ^ int.from_bytes(full_key, "big")
    ).to_bytes(n, "big")
    return head + data[n:]


def _decrypt_type1(data: bytes) -> bytes:
    """AssetBundleProvider_Type1: 前 128 字节循环 XOR {0xFF, 0xBB, 0xCC, 0x21}."""
    return _xor_prefix(data, TYPE1_XOR_KEY, TYPE1_XOR_LIMIT)


def _decrypt_type2(data: bytes, stem: str) -> bytes:
    """AssetBundleProvider_Type2: 前 102,400 字节循环 XOR MD5(stem + '.bytes')."""
    key = hashlib.md5(f"{stem}.bytes".encode("utf-8")).digest()
    return _xor_prefix(data, key, TYPE2_XOR_LIMIT)


def _decrypt_unityfs_legacy(data: bytes) -> Optional[bytes]:
    if len(data) < 48:
        return None
    bundle_key = _xor_prefix(data[:16], XORED_HDR, 16)
    buff = _xor_prefix(data[:XOR_LEN], bundle_key, XOR_LEN)
    if buff[16:18] != bytes.fromhex("D2BB"):
        return None
    header = _xor_prefix(buff, HDR_KEY, XOR_LEN)
    blockinfo_len = int.from_bytes(header[32:36], "big")
    off = 48 + blockinfo_len
    single = b"0.0" in data[off : off + 64]
    single_h = b"0.0" in header[off : off + 64]
    if single:
        return header[:128] + data[128:]
    if single_h:
        return header + data[XOR_LEN:]
    return header[:128] + buff[128:] + data[XOR_LEN:]


def extract_bundle_stem(path_or_id: str) -> str:
    """规范化反斜杠并提取不含 .bundle 的 32 位十六进制 stem。"""
    normalized = path_or_id.replace("\\", "/")
    base = normalized.rsplit("/", 1)[-1]
    if base.lower().endswith(".bundle"):
        base = base[:-7]
    return base


def decrypt_unityfs(
    data: bytes,
    stem: str = "",
    provider_id: str = "",
) -> Optional[bytes]:
    """按 StudioBside AssetBundleProvider(_Type1/_Type2) 规则解密 UnityFS Bundle。"""
    if data[:8] == UNITYFS_MAGIC:
        return data

    stem_candidates: List[str] = []
    if stem:
        clean_stem = extract_bundle_stem(stem)
        stem_candidates.append(clean_stem)
        # 兼容本地 Steam/Proton Data/eb/<32位stem><hash>.bundle 文件名
        if len(clean_stem) > 32:
            stem_candidates.append(clean_stem[:32])

    if provider_id:
        if "Type1" in provider_id:
            dec = _decrypt_type1(data)
            if dec[:8] == UNITYFS_MAGIC:
                return dec
        elif "Type2" in provider_id:
            for cand in stem_candidates:
                dec = _decrypt_type2(data, cand)
                if dec[:8] == UNITYFS_MAGIC:
                    return dec

    for cand in stem_candidates:
        dec = _decrypt_type2(data, cand)
        if dec[:8] == UNITYFS_MAGIC:
            return dec

    dec1 = _decrypt_type1(data)
    if dec1[:8] == UNITYFS_MAGIC:
        return dec1

    dec_legacy = _decrypt_unityfs_legacy(data)
    if dec_legacy is not None and dec_legacy[:8] == UNITYFS_MAGIC:
        return dec_legacy
    return None


def decrypt_bundle_file_in_place(
    path: Path,
    stem: str = "",
    provider_id: str = "",
) -> str:
    """仅就地解密前 <=100 KiB 头部，避免对数百 MB 资产包整文件读写。返回 plain|decrypted|failed。"""
    if not path.is_file():
        return "failed"
    fsize = path.stat().st_size
    if fsize < 8:
        return "failed"
    real_stem = stem or path.stem
    with open(path, "r+b") as f:
        if f.read(8) == UNITYFS_MAGIC:
            return "plain"
        f.seek(0)
        prefix_len = min(fsize, TYPE2_XOR_LIMIT)
        prefix = f.read(prefix_len)
        dec = decrypt_unityfs(prefix, stem=real_stem, provider_id=provider_id)
        if dec is None:
            return "failed"
        f.seek(0)
        f.write(dec[:prefix_len])
        return "decrypted"


class FileNameMasking:
    def __init__(self, filename: str):
        if not filename.endswith(".bytes"):
            filename = filename + ".bytes"
        md5_hash = hashlib.md5(filename.encode("utf-8")).digest()
        self.mask_bytes = bytearray(md5_hash)
        self.mask_longs = [
            int.from_bytes(md5_hash[0:8], "little", signed=False),
            int.from_bytes(md5_hash[8:16], "little", signed=False),
        ]

    def decrypt(
        self,
        buffer: bytearray,
        offset: int,
        size: int,
        file_position: int,
        skip_bytes: int = 0,
    ):
        pos = 0
        while pos < size:
            bi = offset + pos
            cfp = file_position + pos
            if cfp < skip_bytes:
                pos += 1
                continue
            kp = cfp - skip_bytes
            if kp % 8 == 0 and size - pos >= 8 and bi % 8 == 0:
                mask = self.mask_longs[(kp // 8) % len(self.mask_longs)]
                value = (
                    int.from_bytes(buffer[bi : bi + 8], "little", signed=False) ^ mask
                )
                buffer[bi : bi + 8] = value.to_bytes(8, "little", signed=False)
                pos += 8
            else:
                buffer[bi] ^= self.mask_bytes[kp % len(self.mask_bytes)]
                pos += 1


def decrypt_table_file(content: bytes, filename: str) -> bytes:
    """NKM.System.TextPacking PackType 2: 跳过前 4 字节魔数，按 MD5(name+'.bytes') 循环 XOR。"""
    if len(content) <= TABLE_SKIP:
        return content
    base = os.path.splitext(filename)[0]
    key = hashlib.md5(f"{base}.bytes".encode("utf-8")).digest()
    body = content[TABLE_SKIP:]
    return content[:TABLE_SKIP] + _xor_prefix(body, key, len(body))


def lz4_decompress(data: bytes) -> bytes:
    """标准 LZ4 Frame 解压，带 K4os 独立大块（B.Indep=1）逐块回退。"""
    try:
        return lz4.frame.decompress(data)
    except Exception:
        pass
    if len(data) < 7 or data[:4] != LZ4_MAGIC:
        raise ValueError("不是有效的 LZ4 Frame")
    flg, bd = data[4], data[5]
    if (flg & 0x20) == 0:
        raise ValueError("LZ4 Frame 相关块解压失败")
    pos = 6
    if flg & 0x08:
        pos += 8
    if flg & 0x01:
        pos += 4
    pos += 1  # header checksum
    if pos > len(data):
        raise ValueError("LZ4 Frame 头部截断")
    max_block = {4: 64 << 10, 5: 256 << 10, 6: 1 << 20, 7: 4 << 20}.get(
        (bd >> 4) & 7, 4 << 20
    )
    out = bytearray()
    while pos + 4 <= len(data):
        bsize = int.from_bytes(data[pos : pos + 4], "little")
        pos += 4
        if bsize == 0:
            break
        unc = bool(bsize & 0x80000000)
        bsize &= 0x7FFFFFFF
        if pos + bsize > len(data):
            raise ValueError("LZ4 Frame 块越界")
        block = data[pos : pos + bsize]
        pos += bsize
        if flg & 0x10:
            pos += 4
        if unc:
            out.extend(block)
            continue
        done = False
        for dest in (max_block, 4 << 20, 16 << 20):
            try:
                out.extend(lz4.block.decompress(block, uncompressed_size=dest))
                done = True
                break
            except Exception:
                continue
        if not done:
            out.extend(lz4.block.decompress(block))
    return bytes(out)


def _looks_like_bson(data: bytes) -> bool:
    if len(data) < 5:
        return False
    doc_len = int.from_bytes(data[:4], "little", signed=False)
    return 5 <= doc_len <= len(data) and data[doc_len - 1] == 0


def process_table_data(content: bytes, filename: str) -> Tuple[str, bool]:
    """解码 NKM.System.TextPacking（PackType 1/2）、裸 LZ4 Frame 或纯文本 JSONC/SRT。"""
    body = content
    if body[:4] == PACK_MAGIC_TYPE2:
        body = decrypt_table_file(body, filename)[TABLE_SKIP:]
    elif body[:4] == PACK_MAGIC_TYPE1:
        body = body[TABLE_SKIP:]

    decomp = lz4_decompress(body) if body[:4] == LZ4_MAGIC else body

    if bson is not None and _looks_like_bson(decomp):
        try:
            docs = bson.decode_all(decomp)
            if docs:
                text = json.dumps(docs, indent=4, ensure_ascii=False)
                return text, False
        except Exception:
            pass

    text = decomp.decode("utf-8-sig", errors="replace")
    return text, "-->" in text[:128]


def sanitize_jsonc(text: str) -> str:
    """字符串感知的 JSONC 清洗：去 BOM、外部 // 与 /* */ 注释、尾随逗号并转义字符串内裸控制字符。"""
    if text.startswith("\ufeff"):
        text = text[1:]

    out1: List[str] = []
    n = len(text)
    i = 0
    in_str = False
    while i < n:
        c = text[i]
        if in_str:
            if c == "\\" and i + 1 < n:
                out1.append(c)
                out1.append(text[i + 1])
                i += 2
                continue
            if c == '"':
                in_str = False
                out1.append(c)
                i += 1
                continue
            oc = ord(c)
            if oc < 0x20:
                if c == "\n":
                    out1.append("\\n")
                elif c == "\r":
                    out1.append("\\r")
                elif c == "\t":
                    out1.append("\\t")
                else:
                    out1.append(f"\\u{oc:04x}")
                i += 1
                continue
            out1.append(c)
            i += 1
        else:
            if c == '"':
                in_str = True
                out1.append(c)
                i += 1
            elif c == "/" and i + 1 < n and text[i + 1] == "/":
                i += 2
                while i < n and text[i] != "\n":
                    i += 1
            elif c == "/" and i + 1 < n and text[i + 1] == "*":
                i += 2
                while i + 1 < n and not (text[i] == "*" and text[i + 1] == "/"):
                    i += 1
                i = i + 2 if i + 1 < n else n
            else:
                out1.append(c)
                i += 1

    no_comments = "".join(out1)

    out2: List[str] = []
    m = len(no_comments)
    i = 0
    in_str = False
    while i < m:
        c = no_comments[i]
        if in_str:
            if c == "\\" and i + 1 < m:
                out2.append(c)
                out2.append(no_comments[i + 1])
                i += 2
                continue
            if c == '"':
                in_str = False
            out2.append(c)
            i += 1
        else:
            if c == '"':
                in_str = True
                out2.append(c)
                i += 1
            elif c == ",":
                j = i + 1
                while j < m and no_comments[j] in " \t\r\n":
                    j += 1
                if j < m and no_comments[j] in "}]":
                    i += 1
                else:
                    out2.append(c)
                    i += 1
            else:
                out2.append(c)
                i += 1
    return "".join(out2)


def _selfcheck() -> None:
    name = "SELFCHECK_TABLE"
    plain_tbl = PACK_MAGIC_TYPE2 + LZ4_MAGIC + b"\x40\x40" + b"\x00" * 10
    assert decrypt_table_file(decrypt_table_file(plain_tbl, name), name) == plain_tbl

    raw1 = UNITYFS_MAGIC + bytes((i * 7 + 13) & 0xFF for i in range(248))
    enc1 = _decrypt_type1(raw1)
    assert enc1[128:] == raw1[128:]
    assert decrypt_unityfs(enc1, "any_stem", "AssetBundleProvider_Type1") == raw1
    assert decrypt_unityfs(enc1, "any_stem") == raw1

    stem2 = "deadbeef0123456789abcdef01234567"
    raw2 = UNITYFS_MAGIC + b"\x5a" * (TYPE2_XOR_LIMIT + 16)
    enc2 = _decrypt_type2(raw2, stem2)
    assert enc2[TYPE2_XOR_LIMIT:] == raw2[TYPE2_XOR_LIMIT:]
    assert decrypt_unityfs(enc2, stem2, "AssetBundleProvider_Type2") == raw2
    assert decrypt_unityfs(enc2, stem2) == raw2
    assert decrypt_unityfs(raw2, stem2, "AssetBundleProvider") == raw2

    dirty = (
        '\ufeff{\n  // comment\n  "url": "https://a//b/*keep*/",\n'
        '  /* block */\n  "s": "a\nb",\n  "arr": [1, 2, ],\n}'
    )
    parsed = json.loads(sanitize_jsonc(dirty))
    assert parsed["url"] == "https://a//b/*keep*/"
    assert parsed["s"] == "a\nb"
    assert parsed["arr"] == [1, 2]


def export_textassets(bundle_data: bytes) -> List[Tuple[bytes, str]]:
    env = UnityPy.load(bundle_data)
    out = []
    for obj in env.objects:
        if obj.type.name != "TextAsset":
            continue
        ta = obj.read()
        script = getattr(ta, "m_Script", None)
        if script is None:
            continue
        if isinstance(script, str):
            payload = script.encode("utf-8", "surrogateescape")
        else:
            payload = bytes(script)
        out.append((payload, getattr(ta, "m_Name", "") or ""))
    return out


# ── StartParam / Catalog（支持 catalog_test.hash + m_BundleInfos + 本地缓存）─
@dataclass
class VersionInfo:
    platform: str
    server: str
    bundle_version: str
    build: int
    base_url: str
    catalog_filename: str
    catalog_url: str
    hash_url: str
    catalog_hash: str


@dataclass
class CatalogSnapshot:
    version: VersionInfo
    assets: List[dict]
    bundle_hashes: Dict[str, str]  # stem -> lowercase hex uint32 from m_BundleInfos


def _parse_build_num(val) -> int:
    if isinstance(val, int):
        return val
    if isinstance(val, str):
        try:
            return int(val.strip())
        except ValueError:
            return 0
    return 0


def _pick_latest_bundle(entries: list, server: str) -> Tuple[str, int]:
    """选取 VersionMapping 中 Build 最大的条目（优先匹配 ServerList）。"""
    valid = [m for m in entries if isinstance(m, dict) and m.get("Bundle")]
    if server:
        matched = [m for m in valid if m.get("ServerList") == server]
        if matched:
            valid = matched
    best_bundle = ""
    best_build = -1
    for m in valid:
        bnum = _parse_build_num(m.get("Build", 0))
        if bnum >= best_build:
            best_build = bnum
            best_bundle = str(m["Bundle"])
    return best_bundle, best_build


def fetch_version_info(
    platform: str,
    server: str,
    start_param_url: str,
) -> VersionInfo:
    plat = platform.lower()
    if plat not in PLATFORM_MAP:
        raise ValueError(f"不支持的平台: {platform}")
    vk, url_path = PLATFORM_MAP[plat]

    sess = _http_session()
    sp = sess.get(start_param_url, timeout=15)
    sp.raise_for_status()
    start = json.loads(sanitize_jsonc(sp.text))

    base = (start.get("AssetBasePath") or "").rstrip("/")
    cat_name = start.get("AssetCatalogFileName") or "catalog_test.json"
    entries = start.get("VersionMapping", {}).get(vk, [])
    bundle, build = _pick_latest_bundle(entries, server)
    if not bundle:
        raise RuntimeError(f"StartParam.json 未找到有效的 VersionMapping.{vk}.Bundle")

    ver_base = f"{base}/{url_path}/{bundle}"
    catalog_url = f"{ver_base}/{cat_name}"
    hash_name = (
        re.sub(r"\.json$", ".hash", cat_name, flags=re.IGNORECASE)
        if cat_name.lower().endswith(".json")
        else f"{cat_name}.hash"
    )
    hash_url = f"{ver_base}/{hash_name}"

    catalog_hash = ""
    try:
        hr = sess.get(hash_url, timeout=15)
        if hr.status_code == 200:
            catalog_hash = hr.text.strip()
    except Exception:
        pass

    return VersionInfo(
        platform=plat,
        server=server,
        bundle_version=bundle,
        build=build,
        base_url=ver_base,
        catalog_filename=cat_name,
        catalog_url=catalog_url,
        hash_url=hash_url,
        catalog_hash=catalog_hash,
    )


def _extract_bundle_infos(raw_catalog: bytes) -> Dict[str, str]:
    """解析 StudioBside 自定义扩展字段 m_BundleInfos（[{Name, Hash}]）-> {stem: hex}。"""
    out: Dict[str, str] = {}
    try:
        m = re.search(rb'"m_BundleInfos"\s*:\s*(\[.*?\])', raw_catalog, re.DOTALL)
        if m:
            infos = json.loads(m.group(1).decode("utf-8"))
        else:
            infos = json.loads(raw_catalog.decode("utf-8")).get("m_BundleInfos") or []
        for entry in infos:
            if not isinstance(entry, dict):
                continue
            name = entry.get("Name")
            hval = entry.get("Hash")
            if isinstance(name, str) and name and isinstance(hval, int):
                out[name] = f"{hval & 0xFFFFFFFF:x}"
    except Exception:
        pass
    return out


def _read_cached_catalog(
    vinfo: VersionInfo,
    cache_dirs: Iterable[Path],
) -> Optional[bytes]:
    if not vinfo.catalog_hash:
        return None
    for d in cache_dirs:
        cat_path = d / vinfo.catalog_filename
        meta_path = d / "catalog_meta.json"
        if not cat_path.is_file() or not meta_path.is_file():
            continue
        try:
            meta = json.loads(meta_path.read_text(encoding="utf-8"))
        except Exception:
            continue
        if (
            meta.get("platform") == vinfo.platform
            and meta.get("bundle_version") == vinfo.bundle_version
            and meta.get("catalog_hash") == vinfo.catalog_hash
        ):
            return cat_path.read_bytes()
    return None


def fetch_catalog_snapshot(
    platform: str,
    server: str,
    start_param_url: str,
    version_info: Optional[VersionInfo] = None,
    cache_dirs: Iterable[Path] = (),
    save_cache_dir: Optional[Path] = None,
    force: bool = False,
) -> CatalogSnapshot:
    if UnityCatalogReader is None:
        raise RuntimeError("需要 UnityCatalogReader.py")
    vinfo = version_info or fetch_version_info(platform, server, start_param_url)

    raw_bytes: Optional[bytes] = None
    if not force:
        raw_bytes = _read_cached_catalog(vinfo, cache_dirs)
        if raw_bytes is not None:
            console.print(f"[dim]复用本地缓存 {vinfo.catalog_filename}（hash={vinfo.catalog_hash}）[/dim]")

    if raw_bytes is None:
        r = _http_session().get(vinfo.catalog_url, timeout=60)
        r.raise_for_status()
        raw_bytes = r.content
        if save_cache_dir is not None:
            _write_bytes_atomic(save_cache_dir / vinfo.catalog_filename, raw_bytes)
            _write_text_atomic(
                save_cache_dir / "catalog_meta.json",
                json.dumps(
                    {
                        "platform": vinfo.platform,
                        "server": vinfo.server,
                        "bundle_version": vinfo.bundle_version,
                        "catalog_hash": vinfo.catalog_hash,
                        "catalog_filename": vinfo.catalog_filename,
                    },
                    indent=2,
                    ensure_ascii=False,
                ),
                encoding="utf-8",
            )

    bundle_hashes = _extract_bundle_infos(raw_bytes)
    assets = UnityCatalogReader(raw_bytes).get_asset_list()
    return CatalogSnapshot(version=vinfo, assets=assets, bundle_hashes=bundle_hashes)


def index_remote_bundles(assets: list) -> Dict[str, dict]:
    """索引 Catalog 中全部远端 CDN AssetBundle（自动排除本地 RuntimePath 内置包）。"""
    bundles: Dict[str, dict] = {}
    for a in assets:
        pk = a.get("primary_key") or ""
        if not isinstance(pk, str) or not pk.endswith(".bundle"):
            continue
        pid = a.get("provider_id") or ""
        if "AssetBundleProvider" not in pid:
            continue
        iid = (a.get("internal_id") or "").replace("\\", "/")
        if ADDR_REMOTE_PREFIX not in iid:
            continue
        if pk not in bundles:
            bundles[pk] = a
    return dict(sorted(bundles.items()))


def bundle_hash_tag(
    pk: str,
    asset: Optional[dict],
    bundle_hashes: Dict[str, str],
) -> str:
    stem = extract_bundle_stem(pk)
    if stem in bundle_hashes:
        return bundle_hashes[stem]
    if asset:
        crc = asset.get("crc") or ""
        if crc and crc != "0x00000000":
            return str(crc)
        h = asset.get("hash") or ""
        if h:
            return str(h)
    return stem


def classify_table_bundles(
    assets: list,
) -> Tuple[Dict[str, dict], Dict[str, List[str]]]:
    """primary 数据表(.bytes/.txt/.txt_KOR/.txt_JPN) → dependency_key 哈希 bundle。"""
    table_deps: set[str] = set()
    catalog_sets: Dict[str, set[str]] = {}
    for a in assets:
        pk = a.get("primary_key") or ""
        if isinstance(pk, str) and pk.endswith(TABLE_KEY_SUFFIXES):
            dep = a.get("dependency_key")
            if isinstance(dep, str) and dep.endswith(".bundle"):
                table_deps.add(dep)
                catalog_sets.setdefault(dep, set()).add(pk)

    remote_bundles = index_remote_bundles(assets)
    bundle_assets: Dict[str, dict] = {
        pk: remote_bundles[pk] for pk in sorted(table_deps) if pk in remote_bundles
    }
    # 兜底：若某个表包未命中标准前缀则按 AssetBundleProvider 补齐
    if len(bundle_assets) < len(table_deps):
        for a in assets:
            pk = a.get("primary_key") or ""
            if pk in table_deps and pk not in bundle_assets:
                bundle_assets[pk] = a

    catalog_map = {dep: sorted(pks) for dep, pks in sorted(catalog_sets.items())}
    return dict(sorted(bundle_assets.items())), catalog_map


# ── 下载、Manifest 与复用 ─────────────────────────────────────────────────────
def download_file(
    url: str,
    path: Path,
    expected_size: int = 0,
    retries: int = 4,
    timeout: int = 60,
    on_bytes: Optional[Callable[[int], None]] = None,
) -> bool:
    """完整则跳过；否则 Range 断点续传，416 则重下。"""
    if path.exists() and expected_size > 0 and path.stat().st_size == expected_size:
        if on_bytes is not None:
            on_bytes(expected_size)
        return True
    path.parent.mkdir(parents=True, exist_ok=True)
    sess = _http_session()

    reported = 0

    def _report(delta: int) -> None:
        nonlocal reported
        if on_bytes is not None and delta != 0:
            reported += delta
            on_bytes(delta)

    for attempt in range(retries):
        try:
            headers = {"Accept-Encoding": "identity"}
            mode = "wb"
            cur = 0
            if path.exists():
                cur = path.stat().st_size
                if expected_size > 0 and cur == expected_size:
                    _report(expected_size - reported)
                    return True
                # 若本地文件已被原地解密（UnityFS 头）却尺寸不匹配，禁止 Range 拼接，直接重下
                if cur >= 8:
                    with open(path, "rb") as f:
                        if f.read(8) == UNITYFS_MAGIC:
                            path.unlink(missing_ok=True)
                            cur = 0
                if cur > 0 and (expected_size <= 0 or cur < expected_size):
                    headers["Range"] = f"bytes={cur}-"
                    mode = "ab"
                elif expected_size > 0 and cur > expected_size:
                    path.unlink(missing_ok=True)
                    cur = 0
                    mode = "wb"

            if cur > reported:
                _report(cur - reported)

            with sess.get(url, headers=headers, stream=True, timeout=timeout) as resp:
                if resp.status_code == 416:
                    path.unlink(missing_ok=True)
                    if reported:
                        _report(-reported)
                    with sess.get(
                        url,
                        headers={"Accept-Encoding": "identity"},
                        stream=True,
                        timeout=timeout,
                    ) as resp2:
                        resp2.raise_for_status()
                        with open(path, "wb") as f:
                            for chunk in resp2.iter_content(262144):
                                if chunk:
                                    f.write(chunk)
                                    _report(len(chunk))
                else:
                    resp.raise_for_status()
                    if headers.get("Range") and resp.status_code == 200:
                        mode = "wb"
                        if reported:
                            _report(-reported)
                    with open(path, mode) as f:
                        for chunk in resp.iter_content(262144):
                            if chunk:
                                f.write(chunk)
                                _report(len(chunk))

            if expected_size > 0 and path.stat().st_size != expected_size:
                if attempt + 1 < retries:
                    continue
                return False
            return True
        except Exception:
            if attempt + 1 >= retries:
                return False
    return False


def _empty_manifest() -> dict:
    return {
        "version": 2,
        "platform": "",
        "server": "",
        "bundle_version": "",
        "catalog_hash": "",
        "bundles": {},
    }


def load_manifest(path: Path) -> dict:
    """加载 manifest（兼容旧版 {pk: size} 扁平格式）。"""
    if not path.exists():
        return _empty_manifest()
    try:
        raw = json.loads(path.read_text(encoding="utf-8"))
    except Exception:
        return _empty_manifest()
    if not isinstance(raw, dict):
        return _empty_manifest()
    if isinstance(raw.get("bundles"), dict):
        out = _empty_manifest()
        out.update(raw)
        return out
    bundles = {}
    for k, v in raw.items():
        if isinstance(v, int):
            bundles[k] = {"size": v, "hash": "", "provider": ""}
    out = _empty_manifest()
    out["bundles"] = bundles
    return out


def save_manifest(path: Path, data: dict) -> None:
    _write_text_atomic(path, json.dumps(data, indent=2, ensure_ascii=False), "utf-8")


def _manifest_bundles_complete(manifest: dict, bundle_dir: Path) -> bool:
    bundles = manifest.get("bundles") or {}
    if not bundles:
        return False
    for pk, info in bundles.items():
        p = bundle_dir / pk
        if not p.is_file():
            return False
        size = int(info.get("size", 0)) if isinstance(info, dict) else int(info or 0)
        if size > 0 and p.stat().st_size != size:
            return False
    return True


def _try_reuse_from_assets(
    pk: str,
    expected_size: int,
    expected_hash: str,
    dest: Path,
    assets_dir: Optional[Path],
    assets_manifest: dict,
) -> bool:
    """若 Assets/ 已存在同版本完好 bundle，直接复制到目标目录，避免重复下载。"""
    if assets_dir is None:
        return False
    src = assets_dir / pk
    if not src.is_file():
        return False
    if expected_size > 0 and src.stat().st_size != expected_size:
        return False
    entry = (assets_manifest.get("bundles") or {}).get(pk)
    if not isinstance(entry, dict):
        return False
    src_hash = str(entry.get("hash") or "")
    if expected_hash and src_hash and src_hash != expected_hash:
        return False
    dest.parent.mkdir(parents=True, exist_ok=True)
    tmp = dest.parent / f".{dest.name}.{os.getpid()}.{threading.get_ident()}.tmp"
    try:
        shutil.copy2(src, tmp)
        os.replace(tmp, dest)
        return True
    except Exception:
        tmp.unlink(missing_ok=True)
        return False


def _sync_bundle_set(
    *,
    label: str,
    vinfo: VersionInfo,
    target_bundles: Dict[str, dict],
    bundle_hashes: Dict[str, str],
    out_dir: Path,
    manifest_path: Path,
    manifest: dict,
    jobs: int = DEFAULT_DOWNLOAD_JOBS,
    retries: int = 4,
    force: bool = False,
    decrypt: bool = True,
    prune_stale: bool = False,
    mark_complete: bool = False,
    reuse_assets_dir: Optional[Path] = None,
) -> Tuple[int, bool]:
    """增量同步一组远程 Bundle 并可选就地解密。返回 (exit_code, changed_any)。"""
    out_dir.mkdir(parents=True, exist_ok=True)
    prev_bundles = dict(manifest.get("bundles") or {})
    assets_manifest = (
        load_manifest(reuse_assets_dir / "asset_manifest.json")
        if reuse_assets_dir is not None and reuse_assets_dir.resolve() != out_dir.resolve()
        else _empty_manifest()
    )

    new_bundles: Dict[str, dict] = {} if mark_complete else dict(prev_bundles)
    tasks: List[Tuple[str, int, str, str]] = []
    skipped_items: List[Tuple[str, str]] = []
    reused = 0

    for pk, a in sorted(target_bundles.items()):
        size = int(a.get("bundle_size") or 0)
        pid = a.get("provider_id") or ""
        htag = bundle_hash_tag(pk, a, bundle_hashes)
        path = out_dir / pk

        prev_entry = prev_bundles.get(pk)
        prev_hash = (
            str(prev_entry.get("hash") or "") if isinstance(prev_entry, dict) else ""
        )
        hash_changed = bool(prev_hash and htag and prev_hash != htag)

        if (
            not force
            and not hash_changed
            and path.exists()
            and size > 0
            and path.stat().st_size == size
        ):
            new_bundles[pk] = {"size": size, "hash": htag, "provider": pid}
            skipped_items.append((pk, pid))
            continue

        if (
            not force
            and _try_reuse_from_assets(
                pk, size, htag, path, reuse_assets_dir, assets_manifest
            )
        ):
            new_bundles[pk] = {"size": path.stat().st_size, "hash": htag, "provider": pid}
            skipped_items.append((pk, pid))
            reused += 1
            continue

        if path.exists() and (
            force or hash_changed or (size > 0 and path.stat().st_size > size)
        ):
            path.unlink(missing_ok=True)
        tasks.append((pk, size, htag, pid))

    skipped = len(skipped_items) - reused
    total_bytes = sum(s for _, s, _, _ in tasks)
    size_hint = (
        f"（约 {total_bytes / (1024 ** 3):.2f} GB）"
        if total_bytes >= 1024 ** 3
        else (f"（约 {total_bytes / (1024 ** 2):.1f} MB）" if total_bytes else "")
    )
    reuse_hint = f"，复用 Assets {reused}" if reused else ""
    console.print(
        f"[cyan]{label}[/cyan] 共 {len(target_bundles)} 个，"
        f"跳过 {skipped}{reuse_hint}，待下 {len(tasks)}{size_hint}"
    )

    changed = reused > 0
    ok = fail = dec_fail = 0
    lock = threading.Lock()
    done_files = 0
    since_flush = 0

    def _flush_manifest(completed_full: bool) -> None:
        manifest["bundles"] = dict(sorted(new_bundles.items()))
        if completed_full:
            manifest["platform"] = vinfo.platform
            manifest["server"] = vinfo.server
            manifest["bundle_version"] = vinfo.bundle_version
            manifest["catalog_hash"] = vinfo.catalog_hash
        save_manifest(manifest_path, manifest)

    if tasks:
        try:
            with _download_progress() as progress:
                tid = progress.add_task(
                    f"[cyan]下载 {label}",
                    total=total_bytes if total_bytes > 0 else len(tasks),
                    files=f"0/{len(tasks)}",
                )

                def one(pk: str, size: int, htag: str, pid: str) -> Tuple[str, bool, bool]:
                    url = f"{vinfo.base_url}/{pk}"
                    path = out_dir / pk
                    cb = (
                        (lambda n: progress.advance(tid, n))
                        if total_bytes > 0
                        else None
                    )
                    ok_dl = download_file(
                        url, path, expected_size=size, retries=retries, on_bytes=cb
                    )
                    if not ok_dl:
                        return pk, False, True
                    dec_ok = True
                    if decrypt:
                        st = decrypt_bundle_file_in_place(path, stem=path.stem, provider_id=pid)
                        dec_ok = st in ("plain", "decrypted")
                    actual_sz = path.stat().st_size if path.exists() else size
                    with lock:
                        new_bundles[pk] = {
                            "size": actual_sz,
                            "hash": htag,
                            "provider": pid,
                        }
                    return pk, True, dec_ok

                with ThreadPoolExecutor(max_workers=max(1, jobs)) as ex:
                    futs = [
                        ex.submit(one, pk, size, htag, pid)
                        for pk, size, htag, pid in tasks
                    ]
                    for fut in as_completed(futs):
                        pk, dl_ok, dec_ok = fut.result()
                        done_files += 1
                        if total_bytes <= 0:
                            progress.advance(tid, 1)
                        progress.update(tid, files=f"{done_files}/{len(tasks)}")
                        if dl_ok:
                            ok += 1
                            changed = True
                            since_flush += 1
                            if not dec_ok:
                                dec_fail += 1
                                console.print(f"[red]✗ 解密失败 {pk}[/red]")
                        else:
                            fail += 1
                            console.print(f"[red]✗ 下载失败 {pk}[/red]")
                        if since_flush >= 50:
                            with lock:
                                _flush_manifest(completed_full=False)
                                since_flush = 0
        finally:
            _flush_manifest(completed_full=False)

        console.print(
            f"[green]下载完成[/green] ok={ok} fail={fail} skip={skipped}"
            + (f" reuse={reused}" if reused else "")
            + (f" dec_fail={dec_fail}" if dec_fail else "")
        )
        if fail or dec_fail:
            return 1, changed
    else:
        console.print("[green]全部已是最新[/green]")

    # 确保跳过/复用的既有包同样完成原地解密
    if decrypt and skipped_items:
        dec_new = dec_bad = 0
        with ThreadPoolExecutor(max_workers=max(1, jobs)) as ex:
            futs = {
                ex.submit(
                    decrypt_bundle_file_in_place,
                    out_dir / pk,
                    extract_bundle_stem(pk),
                    pid,
                ): pk
                for pk, pid in skipped_items
            }
            for fut in as_completed(futs):
                st = fut.result()
                if st == "decrypted":
                    dec_new += 1
                elif st == "failed":
                    dec_bad += 1
                    console.print(f"[red]✗ 解密失败 {futs[fut]}[/red]")
        if dec_new:
            console.print(f"[green]补齐原地解密[/green] {dec_new} 个")
        if dec_bad:
            return 1, changed

    if prune_stale:
        stale_removed = 0
        for old_bp in out_dir.glob("*.bundle"):
            if old_bp.name not in target_bundles:
                old_bp.unlink(missing_ok=True)
                stale_removed += 1
                changed = True
        if stale_removed:
            console.print(f"[yellow]已清理过期包 {stale_removed} 个[/yellow]")

    _flush_manifest(completed_full=mark_complete)
    return 0, changed


# ── 子命令 1：assets（全量 PC 资产 Bundle）───────────────────────────────────
def cmd_assets(args) -> int:
    """下载并解密全量远端 PC 资产 Bundle 到 Assets/。"""
    _selfcheck()
    out_dir = Path(args.out)
    out_dir.mkdir(parents=True, exist_ok=True)
    manifest_path = out_dir / "asset_manifest.json"
    manifest = load_manifest(manifest_path)

    force = bool(args.force)
    limit = int(args.limit or 0)
    pattern = args.filter or ""
    full_sync = limit <= 0 and not pattern
    decrypt = not bool(args.no_decrypt)

    vinfo = fetch_version_info(args.platform, args.server, args.start_param)
    console.print(
        f"[cyan]目标版本[/cyan] platform={vinfo.platform} bundle={vinfo.bundle_version} "
        f"build={vinfo.build} hash={vinfo.catalog_hash or '(无)'}"
    )

    if (
        full_sync
        and not force
        and vinfo.catalog_hash
        and manifest.get("platform") == vinfo.platform
        and manifest.get("server") == vinfo.server
        and manifest.get("bundle_version") == vinfo.bundle_version
        and manifest.get("catalog_hash") == vinfo.catalog_hash
        and _manifest_bundles_complete(manifest, out_dir)
    ):
        bundles = manifest.get("bundles") or {}
        if decrypt:
            dec_new = dec_bad = 0
            with ThreadPoolExecutor(max_workers=max(1, args.jobs)) as ex:
                futs = {
                    ex.submit(
                        decrypt_bundle_file_in_place,
                        out_dir / pk,
                        extract_bundle_stem(pk),
                        str((info or {}).get("provider") or ""),
                    ): pk
                    for pk, info in bundles.items()
                }
                for fut in as_completed(futs):
                    st = fut.result()
                    if st == "decrypted":
                        dec_new += 1
                    elif st == "failed":
                        dec_bad += 1
            if dec_new:
                console.print(f"[green]补齐原地解密[/green] {dec_new} 个")
            if dec_bad:
                console.print(f"[red]发现 {dec_bad} 个包解密失败，请加 --force 重下[/red]")
                return 1
        console.print(
            f"[green]Catalog 哈希未变化，全部资产 Bundle 已是最新[/green]"
            f"（{len(bundles)} 个 → {out_dir}）"
        )
        return 0

    snap = fetch_catalog_snapshot(
        args.platform,
        args.server,
        args.start_param,
        version_info=vinfo,
        cache_dirs=(out_dir,),
        save_cache_dir=out_dir,
        force=force,
    )
    remote_bundles = index_remote_bundles(snap.assets)
    if pattern:
        rx = re.compile(pattern, re.IGNORECASE)
        matched_deps: set[str] = {pk for pk in remote_bundles if rx.search(pk)}
        for a in snap.assets:
            pk = a.get("primary_key") or ""
            dep = a.get("dependency_key") or ""
            if isinstance(pk, str) and isinstance(dep, str) and dep in remote_bundles:
                if rx.search(pk):
                    matched_deps.add(dep)
        remote_bundles = {pk: remote_bundles[pk] for pk in sorted(matched_deps)}
        console.print(f"[yellow]--filter {pattern!r}[/yellow] 命中 {len(remote_bundles)} 个 Bundle")
    if limit > 0:
        remote_bundles = dict(list(remote_bundles.items())[:limit])
        console.print(f"[yellow]--limit {limit}[/yellow]")

    if not remote_bundles:
        console.print("[yellow]没有匹配的资产 Bundle[/yellow]")
        return 0

    rc, _ = _sync_bundle_set(
        label="Assets Bundle",
        vinfo=vinfo,
        target_bundles=remote_bundles,
        bundle_hashes=snap.bundle_hashes,
        out_dir=out_dir,
        manifest_path=manifest_path,
        manifest=manifest,
        jobs=args.jobs,
        retries=args.retries,
        force=force,
        decrypt=decrypt,
        prune_stale=full_sync,
        mark_complete=full_sync,
    )
    if rc == 0:
        console.print(f"[bold green]Assets 完成[/bold green] → {out_dir}")
    return rc


# ── 子命令 2：table（数据表下载与导出）──────────────────────────────────────
def _process_one_table_bundle(
    bp: Path,
    out: Path,
    provider_id: str = "",
) -> Tuple[str, int, int, List[str], Optional[str]]:
    """返回 (bundle名, ok, fail, extracted_names, error)."""
    st = decrypt_bundle_file_in_place(bp, stem=bp.stem, provider_id=provider_id)
    if st == "failed":
        return bp.name, 0, 1, [], "bundle 解密失败"
    try:
        assets = export_textassets(bp.read_bytes())
    except Exception as e:
        return bp.name, 0, 1, [], f"加载失败: {e}"
    ok = fail = 0
    extracted: List[str] = []
    for content, name in assets:
        if not name:
            continue
        try:
            text, is_sub = process_table_data(content, name)
            ext = ".srt" if is_sub else ".json"
            _write_text_atomic(out / f"{name}{ext}", text, encoding="utf-8-sig")
            ok += 1
            extracted.append(name)
        except Exception:
            fail += 1
    return bp.name, ok, fail, sorted(set(extracted)), None


def _master_up_to_date(master_dir: Path, manifest: dict, map_path: Path) -> bool:
    if not master_dir.is_dir() or not any(master_dir.iterdir()):
        return False
    if not map_path.is_file():
        return False
    try:
        mdata = json.loads(map_path.read_text(encoding="utf-8"))
    except Exception:
        return False
    if not mdata.get("from_extract"):
        return False
    if (
        manifest.get("bundle_version")
        and mdata.get("extracted_bundle_version") != manifest.get("bundle_version")
    ):
        return False
    if (
        manifest.get("catalog_hash")
        and mdata.get("extracted_catalog_hash") != manifest.get("catalog_hash")
    ):
        return False
    return True


def _load_table_manifest(bundle_dir: Path) -> Tuple[Path, dict]:
    """读取 TableBundle/table_manifest.json，若尚不存在则兼容迁移旧根目录 asset_manifest.json。"""
    mpath = bundle_dir / "table_manifest.json"
    if mpath.is_file():
        return mpath, load_manifest(mpath)
    legacy = bundle_dir.parent / "asset_manifest.json"
    if legacy.is_file():
        return mpath, load_manifest(legacy)
    return mpath, _empty_manifest()


def cmd_table(args) -> int:
    """仅下载数据表 Bundle（TableBundle/）并解包导出到 MasterData/。"""
    _selfcheck()
    bundle_dir = Path(args.bundles_dir)
    out_dir = Path(args.out)
    assets_dir = Path(args.assets_dir) if getattr(args, "assets_dir", "") else ASSETS_DIR
    map_path = (
        Path(args.map_out)
        if getattr(args, "map_out", "")
        else bundle_dir / "table_bundle_map.json"
    )
    force = bool(getattr(args, "force", False))
    local_only = bool(getattr(args, "local_only", False))

    bundle_dir.mkdir(parents=True, exist_ok=True)
    out_dir.mkdir(parents=True, exist_ok=True)
    manifest_path, manifest = _load_table_manifest(bundle_dir)

    providers: Dict[str, str] = {
        pk: str(info.get("provider") or "")
        for pk, info in (manifest.get("bundles") or {}).items()
        if isinstance(info, dict) and info.get("provider")
    }
    changed = False

    if not local_only:
        vinfo = fetch_version_info(args.platform, args.server, args.start_param)
        console.print(
            f"[cyan]目标版本[/cyan] platform={vinfo.platform} bundle={vinfo.bundle_version} "
            f"build={vinfo.build} hash={vinfo.catalog_hash or '(无)'}"
        )

        hash_hit = (
            not force
            and bool(vinfo.catalog_hash)
            and manifest.get("platform") == vinfo.platform
            and manifest.get("server") == vinfo.server
            and manifest.get("bundle_version") == vinfo.bundle_version
            and manifest.get("catalog_hash") == vinfo.catalog_hash
            and _manifest_bundles_complete(manifest, bundle_dir)
        )
        if hash_hit:
            # 若旧 manifest 来自根目录迁移，落一份规范化 manifest 到 TableBundle/
            if not manifest_path.is_file():
                save_manifest(manifest_path, manifest)
            console.print(
                f"[green]Catalog 哈希未变化，数据表 Bundle 已是最新[/green]"
                f"（{len(manifest.get('bundles') or {})} 个）"
            )
            legacy_map = bundle_dir.parent / "table_bundle_map.json"
            check_map = map_path if map_path.is_file() else legacy_map
            if _master_up_to_date(out_dir, manifest, check_map):
                console.print(f"[green]MasterData 已是最新，跳过重复解包[/green] → {out_dir}")
                return 0
        else:
            snap = fetch_catalog_snapshot(
                args.platform,
                args.server,
                args.start_param,
                version_info=vinfo,
                cache_dirs=(assets_dir, bundle_dir),
                force=force,
            )
            table_bundles, catalog_map = classify_table_bundles(snap.assets)
            rc, changed = _sync_bundle_set(
                label="数据表 Bundle",
                vinfo=vinfo,
                target_bundles=table_bundles,
                bundle_hashes=snap.bundle_hashes,
                out_dir=bundle_dir,
                manifest_path=manifest_path,
                manifest=manifest,
                jobs=args.jobs,
                retries=args.retries,
                force=force,
                decrypt=True,
                prune_stale=True,
                mark_complete=True,
                reuse_assets_dir=assets_dir,
            )
            if rc:
                return rc
            for pk, a in table_bundles.items():
                if a.get("provider_id"):
                    providers[pk] = str(a["provider_id"])

            prev = {}
            if map_path.is_file():
                try:
                    prev = json.loads(map_path.read_text(encoding="utf-8"))
                except Exception:
                    prev = {}
            prev["platform"] = vinfo.platform
            prev["bundle_version"] = vinfo.bundle_version
            prev["catalog_hash"] = vinfo.catalog_hash
            prev["from_catalog"] = catalog_map
            prev["bundle_providers"] = dict(sorted(providers.items()))
            _write_text_atomic(
                map_path, json.dumps(prev, indent=2, ensure_ascii=False), encoding="utf-8"
            )

    bundles = sorted(bundle_dir.glob("*.bundle"))
    if not bundles:
        console.print(f"[red]未找到数据表 bundle: {bundle_dir}[/red]")
        return 1

    if not local_only and not force and not changed and _master_up_to_date(out_dir, manifest, map_path):
        console.print(f"[green]MasterData 已是最新，跳过重复解包[/green] → {out_dir}")
        return 0

    ok = fail = 0
    name_map: Dict[str, List[str]] = {}
    with _count_progress() as progress:
        task = progress.add_task("[cyan]导出数据表", total=len(bundles))
        with ThreadPoolExecutor(max_workers=_export_workers(args.jobs)) as ex:
            futs = {
                ex.submit(
                    _process_one_table_bundle,
                    bp,
                    out_dir,
                    providers.get(bp.name, ""),
                ): bp
                for bp in bundles
            }
            for fut in as_completed(futs):
                bname, o, f, extracted, err = fut.result()
                ok += o
                fail += f
                if extracted:
                    name_map[bname] = extracted
                if err:
                    console.print(f"[red]✗ {bname}: {err}[/red]")
                progress.advance(task)

    prev = {}
    if map_path.is_file():
        try:
            prev = json.loads(map_path.read_text(encoding="utf-8"))
        except Exception:
            prev = {}
    prev["from_extract"] = dict(sorted(name_map.items()))
    if manifest.get("bundle_version"):
        prev["extracted_bundle_version"] = manifest["bundle_version"]
    if manifest.get("catalog_hash"):
        prev["extracted_catalog_hash"] = manifest["catalog_hash"]
    _write_text_atomic(
        map_path, json.dumps(prev, indent=2, ensure_ascii=False), encoding="utf-8"
    )
    console.print(f"[bold green]Table 完成[/bold green] ok={ok} fail={fail} → {out_dir}")
    return 0 if fail == 0 else 2


# ── 子命令 3：painting（立绘下载与导出）──────────────────────────────────────
_RE_ILLUST_FULL = re.compile(r"^NKM_UNIT_.+_ILLUST\.png$", re.IGNORECASE)
_RE_ILLUST_UI = re.compile(r"^NKM_UNIT_.+_ILLUST_UI\.png$", re.IGNORECASE)


def load_json_loose(path: Path):
    text = path.read_text(encoding="utf-8-sig")
    try:
        return json.loads(text)
    except json.JSONDecodeError:
        return json.loads(sanitize_jsonc(text))


def _walk_unit_rows(obj, acc: list) -> None:
    if isinstance(obj, dict):
        if "m_UnitStrID" in obj or "m_IllustName" in obj:
            acc.append(obj)
        for v in obj.values():
            _walk_unit_rows(v, acc)
    elif isinstance(obj, list):
        for i in obj:
            _walk_unit_rows(i, acc)


def _strip_zero_width(text: str) -> str:
    return text.replace("\u200b", "").strip()


def _find_string_table_path(master: Path, lang: str) -> Optional[Tuple[Path, bool]]:
    """返回 (路径, 是否为按语种拆分的新版 STRING_COMMON_<LANG>.json)。"""
    code = lang.upper()
    candidates = [f"STRING_COMMON_{code}.json"]
    if code != "CHN":
        candidates.append("STRING_COMMON_CHN.json")
    if code != "KOR":
        candidates.append("STRING_COMMON_KOR.json")
    for fname in candidates:
        p = master / fname
        if p.is_file():
            return p, True
    legacy = master / "STRING_COMMON.json"
    if legacy.is_file():
        return legacy, False
    return None


def load_string_map(master: Path, lang: str) -> Dict[str, str]:
    found = _find_string_table_path(master, lang)
    if found is None:
        return {}
    path, is_split = found
    data = load_json_loose(path)
    rows = data.get("Data") if isinstance(data, dict) else data
    out: Dict[str, str] = {}
    if is_split:
        for row in rows or []:
            if not isinstance(row, dict):
                continue
            key = row.get("Key")
            if not key:
                continue
            val = _strip_zero_width(str(row.get("Value") or ""))
            if val:
                out[key] = val
        return out

    field = {
        "kor": "Value",
        "chn": "Value_CHN",
        "twn": "Value_TWN",
        "jpn": "Value_JPN",
        "eng": "Value_ENG",
    }.get(lang.lower(), "Value_CHN")
    for row in rows or []:
        if not isinstance(row, dict):
            continue
        key = row.get("Key")
        if not key:
            continue
        val = _strip_zero_width(
            str(row.get(field) or row.get("Value_CHN") or row.get("Value") or "")
        )
        if val:
            out[key] = val
    return out


def _safe_fs_name(text: str) -> str:
    table = str.maketrans(
        {
            "/": "／",
            "\\": "＼",
            ":": "：",
            "*": "＊",
            "?": "？",
            '"': "'",
            "<": "＜",
            ">": "＞",
            "|": "｜",
            "\n": "",
            "\r": "",
            "\t": " ",
        }
    )
    out = text.translate(table).strip()
    return out or "未知"


def painting_filename(
    cha: str,
    skin: str,
    used: set[str],
    notes: Optional[Iterable[str]] = None,
) -> str:
    """游戏名_角色名_皮肤名[_备注...].png（CatFantasy 同款）。"""
    parts = [GAME_TITLE, _safe_fs_name(cha), _safe_fs_name(skin)]
    for note in notes or []:
        cleaned = _safe_fs_name(str(note))
        if cleaned and cleaned != "未知":
            parts.append(cleaned)
    base = "_".join(parts) + ".png"
    if base not in used:
        used.add(base)
        return base
    n = 2
    while True:
        name = "_".join(parts + [str(n)]) + ".png"
        if name not in used:
            used.add(name)
            return name
        n += 1


def _unit_row_score(row: dict) -> int:
    sid = row.get("m_UnitStrID") or ""
    score = 0
    if "TUTORIAL" not in sid:
        score += 50
    if "_SKIN_" not in sid:
        score += 5
    if sid.startswith("NKM_UNIT_S_"):
        score += 10
    return score


def build_illust_name_index(
    master: Path, lang: str
) -> Dict[str, Tuple[str, str, List[str]]]:
    """primary_key → (角色, 皮肤, notes)。"""
    strings = load_string_map(master, lang)

    def tr(key: str, fallback: str = "") -> str:
        if not key:
            return fallback
        return strings.get(key, fallback or key)

    unit_rows: list = []
    for p in sorted(master.glob("CLIENT_UNIT_TEMPLET*.json")):
        _walk_unit_rows(load_json_loose(p), unit_rows)

    unit_by_id: Dict[int, dict] = {}
    for row in unit_rows:
        uid = row.get("m_UnitID")
        if uid is None:
            continue
        prev = unit_by_id.get(uid)
        if prev is None or _unit_row_score(row) > _unit_row_score(prev):
            unit_by_id[int(uid)] = row

    best: Dict[str, Tuple[int, str, str, List[str]]] = {}

    def consider(pk: str, cha: str, skin: str, notes: List[str], score: int):
        if not pk:
            return
        cur = best.get(pk)
        if cur is None or score > cur[0]:
            best[pk] = (score, cha, skin, notes)

    for row in unit_rows:
        cha = tr(row.get("m_UnitNameString") or "", "未知")
        skin = tr(row.get("m_UnitTitleString") or "", "默认") or "默认"
        score = _unit_row_score(row)
        consider(row.get("m_IllustName") or "", cha, skin, [], score)
        consider(row.get("m_IllustNameUI") or "", cha, skin, ["UI"], score)

    skin_path = master / "CLIENT_SKIN_TEMPLET.json"
    if skin_path.is_file():
        skin_data = load_json_loose(skin_path)
        for row in skin_data.get("Data") or []:
            uid = row.get("m_UnitID")
            base = unit_by_id.get(int(uid)) if uid is not None else None
            cha = tr((base or {}).get("m_UnitNameString") or "", "未知")
            skin = tr(row.get("SkinName") or "", "皮肤") or "皮肤"
            consider(row.get("m_IllustName") or "", cha, skin, [], 80)
            consider(row.get("m_IllustNameUI") or "", cha, skin, ["UI"], 80)

    return {pk: (cha, skin, notes) for pk, (_, cha, skin, notes) in best.items()}


def _illust_fallback_name(pk: str) -> Tuple[str, str, List[str]]:
    notes: List[str] = []
    stem = pk[:-4] if pk.lower().endswith(".png") else pk
    if stem.upper().endswith("_ILLUST_UI"):
        notes.append("UI")
        stem = stem[: -len("_ILLUST_UI")]
    elif stem.upper().endswith("_ILLUST"):
        stem = stem[: -len("_ILLUST")]
    code = re.sub(r"^NKM_UNIT_", "", stem, flags=re.I)
    return code or "未知", "默认", notes


def select_illust_assets(assets: list, mode: str) -> Dict[str, dict]:
    """mode: all | full | ui"""
    selected: Dict[str, dict] = {}
    for a in assets:
        pk = a.get("primary_key") or ""
        if not isinstance(pk, str):
            continue
        ok = False
        if mode in ("all", "full") and _RE_ILLUST_FULL.match(pk):
            ok = True
        if mode in ("all", "ui") and _RE_ILLUST_UI.match(pk):
            ok = True
        if ok and pk not in selected:
            selected[pk] = a
    return selected


def _match_texture_target(name: str, want_lower: Dict[str, str]) -> Optional[str]:
    if not name:
        return None
    low = name.lower()
    for cand in (f"{low}.png", low):
        if cand in want_lower:
            return want_lower[cand]
    for pk_low, orig in want_lower.items():
        stem = pk_low[:-4] if pk_low.endswith(".png") else pk_low
        if low == stem or low == pk_low:
            return orig
    return None


def export_texture_from_bundle(
    bundle_path: Path,
    want_basenames: set[str],
    name_map: Dict[str, str],
    out_dir: Path,
    force: bool,
    provider_id: str = "",
) -> Tuple[int, int]:
    """优先提取 Sprite（正确裁剪 Atlas），未命中回退 Texture2D。返回 (写, 跳过)。"""
    written = skipped = 0
    st = decrypt_bundle_file_in_place(
        bundle_path, stem=bundle_path.stem, provider_id=provider_id
    )
    if st == "failed":
        raise RuntimeError("UnityFS 解密失败")

    env = UnityPy.load(bundle_path.read_bytes())
    want_lower = {k.lower(): k for k in want_basenames}
    sprites = []
    textures = []
    for obj in env.objects:
        if obj.type.name == "Sprite":
            sprites.append(obj)
        elif obj.type.name == "Texture2D":
            textures.append(obj)

    handled: set[str] = set()
    for group in (sprites, textures):
        if len(handled) >= len(want_basenames):
            break
        for obj in group:
            if len(handled) >= len(want_basenames):
                break
            tex = obj.read()
            name = getattr(tex, "m_Name", "") or ""
            hit = _match_texture_target(name, want_lower)
            if hit is None or hit in handled:
                continue
            out_name = name_map.get(hit) or hit
            dest = out_dir / out_name
            if dest.exists() and not force:
                handled.add(hit)
                skipped += 1
                continue
            try:
                img = tex.image
            except Exception:
                continue
            if img is None:
                continue
            _save_image_atomic(dest, img)
            handled.add(hit)
            written += 1
    return written, skipped


def cmd_painting(args) -> int:
    """下载立绘 Bundle（IllustBundle/）并按 MasterData 还原中文名导出到 Painting/。"""
    _selfcheck()
    master = Path(args.master)
    assets_dir = Path(args.assets_dir) if getattr(args, "assets_dir", "") else ASSETS_DIR
    out_bundles = Path(args.bundles_dir)

    if _find_string_table_path(master, args.lang) is None:
        console.print("[yellow]缺 MasterData/STRING_COMMON 文本表，先同步 table…[/yellow]")
        rc = cmd_table(
            argparse.Namespace(
                out=str(master),
                bundles_dir=str(master.parent / "TableBundle"),
                assets_dir=str(assets_dir),
                map_out="",
                local_only=False,
                jobs=args.jobs,
                retries=args.retries,
                platform=args.platform,
                server=args.server,
                start_param=args.start_param,
                force=False,
            )
        )
        if rc and _find_string_table_path(master, args.lang) is None:
            return rc

    vinfo = fetch_version_info(args.platform, args.server, args.start_param)
    snap = fetch_catalog_snapshot(
        args.platform,
        args.server,
        args.start_param,
        version_info=vinfo,
        cache_dirs=(assets_dir, out_bundles),
        force=False,
    )
    assets = snap.assets
    selected = select_illust_assets(assets, args.mode)
    console.print(
        f"[cyan]立绘资产[/cyan] platform={vinfo.platform} bundle={vinfo.bundle_version} "
        f"mode={args.mode} 唯一 {len(selected)} 个"
    )
    if not selected:
        console.print("[red]Catalog 中未找到立绘[/red]")
        return 1
    if args.limit > 0:
        selected = dict(list(selected.items())[: args.limit])
        console.print(f"[yellow]--limit {args.limit}[/yellow]")

    name_index = build_illust_name_index(master, args.lang)
    used: set[str] = set()
    pk_to_outfile: Dict[str, str] = {}
    named = 0
    for pk in selected:
        if pk in name_index:
            cha, skin, notes = name_index[pk]
            named += 1
        else:
            cha, skin, notes = _illust_fallback_name(pk)
            if pk.upper().endswith("_ILLUST_UI.PNG") and "UI" not in notes:
                notes = list(notes) + ["UI"]
        pk_to_outfile[pk] = painting_filename(cha, skin, used, notes)
    console.print(f"[cyan]命名命中表[/cyan] {named}/{len(selected)}")

    bundles_to_pks: Dict[str, List[str]] = {}
    for pk, a in selected.items():
        dep = a.get("dependency_key") or ""
        if isinstance(dep, str) and dep.endswith(".bundle"):
            bundles_to_pks.setdefault(dep, []).append(pk)
        else:
            console.print(f"[yellow]无 dependency_key[/yellow] {pk}")

    remote_index = index_remote_bundles(assets)
    target_bundles = {
        bname: remote_index[bname]
        for bname in sorted(bundles_to_pks)
        if bname in remote_index
    }
    illust_manifest_path = out_bundles / "illust_manifest.json"
    illust_manifest = load_manifest(illust_manifest_path)

    full_illust_sync = args.limit <= 0 and args.mode == "all"
    rc, _ = _sync_bundle_set(
        label="立绘 Bundle",
        vinfo=vinfo,
        target_bundles=target_bundles,
        bundle_hashes=snap.bundle_hashes,
        out_dir=out_bundles,
        manifest_path=illust_manifest_path,
        manifest=illust_manifest,
        jobs=args.jobs,
        retries=args.retries,
        force=False,
        decrypt=True,
        prune_stale=full_illust_sync,
        mark_complete=full_illust_sync,
        reuse_assets_dir=assets_dir,
    )
    if rc:
        return rc

    painting_out = Path(args.out)
    painting_out.mkdir(parents=True, exist_ok=True)
    written = skipped = fail = 0
    with _count_progress() as progress:
        tid = progress.add_task("[cyan]导出立绘", total=len(bundles_to_pks))

        def work(bname: str) -> Tuple[int, int, Optional[str]]:
            path = out_bundles / bname
            if not path.is_file():
                return 0, 0, f"缺失 {bname}"
            pks = set(bundles_to_pks[bname])
            local_map = {pk: pk_to_outfile[pk] for pk in pks if pk in pk_to_outfile}
            pid = str((target_bundles.get(bname) or {}).get("provider_id") or "")
            try:
                w, s = export_texture_from_bundle(
                    path,
                    pks,
                    local_map,
                    painting_out,
                    args.force,
                    provider_id=pid,
                )
                return w, s, None
            except Exception as e:
                return 0, 0, f"{bname}: {e}"

        with ThreadPoolExecutor(max_workers=_export_workers(args.jobs)) as ex:
            futs = [ex.submit(work, b) for b in bundles_to_pks]
            for fut in as_completed(futs):
                w, s, err = fut.result()
                written += w
                skipped += s
                if err:
                    fail += 1
                    console.print(f"[red]{err}[/red]")
                progress.advance(tid)

    console.print(
        f"[bold green]Painting 完成[/bold green] 写出 {written} 跳过 {skipped} 失败bundle {fail} "
        f"→ {painting_out}（目标资产 {len(selected)}）"
    )
    return 0 if fail == 0 else 2


# ── CLI（仅保留 assets / table / painting）──────────────────────────────────
def _add_net_args(p: argparse.ArgumentParser) -> None:
    p.add_argument(
        "--jobs",
        type=int,
        default=DEFAULT_DOWNLOAD_JOBS,
        help=f"并行下载线程数（默认 {DEFAULT_DOWNLOAD_JOBS}）",
    )
    p.add_argument("--retries", type=int, default=4, help="单文件重试次数")
    p.add_argument(
        "--platform",
        default=DEFAULT_PLATFORM,
        choices=("pc", "aos", "ios"),
        help="资产平台（默认 pc=StandaloneWindows64）",
    )
    p.add_argument("--server", default="Live")
    p.add_argument("--start-param", default=START_PARAM_URL)


def main() -> int:
    parser = argparse.ArgumentParser(
        description="StarSavior PC 端资产 / 数据表 / 立绘工具"
    )
    sub = parser.add_subparsers(dest="command")

    p_as = sub.add_parser("assets", help="增量下载并原地解密全量 PC 资产 Bundle 到 Assets/")
    p_as.add_argument("--out", default=str(ASSETS_DIR), help="资产输出目录（默认 Assets/）")
    p_as.add_argument("--no-decrypt", action="store_true", help="保留原始加密 Bundle，不原地解密")
    p_as.add_argument("--filter", default="", help="仅同步匹配该正则的 Bundle 或资产键")
    p_as.add_argument("--limit", type=int, default=0, help="仅同步前 N 个 Bundle（调试）")
    p_as.add_argument("--force", action="store_true", help="忽略本地哈希缓存强制重新同步")
    _add_net_args(p_as)

    p_tb = sub.add_parser("table", help="增量下载数据表 Bundle 并导出到 MasterData/")
    p_tb.add_argument("--out", default=str(MASTER_DIR), help="数据表输出目录（默认 MasterData/）")
    p_tb.add_argument(
        "--bundles-dir",
        default=str(TABLE_BUNDLE_DIR),
        help="数据表 Bundle 缓存目录（默认 TableBundle/）",
    )
    p_tb.add_argument(
        "--assets-dir",
        default=str(ASSETS_DIR),
        help="已有 Assets 目录（命中同版本完好包时直接复用）",
    )
    p_tb.add_argument("--map-out", default="", help="table_bundle_map.json 输出路径")
    p_tb.add_argument("--local-only", action="store_true", help="跳过联网更新，仅解包本地 TableBundle")
    p_tb.add_argument("--force", action="store_true", help="忽略本地哈希缓存强制重新下载并解包")
    _add_net_args(p_tb)

    p_pt = sub.add_parser("painting", help="下载立绘 Bundle 并导出中文命名立绘到 Painting/")
    p_pt.add_argument("--out", default=str(PAINTING_DIR), help="立绘输出目录（默认 Painting/）")
    p_pt.add_argument(
        "--bundles-dir",
        default=str(ILLUST_BUNDLE_DIR),
        help="立绘 Bundle 缓存目录（默认 IllustBundle/）",
    )
    p_pt.add_argument(
        "--assets-dir",
        default=str(ASSETS_DIR),
        help="已有 Assets 目录（命中同版本完好包时直接复用）",
    )
    p_pt.add_argument("--master", default=str(MASTER_DIR), help="MasterData 目录")
    p_pt.add_argument(
        "--mode",
        choices=("all", "full", "ui"),
        default="all",
        help="all=ILLUST+UI；full=仅 *_ILLUST.png；ui=仅 *_ILLUST_UI.png",
    )
    p_pt.add_argument("--lang", default="chn", help="STRING 语言: chn/twn/jpn/eng/kor")
    p_pt.add_argument("--force", action="store_true", help="覆盖已存在立绘 PNG")
    p_pt.add_argument("--limit", type=int, default=0, help="只处理前 N 个立绘（调试）")
    _add_net_args(p_pt)

    args = parser.parse_args()
    if not args.command:
        parser.print_help()
        return 0
    return {
        "assets": cmd_assets,
        "table": cmd_table,
        "painting": cmd_painting,
    }[args.command](args)


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except KeyboardInterrupt:
        console.print("\n[yellow]已中断[/yellow]")
        raise SystemExit(130)
