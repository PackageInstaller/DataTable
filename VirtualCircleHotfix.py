from __future__ import annotations
import os
import struct, sys, tempfile, time
from pathlib import Path
CDPH_TABLE = bytes(range(255, -1, -1))
CDPH_OPS = [(3, 119, 159719620, 773150046, 0), (4, 94, 2727824503, 548247209, 0), (0, 169, 773150046, 200, 0), (3, 200, 548247209, 2832368235, 0), (1, 107, 2115878600, 126, 0), (6, 130, 2832368235, 0, 5), (0, 61, 2006221698, 12, 0), (0, 12, 2531105853, 159, 0), (3, 159, 3989110284, 2165923046, 0), (3, 230, 2222380191, 1345953809, 0), (6, 17, 2165923046, 0, 0), (2, 144, 1345953809, 19, 0), (1, 19, 1043415696, 118, 0), (6, 138, 586225427, 0, 5), (2, 37, 3870123402, 84, 0), (4, 84, 2343900709, 3522190791, 0), (4, 199, 3109564500, 2090033518, 0), (6, 110, 3522190791, 0, 1), (0, 121, 2090033518, 88, 0), (1, 88, 3566711417, 69, 0), (3, 187, 3845303128, 2234209426, 0), (4, 146, 3357146299, 4040255757, 0), (3, 13, 2234209426, 146855836, 0), (6, 156, 4040255757, 0, -1), (1, 239, 146855836, 10, 0), (4, 246, 2784856047, 2307812833, 0), (2, 225, 4262888182, 32, 0), (4, 32, 2307812833, 2202588003, 0), (4, 99, 2186156320, 1218146458, 0), (3, 154, 2202588003, 3255514357, 0), (0, 245, 1218146458, 228, 0), (3, 228, 3255514357, 1547432727, 0), (3, 23, 1391793124, 2974409086, 0), (4, 126, 1547432727, 816345673, 0), (6, 73, 2974409086, 0, 0), (4, 232, 816345673, 4082973451, 0), (1, 11, 2204347368, 94, 0), (3, 162, 4082973451, 3997112797, 0), (3, 221, 2598295970, 1172243756, 0), (2, 44, 3997112797, 63, 0), (0, 63, 1172243756, 6, 0), (4, 6, 2070757183, 2947833777, 0), (1, 177, 1349033222, 80, 0), (3, 176, 2947833777, 2644169651, 0), (4, 179, 4186407856, 3265965994, 0), (4, 170, 2644169651, 500021189, 0), (2, 197, 3265965994, 116, 0), (2, 116, 500021189, 103, 0), (6, 103, 1927072628, 0, 6), (6, 142, 2952203367, 0, 1), (3, 25, 3032601998, 763478136, 0), (4, 120, 3745830425, 808009051, 0), (3, 91, 763478136, 470291122, 0), (0, 178, 808009051, 173, 0), (1, 173, 470291122, 68, 0), (1, 188, 152809133, 113, 0), (4, 143, 1262519996, 3073944342, 0), (3, 22, 3596810895, 3912267137, 0), (2, 129, 3073944342, 64, 0), (0, 64, 3912267137, 3, 0), (4, 3, 2219737664, 550773434, 0), (4, 186, 3566475267, 1594990229, 0), (6, 149, 550773434, 0, 4), (4, 4, 1594990229, 366913975, 0), (6, 183, 1825593092, 0, 6), (6, 158, 366913975, 0, 1), (4, 233, 3770957214, 3013470472, 0), (0, 8, 923917801, 171, 0), (6, 171, 3013470472, 0, 2), (2, 194, 2454389675, 125, 0), (4, 125, 1094713282, 1044798540, 0), (0, 76, 1000089469, 223, 0), (4, 223, 1044798540, 3941575974, 0), (6, 38, 180074975, 0, 1), (0, 81, 3941575974, 208, 0), (0, 208, 4039618385, 83, 0), (6, 83, 1179915472, 0, 2), (0, 202, 3240206419, 101, 0), (4, 101, 2354104778, 3687888532, 0), (6, 148, 774629733, 0, -1), (3, 7, 3687888532, 274340270, 0), (3, 174, 15715079, 183798201, 0), (4, 185, 274340270, 1896424856, 0), (6, 152, 183798201, 0, 3), (0, 251, 1896424856, 210, 0), (2, 210, 2345635323, 77, 0), (1, 77, 677355730, 36, 0), (3, 220, 3493168205, 1049918767, 0), (0, 47, 1402045916, 54, 0), (0, 54, 1049918767, 33, 0), (2, 33, 758555446, 96, 0), (4, 96, 3850308897, 2188405923, 0), (1, 163, 914963296, 38, 0), (4, 218, 2188405923, 3954284597, 0), (2, 53, 2610537690, 36, 0), (3, 36, 3954284597, 1583837271, 0), (0, 87, 840886820, 190, 0), (4, 190, 1583837271, 2047990153, 0), (0, 137, 2949409214, 40, 0), (2, 40, 2047990153, 75, 0), (6, 75, 3696522792, 0, 2), (3, 226, 1023663179, 832357661, 0), (4, 29, 3833591266, 1594033004, 0), (6, 108, 832357661, 0, -1), (2, 127, 1594033004, 70, 0), (1, 70, 3125429375, 15, 0), (6, 241, 1492553030, 0, 0), (0, 240, 446402289, 243, 0), (0, 243, 2938041840, 234, 0), (6, 234, 233667827, 0, 5), (0, 5, 1650963434, 180, 0), (4, 180, 2155326213, 3854735783, 0), (6, 167, 1228665268, 0, 6), (3, 206, 3854735783, 3218001241, 0), (3, 89, 3433311694, 391174840, 0), (3, 184, 3218001241, 3295997595, 0), (6, 155, 391174840, 0, 2), (1, 242, 3295997595, 19, 0), (0, 237, 2381971186, 252, 0), (0, 252, 3133598189, 207, 0), (2, 207, 1673254140, 86, 0), (6, 86, 947523535, 0, 1), (0, 193, 4065880918, 128, 0), (0, 128, 3886167233, 67, 0), (3, 67, 4253435008, 2176055034, 0), (3, 250, 2135281987, 764617173, 0), (3, 213, 2176055034, 4058565956, 0), (4, 68, 764617173, 1757300471, 0), (6, 247, 4058565956, 0, 6), (3, 222, 1757300471, 63989033, 0), (2, 41, 631924190, 72, 0), (1, 72, 63989033, 21, 0), (0, 235, 2131710792, 2, 0), (3, 2, 2398078187, 2263413437, 0), (4, 189, 1382464514, 605878924, 0), (4, 140, 2263413437, 906026783, 0), (6, 31, 605878924, 0, 6), (4, 102, 906026783, 2019032721, 0), (6, 145, 918895974, 0, 0), (3, 16, 2019032721, 1751542163, 0), (6, 147, 4067436304, 0, 2), (1, 10, 1751542163, 91, 0), (6, 165, 934768138, 0, 4), (3, 212, 1549335717, 592934983, 0), (3, 71, 2217114836, 988287470, 0), (4, 238, 592934983, 704356601, 0), (1, 249, 988287470, 40, 0), (3, 216, 704356601, 2810273595, 0), (0, 59, 1004593112, 18, 0), (1, 18, 2810273595, 115, 0), (4, 141, 2225024274, 2982638620, 0), (0, 28, 1098375053, 111, 0), (6, 111, 2982638620, 0, 6), (3, 118, 1107014255, 2629954657, 0), (0, 97, 753271670, 160, 0), (0, 160, 2629954657, 227, 0), (0, 227, 1909300640, 26, 0), (4, 26, 561792483, 1851669365, 0), (0, 117, 1877678362, 100, 0), (3, 100, 1851669365, 197864855, 0), (4, 151, 1865810020, 1571172862, 0), (0, 254, 197864855, 201, 0), (0, 201, 1571172862, 104, 0), (0, 104, 2725609673, 139, 0), (4, 139, 3512107112, 2898022946, 0), (3, 34, 125222283, 4129861725, 0), (4, 93, 2898022946, 4254876076, 0), (3, 172, 4129861725, 1304922559, 0), (1, 191, 4254876076, 122, 0), (0, 134, 1304922559, 49, 0), (2, 49, 3030629766, 48, 0), (6, 48, 2569338417, 0, 3), (2, 51, 47163440, 42, 0), (4, 42, 418670131, 2373443141, 0), (0, 69, 3540514858, 244, 0), (1, 244, 2373443141, 25, 0), (3, 231, 3382204404, 3228419598, 0), (1, 14, 580282087, 103, 0), (6, 153, 3228419598, 0, 0), (4, 248, 966984857, 3864846299, 0), (3, 219, 2923508984, 2551655218, 0), (4, 50, 3864846299, 3773850925, 0), (6, 45, 2551655218, 0, 4), (6, 60, 3773850925, 0, -1), (3, 15, 1740399420, 2535943062, 0), (0, 150, 4244727055, 1, 0), (0, 1, 2535943062, 192, 0), (0, 192, 4127601665, 131, 0), (4, 131, 1608992448, 3607563066, 0), (0, 58, 595315331, 21, 0), (3, 21, 3607563066, 3775824772, 0), (2, 132, 2075845909, 55, 0), (2, 55, 3775824772, 30, 0), (6, 30, 3262522423, 0, 1), (4, 105, 2265435678, 3165781384, 0), (3, 136, 3895012457, 167822891, 0), (3, 43, 3165781384, 1766373442, 0), (4, 66, 167822891, 1040449021, 0), (6, 253, 1766373442, 0, 4), (2, 204, 1040449021, 95, 0), (4, 95, 1334368460, 2530872742, 0), (1, 166, 4119217247, 47, 0), (0, 209, 2530872742, 80, 0), (4, 80, 1344966097, 3422515923, 0), (4, 211, 113604944, 3475067466, 0), (4, 74, 3422515923, 1669091301, 0), (6, 229, 3475067466, 0, 4), (3, 20, 1669091301, 4033308039, 0), (2, 135, 3399058196, 46, 0), (2, 46, 4033308039, 57, 0), (2, 57, 3598535214, 24, 0), (6, 24, 2733439033, 0, 3), (6, 123, 4059683352, 0, 2), (3, 82, 376402043, 433617613, 0), (4, 205, 2821323090, 2745344604, 0), (3, 92, 433617613, 796075951, 0), (0, 175, 2745344604, 182, 0), (3, 182, 796075951, 680987553, 0), (6, 161, 2137301942, 0, 0), (2, 224, 680987553, 35, 0), (4, 35, 3361423328, 4224699738, 0), (3, 90, 2745982755, 2807111349, 0), (3, 181, 4224699738, 4068103844, 0), (0, 164, 2807111349, 215, 0), (3, 215, 4068103844, 3843504702, 0), (6, 62, 2879859415, 0, 1), (6, 9, 3843504702, 0, 0), (0, 168, 722692105, 203, 0), (4, 203, 3735669416, 1372843618, 0), (0, 98, 3723878091, 157, 0), (1, 157, 1372843618, 20, 0), (1, 236, 555932573, 1, 0), (3, 255, 1911209964, 900738502, 0), (3, 198, 1160056575, 3029380465, 0), (6, 113, 900738502, 0, 0), (0, 112, 3029380465, 115, 0), (4, 115, 1490655856, 2597026922, 0), (0, 106, 2448396147, 133, 0), (2, 133, 2597026922, 52, 0), (4, 52, 2987282821, 1035105319, 0), (4, 39, 2888957492, 173973070, 0), (1, 78, 1035105319, 39, 0), (4, 217, 173973070, 1049808696, 0), (6, 56, 3724639193, 0, 3), (0, 27, 1049808696, 114, 0), (3, 114, 2971734299, 1893212269, 0), (2, 109, 3902773106, 124, 0), (6, 124, 1893212269, 0, -1), (1, 79, 2005021052, 42, 0), (6, 214, 3275291215, 0, 1), (5, 65, 3353717718, 3752954112, 0), (0, 0, 2912711489, 195, 0), (3, 195, 3752954112, 4144848762, 0), (6, 122, 611713987, 0, 5), (4, 85, 4144848762, 3263265220, 0), (4, 196, 3335055445, 2319860087, 0)]

