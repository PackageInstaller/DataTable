"""《少女前线2：追放》MasterData 导出模块（数据表转 JSON、Lua 解密反编译、Codes/BT/Catalog）。"""

from __future__ import annotations

import json
import shutil
import struct
import subprocess
import tempfile
import zipfile
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any

from rich.console import Console
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeElapsedColumn,
    TimeRemainingColumn,
)

import GirlsFrontline2ExiliumApi as Api
import GirlsFrontline2ExiliumConfig as C
import GirlsFrontline2ExiliumCrypto as Crypto


# ---------------------------------------------------------------------------
# 通用 Protobuf Wire Decoder（适配 bk_stc_pb.zip 静态数据表）
# ---------------------------------------------------------------------------


def _read_varint(buf: bytes, pos: int) -> tuple[int, int]:
    res = 0
    shift = 0
    n = len(buf)
    while pos < n:
        b = buf[pos]
        pos += 1
        res |= (b & 0x7F) << shift
        if not (b & 0x80):
            return res, pos
        shift += 7
        if shift > 70:
            raise ValueError("varint overflow")
    raise ValueError("truncated varint")


def _try_clean_utf8(raw: bytes) -> str | None:
    if not raw:
        return ""
    try:
        s = raw.decode("utf-8")
    except UnicodeDecodeError:
        return None
    for ch in s:
        o = ord(ch)
        if (o < 32 and ch not in ("\t", "\n", "\r")) or o == 0xFFFD:
            return None
    return s


def _try_packed_varints(raw: bytes) -> list[int] | None:
    """尝试将字节序列解析为 Protobuf packed repeated varints（至少 2 个整数）。"""
    if len(raw) < 2:
        return None
    pos = 0
    n = len(raw)
    out: list[int] = []
    try:
        while pos < n:
            val, pos = _read_varint(raw, pos)
            out.append(val)
    except ValueError:
        return None
    if len(out) >= 2 and pos == n:
        return out
    return None


def _decode_proto_message(buf: bytes, depth: int = 0) -> dict[str, Any] | None:
    pos = 0
    n = len(buf)
    fields: dict[str, Any] = {}
    while pos < n:
        try:
            tag, pos = _read_varint(buf, pos)
        except ValueError:
            return None
        fnum = tag >> 3
        wtype = tag & 7
        if fnum == 0 or fnum > 100000:
            return None

        if wtype == 0:
            try:
                val: Any
                val, pos = _read_varint(buf, pos)
            except ValueError:
                return None
        elif wtype == 1:
            if pos + 8 > n:
                return None
            val = struct.unpack_from("<q", buf, pos)[0]
            pos += 8
        elif wtype == 2:
            try:
                ln, pos = _read_varint(buf, pos)
            except ValueError:
                return None
            if pos + ln > n:
                return None
            raw = buf[pos : pos + ln]
            pos += ln

            s = _try_clean_utf8(raw)
            nested: dict[str, Any] | None = None
            if depth < 4 and ln >= 2:
                if s is None:
                    nested = _decode_proto_message(raw, depth + 1)
                elif len(raw) >= 4 and raw[0] in (0x08, 0x0A, 0x10, 0x12) and any(ord(c) < 0x20 for c in s):
                    nested = _decode_proto_message(raw, depth + 1)

            if nested is not None:
                val = nested
            elif s is not None:
                val = s
            else:
                packed = _try_packed_varints(raw)
                val = packed if packed is not None else raw.hex()
        elif wtype == 5:
            if pos + 4 > n:
                return None
            val = struct.unpack_from("<f", buf, pos)[0]
            pos += 4
        else:
            return None

        key = str(fnum)
        if key in fields:
            cur = fields[key]
            if not isinstance(cur, list):
                fields[key] = [cur, val]
            else:
                cur.append(val)
        else:
            fields[key] = val

    return fields


