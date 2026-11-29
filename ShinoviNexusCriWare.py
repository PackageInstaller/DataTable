from __future__ import annotations

import struct
from pathlib import Path

try:
    import numpy as np
except ImportError:  # pragma: no cover
    np = None  # type: ignore[assignment]

import ShinoviNexusConfig as C


_CRC16_TABLE: tuple[int, ...] = tuple(
    (
        lambda v: [
            v := (((v << 1) ^ 0x8005) & 0xFFFF if (v & 0x8000) else (v << 1) & 0xFFFF)
            for _ in range(8)
        ][-1]
    )(i << 8)
    for i in range(256)
)


def hca_crc16(data: bytes | bytearray | memoryview) -> int:
    crc = 0
    table = _CRC16_TABLE
    for b in data:
        crc = ((crc << 8) ^ table[(crc >> 8) ^ b]) & 0xFFFF
    return crc



def detect_criware_ext(head: bytes) -> str | None:
    """根据文件头字节识别 CriWare 扩展名（含点号），非 CriWare 返回 None。"""
    if len(head) < 4:
        return None
    magic = head[:4]
    if magic == b"AFS2":
        return ".awb"
    if magic == b"CRID":
        return ".usm"
    if magic == b"@UTF":
        # 解析 @UTF 根表名以区分 .acf 与 .acb
        if len(head) >= 24:
            try:
                _m, _tsz, _u, _rows_off, str_off, _data_off, name_off = struct.unpack_from(
                    ">IIHHIII", head, 0
                )
                start = 8 + str_off + name_off
                if 0 <= start < len(head):
                    end = head.find(b"\x00", start)
                    if end > start:
                        tname = head[start:end].decode("ascii", errors="ignore")
                        if "Acf" in tname or "GlobalAisac" in tname:
                            return ".acf"
            except Exception:  # noqa: BLE001
                pass
        return ".acb"
    return None


def classify_media_category(ext: str) -> str:
    """根据扩展名归类子目录：Bundles / Audio / Video / ''。"""
    e = ext.lower()
    if e == ".bundle":
        return "Bundles"
    if e in (".acb", ".awb", ".acf", ".hca"):
        return "Audio"
    if e == ".usm":
        return "Video"
    return ""



def _init56_create_table(r: int) -> bytes:
    table = bytearray(16)
    mul = ((r & 1) << 3) | 5
    add = (r & 0xE) | 1
    x = (r >> 4) & 0xF
    for i in range(16):
        x = (x * mul + add) & 0xF
        table[i] = x
    return bytes(table)


def build_hca_type56_table(keycode: int, subkey: int = 0) -> bytes:
    """生成 256 字节 HCA Type 56 解密替换表（可直接用于 bytes.translate）。"""
    if subkey:
        keycode = (
            keycode * ((subkey << 16) | ((~subkey + 2) & 0xFFFF))
        ) & 0xFFFFFFFFFFFFFFFF
    k = (keycode - 1) & 0xFFFFFFFFFFFFFFFF
    kc = [(k >> (8 * i)) & 0xFF for i in range(7)]

    seed = [
        kc[1],
        kc[1] ^ kc[6],
        kc[2] ^ kc[3],
        kc[2],
        kc[2] ^ kc[1],
        kc[3] ^ kc[4],
        kc[3],
        kc[3] ^ kc[2],
        kc[4] ^ kc[5],
        kc[4],
        kc[4] ^ kc[3],
        kc[5] ^ kc[6],
        kc[5],
        kc[5] ^ kc[4],
        kc[6] ^ kc[1],
        kc[6],
    ]

    base = bytearray(256)
    base_r = _init56_create_table(kc[0])
    for r in range(16):
        base_c = _init56_create_table(seed[r])
        nb = base_r[r] << 4
        for c in range(16):
            base[r * 16 + c] = nb | base_c[c]

    dec_table = bytearray(256)
    x = 0
    pos = 1
    for _ in range(256):
        x = (x + 17) & 0xFF
        v = base[x]
        if v != 0 and v != 0xFF:
            dec_table[pos] = v
            pos += 1
    dec_table[0] = 0
    dec_table[0xFF] = 0xFF
    return bytes(dec_table)