class CDPHVM:

    def decrypt_block(self, opcodes: bytes, key: bytes, block: bytes, n: int) -> bytes:
        data = bytearray(block[:n])
        if not opcodes or n <= 0:
            return bytes(data)
        for op in opcodes:
            typ, koff, idx, const, delta = CDPH_OPS[op]
            if typ == 0:
                a = idx % n
                data[a] ^= key[koff] ^ const
            elif typ == 1:
                a = idx % n
                data[a] = data[a] - key[koff] + const & 255
            elif typ == 2:
                a = idx % n
                data[a] = data[a] - key[koff] - const & 255
            elif typ == 3:
                a = (key[koff] + const & 4294967295) % n
                b = idx % n
                v = data[a] - 1 & 255
                data[b] = data[b] - v & 255
                data[a] = v
            elif typ == 4:
                a = (key[koff] + const & 4294967295) % n
                b = idx % n
                data[a], data[b] = (data[b], data[a])
            elif typ == 5:
                a = ((key[koff] | const) & 4294967295) % n
                b = idx % n
                data[a], data[b] = (data[b], data[a])
            else:
                a = idx % n
                v = data[a]
                r = key[koff] + delta & 7
                data[a] = (v >> r | v << 8 - r) & 255 if r else v
        return bytes(data)

    def decrypt_data(self, opcodes: bytes, key: bytes, data: bytes, block_len: int) -> bytes:
        out = bytearray(len(data))
        for off in range(0, len(data), block_len):
            n = min(block_len, len(data) - off)
            out[off:off + n] = self.decrypt_block(opcodes, key, data[off:off + n], n)
        return bytes(out)

