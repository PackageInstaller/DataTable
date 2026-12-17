#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""《追逐卡蕾多》（KaleidoRIDER）Tencent GCloud TUAP + DMP (Dolphin / Puffer) 客户端。"""

from __future__ import annotations

import json
import os
import socket
import struct
import time
import urllib.request
from dataclasses import dataclass, field
from typing import Any, Dict, List, Optional, Tuple

import requests
import zstandard as zstd
from Crypto.Cipher import AES

from KaleidoRiderCommon import (
    APPDIFF_PUFFER_CHANNEL,
    DEFAULT_APP_VERSION,
    DEFAULT_ENV,
    DEFAULT_PC_REGION,
    DEFAULT_RES_VERSION,
    DEFAULT_TIMEOUT,
    DOLPHIN_CHANNEL,
    ENV_ENDPOINTS,
    GAME_ID,
    MINI_TEA_KEY,
    PATCH_PUFFER_CHANNEL,
    PC_REPO_API_BASE,
    PC_REPO_ENDPOINTS,
    PC_REPO_REFERER,
    PUFFER_CHANNEL,
    TEA_DELTA,
    VERSION_STATE_PATH,
    load_json_safe,
    pick_max_version,
    u64_to_ver_str,
    ver_str_to_u64,
)

# ==============================================================================
# 轻量无依赖 Protobuf Wire Encoder / Decoder (依据 libgcloud.so Descriptor)
# ==============================================================================


def _pb_varint(n: int) -> bytes:
    if n < 0:
        n &= (1 << 64) - 1
    out = bytearray()
    while True:
        b = n & 0x7F
        n >>= 7
        if n:
            out.append(b | 0x80)
        else:
            out.append(b)
            return bytes(out)


def _pb_u32(fnum: int, val: int) -> bytes:
    return b"" if val == 0 else _pb_varint((fnum << 3) | 0) + _pb_varint(val)


def _pb_u64(fnum: int, val: int) -> bytes:
    return b"" if val == 0 else _pb_varint((fnum << 3) | 0) + _pb_varint(val)


def _pb_str(fnum: int, val: str) -> bytes:
    if not val:
        return b""
    b = val.encode("utf-8")
    return _pb_varint((fnum << 3) | 2) + _pb_varint(len(b)) + b


def _pb_msg(fnum: int, payload: bytes) -> bytes:
    if not payload:
        return b""
    return _pb_varint((fnum << 3) | 2) + _pb_varint(len(payload)) + payload


def _pb_read_varint(buf: bytes, pos: int) -> Tuple[int, int]:
    res = shift = 0
    while True:
        b = buf[pos]
        pos += 1
        res |= (b & 0x7F) << shift
        if not (b & 0x80):
            return res, pos
        shift += 7


def _pb_decode_map(buf: bytes) -> Dict[int, List[Tuple[int, Any]]]:
    fields: Dict[int, List[Tuple[int, Any]]] = {}
    pos = 0
    n = len(buf)
    while pos < n:
        tag, pos = _pb_read_varint(buf, pos)
        fn, wt = tag >> 3, tag & 7
        if wt == 0:
            v, pos = _pb_read_varint(buf, pos)
        elif wt == 1:
            v = buf[pos : pos + 8]
            pos += 8
        elif wt == 2:
            ln, pos = _pb_read_varint(buf, pos)
            v = buf[pos : pos + ln]
            pos += ln
        elif wt == 5:
            v = buf[pos : pos + 4]
            pos += 4
        else:
            raise ValueError(f"Unsupported protobuf wire type {wt}")
        fields.setdefault(fn, []).append((wt, v))
    return fields


def _pb_get_int(fm: Dict[int, List[Tuple[int, Any]]], fn: int, default: int = 0) -> int:
    vals = fm.get(fn)
    if not vals:
        return default
    wt, v = vals[-1]
    if wt == 0 and (v & (1 << 63)):
        return v - (1 << 64)
    return int(v) if wt == 0 else default


