from __future__ import annotations
import json
import re
import time
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Sequence, Tuple
ROOT_DIR = Path(__file__).resolve().parent
EXTRA_SUBDIR = 'ExtraConfigs'

def _jsonable(value: Any) -> Any:
    if value is None or isinstance(value, (str, int, float, bool)):
        return value
    if isinstance(value, dict):
        return {str(k): _jsonable(v) for k, v in value.items()}
    if isinstance(value, (list, tuple, set)):
        return [_jsonable(v) for v in value]
    if isinstance(value, (bytes, bytearray, memoryview)):
        return {'__bytes_hex__': bytes(value).hex()}
    if hasattr(value, '__dict__'):
        return _jsonable(vars(value))
    return str(value)

def _safe_name(name: str, fallback: str='unnamed') -> str:
    name = re.sub('[\\\\/:*?"<>|\\r\\n\\t]+', '_', str(name or '')).strip(' .')
    return name or fallback

def _decode_script(value: Any) -> Tuple[Optional[str], bytes]:
    if isinstance(value, str):
        try:
            return (value, value.encode('utf-8'))
        except UnicodeEncodeError:
            try:
                raw = value.encode('utf-8', 'surrogateescape')
            except UnicodeEncodeError:
                raw = value.encode('utf-8', 'replace')
            return (None, raw)
    if isinstance(value, (bytes, bytearray, memoryview)):
        raw = bytes(value)
        try:
            return (raw.decode('utf-8-sig'), raw)
        except UnicodeDecodeError:
            return (None, raw)
    if value is None:
        return (None, b'')
    s = str(value)
    return (s, s.encode('utf-8'))

def _looks_binary(raw: bytes) -> bool:
    if not raw:
        return False
    sample = raw[:4096]
    if b'\x00' in sample:
        return True
    try:
        sample.decode('utf-8')
        return False
    except UnicodeDecodeError:
        return True