def decode_stc_table_bytes(raw: bytes, table_name: str) -> list[dict[str, Any]]:
    """
    解析 GF2 静态表 .bytes 文件：
    [uint32 header_len][TableHeader proto][repeated RowMessage data (field 1)]
    """
    if len(raw) < 4:
        return []
    hdr_len = struct.unpack_from("<I", raw, 0)[0]
    body_start = 4 + hdr_len
    if body_start > len(raw):
        raise ValueError(f"TableHeader 长度越界: {hdr_len} > {len(raw)}")

    body = raw[body_start:]
    pos = 0
    n = len(body)
    is_lang = table_name.startswith("LangPackageTable")
    rows: list[dict[str, Any]] = []

    while pos < n:
        tag, pos = _read_varint(body, pos)
        wtype = tag & 7
        if wtype != 2:
            raise ValueError(f"顶层出现非 length-delimited 字段: tag=0x{tag:x}")
        ln, pos = _read_varint(body, pos)
        if pos + ln > n:
            raise ValueError("行数据截断")
        row_raw = body[pos : pos + ln]
        pos += ln

        row = _decode_proto_message(row_raw, depth=0)
        if row is None:
            row = {"raw": row_raw.hex()}
        elif is_lang and "1" in row:
            # 语言表结构固定为 (id, content)
            row = {"id": row.get("1"), "content": row.get("2", "")}
        rows.append(row)

    return rows


def _make_progress(console: Console) -> Progress:
    return Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeElapsedColumn(),
        TimeRemainingColumn(),
        console=console,
    )


