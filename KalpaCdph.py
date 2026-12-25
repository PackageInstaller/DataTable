from __future__ import annotations

import shutil
import struct
import subprocess
import time
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from KalpaCommon import (
    DLL_DIR,
    HOTFIX_CSHARP_SUBDIR,
    HOTFIX_DLL_SUBDIR,
    HOTFIX_STATE_FILE,
    console,
    file_md5,
    load_json_file,
    save_json_file,
)

import KalpaObfuz


def _u32(x: int) -> int:
    return x & 0xFFFFFFFF


# ===========================================================================
# 256 操作码规格表（与 libil2cpp.so sub_2DA4E24 经 Unicorn 全量交叉校验 0/256 差异）
# ===========================================================================

# XOR: b[idx % n] ^= key[k] ^ xc
_OP_XOR: Dict[int, Tuple[int, int, int]] = {
    0x01: (0xF93AC97B, 82, 0xCD), 0x06: (0x81D328B6, 161, 0xE0),
    0x07: (0x0B9F7CA1, 224, 35), 0x09: (0x48E05823, 90, 0xB5),
    0x0A: (0xC557E25A, 181, 0xA4), 0x0C: (0xFCCB13A4, 215, 0x3E),
    0x0D: (0x35E8F3D7, 62, 9), 0x13: (0xA4F03C9D, 236, 0xFF),
    0x19: (0x1980C873, 106, 0x85), 0x1C: (0xDDACFB34, 39, 78),
    0x24: (0xC6B04E7C, 79, 0xD6), 0x25: (0x6C62A34F, 214, 65),
    0x2E: (0x62839B5E, 169, 0xC8), 0x2F: (0x9FFAC4A9, 200, 107),
    0x3D: (0x1F551BC7, 110, 121), 0x43: (0x9142770D, 156, 0xEF),
    0x44: (0x5925AD9C, 239, 0xF6), 0x46: (0x709208F6, 225, 0x20),
    0x49: (0x5B49B163, 154, 0xF5), 0x4B: (0x3C4302F5, 228, 23),
    0x4E: (0x54CF277E, 73, 0xE8), 0x4F: (0x7EB0A049, 232, 11),
    0x51: (0x4C56D90B, 162, 0xDD), 0x52: (0xB7E9FFA2, 221, 44),
    0x53: (0xFF35A7DD, 44, 0x3F), 0x58: (0x7596B9B0, 179, 0xAA),
    0x63: (0xAA77BCAD, 188, 0x8F), 0x65: (0xB04F788F, 22, 0x81),
    0x69: (0x31C7F603, 186, 0x95), 0x6E: (0x90E0839E, 233, 8),
    0x6F: (0x7B550BE9, 8, 0xAB), 0x7B: (0x3C643765, 148, 7),
    0x81: (0xB635ABFB, 210, 77), 0x86: (0xA3A02936, 33, 0x60),
    0x8B: (0x42FF6635, 36, 87), 0x8E: (0xC9FFAFBE, 137, 40),
    0x99: (0xE77DDAF3, 234, 5), 0x9E: (0xEAF2F3CE, 89, 0xB8),
    0x9F: (0xA37A7B59, 184, 0x9B), 0xA0: (0x1085D0B8, 155, 0xF2),
    0xA9: (0x015FAF43, 250, 0xD5), 0xAA: (0x745E5CFA, 213, 0x44),
    0xAD: (0xCA4D84F7, 222, 41), 0xAE: (0xC774ABDE, 41, 72),
    0xB2: (0x7346E202, 189, 0x8C), 0xB5: (0xF4E4DD1F, 102, 0x91),
    0xB6: (0x83914366, 145, 0x10), 0xB8: (0x700C5D10, 147, 10),
    0xBC: (0xDD7392D4, 71, 0xEE), 0xC1: (0xD00D7D3B, 18, 0x8D),
    0xC3: (0x2294ED8D, 28, 111), 0xC5: (0xC1B1306F, 118, 97),
    0xCB: (0xE0C20975, 100, 0x97), 0xCC: (0x04C29664, 151, 0xFE),
    0xD2: (0xF9E37822, 93, 0xAC), 0xD4: (0x036C97AC, 191, 0x86),
    0xD8: (0x9E9ADE30, 51, 42), 0xDC: (0x5FC46DF4, 231, 0x0E),
    0xE0: (0xE3142AF8, 219, 50), 0xE1: (0x333BFDDB, 50, 45),
    0xE5: (0xEAF9E30F, 150, 1), 0xE6: (0x48B5F196, 1, 0xC0),
    0xE7: (0x4EF2A201, 192, 0x83), 0xF7: (0x0E147BD1, 80, 0xD3),
}

