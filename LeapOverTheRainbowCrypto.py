"""《飞跃虹镜》HybridCLR 商业版 CDPH 加密热更程序集解密与 PE32 还原模块。"""

from __future__ import annotations

import struct

CDPH_MAGIC = b"CDPH"
CDPH_VERIF_PLAINTEXT = b"Hello, HybridCLR"

# 从 libil2cpp.so sub_14A40CC 256 项跳转表提取的完整纯 Python 解密指令表：
# (op_kind, key_index, const1, const2)
#   P = sub_pair, W = swap, X = xor, S = sub, R = ror
CDPH_VM_OPS: tuple[tuple[str, int, int, int], ...] = (
    ('P', 119, 159719620, 773150046), ('W', 94, 2727824503, 548247209), ('X', 169, 773150046, 200), ('P', 200, 548247209, 2832368235),
    ('S', 107, 2115878600, 126), ('R', 130, 2832368235, 5), ('X', 61, 2006221698, 12), ('X', 12, 2531105853, 159),
    ('P', 159, 3989110284, 2165923046), ('P', 230, 2222380191, 1345953809), ('R', 17, 2165923046, 0), ('S', 144, 1345953809, 237),
    ('S', 19, 1043415696, 118), ('R', 138, 586225427, 5), ('S', 37, 3870123402, 172), ('W', 84, 2343900709, 3522190791),
    ('W', 199, 3109564500, 2090033518), ('R', 110, 3522190791, 1), ('X', 121, 2090033518, 88), ('S', 88, 3566711417, 69),
    ('P', 187, 3845303128, 2234209426), ('W', 146, 3357146299, 4040255757), ('P', 13, 2234209426, 146855836), ('R', 156, 4040255757, 7),
    ('S', 239, 146855836, 10), ('W', 246, 2784856047, 2307812833), ('S', 225, 4262888182, 224), ('W', 32, 2307812833, 2202588003),
    ('W', 99, 2186156320, 1218146458), ('P', 154, 2202588003, 3255514357), ('X', 245, 1218146458, 228), ('P', 228, 3255514357, 1547432727),
    ('P', 23, 1391793124, 2974409086), ('W', 126, 1547432727, 816345673), ('R', 73, 2974409086, 0), ('W', 232, 816345673, 4082973451),
    ('S', 11, 2204347368, 94), ('P', 162, 4082973451, 3997112797), ('P', 221, 2598295970, 1172243756), ('S', 44, 3997112797, 193),
    ('X', 63, 1172243756, 6), ('W', 6, 2070757183, 2947833777), ('S', 177, 1349033222, 80), ('P', 176, 2947833777, 2644169651),
    ('W', 179, 4186407856, 3265965994), ('W', 170, 2644169651, 500021189), ('S', 197, 3265965994, 140), ('S', 116, 500021189, 153),
    ('R', 103, 1927072628, 6), ('R', 142, 2952203367, 1), ('P', 25, 3032601998, 763478136), ('W', 120, 3745830425, 808009051),
    ('P', 91, 763478136, 470291122), ('X', 178, 808009051, 173), ('S', 173, 470291122, 68), ('S', 188, 152809133, 113),
    ('W', 143, 1262519996, 3073944342), ('P', 22, 3596810895, 3912267137), ('S', 129, 3073944342, 192), ('X', 64, 3912267137, 3),
    ('W', 3, 2219737664, 550773434), ('W', 186, 3566475267, 1594990229), ('R', 149, 550773434, 4), ('W', 4, 1594990229, 366913975),
    ('R', 183, 1825593092, 6), ('R', 158, 366913975, 1), ('W', 233, 3770957214, 3013470472), ('X', 8, 923917801, 171),
    ('R', 171, 3013470472, 2), ('S', 194, 2454389675, 131), ('W', 125, 1094713282, 1044798540), ('X', 76, 1000089469, 223),
    ('W', 223, 1044798540, 3941575974), ('R', 38, 180074975, 1), ('X', 81, 3941575974, 208), ('X', 208, 4039618385, 83),
    ('R', 83, 1179915472, 2), ('X', 202, 3240206419, 101), ('W', 101, 2354104778, 3687888532), ('R', 148, 774629733, 7),
    ('P', 7, 3687888532, 274340270), ('P', 174, 15715079, 183798201), ('W', 185, 274340270, 1896424856), ('R', 152, 183798201, 3),
    ('X', 251, 1896424856, 210), ('S', 210, 2345635323, 179), ('S', 77, 677355730, 36), ('P', 220, 3493168205, 1049918767),
    ('X', 47, 1402045916, 54), ('X', 54, 1049918767, 33), ('S', 33, 758555446, 160), ('W', 96, 3850308897, 2188405923),
    ('S', 163, 914963296, 38), ('W', 218, 2188405923, 3954284597), ('S', 53, 2610537690, 220), ('P', 36, 3954284597, 1583837271),
    ('X', 87, 840886820, 190), ('W', 190, 1583837271, 2047990153), ('X', 137, 2949409214, 40), ('S', 40, 2047990153, 181),
    ('R', 75, 3696522792, 2), ('P', 226, 1023663179, 832357661), ('W', 29, 3833591266, 1594033004), ('R', 108, 832357661, 7),
    ('S', 127, 1594033004, 186), ('S', 70, 3125429375, 15), ('R', 241, 1492553030, 0), ('X', 240, 446402289, 243),
    ('X', 243, 2938041840, 234), ('R', 234, 233667827, 5), ('X', 5, 1650963434, 180), ('W', 180, 2155326213, 3854735783),
    ('R', 167, 1228665268, 6), ('P', 206, 3854735783, 3218001241), ('P', 89, 3433311694, 391174840), ('P', 184, 3218001241, 3295997595),
    ('R', 155, 391174840, 2), ('S', 242, 3295997595, 19), ('X', 237, 2381971186, 252), ('X', 252, 3133598189, 207),
    ('S', 207, 1673254140, 170), ('R', 86, 947523535, 1), ('X', 193, 4065880918, 128), ('X', 128, 3886167233, 67),
    ('P', 67, 4253435008, 2176055034), ('P', 250, 2135281987, 764617173), ('P', 213, 2176055034, 4058565956), ('W', 68, 764617173, 1757300471),
    ('R', 247, 4058565956, 6), ('P', 222, 1757300471, 63989033), ('S', 41, 631924190, 184), ('S', 72, 63989033, 21),
    ('X', 235, 2131710792, 2), ('P', 2, 2398078187, 2263413437), ('W', 189, 1382464514, 605878924), ('W', 140, 2263413437, 906026783),
    ('R', 31, 605878924, 6), ('W', 102, 906026783, 2019032721), ('R', 145, 918895974, 0), ('P', 16, 2019032721, 1751542163),
    ('R', 147, 4067436304, 2), ('S', 10, 1751542163, 91), ('R', 165, 934768138, 4), ('P', 212, 1549335717, 592934983),
    ('P', 71, 2217114836, 988287470), ('W', 238, 592934983, 704356601), ('S', 249, 988287470, 40), ('P', 216, 704356601, 2810273595),
    ('X', 59, 1004593112, 18), ('S', 18, 2810273595, 115), ('W', 141, 2225024274, 2982638620), ('X', 28, 1098375053, 111),
    ('R', 111, 2982638620, 6), ('P', 118, 1107014255, 2629954657), ('X', 97, 753271670, 160), ('X', 160, 2629954657, 227),
    ('X', 227, 1909300640, 26), ('W', 26, 561792483, 1851669365), ('X', 117, 1877678362, 100), ('P', 100, 1851669365, 197864855),
    ('W', 151, 1865810020, 1571172862), ('X', 254, 197864855, 201), ('X', 201, 1571172862, 104), ('X', 104, 2725609673, 139),
    ('W', 139, 3512107112, 2898022946), ('P', 34, 125222283, 4129861725), ('W', 93, 2898022946, 4254876076), ('P', 172, 4129861725, 1304922559),
    ('S', 191, 4254876076, 122), ('X', 134, 1304922559, 49), ('S', 49, 3030629766, 208), ('R', 48, 2569338417, 3),
    ('S', 51, 47163440, 214), ('W', 42, 418670131, 2373443141), ('X', 69, 3540514858, 244), ('S', 244, 2373443141, 25),
    ('P', 231, 3382204404, 3228419598), ('S', 14, 580282087, 103), ('R', 153, 3228419598, 0), ('W', 248, 966984857, 3864846299),
    ('P', 219, 2923508984, 2551655218), ('W', 50, 3864846299, 3773850925), ('R', 45, 2551655218, 4), ('R', 60, 3773850925, 7),
    ('P', 15, 1740399420, 2535943062), ('X', 150, 4244727055, 1), ('X', 1, 2535943062, 192), ('X', 192, 4127601665, 131),
    ('W', 131, 1608992448, 3607563066), ('X', 58, 595315331, 21), ('P', 21, 3607563066, 3775824772), ('S', 132, 2075845909, 201),
    ('S', 55, 3775824772, 226), ('R', 30, 3262522423, 1), ('W', 105, 2265435678, 3165781384), ('P', 136, 3895012457, 167822891),
    ('P', 43, 3165781384, 1766373442), ('W', 66, 167822891, 1040449021), ('R', 253, 1766373442, 4), ('S', 204, 1040449021, 161),
    ('W', 95, 1334368460, 2530872742), ('S', 166, 4119217247, 47), ('X', 209, 2530872742, 80), ('W', 80, 1344966097, 3422515923),
    ('W', 211, 113604944, 3475067466), ('W', 74, 3422515923, 1669091301), ('R', 229, 3475067466, 4), ('P', 20, 1669091301, 4033308039),
    ('S', 135, 3399058196, 210), ('S', 46, 4033308039, 199), ('S', 57, 3598535214, 232), ('R', 24, 2733439033, 3),
    ('R', 123, 4059683352, 2), ('P', 82, 376402043, 433617613), ('W', 205, 2821323090, 2745344604), ('P', 92, 433617613, 796075951),
    ('X', 175, 2745344604, 182), ('P', 182, 796075951, 680987553), ('R', 161, 2137301942, 0), ('S', 224, 680987553, 221),
    ('W', 35, 3361423328, 4224699738), ('P', 90, 2745982755, 2807111349), ('P', 181, 4224699738, 4068103844), ('X', 164, 2807111349, 215),
    ('P', 215, 4068103844, 3843504702), ('R', 62, 2879859415, 1), ('R', 9, 3843504702, 0), ('X', 168, 722692105, 203),
    ('W', 203, 3735669416, 1372843618), ('X', 98, 3723878091, 157), ('S', 157, 1372843618, 20), ('S', 236, 555932573, 1),
    ('P', 255, 1911209964, 900738502), ('P', 198, 1160056575, 3029380465), ('R', 113, 900738502, 0), ('X', 112, 3029380465, 115),
    ('W', 115, 1490655856, 2597026922), ('X', 106, 2448396147, 133), ('S', 133, 2597026922, 204), ('W', 52, 2987282821, 1035105319),
    ('W', 39, 2888957492, 173973070), ('S', 78, 1035105319, 39), ('W', 217, 173973070, 1049808696), ('R', 56, 3724639193, 3),
    ('X', 27, 1049808696, 114), ('P', 114, 2971734299, 1893212269), ('S', 109, 3902773106, 132), ('R', 124, 1893212269, 7),
    ('S', 79, 2005021052, 42), ('R', 214, 3275291215, 1), ('W', 65, 3353717718, 3752954112), ('X', 0, 2912711489, 195),
    ('P', 195, 3752954112, 4144848762), ('R', 122, 611713987, 5), ('W', 85, 4144848762, 3263265220), ('W', 196, 3335055445, 2319860087),
)