def _pb_get_str(fm: Dict[int, List[Tuple[int, Any]]], fn: int, default: str = "") -> str:
    vals = fm.get(fn)
    if not vals:
        return default
    wt, v = vals[-1]
    return v.decode("utf-8", "replace") if wt == 2 else default


def _pb_get_bytes(fm: Dict[int, List[Tuple[int, Any]]], fn: int) -> bytes:
    vals = fm.get(fn)
    if not vals:
        return b""
    for wt, v in reversed(vals):
        if wt == 2:
            return v
    return b""


# ==============================================================================
# Alidns DoH + TUAP Binary Framing (libgcloud.so 0x183b80 / 0x185d70 / 0x188184)
# ==============================================================================


def resolve_host_direct(host: str, env: str = DEFAULT_ENV, timeout: int = 10) -> List[str]:
    """绕过本地 fake-IP 代理，通过 Alidns DoH 解析实际服务器 IP；失败时回退系统 DNS。"""
    try:
        req = urllib.request.Request(
            f"https://223.5.5.5/resolve?name={host}&type=A",
            headers={"Host": "dns.alidns.com"},
        )
        opener = urllib.request.build_opener(urllib.request.ProxyHandler({}))
        with opener.open(req, timeout=timeout) as r:
            data = json.loads(r.read().decode("utf-8"))
        ips = [a["data"] for a in (data.get("Answer") or []) if a.get("type") == 1 and a.get("data")]
        if ips:
            # pre-intl 在部分国内路由中海外段 / 国内段区分，按序尝试即可
            return ips
    except Exception:
        pass
    try:
        infos = socket.getaddrinfo(host, 8085, socket.AF_INET, socket.SOCK_STREAM)
        return list(dict.fromkeys(info[4][0] for info in infos))
    except Exception:
        return []


def _pack_cstr(s: str) -> bytes:
    b = s.encode("utf-8") + b"\x00"
    return struct.pack(">I", len(b)) + b


def _tuap_recv_exact(sock: socket.socket, n: int) -> bytes:
    buf = bytearray()
    while len(buf) < n:
        chunk = sock.recv(n - len(buf))
        if not chunk:
            raise EOFError(f"TUAP socket closed ({len(buf)}/{n})")
        buf += chunk
    return bytes(buf)


def _tuap_recv_pkg(sock: socket.socket) -> Tuple[int, bytes, bytes]:
    hdr = _tuap_recv_exact(sock, 14)
    magic, _ver, cmd, _enc, _comp, head_len, body_len = struct.unpack(">HHHBBHI", hdr)
    if magic != 0x2255:
        raise ValueError(f"无效 TUAP Magic: {hex(magic)}")
    ext = _tuap_recv_exact(sock, head_len - 14) if head_len > 14 else b""
    body = _tuap_recv_exact(sock, body_len) if body_len > 0 else b""
    return cmd, ext, body


def _tuap_send_rpc(host: str, port: int, service_id: int, unit_id: int, proto_payload: bytes, env: str = DEFAULT_ENV, timeout: int = 12) -> bytes:
    ips = resolve_host_direct(host, env=env, timeout=timeout)
    if not ips:
        raise ConnectionError(f"无法解析 TUAP 主机: {host}")

    last_err: Optional[Exception] = None
    # pre-cn/pre-intl 多 A 记录兼容尝试
    order = ips if env != "pre-cn" else list(reversed(ips))
    for ip in order:
        sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        sock.settimeout(timeout)
        try:
            sock.connect((ip, port))
            # 1. stSyn (0x1001): 参数放在 ext 头中 (wHeadLen = 14 + len(ext), dwBodyLen = 0)
            syn_ext = (
                struct.pack(">BQih", 0, GAME_ID, 0, 0)
                + _pack_cstr("")
                + struct.pack(">II", 0, 0)
                + _pack_cstr("")
            )
            syn_pkt = struct.pack(">HHHBBHI", 0x2255, 2, 0x1001, 0, 0, 14 + len(syn_ext), 0) + syn_ext
            sock.sendall(syn_pkt)
            ack_cmd, _, _ = _tuap_recv_pkg(sock)
            if ack_cmd != 0x1002:
                raise RuntimeError(f"意外 TUAP ACK 命令: {hex(ack_cmd)}")

            # 2. stDataUp (0x4001)
            ext = struct.pack(">IQBBB", 1, int(time.time() * 1000) & 0xFFFFFFFFFFFFFFFF, 1, service_id, unit_id) + _pack_cstr("")
            body = struct.pack(">I", 1) + proto_payload
            up_pkt = struct.pack(">HHHBBHI", 0x2255, 2, 0x4001, 0, 0, 14 + len(ext), len(body)) + ext + body
            sock.sendall(up_pkt)

            while True:
                rcmd, _rext, rbody = _tuap_recv_pkg(sock)
                if rcmd == 0x4002:
                    return rbody[4:] if len(rbody) > 4 else b""
        except Exception as e:
            last_err = e
        finally:
            try:
                sock.close()
            except Exception:
                pass
    raise RuntimeError(f"TUAP RPC 失败 ({host}): {last_err}")