def decrypt_dll_bytes(data: bytes) -> bytes:
    from VirtualCircleMemoryPack import build_keystream
    key = int.from_bytes(data[-8:], 'little')
    ks = build_keystream(key)
    return bytes((b ^ ks[i & 127] for i, b in enumerate(data[:-8])))

def parse_cdph_header(image: bytes, vm=None):
    if image[:4] != b'CDPH' or struct.unpack_from('<I', image, 4)[0] != 1:
        raise ValueError('not CDPH v1')
    key = image[16:272]
    pos = 272
    instr = []
    for i in range(8):
        ln = struct.unpack_from('<I', image, pos)[0]
        body = pos + 4
        instr.append(image[body:body + ln])
        pos = body + ln + 3 & ~3
    if vm is None:
        vm = CDPHVM()
    hello = vm.decrypt_block(CDPH_TABLE, key, image[pos:pos + 16], 16)
    if hello != b'Hello, HybridCLR':
        raise ValueError(f'CDPH key check failed: {hello!r}')
    entrypoint = struct.unpack_from('<I', image, pos + 16)[0]
    metadata_rva = struct.unpack_from('<I', image, pos + 20)[0]
    metadata_size = struct.unpack_from('<I', image, pos + 24)[0]
    nsec = struct.unpack_from('<I', image, pos + 28)[0]
    sections = []
    p = pos + 40
    for i in range(nsec):
        rva = struct.unpack_from('<I', image, p - 8)[0]
        file_off = struct.unpack_from('<I', image, p)[0]
        size = struct.unpack_from('<I', image, p + 4)[0]
        sections.append({'rva': rva, 'file_off': file_off, 'size': size, 'va_delta': rva - file_off})
        p += 16
    return {'key': key, 'instructions': instr, 'pos_after_instr': pos, 'entrypoint': entrypoint, 'metadata_rva': metadata_rva, 'metadata_size': metadata_size, 'sections': sections}

def parse_metadata_streams(image: bytes, meta_rva: int, meta_size: int):
    off = meta_rva
    if image[off:off + 4] != b'BSJB':
        raise ValueError(f'metadata magic not BSJB at {off:x}: {image[off:off + 4]!r}')
    major, minor, res, verlen = struct.unpack_from('<HHII', image, off + 4)
    p = off + 16 + verlen
    p = p + 3 & ~3
    flags, nstreams = struct.unpack_from('<HH', image, p)
    p += 4
    streams = {}
    for i in range(nstreams):
        so, ss = struct.unpack_from('<II', image, p)
        p += 8
        end = image.index(b'\x00', p)
        name = image[p:end].decode('utf-8', 'replace')
        p = end + 1 + 3 & ~3
        streams[name] = {'off': off + so, 'size': ss}
    return streams

def read_compressed_uint(buf, pos):
    b0 = buf[pos]
    if b0 & 128 == 0:
        return (b0, pos + 1)
    if b0 & 192 == 128:
        return ((b0 & 63) << 8 | buf[pos + 1], pos + 2)
    if b0 & 224 == 192:
        return ((b0 & 31) << 24 | buf[pos + 1] << 16 | buf[pos + 2] << 8 | buf[pos + 3], pos + 4)
    raise ValueError('bad compressed uint')
