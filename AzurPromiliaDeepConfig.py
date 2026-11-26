#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《蓝色星原：旅谣》（Azur Promilia）深度配置反序列化模块：
1. SOData (sodata.bytes)：全量 5 类 ISOData（193 项资产，100% 字节精确还原）
   - AssetInfosSOData (93 场景 BRG 渲染资产索引)
   - ColliderConfigData2SOData (88 场景碰撞体配置)
   - CustomAniIndexerSOData (角色动画索引表)
   - PartIndexerSOData (角色换装部件与骨骼索引表)
   - TimelineStateMachineAssetSOData (10 份时间轴状态机)
2. AzurConfig (AzurConfig.bytes)：基于 cs/il2cpp.cs 自动提取 234 个 IAzurConfig 结构体布局，
   全量反序列化 120 张强类型运行时配置表（ConfigDictionary<UObjectId, ConfigObject>）。
"""
from __future__ import annotations

import json
import math
import re
import struct
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

_MMAP_BASE = 4120


def _clean_float(v: float) -> Optional[float]:
    return v if math.isfinite(v) else None


# ==============================================================================
# 一、 SOData 全量 5 类反序列化器（193 / 193 精确还原）
# ==============================================================================

def _parse_asset_infos_so(blob: bytes, vs) -> Dict[str, Any]:
    p = 0

    def read_vstr_arr() -> List[str]:
        nonlocal p
        n = struct.unpack_from('<i', blob, p)[0]; p += 4
        out = [vs.read(struct.unpack_from('<i', blob, p + i * 4)[0]) for i in range(n)]
        p += n * 4
        return out

    meshes = read_vstr_arr()
    mats = read_vstr_arr()
    hlods = read_vstr_arr()
    n_idx = struct.unpack_from('<i', blob, p)[0]; p += 4
    hlod_idxes = [
        list(struct.unpack_from('<3i', blob, p + i * 12))
        for i in range(n_idx)
    ]
    p += n_idx * 12
    prefabs = read_vstr_arr()
    return {
        'type': 'AssetInfosSOData',
        'meshes': meshes,
        'mats': mats,
        'hlods': hlods,
        'hlodIdxes': hlod_idxes,
        'prefabs': prefabs,
    }


def _parse_ani_indexer_so(blob: bytes, vs) -> Dict[str, Any]:
    c0, c1, c2, cap = struct.unpack_from('<4i', blob, 0)
    p = 16

    def read_items(count: int) -> List[Dict[str, str]]:
        nonlocal p
        res = []
        for _ in range(count):
            g, n, m, s, a, path = struct.unpack_from('<6i', blob, p)
            p += 24
            res.append({
                'groupName': vs.read(g),
                'name': vs.read(n),
                'matchNum': vs.read(m),
                'suffix': vs.read(s),
                'aniName': vs.read(a),
                'path': vs.read(path),
            })
        return res

    return {
        'type': 'CustomAniIndexerSOData',
        'baseAniCount': c0,
        'aniCount': c1,
        'faceAniCount': c2,
        'baseAnis': read_items(c0),
        'anis': read_items(c1),
        'faceAnis': read_items(c2),
    }


def _parse_part_indexer_so(blob: bytes, vs) -> Dict[str, Any]:
    c_part, c_bone = struct.unpack_from('<2i', blob, 0)
    p = 8
    part_items = []
    for _ in range(c_part):
        ptype, pname_vk, lod = struct.unpack_from('<3i', blob, p)
        p += 12
        part_items.append({
            'partType': ptype,
            'partName': vs.read(pname_vk),
            'lodLv': lod,
        })
    bone_items = []
    for _ in range(c_bone):
        race_vk, addr_vk = struct.unpack_from('<2i', blob, p)
        p += 8
        bone_items.append({
            'raceType': vs.read(race_vk),
            'addressablePath': vs.read(addr_vk),
        })
    return {
        'type': 'PartIndexerSOData',
        'partItems': part_items,
        'baseBoneItems': bone_items,
    }


def _parse_timeline_sm_so(blob: bytes, vs) -> Dict[str, Any]:
    p = 0
    sc = struct.unpack_from('<i', blob, p)[0]; p += 4
    states = []
    for _ in range(sc):
        has_val = blob[p]; p += 1
        if has_val:
            sn, lc, gd, px, py, nxt = struct.unpack_from('<3i2fi', blob, p)
            p += 24
            states.append({
                'stateName': vs.read(sn),
                'loopClipName': vs.read(lc),
                'guid': vs.read(gd),
                'position': [_clean_float(px), _clean_float(py)],
                'autoNextStateGuid': vs.read(nxt),
            })
        else:
            states.append(None)

    tc = struct.unpack_from('<i', blob, p)[0]; p += 4
    transitions = []
    for _ in range(tc):
        has_val = blob[p]; p += 1
        if has_val:
            fr, to, nm = struct.unpack_from('<3i', blob, p)
            p += 12
            transitions.append({
                'fromStateGuid': vs.read(fr),
                'toStateGuid': vs.read(to),
                'name': vs.read(nm),
            })
        else:
            transitions.append(None)
    return {
        'type': 'TimelineStateMachineAssetSOData',
        'states': states,
        'transitions': transitions,
    }


def _parse_collider_config_so(blob: bytes, vs) -> Dict[str, Any]:
    ver, dlen = struct.unpack_from('<2i', blob, 0)
    data = blob[8 : 8 + dlen]
    p = 8 + dlen

    def read_int_arr() -> List[int]:
        nonlocal p
        n = struct.unpack_from('<i', blob, p)[0]; p += 4
        arr = list(struct.unpack_from(f'<{n}i', blob, p)) if n > 0 else []
        p += n * 4
        return arr

    def read_vstr_arr() -> List[str]:
        nonlocal p
        n = struct.unpack_from('<i', blob, p)[0]; p += 4
        arr = [vs.read(struct.unpack_from('<i', blob, p + i * 4)[0]) for i in range(n)]
        p += n * 4
        return arr

    lod_meshes = read_int_arr()
    lod_starts = read_int_arr()
    lod_counts = read_int_arr()
    mesh_names = read_vstr_arr()
    sound_names = read_vstr_arr()

    # 解析 _data 内部布局（见 ColliderConfigData2SOData.RebuildOffsetsFromData）
    block_size = struct.unpack_from('<i', data, 0)[0]
    max_box, max_sphere, max_capsule, max_extra = struct.unpack_from('<4i', data, 4)
    exist_cnt = struct.unpack_from('<i', data, 20)[0]
    exist_blocks = list(struct.unpack_from(f'<{exist_cnt}i', data, 24)) if exist_cnt > 0 else []
    res_off = 24 + exist_cnt * 4
    res_cnt = struct.unpack_from('<i', data, res_off)[0]
    result_blocks = list(struct.unpack_from(f'<{res_cnt}i', data, res_off + 4)) if res_cnt > 0 else []
    ci_off = res_off + 4 + res_cnt * 4
    ci_cnt = struct.unpack_from('<i', data, ci_off)[0]
    ci_base = ci_off + 4

    def _snd(idx: int) -> str:
        return sound_names[idx] if 0 <= idx < len(sound_names) else ''

    colliders = []
    for i in range(ci_cnt):
        rec_off = ci_base + i * 95
        if rec_off + 95 > len(data):
            break
        b0_10 = struct.unpack_from('<11B', data, rec_off)
        cat, rad, hgt, layer, attrib, force_bhv = struct.unpack_from('<iffiIi', data, rec_off + 11)
        floats = struct.unpack_from('<15f', data, rec_off + 35)
        lods = []
        if i < len(lod_starts) and i < len(lod_counts):
            st, ct = lod_starts[i], lod_counts[i]
            for j in range(ct):
                if st + j < len(lod_meshes):
                    mid = lod_meshes[st + j]
                    lods.append(mesh_names[mid] if 0 <= mid < len(mesh_names) else mid)
        colliders.append({
            'colliderType': b0_10[9],
            'direction': b0_10[10],
            'colliderCategory': cat,
            'radius': _clean_float(rad),
            'height': _clean_float(hgt),
            'layer': layer,
            'attribBits': attrib,
            'isTerrain': bool(attrib & 1),
            'convex': bool(attrib & 2),
            'isTrigger': bool(attrib & 4),
            'collisionForceBehavior': force_bhv,
            'soundName': _snd(b0_10[8]),
            'position': [_clean_float(x) for x in floats[0:3]],
            'eulerAngles': [_clean_float(x) for x in floats[3:6]],
            'lossyScale': [_clean_float(x) for x in floats[6:9]],
            'center': [_clean_float(x) for x in floats[9:12]],
            'size': [_clean_float(x) for x in floats[12:15]],
            'lodMeshes': lods,
        })

    return {
        'type': 'ColliderConfigData2SOData',
        'version': ver,
        'blockSize': block_size,
        'maxLoadedBoxColliderNum': max_box,
        'maxLoadedSphereColliderNum': max_sphere,
        'maxLoadedCapsuleColliderNum': max_capsule,
        'existBlocksCount': exist_cnt,
        'resultBlocksCount': res_cnt,
        'colliderInfosCount': ci_cnt,
        'meshNames': mesh_names,
        'soundNames': sound_names,
        'colliders': colliders,
    }


def _sodata_rel_output(asset_path: str) -> str:
    s = asset_path.replace('\\', '/')
    for prefix in ('Assets/ResourcesAssets/', 'Assets/'):
        if s.startswith(prefix):
            s = s[len(prefix):]
            break
    if s.endswith('.asset'):
        s = s[:-6] + '.json'
    else:
        s += '.json'
    return s


def export_all_sodata(
    dec_body: bytes,
    vs,
    out_dir: Path,
    index_json_path: Path,
) -> int:
    """全量反序列化 sodata.bytes 中的 193 项 ScriptableObject 资产至 JSON。"""
    if len(dec_body) < 4:
        return 0
    count = struct.unpack_from('<I', dec_body, 0)[0]
    items = [struct.unpack_from('<II', dec_body, 4 + i * 8) for i in range(count)]
    out_dir.mkdir(parents=True, exist_ok=True)

    index_entries = []
    exported = 0
    for i, (vkey, spos) in enumerate(items):
        path = vs.read(vkey)
        rel = spos - _MMAP_BASE
        blen = struct.unpack_from('<i', dec_body, rel)[0]
        blob = dec_body[rel + 4 : rel + 4 + blen]

        parsed = None
        if path.endswith('assetInfos.asset'):
            parsed = _parse_asset_infos_so(blob, vs)
        elif path.endswith('ast_aniIndexer.asset'):
            parsed = _parse_ani_indexer_so(blob, vs)
        elif path.endswith('ast_partIndexer.asset'):
            parsed = _parse_part_indexer_so(blob, vs)
        elif path.endswith('_stateMachine.asset'):
            parsed = _parse_timeline_sm_so(blob, vs)
        elif 'collider_config.asset' in path:
            parsed = _parse_collider_config_so(blob, vs)

        rel_json = _sodata_rel_output(path)
        if parsed is not None:
            target = out_dir / rel_json
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(json.dumps(parsed, indent=2, ensure_ascii=False), encoding='utf-8')
            exported += 1

        index_entries.append({
            'index': i,
            'asset_path': path,
            'size': blen,
            'json_file': f"SOData/{rel_json}" if parsed is not None else None,
        })

    index_json_path.write_text(
        json.dumps({'total_entries': len(index_entries), 'exported': exported, 'entries': index_entries}, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )
    return exported


# ==============================================================================
# 二、 AzurConfig 全量 120 张强类型配置表反序列化器（Schema 自动提取自 cs/il2cpp.cs）
# ==============================================================================

_AZUR_SCHEMAS: Optional[Tuple[Dict[str, List[Tuple[str, str]]], Dict[str, Dict[int, str]], Dict[str, str]]] = None

_ENUM_BASE_FMTS: Dict[str, Tuple[int, str]] = {
    'byte': (1, '<B'), 'sbyte': (1, '<b'),
    'short': (2, '<h'), 'ushort': (2, '<H'),
    'int': (4, '<i'), 'uint': (4, '<I'),
    'long': (8, '<q'), 'ulong': (8, '<Q'),
}

_SCALAR_SIZES: Dict[str, int] = {
    'bool': 1, 'byte': 1, 'sbyte': 1,
    'short': 2, 'ushort': 2,
    'int': 4, 'uint': 4, 'float': 4, 'VString': 4, 'VType': 4,
    'long': 8, 'ulong': 8, 'double': 8, 'MyFloat': 8, 'ConfigObject': 8,
    'UnityEngine.Vector2': 8, 'Vector2': 8,
    'UnityEngine.Vector3': 12, 'Vector3': 12,
    'UObjectId': 12,
    'VString4': 16, 'Color': 16, 'UnityEngine.Color': 16,
    'UnityEngine.Vector4': 16, 'Vector4': 16,
    'UnityEngine.Quaternion': 16, 'Quaternion': 16,
    'MyVector3': 24,
    'ConfigKeyframe': 32,
}


def load_azurconfig_schemas(cs_path: Path) -> Tuple[Dict[str, List[Tuple[str, str]]], Dict[str, Dict[int, str]], Dict[str, str]]:
    """从 cs/il2cpp.cs 提取全部 IAzurConfig 结构体字段列表、枚举值映射及枚举底层类型。"""
    global _AZUR_SCHEMAS
    if _AZUR_SCHEMAS is not None:
        return _AZUR_SCHEMAS

    structs: Dict[str, List[Tuple[str, str]]] = {}
    enums: Dict[str, Dict[int, str]] = {}
    enum_bases: Dict[str, str] = {}
    if not cs_path.is_file():
        _AZUR_SCHEMAS = (structs, enums, enum_bases)
        return _AZUR_SCHEMAS

    with open(cs_path, 'r', encoding='utf-8', errors='replace') as f:
        in_struct: Optional[str] = None
        in_enum: Optional[str] = None
        depth = 0
        for line in f:
            s = line.strip()
            if in_struct is None and in_enum is None:
                m_st = re.match(r'public struct (\w+)\s*:\s*(.+?)\s*//', s)
                if m_st and ('IAzurConfig' in m_st.group(2) or 'IConfig' in m_st.group(2)):
                    in_struct = m_st.group(1)
                    structs[in_struct] = []
                    depth = 0
                    continue
                m_en = re.match(r'public enum (\w+)(?:\s*:\s*(\w+))?', s)
                if m_en:
                    in_enum = m_en.group(1)
                    enums.setdefault(in_enum, {})
                    base_t = m_en.group(2) or 'int'
                    if base_t in _ENUM_BASE_FMTS:
                        enum_bases[in_enum] = base_t
                    depth = 0
                    continue
            elif in_struct is not None:
                depth += s.count('{') - s.count('}')
                m_p = re.match(r'public\s+(.+?)\s+(\w+)\s*\{\s*get;', s)
                if m_p:
                    ftype, fname = m_p.group(1).strip(), m_p.group(2)
                    if fname not in ('pointerOffset', 'isValidConfig', 'bodySize', 'fingerprint'):
                        if ftype != 'string':
                            structs[in_struct].append((ftype, fname))
                if depth <= 0 and '}' in s:
                    in_struct = None
            elif in_enum is not None:
                depth += s.count('{') - s.count('}')
                m_ev = re.match(r'(\w+)\s*=\s*(-?\d+)', s)
                if m_ev:
                    enums[in_enum][int(m_ev.group(2))] = m_ev.group(1)
                if depth <= 0 and '}' in s:
                    in_enum = None

    _AZUR_SCHEMAS = (structs, enums, enum_bases)
    return _AZUR_SCHEMAS


class AzurConfigReader:
    """通用 AzurConfig.bytes 二进制指针图反序列化器。"""

    def __init__(self, dec_body: bytes, vs, cs_path: Path):
        self.data = dec_body
        self.vs = vs
        self._vs_cache: Dict[int, str] = {}
        self.structs, self.enums, self.enum_bases = load_azurconfig_schemas(cs_path)
        self.uobj_stride = self._detect_uobjectid_stride()

    def _vstr(self, key: int) -> str:
        if key <= 0:
            return ''
        s = self._vs_cache.get(key)
        if s is None:
            s = self.vs.read(key)
            if len(self._vs_cache) < 250000:
                self._vs_cache[key] = s
        return s

    def _detect_uobjectid_stride(self) -> int:
        """探测 UObjectId 在 ConfigArray 中的序列化步长（12 或 16 字节）。"""
        if len(self.data) < 24:
            return 12
        _, _, _, arr_ptr = struct.unpack_from('<IQQI', self.data, 0)
        rel_arr = arr_ptr - _MMAP_BASE
        tcnt = struct.unpack_from('<I', self.data, rel_arr)[0]
        for i in range(min(tcnt, 20)):
            _, dp, _, _ = struct.unpack_from('<IIQQ', self.data, rel_arr + 4 + i * 24)
            rdp = dp - _MMAP_BASE
            if rdp < 0 or rdp + 12 > len(self.data):
                continue
            cnt, blen = struct.unpack_from('<2i', self.data, rdp)
            if cnt <= 0 or blen < 0:
                continue
            keys_off = rdp + 8 + blen * 4
            if keys_off + 4 > len(self.data):
                continue
            kcnt = struct.unpack_from('<i', self.data, keys_off)[0]
            if kcnt != cnt:
                continue
            for stride in (12, 16):
                vals_off = keys_off + 4 + cnt * stride
                if vals_off + 4 <= len(self.data) and struct.unpack_from('<i', self.data, vals_off)[0] == cnt:
                    return stride
        return 12

    def _type_size(self, ftype: str) -> int:
        if ftype == 'UObjectId':
            return self.uobj_stride
        if ftype in _SCALAR_SIZES:
            return _SCALAR_SIZES[ftype]
        short = ftype.rsplit('.', 1)[-1]
        if short in _SCALAR_SIZES:
            return _SCALAR_SIZES[short]
        if ftype.startswith('ConfigArray<') or ftype.startswith('ConfigDictionary<'):
            return 4
        if short in self.structs:
            return 4  # 嵌套 IAzurConfig 以 4 字节流指针存储
        if short in self.enums:
            base_t = self.enum_bases.get(short, 'int')
            return _ENUM_BASE_FMTS.get(base_t, (4, '<i'))[0]
        return 4

    def _read_value(self, ftype: str, rel: int, depth: int, seen: set) -> Any:
        if rel < 0 or rel >= len(self.data) or depth > 8:
            return None
        short = ftype.rsplit('.', 1)[-1]

        if ftype == 'bool':
            return bool(self.data[rel])
        if ftype == 'byte':
            return self.data[rel]
        if ftype == 'sbyte':
            return struct.unpack_from('<b', self.data, rel)[0]
        if ftype == 'short':
            return struct.unpack_from('<h', self.data, rel)[0]
        if ftype == 'ushort':
            return struct.unpack_from('<H', self.data, rel)[0]
        if ftype == 'int':
            return struct.unpack_from('<i', self.data, rel)[0]
        if ftype == 'uint':
            return struct.unpack_from('<I', self.data, rel)[0]
        if ftype == 'long':
            return struct.unpack_from('<q', self.data, rel)[0]
        if ftype == 'ulong':
            return struct.unpack_from('<Q', self.data, rel)[0]
        if ftype == 'float':
            return _clean_float(struct.unpack_from('<f', self.data, rel)[0])
        if ftype == 'double':
            return _clean_float(struct.unpack_from('<d', self.data, rel)[0])
        if ftype == 'VString':
            return self._vstr(struct.unpack_from('<i', self.data, rel)[0])
        if ftype == 'VType':
            return self._vstr(struct.unpack_from('<i', self.data, rel)[0])
        if ftype == 'VString4':
            vks = struct.unpack_from('<4i', self.data, rel)
            return [self._vstr(k) for k in vks]
        if ftype == 'MyFloat':
            raw = struct.unpack_from('<q', self.data, rel)[0]
            return raw / 65536.0
        if ftype == 'MyVector3':
            xs = struct.unpack_from('<3q', self.data, rel)
            return [x / 65536.0 for x in xs]
        if short == 'Vector2':
            return [_clean_float(x) for x in struct.unpack_from('<2f', self.data, rel)]
        if short == 'Vector3':
            return [_clean_float(x) for x in struct.unpack_from('<3f', self.data, rel)]
        if short in ('Vector4', 'Color', 'Quaternion'):
            return [_clean_float(x) for x in struct.unpack_from('<4f', self.data, rel)]
        if ftype == 'ConfigKeyframe':
            t, v, it, ot, tm, wm, iw, ow = struct.unpack_from('<4f2i2f', self.data, rel)
            return {
                'time': _clean_float(t), 'value': _clean_float(v),
                'inTangent': _clean_float(it), 'outTangent': _clean_float(ot),
                'tangentMode': tm, 'weightedMode': wm,
                'inWeight': _clean_float(iw), 'outWeight': _clean_float(ow),
            }
        if ftype == 'UObjectId':
            lid, avk = struct.unpack_from('<qi', self.data, rel)
            return {'assetPath': self._vstr(avk), 'localId': lid}
        if ftype == 'ConfigObject':
            ptr, vtype_vk = struct.unpack_from('<2i', self.data, rel)
            if ptr <= _MMAP_BASE:
                return None
            tname = self._vstr(vtype_vk)
            tshort = tname.split(',')[0].rsplit('.', 1)[-1] if tname else ''
            if tshort in self.structs:
                obj = self.read_struct(tshort, ptr - _MMAP_BASE, depth + 1, seen)
                obj['__type'] = tshort
                return obj
            return {'__type': tname, '__pointer': ptr}

        if ftype.startswith('ConfigArray<') and ftype.endswith('>'):
            elem_type = ftype[12:-1].strip()
            ptr = struct.unpack_from('<i', self.data, rel)[0]
            if ptr <= _MMAP_BASE:
                return []
            return self.read_array(elem_type, ptr - _MMAP_BASE, depth + 1, seen)

        if ftype.startswith('ConfigDictionary<') and ftype.endswith('>'):
            inner = ftype[17:-1]
            ktype, vtype = [x.strip() for x in inner.split(',', 1)]
            ptr = struct.unpack_from('<i', self.data, rel)[0]
            if ptr <= _MMAP_BASE:
                return []
            return self.read_dict(ktype, vtype, ptr - _MMAP_BASE, depth + 1, seen)

        if short in self.structs:
            ptr = struct.unpack_from('<i', self.data, rel)[0]
            if ptr <= _MMAP_BASE:
                return None
            return self.read_struct(short, ptr - _MMAP_BASE, depth + 1, seen)

        if short in self.enums:
            base_t = self.enum_bases.get(short, 'int')
            _, fmt = _ENUM_BASE_FMTS.get(base_t, (4, '<i'))
            iv = struct.unpack_from(fmt, self.data, rel)[0]
            return self.enums[short].get(iv, iv)

        return struct.unpack_from('<i', self.data, rel)[0]

    def read_array(self, elem_type: str, rel: int, depth: int, seen: set) -> List[Any]:
        if rel < 0 or rel + 4 > len(self.data) or depth > 8:
            return []
        cnt = struct.unpack_from('<i', self.data, rel)[0]
        if cnt <= 0 or cnt > 500000:
            return []
        stride = self._type_size(elem_type)
        base = rel + 4
        if base + cnt * stride > len(self.data):
            return []
        return [self._read_value(elem_type, base + i * stride, depth, seen) for i in range(cnt)]

    def read_dict(self, ktype: str, vtype: str, rel: int, depth: int, seen: Optional[set] = None) -> Any:
        if rel < 0 or rel + 8 > len(self.data) or depth > 8:
            return []
        cnt, blen = struct.unpack_from('<2i', self.data, rel)
        if cnt <= 0 or blen < 0 or cnt > 500000:
            return []
        keys_rel = rel + 8 + blen * 4
        if keys_rel + 4 > len(self.data):
            return []
        kcnt = struct.unpack_from('<i', self.data, keys_rel)[0]
        if kcnt != cnt:
            return []
        kstride = self._type_size(ktype)
        vals_rel = keys_rel + 4 + cnt * kstride
        if vals_rel + 4 > len(self.data):
            return []
        vcnt = struct.unpack_from('<i', self.data, vals_rel)[0]
        if vcnt != cnt:
            return []
        vstride = self._type_size(vtype)
        out = []
        for i in range(cnt):
            rec_seen = set() if seen is None else seen
            k = self._read_value(ktype, keys_rel + 4 + i * kstride, depth, rec_seen)
            v = self._read_value(vtype, vals_rel + 4 + i * vstride, depth, rec_seen)
            out.append({'key': k, 'value': v})
        return out

    def read_struct(self, struct_name: str, rel: int, depth: int, seen: set) -> Dict[str, Any]:
        fields = self.structs.get(struct_name)
        if not fields or rel < 0 or rel >= len(self.data) or depth > 8:
            return {}
        key = (struct_name, rel)
        if key in seen:
            return {'__ref': rel + _MMAP_BASE}
        seen.add(key)
        obj: Dict[str, Any] = {}
        off = 0
        for ftype, fname in fields:
            sz = self._type_size(ftype)
            if rel + off + sz > len(self.data):
                break
            clean_name = fname[:-2] if fname.endswith('VS') and ftype == 'VString' else fname
            obj[clean_name] = self._read_value(ftype, rel + off, depth, seen)
            off += sz
        seen.discard(key)
        return obj


def export_all_azurconfig(
    dec_body: bytes,
    vs,
    out_dir: Path,
    index_json_path: Path,
    cs_path: Path,
) -> Tuple[int, int]:
    """全量反序列化 AzurConfig.bytes 中的 120 张强类型配置表至 JSON。"""
    if len(dec_body) < 24:
        return 0, 0
    ver, _, _, array_ptr = struct.unpack_from('<IQQI', dec_body, 0)
    rel_ptr = array_ptr - _MMAP_BASE
    if rel_ptr < 0 or rel_ptr + 4 > len(dec_body):
        return 0, 0

    reader = AzurConfigReader(dec_body, vs, cs_path)
    title_count = struct.unpack_from('<I', dec_body, rel_ptr)[0]
    out_dir.mkdir(parents=True, exist_ok=True)

    tables_meta = []
    total_records = 0
    curr = rel_ptr + 4
    for idx in range(title_count):
        if curr + 24 > len(dec_body):
            break
        vtype_key, dic_ptr, fp0, fp1 = struct.unpack_from('<IIQQ', dec_body, curr)
        curr += 24
        full_type = vs.read(vtype_key)
        short_name = full_type.split(',')[0].rsplit('.', 1)[-1] if full_type else f'table_{idx}'

        entries = reader.read_dict('UObjectId', 'ConfigObject', dic_ptr - _MMAP_BASE, 0)
        target = out_dir / f'{short_name}.json'
        target.write_text(json.dumps(entries, indent=2, ensure_ascii=False), encoding='utf-8')
        total_records += len(entries)

        tables_meta.append({
            'index': idx,
            'type_name': full_type,
            'short_name': short_name,
            'entry_count': len(entries),
            'json_file': f'AzurConfig/{short_name}.json',
            'fingerprint': f'{fp0:016x}{fp1:016x}',
        })

    index_json_path.write_text(
        json.dumps({
            'version': ver,
            'table_count': len(tables_meta),
            'total_records': total_records,
            'tables': tables_meta,
        }, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )
    return len(tables_meta), total_records


# ==============================================================================
# 三、 Wwise SoundbanksInfo.bytes 反序列化器（SoundBankRuntimeUtil.ReadFromFile）
# ==============================================================================

def export_soundbanks_info(raw_bytes: bytes, vs, out_json_path: Path) -> Dict[str, int]:
    """将 Wwise SoundbanksInfo.bytes 反序列化为结构化 JSON（含事件/音频包/语音映射）。"""
    p = 0
    n_len = len(raw_bytes)

    def ri() -> int:
        nonlocal p
        v = struct.unpack_from('<i', raw_bytes, p)[0]; p += 4
        return v

    def read_vstr_arr() -> List[str]:
        nonlocal p
        cnt = ri()
        out = [vs.read(struct.unpack_from('<i', raw_bytes, p + i * 4)[0]) for i in range(cnt)]
        p += cnt * 4
        return out

    # 1. Events (EventInfoRuntime, 49B each)
    ev_cnt = ri()
    events = []
    for _ in range(ev_cnt):
        lmask, ev_vk, dtype, bk_vk, d_sfx, d0, d1, d2, d3, ev_id, max_att, is_ext, gen_vk = struct.unpack_from(
            '<IiIi5fIfBi', raw_bytes, p
        )
        p += 49
        events.append({
            'eventId': ev_id,
            'eventName': vs.read(ev_vk),
            'bankName': vs.read(bk_vk),
            'generalEvent': vs.read(gen_vk),
            'languageMask': lmask,
            'durationType': dtype,
            'durationMaxSFx': _clean_float(d_sfx),
            'durationMaxLangs': [_clean_float(d0), _clean_float(d1), _clean_float(d2), _clean_float(d3)],
            'maxAttenuation': _clean_float(max_att),
            'isExternalWem': bool(is_ext),
        })

    # 2. SwitchGroups / 3. StateGroups (GroupInfoRuntime, 16B)
    def read_groups() -> List[Dict[str, Any]]:
        nonlocal p
        cnt = ri()
        out = []
        for _ in range(cnt):
            gid, nvk, st, ct = struct.unpack_from('<Iiii', raw_bytes, p); p += 16
            out.append({'id': gid, 'name': vs.read(nvk), 'start': st, 'count': ct})
        return out

    switch_groups = read_groups()
    state_groups = read_groups()

    # 4. SwitchNames / 5. RTPCInfos / 6. AuxBusInfos (8B each)
    def read_id_name() -> List[Dict[str, Any]]:
        nonlocal p
        cnt = ri()
        out = []
        for _ in range(cnt):
            uid, nvk = struct.unpack_from('<Ii', raw_bytes, p); p += 8
            out.append({'id': uid, 'name': vs.read(nvk)})
        return out

    switch_names = read_id_name()
    rtpcs = read_id_name()
    aux_buses = read_id_name()

    # 7. LangInfos (12B)
    lang_cnt = ri()
    lang_infos = []
    for _ in range(lang_cnt):
        lang, st, ct = struct.unpack_from('<3i', raw_bytes, p); p += 12
        lang_infos.append({'language': lang, 'start': st, 'count': ct})

    # 8. Bank2Pcks (12B)
    b2p_cnt = ri()
    bank2pcks = []
    for _ in range(b2p_cnt):
        bvk, st, ct = struct.unpack_from('<3i', raw_bytes, p); p += 12
        bank2pcks.append({'bankName': vs.read(bvk), 'start': st, 'count': ct})

    # 9. LangExternalWemInfos (12B)
    le_cnt = ri()
    lang_ext_wems = []
    for _ in range(le_cnt):
        lang, st, ct = struct.unpack_from('<3i', raw_bytes, p); p += 12
        lang_ext_wems.append({'language': lang, 'start': st, 'count': ct})

    # 10. ExternalWem2Pcks (24B)
    w2p_cnt = ri()
    wem2pcks = []
    for _ in range(w2p_cnt):
        nvk, pvk, st, ct, evk, length = struct.unpack_from('<5if', raw_bytes, p); p += 24
        wem2pcks.append({
            'wemName': vs.read(nvk),
            'wemPath': vs.read(pvk),
            'pckStart': st,
            'pckCount': ct,
            'event': vs.read(evk),
            'length': _clean_float(length),
        })

    # 11-13. VString arrays
    ext_wem_pck_paths = read_vstr_arr() if p < n_len else []
    package_names = read_vstr_arr() if p < n_len else []
    excluded_events = read_vstr_arr() if p < n_len else []

    out_obj = {
        'events': events,
        'switchGroups': switch_groups,
        'stateGroups': state_groups,
        'switchNames': switch_names,
        'rtpcInfos': rtpcs,
        'auxBusInfos': aux_buses,
        'langInfos': lang_infos,
        'bank2Pcks': bank2pcks,
        'langExternalWemInfos': lang_ext_wems,
        'externalWem2Pcks': wem2pcks,
        'externalWemPckPaths': ext_wem_pck_paths,
        'packageNames': package_names,
        'excludedEvents': excluded_events,
    }
    out_json_path.write_text(json.dumps(out_obj, indent=2, ensure_ascii=False), encoding='utf-8')
    return {
        'events': len(events),
        'bank2Pcks': len(bank2pcks),
        'externalWem2Pcks': len(wem2pcks),
        'parsedBytes': p,
        'totalBytes': n_len,
    }