# ==============================================================================
# Dolphin & Puffer 高层查询接口
# ==============================================================================


@dataclass
class DolphinResult:
    product_id: int
    result: int
    version: str
    url: str
    name: str
    md5: str
    custom_str: str
    custom_str2: str
    apkupdate_json: Dict[str, Any] = field(default_factory=dict)


@dataclass
class PufferResult:
    channel_name: str
    product_id: int
    result: int
    version: str
    url: str
    url2: str
    signature: str
    desc: str
    md5: str


@dataclass
class RemoteUpdateState:
    env: str
    env_label: str
    app_version: str
    res_version: str
    dolphin: Optional[DolphinResult]
    patch_puffer: Optional[PufferResult]
    chunk_puffer: Optional[PufferResult]
    appdiff_puffer: Optional[PufferResult]


def query_dolphin(
    env: str = DEFAULT_ENV,
    app_version: Optional[str] = None,
    res_version: str = "0.0.0.0",
    product_id: Optional[int] = None,
    product_type: int = 1,
    session: Optional[requests.Session] = None,
    timeout: int = DEFAULT_TIMEOUT,
) -> DolphinResult:
    ep = ENV_ENDPOINTS[env]
    pid = int(product_id if product_id is not None else ep.get("dolphin_channel", DOLPHIN_CHANNEL))
    av_str = app_version or str(ep.get("app_version", DEFAULT_APP_VERSION))
    av = ver_str_to_u64(av_str)
    rv = ver_str_to_u64(res_version) if res_version != "0.0.0.0" else 0
    comm = (
        _pb_u32(1, 1)
        + _pb_u32(2, pid)
        + _pb_u32(3, product_type)
        + _pb_u32(4, 1)
        + _pb_u64(5, av)
        + _pb_u64(6, rv)
        + _pb_u64(7, GAME_ID)
    )
    req_pb = _pb_msg(1, comm)
    rsp_pb = _tuap_send_rpc(
        ep["dolphin_host"], ep["port"], ep["dolphin_service"], ep["dolphin_unit"], req_pb, env=env, timeout=12
    )
    top = _pb_decode_map(rsp_pb)
    uinfo_raw = _pb_get_bytes(top, 3)
    res_code = _pb_get_int(top, 1, 0 if uinfo_raw else -1)
    uinfo = _pb_decode_map(uinfo_raw)
    pkg = _pb_decode_map(_pb_get_bytes(uinfo, 1))
    ver_u64 = _pb_get_int(pkg, 1, 0)
    url = _pb_get_str(pkg, 10) or _pb_get_str(pkg, 4)
    if not url and _pb_get_str(pkg, 11):
        url = _pb_get_str(pkg, 11).rstrip("/") + "/" + _pb_get_str(pkg, 9)

    apk_json: Dict[str, Any] = {}
    if url and url.endswith(".json"):
        try:
            sess = session or requests.Session()
            r = sess.get(url, timeout=timeout)
            if r.ok:
                apk_json = r.json()
        except Exception:
            pass

    return DolphinResult(
        product_id=pid,
        result=res_code,
        version=u64_to_ver_str(ver_u64),
        url=url,
        name=_pb_get_str(pkg, 2),
        md5=_pb_get_str(pkg, 5),
        custom_str=_pb_get_str(pkg, 6),
        custom_str2=_pb_get_str(pkg, 9),
        apkupdate_json=apk_json,
    )