_HCA_HEADER_TAGS = (
    b"HCA\x00",
    b"fmt\x00",
    b"comp",
    b"dec\x00",
    b"vbr\x00",
    b"ath\x00",
    b"loop",
    b"ciph",
    b"rva\x00",
    b"comm",
    b"pad\x00",
)


def decrypt_hca_bytes(
    hca_data: bytes | bytearray | memoryview,
    keycode: int = C.CRIWARE_DECRYPTER_KEY_INT,
    subkey: int = 0,
    dec_table: bytes | None = None,
) -> tuple[bytes, bool]:
    """解密单条 HCA 音轨。返回 (输出字节, 是否执行了解密)。"""
    if len(hca_data) < 32:
        return bytes(hca_data), False
    # 校验魔数（明文 HCA\0 或掩码 0xC8 0xC3 0xC1 0x00）
    if (hca_data[0] & 0x7F, hca_data[1] & 0x7F, hca_data[2] & 0x7F, hca_data[3] & 0x7F) != (
        0x48,
        0x43,
        0x41,
        0x00,
    ):
        return bytes(hca_data), False

    hdr_size = struct.unpack_from(">H", hca_data, 6)[0]
    if hdr_size < 16 or hdr_size > len(hca_data):
        return bytes(hca_data), False

    unmasked_hdr = bytes(b & 0x7F for b in hca_data[:hdr_size])
    ciph_pos = unmasked_hdr.find(b"ciph")
    if ciph_pos < 0 or ciph_pos + 6 > hdr_size:
        return bytes(hca_data), False

    ciph_type = struct.unpack_from(">H", hca_data, ciph_pos + 4)[0]
    if ciph_type == 0:
        return bytes(hca_data), False
    if ciph_type != 56:
        # 仅处理 Type 56 加密；其他类型保持原样
        return bytes(hca_data), False

    comp_pos = unmasked_hdr.find(b"comp")
    if comp_pos < 0:
        comp_pos = unmasked_hdr.find(b"dec\x00")
    if comp_pos < 0 or comp_pos + 6 > hdr_size:
        return bytes(hca_data), False
    frame_size = struct.unpack_from(">H", hca_data, comp_pos + 4)[0]
    if frame_size <= 2:
        return bytes(hca_data), False

    tbl = dec_table if dec_table is not None else build_hca_type56_table(keycode, subkey)
    buf = bytearray(hca_data)

    # 1. 还原头部块标签掩码并将 ciph 置为 0
    for tag in _HCA_HEADER_TAGS:
        idx = unmasked_hdr.find(tag)
        if idx >= 0:
            buf[idx : idx + 4] = tag
    struct.pack_into(">H", buf, ciph_pos + 4, 0)
    struct.pack_into(">H", buf, hdr_size - 2, hca_crc16(memoryview(buf)[: hdr_size - 2]))

    # 2. 解密所有音频帧并重算每帧末尾 CRC16
    raw_bytes = bytes(hca_data)
    pos = hdr_size
    total_len = len(buf)
    while pos + frame_size <= total_len:
        dec_payload = raw_bytes[pos : pos + frame_size - 2].translate(tbl)
        buf[pos : pos + frame_size - 2] = dec_payload
        struct.pack_into(">H", buf, pos + frame_size - 2, hca_crc16(dec_payload))
        pos += frame_size

    return bytes(buf), True