def export_tables(
    info: Api.ClientResInfo,
    out_dir: Path = C.TABLES_DIR,
    cache_dir: Path = C.CACHE_DIR,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    console: Console | None = None,
) -> dict[str, int]:
    """下载 bk_stc_pb.zip 并将全部 .bytes 数据表转换为 indent=2 JSON。"""
    con = console or Console()
    zip_path = cache_dir / f"bk_stc_pb_{info.stc_version}.zip"
    con.print(f"[cyan]正在准备静态数据表 (StcVersion={info.stc_version})...[/cyan]")
    Api.download_file(info.stc_zip_urls(), zip_path, force=force)

    out_dir.mkdir(parents=True, exist_ok=True)
    stats = {"ok": 0, "skip": 0, "fail": 0, "txt": 0}

    with zipfile.ZipFile(zip_path, "r") as zf:
        entries = [n for n in zf.namelist() if not n.endswith("/")]
        txt_entries = [n for n in entries if n.endswith(".txt")]
        bytes_entries = [n for n in entries if n.endswith(".bytes")]
        if limit > 0:
            bytes_entries = bytes_entries[:limit]

        # 保存 version.txt / bv_version.txt
        for tn in txt_entries:
            (out_dir / Path(tn).name).write_bytes(zf.read(tn))
            stats["txt"] += 1

        # 预读待处理的表（避免多线程共享 ZipFile 对象）
        work_items: list[tuple[str, bytes, Path]] = []
        for name in bytes_entries:
            stem = Path(name).stem
            target = out_dir / f"{stem}.json"
            if not force and target.is_file():
                stats["skip"] += 1
                continue
            work_items.append((stem, zf.read(name), target))

    def _convert_one(item: tuple[str, bytes, Path]) -> tuple[bool, str]:
        stem, raw, target = item
        try:
            rows = decode_stc_table_bytes(raw, stem)
            target.write_text(json.dumps(rows, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            return True, stem
        except Exception as exc:  # noqa: BLE001
            return False, f"{stem}: {exc}"

    if work_items:
        with _make_progress(con) as progress:
            task = progress.add_task("转换数据表 JSON", total=len(work_items))
            with ThreadPoolExecutor(max_workers=max(1, jobs)) as ex:
                futs = [ex.submit(_convert_one, it) for it in work_items]
                for fut in as_completed(futs):
                    ok, msg = fut.result()
                    if ok:
                        stats["ok"] += 1
                    else:
                        stats["fail"] += 1
                        con.print(f"[red]表转换失败:[/red] {msg}")
                    progress.advance(task)

    return stats


def export_lua_scripts(
    info: Api.ClientResInfo,
    out_dir: Path = C.LUA_DIR,
    cache_dir: Path = C.CACHE_DIR,
    force: bool = False,
    limit: int = 0,
    jobs: int = C.DEFAULT_JOBS,
    console: Console | None = None,
) -> dict[str, int]:
    """下载 LuaScripts zip，解密 (^ 0xFF) 还原标准 Lua 5.3 字节码并使用 unluac 反编译。"""
    con = console or Console()
    unluac_bin = shutil.which("unluac")
    if not unluac_bin:
        raise RuntimeError("未在 PATH 环境变量中找到 unluac 命令")

    zip_path = cache_dir / info.platform_key / f"LuaScripts_{info.client_res_ver}.zip"
    con.print(f"[cyan]正在准备 LuaScripts (ClientRes={info.client_res_ver})...[/cyan]")
    Api.download_file(info.lua_zip_urls(), zip_path, force=force)

    out_dir.mkdir(parents=True, exist_ok=True)
    stats = {"ok": 0, "skip": 0, "fail": 0}

    work_items: list[tuple[str, bytes, Path]] = []
    xor_table = bytes(range(255, -1, -1))
    with zipfile.ZipFile(zip_path, "r") as zf:
        names = [n for n in zf.namelist() if not n.endswith("/")]
        if limit > 0:
            names = names[:limit]
        for name in names:
            raw = zf.read(name)
            luac_bytes, decrypted = Crypto.decrypt_lua_bytecode(raw)
            # 识别 Lua 模块名 <-> MD5 映射清单（如 E8E560D16FD9BA015948C92C1E5C159C.bytes，同样是 ^ 0xFF 加密纯文本）
            if not decrypted and luac_bytes[:4] != Crypto.LUA_MAGIC:
                inv = raw.translate(xor_table)
                if b"," in inv[:128] and b"|" in inv[:256]:
                    try:
                        text = inv.decode("utf-8")
                        mapping: dict[str, str] = {}
                        for item in text.split("|"):
                            if "," in item:
                                mod_name, md5_hash = item.split(",", 1)
                                mapping[mod_name.strip()] = md5_hash.strip()
                        if mapping:
                            C.CONFIG_DIR.mkdir(parents=True, exist_ok=True)
                            map_path = C.CONFIG_DIR / "LuaFileMap.json"
                            map_path.write_text(
                                json.dumps(mapping, ensure_ascii=False, indent=2) + "\n",
                                encoding="utf-8",
                            )
                            con.print(f"[green]✓ 已导出 Lua 映射清单:[/green] {map_path} ({len(mapping)} 条)")
                            continue
                    except UnicodeDecodeError:
                        pass
            rel_path = Crypto.extract_lua_source_path(luac_bytes, name)
            target = out_dir / rel_path
            if not force and target.is_file():
                stats["skip"] += 1
                continue
            work_items.append((rel_path, luac_bytes, target))

    def _decompile_one(item: tuple[str, bytes, Path]) -> tuple[bool, str]:
        rel_path, luac_bytes, target = item
        target.parent.mkdir(parents=True, exist_ok=True)
        # 若本身已经是明文 Lua 源码（非字节码）
        if luac_bytes[:4] != Crypto.LUA_MAGIC:
            target.write_bytes(luac_bytes)
            return True, rel_path

        with tempfile.NamedTemporaryFile(suffix=".luac", delete=False) as tf:
            tf.write(luac_bytes)
            tmp_luac = Path(tf.name)
        try:
            res = subprocess.run([unluac_bin, str(tmp_luac)], capture_output=True, text=True, timeout=60)
            if res.returncode == 0:
                target.write_text(res.stdout, encoding="utf-8")
                stale_luac = target.with_suffix(".luac")
                if stale_luac.is_file():
                    stale_luac.unlink()
                return True, rel_path
            # 反编译失败时保留标准 .luac 以便排查
            target.with_suffix(".luac").write_bytes(luac_bytes)
            return False, f"{rel_path}: unluac rc={res.returncode} {res.stderr.strip()[:120]}"
        except Exception as exc:  # noqa: BLE001
            return False, f"{rel_path}: {exc}"
        finally:
            try:
                tmp_luac.unlink()
            except OSError:
                pass

    if work_items:
        with _make_progress(con) as progress:
            task = progress.add_task("解密并反编译 Lua", total=len(work_items))
            with ThreadPoolExecutor(max_workers=max(1, jobs)) as ex:
                futs = [ex.submit(_decompile_one, it) for it in work_items]
                for fut in as_completed(futs):
                    ok, msg = fut.result()
                    if ok:
                        stats["ok"] += 1
                    else:
                        stats["fail"] += 1
                        con.print(f"[yellow]Lua 反编译失败:[/yellow] {msg}")
                    progress.advance(task)

    return stats


def export_codes_and_bt(
    info: Api.ClientResInfo,
    codes_dir: Path = C.CODES_DIR,
    bt_dir: Path = C.BT_DIR,
    cache_dir: Path = C.CACHE_DIR,
    force: bool = False,
    console: Console | None = None,
) -> dict[str, int]:
    """下载并提取 Codes.zip（热更程序集）与 BT.zip（行为树配置）。"""
    con = console or Console()
    stats = {"codes": 0, "bt": 0}

    # 1. Codes.zip
    codes_zip = cache_dir / info.platform_key / f"Codes_{info.client_res_ver}.zip"
    con.print(f"[cyan]正在准备热更程序集 Codes.zip ({info.platform_label})...[/cyan]")
    Api.download_file(info.codes_zip_urls(), codes_zip, force=force)
    codes_dir.mkdir(parents=True, exist_ok=True)
    with zipfile.ZipFile(codes_zip, "r") as zf:
        for name in zf.namelist():
            if name.endswith("/"):
                continue
            fname = Path(name).name
            if fname.endswith(".dll.bytes"):
                fname = fname[:-6]
            target = codes_dir / fname
            if force or not target.is_file():
                raw_dll = zf.read(name)
                if fname.lower().endswith(".dll"):
                    raw_dll, _ = Crypto.decrypt_hybridclr_dll(raw_dll)
                target.write_bytes(raw_dll)
            stats["codes"] += 1

    # 2. BT.zip
    bt_urls = info.bt_zip_urls()
    if bt_urls:
        bin_num = info.binary_version.split(".")[-1]
        bt_zip = cache_dir / f"BT_{bin_num}.zip"
        con.print(f"[cyan]正在准备行为树配置 BT.zip (BinaryVersion={info.binary_version})...[/cyan]")
        Api.download_file(bt_urls, bt_zip, force=force)
        bt_dir.mkdir(parents=True, exist_ok=True)
        with zipfile.ZipFile(bt_zip, "r") as zf:
            for name in zf.namelist():
                if name.endswith("/"):
                    continue
                rel = name[3:] if name.startswith("BT/") else name
                target = bt_dir / rel
                if force or not target.is_file():
                    target.parent.mkdir(parents=True, exist_ok=True)
                    target.write_bytes(zf.read(name))
                stats["bt"] += 1

    return stats


def export_catalog_json(
    info: Api.ClientResInfo,
    entries: list[Api.VersionEntry],
    assets_dir: Path = C.ASSETS_DIR,
    config_dir: Path = C.CONFIG_DIR,
    force: bool = False,
    console: Console | None = None,
) -> Path | None:
    """下载 Addressables catalog_main_*.bin 并使用 UnityCatalogReader 导出 JSON 映射。"""
    con = console or Console()
    cat_entry = next((e for e in entries if e.is_catalog), None)
    if cat_entry is None:
        con.print("[yellow]清单中未找到 catalog_main_*.bin[/yellow]")
        return None

    cat_bin_path = assets_dir / "Catalog" / Path(cat_entry.rel_path).name
    con.print(f"[cyan]正在下载 Addressables Catalog: {cat_entry.rel_path}...[/cyan]")
    Api.download_file(
        cat_entry.build_urls(info),
        cat_bin_path,
        expected_size=cat_entry.size,
        expected_md5=cat_entry.md5,
        force=force,
    )

    out_json = config_dir / f"{cat_bin_path.stem}.json"
    if not force and out_json.is_file() and out_json.stat().st_size > 0:
        return out_json

    try:
        from UnityCatalogReader import UnityCatalogReader
    except ImportError as exc:
        con.print(f"[yellow]无法导入 UnityCatalogReader.py，跳过 Catalog JSON 导出: {exc}[/yellow]")
        return None

    con.print(f"[cyan]正在使用 UnityCatalogReader 解析 {cat_bin_path.name}...[/cyan]")
    reader = UnityCatalogReader(str(cat_bin_path))
    config_dir.mkdir(parents=True, exist_ok=True)
    reader.export_to_json(str(out_json))
    con.print(f"[green]✓ Catalog JSON 已导出:[/green] {out_json}")
    return out_json