def _vm_decrypt(prog: bytes, key256: bytes, buf: bytearray, start: int = 0, length: int | None = None) -> None:
    n = (len(buf) - start) if length is None else length
    if n <= 0 or not prog:
        return
    ops = CDPH_VM_OPS
    for op in prog:
        kind, k, c1, c2 = ops[op]
        kv = key256[k]
        if kind == "P":
            i1 = c1 % n
            i2 = ((kv + c2) & 0xFFFFFFFF) % n
            v = (buf[start + i2] - 1) & 0xFF
            buf[start + i1] = (buf[start + i1] - v) & 0xFF
            buf[start + i2] = v
        elif kind == "W":
            i1 = c1 % n
            i2 = ((kv + c2) & 0xFFFFFFFF) % n
            buf[start + i1], buf[start + i2] = buf[start + i2], buf[start + i1]
        elif kind == "X":
            buf[start + (c1 % n)] ^= (kv ^ c2) & 0xFF
        elif kind == "S":
            i1 = c1 % n
            buf[start + i1] = (buf[start + i1] - kv + c2) & 0xFF
        elif kind == "R":
            i1 = c1 % n
            r = (kv + c2) & 7
            v = buf[start + i1]
            buf[start + i1] = ((v >> r) | (v << ((8 - r) & 7))) & 0xFF