CODED = {'TypeDefOrRef': ([2, 1, 27], 2), 'HasConstant': ([4, 8, 23], 2), 'HasCustomAttribute': ([6, 4, 1, 2, 8, 9, 10, 0, 14, 23, 20, 17, 26, 27, 32, 35, 38, 39, 40, 42, 44, 43], 5), 'HasFieldMarshal': ([4, 8], 1), 'HasDeclSecurity': ([2, 6, 32], 2), 'MemberRefParent': ([2, 1, 26, 6, 27], 3), 'HasSemantics': ([20, 23], 1), 'MethodDefOrRef': ([6, 10], 1), 'MemberForwarded': ([4, 6], 1), 'Implementation': ([38, 35, 39], 2), 'CustomAttributeType': ([6, 10], 3), 'ResolutionScope': ([0, 26, 35, 1], 2), 'TypeOrMethodDef': ([2, 6], 1)}
SCHEMAS = {0: [('u2', 'Generation'), ('str', 'Name'), ('guid', 'Mvid'), ('guid', 'EncId'), ('guid', 'EncBaseId')], 1: [('coded', 'ResolutionScope'), ('str', 'Name'), ('str', 'Namespace')], 2: [('u4', 'Flags'), ('str', 'Name'), ('str', 'Namespace'), ('coded', 'TypeDefOrRef'), ('idx', 4, 'FieldList'), ('idx', 6, 'MethodList')], 3: [('idx', 4, 'Field')], 4: [('u2', 'Flags'), ('str', 'Name'), ('blob', 'Signature')], 5: [('idx', 6, 'Method')], 6: [('u4', 'RVA'), ('u2', 'ImplFlags'), ('u2', 'Flags'), ('str', 'Name'), ('blob', 'Signature'), ('idx', 8, 'ParamList')], 7: [('idx', 8, 'Param')], 8: [('u2', 'Flags'), ('u2', 'Sequence'), ('str', 'Name')], 9: [('idx', 2, 'Class'), ('coded', 'TypeDefOrRef', 'Interface')], 10: [('coded', 'MemberRefParent', 'Class'), ('str', 'Name'), ('blob', 'Signature')], 11: [('u2', 'Type'), ('coded', 'HasConstant', 'Parent'), ('blob', 'Value')], 12: [('coded', 'HasCustomAttribute', 'Parent'), ('coded', 'CustomAttributeType', 'Type'), ('blob', 'Value')], 13: [('coded', 'HasFieldMarshal', 'Parent'), ('blob', 'NativeType')], 14: [('u2', 'Action'), ('coded', 'HasDeclSecurity', 'Parent'), ('blob', 'PermissionSet')], 15: [('u2', 'PackingSize'), ('u4', 'ClassSize'), ('idx', 2, 'Parent')], 16: [('u4', 'Offset'), ('idx', 4, 'Field')], 17: [('blob', 'Signature')], 18: [('idx', 2, 'Parent'), ('idx', 20, 'EventList')], 19: [('idx', 20, 'Event')], 20: [('u2', 'Flags'), ('str', 'Name'), ('coded', 'TypeDefOrRef', 'EventType')], 21: [('idx', 2, 'Parent'), ('idx', 23, 'PropertyList')], 22: [('idx', 23, 'Property')], 23: [('u2', 'Flags'), ('str', 'Name'), ('blob', 'Type')], 24: [('u2', 'Semantics'), ('idx', 6, 'Method'), ('coded', 'HasSemantics', 'Association')], 25: [('idx', 2, 'Class'), ('coded', 'MethodDefOrRef', 'MethodBody'), ('coded', 'MethodDefOrRef', 'MethodDeclaration')], 26: [('str', 'Name')], 27: [('blob', 'Signature')], 28: [('u2', 'MappingFlags'), ('coded', 'MemberForwarded', 'MemberForwarded'), ('str', 'ImportName'), ('idx', 26, 'ImportScope')], 29: [('u4', 'RVA'), ('idx', 4, 'Field')], 30: [('u4', 'Token'), ('u4', 'FuncCode')], 31: [('u4', 'Token')], 32: [('u4', 'HashAlgId'), ('u2', 'Major'), ('u2', 'Minor'), ('u2', 'Build'), ('u2', 'Rev'), ('u4', 'Flags'), ('blob', 'PublicKey'), ('str', 'Name'), ('str', 'Culture')], 33: [('u4', 'Processor')], 34: [('u4', 'OSPlatformID'), ('u4', 'OSMajor'), ('u4', 'OSMinor')], 35: [('u2', 'Major'), ('u2', 'Minor'), ('u2', 'Build'), ('u2', 'Rev'), ('u4', 'Flags'), ('blob', 'PublicKeyOrToken'), ('str', 'Name'), ('str', 'Culture'), ('blob', 'HashValue')], 36: [('u4', 'Processor'), ('idx', 35, 'AssemblyRef')], 37: [('u4', 'OSPlatformID'), ('u4', 'OSMajor'), ('u4', 'OSMinor'), ('idx', 35, 'AssemblyRef')], 38: [('u4', 'Flags'), ('str', 'Name'), ('blob', 'HashValue')], 39: [('u4', 'Flags'), ('u4', 'TypeDefId'), ('str', 'TypeName'), ('str', 'TypeNamespace'), ('coded', 'Implementation', 'Implementation')], 40: [('u4', 'Offset'), ('u4', 'Flags'), ('str', 'Name'), ('coded', 'Implementation', 'Implementation')], 41: [('idx', 2, 'NestedClass'), ('idx', 2, 'EnclosingClass')], 42: [('u2', 'Number'), ('u2', 'Flags'), ('coded', 'TypeOrMethodDef', 'Owner'), ('str', 'Name')], 43: [('coded', 'MethodDefOrRef', 'Method'), ('blob', 'Instantiation')], 44: [('idx', 42, 'Owner'), ('coded', 'TypeDefOrRef', 'Constraint')]}

class Meta:

    def __init__(self, tables, strings, blobs, us, header):
        self.t = tables
        self.strings = strings
        self.blobs = blobs
        self.us = us
        self.header = header
        self.valid = struct.unpack_from('<Q', tables, 8)[0]
        self.sorted = struct.unpack_from('<Q', tables, 16)[0]
        self.heaps = tables[6]
        self.string_big = bool(self.heaps & 1)
        self.guid_big = bool(self.heaps & 2)
        self.blob_big = bool(self.heaps & 4)
        self.bits = [i for i in range(64) if self.valid >> i & 1]
        self.counts = {}
        p = 24
        for i in self.bits:
            self.counts[i] = struct.unpack_from('<I', tables, p)[0]
            p += 4
        self.data_start = p
        self.row_sizes = {i: self._row_size(i) for i in self.bits}
        self.offsets = {}
        off = p
        for i in self.bits:
            self.offsets[i] = off
            off += self.row_sizes[i] * self.counts[i]
        self.data_end = off

    def str(self, idx):
        if idx == 0:
            return ''
        end = self.strings.find(b'\x00', idx)
        return self.strings[idx:end].decode('utf-8', 'replace')

    def blob(self, idx):
        n, p = read_compressed_uint(self.blobs, idx)
        return self.blobs[p:p + n]

    def _idx_size(self, table):
        return 4 if self.counts.get(table, 0) >= 65536 else 2

    def _coded_size(self, cname, prefix=None):
        spec = CODED[cname]
        if isinstance(spec[0], list):
            tables, bits = spec
        else:
            tables, bits = spec
        mx = 0
        for tb in tables:
            if tb:
                mx = max(mx, self.counts.get(tb, 0))
        threshold = 1 << 16 - bits
        return 4 if mx >= threshold else 2

    def _row_size(self, t):
        st = 0
        for col in SCHEMAS[t]:
            kind = col[0]
            if kind == 'u2':
                st += 2
            elif kind == 'u4':
                st += 4
            elif kind == 'str':
                st += 4 if self.string_big else 2
            elif kind == 'guid':
                st += 4 if self.guid_big else 2
            elif kind == 'blob':
                st += 4 if self.blob_big else 2
            elif kind == 'idx':
                st += self._idx_size(col[1])
            elif kind == 'coded':
                st += self._coded_size(col[1])
            else:
                raise ValueError(kind)
        return st

    def rows(self, table):
        n = self.counts.get(table, 0)
        size = self.row_sizes.get(table, 0)
        base = self.offsets.get(table, 0)
        out = []
        for r in range(n):
            out.append(self.t[base + r * size:base + (r + 1) * size])
        return out

    def parse_row(self, table, row):
        vals = []
        p = 0
        for col in SCHEMAS[table]:
            kind = col[0]
            if kind == 'u2':
                v = struct.unpack_from('<H', row, p)[0]
                p += 2
            elif kind == 'u4':
                v = struct.unpack_from('<I', row, p)[0]
                p += 4
            elif kind == 'str':
                sz = 4 if self.string_big else 2
                v = struct.unpack_from('<I' if sz == 4 else '<H', row, p)[0]
                p += sz
                v = self.str(v)
            elif kind == 'guid':
                sz = 4 if self.guid_big else 2
                v = struct.unpack_from('<I' if sz == 4 else '<H', row, p)[0]
                p += sz
            elif kind == 'blob':
                sz = 4 if self.blob_big else 2
                v = struct.unpack_from('<I' if sz == 4 else '<H', row, p)[0]
                p += sz
            elif kind == 'idx':
                sz = self._idx_size(col[1])
                v = struct.unpack_from('<I' if sz == 4 else '<H', row, p)[0]
                p += sz
            elif kind == 'coded':
                sz = self._coded_size(col[1])
                v = struct.unpack_from('<I' if sz == 4 else '<H', row, p)[0]
                p += sz
            else:
                raise ValueError(kind)
            vals.append(v)
        return vals

    def decode_coded(self, cname, value):
        tables, bits = CODED[cname]
        tag = value & (1 << bits) - 1
        row = value >> bits
        if cname == 'CustomAttributeType':
            if tag == 2:
                return (6, row)
            if tag == 3:
                return (10, row)
            return (None, row)
        if tag < len(tables):
            return (tables[tag], row)
        return (None, row)