def query_puffer(
    channel_name: str,
    product_id: int,
    env: str = DEFAULT_ENV,
    app_version: Optional[str] = None,
    res_version: Optional[str] = None,
    update_type: int = 1,
    dolphin_channel: Optional[int] = None,
) -> PufferResult:
    ep = ENV_ENDPOINTS[env]
    av_str = app_version or str(ep.get("app_version", DEFAULT_APP_VERSION))
    rv_str = res_version or str(ep.get("res_version", DEFAULT_RES_VERSION))
    dl_id = int(dolphin_channel if dolphin_channel is not None else ep.get("dolphin_channel", DOLPHIN_CHANNEL))
    comm = (
        _pb_u32(1, 1)
        + _pb_u64(2, GAME_ID)
        + _pb_u32(3, product_id)
        + _pb_u32(6, update_type)
        + _pb_u32(7, dl_id)
        + _pb_u64(8, ver_str_to_u64(av_str))
        + _pb_u64(9, ver_str_to_u64(rv_str))
    )
    req_pb = _pb_msg(1, comm) + _pb_msg(4, _pb_u32(3, 1))
    rsp_pb = _tuap_send_rpc(
        ep["puffer_host"], ep["port"], ep["puffer_service"], ep["puffer_unit"], req_pb, env=env, timeout=12
    )
    top = _pb_decode_map(rsp_pb)
    uinfo_raw = _pb_get_bytes(top, 3)
    res_code = _pb_get_int(top, 1, 0 if uinfo_raw else -1)
    uinfo = _pb_decode_map(uinfo_raw)
    ver_u64 = _pb_get_int(uinfo, 5, 0)
    return PufferResult(
        channel_name=channel_name,
        product_id=product_id,
        result=res_code,
        version=u64_to_ver_str(ver_u64),
        url=_pb_get_str(uinfo, 1),
        url2=_pb_get_str(uinfo, 6),
        signature=_pb_get_str(uinfo, 7),
        desc=_pb_get_str(uinfo, 4),
        md5=_pb_get_str(uinfo, 2),
    )


def discover_latest_app_version(
    env: str = DEFAULT_ENV,
    seed_app_version: Optional[str] = None,
    session: Optional[requests.Session] = None,
) -> Tuple[str, Optional[DolphinResult]]:
    """通过 Dolphin 探测通道探测云端当前活跃 AppVersion（失败或 0.0.0.0 时回退至本地种子/基线）。"""
    ep = ENV_ENDPOINTS[env]
    dl_id = int(ep.get("dolphin_channel", DOLPHIN_CHANNEL))
    vstate = load_json_safe(VERSION_STATE_PATH, {}) or {}
    saved_av = str((((vstate.get("envs") or {}).get(env) or {}).get("discovered") or {}).get("app_version") or "")
    fallback_av = seed_app_version or saved_av or str(ep.get("app_version", DEFAULT_APP_VERSION))

    sess = session or requests.Session()
    dolphin: Optional[DolphinResult] = None
    try:
        # 实测向 Dolphin 传 "0.0.0.1" 即可直接返回当前区服活跃的最新 AppVersion
        dolphin = query_dolphin(env=env, app_version="0.0.0.1", product_id=dl_id, session=sess)
        apk_full_to = str(((dolphin.apkupdate_json or {}).get("full") or {}).get("toversion") or "")
        live_av = pick_max_version(dolphin.version, apk_full_to)
        if live_av != "0.0.0.0":
            return live_av, dolphin
    except Exception:
        pass
    return fallback_av, dolphin