def decrypt_afs2_bytes(
    awb_data: bytes | bytearray,
    keycode: int = C.CRIWARE_DECRYPTER_KEY_INT,
) -> tuple[bytes, int]:
    """解密 AFS2 (AWB) 容器内所有加密 HCA 音轨。返回 (输出字节, 解密音轨数)。"""
    if len(awb_data) < 16 or awb_data[:4] != b"AFS2":
        return bytes(awb_data), 0

    _ver, off_size, id_size, _unk = struct.unpack_from("<BBBB", awb_data, 4)
    count, align, subkey = struct.unpack_from("<IHH", awb_data, 8)
    if count == 0 or off_size not in (2, 4) or align == 0:
        return bytes(awb_data), 0

    off_table_start = 16 + count * id_size
    off_fmt = "<I" if off_size == 4 else "<H"
    if off_table_start + (count + 1) * off_size > len(awb_data):
        return bytes(awb_data), 0

    offsets = [
        struct.unpack_from(off_fmt, awb_data, off_table_start + i * off_size)[0]
        for i in range(count + 1)
    ]

    dec_table = build_hca_type56_table(keycode, subkey)
    buf = bytearray(awb_data)
    decrypted_tracks = 0

    for i in range(count):
        start = offsets[i]
        rem = start % align
        if rem:
            start += align - rem
        end = offsets[i + 1]
        if start >= end or end > len(buf):
            continue
        track_dec, changed = decrypt_hca_bytes(
            memoryview(buf)[start:end],
            keycode=keycode,
            subkey=subkey,
            dec_table=dec_table,
        )
        if changed:
            buf[start:end] = track_dec
            decrypted_tracks += 1

    # 若全部音轨已解密，同步将 AFS2 头部 subkey 归零
    if decrypted_tracks > 0 and subkey != 0:
        struct.pack_into("<H", buf, 14, 0)

    return bytes(buf), decrypted_tracks


def decrypt_acb_bytes(
    acb_data: bytes | bytearray,
    keycode: int = C.CRIWARE_DECRYPTER_KEY_INT,
) -> tuple[bytes, int]:
    """扫描并解密 .acb (@UTF) 内部可能内嵌的 AFS2 (MemoryAwb) 块。"""
    if len(acb_data) < 32 or acb_data[:4] != b"@UTF":
        return bytes(acb_data), 0

    buf = bytearray(acb_data)
    total_decrypted = 0
    search_pos = 0
    while True:
        idx = buf.find(b"AFS2", search_pos)
        if idx < 0:
            break
        # 校验 AFS2 合法性
        if idx + 16 <= len(buf):
            ver, off_size, id_size, _unk = struct.unpack_from("<BBBB", buf, idx + 4)
            count, align, _subkey = struct.unpack_from("<IHH", buf, idx + 8)
            if ver in (1, 2) and off_size in (2, 4) and id_size in (2, 4) and count > 0 and align > 0:
                off_table_start = idx + 16 + count * id_size
                off_fmt = "<I" if off_size == 4 else "<H"
                if off_table_start + (count + 1) * off_size <= len(buf):
                    afs_end = idx + struct.unpack_from(
                        off_fmt, buf, off_table_start + count * off_size
                    )[0]
                    if afs_end <= len(buf) and afs_end > idx + 16:
                        sub_dec, n = decrypt_afs2_bytes(buf[idx:afs_end], keycode=keycode)
                        if n > 0:
                            buf[idx:afs_end] = sub_dec
                            total_decrypted += n
                        search_pos = afs_end
                        continue
        search_pos = idx + 4

    return bytes(buf), total_decrypted