def parse_assembly(asm_path, cache=True, verbose=False):
    asm_path = Path(asm_path)
    stem = asm_path.name
    for suf in ('.dll.bytes', '.bytes'):
        if stem.endswith(suf):
            stem = stem[:-len(suf)]
            break
    cdph_path = OUT / (stem + '.cdph')
    if cdph_path.exists() and cdph_path.stat().st_size > 0:
        cdph = cdph_path.read_bytes()
    else:
        raw = asm_path.read_bytes()
        cdph = decrypt_dll_bytes(raw)
        cdph_path.write_bytes(cdph)
    vm = CDPHVM()
    hdr = parse_cdph_header(cdph, vm=vm)
    streams = parse_metadata_streams(cdph, hdr['metadata_rva'], hdr['metadata_size'])
    key = hdr['key']
    instr = hdr['instructions']
    needed = {'#Strings': (1, 256), '#Blob': (2, 256), '#US': (3, 256), '#~': (5, 256)}
    dec = {}
    for name, (idx, blk) in needed.items():
        if name not in streams:
            continue
        st = streams[name]
        raw = cdph[st['off']:st['off'] + st['size']]
        cpath = OUT / (stem + '.' + name.replace('#', '') + '.dec')
        if cpath.exists() and cpath.stat().st_size == len(raw):
            dec[name] = cpath.read_bytes()
        else:
            d = vm.decrypt_data(instr[idx], key, raw, blk)
            cpath.write_bytes(d)
            dec[name] = d
    meta = Meta(dec.get('#~', b''), dec.get('#Strings', b''), dec.get('#Blob', b''), dec.get('#US', b''), hdr)
    td_rows = []
    if 2 in meta.counts:
        for r in range(meta.counts[2]):
            off = meta.offsets[2] + r * meta.row_sizes[2]
            row = meta.t[off:off + meta.row_sizes[2]]
            row = vm.decrypt_block(instr[6], key, row, meta.row_sizes[2])
            td_rows.append(meta.parse_row(2, row))
    return (meta, td_rows, hdr, vm, key, instr, dec)

def decode_blob_at(meta, idx):
    if idx == 0:
        return b''
    return meta.blob(idx)

def build_schema(meta, td_rows):
    tr_rows = [meta.parse_row(1, r) for r in meta.rows(1)]
    tr_cache = {}

    def tr_full(row1):
        if row1 in tr_cache:
            return tr_cache[row1]
        if row1 < 1 or row1 > len(tr_rows):
            return f'<badTypeRef{row1}>'
        scope, name, ns = tr_rows[row1 - 1]
        st, srow = meta.decode_coded('ResolutionScope', scope) if scope else (None, 0)
        if st == 1 and srow:
            full = tr_full(srow) + '.' + name
        else:
            full = ns + '.' + name if ns else name
        tr_cache[row1] = full
        return full
    tds = []
    for i, vals in enumerate(td_rows, start=1):
        flags, name, ns, ext, flist, mlist = vals
        tds.append({'row': i, 'flags': flags, 'name': name, 'namespace': ns, 'extends': ext, 'field_list': flist, 'method_list': mlist})

    def td_full(td):
        return td['namespace'] + '.' + td['name'] if td['namespace'] else td['name']

    def decode_type_token(coded):
        if not coded:
            return None
        tb, row = meta.decode_coded('TypeDefOrRef', coded)
        if tb == 2:
            if 1 <= row <= len(tds):
                return td_full(tds[row - 1])
            return f'<TypeDef{row}>'
        if tb == 1:
            return tr_full(row)
        if tb == 27:
            return f'<TypeSpec{row}>'
        return f'<tok{tb}:{row}>'
    field_rows = [meta.parse_row(4, r) for r in meta.rows(4)]
    prop_rows = [meta.parse_row(23, r) for r in meta.rows(23)]
    propmap_rows = [meta.parse_row(21, r) for r in meta.rows(21)]
    md_rows = [meta.parse_row(6, r) for r in meta.rows(6)]
    for idx, td in enumerate(tds):
        start = td['field_list'] if td['field_list'] else 1
        end = tds[idx + 1]['field_list'] if idx + 1 < len(tds) and tds[idx + 1]['field_list'] else len(field_rows) + 1
        if end < start:
            end = start
        td['field_ids'] = list(range(start, min(end, len(field_rows) + 1)))
        ms = td['method_list'] if td['method_list'] else 1
        me = tds[idx + 1]['method_list'] if idx + 1 < len(tds) and tds[idx + 1]['method_list'] else len(md_rows) + 1
        if me < ms:
            me = ms
        td['method_ids'] = list(range(ms, min(me, len(md_rows) + 1)))
    method_owner = {}
    for td in tds:
        for mid in td['method_ids']:
            method_owner[mid] = td_full(td)
    prop_owner = {}
    for idx, (parent_row, prop_start) in enumerate(propmap_rows):
        prop_end = propmap_rows[idx + 1][1] if idx + 1 < len(propmap_rows) else len(prop_rows) + 1
        if prop_end < prop_start:
            prop_end = prop_start
        owner = td_full(tds[parent_row - 1]) if 1 <= parent_row <= len(tds) else None
        for pid in range(prop_start, min(prop_end, len(prop_rows) + 1)):
            prop_owner[pid] = owner
    mr_rows = [meta.parse_row(10, r) for r in meta.rows(10)]

    def mr_parent_full(coded):
        if not coded:
            return None
        tb, row = meta.decode_coded('MemberRefParent', coded)
        if tb == 2:
            return td_full(tds[row - 1]) if 1 <= row <= len(tds) else f'<TypeDef{row}>'
        if tb == 1:
            return tr_full(row)
        if tb == 27:
            return f'<TypeSpec{row}>'
        if tb == 26:
            return f'<ModuleRef{row}>'
        if tb == 6:
            return method_owner.get(row, f'<MethodDef{row}>')
        return f'<mrparent{tb}:{row}>'

    def resolve_attr_ctor(coded):
        tb, row = meta.decode_coded('CustomAttributeType', coded)
        if tb == 6:
            if 1 <= row <= len(md_rows):
                m = md_rows[row - 1]
                owner = method_owner.get(row)
                return (owner, m[3])
            return (None, f'<MethodDef{row}>')
        if tb == 10:
            if 1 <= row <= len(mr_rows):
                mr = mr_rows[row - 1]
                return (mr_parent_full(mr[0]), mr[1])
            return (None, f'<MemberRef{row}>')
        return (None, None)
    type_attrs = {}
    field_attrs = {}
    prop_attrs = {}
    ca_rows = [meta.parse_row(12, r) for r in meta.rows(12)]
    for prow, trow, vrow in ca_rows:
        if not trow:
            continue
        owner, aname = resolve_attr_ctor(trow)
        if not aname:
            continue
        blob = decode_blob_at(meta, vrow)
        val = None
        attr_full = owner or aname
        if owner and owner.endswith('MemoryPackOrderAttribute'):
            if len(blob) >= 6 and blob[:2] == b'\x01\x00':
                val = struct.unpack_from('<i', blob, 2)[0]
        info = {'attr': attr_full, 'args': val, 'blob': blob[:32].hex()}
        tb, row = meta.decode_coded('HasCustomAttribute', prow)
        if tb == 2:
            type_attrs.setdefault(row, []).append(info)
        elif tb == 4:
            field_attrs.setdefault(row, []).append(info)
        elif tb == 23:
            prop_attrs.setdefault(row, []).append(info)
    out = []
    for td in tds:
        fields = []
        for fid in td['field_ids']:
            if 1 <= fid <= len(field_rows):
                f = field_rows[fid - 1]
                fields.append({'row': fid, 'flags': f[0], 'name': f[1], 'sig_blob': f[2], 'attrs': field_attrs.get(fid, [])})
        props = [{'row': pid, 'flags': prop_rows[pid - 1][0], 'name': prop_rows[pid - 1][1], 'attrs': prop_attrs.get(pid, [])} for pid in range(1, len(prop_rows) + 1) if prop_owner.get(pid) == td_full(td)]
        out.append({'row': td['row'], 'full_name': td_full(td), 'namespace': td['namespace'], 'name': td['name'], 'flags': td['flags'], 'base': decode_type_token(td['extends']), 'fields': fields, 'properties': props, 'attrs': type_attrs.get(td['row'], [])})
    return out