def fetch_remote_state(
    env: str = DEFAULT_ENV,
    app_version: Optional[str] = None,
    res_version: Optional[str] = None,
    session: Optional[requests.Session] = None,
    auto_discover: bool = True,
) -> RemoteUpdateState:
    ep = ENV_ENDPOINTS[env]
    dl_id = int(ep.get("dolphin_channel", DOLPHIN_CHANNEL))
    patch_id = int(ep.get("patch_puffer_channel", PATCH_PUFFER_CHANNEL))
    chunk_id = int(ep.get("puffer_channel", PUFFER_CHANNEL))
    appdiff_id = int(ep.get("appdiff_puffer_channel", APPDIFF_PUFFER_CHANNEL))
    sess = session or requests.Session()

    if app_version:
        av_str = app_version
        dolphin = query_dolphin(env=env, app_version=av_str, product_id=dl_id, session=sess)
    elif auto_discover:
        av_str, dolphin = discover_latest_app_version(env=env, session=sess)
    else:
        av_str = str(ep.get("app_version", DEFAULT_APP_VERSION))
        dolphin = query_dolphin(env=env, app_version=av_str, product_id=dl_id, session=sess)

    query_rv = res_version or "0.0.0.0"
    patch = query_puffer("PatchPuffer", patch_id, env=env, app_version=av_str, res_version=query_rv, dolphin_channel=dl_id)
    chunk = query_puffer("ChunkPuffer", chunk_id, env=env, app_version=av_str, res_version=query_rv, dolphin_channel=dl_id)
    appdiff = query_puffer("AppDiffPuffer", appdiff_id, env=env, app_version=av_str, res_version=query_rv, dolphin_channel=dl_id)

    effective_rv = (
        res_version
        or (chunk.version if chunk and chunk.version not in ("", "0.0.0.0") else "")
        or str(ep.get("res_version", DEFAULT_RES_VERSION))
    )
    return RemoteUpdateState(
        env=env,
        env_label=ep["label"],
        app_version=av_str,
        res_version=effective_rv,
        dolphin=dolphin,
        patch_puffer=patch,
        chunk_puffer=chunk,
        appdiff_puffer=appdiff,
    )


# ==============================================================================
# PC Level Infinite / WeGame RepoSVC Depot & Manifestv2 协议
# (自 Miniloader0.0.6.506.exe & VersionService.exe 逆向)
# ==============================================================================


def _qq_tea_decrypt_block(block: bytes, key: bytes) -> bytes:
    v0, v1 = struct.unpack(">II", block)
    k0, k1, k2, k3 = struct.unpack(">IIII", key)
    s = (TEA_DELTA * 16) & 0xFFFFFFFF
    for _ in range(16):
        v1 = (v1 - (((v0 << 4) + k2) ^ (v0 + s) ^ ((v0 >> 5) + k3))) & 0xFFFFFFFF
        v0 = (v0 - (((v1 << 4) + k0) ^ (v1 + s) ^ ((v1 >> 5) + k1))) & 0xFFFFFFFF
        s = (s - TEA_DELTA) & 0xFFFFFFFF
    return struct.pack(">II", v0, v1)


def qq_tea_decrypt(data: bytes, key: bytes = MINI_TEA_KEY) -> bytes:
    """Tencent oi_symmetry_decrypt2（16 轮 TEA + CBC 链接，用于 Miniloader manifestv2 与 cfg.ini）。"""
    n = len(data)
    if n < 16 or (n % 8) != 0:
        raise ValueError(f"无效 QQ-TEA 密文长度: {n}")
    out = bytearray(n)
    pre_plain = _qq_tea_decrypt_block(data[:8], key)
    out[:8] = pre_plain
    pre_crypt = data[:8]
    for off in range(8, n, 8):
        blk = data[off : off + 8]
        x = bytes(a ^ b for a, b in zip(blk, pre_plain))
        pre_plain = _qq_tea_decrypt_block(x, key)
        out[off : off + 8] = bytes(a ^ b for a, b in zip(pre_plain, pre_crypt))
        pre_crypt = blk
    pad_len = out[0] & 7
    start = 1 + pad_len + 2
    if n - start < 7 or any(out[n - 7 :]):
        raise ValueError("QQ-TEA 校验失败（Padding 或 7 字节尾零不匹配）")
    return bytes(out[start : n - 7])


