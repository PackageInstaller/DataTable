from __future__ import annotations
import argparse
import contextlib
import hashlib
import json
import math
import os
import re
import shutil
import struct
import subprocess
import tempfile
import time
from concurrent.futures import ThreadPoolExecutor, as_completed
from dataclasses import dataclass, field
from pathlib import Path
from typing import Any, Dict, List, Optional, Sequence, Tuple
try:
    import UnityPy
except Exception:
    UnityPy = None
try:
    from rich.console import Console
except Exception:
    Console = None
try:
    from VirtualCircleCommon import ASSETS_DIR, DEFAULT_JOBS, MASTER_DIR, ROOT_DIR, console as _COMMON_CONSOLE
except Exception:
    ROOT_DIR = Path(__file__).resolve().parent
    ASSETS_DIR = ROOT_DIR / 'Assets'
    MASTER_DIR = ROOT_DIR / 'MasterData'
    DEFAULT_JOBS = 8
    if Console is not None:
        _COMMON_CONSOLE = Console()
    else:

        class _PlainConsole:

            def print(self, *args: Any, **kwargs: Any) -> None:
                print(*args)
        _COMMON_CONSOLE = _PlainConsole()
_CONSOLE: Any = _COMMON_CONSOLE
LUA_MAGIC = b'\x1bLua'
LUA53_VERSION = 83
LUA53_LUAC_DATA = b'\x19\x93\r\n\x1a\n'
LUA53_HEADER_SIZE = 33
LUA53_INT = 22136
LUA53_NUM = 370.5
LUA_VERSION_NAMES: Dict[int, str] = {81: '5.1', 82: '5.2', 83: '5.3', 84: '5.4'}
LUA_SUFFIXES = ('.lua', '.luac')
BUNDLE_SUFFIXES = ('.bundle', '.ab', '.unity3d', '.assetbundle')
_PLAIN_FILE_NAMES = {'boot.config', 'runtimeinitializeonloads.json', 'scriptingassemblies.json', 'unity_app_guid'}
_PLAIN_SUFFIXES = ('.json', '.config', '.dat', '.guid', '.txt', '.xml', '.bytes', '.pdb', '.so', '.dll')
_MAX_SERIALIZED_SIZE = 512 * 1024 * 1024
_MAX_BUNDLE_SIZE = 128 * 1024 * 1024
_LUA_KEYWORD_RE = re.compile(b'\\b(local|function|end|return|then|else|elseif|for|do|while|repeat|until|require|nil|true|false|goto|break)\\b')
_LUA_FUNC_RE = re.compile(b'\\bfunction\\b')
_LUA_LOCAL_RE = re.compile(b'\\blocal\\b')
_LUA_RETURN_RE = re.compile(b'\\breturn\\b')
_LUA_START_PREFIXES = ('--', 'local ', 'local\t', 'local\r', 'local\n', 'function ', 'function(', 'return ', 'return{', 'return\n', 'return\r', 'require', 'if ', 'for ', 'while ', 'do ', 'do\n', 'do\r', '::', 'goto ')
_LUA_NAME_HINT_RE = re.compile('lua', re.IGNORECASE)

@dataclass
class _LuaCandidate:
    raw: bytes
    name: str = ''
    origin: str = 'unity'
    unity_file: str = ''
    path_id: int = 0
    container_keys: List[str] = field(default_factory=list)
    raw_rel: str = ''
    bundle_file: str = ''

    def origin_desc(self) -> str:
        if self.origin == 'file':
            return f'file:{self.raw_rel or self.name}'
        if self.origin == 'bundle':
            return f'bundle:{self.bundle_file}#{self.path_id}'
        return f'unity:{self.unity_file}#{self.path_id}'

@dataclass
class LuaContentInfo:
    kind: str = 'not_lua'
    lua_version: str = ''
    encryption: str = 'none'
    bytecode_valid: bool = False
    bytecode_problems: List[str] = field(default_factory=list)
    entropy: float = 0.0
    detail: str = ''
    decrypted: Optional[bytes] = None

@dataclass
class LuaFileRecord:
    rel_path: str
    content_kind: str
    source: str = ''
    name: str = ''
    unity_file: str = ''
    container_key: str = ''
    lua_version: str = ''
    encryption: str = 'none'
    bytecode_valid: bool = False
    bytecode_problems: List[str] = field(default_factory=list)
    entropy: float = 0.0
    size: int = 0
    sha256: str = ''
    output_sha256: str = ''
    line_count: int = 0
    crlf: bool = False
    non_ascii: int = 0
    encoding: str = ''
    status: str = 'pending'
    out_path: str = ''
    fallback_path: str = ''
    error: str = ''
    detail: str = ''

@dataclass
class LuaExportStats:
    ok: bool = True
    input_kind: str = ''
    source_desc: str = ''
    data_dir: str = ''
    out_dir: str = ''
    scanned_files: int = 0
    text_assets: int = 0
    lua_found: int = 0
    source_count: int = 0
    bytecode_count: int = 0
    encrypted_count: int = 0
    source_written: int = 0
    decompiled: int = 0
    extracted: int = 0
    skipped: int = 0
    failed: int = 0
    lua_related_ignored: int = 0
    scan_errors: int = 0
    elapsed_sec: float = 0.0
    records: List[LuaFileRecord] = field(default_factory=list)
    ignored: List[Dict[str, Any]] = field(default_factory=list)
    errors: List[str] = field(default_factory=list)
    scan_warnings: List[str] = field(default_factory=list)

    def as_dict(self) -> Dict[str, Any]:
        return {'ok': self.ok, 'input_kind': self.input_kind, 'source_desc': self.source_desc, 'data_dir': self.data_dir, 'out_dir': self.out_dir, 'scanned_files': self.scanned_files, 'text_assets': self.text_assets, 'lua_found': self.lua_found, 'source_count': self.source_count, 'bytecode_count': self.bytecode_count, 'encrypted_count': self.encrypted_count, 'source_written': self.source_written, 'decompiled': self.decompiled, 'extracted': self.extracted, 'skipped': self.skipped, 'failed': self.failed, 'lua_related_ignored': self.lua_related_ignored, 'scan_errors': self.scan_errors, 'elapsed_sec': self.elapsed_sec, 'files': [{'rel_path': r.rel_path, 'source': r.source, 'content_kind': r.content_kind, 'lua_version': r.lua_version, 'encryption': r.encryption, 'entropy': r.entropy, 'size': r.size, 'sha256': r.sha256, 'output_sha256': r.output_sha256, 'status': r.status, 'out_path': r.out_path, 'error': r.error} for r in self.records], 'errors': list(self.errors), 'scan_warnings': list(self.scan_warnings)}

