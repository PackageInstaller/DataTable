from __future__ import annotations
import json
import time
from pathlib import Path
from typing import Any, Dict, Iterable, List, Optional, Sequence
from VirtualCircleMemoryPack import ROOT_TYPES, ROOT_TYPES_BY_PREFIX, SKIP_CATEGORIES, MemoryPackError, decode_bytes, prepare_payload, root_type_for
from VirtualCircleSchema import Schema, load_schema
ROOT_DIR = Path(__file__).resolve().parent

def _resolve_config_root(assets_dir: Path) -> Path:
    p = assets_dir.resolve()
    if p.name == 'GameCfg':
        return p
    cand = p / 'GameCfg'
    if cand.is_dir():
        return cand
    return p

def _resolve_output_root(master_dir: Path) -> Path:
    p = master_dir.resolve()
    if p.name == 'Configs':
        return p
    return p / 'Configs'

def export_configs(assets_dir: str | Path=ROOT_DIR / 'Assets', master_dir: str | Path=ROOT_DIR / 'MasterData', schema: Optional[Schema]=None, force: bool=False, only: Optional[Sequence[str]]=None, limit: Optional[int]=None, strict_member_count: bool=False, verbose: bool=True) -> Dict[str, Any]:
    assets_root = _resolve_config_root(Path(assets_dir))
    out_root = _resolve_output_root(Path(master_dir))
    out_root.mkdir(parents=True, exist_ok=True)
    if schema is None:
        schema = load_schema()
    only_list = [str(x).replace('\\', '/') for x in only] if only else None
    stats: Dict[str, Any] = {'assets_dir': str(assets_root), 'out_dir': str(out_root), 'total': 0, 'success': 0, 'failed': 0, 'skipped': 0, 'categories': {}, 'failures': [], 'elapsed_sec': 0.0}
    fail_details: List[Dict[str, Any]] = []
    t0 = time.time()
    files = sorted(assets_root.rglob('*.bytes'))
    for src in files:
        rel = src.relative_to(assets_root).as_posix()
        cat = rel.split('/', 1)[0]
        if only_list and (not any((rel == o or cat == o or rel.startswith(o.rstrip('/') + '/') for o in only_list))):
            continue
        if cat in SKIP_CATEGORIES:
            stats['skipped'] += 1
            continue
        root_type = root_type_for(rel)
        if not root_type:
            stats['skipped'] += 1
            continue
        if limit is not None and stats['total'] >= limit:
            break
        cstat = stats['categories'].setdefault(cat, {'total': 0, 'success': 0, 'failed': 0, 'skipped': 0})
        stats['total'] += 1
        cstat['total'] += 1
        out_path = out_root / (rel[:-6] + '.json')
        if out_path.exists() and (not force):
            cstat['skipped'] += 1
            stats['skipped'] += 1
            continue
        try:
            raw = src.read_bytes()
            payload = prepare_payload(raw)
            val, dec = decode_bytes(payload, root_type, schema=schema, strict_member_count=strict_member_count)
            out_path.parent.mkdir(parents=True, exist_ok=True)
            out_path.write_text(json.dumps(val, ensure_ascii=False, indent=2), encoding='utf-8')
            stats['success'] += 1
            cstat['success'] += 1
            if dec.warnings:
                cstat.setdefault('warnings', 0)
                cstat['warnings'] += len(dec.warnings)
            if verbose and (stats['success'] % 200 == 0 or stats['success'] <= 3):
                print(f"configs: ok={stats['success']} last={rel}", flush=True)
        except Exception as e:
            stats['failed'] += 1
            cstat['failed'] += 1
            off = getattr(e, 'offset', None)
            fail = {'path': rel, 'category': cat, 'root_type': root_type, 'error': str(e), 'offset': off}
            fail_details.append(fail)
            if len(stats['failures']) < 30:
                stats['failures'].append(fail)
            if verbose and stats['failed'] <= 10:
                print(f'[configs] FAIL {rel}: {e}', flush=True)
    stats['elapsed_sec'] = round(time.time() - t0, 2)
    stats['failure_total'] = len(fail_details)
    try:
        report = out_root / '_memorypack_failures.json'
        report.write_text(json.dumps(fail_details, ensure_ascii=False, indent=2), encoding='utf-8')
    except Exception:
        pass
    return stats

def main(argv: Optional[Sequence[str]]=None) -> int:
    from VirtualCircleCommon import ensure_assets
    ensure_assets()
    import argparse
    ap = argparse.ArgumentParser(description='虚环 GameCfg 配置导出')
    ap.add_argument('--assets', default=str(ROOT_DIR / 'Assets'))
    ap.add_argument('--master', default=str(ROOT_DIR / 'MasterData'))
    ap.add_argument('--only', action='append', default=None)
    ap.add_argument('--limit', type=int, default=None)
    ap.add_argument('--force', action='store_true')
    ap.add_argument('--strict', action='store_true')
    args = ap.parse_args(argv)
    st = export_configs(assets_dir=args.assets, master_dir=args.master, force=args.force, only=args.only, limit=args.limit, strict_member_count=args.strict)
    summary = {k: v for k, v in st.items() if k != 'failures'}
    print(json.dumps(summary, ensure_ascii=False, indent=2))
    for f in st.get('failures', [])[:10]:
        print('FAIL', f['path'], f['error'])
    return 0
if __name__ == '__main__':
    raise SystemExit(main())