def extract_assembly_schema(asm_path, dump_json=None):
    meta, td_rows, hdr, vm, key, instr, dec = parse_assembly(asm_path)
    types = build_schema(meta, td_rows)
    result = {'assembly': Path(asm_path).name, 'types': types}
    if dump_json:
        Path(dump_json).write_text(json.dumps(result, ensure_ascii=False, indent=1), encoding='utf-8')
    return result

def _own_serialized_hotfix(t):
    out = []
    for f in t.get('fields', []):
        ords = [a['args'] for a in f.get('attrs', []) if a['attr'].endswith('MemoryPackOrderAttribute')]
        inc = any((a['attr'].endswith('MemoryPackIncludeAttribute') for a in f.get('attrs', [])))
        ign = any((a['attr'].endswith('MemoryPackIgnoreAttribute') for a in f.get('attrs', [])))
        if ign:
            continue
        if ords or inc:
            out.append({'name': f['name'], 'order': ords[0] if ords else None, 'include': inc, 'sig_blob': f.get('sig_blob')})
    for p in t.get('properties', []):
        ords = [a['args'] for a in p.get('attrs', []) if a['attr'].endswith('MemoryPackOrderAttribute')]
        inc = any((a['attr'].endswith('MemoryPackIncludeAttribute') for a in p.get('attrs', [])))
        ign = any((a['attr'].endswith('MemoryPackIgnoreAttribute') for a in p.get('attrs', [])))
        if ign:
            continue
        if ords or inc:
            out.append({'name': p['name'], 'order': ords[0] if ords else None, 'include': inc, 'kind': 'property'})
    return out

def _own_serialized_cs(c):
    out = []
    for m in list(c.fields) + list(c.properties):
        if m.ignore or m.is_static or m.is_const:
            continue
        if m.order is not None or m.include:
            out.append({'name': m.name, 'order': m.order, 'include': m.include, 'type': m.type_name, 'kind': 'property' if m.is_property else 'field'})
    return out

def _norm_own(items):
    return [(x['name'], x.get('order'), bool(x.get('include'))) for x in items]

def _diff_against_cs(asm, types, schema=None):
    if schema is None:
        from VirtualCircleSchema import load_schema
        schema = load_schema()
    byfull = schema.by_full
    diffs = []
    new = []
    checked = 0
    for t in types:
        attrs = [a['attr'].rsplit('.', 1)[-1] for a in t.get('attrs', [])]
        has_mp = 'MemoryPackableAttribute' in attrs
        hs = _own_serialized_hotfix(t)
        c = byfull.get(t['full_name'])
        if c is None:
            if has_mp or hs:
                new.append(t['full_name'])
            continue
        if not has_mp and (not hs):
            cs0 = _own_serialized_cs(c)
            if not cs0:
                continue
            cs = cs0
        else:
            cs = _own_serialized_cs(c)
        checked += 1
        if _norm_own(hs) != _norm_own(cs):
            hm = {x['name']: x for x in hs}
            cm = {x['name']: x for x in cs}
            cs_only = [x for x in cs if x['name'] not in hm]
            hotfix_only = [x for x in hs if x['name'] not in cm]
            changed = []
            for k in hm:
                if k in cm and _norm_own([hm[k]]) != _norm_own([cm[k]]):
                    changed.append({'name': k, 'hotfix': hm[k], 'cs': cm[k]})
            if cs_only or hotfix_only or changed:
                diffs.append({'assembly': asm, 'full_name': t['full_name'], 'hotfix_base': t.get('base'), 'cs_bases': c.bases, 'hotfix_only': hotfix_only, 'cs_only': cs_only, 'changed': changed})
    return {'checked': checked, 'new': new, 'diffs': diffs}

def _find_default_dllpack(assets_dir):
    import glob
    if assets_dir:
        p = Path(assets_dir)
        cands = sorted(p.rglob('29f10f*.bytes')) if p.exists() else []
        if cands:
            return cands[0]
        for f in sorted(p.rglob('*.bytes')):
            try:
                with open(f, 'rb') as fh:
                    if fh.read(4) == b'VDP2':
                        return f
            except Exception:
                pass
    return None

def _default_key(root):
    k = os.environ.get('VC_DLLPACK_KEY', '').strip()
    if k:
        return k
    f = Path(root) / 'VC_FINDINGS.md'
    if f.exists():
        import re
        m = re.search('"dllPackKey"\\s*:\\s*"([0-9A-Fa-f]{64})"', f.read_text(errors='replace'))
        if m:
            return m.group(1)
    return ''