@dataclass
class _UnityScan:
    candidates: List[_LuaCandidate] = field(default_factory=list)
    files_total: int = 0
    files_loaded: int = 0
    hash_files: int = 0
    split_files: int = 0
    other_files: int = 0
    skipped_plain: int = 0
    text_assets: int = 0
    textasset_files: int = 0
    objects_total: int = 0
    monoscript_objects: int = 0
    group_stats: Dict[str, Dict[str, int]] = field(default_factory=dict)
    errors: List[str] = field(default_factory=list)

    def summary(self) -> Dict[str, Any]:
        return {'files_total': self.files_total, 'files_loaded': self.files_loaded, 'hash_files': self.hash_files, 'split_files': self.split_files, 'other_files': self.other_files, 'skipped_plain': self.skipped_plain, 'text_assets': self.text_assets, 'textasset_files': self.textasset_files, 'objects_total': self.objects_total, 'monoscript_objects': self.monoscript_objects, 'group_stats': {k: dict(v) for k, v in self.group_stats.items()}, 'errors': list(self.errors)}

def _tmp_root() -> Path:
    for cand in (Path(tempfile.gettempdir()) / 'vc_lua',):
        try:
            cand.mkdir(parents=True, exist_ok=True)
            if os.access(cand, os.W_OK):
                return cand
        except OSError:
            continue
    return Path(tempfile.gettempdir())

def _write_bytes_atomic(path: Path, data: bytes) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    fd, tmp_name = tempfile.mkstemp(prefix='.tmp_', dir=str(path.parent))
    try:
        with os.fdopen(fd, 'wb') as f:
            f.write(data)
        os.replace(tmp_name, path)
    except Exception:
        try:
            os.unlink(tmp_name)
        except OSError:
            pass
        raise

def _write_text_atomic(path: Path, text: str) -> None:
    _write_bytes_atomic(path, text.encode('utf-8'))

def _sanitize_relpath(rel: str) -> str:
    rel = str(rel or '').replace('\\', '/').strip()
    rel = re.sub('^[A-Za-z]:', '', rel)
    parts: List[str] = []
    for part in rel.split('/'):
        part = part.strip()
        if part in ('', '.', '..'):
            continue
        part = re.sub('[<>:"|?*\\x00-\\x1f]', '_', part)
        parts.append(part)
    return '/'.join(parts)

def _ensure_lua_suffix(rel: str) -> str:
    low = rel.lower()
    if low.endswith('.luac'):
        return rel[:-5] + '.lua'
    if not low.endswith('.lua'):
        return rel + '.lua'
    return rel

def _is_lua_script_name(value: Optional[str]) -> bool:
    if not value:
        return False
    low = str(value).replace('\\', '/').lower().rstrip()
    return low.endswith(LUA_SUFFIXES)

def _bundle_base_name(name: str) -> str:
    return re.sub('\\.split\\d+$', '', name)

def _raw_lua_relpath(file: Path, base: Path) -> str:
    try:
        rel = file.relative_to(base).as_posix()
    except ValueError:
        rel = file.name
    changed = True
    while changed:
        changed = False
        low = rel.lower()
        for prefix in ('assets/bin/data/', 'assets/', 'rawfiles/', 'bin/data/'):
            if low.startswith(prefix):
                rel = rel[len(prefix):]
                changed = True
                break
    return _sanitize_relpath(rel) or file.name

def shannon_entropy(data: bytes, sample_size: int=65536) -> float:
    if not data:
        return 0.0
    chunk = data[:sample_size]
    counts = [0] * 256
    for b in chunk:
        counts[b] += 1
    n = len(chunk)
    entropy = 0.0
    for c in counts:
        if c:
            p = c / n
            entropy -= p * math.log2(p)
    return round(entropy, 4)

def looks_like_lua_source(data: bytes) -> bool:
    if not data or b'\x00' in data[:4096]:
        return False
    try:
        text = data.decode('utf-8-sig')
    except UnicodeDecodeError:
        return False
    stripped = text.lstrip(' \t\r\n')
    if not stripped:
        return False
    if stripped[0] in '{[<':
        return False
    low = stripped[:300].lower()
    if low.startswith(('<!doctype', '<html', '<?xml', '<svg')):
        return False
    if stripped.startswith('#!'):
        nl = stripped.find('\n')
        stripped = stripped[nl + 1:].lstrip(' \t\r\n') if nl >= 0 else ''
        if not stripped:
            return False
    head = data[:8192]
    printable = sum((1 for b in head if b in (9, 10, 13) or 32 <= b < 127 or b >= 128))
    if printable / max(1, len(head)) < 0.9:
        return False
    score = len(_LUA_KEYWORD_RE.findall(data))
    funcs = len(_LUA_FUNC_RE.findall(data))
    locals_ = len(_LUA_LOCAL_RE.findall(data))
    returns = bool(_LUA_RETURN_RE.search(data))
    starts = any((stripped.startswith(p) for p in _LUA_START_PREFIXES))
    if starts and score >= 1 and (funcs or locals_ or returns):
        return True
    if score >= 6 and funcs + locals_ >= 2 and returns:
        return True
    return False

def _looks_like_text_lua(data: bytes) -> bool:
    if data == b'':
        return True
    if b'\x00' in data[:4096]:
        return False
    try:
        text = data.decode('utf-8-sig')
    except UnicodeDecodeError:
        return False
    stripped = text.lstrip(' \t\r\n')
    if not stripped:
        return True
    if stripped[0] in '{[<':
        return False
    low = stripped[:300].lower()
    if low.startswith(('<!doctype', '<html', '<?xml', '<svg')):
        return False
    return True