def _build_usm_video_masks(keycode: int) -> tuple[bytes, bytes]:
    """根据 64 位 CriWare 密钥生成 USM @SFV 32 字节视频掩码 (vmask1, vmask2)。"""
    ck = keycode.to_bytes(8, "little")
    t = bytearray(32)
    t[0x00] = ck[0]
    t[0x01] = ck[1]
    t[0x02] = ck[2]
    t[0x03] = (ck[3] - 0x34) & 0xFF
    t[0x04] = (ck[4] + 0xF9) & 0xFF
    t[0x05] = ck[5] ^ 0x13
    t[0x06] = (ck[6] + 0x61) & 0xFF
    t[0x07] = t[0x00] ^ 0xFF
    t[0x08] = (t[0x01] + t[0x02]) & 0xFF
    t[0x09] = (t[0x01] - t[0x07]) & 0xFF
    t[0x0A] = t[0x02] ^ 0xFF
    t[0x0B] = t[0x01] ^ 0xFF
    t[0x0C] = (t[0x0B] + t[0x09]) & 0xFF
    t[0x0D] = (t[0x08] - t[0x03]) & 0xFF
    t[0x0E] = t[0x0D] ^ 0xFF
    t[0x0F] = (t[0x0A] - t[0x0B]) & 0xFF
    t[0x10] = (t[0x08] - t[0x0F]) & 0xFF
    t[0x11] = t[0x10] ^ t[0x07]
    t[0x12] = t[0x0F] ^ 0xFF
    t[0x13] = t[0x03] ^ 0x10
    t[0x14] = (t[0x04] - 0x32) & 0xFF
    t[0x15] = (t[0x05] + 0xED) & 0xFF
    t[0x16] = t[0x06] ^ 0xF3
    t[0x17] = (t[0x13] - t[0x0F]) & 0xFF
    t[0x18] = (t[0x15] + t[0x07]) & 0xFF
    t[0x19] = (0x21 - t[0x13]) & 0xFF
    t[0x1A] = t[0x14] ^ t[0x17]
    t[0x1B] = (t[0x16] + t[0x16]) & 0xFF
    t[0x1C] = (t[0x17] + 0x44) & 0xFF
    t[0x1D] = (t[0x03] + t[0x04]) & 0xFF
    t[0x1E] = (t[0x05] - t[0x16]) & 0xFF
    t[0x1F] = t[0x1D] ^ t[0x13]
    return bytes(t), bytes(x ^ 0xFF for x in t)


def _decrypt_usm_sfv_payload_inplace(
    buf: bytearray,
    base: int,
    size: int,
    vmask1: bytes,
    vmask2: bytes,
    np_m1: object = None,
    np_m2: object = None,
) -> None:
    """就地解密 @SFV 数据负载 buf[base : base + size]（size >= 0x200），优先使用 numpy 向量化。"""
    if np is not None and np_m1 is not None and np_m2 is not None:
        arr = np.frombuffer(buf, dtype=np.uint8, count=size, offset=base)
        tail = arr[0x100:]
        n_full = len(tail) // 32
        rem = len(tail) % 32
        if n_full > 0:
            rows = tail[: n_full * 32].reshape(n_full, 32)
            np.bitwise_xor.accumulate(rows, axis=0, out=rows)
            rows[0::2] ^= np_m2
            if rem > 0:
                tail[n_full * 32 :] ^= rows[-1, :rem] ^ np_m2[:rem]
        arr[:0x100].reshape(8, 32)[:] ^= np_m1 ^ np.bitwise_xor.accumulate(
            arr[0x100:0x200].reshape(8, 32), axis=0
        )
        return

    m1 = bytearray(vmask1)
    m2 = bytearray(vmask2)
    for j in range(0x100, size):
        idx = base + j
        k_idx = j & 0x1F
        v = buf[idx] ^ m2[k_idx]
        buf[idx] = v
        m2[k_idx] = v ^ vmask2[k_idx]
    for j in range(0x100):
        k_idx = j & 0x1F
        m1[k_idx] ^= buf[base + 0x100 + j]
        buf[base + j] ^= m1[k_idx]


def _is_usm_sfv_plaintext(payload: bytes | bytearray) -> bool:
    """判断 @SFV 首帧数据是否已是明文 MPEG/H264（防止重复解密）。"""
    window = payload[0x40:0x400]
    return (
        b"\x00\x00\x01\xb8" in window
        or b"\x00\x00\x01\x00" in window
        or b"\x00\x00\x01\xb5" in window
    )


