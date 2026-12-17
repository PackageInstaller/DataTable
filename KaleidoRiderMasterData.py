#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《追逐卡蕾多》（KaleidoRIDER）数据表解析与多格式转换模块（LuaConfigs(.lua) / UE4 DataTable / Locres / Protobuf / CSV(.csv) / Wwise -> MasterData/）。"""

from __future__ import annotations

import configparser
import hashlib
import io
import json
import os
import shutil
import struct
import subprocess
import tempfile
import time
import xml.etree.ElementTree as ET
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from typing import Any, Callable, Dict, List, Optional, Tuple

import requests
from google.protobuf.descriptor_pb2 import DescriptorProto, EnumDescriptorProto, FieldDescriptorProto, FileDescriptorSet
from rich.progress import BarColumn, Progress, SpinnerColumn, TextColumn, TimeRemainingColumn

from KaleidoRiderCommon import (
    ASSETS_DIR,
    DEFAULT_ENV,
    DEFAULT_JOBS,
    DEFAULT_LANG,
    DEFAULT_OBB_APK,
    DEFAULT_PC_REGION,
    DEFAULT_PLATFORM,
    MASTER_CHUNK_IDS,
    MASTER_DIR,
    MASTER_STATE_PATH,
    console,
    load_json_safe,
    normalize_pak_relpath,
    update_version_state,
    write_bytes_atomic,
    write_json_atomic,
)
from KaleidoRiderNet import fetch_remote_state, fetch_repo_files, query_repo_version
from KaleidoRiderPak import (
    NifsRemoteArchive,
    PakArchive,
    RepoRemoteFileStream,
    open_local_pc_paks,
    open_obb_paks,
    read_ue_fstring,
)


# ==============================================================================
# 1. UE4 .locres Localization Parser
# ==============================================================================

LOCRES_MAGIC = bytes.fromhex("0e147475674a03fc4a15909dc3377f1b")


def parse_locres(data: bytes) -> Dict[str, Any]:
    if len(data) < 25 or data[:16] != LOCRES_MAGIC:
        raise ValueError("无效 .locres Magic")
    ver = data[16]
    str_off, = struct.unpack_from("<Q", data, 17)
    pos = 25

    spos = str_off
    str_cnt, = struct.unpack_from("<I", data, spos)
    spos += 4
    strings: List[str] = []
    for _ in range(str_cnt):
        s, spos = read_ue_fstring(data, spos)
        if ver >= 2:
            spos += 4  # RefCount
        strings.append(s)

    if ver >= 2:
        pos += 4  # EntriesCount
    ns_cnt, = struct.unpack_from("<I", data, pos)
    pos += 4

    namespaces: Dict[str, Dict[str, str]] = {}
    for _ in range(ns_cnt):
        if ver >= 2:
            pos += 4  # ns hash
        ns, pos = read_ue_fstring(data, pos)
        key_cnt, = struct.unpack_from("<I", data, pos)
        pos += 4
        ns_map: Dict[str, str] = {}
        for _ in range(key_cnt):
            if ver >= 2:
                pos += 4  # key hash
            k, pos = read_ue_fstring(data, pos)
            _src_hash, s_idx = struct.unpack_from("<Ii", data, pos)
            pos += 8
            ns_map[k] = strings[s_idx] if 0 <= s_idx < len(strings) else ""
        namespaces[ns] = ns_map
    return {"version": ver, "string_count": len(strings), "namespaces": namespaces}


# ==============================================================================
# 2. UE4.26 UAsset + UExp Reader (DataTable / StringTable / CurveFloat / DataAsset)
# ==============================================================================

UASSET_MAGIC = 0x9E2A83C1