# ADD: b[idx % n] = (b[idx % n] + delta - key[k]) & 0xFF
_OP_ADD: Dict[int, Tuple[int, int, int]] = {
    0x03: (0x4B269BCD, 92, 81), 0x04: (0x337C3F5C, 175, 74),
    0x15: (0xD2C577FF, 198, -113), 0x17: (0x35DC5E71, 112, -115),
    0x1D: (0x4B757D27, 78, 39), 0x1E: (0xCA79834E, 217, -56),
    0x1F: (0x7184CCD9, 56, -27), 0x21: (0xF5A6EA1B, 114, -109),
    0x26: (0xD84CB0D6, 65, 0), 0x2B: (0x35E32955, 196, -119),
    0x2D: (0x189A8A77, 94, 87), 0x37: (0x06018E11, 144, -19),
    0x38: (0x02117890, 19, 118), 0x39: (0x07A87513, 138, -37),
    0x3B: (0x9C576425, 84, 57), 0x42: (0x3862FA92, 13, 100),
    0x47: (0x93B3DBE1, 32, -99), 0x4C: (0x2105A9E4, 23, -126),
    0x50: (0x4F8321E8, 11, 94), 0x55: (0x05C83D3F, 6, 79),
    0x5C: (0x3E8CE174, 103, 114), 0x62: (0x1846B8B2, 173, 68),
    0x64: (0x04E45CBC, 143, -22), 0x6C: (0xF27FED04, 183, 98),
    0x6D: (0xEAA7E7B7, 158, 23), 0x7A: (0x95F0AFCA, 101, 108),
    0x7C: (0x8FDFCC94, 7, 82), 0x7D: (0x289A8907, 174, 71),
    0x80: (0x0AAF1B98, 251, 46), 0x85: (0x7443FB2F, 54, -33),
    0x87: (0x1BDA7B21, 96, 93), 0x89: (0xD8574AA3, 218, -53),
    0x8D: (0xD3D3AE57, 190, 119), 0x90: (0x8491EC28, 75, 30),
    0x91: (0xF9A37A4B, 226, -29), 0x96: (0x40CB9346, 241, 16),
    0xA2: (0xFCC6A4F2, 237, 4), 0xA4: (0xD45DAAFC, 207, -86),
    0xBD: (0xD3483647, 238, 7), 0xC0: (0x7E24D5D8, 59, -18),
    0xC2: (0x9CF2D312, 141, -28), 0xC9: (0xC34923E3, 26, -117),
    0xCF: (0x3669AEC9, 104, 117), 0xD7: (0xFAF3EC31, 48, -51),
    0xDB: (0x3C512C45, 244, 25), 0xE4: (0x155C393C, 15, 106),
    0xEA: (0x08FF713A, 21, 124), 0xED: (0xDECB6237, 30, -105),
    0xF4: (0x3D582ECC, 95, 90), 0xF9: (0xC9E8D0D3, 74, 27),
    0xFD: (0xD69E2387, 46, -57),
}

# ROR: (const_idx, key_idx, rshift_add)  -> ror(b[idx], (key[k] + rshift_add) & 7)
_OP_ROR: Dict[int, Tuple[int, int, int]] = {
    # +4
    0x02: (241954386, 205, 4), 0x1A: (1111216490, 133, 4),
    0x22: (867306610, 109, 4), 0x4A: (_u32(-1785669990), 245, 4),
    0x82: (589645522, 77, 4), 0x8A: (_u32(-2032334118), 53, 4),
    0xCA: (_u32(-1887666406), 117, 4), 0xFA: (_u32(-329435062), 229, 4),
    # -1 (+7)
    0x0B: (_u32(-1353916491), 164, 7), 0x93: (862540573, 108, 7),
    0xBB: (640109221, 212, 7), 0xD3: (_u32(-422887843), 172, 7),
    0xEB: (317305621, 132, 7), 0xF3: (89230333, 204, 7),
    # +6
    0x34: (35279884, 159, 6), 0x94: (1498765676, 127, 6),
    0xEC: (_u32(-197518972), 55, 6), 0xFC: (0x8F249914, 135, 6),
    # +2
    0x40: (2084217176, 187, 2), 0x98: (1208757232, 243, 2),
    0xC8: (_u32(-1689168992), 227, 2), 0xE8: (1817836736, 131, 2),
    0xF8: (0xBA3FAF50, 211, 2),
    # +3
    0x57: (_u32(-1944629839), 176, 3), 0x5F: (_u32(-679836647), 120, 3),
    0x77: (1262853457, 208, 3), 0xB7: (_u32(-712250223), 16, 3),
    0xC7: (_u32(-581739935), 160, 3),
    # +5
    0x29: (108297411, 122, 5), 0x31: (0xC539206B, 130, 5),
    0x41: (39459515, 146, 5), 0x61: (12344155, 178, 5),
    0xD1: (0xB5BC5B8B, 34, 5),
    # +1
    0x4D: (467808535, 126, 1), 0x9D: (2077251495, 206, 1),
    0xCD: (1694329751, 254, 1), 0xDD: (1474962663, 14, 1),
    # +0
    0x36: (_u32(-1962319130), 17, 0), 0xBE: (1468913646, 249, 0),
    0xD6: (870761350, 49, 0), 0xDE: (_u32(-1729459186), 153, 0),
    0xEE: (_u32(-1870654434), 105, 0), 0xF6: (_u32(-703327322), 209, 0),
}

# DECMOVE: idx1 = c17 % n; idx2 = (key[k] + c18) % n; v = (b[idx2]-1)&0xFF; b[idx1]=(b[idx1]-v)&0xFF; b[idx2]=v
_OP_DEC: Dict[int, Tuple[int, int, int]] = {
    0x05: (182, 614092975, 195001505), 0x0E: (9, 448126782, _u32(-1606051928)),
    0x0F: (168, _u32(-1660192503), 1654028235), 0x11: (98, 1654028235, _u32(-1527759715)),
    0x12: (157, 932586338, _u32(-1756979988)), 0x14: (255, _u32(-1756979988), 1672671942),
    0x16: (113, 1672671942, 49973104), 0x1B: (52, _u32(-1856941435), 1265990951),
    0x27: (0, _u32(-390372287), 108297411), 0x2C: (119, 829863620, 1652792158),
    0x30: (107, 174994632, 1045997954), 0x33: (12, _u32(-827774403), _u32(-196160865)),
    0x35: (230, _u32(-196160865), 100765201), 0x3A: (37, 125782922, _u32(-1909897644)),
    0x45: (246, _u32(-5831185), _u32(-1816929311)), 0x54: (63, 984832812, _u32(-691035386)),
    0x5A: (197, 1965266346, 1049420148), 0x5B: (116, _u32(-713357883), 1421789799),
    0x5D: (142, 1421789799, _u32(-679836647)), 0x5E: (25, 249731982, _u32(-1860651400)),
    0x67: (64, _u32(-1380916351), 835188227), 0x6A: (149, 1781565626, _u32(-226497276)),
    0x72: (125, _u32(-1978522174), _u32(-1793478068)), 0x73: (76, _u32(-1522682499), 723105759),
    0x76: (81, 2068689702, 1947355856), 0x7E: (185, 768729006, 179248024),
    0x7F: (152, _u32(-718981191), _u32(-1237996549)), 0x88: (163, 648999264, _u32(-2032334118)),
    0x8C: (87, 1089306660, _u32(-905990210)), 0x8F: (40, _u32(-1676671095), _u32(-106726837)),
    0x92: (29, _u32(-291955742), 1498765676), 0x95: (70, _u32(-1406451073), 179600625),
    0x97: (240, 179600625, _u32(-411182349)), 0x9C: (167, _u32(-1758853196), _u32(-353176626)),
    0xA8: (67, 1570437760, 1952341242), 0xAB: (68, _u32(-894701611), _u32(-900889353)),
    0xAF: (72, _u32(-1425435863), _u32(-224238869)), 0xB0: (235, 1134283080, 1934025218),
    0xB1: (2, _u32(-224238869), 543195325), 0xB4: (31, _u32(-1016180596), _u32(-2087632026)),
    0xB9: (10, 266979219, 640109221), 0xBA: (165, 1076188170, _u32(-579628332)),
    0xBF: (216, 782388985, _u32(-804422341)), 0xCE: (201, 1686599678, 2075260520),
    0xD0: (139, 2075260520, _u32(-102533086)), 0xD5: (134, _u32(-1792112705), _u32(-84677583)),
    0xD9: (42, _u32(-504708045), 1011952709), 0xDF: (248, 650424985, 859569627),
    0xE9: (58, _u32(-1736726397), 317305621), 0xEF: (136, _u32(-1873257879), 1717134379),
    0xF5: (166, 1089487455, 236223441),
}