def decrypt_usm_file(
    src_path: Path,
    dst_path: Path | None = None,
    keycode: int = C.CRIWARE_DECRYPTER_KEY_INT,
) -> tuple[int, bool]:
    """流式解密 USM (CRID) 文件的 @SFV 视频数据块。返回 (解密块数, 是否修改)。"""
    target = dst_path or src_path
    vmask1, vmask2 = _build_usm_video_masks(keycode)

    # 先快速检查首个 @SFV 数据块，若已是明文则跳过
    with open(src_path, "rb") as fp:
        if fp.read(4) != b"CRID":
            return 0, False
        fp.seek(0)
        while True:
            hdr = fp.read(32)
            if len(hdr) < 32:
                return 0, False
            magic = hdr[:4]
            csz = struct.unpack_from(">I", hdr, 4)[0]
            data_off = struct.unpack_from(">H", hdr, 8)[0]
            pad = struct.unpack_from(">H", hdr, 10)[0]
            dtype = hdr[15] & 3
            if magic == b"@SFV" and dtype == 0:
                payload_len = csz - data_off - pad
                if payload_len >= 0x240:
                    fp.seek(data_off - 24, 1)
                    sample = fp.read(min(0x400, payload_len))
                    if _is_usm_sfv_plaintext(sample):
                        if target != src_path:
                            target.parent.mkdir(parents=True, exist_ok=True)
                            target.write_bytes(src_path.read_bytes())
                        return 0, False
                break
            fp.seek(csz - 24, 1)

    tmp_path = target.with_name(target.name + ".dec.tmp")
    target.parent.mkdir(parents=True, exist_ok=True)
    np_m1 = np.frombuffer(vmask1, dtype=np.uint8) if np is not None else None
    np_m2 = np.frombuffer(vmask2, dtype=np.uint8) if np is not None else None
    dec_chunks = 0

    with open(src_path, "rb") as fin, open(tmp_path, "wb") as fout:
        while True:
            hdr = fin.read(8)
            if len(hdr) < 8:
                if hdr:
                    fout.write(hdr)
                break
            magic = hdr[:4]
            csz = struct.unpack_from(">I", hdr, 4)[0]
            body = fin.read(csz)
            if len(body) < csz:
                fout.write(hdr)
                fout.write(body)
                break

            if magic == b"@SFV" and len(body) >= 24:
                data_off = struct.unpack_from(">H", body, 0)[0]
                pad = struct.unpack_from(">H", body, 2)[0]
                dtype = body[7] & 3
                payload_end = csz - pad
                payload_len = payload_end - data_off
                if dtype == 0 and payload_len >= 0x240:
                    out_body = bytearray(body)
                    _decrypt_usm_sfv_payload_inplace(
                        out_body,
                        base=data_off + 0x40,
                        size=payload_len - 0x40,
                        vmask1=vmask1,
                        vmask2=vmask2,
                        np_m1=np_m1,
                        np_m2=np_m2,
                    )
                    fout.write(hdr)
                    fout.write(out_body)
                    dec_chunks += 1
                    continue

            fout.write(hdr)
            fout.write(body)

    tmp_path.replace(target)
    return dec_chunks, dec_chunks > 0


def decrypt_criware_file_inplace(
    path: Path,
    keycode: int = C.CRIWARE_DECRYPTER_KEY_INT,
) -> tuple[str, int]:
    """按文件魔数就地解密单个 CriWare 文件（.awb / .acb / .usm）。返回 (类型说明, 解密项数)。"""
    with open(path, "rb") as fp:
        head = fp.read(64)
    ext = detect_criware_ext(head)
    if ext == ".awb":
        raw = path.read_bytes()
        dec, n = decrypt_afs2_bytes(raw, keycode=keycode)
        if n > 0:
            tmp = path.with_name(path.name + ".dec.tmp")
            tmp.write_bytes(dec)
            tmp.replace(path)
        return ("awb", n)
    if ext == ".acb":
        raw = path.read_bytes()
        dec, n = decrypt_acb_bytes(raw, keycode=keycode)
        if n > 0:
            tmp = path.with_name(path.name + ".dec.tmp")
            tmp.write_bytes(dec)
            tmp.replace(path)
        return ("acb", n)
    if ext == ".usm":
        n, _changed = decrypt_usm_file(path, path, keycode=keycode)
        return ("usm", n)
    return ("other", 0)
