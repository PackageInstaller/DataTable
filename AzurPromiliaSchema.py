#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
《蓝色星原：旅谣》（Azur Promilia）全量 Schema 提取模块。

导出内容（默认输出至 MasterData/Schemas/）：
1. Proto/          - 从 *.pb.bytes (FileDescriptorSet) 无损还原全部 .proto 源文件 + proto_index.json
2. ProtocalCs/     - 从 cs/il2cpp.cs 提取全部 [ProtoContract] / [ProtoMember] / [ProtoInclude] 协议与任务 AST Schema
3. AzurConfig/     - 从 cs/il2cpp.cs 提取全部 233 个 IAzurConfig 结构体字段偏移与枚举定义
4. SOData/         - 导出全部 5 类 ISOData 二进制结构 Schema
"""
from __future__ import annotations

import json
import re
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

from google.protobuf import descriptor_pb2
from rich.console import Console

from AzurPromiliaDeepConfig import _ENUM_BASE_FMTS, _SCALAR_SIZES, load_azurconfig_schemas

console = Console()

_PB_TYPE_NAMES: Dict[int, str] = {
    1: 'double', 2: 'float', 3: 'int64', 4: 'uint64', 5: 'int32',
    6: 'fixed64', 7: 'fixed32', 8: 'bool', 9: 'string', 10: 'group',
    11: 'message', 12: 'bytes', 13: 'uint32', 14: 'enum',
    15: 'sfixed32', 16: 'sfixed64', 17: 'sint32', 18: 'sint64',
}

_PB_LABELS: Dict[int, str] = {
    1: 'optional',
    2: 'required',
    3: 'repeated',
}


def _render_enum(ed: descriptor_pb2.EnumDescriptorProto, indent: str = '') -> List[str]:
    lines = [f'{indent}enum {ed.name} {{']
    if ed.options.allow_alias:
        lines.append(f'{indent}  option allow_alias = true;')
    for v in ed.value:
        lines.append(f'{indent}  {v.name} = {v.number};')
    lines.append(f'{indent}}}')
    return lines


def _render_message(
    md: descriptor_pb2.DescriptorProto,
    is_proto3: bool,
    indent: str = '',
) -> List[str]:
    lines = [f'{indent}message {md.name} {{']
    sub_indent = indent + '  '

    map_entries: Dict[str, Tuple[str, str]] = {}
    for nested in md.nested_type:
        if nested.options.map_entry and len(nested.field) == 2:
            kf, vf = nested.field[0], nested.field[1]
            kt = kf.type_name.lstrip('.') if kf.type in (11, 14) else _PB_TYPE_NAMES.get(kf.type, 'int32')
            vt = vf.type_name.lstrip('.') if vf.type in (11, 14) else _PB_TYPE_NAMES.get(vf.type, 'int32')
            map_entries[nested.name] = (kt, vt)

    for ed in md.enum_type:
        lines.extend(_render_enum(ed, sub_indent))
    for nested in md.nested_type:
        if nested.options.map_entry:
            continue
        lines.extend(_render_message(nested, is_proto3, sub_indent))

    oneof_fields: Dict[int, List[descriptor_pb2.FieldDescriptorProto]] = {}
    normal_fields: List[descriptor_pb2.FieldDescriptorProto] = []
    for f in md.field:
        if f.HasField('oneof_index') and not getattr(f, 'proto3_optional', False):
            oneof_fields.setdefault(f.oneof_index, []).append(f)
        else:
            normal_fields.append(f)

    def _fmt_field(f: descriptor_pb2.FieldDescriptorProto, in_oneof: bool = False) -> str:
        ftype = f.type_name.lstrip('.') if f.type in (11, 14) else _PB_TYPE_NAMES.get(f.type, 'int32')
        short_t = ftype.rsplit('.', 1)[-1]
        if f.label == 3 and short_t in map_entries:
            kt, vt = map_entries[short_t]
            return f'map<{kt}, {vt}> {f.name} = {f.number};'

        label = ''
        if not in_oneof:
            if f.label == 3:
                label = 'repeated '
            elif not is_proto3:
                label = _PB_LABELS.get(f.label, 'optional') + ' '
            elif getattr(f, 'proto3_optional', False):
                label = 'optional '

        opts = []
        if f.HasField('default_value') and f.default_value != '':
            dv = f.default_value
            if f.type == 9:
                dv = json.dumps(dv, ensure_ascii=False)
            opts.append(f'default = {dv}')
        if f.options.packed:
            opts.append('packed = true')
        opt_str = f' [{", ".join(opts)}]' if opts else ''
        return f'{label}{ftype} {f.name} = {f.number}{opt_str};'

    for f in normal_fields:
        lines.append(f'{sub_indent}{_fmt_field(f, False)}')

    for oi, od in enumerate(md.oneof_decl):
        flist = oneof_fields.get(oi)
        if not flist:
            continue
        lines.append(f'{sub_indent}oneof {od.name} {{')
        for f in flist:
            lines.append(f'{sub_indent}  {_fmt_field(f, True)}')
        lines.append(f'{sub_indent}}}')

    lines.append(f'{indent}}}')
    return lines


def _render_file_descriptor(fd: descriptor_pb2.FileDescriptorProto) -> str:
    syntax = fd.syntax or 'proto2'
    is_proto3 = syntax == 'proto3'
    lines = [f'syntax = "{syntax}";', '']
    if fd.package:
        lines.append(f'package {fd.package};')
        lines.append('')
    for dep in fd.dependency:
        lines.append(f'import "{dep}";')
    if fd.dependency:
        lines.append('')
    for ed in fd.enum_type:
        lines.extend(_render_enum(ed))
        lines.append('')
    for md in fd.message_type:
        lines.extend(_render_message(md, is_proto3))
        lines.append('')
    if fd.extension:
        by_ext: Dict[str, List[descriptor_pb2.FieldDescriptorProto]] = {}
        for ext in fd.extension:
            by_ext.setdefault(ext.extendee.lstrip('.'), []).append(ext)
        for ext_target, exts in by_ext.items():
            lines.append(f'extend {ext_target} {{')
            for f in exts:
                ftype = f.type_name.lstrip('.') if f.type in (11, 14) else _PB_TYPE_NAMES.get(f.type, 'int32')
                lbl = _PB_LABELS.get(f.label, 'optional')
                lines.append(f'  {lbl} {ftype} {f.name} = {f.number};')
            lines.append('}')
            lines.append('')
    return '\n'.join(lines).rstrip() + '\n'


def export_proto_schemas(pb_dir: Path, out_dir: Path) -> Tuple[int, int, int]:
    """从 MasterData/Lua/src/proto/*.pb.bytes 还原全部 .proto 源文件与汇总索引。"""
    if not pb_dir.is_dir():
        return 0, 0, 0
    pb_files = sorted(pb_dir.glob('*.pb.bytes'))
    if not pb_files:
        return 0, 0, 0

    out_dir.mkdir(parents=True, exist_ok=True)
    written_files: Dict[str, Dict[str, Any]] = {}
    total_msgs = 0
    total_enums = 0

    for pb_path in pb_files:
        fds = descriptor_pb2.FileDescriptorSet()
        try:
            fds.ParseFromString(pb_path.read_bytes())
        except Exception:
            continue
        for fd in fds.file:
            fname = fd.name or pb_path.name.replace('.pb.bytes', '.proto')
            if fname in written_files:
                continue
            target = out_dir / fname
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(_render_file_descriptor(fd), encoding='utf-8')
            m_cnt = len(fd.message_type)
            e_cnt = len(fd.enum_type)
            total_msgs += m_cnt
            total_enums += e_cnt
            written_files[fname] = {
                'file': fname,
                'source': pb_path.name,
                'package': fd.package,
                'syntax': fd.syntax or 'proto2',
                'imports': list(fd.dependency),
                'messages': [m.name for m in fd.message_type],
                'enums': [e.name for e in fd.enum_type],
            }

    (out_dir / 'proto_index.json').write_text(
        json.dumps({
            'file_count': len(written_files),
            'message_count': total_msgs,
            'enum_count': total_enums,
            'files': list(written_files.values()),
        }, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )
    return len(written_files), total_msgs, total_enums


def export_protocontract_schemas(cs_path: Path, out_dir: Path) -> int:
    """从 cs/il2cpp.cs 提取全部 [ProtoContract] 类的字段标签与 [ProtoInclude] 继承分支。"""
    if not cs_path.is_file():
        return 0
    out_dir.mkdir(parents=True, exist_ok=True)

    contracts: List[Dict[str, Any]] = []
    curr_ns = ''
    pending_contract = False
    pending_includes: List[Dict[str, Any]] = []
    pending_member: Optional[Dict[str, Any]] = None
    active: Optional[Dict[str, Any]] = None
    depth = 0

    with open(cs_path, 'r', encoding='utf-8', errors='replace') as f:
        for line in f:
            s = line.strip()
            if active is None:
                m_ns = re.match(r'namespace\s+([\w.]+)', s)
                if m_ns:
                    curr_ns = m_ns.group(1)
                    continue
                if s.startswith('[ProtoContract'):
                    pending_contract = True
                    continue
                m_inc = re.search(r'\[ProtoInclude\((\d+),\s*typeof\(([^)]+)\)\)\]', s)
                if m_inc:
                    pending_includes.append({'tag': int(m_inc.group(1)), 'subType': m_inc.group(2).strip()})
                    continue
                if pending_contract:
                    m_cls = re.match(r'(?:public|internal)\s+(?:sealed\s+|abstract\s+)?(?:class|struct)\s+(\w+)(?:\s*:\s*([^{/]+))?', s)
                    if m_cls:
                        active = {
                            'namespace': curr_ns,
                            'name': m_cls.group(1),
                            'base': m_cls.group(2).strip() if m_cls.group(2) else '',
                            'includes': pending_includes,
                            'fields': [],
                        }
                        pending_contract = False
                        pending_includes = []
                        pending_member = None
                        depth = s.count('{') - s.count('}')
                        continue
                    elif not s.startswith('[') and s:
                        pending_contract = False
                        pending_includes = []
            else:
                depth += s.count('{') - s.count('}')
                m_pm = re.search(r'\[ProtoMember\((\d+)(?:,\s*Name\s*=\s*"([^"]+)")?', s)
                if m_pm:
                    pending_member = {'tag': int(m_pm.group(1)), 'protoName': m_pm.group(2) or ''}
                elif pending_member is not None and not s.startswith('['):
                    m_f = re.match(r'(?:public|private|protected|internal)\s+(?:readonly\s+)?(.+?)\s+(\w+)\s*[{;=]', s)
                    if m_f:
                        pending_member['type'] = m_f.group(1).strip()
                        pending_member['field'] = m_f.group(2)
                        active['fields'].append(pending_member)
                    pending_member = None
                if depth <= 0 and '}' in s:
                    contracts.append(active)
                    active = None

    (out_dir / 'proto_contracts.json').write_text(
        json.dumps({'contract_count': len(contracts), 'contracts': contracts}, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )
    return len(contracts)


def export_table_schemas(dec_body: bytes, out_dir: Path) -> int:
    """从解密后的 table_data 提取全部 2,621 张 LRGB1001 表的字段 Schema JSON。"""
    if len(dec_body) < 4:
        return 0
    out_dir.mkdir(parents=True, exist_ok=True)

    table_count = struct.unpack_from('<I', dec_body, 0)[0]
    offset = 4
    entries: List[Tuple[str, str, int]] = []
    for _ in range(table_count):
        nlen = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
        name = dec_body[offset: offset + nlen].decode('utf-8', errors='replace'); offset += nlen
        spos = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
        entries.append(('core', name, spos - 4116))

    if offset + 4 <= len(dec_body):
        lsec = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
        for _ in range(lsec):
            ln = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
            lname = dec_body[offset: offset + ln].decode('utf-8', errors='replace'); offset += ln
            sc = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
            for _ in range(sc):
                tn = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
                tname = dec_body[offset: offset + tn].decode('utf-8', errors='replace'); offset += tn
                spos = struct.unpack_from('<I', dec_body, offset)[0]; offset += 4
                entries.append((lname, tname, spos - 4116))

    index_list = []
    for section, name, pos in entries:
        if dec_body[pos: pos + 8] != _LRGB_MAGIC:
            continue
        block_size = struct.unpack_from('<I', dec_body, pos - 4)[0] if pos >= 4 else 0
        col, decl_row, fp_len, fc_len, ft_len, fn_len = struct.unpack_from('>6i', dec_body, pos + 8)
        fp_start = pos + 36
        fc_start = fp_start + fp_len
        ft_start = fc_start + fc_len
        fn_start = ft_start + ft_len

        fp = dec_body[fp_start: fp_start + fp_len].decode('utf-8', errors='replace').strip('\x00\x16')
        comments = _parse_lrgb_field_list(dec_body, fc_start, fc_len)
        ftypes = _parse_lrgb_field_list(dec_body, ft_start, ft_len)
        fnames = _parse_lrgb_field_list(dec_body, fn_start, fn_len)

        mh = fn_start + fn_len
        row_width, key_bytes = struct.unpack_from('<2i', dec_body, mh)
        base_types = [t.rstrip('[]? ').strip() for t in ftypes]
        key_width = _FIELD_SIZES.get(base_types[0], 4) if base_types else 4
        rows = key_bytes // key_width

        fields = []
        for i, fn in enumerate(fnames):
            ft = ftypes[i] if i < len(ftypes) else 'int'
            bt = base_types[i] if i < len(base_types) else 'int'
            fields.append({
                'name': fn,
                'type': ft,
                'storageType': bt,
                'size': _FIELD_SIZES.get(bt, 4),
                'comment': comments[i] if i < len(comments) else '',
            })

        schema_obj = {
            'section': section,
            'name': name,
            'columns': col,
            'rows': rows,
            'rowWidth': row_width,
            'keyWidth': key_width,
            'keyBytes': key_bytes,
            'blockSize': block_size,
            'fingerprint': fp,
            'fields': fields,
        }
        target = (out_dir / f'{name}.json') if section == 'core' else (out_dir / section / f'{name}.json')
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(json.dumps(schema_obj, indent=2, ensure_ascii=False), encoding='utf-8')
        index_list.append({
            'section': section,
            'name': name,
            'columns': col,
            'rows': rows,
            'file': f'{name}.json' if section == 'core' else f'{section}/{name}.json',
        })

    (out_dir / 'tables_schema_index.json').write_text(
        json.dumps({'total_tables': len(index_list), 'tables': index_list}, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )
    return len(index_list)


def export_azurconfig_and_sodata_schemas(cs_path: Path, out_dir: Path) -> Tuple[int, int]:
    """从 cs/il2cpp.cs 导出全部 234 个 IAzurConfig 结构体布局、枚举表与 5 类 ISOData Schema。"""
    structs, enums, enum_bases = load_azurconfig_schemas(cs_path)

    def _field_size(ftype: str) -> int:
        if ftype in _SCALAR_SIZES:
            return _SCALAR_SIZES[ftype]
        short = ftype.rsplit('.', 1)[-1]
        if short in _SCALAR_SIZES:
            return _SCALAR_SIZES[short]
        if ftype.startswith('ConfigArray<') or ftype.startswith('ConfigDictionary<') or short in structs:
            return 4
        if short in enums:
            return _ENUM_BASE_FMTS.get(enum_bases.get(short, 'int'), (4, '<i'))[0]
        return 4

    used_enums: Dict[str, Any] = {}
    struct_schemas: Dict[str, Any] = {}
    for sname, flist in sorted(structs.items()):
        off = 0
        fields = []
        for ftype, fname in flist:
            sz = _field_size(ftype)
            short = ftype.rsplit('.', 1)[-1]
            if short in enums and short not in used_enums:
                used_enums[short] = {
                    'baseType': enum_bases.get(short, 'int'),
                    'values': {str(k): v for k, v in sorted(enums[short].items())},
                }
            fields.append({
                'name': fname[:-2] if fname.endswith('VS') and ftype == 'VString' else fname,
                'type': ftype,
                'offset': off,
                'size': sz,
            })
            off += sz
        struct_schemas[sname] = {'bodySize': off, 'fields': fields}

    az_dir = out_dir / 'AzurConfig'
    az_dir.mkdir(parents=True, exist_ok=True)
    (az_dir / 'azurconfig_schemas.json').write_text(
        json.dumps({
            'struct_count': len(struct_schemas),
            'enum_count': len(used_enums),
            'structs': struct_schemas,
            'enums': used_enums,
        }, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )

    so_dir = out_dir / 'SOData'
    so_dir.mkdir(parents=True, exist_ok=True)
    sodata_spec = {
        'AssetInfosSOData': {
            'pattern': 'Visible/Brg/Data/assetInfos.asset',
            'fields': ['VString[] meshes', 'VString[] mats', 'VString[] hlods', 'Vector3Int[] hlodIdxes', 'VString[] prefabs'],
        },
        'CustomAniIndexerSOData': {
            'pattern': 'Character/ast_aniIndexer.asset',
            'fields': ['int32 baseAniCount', 'int32 aniCount', 'int32 faceAniCount', 'int32 capacity', 'NewAniItem[6*VString] items'],
        },
        'PartIndexerSOData': {
            'pattern': 'Character/ast_partIndexer.asset',
            'fields': ['int32 partItemCount', 'int32 baseBoneItemCount', 'BlitPartAssetItem[12B]', 'BlitBodyBoneAssetItem[8B]'],
        },
        'TimelineStateMachineAssetSOData': {
            'pattern': '*_stateMachine.asset',
            'fields': ['List<StateNodeSOData?> states', 'List<StateTransitionSOData?> transitions'],
        },
        'ColliderConfigData2SOData': {
            'pattern': '*_collider_config.asset',
            'fields': ['int32 version', 'byte[] _data (95B ColliderInfo2Runtime[])', 'int32[] lodMeshes', 'int32[] colliderLodStart', 'int32[] colliderLodCount', 'VString[] meshNames', 'VString[] soundNames'],
        },
    }
    (so_dir / 'sodata_schemas.json').write_text(
        json.dumps(sodata_spec, indent=2, ensure_ascii=False),
        encoding='utf-8',
    )
    return len(struct_schemas), len(used_enums)


def export_all_schemas(root_dir: Path, out_dir: Path) -> None:
    """导出全部离线 Schema：Proto(.proto) + ProtocalCs + AzurConfig/SOData。"""
    out_dir.mkdir(parents=True, exist_ok=True)
    cs_path = root_dir / 'cs' / 'il2cpp.cs'
    pb_dir = root_dir / 'MasterData' / 'Lua' / 'src' / 'proto'

    # 1. 还原 .proto 源文件
    f_cnt, m_cnt, e_cnt = export_proto_schemas(pb_dir, out_dir / 'Proto')
    if f_cnt:
        console.print(f"Proto 完成: {f_cnt} 文件 / {m_cnt} message / {e_cnt} enum")

    # 2. 提取 C# [ProtoContract] 协议与任务 AST Schema
    c_cnt = export_protocontract_schemas(cs_path, out_dir / 'ProtocalCs')
    if c_cnt:
        console.print(f"ProtoContract 完成: {c_cnt}")

    # 3. 提取 AzurConfig & SOData 结构体 Schema
    s_cnt, en_cnt = export_azurconfig_and_sodata_schemas(cs_path, out_dir)
    if s_cnt:
        console.print(f"AzurConfig/SOData Schema 完成: {s_cnt} struct / {en_cnt} enum")