# SWAP: idx1 = c21 % n; idx2 = (key[k] + c22) % n; swap(b[idx1], b[idx2])
_OP_SW: Dict[int, Tuple[int, int, int]] = {
    0x08: (35, _u32(-1337594656), _u32(-984096166)), 0x10: (203, _u32(-1606051928), 932586338),
    0x18: (115, 49973104, 1111216490), 0x20: (27, 1485626424, 867306610),
    0x23: (124, _u32(-709574291), 1818403663), 0x28: (195, 962115072, 1412822138),
    0x2A: (85, 1412822138, 829863620), 0x32: (61, 1045997954, 35279884),
    0x3C: (199, _u32(-1909897644), _u32(-1864554642)), 0x3E: (121, _u32(-1864554642), 2084217176),
    0x3F: (88, _u32(-2108530567), 39459515), 0x48: (99, _u32(-1625960672), _u32(-1785669990)),
    0x56: (177, _u32(-691035386), 1972812208), 0x59: (170, _u32(-708496973), _u32(-713357883)),
    0x60: (91, _u32(-1860651400), 407287986), 0x66: (129, 1961570582, _u32(-1643825088)),
    0x68: (3, _u32(-1643825088), 1781565626), 0x6B: (4, 1075080341, _u32(-358094921)),
    0x70: (171, 1225547528, _u32(-1978522174)), 0x71: (194, _u32(-1957191253), _u32(-1522682499)),
    0x74: (223, _u32(-1793478068), 2068689702), 0x75: (38, 723105759, 1262853457),
    0x78: (83, 1947355856, _u32(-1779388470)), 0x79: (202, 1614741075, 1013200741),
    0x83: (220, 1375507021, 1950612271), 0x84: (47, _u32(-671851556), _u32(-1549784778)),
    0x9A: (5, 1219402218, _u32(-1758853196)), 0x9B: (180, 1421539589, 2077251495),
    0xA1: (242, _u32(-869397349), _u32(-1132922899)), 0xA3: (252, _u32(-1132922899), 1701613007),
    0xA5: (86, 1701613007, 123249345), 0xA6: (193, 1324937558, 1570437760),
    0xA7: (128, 123249345, 23048003), 0xAC: (247, 458646340, _u32(-948655138)),
    0xB3: (140, 543195325, _u32(-186327777)), 0xC4: (111, _u32(-265795044), 1564313974),
    0xC6: (97, 1564313974, _u32(-1689168992)), 0xDA: (69, 52223530, 1606708724),
    0xE2: (45, 1332859186, 358365500), 0xE3: (60, _u32(-1057459411), _u32(-352722161)),
    0xF0: (43, _u32(-698584184), _u32(-1204363710)), 0xF1: (66, 1717134379, 89230333),
    0xF2: (253, _u32(-1204363710), 1029189324), 0xFB: (20, _u32(-1495228955), _u32(-694279289)),
    0xFE: (57, _u32(-397340626), _u32(-2099523560)), 0xFF: (24, 632377, 1260490363),
}

# 预生成 8 种右旋查找表（256 字节 LUT），避免每字节位运算
_ROR_LUTS = tuple(
    bytes((((v >> s) | (v << ((8 - s) & 7))) & 0xFF) for v in range(256))
    for s in range(8)
)

# 预编译后的操作码类型常量
_T_XOR = 0
_T_ADD = 1
_T_ROR = 2
_T_DEC = 3
_T_SW = 4