def _load_entries(args):
    entries = []
    if args.dllpack_dir:
        for p in sorted(Path(args.dllpack_dir).glob('*.dll.bytes')):
            entries.append((p.name, p.read_bytes(), p))
    elif args.dllpack:
        from VirtualCircleCrypto import Vdp2Archive
        key = args.key or _default_key(Path(__file__).resolve().parent)
        arc = Vdp2Archive.parse(Path(args.dllpack).read_bytes(), key_hex=key)
        rawdir = Path(args.cache_dir) / 'raw_dll'
        rawdir.mkdir(parents=True, exist_ok=True)
        for name in sorted(arc.entries):
            if not name.endswith('.dll.bytes'):
                continue
            data = arc.read(name)
            dst = rawdir / name
            dst.write_bytes(data)
            entries.append((name, data, dst))
    else:
        dllpack = _find_default_dllpack(args.assets_dir or 'Assets')
        if not dllpack:
            raise SystemExit('未找到 DllPack VDP2；请用 --dllpack 或 --dllpack-dir 指定')
        args.dllpack = str(dllpack)
        return _load_entries(args)
    return entries

def rebuild_pe_from_dll(raw_dll: bytes, vm=None):
    if vm is None:
        vm = CDPHVM()
    cdph = decrypt_dll_bytes(raw_dll)
    hdr = parse_cdph_header(cdph, vm=vm)
    secs = hdr.get('sections') or []
    if len(secs) != 1 or secs[0].get('va_delta') != 0 or secs[0].get('rva') != 1168 or (secs[0].get('file_off') != 1168):
        raise ValueError(f'不支持的 CDPH section 布局: {secs}')
    streams = parse_metadata_streams(cdph, hdr['metadata_rva'], hdr['metadata_size'])
    key = hdr['key']
    instr = hdr['instructions']

    def dec_stream(name, idx, blk=256):
        if name not in streams:
            return b''
        st = streams[name]
        raw = cdph[st['off']:st['off'] + st['size']]
        return vm.decrypt_data(instr[idx], key, raw, blk)
    dec_strings = dec_stream('#Strings', 1)
    dec_blob = dec_stream('#Blob', 2)
    us = bytearray(dec_stream('#US', 3))
    us_strings = 0
    if us:
        p = 1
        while p < len(us):
            if us[p] == 0:
                break
            try:
                ln, p2 = read_compressed_uint(us, p)
            except Exception:
                break
            if ln == 0 or p2 + ln > len(us):
                break
            us[p2:p2 + ln] = vm.decrypt_data(instr[4], key, bytes(us[p2:p2 + ln]), 16)
            p = p2 + ln
            us_strings += 1
    dec_us = bytes(us)
    tables = bytearray(dec_stream('#~', 5))
    meta = Meta(tables, dec_strings, dec_blob, dec_us, hdr)
    typedef_rows = 0
    if 2 in meta.counts:
        off = meta.offsets[2]
        rs = meta.row_sizes[2]
        n = meta.counts[2]
        for i in range(n):
            st = off + i * rs
            row = bytes(tables[st:st + rs])
            tables[st:st + rs] = vm.decrypt_data(instr[6], key, row, rs)
            typedef_rows += 1
    methods = []
    method_rows = 0
    bad_methods = []
    seen_rva = set()
    if 6 in meta.counts:
        for rrow in meta.rows(6):
            vals = meta.parse_row(6, rrow)
            rva = vals[0]
            method_rows += 1
            if not rva or rva in seen_rva:
                continue
            seen_rva.add(rva)
            if rva + 2 > len(cdph):
                bad_methods.append({'rva': hex(rva), 'reason': 'rva_oob'})
                continue
            b0 = cdph[rva]
            if b0 & 3 == 2:
                code_size = b0 >> 2
                code_off = rva + 1
            elif b0 & 3 == 3:
                fsz = struct.unpack_from('<H', cdph, rva)[0]
                hs = (fsz >> 12) * 4
                code_size = struct.unpack_from('<I', cdph, rva + 4)[0]
                code_off = rva + hs
            else:
                bad_methods.append({'rva': hex(rva), 'reason': f'bad_header:{b0:02x}'})
                continue
            if code_size < 0 or code_off + code_size > len(cdph):
                bad_methods.append({'rva': hex(rva), 'reason': f'code_oob:{code_size}'})
                continue
            methods.append((code_off, code_size))
    img = bytearray(cdph)

    def put(name, data):
        if name in streams:
            st = streams[name]
            img[st['off']:st['off'] + len(data)] = data
    put('#Strings', dec_strings)
    put('#Blob', dec_blob)
    put('#US', dec_us)
    put('#~', bytes(tables))
    for code_off, code_size in methods:
        raw = bytes(img[code_off:code_off + code_size])
        img[code_off:code_off + code_size] = vm.decrypt_data(instr[7], key, raw, 16)
    cli_rva = len(img)
    cli_hdr = bytearray(72)
    struct.pack_into('<IHH', cli_hdr, 0, 72, 2, 5)
    struct.pack_into('<IIII', cli_hdr, 8, hdr['metadata_rva'], hdr['metadata_size'], 1, hdr.get('entrypoint', 0) or 0)
    img.extend(cli_hdr)
    raw_size = len(img) - 1168
    if raw_size & 15:
        pad = 16 - (raw_size & 15)
        img.extend(b'\x00' * pad)
        raw_size += pad
    length = len(img)
    h = bytearray(1168)
    h[0:2] = b'MZ'
    struct.pack_into('<I', h, 60, 128)
    h[128:132] = b'PE\x00\x00'
    struct.pack_into('<HHIIIHH', h, 132, 332, 1, 0, 0, 0, 224, 8450)
    opt = 152
    optbuf = bytearray(224)
    struct.pack_into('<HBBIIIIII', optbuf, 0, 267, 11, 0, raw_size, 0, 0, 0, 1168, 0)
    struct.pack_into('<III', optbuf, 28, 268435456, 16, 16)
    struct.pack_into('<HHHHHH', optbuf, 40, 4, 0, 0, 0, 4, 0)
    struct.pack_into('<IIII', optbuf, 52, 0, length, 1168, 0)
    struct.pack_into('<HHIIIIII', optbuf, 68, 3, 34112, 1048576, 4096, 1048576, 4096, 0, 16)
    struct.pack_into('<II', optbuf, 96 + 14 * 8, cli_rva, 72)
    h[opt:opt + 224] = optbuf
    sec = 376
    h[sec:sec + 8] = b'.text\x00\x00\x00'
    struct.pack_into('<IIII', h, sec + 8, raw_size, 1168, raw_size, 1168)
    struct.pack_into('<I', h, sec + 36, 1610612768)
    img[:1168] = h
    info = {'cdph_size': len(cdph), 'pe_size': len(img), 'metadata_rva': hdr['metadata_rva'], 'metadata_size': hdr['metadata_size'], 'cli_rva': cli_rva, 'us_strings': us_strings, 'typedef_rows': typedef_rows, 'method_rows': method_rows, 'methods_decrypted': len(methods), 'bad_methods': bad_methods, 'streams': {k: {'off': v['off'], 'size': v['size']} for k, v in streams.items()}}
    return (bytes(img), info)