def inspect_lua_bytecode(data: bytes) -> Dict[str, Any]:
    info: Dict[str, Any] = {'is_bytecode': data.startswith(LUA_MAGIC), 'version': None, 'version_name': '', 'valid_header': False, 'standard_lua53': False, 'problems': []}
    if not info['is_bytecode']:
        return info
    problems: List[str] = info['problems']
    if len(data) < 5:
        problems.append(f'长度不足（{len(data)} B，不足 5 B）')
        return info
    ver = data[4]
    info['version'] = ver
    info['version_name'] = LUA_VERSION_NAMES.get(ver, f'未知(0x{ver:02x})')
    if ver != LUA53_VERSION:
        problems.append(f"版本字节 0x{ver:02x}（{info['version_name']}），非期望的 Lua 5.3（0x53）")
    if len(data) < LUA53_HEADER_SIZE:
        problems.append(f'字节码头不足 {LUA53_HEADER_SIZE} 字节（实际 {len(data)} B）')
        return info
    if data[5] != 0:
        problems.append(f'format={data[5]}（标准应为 0）')
    if data[6:12] != LUA53_LUAC_DATA:
        problems.append(f'LUAC_DATA={data[6:12]!r}（标准应为 {LUA53_LUAC_DATA!r}）')
    sizes = data[12:17]
    if sizes[0] != 4 or sizes[2] != 4:
        problems.append(f'sizeof={sizes[0]}/{sizes[2]}')
    if sizes[1] not in (4, 8) or sizes[3] not in (4, 8) or sizes[4] not in (4, 8):
        problems.append(f'sizes={sizes[1]}/{sizes[3]}/{sizes[4]}')
    int_val = struct.unpack_from('<Q', data, 17)[0]
    if int_val != LUA53_INT:
        problems.append(f'LUAC_INT=0x{int_val:x}（标准应为 0x{LUA53_INT:x}，可能被魔改/加密）')
    num_val = struct.unpack_from('<d', data, 25)[0]
    if not abs(num_val - LUA53_NUM) < 1e-09:
        problems.append(f'LUAC_NUM={num_val!r}（标准应为 {LUA53_NUM}，可能被魔改/加密）')
    info['valid_header'] = not problems
    info['standard_lua53'] = not problems and ver == LUA53_VERSION
    return info

def try_xor_recover(data: bytes) -> Optional[Tuple[int, bytes, str]]:
    if not data:
        return None
    key = data[0] ^ LUA_MAGIC[0]
    if 1 <= key <= 255:
        dec = bytes((b ^ key for b in data))
        if dec.startswith(LUA_MAGIC):
            binfo = inspect_lua_bytecode(dec)
            if binfo['valid_header'] or len(dec) >= 5:
                return (key, dec, 'bytecode')
    sample = data[:8192]
    best: Optional[Tuple[int, int]] = None
    for k in range(1, 256):
        dec_sample = bytes((b ^ k for b in sample))
        if not looks_like_lua_source(dec_sample):
            continue
        score = len(_LUA_KEYWORD_RE.findall(dec_sample))
        if best is None or score > best[1]:
            best = (k, score)
    if best is not None:
        k = best[0]
        return (k, bytes((b ^ k for b in data)), 'source')
    return None

def classify_lua_content(data: bytes, name: str='', rel_hint: str='') -> LuaContentInfo:
    info = LuaContentInfo(entropy=shannon_entropy(data))
    lua_named = _is_lua_script_name(name) or _is_lua_script_name(rel_hint)
    lua_related = lua_named or bool(_LUA_NAME_HINT_RE.search(name or '')) or bool(_LUA_NAME_HINT_RE.search(rel_hint or ''))
    binfo = inspect_lua_bytecode(data)
    if binfo['is_bytecode']:
        info.kind = 'bytecode'
        info.lua_version = str(binfo['version_name'] or '')
        info.bytecode_valid = bool(binfo['valid_header'])
        info.bytecode_problems = list(binfo['problems'])
        if binfo['valid_header']:
            info.detail = f'标准 Lua {info.lua_version} 字节码（头校验通过）'
        else:
            info.detail = 'Lua 字节码头校验未通过：' + '；'.join(info.bytecode_problems)
        return info
    if looks_like_lua_source(data):
        info.kind = 'source'
        info.lua_version = 'Lua 源码'
        info.detail = '明文 Lua 源码'
        return info
    if lua_related:
        recovered = try_xor_recover(data)
        if recovered is not None:
            key, dec, inner = recovered
            info.encryption = f'xor0x{key:02x}'
            info.decrypted = dec
            if inner == 'bytecode':
                info.kind = 'encrypted_bytecode'
                binfo2 = inspect_lua_bytecode(dec)
                info.lua_version = str(binfo2['version_name'] or '')
                info.bytecode_valid = bool(binfo2['valid_header'])
                info.bytecode_problems = list(binfo2['problems'])
                info.detail = f'单字节 XOR 加密（key=0x{key:02x}），解密后为 Lua 字节码'
            else:
                info.kind = 'encrypted_source'
                info.lua_version = 'Lua 源码'
                info.detail = f'单字节 XOR 加密（key=0x{key:02x}），解密后为明文 Lua 源码'
            return info
        if lua_named and _looks_like_text_lua(data):
            info.kind = 'source'
            info.lua_version = 'Lua 源码'
            info.detail = '按 .lua/.luac 扩展名判定为明文 Lua 源码（启发式关键字较少）'
            return info
        if lua_named:
            info.kind = 'unknown'
            info.detail = f'名称为 Lua 但内容既非标准源码也非 Lua 5.3 字节码（熵 {info.entropy}，单字节 XOR 恢复失败）'
            return info
    return info

def _text_stats(data: bytes) -> Dict[str, Any]:
    try:
        text = data.decode('utf-8-sig')
    except UnicodeDecodeError:
        return {}
    lines = text.count('\n')
    if text and (not text.endswith('\n')):
        lines += 1
    return {'line_count': lines, 'crlf': '\r\n' in text, 'non_ascii': sum((1 for ch in text if ord(ch) > 127)), 'encoding': 'utf-8'}