@dataclass
class RepoChunkEntry:
    size: int
    compressed_size: int
    checksum: int
    compressed_md5: str
    md5: str
    base_offset: int
    compress_method_id: int  # 0=raw, 1=lzma2, 3=zstd


@dataclass
class RepoFileEntry:
    path: str
    size: int
    attr: int
    flag: int
    md5: str
    chunks: List[RepoChunkEntry]


@dataclass
class RepoVersionResult:
    pc_region: str
    target: str
    game_id: int
    branch_id: int
    region_id: int
    error_code: int
    error_msg: str
    version_id: str = ""
    version_name: str = ""
    build_id: str = ""
    installed_size: int = 0
    cdn_root: str = ""
    manifest_url: str = ""
    manifest_key: str = ""
    cos_repos: List[Dict[str, Any]] = field(default_factory=list)
    cos_access: List[Dict[str, Any]] = field(default_factory=list)


def _repo_post(
    endpoint: str,
    payload: Dict[str, Any],
    api_base: str = PC_REPO_API_BASE,
    referer: str = PC_REPO_REFERER,
    cookie: str = "",
    session: Optional[requests.Session] = None,
    timeout: int = DEFAULT_TIMEOUT,
) -> Dict[str, Any]:
    sess = session or requests.Session()
    hdrs = {
        "Content-Type": "application/json",
        "Accept": "application/json",
        "Referer": referer,
        "Origin": referer.rstrip("/"),
        "User-Agent": "Mozilla/5.0",
    }
    ck = cookie.strip() or os.environ.get("KALEIDORIDER_PC_COOKIE", "").strip()
    if ck:
        hdrs["Cookie"] = ck
    url = f"{api_base.rstrip('/')}/{endpoint.lstrip('/')}"
    r = sess.post(url, json=payload, headers=hdrs, timeout=timeout)
    try:
        data = r.json()
        if isinstance(data, dict):
            return data
    except Exception:
        pass
    r.raise_for_status()
    return {}


def query_repo_region(
    pc_region: str = DEFAULT_PC_REGION,
    game_id: Optional[int] = None,
    cookie: str = "",
    session: Optional[requests.Session] = None,
    timeout: int = DEFAULT_TIMEOUT,
) -> Dict[str, Any]:
    cfg = PC_REPO_ENDPOINTS[pc_region]
    gid = int(game_id if game_id is not None else cfg["game_id"])
    return _repo_post(
        "fleet.repo.game.RepoSVC/GetRegion",
        {"game_id": str(gid), "channel_id": int(cfg.get("channel_id", 1)), "lang_type": "en"},
        api_base=cfg.get("api_base", PC_REPO_API_BASE),
        referer=cfg.get("referer", PC_REPO_REFERER),
        cookie=cookie,
        session=session,
        timeout=timeout,
    )


def query_repo_branch(
    pc_region: str = DEFAULT_PC_REGION,
    region_id: Optional[int] = None,
    game_id: Optional[int] = None,
    cookie: str = "",
    session: Optional[requests.Session] = None,
    timeout: int = DEFAULT_TIMEOUT,
) -> Dict[str, Any]:
    cfg = PC_REPO_ENDPOINTS[pc_region]
    gid = int(game_id if game_id is not None else cfg["game_id"])
    rid = int(region_id if region_id is not None else cfg.get("region_id", 10001))
    return _repo_post(
        "fleet.repo.game.RepoSVC/GetBranch",
        {"game_id": str(gid), "region_id": rid, "channel_id": int(cfg.get("channel_id", 1)), "lang_type": "en"},
        api_base=cfg.get("api_base", PC_REPO_API_BASE),
        referer=cfg.get("referer", PC_REPO_REFERER),
        cookie=cookie,
        session=session,
        timeout=timeout,
    )