class CompiledVMProgram:
    """将固定 (prog, key) 预编译为平铺指令元组，并按常见 chunk 长度缓存预取模偏移。"""

    def __init__(self, prog: bytes, key: bytes) -> None:
        raw_ops: List[Tuple[int, int, int]] = []
        default_c2 = _u32(key[123] + 241954386)
        for op in prog:
            if op in _OP_XOR:
                c_idx, k, xc = _OP_XOR[op]
                raw_ops.append((_T_XOR, c_idx, (key[k] ^ xc) & 0xFF))
            elif op in _OP_ADD:
                c_idx, k, delta = _OP_ADD[op]
                raw_ops.append((_T_ADD, c_idx, (delta - key[k]) & 0xFF))
            elif op in _OP_ROR:
                c_idx, k, sh = _OP_ROR[op]
                raw_ops.append((_T_ROR, c_idx, (key[k] + sh) & 7))
            elif op in _OP_DEC:
                k, c1, c2 = _OP_DEC[op]
                raw_ops.append((_T_DEC, c1, _u32(key[k] + c2)))
            elif op in _OP_SW:
                k, c1, c2 = _OP_SW[op]
                raw_ops.append((_T_SW, c1, _u32(key[k] + c2)))
            else:
                raw_ops.append((_T_SW, 0x66876718, default_c2))
        self._raw_ops = tuple(raw_ops)
        self._by_len: Dict[int, Tuple[Tuple[int, int, Any], ...]] = {}

    def _ops_for_len(self, n: int) -> Tuple[Tuple[int, int, Any], ...]:
        cached = self._by_len.get(n)
        if cached is not None:
            return cached
        compiled: List[Tuple[int, int, Any]] = []
        for tag, a, b in self._raw_ops:
            if tag == _T_XOR or tag == _T_ADD:
                compiled.append((tag, a % n, b))
            elif tag == _T_ROR:
                compiled.append((tag, a % n, _ROR_LUTS[b]))
            else:
                compiled.append((tag, a % n, b % n))
        res = tuple(compiled)
        if len(self._by_len) < 64:
            self._by_len[n] = res
        return res

    def run_inplace(self, buf: bytearray) -> bytearray:
        n = len(buf)
        if n == 0:
            return buf
        for tag, i1, arg in self._ops_for_len(n):
            if tag == _T_XOR:
                buf[i1] ^= arg
            elif tag == _T_ADD:
                buf[i1] = (buf[i1] + arg) & 0xFF
            elif tag == _T_ROR:
                buf[i1] = arg[buf[i1]]
            elif tag == _T_DEC:
                v = (buf[arg] - 1) & 0xFF
                buf[i1] = (buf[i1] - v) & 0xFF
                buf[arg] = v
            else:
                buf[i1], buf[arg] = buf[arg], buf[i1]
        return buf

    def decrypt_chunked(self, data: bytes, chunk: int = 0x100) -> bytes:
        n_total = len(data)
        if n_total == 0:
            return b""
        buf = bytearray(data)
        full_ops = self._ops_for_len(chunk) if n_total >= chunk else None
        pos = 0
        while pos + chunk <= n_total:
            seg = buf[pos : pos + chunk]
            for tag, i1, arg in full_ops:
                if tag == _T_XOR:
                    seg[i1] ^= arg
                elif tag == _T_ADD:
                    seg[i1] = (seg[i1] + arg) & 0xFF
                elif tag == _T_ROR:
                    seg[i1] = arg[seg[i1]]
                elif tag == _T_DEC:
                    v = (seg[arg] - 1) & 0xFF
                    seg[i1] = (seg[i1] - v) & 0xFF
                    seg[arg] = v
                else:
                    seg[i1], seg[arg] = seg[arg], seg[i1]
            buf[pos : pos + chunk] = seg
            pos += chunk
        if pos < n_total:
            tail = bytearray(buf[pos:])
            self.run_inplace(tail)
            buf[pos:] = tail
        return bytes(buf)


# ===========================================================================
# CDPH 容器解析与标准 .NET PE/CLI 重建（移植自 Research/rebuild_all_dlls.py）
# ===========================================================================

def parse_cdph_container(raw: bytes) -> Tuple[bytes, List[bytes], int]:
    if raw[:4] != b"CDPH":
        raise ValueError("不是有效的 CDPH 容器")
    key = raw[16:272]
    off = 272
    sections: List[bytes] = []
    for _ in range(8):
        ln = struct.unpack_from("<I", raw, off)[0]
        sections.append(raw[off + 4 : off + 4 + ln])
        off = (off + 4 + ln + 3) & ~3
    return key, sections, off


def _parse_streams(d: bytes, root: int) -> Dict[str, Tuple[int, int]]:
    verlen = struct.unpack_from("<I", d, root + 12)[0]
    p = root + 16 + verlen
    nstreams = struct.unpack_from("<H", d, p + 2)[0]
    p += 4
    streams: Dict[str, Tuple[int, int]] = {}
    for _ in range(nstreams):
        so, ss = struct.unpack_from("<II", d, p)
        p += 8
        ne = d.index(b"\0", p)
        name = d[p:ne].decode("latin1")
        p = (ne + 1 + 3) & ~3
        streams[name] = (root + so, ss)
    return streams


def _parse_til_header(til: bytes):
    valid = struct.unpack_from("<Q", til, 8)[0]
    bits = [i for i in range(64) if (valid >> i) & 1]
    hs = til[6]
    cp = 0x18
    counts: Dict[int, int] = {}
    for b in bits:
        counts[b] = struct.unpack_from("<I", til, cp)[0]
        cp += 4
    return hs, bits, counts, cp


def _simple_index_size(counts: Dict[int, int], table: int) -> int:
    return 2 if counts.get(table, 0) < 0x10000 else 4


def _coded_index_size(counts: Dict[int, int], tag_bits: int, tables: Tuple[int, ...]) -> int:
    limit = 1 << (16 - tag_bits)
    return 2 if max((counts.get(t, 0) for t in tables), default=0) < limit else 4