def _looks_like_unity_data_dir(path: Path) -> bool:
    if not path.is_dir():
        return False
    if (path / 'globalgamemanagers').is_file():
        return True
    if any(path.glob('*.split0')):
        return True
    if (path / 'level0').is_file():
        return True
    try:
        for p in path.iterdir():
            if p.is_file() and re.fullmatch('[0-9a-f]{32}', p.name.lower()):
                return True
    except OSError:
        return False
    return False

def _detect_data_dir(base: Path) -> Optional[Path]:
    if not base.is_dir():
        return None
    candidates = [base / 'bin' / 'Data', base / 'Data', base / 'assets' / 'bin' / 'Data', base / 'rawfiles' / 'assets' / 'bin' / 'Data', base / 'rawfiles' / 'bin' / 'Data', base]
    seen: set = set()
    for cand in candidates:
        try:
            key = cand.resolve()
        except OSError:
            key = cand
        if key in seen:
            continue
        seen.add(key)
        if _looks_like_unity_data_dir(cand):
            return cand
    return None

def _iter_raw_lua_files(base: Path) -> List[Path]:
    if not base.is_dir():
        return []
    found: List[Path] = []
    for root, dirs, files in os.walk(base):
        dirs[:] = [d for d in dirs if d not in ('.git', '__pycache__')]
        for fname in files:
            low = fname.lower()
            if low.endswith(LUA_SUFFIXES):
                found.append(Path(root) / fname)
    return sorted(found)

def _iter_bundle_files(base: Path) -> List[Path]:
    if not base.is_dir():
        return []
    found: List[Path] = []
    for p in base.rglob('*'):
        if not p.is_file():
            continue
        if p.name.lower().endswith(BUNDLE_SUFFIXES):
            try:
                if p.stat().st_size <= _MAX_BUNDLE_SIZE:
                    found.append(p)
            except OSError:
                continue
    return sorted(found)

def _textasset_raw_bytes(data: Any) -> bytes:
    script = getattr(data, 'm_Script', None)
    if script is None:
        script = getattr(data, 'script', b'')
    if isinstance(script, str):
        return script.encode('utf-8', 'surrogateescape')
    return bytes(script or b'')

def _scan_unity_data_dir(data_dir: Path, con: Any) -> _UnityScan:
    result = _UnityScan()
    if UnityPy is None:
        result.errors.append('no UnityPy')
        return result
    try:
        all_files = [p for p in data_dir.rglob('*') if p.is_file()]
    except OSError as exc:
        result.errors.append(f'遍历数据目录失败: {exc}')
        return result
    unity_files: List[Path] = []
    for p in sorted(all_files):
        try:
            rel = p.relative_to(data_dir).as_posix()
        except ValueError:
            rel = p.name
        if rel.startswith('Managed/') or '/Managed/' in rel:
            result.skipped_plain += 1
            continue
        low = p.name.lower()
        if low.endswith(LUA_SUFFIXES):
            result.skipped_plain += 1
            continue
        if re.search('\\.split([1-9]\\d*)$', low):
            result.split_files += 1
            continue
        if low.endswith('.split0'):
            result.split_files += 1
            unity_files.append(p)
            continue
        if low in _PLAIN_FILE_NAMES or low.endswith(_PLAIN_SUFFIXES):
            result.skipped_plain += 1
            continue
        try:
            size = p.stat().st_size
        except OSError:
            result.skipped_plain += 1
            continue
        if size <= 0 or size > _MAX_SERIALIZED_SIZE:
            result.skipped_plain += 1
            continue
        unity_files.append(p)
    result.files_total = len(unity_files)
    for p in unity_files:
        rel = p.relative_to(data_dir).as_posix()
        base = _bundle_base_name(p.name)
        if re.fullmatch('[0-9a-f]{32}', p.name.lower()):
            result.hash_files += 1
        else:
            result.other_files += 1
        try:
            env = UnityPy.load(str(p))
        except Exception as exc:
            result.errors.append(f'{rel}: UnityPy 加载失败: {exc}')
            continue
        result.files_loaded += 1
        group = result.group_stats.setdefault(base, {'objects': 0, 'monoscript': 0, 'textasset': 0})
        has_textasset = False
        for obj in env.objects:
            result.objects_total += 1
            group['objects'] += 1
            type_name = obj.type.name
            if type_name == 'MonoScript':
                result.monoscript_objects += 1
                group['monoscript'] += 1
            elif type_name == 'TextAsset':
                result.text_assets += 1
                group['textasset'] += 1
                has_textasset = True
                try:
                    data = obj.read()
                    raw = _textasset_raw_bytes(data)
                    name = str(getattr(data, 'm_Name', '') or '')
                    result.candidates.append(_LuaCandidate(raw=raw, name=name, origin='unity', unity_file=base, path_id=int(obj.path_id)))
                except Exception as exc:
                    result.errors.append(f'{rel}#{obj.path_id}: TextAsset 读取失败: {exc}')
        if has_textasset:
            result.textasset_files += 1
    return result

def _resolve_pptr_textasset(pptr: Any) -> Optional[Tuple[str, bytes]]:
    try:
        target = pptr.read()
    except Exception:
        return None
    if target is None:
        return None
    script = getattr(target, 'm_Script', None)
    if script is None:
        return None
    raw = script.encode('utf-8', 'surrogateescape') if isinstance(script, str) else bytes(script)
    return (str(getattr(target, 'm_Name', '') or ''), raw)