def _vm_decrypt_blocks(prog: bytes, key256: bytes, buf: bytearray, start: int, length: int, block_size: int) -> None:
    off = 0
    while off < length:
        blen = min(block_size, length - off)
        _vm_decrypt(prog, key256, buf, start + off, blen)
        off += block_size


def decrypt_cdph_dll(raw_bytes: bytes) -> tuple[bytes, bool]:
    """
    解密 HybridCLR CDPH 加密程序集并重建标准 ECMA-335 PE32 .dll：
    - prog[1]: #Strings（256B 分块）
    - prog[2]: #Blob（256B 分块）
    - prog[3]: #US 外层（256B 分块）
    - prog[4]: #US 逐条字符串（16B 分块）
    - prog[5]: #~ 元数据表流（256B 分块）
    - prog[6]: TypeDef 表逐行解密
    - prog[7]: MethodDef IL 方法体逐方法解密（16B 分块）
    若输入已是标准 MZ PE，则原样返回 (raw_bytes, False)。
    """
    if len(raw_bytes) < 0x100 or raw_bytes[:4] != CDPH_MAGIC:
        return raw_bytes, False

    raw = bytearray(raw_bytes)
    ver, mode = struct.unpack_from("<II", raw, 4)
    if ver != 1 or mode > 1:
        raise ValueError(f"不支持的 CDPH 版本/模式: ver={ver}, mode={mode}")

    key256 = bytes(raw[16:272])

    # 1. 读取 8 段字节码程序
    pos = 272
    progs: list[bytes] = []
    for _ in range(8):
        plen = struct.unpack_from("<I", raw, pos)[0]
        pos += 4
        progs.append(bytes(raw[pos : pos + plen]))
        pos = (pos + plen + 3) & ~3

    # 2. 校验 16 字节魔法串 Hello, HybridCLR
    verif = bytearray(raw[pos : pos + 16])
    _vm_decrypt(bytes(255 - i for i in range(256)), key256, verif)
    if bytes(verif) != CDPH_VERIF_PLAINTEXT:
        raise ValueError(f"CDPH 密钥校验失败: 期望 {CDPH_VERIF_PLAINTEXT!r}, 实际 {bytes(verif)!r}")

    ep_tok, meta_rva, meta_sz, sec_cnt = struct.unpack_from("<IIII", raw, pos + 16)
    secs = [struct.unpack_from("<IIII", raw, pos + 32 + i * 16) for i in range(sec_cnt)]
    if not secs:
        raise ValueError("CDPH 未包含有效节区")
    sec0_off, sec0_rsz, sec0_va, _ = secs[0]

    def _rva_to_off(rva: int) -> int:
        for foff, rsz, va, vsz in secs:
            if va <= rva < va + max(rsz, vsz):
                return foff + (rva - va)
        raise ValueError(f"无效 RVA: {hex(rva)}")

    # 3. 解析 BSJB 元数据流
    meta_off = _rva_to_off(meta_rva)
    if raw[meta_off : meta_off + 4] != b"BSJB":
        raise ValueError("CDPH 元数据头不是 BSJB")
    vlen = struct.unpack_from("<I", raw, meta_off + 12)[0]
    spos = meta_off + 16 + vlen
    _, nstreams = struct.unpack_from("<HH", raw, spos)
    spos += 4
    streams: dict[str, tuple[int, int]] = {}
    for _ in range(nstreams):
        soff, ssz = struct.unpack_from("<II", raw, spos)
        spos += 8
        end = raw.index(0, spos)
        sname = raw[spos:end].decode("ascii")
        spos = (end + 4) & ~3
        streams[sname] = (meta_off + soff, ssz)

    # 4. 解密 #Strings (1), #Blob (2), #US 外层 (3), #~ (5)
    for sname, pi in (("#Strings", 1), ("#Blob", 2), ("#US", 3), ("#~", 5)):
        if sname in streams:
            off, sz = streams[sname]
            _vm_decrypt_blocks(progs[pi], key256, raw, off, sz, 256)

    # 5. 解密 #US 内层逐条字符串 (prog[4], 16B 分块)
    if "#US" in streams:
        us_off, us_sz = streams["#US"]
        p = us_off + 1
        us_end = us_off + us_sz
        while p < us_end:
            b0 = raw[p]
            if b0 == 0:
                p += 1
                continue
            if (b0 & 0x80) == 0:
                slen = b0
                p += 1
            elif (b0 & 0xC0) == 0x80:
                if p + 2 > us_end:
                    break
                slen = ((b0 & 0x3F) << 8) | raw[p + 1]
                p += 2
            else:
                if p + 4 > us_end:
                    break
                slen = ((b0 & 0x1F) << 24) | (raw[p + 1] << 16) | (raw[p + 2] << 8) | raw[p + 3]
                p += 4
            if slen > 0 and p + slen <= us_end:
                _vm_decrypt_blocks(progs[4], key256, raw, p, slen, 16)
            p += slen

    # 6. 定位 TypeDef (2) 与 MethodDef (6)，解密 TypeDef 逐行 (prog[6]) 与 IL 方法体 (prog[7])
    if "#~" in streams:
        t_off, _ = streams["#~"]
        heap_sizes = raw[t_off + 6]
        valid_mask = struct.unpack_from("<Q", raw, t_off + 8)[0]
        row_counts: dict[int, int] = {}
        p = t_off + 24
        for tid in range(64):
            if (valid_mask >> tid) & 1:
                row_counts[tid] = struct.unpack_from("<I", raw, p)[0]
                p += 4

        str_sz = 4 if (heap_sizes & 1) else 2
        guid_sz = 4 if (heap_sizes & 2) else 2
        blob_sz = 4 if (heap_sizes & 4) else 2

        def _idx_sz(tid: int) -> int:
            return 4 if row_counts.get(tid, 0) >= 65536 else 2

        def _coded_sz(tids: list[int], bits: int) -> int:
            mx = max((row_counts.get(t, 0) for t in tids), default=0)
            return 4 if mx >= (1 << (16 - bits)) else 2

        row_sizes = {
            0: 2 + str_sz + guid_sz * 3,
            1: _coded_sz([0, 26, 35, 1], 2) + str_sz * 2,
            2: 4 + str_sz * 2 + _coded_sz([2, 1, 27], 2) + _idx_sz(4) + _idx_sz(6),
            3: _idx_sz(4),
            4: 2 + str_sz + blob_sz,
            5: _idx_sz(6),
            6: 4 + 2 + 2 + str_sz + blob_sz + _idx_sz(8),
        }

        for tid in range(2):
            p += row_counts.get(tid, 0) * row_sizes[tid]
        td_off = p
        td_cnt = row_counts.get(2, 0)
        td_rsz = row_sizes[2]
        for i in range(td_cnt):
            _vm_decrypt(progs[6], key256, raw, td_off + i * td_rsz, td_rsz)

        for tid in range(2, 6):
            p += row_counts.get(tid, 0) * row_sizes[tid]
        md_off = p
        md_cnt = row_counts.get(6, 0)
        md_rsz = row_sizes[6]

        seen_rvas: set[int] = set()
        for i in range(md_cnt):
            rva = struct.unpack_from("<I", raw, md_off + i * md_rsz)[0]
            if rva == 0 or rva in seen_rvas:
                continue
            seen_rvas.add(rva)
            foff = _rva_to_off(rva)
            hdr0 = raw[foff]
            if (hdr0 & 3) == 2:
                code_sz = hdr0 >> 2
                code_off = foff + 1
            elif (hdr0 & 3) == 3:
                hdr_sz = (raw[foff + 1] >> 4) * 4
                code_sz = struct.unpack_from("<I", raw, foff + 4)[0]
                code_off = foff + hdr_sz
            else:
                continue
            if code_sz > 0 and code_off + code_sz <= len(raw):
                _vm_decrypt_blocks(progs[7], key256, raw, code_off, code_sz, 16)

    # 7. 重建最小合法 PE32 DLL（SectionAlignment = FileAlignment = 0x200，所有原 RVA 保持 1:1 不变）
    sec_data = bytes(raw[sec0_off : sec0_off + sec0_rsz])
    pad_before = sec0_va - 0x200
    if pad_before < 0x48:
        raise ValueError(f"节区起始 RVA 过小，无法放置 CLR 头: {hex(sec0_va)}")

    text_unaligned = bytearray(pad_before) + sec_data
    struct.pack_into("<IHHIIII", text_unaligned, 0, 72, 2, 5, meta_rva, meta_sz, 1, ep_tok)
    text_raw_sz = (len(text_unaligned) + 0x1FF) & ~0x1FF
    text_raw = bytes(text_unaligned) + b"\x00" * (text_raw_sz - len(text_unaligned))
    size_of_image = 0x200 + text_raw_sz

    pe_hdr = bytearray(0x200)
    pe_hdr[0:2] = b"MZ"
    struct.pack_into("<I", pe_hdr, 0x3C, 0x80)
    pe_hdr[0x80:0x84] = b"PE\x00\x00"
    struct.pack_into("<HHIIIHH", pe_hdr, 0x84, 0x014C, 1, 0, 0, 0, 0xE0, 0x2102)
    struct.pack_into(
        "<HBBIIIIIIIIIHHHHHHIIIIHHIIIIII",
        pe_hdr,
        0x98,
        0x010B, 48, 0, text_raw_sz, 0, 0, 0, 0x200, 0x200,
        0x10000000, 0x200, 0x200, 4, 0, 0, 0, 4, 0, 0,
        size_of_image, 0x200, 0, 3, 0x8540, 0x100000, 0x1000, 0x100000, 0x1000, 0, 16,
    )
    struct.pack_into("<II", pe_hdr, 0x168, 0x200, 72)
    pe_hdr[0x178:0x180] = b".text\x00\x00\x00"
    struct.pack_into(
        "<IIIIIIHHI",
        pe_hdr,
        0x180,
        len(text_unaligned), 0x200, text_raw_sz, 0x200, 0, 0, 0, 0, 0x60000020,
    )

    return bytes(pe_hdr) + text_raw, True