def _parse_json_field(val: Any) -> Any:
    if isinstance(val, str) and val.strip():
        try:
            return json.loads(val)
        except Exception:
            return []
    return val if val is not None else []


def query_repo_version(
    pc_region: str = DEFAULT_PC_REGION,
    target: str = "game",
    branch_id: Optional[int] = None,
    region_id: Optional[int] = None,
    game_id: Optional[int] = None,
    cookie: str = "",
    session: Optional[requests.Session] = None,
    timeout: int = DEFAULT_TIMEOUT,
) -> RepoVersionResult:
    cfg = PC_REPO_ENDPOINTS[pc_region]
    gid = int(game_id if game_id is not None else (cfg["launcher_game_id"] if target == "launcher" else cfg["game_id"]))
    bid = int(branch_id if branch_id is not None else cfg.get("branch_id", 1))
    rid = int(region_id if region_id is not None else cfg.get("region_id", 10001))

    rsp = _repo_post(
        "fleet.repo.game.RepoSVC/GetVersion",
        {
            "game_id": str(gid),
            "branch_id": bid,
            "region_id": rid,
            "channel_id": int(cfg.get("channel_id", 1)),
        },
        api_base=cfg.get("api_base", PC_REPO_API_BASE),
        referer=cfg.get("referer", PC_REPO_REFERER),
        cookie=cookie,
        session=session,
        timeout=timeout,
    )
    res_obj = rsp.get("result") or {}
    err_code = int(res_obj.get("error_code", -1))
    err_msg = str(res_obj.get("error_message", ""))
    vi = rsp.get("version_info") or {}
    if not vi:
        return RepoVersionResult(
            pc_region=pc_region,
            target=target,
            game_id=gid,
            branch_id=bid,
            region_id=rid,
            error_code=err_code,
            error_msg=err_msg,
        )

    cos_repos = _parse_json_field(vi.get("cos_repo_files")) or []
    cos_access = _parse_json_field(vi.get("cos_access_info")) or []
    access_by_id = {int(a.get("repository_id", -1)): a for a in cos_access if isinstance(a, dict)}

    cdn_root = ""
    manifest_url = ""
    manifest_key = ""
    if cos_repos and isinstance(cos_repos[0], dict):
        r0 = cos_repos[0]
        cdn_root = str(r0.get("cdn_root", "")).rstrip("/")
        mfiles = r0.get("manifest_files") or []
        if mfiles and isinstance(mfiles[0], dict):
            furl = str(mfiles[0].get("file_url", ""))
            manifest_url = f"{cdn_root}/{furl.lstrip('/')}" if cdn_root and furl else furl
        acc = access_by_id.get(int(r0.get("repository_id", -1))) or (cos_access[0] if cos_access else {})
        if isinstance(acc, dict):
            manifest_key = str(acc.get("manifest_encrytion_key", "") or "")

    return RepoVersionResult(
        pc_region=pc_region,
        target=target,
        game_id=gid,
        branch_id=bid,
        region_id=rid,
        error_code=err_code,
        error_msg=err_msg,
        version_id=str(vi.get("version_id", "")),
        version_name=str(vi.get("version_name", "")),
        build_id=str(vi.get("build_id", "")),
        installed_size=int(vi.get("installed_size") or 0),
        cdn_root=cdn_root,
        manifest_url=manifest_url,
        manifest_key=manifest_key,
        cos_repos=cos_repos,
        cos_access=cos_access,
    )