def _table_row_size(bit: int, counts: Dict[int, int], strsz: int, guidsz: int, blobsz: int) -> int:
    """严格遵循 ECMA-335 II.22 / II.24.2.6 计算各元数据表行字节宽度。"""
    s = lambda t: _simple_index_size(counts, t)  # noqa: E731
    c = lambda tb, ts: _coded_index_size(counts, tb, ts)  # noqa: E731
    tdr = c(2, (2, 1, 27))  # TypeDefOrRef
    hc = c(2, (4, 8, 23))  # HasConstant
    hca = c(5, (6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20, 17, 26, 27, 32, 35, 38, 39, 40, 42, 44, 43))
    hfm = c(1, (4, 8))  # HasFieldMarshal
    hds = c(2, (2, 6, 32))  # HasDeclSecurity
    mrp = c(3, (2, 1, 26, 6, 27))  # MemberRefParent
    hsem = c(1, (20, 23))  # HasSemantics
    mdr = c(1, (6, 10))  # MethodDefOrRef
    mf = c(1, (4, 6))  # MemberForwarded
    imp = c(2, (38, 35, 39))  # Implementation
    cat = c(3, (6, 10))  # CustomAttributeType
    rs = c(2, (0, 26, 35, 1))  # ResolutionScope
    tmd = c(1, (2, 6))  # TypeOrMethodDef

    if bit == 0: return 2 + strsz + guidsz * 3
    if bit == 1: return rs + strsz + strsz
    if bit == 2: return 4 + strsz + strsz + tdr + s(4) + s(6)
    if bit == 3: return s(4)
    if bit == 4: return 2 + strsz + blobsz
    if bit == 5: return s(6)
    if bit == 6: return 4 + 2 + 2 + strsz + blobsz + s(8)
    if bit == 7: return s(8)
    if bit == 8: return 2 + 2 + strsz
    if bit == 9: return s(2) + tdr
    if bit == 10: return mrp + strsz + blobsz
    if bit == 11: return 2 + hc + blobsz
    if bit == 12: return hca + cat + blobsz
    if bit == 13: return hfm + blobsz
    if bit == 14: return 2 + hds + blobsz
    if bit == 15: return 2 + 4 + s(2)
    if bit == 16: return 4 + s(4)
    if bit == 17: return blobsz
    if bit == 18: return s(2) + s(20)
    if bit == 19: return s(20)
    if bit == 20: return 2 + strsz + tdr
    if bit == 21: return s(2) + s(23)
    if bit == 22: return s(23)
    if bit == 23: return 2 + strsz + blobsz
    if bit == 24: return 2 + s(6) + hsem
    if bit == 25: return s(2) + mdr + mdr
    if bit == 26: return strsz
    if bit == 27: return blobsz
    if bit == 28: return 2 + mf + strsz + s(26)
    if bit == 29: return 4 + s(4)
    if bit == 32: return 4 + 2 + 2 + 2 + 2 + 4 + blobsz + strsz + strsz
    if bit == 33: return 4
    if bit == 34: return 12
    if bit == 35: return 2 + 2 + 2 + 2 + 4 + blobsz + strsz + strsz + blobsz
    if bit == 36: return 4 + s(35)
    if bit == 37: return 12 + s(35)
    if bit == 38: return 4 + strsz + blobsz
    if bit == 39: return 4 + 4 + strsz + strsz + imp
    if bit == 40: return 4 + 4 + strsz + imp
    if bit == 41: return s(2) + s(2)
    if bit == 42: return 2 + 2 + tmd + strsz
    if bit == 43: return mdr + blobsz
    if bit == 44: return s(42) + tdr
    raise ValueError(f"unexpected metadata table bit {bit}")


def _table_positions(bits, counts, row_start, strsz, guidsz, blobsz) -> Dict[int, int]:
    pos = row_start
    out: Dict[int, int] = {}
    for b in bits:
        out[b] = pos
        pos += counts[b] * _table_row_size(b, counts, strsz, guidsz, blobsz)
    return out


def _read_string(strs: bytes, off: int) -> str:
    if off <= 0 or off >= len(strs):
        return ""
    e = strs.find(b"\0", off)
    return strs[off:e].decode("utf-8", "replace") if e >= 0 else ""


def _decrypt_us_entries(us: bytes, vm4: CompiledVMProgram) -> bytes:
    buf = bytearray(us)
    if not buf:
        return b""
    i = 1
    while i < len(buf):
        b0 = buf[i]
        if b0 < 0x80:
            ln, ni = b0, i + 1
        elif b0 < 0xC0:
            ln, ni = ((b0 & 0x3F) << 8) | buf[i + 1], i + 2
        else:
            ln = ((b0 & 0x1F) << 24) | (buf[i + 1] << 16) | (buf[i + 2] << 8) | buf[i + 3]
            ni = i + 4
        if ln == 0 or ni + ln > len(buf):
            break
        buf[ni : ni + ln] = vm4.decrypt_chunked(bytes(buf[ni : ni + ln]), 0x10)
        i = ni + ln
    return bytes(buf)


def _locate_typedef_start(til, counts, tpos, row_start, vm6: CompiledVMProgram, strs: bytes):
    strsz = 4 if til[6] & 1 else 2
    guidsz = 4 if til[6] & 2 else 2
    blobsz = 4 if til[6] & 4 else 2
    td_row = _table_row_size(2, counts, strsz, guidsz, blobsz)
    calc = tpos[2]

    for base in range(calc - 0x400, calc + 0x400, 2):
        if base < row_start or base + td_row * 2 > len(til):
            continue
        ok = True
        for i in range(2):
            row = bytearray(til[base + i * td_row : base + (i + 1) * td_row])
            vm6.run_inplace(row)
            flags = struct.unpack_from("<I", row, 0)[0]
            noff = struct.unpack_from("<I" if strsz == 4 else "<H", row, 4)[0]
            if flags > 0x2000000 or not (0 < noff < len(strs)) or strs[noff] == 0:
                ok = False
                break
        if ok:
            return base
    return None