def _map_resource_paths(data_dir: Path, candidates: List[_LuaCandidate], con: Any) -> Dict[str, Any]:
    info: Dict[str, Any] = {'available': False, 'container_count': 0, 'mapped_entries': 0, 'lua_entries': [], 'errors': []}
    gm_path: Optional[Path] = data_dir / 'globalgamemanagers'
    if not gm_path.is_file():
        gm_path = next((p for p in data_dir.rglob('globalgamemanagers') if p.is_file()), None)
    if gm_path is None:
        info['errors'].append('no globalgamemanagers')
        return info
    if UnityPy is None:
        info['errors'].append('no UnityPy')
        return info
    try:
        env = UnityPy.load(str(gm_path))
        rm_obj = next((o for o in env.objects if o.type.name == 'ResourceManager'), None)
        if rm_obj is None:
            info['errors'].append('no ResourceManager')
            return info
        rm = rm_obj.read()
        container = list(getattr(rm, 'm_Container', None) or [])
        info['container_count'] = len(container)
        gm_file = getattr(rm, 'assets_file', None)
        externals = list(getattr(gm_file, 'externals', None) or [])
        index: Dict[Tuple[str, int], _LuaCandidate] = {(c.unity_file, c.path_id): c for c in candidates if c.origin == 'unity'}
        by_name_hash: Dict[Tuple[str, str], _LuaCandidate] = {}
        for c in candidates:
            if c.origin == 'unity':
                by_name_hash.setdefault((c.name, hashlib.sha256(c.raw).hexdigest()), c)
        info['available'] = True
        for entry in container:
            try:
                key, pptr = entry
            except Exception:
                continue
            key_str = str(key)
            file_id = int(getattr(pptr, 'm_FileID', 0) or 0)
            path_id = int(getattr(pptr, 'm_PathID', 0) or 0)
            external = ''
            if 0 < file_id <= len(externals):
                ext_path = str(getattr(externals[file_id - 1], 'path', '') or '')
                external = ext_path.replace('\\', '/').rsplit('/', 1)[-1]
            elif file_id == 0:
                external = _bundle_base_name(gm_path.name)
            cand = index.get((external, path_id))
            if cand is not None and key_str not in cand.container_keys:
                cand.container_keys.append(key_str)
            if cand is not None:
                info['mapped_entries'] += 1
            if 'lua' in key_str.lower():
                if cand is None:
                    resolved = _resolve_pptr_textasset(pptr)
                    if resolved is not None:
                        rname, rraw = resolved
                        cand = by_name_hash.get((rname, hashlib.sha256(rraw).hexdigest()))
                        if cand is not None and key_str not in cand.container_keys:
                            cand.container_keys.append(key_str)
                            info['mapped_entries'] += 1
                info['lua_entries'].append({'key': key_str, 'file_id': file_id, 'path_id': path_id, 'external': external, 'textasset_name': cand.name if cand is not None else '', 'mapped': cand is not None})
        return info
    except Exception as exc:
        info['errors'].append(f'解析 ResourceManager 失败: {exc}')
        return info

def _find_container_path(obj: Any) -> str:
    try:
        assets_file = obj.assets_file
        container = getattr(assets_file, '_container', None)
        if container is not None:
            path_dict = getattr(container, 'path_dict', None) or {}
            key = path_dict.get(obj.path_id)
            if key:
                return str(key)
            for k, asset_info in getattr(container, 'container', None) or []:
                try:
                    asset = getattr(asset_info, 'asset', None)
                    if asset is not None and getattr(asset, 'path_id', None) == obj.path_id:
                        return str(k)
                except Exception:
                    continue
    except Exception:
        pass
    return ''

def _scan_bundles(base: Path, con: Any) -> Tuple[List[_LuaCandidate], Dict[str, Any]]:
    info: Dict[str, Any] = {'enabled': True, 'bundles_found': 0, 'bundles_scanned': 0, 'text_assets': 0, 'errors': []}
    candidates: List[_LuaCandidate] = []
    files = _iter_bundle_files(base)
    info['bundles_found'] = len(files)
    if UnityPy is None:
        info['errors'].append('no UnityPy')
        return (candidates, info)
    for p in files:
        try:
            rel = p.relative_to(base).as_posix()
        except ValueError:
            rel = p.name
        try:
            with open(p, 'rb') as f:
                magic = f.read(16)
        except OSError as exc:
            info['errors'].append(f'{rel}: {exc}')
            continue
        if not magic.startswith((b'UnityFS', b'UnityWeb', b'UnityRaw')):
            info['errors'].append(f'{rel}: not plain UnityFS')
            continue
        try:
            env = UnityPy.load(str(p))
        except Exception as exc:
            info['errors'].append(f'{rel}: UnityPy 加载失败: {exc}')
            continue
        info['bundles_scanned'] += 1
        for obj in env.objects:
            if obj.type.name != 'TextAsset':
                continue
            try:
                data = obj.read()
                raw = _textasset_raw_bytes(data)
                name = str(getattr(data, 'm_Name', '') or '')
                key = _find_container_path(obj)
                info['text_assets'] += 1
                candidates.append(_LuaCandidate(raw=raw, name=name, origin='bundle', bundle_file=rel, path_id=int(obj.path_id), container_keys=[key] if key else []))
            except Exception as exc:
                info['errors'].append(f'{rel}#{obj.path_id}: TextAsset 读取失败: {exc}')
    return (candidates, info)

def _find_unluac_cmd() -> List[str]:
    env_bin = os.environ.get('UNLUAC_BIN', '').strip()
    cands: List[str] = [env_bin] if env_bin else []
    cands.extend(['/usr/bin/unluac', shutil.which('unluac') or ''])
    unluac_bin = next((c for c in cands if c and Path(c).is_file()), '')
    if not unluac_bin:
        raise FileNotFoundError('未找到 unluac（请安装 /usr/bin/unluac 或设置 UNLUAC_BIN）')
    java_bin = shutil.which('java')
    if java_bin and (not unluac_bin.endswith('.jar')):
        try:
            head = Path(unluac_bin).read_bytes()[:512].decode('utf-8', 'ignore')
            for tok in head.replace('"', ' ').replace("'", ' ').split():
                if tok.endswith('.jar') and Path(tok).is_file():
                    return [java_bin, '-XX:-UsePerfData', '-jar', tok]
        except Exception:
            pass
    elif java_bin and unluac_bin.endswith('.jar'):
        return [java_bin, '-XX:-UsePerfData', '-jar', unluac_bin]
    return [unluac_bin]

def _preferred_container_key(cand: _LuaCandidate) -> str:
    keys = [k for k in cand.container_keys if k]
    if not keys:
        return ''
    lua_keys = [k for k in keys if k.lower().endswith(LUA_SUFFIXES)]
    if lua_keys:
        return sorted(lua_keys, key=lambda k: (k.count('..'), len(k)))[0]
    return sorted(keys, key=lambda k: (k.count('..'), len(k)))[0]