def main(argv=None):
    from VirtualCircleCommon import ensure_assets
    ensure_assets()
    import argparse, time, json, os
    global OUT
    ap = argparse.ArgumentParser(description='HybridCLR DHE CDPH 热更 DLL schema 提取')
    ap.add_argument('--dllpack', default='', help='DllPack')
    ap.add_argument('--key', default='', help='dllPackKey')
    ap.add_argument('--dllpack-dir', default='', help='dll.bytes dir')
    ap.add_argument('--assets-dir', default='Assets')
    ap.add_argument('--cache-dir', default=os.path.join(os.environ.get('TMPDIR', '/tmp'), 'vc-hotfix-cache'))
    ap.add_argument('--out', default='MasterData/HotfixSchema')
    ap.add_argument('--only', default='', help='程序集列表')
    ap.add_argument('--full-schemas', action='store_true', help='完整 JSON')
    args = ap.parse_args(argv)
    OUT = Path(args.cache_dir)
    OUT.mkdir(parents=True, exist_ok=True)
    outdir = Path(args.out)
    outdir.mkdir(parents=True, exist_ok=True)
    only = [x.strip() for x in args.only.split(',') if x.strip()]
    entries = _load_entries(args)
    if only:
        entries = [e for e in entries if e[0].removesuffix('.dll.bytes') in only]
    if not entries:
        raise SystemExit('没有可处理的 .dll.bytes')
    from VirtualCircleSchema import load_schema
    schema = load_schema()
    summary = {'cache_dir': str(OUT), 'assemblies': {}, 'totals': {}, 'diff': {}}
    compact = {'assemblies': {}}
    all_diffs = []
    all_new = []
    checked_total = 0
    for name, raw, path in entries:
        t0 = time.time()
        stem = name.removesuffix('.dll.bytes')
        try:
            meta, td_rows, hdr, vm, key, instr, dec = parse_assembly(path)
            types = build_schema(meta, td_rows)
            full = {'assembly': name, 'types': types}
            if args.full_schemas:
                (outdir / (stem + '.json')).write_text(json.dumps(full, ensure_ascii=False, indent=1), encoding='utf-8')
            mp_types = 0
            sel = []
            for t in types:
                attrs = [a['attr'].rsplit('.', 1)[-1] for a in t.get('attrs', [])]
                hs = _own_serialized_hotfix(t)
                if 'MemoryPackableAttribute' in attrs or hs or 'CSubSkillOverride' in t['full_name'] or ('CSubSkillParamOverride' in t['full_name']) or ('CSubSkill' in t['full_name']):
                    mp_types += 1
                    sel.append(t)
            compact['assemblies'][stem] = {'types': sel}
            d = _diff_against_cs(stem, types, schema)
            checked_total += d['checked']
            all_diffs.extend(d['diffs'])
            all_new.extend(d['new'])
            asummary = {'types': len(types), 'fields': sum((len(t['fields']) for t in types)), 'properties': sum((len(t['properties']) for t in types)), 'memorypackable_types': mp_types, 'stream_len': len(meta.t), 'row_end': meta.data_end, 'padding': len(meta.t) - meta.data_end, 'cdph_header': {'key_check': True, 'instructions': [len(x) for x in instr], 'metadata_rva': hdr['metadata_rva'], 'metadata_size': hdr['metadata_size'], 'sections': hdr['sections']}, 'diff_checked': d['checked'], 'diff_count': len(d['diffs']), 'new_memorypackable': d['new'], 'elapsed_sec': round(time.time() - t0, 2)}
            summary['assemblies'][stem] = asummary
            print(f"OK {stem:28s} types={len(types):5d} mp={mp_types:4d} diffs={len(d['diffs'])} t={time.time() - t0:.1f}s", flush=True)
        except Exception as e:
            import traceback
            print('FAIL', stem, repr(e), flush=True)
            traceback.print_exc()
            summary['assemblies'][stem] = {'error': str(e)}
    summary['totals'] = {'assemblies': len(summary['assemblies']), 'types': sum((v.get('types', 0) for v in summary['assemblies'].values())), 'fields': sum((v.get('fields', 0) for v in summary['assemblies'].values())), 'properties': sum((v.get('properties', 0) for v in summary['assemblies'].values())), 'checked': checked_total, 'diffs': len(all_diffs), 'new_memorypackable': len(all_new)}
    findings = {}
    for stem, data in compact['assemblies'].items():
        for t in data['types']:
            fn = t['full_name']
            if fn in ('VGame.Battle.Model.CSubSkillOverride', 'VGame.Battle.Model.CSubSkillParamOverride', 'Game.Base.UniScript.FlowCanvas.StateMachines.NestedFSMState', 'Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal.GraphSource', 'VGame.ModelView.LongSubtitleNode', 'VGame.ModelView.DialogueNode') or (fn.endswith('Formatter') and ('CSubSkill' in fn or 'NestedFSMState' in fn)):
                if fn not in findings:
                    findings[fn] = {'assembly': stem, 'base': t.get('base'), 'attrs': [a['attr'] for a in t.get('attrs', [])], 'fields': [{'name': f['name'], 'order': next((a['args'] for a in f['attrs'] if a['attr'].endswith('MemoryPackOrderAttribute')), None), 'include': any((a['attr'].endswith('MemoryPackIncludeAttribute') for a in f['attrs']))} for f in t['fields']]}
    summary['findings'] = findings
    summary['diff_list'] = all_diffs
    summary['new_memorypackable'] = sorted(set(all_new))
    (outdir / 'summary.json').write_text(json.dumps(summary, ensure_ascii=False, indent=1), encoding='utf-8')
    (outdir / 'hotfix_schema_compact.json').write_text(json.dumps(compact, ensure_ascii=False, indent=1), encoding='utf-8')
    (outdir / 'hotfix_overlay.json').write_text(json.dumps({'diffs': all_diffs, 'new_memorypackable': sorted(set(all_new))}, ensure_ascii=False, indent=1), encoding='utf-8')
    print('WROTE', outdir, 'assemblies', len(summary['assemblies']), 'totals', summary['totals'], flush=True)
if __name__ == '__main__':
    main()