class UAssetReader:
    """UE4.26 Standard Tagged Property 解析器（零外部 .usmap 依赖）。"""

    def __init__(
        self,
        ua: bytes,
        ue: bytes,
        loc_map: Optional[Dict[str, Dict[str, str]]] = None,
        string_tables: Optional[Dict[str, Dict[str, str]]] = None,
        keep_loc_obj: bool = False,
    ) -> None:
        self.ua = ua
        self.ue = ue
        self.loc_map = loc_map or {}
        self.string_tables = string_tables or {}
        self.keep_loc_obj = keep_loc_obj

        tag, _leg_ver = struct.unpack_from("<Ii", ua, 0)
        if tag != UASSET_MAGIC:
            raise ValueError(f"无效 .uasset Magic: {hex(tag)}")
        pos = 20
        cv_cnt, = struct.unpack_from("<i", ua, pos)
        pos += 4 + cv_cnt * 20
        self.tot_hdr_sz, = struct.unpack_from("<i", ua, pos)
        pos += 4
        _, pos = read_ue_fstring(ua, pos)  # FolderName
        self.pkg_flags, self.name_cnt, self.name_off = struct.unpack_from("<III", ua, pos)
        pos += 12
        self.gath_cnt, self.gath_off, self.exp_cnt, self.exp_off, self.imp_cnt, self.imp_off = struct.unpack_from(
            "<iiiiii", ua, pos
        )
        dep_off, = struct.unpack_from("<i", ua, pos + 24)

        self.names: List[str] = []
        np = self.name_off
        for _ in range(self.name_cnt):
            s, np = read_ue_fstring(ua, np)
            np += 4
            self.names.append(s)

        self.imports: List[Dict[str, Any]] = []
        ip = self.imp_off
        for _ in range(self.imp_cnt):
            cpkg = self._fname_at(ua, ip)
            cname = self._fname_at(ua, ip + 8)
            outer, = struct.unpack_from("<i", ua, ip + 16)
            oname = self._fname_at(ua, ip + 20)
            self.imports.append({"cls_pkg": cpkg, "cls_name": cname, "outer": outer, "obj_name": oname})
            ip += 28

        self.exports: List[Dict[str, Any]] = []
        if self.exp_cnt > 0:
            esize = (dep_off - self.exp_off) // self.exp_cnt
            for ei in range(self.exp_cnt):
                ep = self.exp_off + ei * esize
                cls_idx, _super, _tmpl, outer_idx = struct.unpack_from("<iiii", ua, ep)
                oname = self._fname_at(ua, ep + 16)
                obj_flags, ser_sz, ser_off = struct.unpack_from("<Iqq", ua, ep + 24)
                self.exports.append(
                    {
                        "cls_idx": cls_idx,
                        "cls_name": self.resolve_idx(cls_idx),
                        "outer": outer_idx,
                        "obj_name": oname,
                        "flags": obj_flags,
                        "ser_sz": ser_sz,
                        "ser_off": ser_off,
                        "ue_off": ser_off - self.tot_hdr_sz,
                    }
                )

    def _fname_at(self, buf: bytes, pos: int) -> str:
        idx, num = struct.unpack_from("<Ii", buf, pos)
        s = self.names[idx] if idx < len(self.names) else f"NAME_{idx}"
        return f"{s}_{num - 1}" if num > 0 else s

    def _read_fname(self, buf: bytes, pos: int) -> Tuple[str, int]:
        return self._fname_at(buf, pos), pos + 8

    def resolve_idx(self, idx: int) -> Optional[str]:
        if idx == 0:
            return None
        if idx < 0:
            i = -idx - 1
            if 0 <= i < len(self.imports):
                imp = self.imports[i]
                if imp["outer"] < 0:
                    return f"{self.imports[-imp['outer'] - 1]['obj_name']}.{imp['obj_name']}"
                return imp["obj_name"]
            return f"Import_{i}"
        i = idx - 1
        if 0 <= i < len(self.exports):
            return self.exports[i]["obj_name"]
        return f"Export_{i}"

    def _resolve_loc(self, ns: str, key: str, fallback: str) -> Any:
        txt = (self.loc_map.get(ns) or {}).get(key)
        resolved = txt if txt is not None else fallback
        if self.keep_loc_obj:
            return {"ns": ns, "key": key, "text": resolved}
        return resolved

    def _read_ftext(self, buf: bytes, pos: int) -> Tuple[Any, int]:
        _flags, = struct.unpack_from("<I", buf, pos)
        pos += 4
        ht = buf[pos]
        pos += 1
        if ht == 255:  # None / CultureInvariant
            has_s, = struct.unpack_from("<i", buf, pos)
            pos += 4
            if has_s:
                s, pos = read_ue_fstring(buf, pos)
                return s, pos
            return "", pos
        if ht == 0:  # Base
            ns, pos = read_ue_fstring(buf, pos)
            key, pos = read_ue_fstring(buf, pos)
            src, pos = read_ue_fstring(buf, pos)
            return self._resolve_loc(ns, key, src), pos
        if ht == 11:  # StringTableEntry
            tbl_id, pos = self._read_fname(buf, pos)
            key, pos = read_ue_fstring(buf, pos)
            st_name = tbl_id.rsplit(".", 1)[-1]
            txt = (self.string_tables.get(tbl_id) or self.string_tables.get(st_name) or {}).get(key)
            if self.keep_loc_obj:
                return {"table": tbl_id, "key": key, "text": txt or ""}, pos
            return txt if txt is not None else f"{tbl_id}:{key}", pos
        raise ValueError(f"Unsupported FText HistoryType={ht}")

    def read_prop_tag(self, buf: bytes, pos: int) -> Tuple[Optional[Tuple[str, Any, int, str]], int]:
        name, pos = self._read_fname(buf, pos)
        if name == "None":
            return None, pos
        ptype, pos = self._read_fname(buf, pos)
        size, arr_idx = struct.unpack_from("<ii", buf, pos)
        pos += 8
        meta: Dict[str, Any] = {}
        if ptype == "StructProperty":
            meta["struct_name"], pos = self._read_fname(buf, pos)
            pos += 16  # StructGuid
        elif ptype == "BoolProperty":
            meta["bool_val"] = bool(buf[pos])
            pos += 1
        elif ptype in ("ByteProperty", "EnumProperty"):
            meta["enum_name"], pos = self._read_fname(buf, pos)
        elif ptype in ("ArrayProperty", "SetProperty"):
            meta["inner_type"], pos = self._read_fname(buf, pos)
        elif ptype == "MapProperty":
            meta["key_type"], pos = self._read_fname(buf, pos)
            meta["val_type"], pos = self._read_fname(buf, pos)
        has_guid = buf[pos]
        pos += 1
        if has_guid:
            pos += 16
        val_start = pos
        try:
            val, pos = self.read_prop_val(buf, pos, ptype, size, meta)
        except Exception:
            val = f"<RAW:{ptype}:{size}B>"
        return (name, val, arr_idx, ptype), val_start + size

    def read_prop_val(self, buf: bytes, pos: int, ptype: str, size: int, meta: Dict[str, Any]) -> Tuple[Any, int]:
        if ptype == "BoolProperty":
            return meta.get("bool_val", bool(buf[pos]) if pos < len(buf) else False), pos + (0 if "bool_val" in meta else 1)
        if ptype == "IntProperty":
            return struct.unpack_from("<i", buf, pos)[0], pos + 4
        if ptype == "UInt32Property":
            return struct.unpack_from("<I", buf, pos)[0], pos + 4
        if ptype == "Int64Property":
            return struct.unpack_from("<q", buf, pos)[0], pos + 8
        if ptype == "UInt64Property":
            return struct.unpack_from("<Q", buf, pos)[0], pos + 8
        if ptype == "Int16Property":
            return struct.unpack_from("<h", buf, pos)[0], pos + 2
        if ptype == "UInt16Property":
            return struct.unpack_from("<H", buf, pos)[0], pos + 2
        if ptype == "Int8Property":
            return struct.unpack_from("<b", buf, pos)[0], pos + 1
        if ptype == "FloatProperty":
            return round(struct.unpack_from("<f", buf, pos)[0], 6), pos + 4
        if ptype == "DoubleProperty":
            return struct.unpack_from("<d", buf, pos)[0], pos + 8
        if ptype == "StrProperty":
            return read_ue_fstring(buf, pos)
        if ptype == "NameProperty":
            return self._read_fname(buf, pos)
        if ptype in ("ByteProperty", "EnumProperty"):
            if size == 1 or (size == 0 and meta.get("enum_name") == "None"):
                return buf[pos], pos + 1
            return self._read_fname(buf, pos)
        if ptype in ("ObjectProperty", "ClassProperty", "LazyObjectProperty", "InterfaceProperty", "WeakObjectProperty"):
            idx, = struct.unpack_from("<i", buf, pos)
            return self.resolve_idx(idx), pos + 4
        if ptype in ("SoftObjectProperty", "SoftClassProperty"):
            ap, pos = self._read_fname(buf, pos)
            sp, pos = read_ue_fstring(buf, pos)
            return f"{ap}:{sp}" if sp else ap, pos
        if ptype == "TextProperty":
            return self._read_ftext(buf, pos)
        if ptype == "MapProperty":
            _rem, = struct.unpack_from("<i", buf, pos)
            pos += 4
            cnt, = struct.unpack_from("<i", buf, pos)
            pos += 4
            kt, vt = meta["key_type"], meta["val_type"]
            m: Dict[str, Any] = {}
            # 识别原生固定长度 Value 结构体 (如 TMap<FName, FVector/FRotator/FLinearColor>)
            hint_sn = ""
            if vt == "StructProperty" and cnt > 0 and size > 8:
                key_fixed = {"NameProperty": 8, "IntProperty": 4, "UInt32Property": 4, "Int64Property": 8, "UInt64Property": 8}.get(kt)
                if key_fixed is not None:
                    rem_per = (size - 8) / cnt - key_fixed
                    if rem_per == 12:
                        hint_sn = "Vector"
                    elif rem_per == 16:
                        hint_sn = "Vector4"
                    elif rem_per == 8:
                        hint_sn = "Vector2D"
            for _ in range(cnt):
                k, pos = self.read_prop_val(buf, pos, kt, 4 if kt in ("ByteProperty", "EnumProperty") else 0, {"struct_name": ""})
                v, pos = self.read_prop_val(buf, pos, vt, 4 if vt in ("ByteProperty", "EnumProperty") else 0, {"struct_name": hint_sn})
                m[str(k)] = v
            return m, pos
        if ptype == "SetProperty":
            _rem, = struct.unpack_from("<i", buf, pos)
            pos += 4
            cnt, = struct.unpack_from("<i", buf, pos)
            pos += 4
            it_t = meta["inner_type"]
            items = []
            for _ in range(cnt):
                it, pos = self.read_prop_val(buf, pos, it_t, 4 if it_t in ("ByteProperty", "EnumProperty") else 0, {"struct_name": ""})
                items.append(it)
            return items, pos
        if ptype == "StructProperty":
            sn = meta.get("struct_name", "")
            if sn in ("Vector", "Rotator"):
                return [round(x, 6) for x in struct.unpack_from("<3f", buf, pos)], pos + 12
            if sn == "Vector2D":
                return [round(x, 6) for x in struct.unpack_from("<2f", buf, pos)], pos + 8
            if sn in ("Vector4", "Quat", "LinearColor"):
                return [round(x, 6) for x in struct.unpack_from("<4f", buf, pos)], pos + 16
            if sn == "Color":
                return list(struct.unpack_from("<4B", buf, pos)), pos + 4
            if sn == "Guid":
                return buf[pos : pos + 16].hex(), pos + 16
            if sn == "IntPoint":
                return list(struct.unpack_from("<2i", buf, pos)), pos + 8
            if sn == "IntVector":
                return list(struct.unpack_from("<3i", buf, pos)), pos + 12
            if sn in ("DateTime", "Timespan"):
                return struct.unpack_from("<q", buf, pos)[0], pos + 8
            if sn == "FrameNumber":
                return struct.unpack_from("<i", buf, pos)[0], pos + 4
            if sn == "RichCurveKey":
                im, _tm, _twm = struct.unpack_from("<BBB", buf, pos)
                t, v, at, _atw, lt, _ltw = struct.unpack_from("<6f", buf, pos + 3)
                return {
                    "interp": im,
                    "time": round(t, 6),
                    "value": round(v, 6),
                    "arrive_tangent": round(at, 6),
                    "leave_tangent": round(lt, 6),
                }, pos + 27
            if sn in ("SoftObjectPath", "SoftClassPath"):
                ap, pos = self._read_fname(buf, pos)
                sp, pos = read_ue_fstring(buf, pos)
                return f"{ap}:{sp}" if sp else ap, pos
            if sn == "PrimaryAssetId":
                pt, pos = self._read_fname(buf, pos)
                pn, pos = self._read_fname(buf, pos)
                return f"{pt}:{pn}", pos
            if sn == "PrimaryAssetType":
                return self._read_fname(buf, pos)
            if sn == "GameplayTag":
                return self._read_fname(buf, pos)
            if sn == "GameplayTagContainer":
                cnt, = struct.unpack_from("<i", buf, pos)
                pos += 4
                tags = []
                for _ in range(cnt):
                    t, pos = self._read_fname(buf, pos)
                    tags.append(t)
                return tags, pos
            return self.read_struct_props(buf, pos)
        if ptype == "ArrayProperty":
            cnt, = struct.unpack_from("<i", buf, pos)
            pos += 4
            inner = meta["inner_type"]
            if inner == "StructProperty":
                _tn, pos = self._read_fname(buf, pos)
                _tt, pos = self._read_fname(buf, pos)
                inn_sz, _ai = struct.unpack_from("<ii", buf, pos)
                pos += 8
                inn_sn, pos = self._read_fname(buf, pos)
                pos += 17  # 16B guid + 1B has_guid
                items = []
                for _ in range(cnt):
                    it, pos = self.read_prop_val(buf, pos, "StructProperty", inn_sz // max(cnt, 1), {"struct_name": inn_sn})
                    items.append(it)
                return items, pos
            items = []
            for _ in range(cnt):
                it, pos = self.read_prop_val(buf, pos, inner, 8 if inner in ("ByteProperty", "EnumProperty") else 0, {})
                items.append(it)
            return items, pos
        return f"<RAW:{ptype}:{size}B>", pos + size

    def read_struct_props(self, buf: bytes, pos: int) -> Tuple[Dict[str, Any], int]:
        out: Dict[str, Any] = {}
        while pos + 8 <= len(buf):
            tag, pos = self.read_prop_tag(buf, pos)
            if tag is None:
                break
            name, val, arr_idx, _ptype = tag
            clean = name
            parts = name.rsplit("_", 2)
            if len(parts) == 3 and parts[1].isdigit() and len(parts[2]) == 32:
                clean = parts[0]
            if arr_idx > 0 or (clean in out and isinstance(out[clean], list)):
                if clean not in out:
                    out[clean] = []
                if isinstance(out[clean], list):
                    out[clean].append(val)
            else:
                out[clean] = val
        return out, pos

    def parse_export(self, exp_idx: int = 0) -> Optional[Dict[str, Any]]:
        if exp_idx >= len(self.exports):
            return None
        exp = self.exports[exp_idx]
        cls = exp["cls_name"] or ""
        pos = exp["ue_off"]

        if cls in ("/Script/Engine.DataTable", "/Script/Engine.CompositeDataTable"):
            hdr, pos = self.read_struct_props(self.ue, pos)
            pos += 4
            num_rows, = struct.unpack_from("<i", self.ue, pos)
            pos += 4
            rows: Dict[str, Any] = {}
            for _ in range(num_rows):
                rname, pos = self._read_fname(self.ue, pos)
                row, pos = self.read_struct_props(self.ue, pos)
                rows[rname] = row
            out: Dict[str, Any] = {
                "class": cls,
                "row_struct": hdr.get("RowStruct"),
                "count": len(rows),
                "rows": rows,
            }
            if "ParentTables" in hdr:
                out["parent_tables"] = hdr["ParentTables"]
            return out

        if cls == "/Script/Engine.StringTable":
            _hdr, pos = self.read_struct_props(self.ue, pos)
            pos += 4
            ns, pos = read_ue_fstring(self.ue, pos)
            cnt, = struct.unpack_from("<i", self.ue, pos)
            pos += 4
            entries: Dict[str, str] = {}
            for _ in range(cnt):
                k, pos = read_ue_fstring(self.ue, pos)
                v, pos = read_ue_fstring(self.ue, pos)
                entries[k] = v
            return {"class": cls, "namespace": ns, "count": len(entries), "entries": entries}

        if cls == "/Script/Engine.CurveFloat" or cls.startswith("/Script/SMG."):
            props, _ = self.read_struct_props(self.ue, pos)
            return {"class": cls, **props}

        if cls == "/Script/Engine.UserDefinedEnum":
            _props, p2 = self.read_struct_props(self.ue, pos)
            # UEnum names TArray<TPair<FName, int64>>
            try:
                p2 += 4
                cnt, = struct.unpack_from("<i", self.ue, p2)
                p2 += 4
                items: Dict[str, int] = {}
                for _ in range(cnt):
                    en, p2 = self._read_fname(self.ue, p2)
                    ev, = struct.unpack_from("<q", self.ue, p2)
                    p2 += 8
                    items[en] = ev
                return {"class": cls, "names": items}
            except Exception:
                return {"class": cls}

        return None


# ==============================================================================
# 3. Lua 5.4 反编译恢复（Global/Configs/*.lua & AudioEventsDuration.lua -> .lua）
# ==============================================================================


def _find_unluac_cmd() -> List[str]:
    env_bin = os.environ.get("UNLUAC_BIN", "").strip()
    cands = [env_bin] if env_bin else []
    cands.extend(["/usr/bin/unluac", shutil.which("unluac") or ""])
    unluac_bin = next((c for c in cands if c and Path(c).is_file()), "")
    if not unluac_bin:
        raise FileNotFoundError("未找到支持 Lua 5.4 的 unluac（请安装 /usr/bin/unluac 或设置 UNLUAC_BIN）")

    # 优先拆出 jar 并加 -XX:-UsePerfData，彻底禁用 /tmp/hsperfdata_* 锁文件避免多进程并发告警
    java_bin = shutil.which("java")
    if java_bin and not unluac_bin.endswith(".jar"):
        try:
            head = Path(unluac_bin).read_bytes()[:512].decode("utf-8", "ignore")
            for tok in head.replace('"', " ").replace("'", " ").split():
                if tok.endswith(".jar") and Path(tok).is_file():
                    return [java_bin, "-XX:-UsePerfData", "-jar", tok]
        except Exception:
            pass
    elif java_bin and unluac_bin.endswith(".jar"):
        return [java_bin, "-XX:-UsePerfData", "-jar", unluac_bin]
    return [unluac_bin]


def _decompile_lua_configs(
    lua_files: Dict[str, bytes],
    jobs: int = DEFAULT_JOBS,
) -> Tuple[Dict[str, bytes], List[str], int, int]:
    """将 Lua 5.4 字节码并行反编译为标准 .lua 源码，原本就是明文 Lua 的直接保留原样。"""
    if not lua_files:
        return {}, [], 0, 0

    results: Dict[str, bytes] = {}
    errors: List[str] = []
    bytecode_items: List[Tuple[str, bytes]] = []
    plain_cnt = 0

    for name, raw in sorted(lua_files.items()):
        if raw.startswith(b"\x1bLua"):
            bytecode_items.append((name, raw))
        else:
            results[name] = raw if raw.endswith(b"\n") else raw + b"\n"
            plain_cnt += 1

    if not bytecode_items:
        return results, errors, 0, plain_cnt

    base_cmd = _find_unluac_cmd()
    decomp_cnt = 0
    with tempfile.TemporaryDirectory(prefix="kr_unluac_") as td:
        td_path = Path(td)
        job_specs: List[Tuple[str, Path, Path]] = []
        for idx, (name, raw) in enumerate(bytecode_items):
            luac_p = td_path / f"f_{idx}.luac"
            out_p = td_path / f"f_{idx}.lua"
            luac_p.write_bytes(raw)
            job_specs.append((name, luac_p, out_p))

        def _one(spec: Tuple[str, Path, Path]) -> Tuple[str, Optional[bytes], Optional[str]]:
            nm, lp, op = spec
            proc = subprocess.run(
                [*base_cmd, "--rawstring", "--output", str(op), str(lp)],
                capture_output=True,
                check=False,
            )
            if proc.returncode != 0 or not op.is_file() or op.stat().st_size == 0:
                err_txt = proc.stderr.decode("utf-8", "replace").strip() if proc.stderr else f"exit={proc.returncode}"
                return nm, None, err_txt
            out_b = op.read_bytes()
            if not out_b.endswith(b"\n"):
                out_b += b"\n"
            return nm, out_b, None

        workers = min(max(1, jobs), len(job_specs))
        with ThreadPoolExecutor(max_workers=workers) as ex:
            for nm, out_b, err in ex.map(_one, job_specs):
                if out_b is not None:
                    results[nm] = out_b
                    decomp_cnt += 1
                else:
                    errors.append(f"{nm}: {err}")

    return results, errors, decomp_cnt, plain_cnt


# ==============================================================================
# 4. Protobuf FileDescriptorSet -> JSON & .proto 文本还原
# ==============================================================================

_PB_TYPE_MAP = {
    1: "double", 2: "float", 3: "int64", 4: "uint64", 5: "int32",
    6: "fixed64", 7: "fixed32", 8: "bool", 9: "string", 10: "group",
    11: "message", 12: "bytes", 13: "uint32", 14: "enum", 15: "sfixed32",
    16: "sfixed64", 17: "sint32", 18: "sint64",
}
_PB_LABEL_MAP = {1: "optional", 2: "required", 3: "repeated"}


def parse_pb_descriptor(raw: bytes) -> Tuple[Dict[str, Any], str]:
    fds = FileDescriptorSet()
    fds.ParseFromString(raw)

    def _enum_to_dict(ep: EnumDescriptorProto) -> Dict[str, Any]:
        return {"name": ep.name, "values": {v.name: v.number for v in ep.value}}

    def _msg_to_dict(mp: DescriptorProto) -> Dict[str, Any]:
        return {
            "name": mp.name,
            "fields": [
                {
                    "number": f.number,
                    "name": f.name,
                    "label": _PB_LABEL_MAP.get(f.label, str(f.label)),
                    "type": f.type_name.lstrip(".") if f.type_name else _PB_TYPE_MAP.get(f.type, str(f.type)),
                }
                for f in mp.field
            ],
            "nested_types": [_msg_to_dict(nm) for nm in mp.nested_type],
            "enum_types": [_enum_to_dict(ne) for ne in mp.enum_type],
        }

    schema_files = []
    proto_lines: List[str] = []
    for f in fds.file:
        schema_files.append(
            {
                "name": f.name,
                "package": f.package,
                "syntax": f.syntax or "proto2",
                "dependencies": list(f.dependency),
                "enums": [_enum_to_dict(e) for e in f.enum_type],
                "messages": [_msg_to_dict(m) for m in f.message_type],
            }
        )
        proto_lines.append(f'syntax = "{f.syntax or "proto2"}";')
        if f.package:
            proto_lines.append(f"package {f.package};")
        for dep in f.dependency:
            proto_lines.append(f'import "{dep}";')
        proto_lines.append("")

        def _emit_enum(ep: EnumDescriptorProto, indent: str = "") -> None:
            proto_lines.append(f"{indent}enum {ep.name} {{")
            for v in ep.value:
                proto_lines.append(f"{indent}  {v.name} = {v.number};")
            proto_lines.append(f"{indent}}}")

        def _emit_msg(mp: DescriptorProto, indent: str = "") -> None:
            proto_lines.append(f"{indent}message {mp.name} {{")
            for ne in mp.enum_type:
                _emit_enum(ne, indent + "  ")
            for nm in mp.nested_type:
                _emit_msg(nm, indent + "  ")
            for fld in mp.field:
                tname = fld.type_name.lstrip(".") if fld.type_name else _PB_TYPE_MAP.get(fld.type, "bytes")
                lbl = "" if (f.syntax == "proto3" and fld.label == 1) else f"{_PB_LABEL_MAP.get(fld.label, 'optional')} "
                proto_lines.append(f"{indent}  {lbl}{tname} {fld.name} = {fld.number};")
            proto_lines.append(f"{indent}}}")

        for e in f.enum_type:
            _emit_enum(e)
        for m in f.message_type:
            _emit_msg(m)

    return {"files": schema_files}, "\n".join(proto_lines) + "\n"


# ==============================================================================
# 5. INI / XML 转 JSON 辅助
# ==============================================================================


def parse_ini_bytes(raw: bytes) -> Dict[str, Any]:
    text = raw.decode("utf-8-sig", "replace")
    cp = configparser.RawConfigParser(strict=False)
    cp.optionxform = str  # type: ignore[assignment]
    try:
        cp.read_string(text)
        return {sec: dict(cp.items(sec)) for sec in cp.sections()}
    except Exception:
        return {"raw": text.splitlines()}


def _xml_to_obj(elem: ET.Element) -> Any:
    d: Dict[str, Any] = {}
    if elem.attrib:
        d.update({f"@{k}": v for k, v in elem.attrib.items()})
    children = list(elem)
    if children:
        grouped: Dict[str, List[Any]] = {}
        for ch in children:
            grouped.setdefault(ch.tag, []).append(_xml_to_obj(ch))
        for tag, vals in grouped.items():
            d[tag] = vals[0] if len(vals) == 1 else vals
    txt = (elem.text or "").strip()
    if txt:
        if d:
            d["#text"] = txt
        else:
            return txt
    return d


def parse_xml_bytes(raw: bytes) -> Dict[str, Any]:
    root = ET.fromstring(raw.decode("utf-8-sig", "replace"))
    return {root.tag: _xml_to_obj(root)}


# ==============================================================================
# 6. MasterData 主收集与导出入口
# ==============================================================================


def _is_master_path(norm_path: str) -> bool:
    low = norm_path.lower()
    if low.endswith((".locres", ".locmeta", ".pb", ".csv", ".ini")):
        return True
    has_prefix = low.startswith(("kaleidorider/content/", "smg/content/", "content/"))
    if has_prefix and "/content/script/global/configs/" in f"/{low}" and low.endswith(".lua"):
        return True
    if low.endswith("/content/script/game/audio/config/audioeventsduration.lua") or low == "content/script/game/audio/config/audioeventsduration.lua":
        return True
    if ("/content/smg/configs/" in f"/{low}") and low.endswith((".uasset", ".uexp")):
        return True
    if ("/content/smg/art/character_hd/dt_" in f"/{low}") and low.endswith((".uasset", ".uexp")):
        return True
    if ("/content/rawinfo/version/" in f"/{low}") and low.endswith(".txt"):
        return True
    if ("/content/smg/audio/wwiseaudiodata/" in f"/{low}") and low.endswith((".json", ".xml")):
        return True
    return False


def _collect_from_pak(
    pak: PakArchive,
    vfs: Dict[str, Tuple[int, bytes]],
    prio: int,
    label: str = "",
) -> int:
    mp = pak.mount_point
    matched: List[Tuple[int, int, str, str]] = []
    for rel in pak.list_files():
        norm = normalize_pak_relpath(mp, rel)
        if _is_master_path(norm):
            prev = vfs.get(norm)
            if prev and prev[0] > prio:
                continue
            off, _uc, cs = pak.entry_info(rel)
            matched.append((off, cs, rel, norm))
    matched.sort(key=lambda x: x[0])
    if hasattr(pak.stream, "prefetch_ranges") and matched:
        spans = [(off, cs + 4096) for off, cs, _rel, _norm in matched]
        pak.stream.prefetch_ranges(spans, workers=8)
    for _off, _cs, rel, norm in matched:
        vfs[norm] = (prio, pak.read_file(rel))
    return len(matched)


def _masterdata_outputs_present(master_dir: Path) -> bool:
    return (
        any((master_dir / "LuaConfigs").glob("*.lua"))
        and any((master_dir / "DataTables").rglob("*.json"))
        and any((master_dir / "NonAsset/CSV").rglob("*.csv"))
        and any((master_dir / "Localization").rglob("*.json"))
    )


def _snapshot_master_files(master_dir: Path) -> Dict[str, str]:
    snap: Dict[str, str] = {}
    for sub_name in ("LuaConfigs", "DataTables", "Localization", "NonAsset", "Network", "Config"):
        sub = master_dir / sub_name
        if not sub.is_dir():
            continue
        for fp in sub.rglob("*"):
            if not fp.is_file() or fp.name.startswith("."):
                continue
            rel = fp.relative_to(master_dir).as_posix()
            # 跳过每次运行都会更新时间戳/清单的元数据文件，仅对比真实数据表内容
            if rel in ("Config/VersionInfo.json",) or rel.startswith("Config/PakFileList_"):
                continue
            snap[rel] = hashlib.md5(fp.read_bytes()).hexdigest()
    return snap


def run_masterdata(args) -> int:
    started = time.time()
    env = getattr(args, "env", DEFAULT_ENV) or DEFAULT_ENV
    app_version_arg = str(getattr(args, "app_version", "") or "").strip() or None
    platform = str(getattr(args, "platform", DEFAULT_PLATFORM) or DEFAULT_PLATFORM).lower()
    pc_region = str(getattr(args, "pc_region", DEFAULT_PC_REGION) or DEFAULT_PC_REGION).lower()
    pc_dir_arg = str(getattr(args, "pc_dir", "") or "").strip()
    cookie = str(getattr(args, "cookie", "") or "").strip()
    lang = getattr(args, "lang", DEFAULT_LANG) or DEFAULT_LANG
    jobs = max(1, int(getattr(args, "jobs", DEFAULT_JOBS) or DEFAULT_JOBS))
    keep_loc_obj = bool(getattr(args, "keep_loc_obj", False))
    no_download = bool(getattr(args, "no_download", False))
    fresh = bool(getattr(args, "fresh", False))
    assets_dir = Path(getattr(args, "assets_dir", "") or ASSETS_DIR).resolve()
    master_dir = Path(getattr(args, "master", "") or MASTER_DIR).resolve()
    obb_apk = Path(getattr(args, "obb", "") or DEFAULT_OBB_APK).resolve()

    master_dir.mkdir(parents=True, exist_ok=True)
    state_path = MASTER_STATE_PATH if master_dir == MASTER_DIR else master_dir / ".masterdata_state.json"
    prev_md_state = load_json_safe(state_path, {}) or {}
    prev_fp = prev_md_state.get("fingerprint") or {}

    console.print(f"[bold cyan]=== 提取并反序列化《追逐卡蕾多》数据表与配置到 {master_dir} (platform={platform}) ===[/bold cyan]")

    sess = requests.Session()
    remote_versions: Dict[str, Any] = {}
    pak_file_lists: Dict[str, Any] = {}
    pc_ver = None
    used_pc_repo = False
    state = None
    chunk_arc: Optional[NifsRemoteArchive] = None
    chunk_pfl: Dict[str, Any] = {}
    patch_arc: Optional[NifsRemoteArchive] = None
    patch_pfl: Dict[str, Any] = {}
    cur_fp: Dict[str, Any] = {}

    # 先轻量化探测云端版本号（PC RepoSVC / Dolphin + Puffer + PakFileList 元信息），若完全未更新则秒跳过
    if not no_download:
        if platform in ("pc", "auto"):
            pc_ver = query_repo_version(pc_region=pc_region, target="game", cookie=cookie, session=sess)
            remote_versions["pc_repo"] = {
                "region": pc_region,
                "game_id": pc_ver.game_id,
                "branch_id": pc_ver.branch_id,
                "region_id": pc_ver.region_id,
                "error_code": pc_ver.error_code,
                "error_msg": pc_ver.error_msg,
                "version_id": pc_ver.version_id,
                "version_name": pc_ver.version_name,
            }
            if pc_ver.error_code == 0 and pc_ver.cos_repos:
                used_pc_repo = True
                console.print(f"[green]✓ PC Depot ({pc_region}, GameId={pc_ver.game_id}):[/green] {pc_ver.version_id} ({pc_ver.version_name})")
                cur_fp = {
                    "source": f"pc_{pc_region}",
                    "env": env,
                    "platform": platform,
                    "pc_region": pc_region,
                    "pc_dir": pc_dir_arg,
                    "lang": lang,
                    "keep_loc_obj": keep_loc_obj,
                    "pc_version_id": pc_ver.version_id,
                    "pc_build_id": pc_ver.build_id,
                }
            else:
                msg = f"PC Depot ({pc_region}, GameId={pc_ver.game_id}, branch={pc_ver.branch_id}, region={pc_ver.region_id}) 返回 error_code={pc_ver.error_code} ({pc_ver.error_msg})"
                if platform == "pc" and not pc_dir_arg:
                    console.print(f"[red]✗ {msg}[/red]")
                    console.print("[yellow]提示: PC 游戏主仓库当前需要测试白名单 Cookie (--cookie 或 KALEIDORIDER_PC_COOKIE)，或通过 --pc-dir 指定本地 PC 客户端目录。[/yellow]")
                    return 1
                if not pc_dir_arg:
                    console.print(f"[yellow]! {msg} -> auto 模式回退至 TUAP 通道[/yellow]")

        if not used_pc_repo and not (platform == "pc" and pc_dir_arg):
            state = fetch_remote_state(env=env, app_version=app_version_arg, session=sess)
            if state.chunk_puffer and state.chunk_puffer.url:
                try:
                    chunk_arc = NifsRemoteArchive(state.chunk_puffer.url, session=sess)
                    chunk_pfl = json.loads(chunk_arc.read_file("PakFileList.json").decode("utf-8"))
                    pak_file_lists["ChunkPuffer"] = chunk_pfl
                except Exception as exc:
                    console.print(f"[yellow]! ChunkPuffer 清单读取警告: {exc}[/yellow]")
            if state.patch_puffer and state.patch_puffer.url:
                try:
                    patch_arc = NifsRemoteArchive(state.patch_puffer.url, session=sess)
                    patch_pfl = json.loads(patch_arc.read_file("PakFileList.json").decode("utf-8"))
                    pak_file_lists["PatchPuffer"] = patch_pfl
                except Exception as exc:
                    console.print(f"[yellow]! PatchPuffer 清单读取警告: {exc}[/yellow]")

            patch_p4 = str(patch_pfl.get("p4_version") or "")
            patch_last = [str(p.get("last") or "") for p in (patch_pfl.get("patch") or []) if p.get("last")]
            remote_versions.update(
                {
                    "env": state.env,
                    "app_version": state.app_version,
                    "res_version": state.res_version,
                    "dolphin_version": state.dolphin.version if state.dolphin else "",
                    "dolphin_url": state.dolphin.url if state.dolphin else "",
                    "apkupdate": state.dolphin.apkupdate_json if state.dolphin else {},
                    "patch_puffer_version": state.patch_puffer.version if state.patch_puffer else "",
                    "patch_puffer_md5": state.patch_puffer.md5 if state.patch_puffer else "",
                    "patch_p4_version": patch_p4,
                    "patch_last": patch_last,
                    "patch_puffer_url": state.patch_puffer.url if state.patch_puffer else "",
                    "chunk_puffer_version": state.chunk_puffer.version if state.chunk_puffer else "",
                    "chunk_puffer_md5": state.chunk_puffer.md5 if state.chunk_puffer else "",
                    "chunk_content_version": str(chunk_pfl.get("content_version") or ""),
                    "chunk_puffer_url": state.chunk_puffer.url if state.chunk_puffer else "",
                    "appdiff_puffer_version": state.appdiff_puffer.version if state.appdiff_puffer else "",
                    "appdiff_puffer_url": state.appdiff_puffer.url if state.appdiff_puffer else "",
                }
            )
            console.print(
                f"[green]✓ 云端自动发现版本:[/green] App={state.app_version}  "
                f"BaseRes={state.res_version}  PatchPuffer={remote_versions['patch_puffer_version'] or '-'}"
                + (f" (p4={patch_p4})" if patch_p4 else "")
            )
            cur_fp = {
                "source": "tuap",
                "env": env,
                "pc_dir": pc_dir_arg,
                "lang": lang,
                "keep_loc_obj": keep_loc_obj,
                "app_version": state.app_version,
                "res_version": state.res_version,
                "patch_puffer_version": remote_versions["patch_puffer_version"],
                "patch_puffer_md5": remote_versions["patch_puffer_md5"],
                "patch_p4_version": patch_p4,
                "patch_last": patch_last,
                "chunk_puffer_version": remote_versions["chunk_puffer_version"],
                "chunk_puffer_md5": remote_versions["chunk_puffer_md5"],
                "chunk_content_version": remote_versions["chunk_content_version"],
            }

        # 更新发现状态快照，并在指纹一致时跳过重复提取
        if cur_fp and master_dir == MASTER_DIR:
            update_version_state(
                env,
                {
                    "discovered": {
                        "checked_at": time.strftime("%Y-%m-%d %H:%M:%S"),
                        "app_version": remote_versions.get("app_version", ""),
                        "res_version": remote_versions.get("res_version", ""),
                        "patch_puffer_version": remote_versions.get("patch_puffer_version", ""),
                        "patch_puffer_md5": remote_versions.get("patch_puffer_md5", ""),
                        "patch_p4_version": remote_versions.get("patch_p4_version", ""),
                        "chunk_puffer_version": remote_versions.get("chunk_puffer_version", ""),
                        "chunk_puffer_md5": remote_versions.get("chunk_puffer_md5", ""),
                    }
                },
            )

        if not fresh and prev_fp == cur_fp and cur_fp and _masterdata_outputs_present(master_dir):
            console.print(
                f"[bold green]✓ MasterData 已处于最新版本"
                f"（App={cur_fp.get('app_version') or cur_fp.get('pc_version_id')}, "
                f"PatchPuffer={cur_fp.get('patch_puffer_version', '-')}），跳过重复解析！[/bold green]"
                f"（耗时 {time.time() - started:.2f}s，加 --fresh 可强制重导）"
            )
            return 0

        if prev_fp and prev_fp != cur_fp:
            diffs = [
                f"{k}: {prev_fp.get(k) or '-'} -> {cur_fp.get(k) or '-'}"
                for k in ("app_version", "patch_puffer_version", "patch_p4_version", "chunk_puffer_version", "pc_version_id")
                if prev_fp.get(k) != cur_fp.get(k)
            ]
            if diffs:
                console.print("[cyan]↻ 检测到版本变更，正在增量拉取更新数据表:[/cyan] " + ", ".join(diffs))

    before_snap = _snapshot_master_files(master_dir)
    vfs: Dict[str, Tuple[int, bytes]] = {}

    # Priority 1: 本地已解压 Assets/ 与本地 PC 客户端目录 / OBB APK
    if assets_dir.is_dir():
        for root_sub in ("KaleidoRIDER", "SMG", "Engine"):
            sub = assets_dir / root_sub
            if not sub.is_dir():
                continue
            for fp in sub.rglob("*"):
                if not fp.is_file():
                    continue
                norm = fp.relative_to(assets_dir).as_posix()
                if _is_master_path(norm):
                    vfs[norm] = (1, fp.read_bytes())

    used_pc_local = False
    if platform in ("pc", "auto") and pc_dir_arg:
        pc_dir = Path(pc_dir_arg).resolve()
        if not pc_dir.is_dir():
            console.print(f"[red]✗ 指定的 --pc-dir 不存在: {pc_dir}[/red]")
            if platform == "pc" and no_download:
                return 1
        else:
            pc_cnt = 0
            for pak_name, pak, _ps, _psz in open_local_pc_paks(pc_dir):
                prio = 4 if Path(pak_name).stem.lower().endswith("_p") else 1
                c = _collect_from_pak(pak, vfs, prio, pak_name)
                if c:
                    pc_cnt += c
                    used_pc_local = True
            if pc_cnt:
                remote_versions["pc_dir"] = str(pc_dir)
                console.print(f"[green]✓ 本地 PC 客户端目录读取 MasterData 文件:[/green] {pc_cnt} 个")

    # Priority 2 & 4 (PC): 从已验证开放的 PC RepoSVC 提取 WindowsNoEditor 核心配置包
    if used_pc_repo and pc_ver is not None:
        repo_entries = fetch_repo_files(pc_ver, session=sess)
        master_pak_names = {f"pakchunk{cid}" for cid in MASTER_CHUNK_IDS} | {"pakchunk0"}
        for cdn_root, ent in repo_entries:
            low = ent.path.lower()
            if not low.endswith(".pak"):
                continue
            stem = Path(ent.path).stem.lower()
            base_chunk = stem.split("-", 1)[0]
            is_patch_pak = stem.endswith("_p")
            if is_patch_pak or base_chunk in master_pak_names:
                prio = 4 if is_patch_pak else 2
                stream = RepoRemoteFileStream(cdn_root, ent, session=sess)
                pak = PakArchive(stream)
                c_cnt = _collect_from_pak(pak, vfs, prio, ent.path)
                console.print(f"  [green]✓ PC {ent.path}:[/green] 提取 {c_cnt} 个 MasterData 文件")

    if not used_pc_local and not used_pc_repo and obb_apk.is_file():
        obb_cnt = 0
        for pak_name, pak, _ps, _psz in open_obb_paks(obb_apk):
            mp = pak.mount_point
            for rel in pak.list_files():
                norm = normalize_pak_relpath(mp, rel)
                if _is_master_path(norm) and norm not in vfs:
                    vfs[norm] = (1, pak.read_file(rel))
                    obb_cnt += 1
        if obb_cnt:
            console.print(f"[green]✓ 本地 OBB 补充读取 MasterData 文件:[/green] {obb_cnt} 个")

    # TUAP 远端 ChunkPuffer (Config DataAssets) & PatchPuffer (最新热更表/Lua/Locres/PB)
    if not no_download and not used_pc_repo and state is not None:
        if chunk_arc is not None:
            console.print(f"[cyan]正在按需扫描 ChunkPuffer ({state.chunk_puffer.version if state.chunk_puffer else ''}) 配置资产...[/cyan]")
            for cid in MASTER_CHUNK_IDS:
                target_pak = f"Paks/pakchunk{cid}-Android_ASTC.pak"
                ent = chunk_arc.files_by_name.get(target_pak) or chunk_arc.lookup_entry(target_pak)
                if ent:
                    stream = chunk_arc.open_remote_stream(ent)
                    pak = PakArchive(stream)
                    c_cnt = _collect_from_pak(pak, vfs, 2, target_pak)
                    console.print(f"  [dim]✓ {target_pak}: 提取 {c_cnt} 个配置资产[/dim]")

        if state.appdiff_puffer and state.appdiff_puffer.url:
            try:
                appdiff_arc = NifsRemoteArchive(state.appdiff_puffer.url, session=sess)
                pak_file_lists["AppDiffPuffer"] = json.loads(appdiff_arc.read_file("PakFileList.json").decode("utf-8"))
            except Exception:
                pass

        # PatchPuffer（最高优先级 prio=4）：覆盖同路径热更 LuaConfigs / Locres / DataTables / PB
        if patch_arc is not None and patch_pfl:
            console.print(f"[cyan]正在拉取 PatchPuffer ({state.patch_puffer.version if state.patch_puffer else ''}) 最新热更数据表...[/cyan]")
            for pitem in patch_pfl.get("patch") or []:
                cid = pitem.get("chunkid", "")
                last_pak = pitem.get("last", "")
                if not last_pak:
                    continue
                rel = f"{cid}/{last_pak}" if cid else last_pak
                ent = patch_arc.files_by_name.get(rel) or patch_arc.lookup_entry(rel)
                if ent:
                    stream = patch_arc.open_remote_stream(ent)
                    pak = PakArchive(stream)
                    p_cnt = _collect_from_pak(pak, vfs, 4, rel)
                    console.print(f"  [green]✓ {rel}:[/green] 覆盖/新增 {p_cnt} 个热更 MasterData 文件")
    elif no_download:
        console.print("[yellow]已指定 --no-download，仅使用本地已有数据。[/yellow]")

    # --------------------------------------------------------------------------
    # 步骤 A：解析全部 .locres 本地化文本（供后续表解析替换 FLocText/FText）
    # --------------------------------------------------------------------------
    loc_dicts: Dict[str, Dict[str, Dict[str, str]]] = {}
    loc_dir = master_dir / "Localization"
    loc_exported = 0
    for norm, (_pr, raw) in sorted(vfs.items()):
        if not norm.lower().endswith(".locres"):
            continue
        # KaleidoRIDER/Content/Localization/Game/zh-CN/Game.locres 或 Engine/...
        parsed = parse_locres(raw)
        rel_sub = norm.split("/Localization/", 1)[-1]
        out_json = loc_dir / Path(rel_sub).with_suffix(".json")
        write_json_atomic(out_json, parsed)
        loc_exported += 1
        # 聚合按语言标识的 Game 本地化字典
        parts = Path(rel_sub).parts  # e.g. ('Game', 'zh-CN', 'Game.locres')
        if len(parts) >= 3 and parts[0] == "Game":
            lang_key = parts[1]
            cur = loc_dicts.setdefault(lang_key, {})
            for ns, km in parsed["namespaces"].items():
                cur.setdefault(ns, {}).update(km)

    primary_loc = loc_dicts.get(lang) or loc_dicts.get("zh-CN") or {}
    console.print(
        f"[green]✓ 本地化 Localization:[/green] 导出 {loc_exported} 个 .locres JSON（主语言 {lang}: {len(primary_loc)} 命名空间）"
    )

    # --------------------------------------------------------------------------
    # 步骤 B：先解析 StringTable (.uasset) 供 UAssetReader 解析 HT=11 引用
    # --------------------------------------------------------------------------
    string_tables: Dict[str, Dict[str, str]] = {}
    for norm, (_pr, raw_ua) in sorted(vfs.items()):
        if "StringTable" not in norm or not norm.endswith(".uasset"):
            continue
        ue_pair = vfs.get(norm[:-7] + ".uexp")
        if not ue_pair:
            continue
        try:
            uap = UAssetReader(raw_ua, ue_pair[1], loc_map=primary_loc, keep_loc_obj=keep_loc_obj)
            res = uap.parse_export(0)
            if res and res.get("class") == "/Script/Engine.StringTable":
                st_ns = res.get("namespace", "")
                st_entries = res.get("entries", {})
                pkg_path = "/Game/" + norm.split("/Content/", 1)[-1][:-7]
                string_tables[pkg_path] = st_entries
                string_tables[Path(norm).stem] = st_entries
                if st_ns:
                    string_tables[st_ns] = st_entries
        except Exception:
            pass

    # --------------------------------------------------------------------------
    # 步骤 C：Lua 5.4 还原标准 .lua 源码（Global/Configs/*.lua & AudioEventsDuration.lua）
    # --------------------------------------------------------------------------
    lua_cfg_bytes: Dict[str, bytes] = {}
    audio_dur_bytes: Optional[bytes] = None
    for norm, (_pr, raw) in vfs.items():
        low = norm.lower()
        if ("/content/script/global/configs/" in f"/{low}") and low.endswith(".lua"):
            name = Path(norm).stem
            lua_cfg_bytes[name] = raw
        elif low.endswith("/content/script/game/audio/config/audioeventsduration.lua") or low == "content/script/game/audio/config/audioeventsduration.lua":
            audio_dur_bytes = raw

    lua_out_dir = master_dir / "LuaConfigs"
    lua_out_dir.mkdir(parents=True, exist_ok=True)
    # 清理此前误转为 .json 的旧文件
    stale_json_removed = 0
    for old_json in lua_out_dir.glob("*.json"):
        old_json.unlink(missing_ok=True)
        stale_json_removed += 1

    lua_decompiled, lua_errs, decomp_cnt, plain_cnt = _decompile_lua_configs(lua_cfg_bytes, jobs=jobs)
    for name, lua_raw in lua_decompiled.items():
        write_bytes_atomic(lua_out_dir / f"{name}.lua", lua_raw)
    console.print(
        f"[green]✓ LuaConfigs (.lua):[/green] 还原 {len(lua_decompiled)} 个 Lua 源码"
        f"（unluac 反编译 {decomp_cnt}, 明文直存 {plain_cnt}"
        + (f", 清理旧 .json {stale_json_removed}" if stale_json_removed else "")
        + (f", 失败 {len(lua_errs)}" if lua_errs else "")
        + "） -> MasterData/LuaConfigs/"
    )
    for err in lua_errs[:5]:
        console.print(f"  [yellow]! LuaConfig 警告: {err}[/yellow]")

    old_ad_json = master_dir / "Config" / "AudioEventsDuration.json"
    old_ad_json.unlink(missing_ok=True)
    if audio_dur_bytes is not None:
        ad_map, ad_errs, _, _ = _decompile_lua_configs({"AudioEventsDuration": audio_dur_bytes}, jobs=1)
        if "AudioEventsDuration" in ad_map:
            write_bytes_atomic(master_dir / "Config" / "AudioEventsDuration.lua", ad_map["AudioEventsDuration"])
        for err in ad_errs[:3]:
            console.print(f"  [yellow]! AudioEventsDuration 警告: {err}[/yellow]")

    # --------------------------------------------------------------------------
    # 步骤 D：解析所有 UE4 SMG/Configs/*.uasset（DataTable / StringTable / CurveFloat / DataAsset）
    # --------------------------------------------------------------------------
    dt_dir = master_dir / "DataTables"
    uasset_ok = 0
    uasset_skip = 0
    uasset_err = 0
    for norm, (_pr, raw_ua) in sorted(vfs.items()):
        low = norm.lower()
        if not low.endswith(".uasset"):
            continue
        if not ("/content/smg/configs/" in f"/{low}" or "/content/smg/art/character_hd/dt_" in f"/{low}"):
            continue
        ue_pair = vfs.get(norm[:-7] + ".uexp")
        if not ue_pair:
            continue
        try:
            uap = UAssetReader(
                raw_ua,
                ue_pair[1],
                loc_map=primary_loc,
                string_tables=string_tables,
                keep_loc_obj=keep_loc_obj,
            )
            parsed = uap.parse_export(0)
            if parsed is None:
                uasset_skip += 1
                continue
            if "/SMG/Configs/" in norm:
                rel_sub = norm.split("/SMG/Configs/", 1)[-1]
                if rel_sub.startswith("DataTables/"):
                    rel_sub = rel_sub[len("DataTables/") :]
            else:
                rel_sub = Path(norm).name
            out_json = dt_dir / Path(rel_sub).with_suffix(".json")
            write_json_atomic(out_json, parsed)
            uasset_ok += 1
        except Exception as exc:
            uasset_err += 1
            if uasset_err <= 5:
                console.print(f"  [yellow]! UAsset 跳过 {norm}: {exc}[/yellow]")

    console.print(
        f"[green]✓ UE4 DataTables & Configs:[/green] 成功导出 {uasset_ok} 个 JSON（跳过结构体/枚举定义等 {uasset_skip}，失败 {uasset_err}）"
    )

    # --------------------------------------------------------------------------
    # 步骤 E：Protobuf (.pb) / 原始 CSV / INI / Wwise JSON & XML / Version & 清单
    # --------------------------------------------------------------------------
    net_dir = master_dir / "Network"
    csv_dir = master_dir / "NonAsset" / "CSV"
    if csv_dir.is_dir():
        for old_csv_json in csv_dir.rglob("*.json"):
            old_csv_json.unlink(missing_ok=True)
    pb_cnt = 0
    csv_cnt = 0
    wwise_cnt = 0
    cfg_cnt = 0
    version_info: Dict[str, str] = {}

    for norm, (_pr, raw) in sorted(vfs.items()):
        low = norm.lower()
        if low.endswith(".pb"):
            try:
                schema, proto_txt = parse_pb_descriptor(raw)
                stem = Path(norm).stem
                write_json_atomic(net_dir / f"{stem}.json", schema)
                write_bytes_atomic(net_dir / f"{stem}.proto", proto_txt.encode("utf-8"))
                pb_cnt += 1
            except Exception as exc:
                console.print(f"  [yellow]! Protobuf 解析失败 {norm}: {exc}[/yellow]")
        elif low.endswith(".csv"):
            rel_sub = norm.split("/CSV/", 1)[-1] if "/CSV/" in norm else Path(norm).name
            if "/script/" in low and not rel_sub.lower().startswith("script/"):
                rel_sub = f"Script/{rel_sub}"
            write_bytes_atomic(csv_dir / Path(rel_sub).with_suffix(".csv"), raw)
            csv_cnt += 1
        elif low.endswith(".ini"):
            write_json_atomic(master_dir / "Config" / f"{Path(norm).stem}.json", parse_ini_bytes(raw))
            cfg_cnt += 1
        elif "/rawinfo/version/" in low and low.endswith(".txt"):
            version_info[Path(norm).stem] = raw.decode("utf-8", "replace").strip()
        elif "/wwiseaudiodata/" in low and low.endswith(".json"):
            try:
                obj = json.loads(raw.decode("utf-8-sig"))
                write_json_atomic(master_dir / "Wwise" / f"{Path(norm).stem}.json", obj)
                wwise_cnt += 1
            except Exception:
                pass
        elif "/wwiseaudiodata/" in low and low.endswith(".xml"):
            try:
                write_json_atomic(master_dir / "Wwise" / f"{Path(norm).stem}.json", parse_xml_bytes(raw))
                wwise_cnt += 1
            except Exception:
                pass

    if remote_versions:
        version_info.update({"remote": remote_versions})  # type: ignore[arg-type]
    if version_info:
        write_json_atomic(master_dir / "Config" / "VersionInfo.json", version_info)
    for k, pfl in pak_file_lists.items():
        write_json_atomic(master_dir / "Config" / f"PakFileList_{k}.json", pfl)

    console.print(
        f"[green]✓ 其他配置与协议:[/green] Protobuf={pb_cnt}, CSV={csv_cnt}, Wwise={wwise_cnt}, INI/Config={cfg_cnt}"
    )

    after_snap = _snapshot_master_files(master_dir)
    if before_snap:
        added_files = sorted(k for k in after_snap if k not in before_snap)
        updated_files = sorted(k for k, h in after_snap.items() if k in before_snap and before_snap[k] != h)
        console.print(f"[green]✓ 数据表内容比对:[/green] 新增 {len(added_files)} 个, 变更 {len(updated_files)} 个")
        for chg in (added_files + updated_files)[:15]:
            tag = "[新增]" if chg not in before_snap else "[变更]"
            console.print(f"  [dim]{tag} {chg}[/dim]")
        if len(added_files) + len(updated_files) > 15:
            console.print(f"  [dim]... 其余 {len(added_files) + len(updated_files) - 15} 个文件已省略[/dim]")

    now_ts = time.strftime("%Y-%m-%d %H:%M:%S")
    write_json_atomic(
        state_path,
        {
            "updated_at": now_ts,
            "env": env,
            "platform": platform,
            "pc_region": pc_region,
            "lang": lang,
            "lua_configs": len(lua_decompiled),
            "datatables": uasset_ok,
            "locres": loc_exported,
            "protobuf": pb_cnt,
            "csv": csv_cnt,
            "fingerprint": cur_fp,
            "remote": remote_versions,
        },
    )
    if cur_fp and master_dir == MASTER_DIR:
        update_version_state(
            env,
            {
                "masterdata": {
                    "updated_at": now_ts,
                    "app_version": remote_versions.get("app_version", ""),
                    "res_version": remote_versions.get("res_version", ""),
                    "patch_puffer_version": remote_versions.get("patch_puffer_version", ""),
                    "patch_p4_version": remote_versions.get("patch_p4_version", ""),
                    "chunk_puffer_version": remote_versions.get("chunk_puffer_version", ""),
                    "pc_version_id": cur_fp.get("pc_version_id", ""),
                }
            },
        )
    console.print(f"[bold green]✓ MasterData 全部导出完成！耗时 {time.time() - started:.2f}s -> {master_dir}[/bold green]")
    return 0