def _choose_rel_path(cand: _LuaCandidate, container_key: str, info: LuaContentInfo) -> str:
    if cand.raw_rel:
        return _ensure_lua_suffix(_sanitize_relpath(cand.raw_rel))
    key = _sanitize_relpath(container_key) if container_key else ''
    if key:
        if cand.origin == 'bundle':
            low = key.lower()
            if low.startswith('assets/'):
                key = key[len('assets/'):]
            elif low.startswith('resources/'):
                key = key[len('resources/'):]
        return _ensure_lua_suffix(key)
    nm = _sanitize_relpath(cand.name)
    if nm:
        return _ensure_lua_suffix(nm)
    base = _sanitize_relpath(cand.unity_file or cand.bundle_file or 'unknown').replace('/', '_') or 'unknown'
    return f'Unknown/{base}_{cand.path_id or 0}.lua'

def _fallback_luac_path(out_dir: Path, rel_path: str) -> Path:
    if rel_path.lower().endswith('.lua'):
        return out_dir / (rel_path[:-4] + '.luac')
    return out_dir / (rel_path + '.luac')

def _unluac_one(idx: int, record: LuaFileRecord, raw: bytes, cmd: List[str], temp_dir: Path) -> Tuple[bool, Optional[bytes], str]:
    safe = re.sub('[^0-9A-Za-z_.-]', '_', record.rel_path)[-80:] or f'f{idx}'
    luac_path = temp_dir / f'{idx}_{safe}.luac'
    out_path = temp_dir / f'{idx}_{safe}.lua'
    luac_path.write_bytes(raw)
    attempts: List[Tuple[str, List[str]]] = [('--rawstring', [*cmd, '--rawstring', '--output', str(out_path), str(luac_path)]), ('--output', [*cmd, '--output', str(out_path), str(luac_path)]), ('stdout', [*cmd, str(luac_path)])]
    last_err = ''
    for tag, argv in attempts:
        try:
            if out_path.exists():
                out_path.unlink()
        except OSError:
            pass
        try:
            proc = subprocess.run(argv, capture_output=True, timeout=60, check=False)
        except Exception as exc:
            last_err = f'{tag}: {exc}'
            continue
        if proc.returncode == 0:
            data: bytes = b''
            if out_path.is_file():
                try:
                    data = out_path.read_bytes()
                except OSError:
                    data = b''
            if not data and tag == 'stdout':
                data = proc.stdout or b''
            if data and data.strip():
                return (True, data, '')
            last_err = f'{tag}: unluac 输出为空（rc={proc.returncode}）'
        else:
            err = (proc.stderr or b'').decode('utf-8', 'replace').strip() or f'exit={proc.returncode}'
            last_err = f'{tag}: {err}'
    return (False, None, last_err)