def _build_pe_headers(total_len: int, meta_root: int, meta_size: int) -> bytes:
    hdr = bytearray(0x1000)
    w16 = lambda o, v: struct.pack_into("<H", hdr, o, v)  # noqa: E731
    w32 = lambda o, v: struct.pack_into("<I", hdr, o, v)  # noqa: E731

    hdr[0:2] = b"MZ"
    w32(0x3C, 0x80)
    pe = 0x80
    hdr[pe : pe + 4] = b"PE\0\0"
    coff = pe + 4
    w16(coff + 0, 0x8664)
    w16(coff + 2, 2)
    w16(coff + 16, 0xE0)
    w16(coff + 18, 0x0022)
    o = pe + 4 + 20
    w16(o + 0, 0x10B)
    hdr[o + 2] = 9
    w32(o + 4, 0x200000)
    w32(o + 16, 0x1000)
    w32(o + 20, 0x1000)
    w32(o + 28, 0x18000000)
    w32(o + 32, 0x1000)
    w32(o + 36, 0x200)
    w16(o + 40, 6)
    w16(o + 48, 6)
    w32(o + 56, total_len)
    w32(o + 60, 0x200)
    w16(o + 68, 3)
    w16(o + 70, 0x8160)
    w32(o + 72, 0x100000)
    w32(o + 76, 0x1000)
    w32(o + 80, 0x100000)
    w32(o + 84, 0x1000)
    w32(o + 92, 16)
    dd = o + 96
    w32(dd + 14 * 8 + 0, 0x200)
    w32(dd + 14 * 8 + 4, 0x48)

    sh = o + 0xE0
    hdr[sh : sh + 8] = b".clihdr\0"
    w32(sh + 8, 0x100)
    w32(sh + 12, 0x200)
    w32(sh + 16, 0x100)
    w32(sh + 20, 0x200)
    w32(sh + 36, 0x40000040)
    sh += 40
    hdr[sh : sh + 8] = b".text\0\0\0"
    w32(sh + 8, total_len - 0x1000)
    w32(sh + 12, 0x1000)
    w32(sh + 16, total_len - 0x1000)
    w32(sh + 20, 0x1000)
    w32(sh + 36, 0x60000020)

    cli = 0x200
    w32(cli + 0, 0x48)
    w16(cli + 4, 2)
    w16(cli + 6, 5)
    w32(cli + 8, meta_root + 0x1000)
    w32(cli + 12, meta_size)
    return bytes(hdr)


def rebuild_cdph_dll(cdph_path: Path) -> Tuple[bytes, str]:
    """将 CDPH 加密热更 DLL (如 Assembly-CSharp.dll.bytes) 解密并重建为标准 PE .NET DLL。"""
    d = cdph_path.read_bytes()
    key, sections, off = parse_cdph_container(d)
    meta_root = struct.unpack_from("<I", d, off + 20)[0]
    if d[meta_root : meta_root + 4] != b"BSJB":
        raise ValueError(f"{cdph_path.name}: 未找到 BSJB 元数据根 @{meta_root:#x}")
    streams = _parse_streams(d, meta_root)
    for req in ("#~", "#Strings", "#Blob"):
        if req not in streams:
            raise ValueError(f"{cdph_path.name}: 缺少元数据流 {req}")

    vms = [CompiledVMProgram(sec, key) for sec in sections]

    til_raw = vms[5].decrypt_chunked(d[streams["#~"][0] : streams["#~"][0] + streams["#~"][1]], 0x100)
    strs = vms[1].decrypt_chunked(d[streams["#Strings"][0] : streams["#Strings"][0] + streams["#Strings"][1]], 0x100)
    blob = vms[2].decrypt_chunked(d[streams["#Blob"][0] : streams["#Blob"][0] + streams["#Blob"][1]], 0x100)
    us = None
    if "#US" in streams:
        us_raw = vms[3].decrypt_chunked(d[streams["#US"][0] : streams["#US"][0] + streams["#US"][1]], 0x100)
        us = _decrypt_us_entries(us_raw, vms[4])

    hs, bits, counts, row_start = _parse_til_header(til_raw)
    strsz = 4 if hs & 1 else 2
    guidsz = 4 if hs & 2 else 2
    blobsz = 4 if hs & 4 else 2
    tpos = _table_positions(bits, counts, row_start, strsz, guidsz, blobsz)

    td_real = _locate_typedef_start(til_raw, counts, tpos, row_start, vms[6], strs)
    if td_real is not None:
        delta = td_real - tpos[2]
        if delta:
            for b in list(tpos):
                if b >= 2:
                    tpos[b] += delta

    td_row = _table_row_size(2, counts, strsz, guidsz, blobsz)
    md_row = _table_row_size(6, counts, strsz, guidsz, blobsz)

    # 1. TypeDef 表行解密 (section 6)
    til = bytearray(til_raw)
    td_off = tpos[2]
    vm6 = vms[6]
    for i in range(counts[2]):
        s = td_off + i * td_row
        row = bytearray(til[s : s + td_row])
        vm6.run_inplace(row)
        til[s : s + td_row] = row

    # 2. MethodDef IL 代码逐方法体解密 (section 7)
    md_off = tpos[6]
    rvas = sorted({
        rva
        for i in range(counts[6])
        if (rva := struct.unpack_from("<I", til, md_off + i * md_row)[0])
    })

    img = bytearray(d)
    vm7 = vms[7]
    for idx, rva in enumerate(rvas):
        nxt = rvas[idx + 1] if idx + 1 < len(rvas) else meta_root
        if rva >= nxt or rva >= len(d):
            continue
        h = d[rva]
        kind = h & 3
        if kind == 2:
            cs = h >> 2
            if cs > 0:
                img[rva + 1 : rva + 1 + cs] = vm7.decrypt_chunked(d[rva + 1 : rva + 1 + cs], 0x10)
        elif kind == 3 and rva + 12 <= len(d):
            cs = struct.unpack_from("<I", d, rva + 4)[0]
            if cs > 0:
                img[rva + 12 : rva + 12 + cs] = vm7.decrypt_chunked(d[rva + 12 : rva + 12 + cs], 0x10)

    # 3. 覆盖解密后的元数据流
    for name, data_stream in (("#~", til), ("#Strings", strs), ("#Blob", blob)):
        base, size = streams[name]
        img[base : base + size] = data_stream[:size]
    if us is not None:
        base, size = streams["#US"]
        img[base : base + size] = us[:size]
    if "#GUID" in streams:
        base, size = streams["#GUID"]
        img[base : base + size] = b"\x00" * size

    # 4. 读取模块名
    moff = tpos[0]
    nameoff = struct.unpack_from("<I" if strsz == 4 else "<H", til, moff + 2)[0]
    mod_name = _read_string(strs, nameoff) or (cdph_path.stem + ".dll")

    # 5. MethodDef.Rva (表 6) 与 FieldRVA.Rva (表 29) 统一 += 0x1000（适配重建的 0x1000 .text 偏移）
    til_base = streams["#~"][0]
    for i in range(counts[6]):
        off2 = til_base + md_off + i * md_row
        rva = struct.unpack_from("<I", img, off2)[0]
        if rva:
            struct.pack_into("<I", img, off2, rva + 0x1000)

    if 29 in tpos and counts.get(29, 0) > 0:
        frva_off = tpos[29]
        frva_row = _table_row_size(29, counts, strsz, guidsz, blobsz)
        for i in range(counts[29]):
            off2 = til_base + frva_off + i * frva_row
            rva = struct.unpack_from("<I", img, off2)[0]
            if rva:
                struct.pack_into("<I", img, off2, rva + 0x1000)

    meta_end = max(s_off + s_sz for s_off, s_sz in streams.values())
    meta_size = (meta_end - meta_root + 3) & ~3
    total = 0x1000 + len(img)
    out = bytearray(_build_pe_headers(total, meta_root, meta_size))
    out += img
    return bytes(out), mod_name