def parse_repo_manifest(raw: bytes, manifest_key_hex: str = "") -> List[RepoFileEntry]:
    """解密并解析 Level Infinite RepoSVC `manifestv2/*.manifest` 为文件与 Chunk 列表。"""
    dec = qq_tea_decrypt(raw, MINI_TEA_KEY)
    top = _pb_decode_map(dec)
    hdr = _pb_decode_map(_pb_get_bytes(top, 1))
    comp_id = _pb_get_int(hdr, 4, 3)
    body_comp = _pb_get_bytes(top, 2)
    if comp_id == 3:
        repo_raw = zstd.ZstdDecompressor().decompress(body_comp)
    else:
        repo_raw = body_comp

    repo = _pb_decode_map(repo_raw)
    enc_raw = _pb_get_bytes(repo, 12)
    if manifest_key_hex and enc_raw:
        mkey = bytes.fromhex(manifest_key_hex)
        enc_dec = AES.new(mkey, AES.MODE_CFB, iv=b"\x00" * 16, segment_size=128).decrypt(enc_raw)
    else:
        enc_dec = enc_raw
    ef = _pb_decode_map(enc_dec)
    paths = [v.decode("utf-8", "replace").replace("\\", "/") for wt, v in ef.get(1, []) if wt == 2]

    out: List[RepoFileEntry] = []
    file_msgs = [v for wt, v in repo.get(13, []) if wt == 2]
    for idx, fbytes in enumerate(file_msgs):
        fm = _pb_decode_map(fbytes)
        fpath = paths[idx] if idx < len(paths) else f"file_{idx}"
        fsize = _pb_get_int(fm, 1, 0)
        fattr = _pb_get_int(fm, 2, 0)
        fflag = _pb_get_int(fm, 3, 0)
        fmd5 = _pb_get_bytes(fm, 4).hex()

        chunks: List[RepoChunkEntry] = []
        cur_off = 0
        for cwt, cbytes in fm.get(5, []):
            if cwt != 2:
                continue
            cf = _pb_decode_map(cbytes)
            csize = _pb_get_int(cf, 1, 0)
            ccsize = _pb_get_int(cf, 2, csize)
            ccsum = _pb_get_int(cf, 3, 0) & 0xFFFFFFFF
            cmd5_comp = _pb_get_bytes(cf, 4).hex()
            cmd5 = _pb_get_bytes(cf, 5).hex()
            cbase = _pb_get_int(cf, 6, cur_off)
            cmethod = _pb_get_int(cf, 7, 0)
            chunks.append(
                RepoChunkEntry(
                    size=csize,
                    compressed_size=ccsize,
                    checksum=ccsum,
                    compressed_md5=cmd5_comp,
                    md5=cmd5,
                    base_offset=cbase,
                    compress_method_id=cmethod,
                )
            )
            cur_off = cbase + csize

        out.append(
            RepoFileEntry(
                path=fpath,
                size=fsize,
                attr=fattr,
                flag=fflag,
                md5=fmd5,
                chunks=chunks,
            )
        )
    return out


def fetch_repo_files(
    ver_res: RepoVersionResult,
    session: Optional[requests.Session] = None,
    timeout: int = DEFAULT_TIMEOUT,
) -> List[Tuple[str, RepoFileEntry]]:
    """拉取并解析一个 RepoVersionResult 内的全部子仓库文件清单，返回 [(cdn_root, RepoFileEntry), ...]。"""
    sess = session or requests.Session()
    access_by_id = {int(a.get("repository_id", -1)): a for a in ver_res.cos_access if isinstance(a, dict)}
    all_entries: List[Tuple[str, RepoFileEntry]] = []
    for repo in ver_res.cos_repos:
        if not isinstance(repo, dict):
            continue
        cdn = str(repo.get("cdn_root", ver_res.cdn_root)).rstrip("/")
        rid = int(repo.get("repository_id", -1))
        acc = access_by_id.get(rid) or (ver_res.cos_access[0] if ver_res.cos_access else {})
        mkey = str(acc.get("manifest_encrytion_key", ver_res.manifest_key) or "")
        for mf in repo.get("manifest_files") or []:
            furl = str(mf.get("file_url", ""))
            if not furl:
                continue
            murl = f"{cdn}/{furl.lstrip('/')}" if cdn and not furl.startswith("http") else furl
            r = sess.get(murl, timeout=timeout)
            r.raise_for_status()
            for ent in parse_repo_manifest(r.content, mkey):
                all_entries.append((cdn, ent))
    return all_entries