def export_lua(assets_dir: Optional[Path]=None, master_dir: Optional[Path]=None, *, out_dir: Optional[Path]=None, force: bool=False, scan_bundles: bool=False, jobs: int=DEFAULT_JOBS, console: Any=None) -> LuaExportStats:
    con = console if console is not None else _CONSOLE
    started = time.time()
    if out_dir is not None:
        out_dir_p = Path(out_dir)
    elif master_dir is not None:
        m = Path(master_dir)
        out_dir_p = m if m.name.lower() == 'lua' else m / 'Lua'
    else:
        out_dir_p = MASTER_DIR / 'Lua'
    assets_arg = Path(assets_dir) if assets_dir else ASSETS_DIR
    assets_is_dir = assets_arg.is_dir()
    stats = LuaExportStats(out_dir=str(out_dir_p))
    with contextlib.ExitStack() as stack:
        data_dir: Optional[Path] = None
        input_kind = ''
        source_desc = ''
        assets_data_dir = _detect_data_dir(assets_arg) if assets_is_dir else None
        if assets_data_dir is not None:
            data_dir = assets_data_dir
            input_kind = 'assets'
            source_desc = f'Assets/bin/Data: {data_dir}'
        else:
            input_kind = 'files'
            source_desc = f'仅扫描目录中的 .lua/.luac 文件: {assets_arg}'
        raw_candidates: List[_LuaCandidate] = []
        raw_files_list: List[str] = []
        seen_raw: set = set()
        bases: List[Path] = []
        if assets_is_dir:
            bases.append(assets_arg)
        if data_dir is not None:
            inside = False
            if assets_is_dir:
                try:
                    dd = data_dir.resolve()
                    aa = assets_arg.resolve()
                    inside = dd == aa or aa in dd.parents
                except OSError:
                    inside = False
            if not inside:
                bases.append(data_dir)
        for base in bases:
            for f in _iter_raw_lua_files(base):
                try:
                    rp = f.resolve()
                except OSError:
                    rp = f
                if rp in seen_raw:
                    continue
                seen_raw.add(rp)
                raw_files_list.append(str(f))
                try:
                    raw = f.read_bytes()
                except OSError as exc:
                    stats.scan_warnings.append(f'读取 {f} 失败: {exc}')
                    continue
                rel = _raw_lua_relpath(f, base)
                raw_candidates.append(_LuaCandidate(raw=raw, name=f.name, origin='file', raw_rel=rel, unity_file=str(f)))
        if data_dir is None and (not raw_candidates):
            msg = '未找到 Assets/bin/Data 或 .lua/.luac 文件'
            stats.ok = False
            stats.failed = 1
            stats.errors.append(msg)
            stats.elapsed_sec = round(time.time() - started, 2)
            con.print(f'错误: {msg}')
            return stats
        unity_scan: Optional[_UnityScan] = None
        resource_map: Dict[str, Any] = {}
        textasset_candidates: List[_LuaCandidate] = []
        if data_dir is not None:
            unity_scan = _scan_unity_data_dir(data_dir, con)
            textasset_candidates = unity_scan.candidates
            resource_map = _map_resource_paths(data_dir, textasset_candidates, con)
        bundle_candidates: List[_LuaCandidate] = []
        bundle_info: Dict[str, Any] = {'enabled': bool(scan_bundles)}
        if scan_bundles and assets_is_dir:
            bundle_candidates, bundle_info = _scan_bundles(assets_arg, con)
        for w in (unity_scan.errors if unity_scan else [])[:8]:
            stats.scan_warnings.append(f'unity: {w}')
        for w in (resource_map.get('errors') or [])[:8]:
            stats.scan_warnings.append(f'resource: {w}')
        for w in (bundle_info.get('errors') or [])[:8]:
            stats.scan_warnings.append(f'bundle: {w}')
        con.print(f'Lua 数据源 {source_desc}')
        if unity_scan is not None:
            con.print(f'Unity: {unity_scan.files_loaded}/{unity_scan.files_total}, objects {unity_scan.objects_total}, TextAsset {unity_scan.text_assets}')
        if resource_map.get('available'):
            con.print(f"ResourceManager: {resource_map.get('container_count', 0)} keys, {resource_map.get('mapped_entries', 0)} mapped")
        if raw_candidates:
            con.print(f'raw files: {len(raw_candidates)}')
        if scan_bundles:
            con.print(f"Bundle: {bundle_info.get('bundles_scanned', 0)} scanned, TextAsset {bundle_info.get('text_assets', 0)}")
        all_candidates = raw_candidates + textasset_candidates + bundle_candidates
        records_by_rel: Dict[str, LuaFileRecord] = {}
        payloads: Dict[str, bytes] = {}
        ignored: List[Dict[str, Any]] = []
        extra_errors: List[str] = []
        for cand in all_candidates:
            if cand.raw is None:
                continue
            key = _preferred_container_key(cand)
            hint = key or cand.raw_rel or cand.name
            info = classify_lua_content(cand.raw, cand.name, hint)
            lua_named = _is_lua_script_name(cand.name) or _is_lua_script_name(key) or _is_lua_script_name(cand.raw_rel)
            lua_related = lua_named or bool(_LUA_NAME_HINT_RE.search(cand.name or '')) or bool(_LUA_NAME_HINT_RE.search(key or ''))
            if info.kind == 'not_lua':
                if lua_related and (not lua_named):
                    ignored.append({'name': cand.name, 'rel_key': key, 'source': cand.origin_desc(), 'unity_file': cand.unity_file, 'path_id': cand.path_id, 'size': len(cand.raw), 'sha256': hashlib.sha256(cand.raw).hexdigest(), 'entropy': info.entropy, 'reason': '名称含 lua 但内容不是 Lua 源码/字节码（配置或其他二进制），不作为 Lua 脚本导出'})
                continue
            rel = _choose_rel_path(cand, key, info)
            raw_sha = hashlib.sha256(cand.raw).hexdigest()
            if rel in records_by_rel:
                prev = records_by_rel[rel]
                if prev.sha256 == raw_sha:
                    continue
                extra_errors.append(f'相对路径冲突 {rel}: 保留 {prev.source}，忽略 {cand.origin_desc()}')
                continue
            out_bytes = info.decrypted if info.decrypted is not None else cand.raw
            rec = LuaFileRecord(rel_path=rel, content_kind=info.kind, source=cand.origin_desc(), name=cand.name, unity_file=cand.unity_file or cand.bundle_file, container_key=key, lua_version=info.lua_version, encryption=info.encryption, bytecode_valid=info.bytecode_valid, bytecode_problems=list(info.bytecode_problems), entropy=info.entropy, size=len(cand.raw), sha256=raw_sha, detail=info.detail)
            if info.kind in ('source', 'encrypted_source'):
                ts = _text_stats(out_bytes)
                rec.line_count = int(ts.get('line_count', 0))
                rec.crlf = bool(ts.get('crlf', False))
                rec.non_ascii = int(ts.get('non_ascii', 0))
                rec.encoding = str(ts.get('encoding', ''))
            records_by_rel[rel] = rec
            payloads[rel] = out_bytes
        records = sorted(records_by_rel.values(), key=lambda r: r.rel_path)
        stats.input_kind = input_kind
        stats.source_desc = source_desc
        stats.data_dir = str(data_dir) if data_dir is not None else ''
        stats.scanned_files = (unity_scan.files_loaded if unity_scan else 0) + int(bundle_info.get('bundles_scanned', 0) or 0)
        stats.text_assets = (unity_scan.text_assets if unity_scan else 0) + int(bundle_info.get('text_assets', 0) or 0)
        stats.scan_errors = (len(unity_scan.errors) if unity_scan else 0) + len(resource_map.get('errors') or []) + len(bundle_info.get('errors') or [])
        stats.records = records
        stats.ignored = ignored
        stats.lua_found = len(records)
        stats.source_count = sum((1 for r in records if r.content_kind in ('source', 'encrypted_source')))
        stats.bytecode_count = sum((1 for r in records if r.content_kind in ('bytecode', 'encrypted_bytecode')))
        stats.encrypted_count = sum((1 for r in records if r.encryption != 'none'))
        stats.lua_related_ignored = len(ignored)
        stats.errors.extend(extra_errors)
        for r in records:
            if r.content_kind == 'unknown':
                r.status = 'failed'
                r.error = r.detail or '无法识别的 Lua 内容'
                stats.failed += 1
                stats.errors.append(f'{r.rel_path}: {r.error}')
        out_dir_p.mkdir(parents=True, exist_ok=True)
        source_records = [r for r in records if r.content_kind in ('source', 'encrypted_source')]
        bytecode_records = [r for r in records if r.content_kind in ('bytecode', 'encrypted_bytecode')]
        for r in source_records:
            target = out_dir_p / r.rel_path
            data = payloads[r.rel_path]
            try:
                existing = target.read_bytes() if target.is_file() else None
            except OSError:
                existing = None
            if existing == data and (not force):
                r.status = 'skipped'
                r.out_path = str(target)
                r.output_sha256 = hashlib.sha256(data).hexdigest()
                stats.skipped += 1
                continue
            try:
                _write_bytes_atomic(target, data)
                r.status = 'extracted'
                r.out_path = str(target)
                r.output_sha256 = hashlib.sha256(data).hexdigest()
                stats.extracted += 1
                stats.source_written += 1
            except OSError as exc:
                r.status = 'failed'
                r.error = f'写入失败: {exc}'
                stats.failed += 1
                stats.errors.append(f'{r.rel_path}: {r.error}')
        pending: List[LuaFileRecord] = []
        for r in bytecode_records:
            target = out_dir_p / r.rel_path
            if target.is_file() and (not force):
                r.status = 'skipped'
                r.out_path = str(target)
                try:
                    r.output_sha256 = hashlib.sha256(target.read_bytes()).hexdigest()
                except OSError:
                    r.output_sha256 = ''
                stats.skipped += 1
                continue
            pending.append(r)
        if pending:
            unluac_cmd: Optional[List[str]] = None
            cmd_error = ''
            try:
                unluac_cmd = _find_unluac_cmd()
            except Exception as exc:
                cmd_error = str(exc)
            if unluac_cmd is None:
                for r in pending:
                    r.status = 'failed'
                    r.error = cmd_error or '未找到 unluac'
                    fb = _fallback_luac_path(out_dir_p, r.rel_path)
                    try:
                        _write_bytes_atomic(fb, payloads[r.rel_path])
                        r.fallback_path = str(fb)
                    except OSError:
                        pass
                    stats.failed += 1
                    stats.errors.append(f'{r.rel_path}: {r.error}')
            else:
                with tempfile.TemporaryDirectory(prefix='unluac_', dir=str(_tmp_root())) as td:
                    job_list = [(idx, r, payloads[r.rel_path]) for idx, r in enumerate(pending)]
                    workers = min(max(1, int(jobs or 1)), len(job_list))
                    with ThreadPoolExecutor(max_workers=workers) as ex:
                        futs = {ex.submit(_unluac_one, idx, r, raw, unluac_cmd, Path(td)): r for idx, r, raw in job_list}
                        for fut in as_completed(futs):
                            r = futs[fut]
                            try:
                                ok, out_bytes, err = fut.result()
                            except Exception as exc:
                                ok, out_bytes, err = (False, None, str(exc))
                            if ok and out_bytes:
                                target = out_dir_p / r.rel_path
                                try:
                                    _write_bytes_atomic(target, out_bytes)
                                    r.status = 'decompiled'
                                    r.out_path = str(target)
                                    r.output_sha256 = hashlib.sha256(out_bytes).hexdigest()
                                    stats.decompiled += 1
                                    stats.extracted += 1
                                except OSError as exc:
                                    r.status = 'failed'
                                    r.error = f'反编译输出写入失败: {exc}'
                                    stats.failed += 1
                                    stats.errors.append(f'{r.rel_path}: {r.error}')
                            else:
                                r.status = 'failed'
                                r.error = err or 'unluac 反编译失败'
                                fb = _fallback_luac_path(out_dir_p, r.rel_path)
                                try:
                                    _write_bytes_atomic(fb, payloads[r.rel_path])
                                    r.fallback_path = str(fb)
                                except OSError:
                                    pass
                                stats.failed += 1
                                stats.errors.append(f'{r.rel_path}: {r.error}')
        stats.ok = stats.failed == 0
        stats.elapsed_sec = round(time.time() - started, 2)
        con.print(f'Lua: {stats.lua_found}, ok {stats.extracted}, skip {stats.skipped}, fail {stats.failed} -> {out_dir_p}')
        for r in stats.records:
            tag = {'extracted': '提取', 'decompiled': '反编译', 'skipped': '跳过', 'failed': '失败'}.get(r.status, r.status)
            extra = f', {r.lua_version}' if r.lua_version else ''
            if r.encryption != 'none':
                extra += f', {r.encryption}'
            con.print(f'  {tag} {r.rel_path}（{r.size} B{extra}）')
            if r.status == 'failed' and r.error:
                con.print(f'    {r.error}')
        for ig in stats.ignored:
            con.print(f"  忽略 {ig.get('name') or ig.get('rel_key')}（{ig.get('source')}，{ig.get('size')} B，非 Lua 脚本）")
        for w in stats.scan_warnings[:5]:
            con.print(f'  扫描警告: {w}')
        if len(stats.scan_warnings) > 5:
            con.print(f'  +{len(stats.scan_warnings) - 5} warnings')
        for err in stats.errors[:5]:
            con.print(f'  错误: {err}')
        if len(stats.errors) > 5:
            con.print(f'  +{len(stats.errors) - 5} errors')
        return stats