def decrypt_and_decompile_hotupdate_dll(
    hotupdate_dll_bytes: Path,
    master_root: Path,
    dll_ref_dir: Optional[Path] = None,
    force: bool = False,
    decompile: bool = True,
    obfuz_deobf: bool = True,
) -> Optional[Path]:
    """
    解密重建 HotUpdate/Default/StandaloneWindows64/Assembly-CSharp.dll.bytes，
    生成 Obfuz 可读版本（参数名修复 + 包装类/接口方法名恢复），并反编译至 MasterData/Assembly-CSharp/。

    原始重建 DLL 保留在 MasterData/HotFix/Assembly-CSharp.dll；
    可读 DLL 为 Assembly-CSharp.readable.dll，恢复名映射为 Assembly-CSharp.readable.names.json。
    obfuz_deobf=False 时退回旧行为：直接反编译原始重建 DLL。
    """
    if not hotupdate_dll_bytes.is_file():
        console.print(f"[yellow]⚠ 未找到热更程序集 {hotupdate_dll_bytes}，跳过反编译[/yellow]")
        return None

    ref_dir = dll_ref_dir if dll_ref_dir is not None else Path(DLL_DIR)
    hotfix_dir = master_root / HOTFIX_DLL_SUBDIR
    csharp_dir = master_root / HOTFIX_CSHARP_SUBDIR
    state_path = master_root / HOTFIX_STATE_FILE
    rebuilt_dll = hotfix_dir / "Assembly-CSharp.dll"
    readable_dll = hotfix_dir / KalpaObfuz.READABLE_DLL_NAME
    names_path = hotfix_dir / KalpaObfuz.RECOVERED_NAMES_NAME

    src_size = hotupdate_dll_bytes.stat().st_size
    src_md5 = file_md5(hotupdate_dll_bytes)
    state = {} if force else load_json_file(state_path)
    prev_obfuz_enabled = bool(state.get("obfuz_enabled", False))

    dll_up_to_date = (
        not force
        and rebuilt_dll.is_file()
        and rebuilt_dll.stat().st_size > 0
        and state.get("source_md5") == src_md5
        and state.get("source_size") == src_size
    )

    if dll_up_to_date:
        console.print(
            f"[green]✓ 热更 DLL 已是最新解密版本:[/green] {rebuilt_dll} "
            f"({rebuilt_dll.stat().st_size / (1024 * 1024):.2f} MB)"
        )
    else:
        console.print(
            f"[bold cyan]正在解密重建热更 DLL:[/bold cyan] {hotupdate_dll_bytes.name} "
            f"({src_size / (1024 * 1024):.2f} MB) ..."
        )
        t0 = time.time()
        data, mod_name = rebuild_cdph_dll(hotupdate_dll_bytes)
        hotfix_dir.mkdir(parents=True, exist_ok=True)
        rebuilt_dll.write_bytes(data)
        console.print(
            f"[bold green]✓ 热更 DLL 解密重建完成[/bold green] ({mod_name}, "
            f"{len(data) / (1024 * 1024):.2f} MB, 耗时 {time.time() - t0:.1f}s) -> {rebuilt_dll}"
        )
        state = {
            "source_file": hotupdate_dll_bytes.name,
            "source_md5": src_md5,
            "source_size": src_size,
            "rebuilt_size": len(data),
            "decompiled": False,
        }
        save_json_file(state_path, state)

    if not decompile:
        return rebuilt_dll

    # Obfuz 参数名修复：生成 readable DLL（不覆盖原始重建 DLL）
    if obfuz_deobf:
        readable_valid = (
            not force
            and readable_dll.is_file()
            and state.get("source_md5") == src_md5
            and state.get("obfuz_enabled") is True
            and state.get("obfuz_version") == KalpaObfuz.DEOBF_VERSION
            and state.get("obfuz_stage") in ("params", "names")
        )
        if not readable_valid:
            t_obf = time.time()
            console.print(
                f"[bold cyan]正在修复 Obfuz 参数名并生成可读 DLL:[/bold cyan] {readable_dll.name} ..."
            )
            stats = KalpaObfuz.deobfuscate_dll(rebuilt_dll, readable_dll, None)
            state.update({
                "obfuz_enabled": True,
                "obfuz_version": KalpaObfuz.DEOBF_VERSION,
                "obfuz_stage": "params",
                "obfuz_names": 0,
                "readable_size": readable_dll.stat().st_size,
            })
            save_json_file(state_path, state)
            console.print(
                f"[bold green]✓ Obfuz 参数名修复完成[/bold green] "
                f"({stats['params_fixed']} 个参数, 耗时 {time.time() - t_obf:.1f}s) -> {readable_dll}"
            )
    ilspy = shutil.which("ilspycmd")
    if not ilspy:
        console.print("[yellow]⚠ 未检测到 ilspycmd，跳过热更 DLL 反编译（已保留解密后 .dll）[/yellow]")
        return rebuilt_dll

    decompiled_ok = (
        not force
        and state.get("source_md5") == src_md5
        and state.get("decompiled")
        and csharp_dir.is_dir()
        and any(csharp_dir.glob("*.csproj"))
        and prev_obfuz_enabled == bool(obfuz_deobf)
        and (
            not obfuz_deobf
            or (
                state.get("obfuz_version") == KalpaObfuz.DEOBF_VERSION
                and state.get("obfuz_stage") == "names"
                and readable_dll.is_file()
            )
        )
    )
    if decompiled_ok:
        console.print(f"[green]✓ 热更 C# 源码已是最新，跳过反编译:[/green] {csharp_dir}")
        return rebuilt_dll

    if obfuz_deobf:
        # 重新反编译时始终从“仅有参数名修复”的 readable DLL 开始，
        # 这样反编译后可以重新从当前版本树恢复方法名。
        if (
            state.get("obfuz_stage") != "params"
            or not readable_dll.is_file()
            or state.get("source_md5") != src_md5
        ):
            stats = KalpaObfuz.deobfuscate_dll(rebuilt_dll, readable_dll, None)
            state.update({
                "obfuz_enabled": True,
                "obfuz_version": KalpaObfuz.DEOBF_VERSION,
                "obfuz_stage": "params",
                "obfuz_names": 0,
                "readable_size": readable_dll.stat().st_size,
            })
            save_json_file(state_path, state)
            console.print(
                f"[cyan]Obfuz 参数名已就绪[/cyan] ({stats['params_fixed']} 个) -> {readable_dll}"
            )
        decompile_src = readable_dll
    else:
        decompile_src = rebuilt_dll

    if csharp_dir.is_dir():
        shutil.rmtree(csharp_dir, ignore_errors=True)
    csharp_dir.mkdir(parents=True, exist_ok=True)
    state["decompiled"] = False
    save_json_file(state_path, state)

    cmd = [ilspy, "-p", "--nested-directories", "--disable-updatecheck"]
    if ref_dir.is_dir():
        cmd.extend(["-r", str(ref_dir)])
        console.print(
            f"[bold cyan]正在调用 ilspycmd 反编译 {decompile_src.name}[/bold cyan] "
            f"(依赖目录: {ref_dir}) -> {csharp_dir} ..."
        )
    else:
        console.print(f"[bold cyan]正在调用 ilspycmd 反编译 {decompile_src.name}[/bold cyan] -> {csharp_dir} ...")
    cmd.extend(["-o", str(csharp_dir), str(decompile_src)])

    t1 = time.time()
    res = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, check=False)
    cs_count = sum(1 for _ in csharp_dir.rglob("*.cs"))
    if res.returncode == 0 or cs_count > 0:
        if obfuz_deobf:
            try:
                recovered = KalpaObfuz.recover_names_from_tree(csharp_dir)
                if recovered.get("count"):
                    collisions = KalpaObfuz.find_name_collisions(readable_dll, recovered.get("names"))
                    if collisions:
                        collision_set = set(collisions)
                        recovered["names"] = {
                            k: v for k, v in recovered["names"].items() if k not in collision_set
                        }
                        recovered["count"] = len(recovered["names"])
                        recovered["skipped_collisions"] = collisions
                        console.print(
                            f"[yellow]⚠ Obfuz 有 {len(collisions)} 个方法名与非方法符号重名，已跳过其回填: "
                            f"{', '.join(collisions[:5])}{' ...' if len(collisions) > 5 else ''}[/yellow]"
                        )
                KalpaObfuz.save_recovered_names(names_path, recovered)
                tree_stats = {"files_changed": 0, "tokens_changed": 0}
                if recovered.get("count"):
                    tree_stats = KalpaObfuz.apply_name_map_to_tree(csharp_dir, recovered)
                    if tree_stats.get("tokens_changed", 0) == 0:
                        raise RuntimeError("恢复名在反编译树中未匹配到 _0024 标识符")
                    KalpaObfuz.deobfuscate_dll(rebuilt_dll, readable_dll, recovered["names"])
                    state["readable_size"] = readable_dll.stat().st_size
                state.update({
                    "obfuz_enabled": True,
                    "obfuz_version": KalpaObfuz.DEOBF_VERSION,
                    "obfuz_stage": "names",
                    "obfuz_names": int(recovered.get("count", 0)),
                    "obfuz_names_file": names_path.name,
                    "obfuz_tree_files": int(tree_stats.get("files_changed", 0)),
                    "obfuz_tree_tokens": int(tree_stats.get("tokens_changed", 0)),
                })
                if recovered.get("count"):
                    console.print(
                        f"[bold green]✓ Obfuz 方法名恢复完成[/bold green] "
                        f"({recovered.get('count')} 个方法名, 树中替换 {tree_stats.get('tokens_changed')} 处/"
                        f"{tree_stats.get('files_changed')} 个文件) -> {names_path.name}"
                    )
                else:
                    console.print("[cyan]Obfuz 方法名恢复: 未找到薄包装委派，仅保留参数名修复[/cyan]")
            except Exception as exc:  # noqa: BLE001
                console.print(
                    f"[yellow]⚠ Obfuz 方法名恢复/回填失败: {exc}；保留已修复参数名的反编译树[/yellow]"
                )
                state["obfuz_stage"] = "params"
                state["obfuz_names"] = 0
        else:
            state["obfuz_enabled"] = False
            state["obfuz_stage"] = "disabled"
            state["obfuz_names"] = 0
        state["decompiled"] = True
        state["cs_files"] = cs_count
        state["ref_dir"] = str(ref_dir) if ref_dir.is_dir() else ""
        save_json_file(state_path, state)
        if res.returncode == 0:
            console.print(
                f"[bold green]★ 热更 C# 源码反编译完成: {cs_count} 个 .cs 文件 "
                f"(耗时 {time.time() - t1:.1f}s) -> {csharp_dir}[/bold green]"
            )
        else:
            console.print(
                f"[yellow]⚠ ilspycmd 存在部分警告 (exit={res.returncode})，已产出 {cs_count} 个 .cs 文件 "
                f"(耗时 {time.time() - t1:.1f}s) -> {csharp_dir}[/yellow]"
            )
    else:
        console.print(f"[red]✗ ilspycmd 反编译失败 (exit={res.returncode}): {res.stderr[:300]}[/red]")

    return rebuilt_dll