class ExtraExporter:

    def __init__(self, assets_dir: Path, master_dir: Path, force: bool=False):
        self.assets_dir = assets_dir
        self.master_dir = master_dir
        self.out_root = master_dir / EXTRA_SUBDIR
        self.force = force
        self.entries: List[Dict[str, Any]] = []
        self.skipped: List[Dict[str, Any]] = []
        self.errors: List[Dict[str, Any]] = []
        self.counts: Dict[str, int] = {'loose_json': 0, 'bin_data_textassets': 0, 'bundle_textassets': 0, 'scriptable_objects': 0, 'skipped_lua': 0, 'errors': 0}
        self._seen: Dict[str, int] = {}

    def _write_bytes(self, path: Path, data: bytes) -> bool:
        if path.exists() and (not self.force):
            return False
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_bytes(data)
        return True

    def _write_json(self, path: Path, obj: Any) -> bool:
        text = json.dumps(_jsonable(obj), ensure_ascii=False, indent=2) + '\n'
        return self._write_bytes(path, text.encode('utf-8'))

    def _unique_path(self, path: Path, suffix: str='') -> Path:
        key = str(path)
        if key not in self._seen:
            self._seen[key] = 0
            return path
        self._seen[key] += 1
        return path.with_name(f'{path.stem}_{suffix or self._seen[key]}{path.suffix}')

    def _record(self, kind: str, source: str, name: str, output: Path, size: int, extra: Optional[Dict[str, Any]]=None) -> None:
        rel = output.relative_to(self.master_dir).as_posix()
        item: Dict[str, Any] = {'kind': kind, 'source': source, 'name': name, 'output': rel, 'bytes': size}
        if extra:
            item.update(extra)
        self.entries.append(item)

    def export_loose_json(self) -> None:
        candidates: List[Tuple[Path, Path]] = []
        loose_map = [(self.assets_dir / 'VideoConfig' / 'VideoBackgroundConfig.json', Path('VideoConfig/VideoBackgroundConfig.json')), (self.assets_dir / 'aa' / 'settings.json', Path('Addressables/settings.json')), (self.assets_dir / 'bin' / 'Data' / 'RuntimeInitializeOnLoads.json', Path('bin_Data_loose/RuntimeInitializeOnLoads.json')), (self.assets_dir / 'bin' / 'Data' / 'ScriptingAssemblies.json', Path('bin_Data_loose/ScriptingAssemblies.json'))]
        candidates.extend(loose_map)
        for p in sorted((self.assets_dir / 'AutoTestCases').glob('*.json')) if (self.assets_dir / 'AutoTestCases').is_dir() else []:
            candidates.append((p, Path('AutoTestCases') / p.name))
        for src, rel in candidates:
            if not src.is_file():
                continue
            try:
                obj = json.loads(src.read_text(encoding='utf-8-sig'))
            except Exception as exc:
                self.errors.append({'kind': 'loose_json', 'source': str(src), 'error': f'{type(exc).__name__}: {exc}'})
                continue
            out = self.out_root / rel
            self._write_json(out, obj)
            self.counts['loose_json'] += 1
            self._record('loose_json', src.relative_to(self.assets_dir).as_posix(), src.name, out, out.stat().st_size if out.exists() else 0)

    def export_bin_data(self) -> None:
        data_dir = self.assets_dir / 'bin' / 'Data'
        if not data_dir.is_dir():
            return
        import UnityPy
        for p in sorted(data_dir.iterdir()):
            if not p.is_file():
                continue
            try:
                env = UnityPy.load(str(p))
            except Exception:
                continue
            for obj in env.objects:
                try:
                    type_name = obj.type.name
                except Exception:
                    continue
                if type_name == 'TextAsset':
                    try:
                        asset = obj.read()
                        name = str(getattr(asset, 'm_Name', '') or 'TextAsset')
                        if name.lower().endswith('.lua'):
                            self.counts['skipped_lua'] += 1
                            self.skipped.append({'kind': 'bin_data_lua', 'source': p.name, 'name': name, 'reason': 'Lua 已由 VirtualCircleLua 导出到 MasterData/Lua'})
                            continue
                        text, raw = _decode_script(getattr(asset, 'm_Script', b''))
                        out_base = self.out_root / 'bin_Data'
                        json_obj = None
                        if text is not None:
                            stripped = text.lstrip('\ufeff \t\r\n')
                            if stripped[:1] in ('{', '['):
                                try:
                                    json_obj = json.loads(stripped)
                                except Exception:
                                    json_obj = None
                        if json_obj is not None:
                            out = self._unique_path(out_base / f'{_safe_name(name)}.json')
                            self._write_json(out, json_obj)
                            self._record('bin_data_textasset', p.name, name, out, out.stat().st_size if out.exists() else 0, {'format': 'json'})
                        else:
                            if text is not None and stripped.lower().startswith(('<!doctype html', '<html')):
                                ext = '.html'
                                data = text.encode('utf-8')
                            elif text is not None and (not _looks_binary(raw)):
                                ext = '.txt'
                                data = text.encode('utf-8')
                            else:
                                ext = '.bytes'
                                data = raw
                            out = self._unique_path(out_base / 'raw' / f'{_safe_name(name)}{ext}')
                            self._write_bytes(out, data)
                            self._record('bin_data_textasset_raw', p.name, name, out, len(data), {'format': 'raw'})
                        self.counts['bin_data_textassets'] += 1
                    except Exception as exc:
                        self.errors.append({'kind': 'bin_data_textasset', 'source': p.name, 'error': f'{type(exc).__name__}: {exc}'})
                elif type_name == 'MonoBehaviour':
                    try:
                        tt = obj.read_typetree()
                    except Exception:
                        continue
                    name = str(tt.get('m_Name') or '')
                    if not name:
                        continue
                    try:
                        out = self._unique_path(self.out_root / 'ScriptableObjects' / 'bin_Data' / f'{_safe_name(name)}.json')
                        self._write_json(out, tt)
                        self.counts['scriptable_objects'] += 1
                        self._record('scriptable_object', p.name, name, out, out.stat().st_size if out.exists() else 0, {'bundle': 'bin/Data', 'object_type': 'MonoBehaviour'})
                    except Exception as exc:
                        self.errors.append({'kind': 'bin_data_monobehaviour', 'source': p.name, 'error': f'{type(exc).__name__}: {exc}'})

    def _export_bundle(self, bundle: Path, group: str, *, text: bool=False, mono: bool=False, mono_names: Optional[Sequence[str]]=None) -> None:
        try:
            import UnityPy
        except Exception as exc:
            self.errors.append({'kind': 'bundle', 'source': str(bundle), 'error': str(exc)})
            return
        try:
            env = UnityPy.load(str(bundle))
        except Exception as exc:
            self.errors.append({'kind': 'bundle', 'source': str(bundle), 'error': f'{type(exc).__name__}: {exc}'})
            return
        rel_bundle = bundle.relative_to(self.assets_dir).as_posix()
        want_mono = set(mono_names or [])
        for obj in env.objects:
            try:
                tn = obj.type.name
            except Exception:
                continue
            if text and tn == 'TextAsset':
                try:
                    asset = obj.read()
                    name = str(getattr(asset, 'm_Name', '') or obj.path_id)
                    txt, raw = _decode_script(getattr(asset, 'm_Script', b''))
                    obj_json = None
                    if txt is not None:
                        try:
                            obj_json = json.loads(txt.lstrip('\ufeff \t\r\n'))
                        except Exception:
                            obj_json = None
                    base = self.out_root / 'Bundles' / 'TextAssets' / group
                    if obj_json is not None:
                        out_name = _safe_name(name)
                        if not out_name.lower().endswith('.json'):
                            out_name += '.json'
                        out = self._unique_path(base / out_name)
                        self._write_json(out, obj_json)
                        self._record('bundle_textasset', rel_bundle, name, out, out.stat().st_size if out.exists() else 0, {'group': group, 'format': 'json'})
                    else:
                        out = self._unique_path(base / 'raw' / f'{_safe_name(name)}.txt')
                        self._write_bytes(out, txt.encode('utf-8') if txt is not None else raw)
                        self._record('bundle_textasset_raw', rel_bundle, name, out, out.stat().st_size if out.exists() else 0, {'group': group, 'format': 'raw'})
                    self.counts['bundle_textassets'] += 1
                except Exception as exc:
                    self.errors.append({'kind': 'bundle_textasset', 'source': rel_bundle, 'error': f'{type(exc).__name__}: {exc}'})
            elif mono and tn == 'MonoBehaviour':
                try:
                    tt = obj.read_typetree()
                    name = str(tt.get('m_Name') or obj.path_id)
                    if want_mono and name not in want_mono:
                        continue
                    out = self._unique_path(self.out_root / 'ScriptableObjects' / group / f'{_safe_name(name)}.json')
                    self._write_json(out, tt)
                    self.counts['scriptable_objects'] += 1
                    self._record('scriptable_object', rel_bundle, name, out, out.stat().st_size if out.exists() else 0, {'group': group, 'object_type': 'MonoBehaviour'})
                except Exception as exc:
                    self.errors.append({'kind': 'bundle_monobehaviour', 'source': rel_bundle, 'error': f'{type(exc).__name__}: {exc}'})

    def export_bundle_configs(self) -> None:
        aa = self.assets_dir / 'aa' / 'Android'
        if not aa.is_dir():
            return
        text_patterns = [('textures_assets_textures/txtemoji_*.bundle', 'Textures/TxtEmoji'), ('textures_assets_textures/battlejumptext_*.bundle', 'Textures/BattleJumpText'), ('shader_assets_shader_skillshowcasepso_*.bundle', 'ShaderCollection/SkillShowcasePSO'), ('shader_assets_shader_65dc*.bundle', 'ShaderCollection')]
        for pattern, group in text_patterns:
            for bundle in sorted(aa.glob(pattern)):
                self._export_bundle(bundle, group, text=True)
        mono_patterns: List[Tuple[str, str, Optional[Sequence[str]]]] = [('playablecfg_assets_all_*.bundle', 'PlayableCfg', None), ('profile_assets_all_db4e*.bundle', 'Profile', None), ('profile_assets_all_*.bundle', 'Profile', None), ('effecttimeline_assets_effect_ea0c*.bundle', 'EffectTimeline', ['VGameGhostEffectConfigs']), ('camerashakeprofile_assets_all_*.bundle', 'CameraShake', None)]
        seen_profile = False
        for pattern, group, names in mono_patterns:
            matches = sorted(aa.glob(pattern))
            if not matches:
                continue
            if group == 'Profile':
                if seen_profile:
                    continue
                matches = [m for m in matches if 'profile_assets_all_db4e' in m.name] or matches[:1]
                seen_profile = True
            for bundle in matches:
                self._export_bundle(bundle, group, mono=True, mono_names=names)

    def run(self) -> Dict[str, Any]:
        self.out_root.mkdir(parents=True, exist_ok=True)
        self.export_loose_json()
        self.export_bin_data()
        self.export_bundle_configs()
        counts = dict(self.counts)
        counts['errors'] = len(self.errors)
        payload: Dict[str, Any] = {'generated_at': time.strftime('%Y-%m-%d %H:%M:%S'), 'tool': 'VirtualCircleExtraConfigs', 'description': 'GameCfg 之外的 TextAsset / ScriptableObject / 散落 JSON 配置导出', 'counts': counts, 'entries': self.entries, 'skipped': self.skipped, 'errors': self.errors}
        self._write_json(self.out_root / '_index.json', payload)
        return payload