def _arg_value(args: Any, *names: str, default: Any=None) -> Any:
    for name in names:
        if isinstance(args, dict):
            value = args.get(name)
        else:
            value = getattr(args, name, None)
        if value is not None and value != '':
            return value
    return default

def run_lua(args: Any) -> int:
    assets_dir = _arg_value(args, 'assets_dir', 'assets', 'assets_path')
    master_dir = _arg_value(args, 'master', 'master_dir', 'master_path')
    out_dir = _arg_value(args, 'out_dir', 'out', 'lua_dir', 'lua_out_dir', 'lua_output')
    force = bool(_arg_value(args, 'force', 'overwrite', default=False))
    scan_bundles = bool(_arg_value(args, 'scan_bundles', default=False))
    jobs_raw = _arg_value(args, 'jobs', default=DEFAULT_JOBS)
    try:
        jobs = int(jobs_raw)
    except (TypeError, ValueError):
        jobs = DEFAULT_JOBS
    try:
        stats = export_lua(assets_dir, master_dir, out_dir=out_dir, force=force, scan_bundles=scan_bundles, jobs=jobs)
    except Exception as exc:
        _CONSOLE.print(f'Lua 提取失败: {type(exc).__name__}: {exc}')
        return 1
    return 0 if stats.ok else 1

def _build_arg_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(description='虚环 Lua 提取')
    parser.add_argument('--assets', type=Path, default=None, help='Assets 目录或 Assets/bin/Data')
    parser.add_argument('--master', type=Path, default=None, help='MasterData 根目录')
    parser.add_argument('--out', type=Path, default=None, help='输出目录')
    parser.add_argument('--force', action='store_true', help='强制重写')
    parser.add_argument('--scan-bundles', action='store_true', help='扫描明文 UnityFS bundle')
    parser.add_argument('--jobs', type=int, default=DEFAULT_JOBS, help='并行数')
    return parser

def main(argv: Optional[Sequence[str]]=None) -> int:
    from VirtualCircleCommon import ensure_assets
    ensure_assets()
    return run_lua(_build_arg_parser().parse_args(argv))
if __name__ == '__main__':
    raise SystemExit(main())