def export_extra_configs(assets_dir: str | Path=ROOT_DIR / 'Assets', master_dir: str | Path=ROOT_DIR / 'MasterData', force: bool=False, verbose: bool=True) -> Dict[str, Any]:
    assets_path = Path(assets_dir).resolve()
    master_path = Path(master_dir).resolve()
    exporter = ExtraExporter(assets_path, master_path, force=force)
    payload = exporter.run()
    if verbose:
        c = payload['counts']
        print(f"extra: json={c['loose_json']} text={c['bin_data_textassets']} so={c['scriptable_objects']} err={c['errors']}")
    return payload

def main(argv: Optional[Sequence[str]]=None) -> int:
    from VirtualCircleCommon import ensure_assets
    ensure_assets()
    import argparse
    ap = argparse.ArgumentParser(description='导出 GameCfg 之外的遗漏配置/数据资产')
    ap.add_argument('--assets-dir', default=str(ROOT_DIR / 'Assets'))
    ap.add_argument('--master', default=str(ROOT_DIR / 'MasterData'))
    ap.add_argument('--force', action='store_true')
    args = ap.parse_args(argv)
    payload = export_extra_configs(args.assets_dir, args.master, force=args.force)
    return 0 if not payload.get('errors') else 1
if __name__ == '__main__':
    raise SystemExit(main())
