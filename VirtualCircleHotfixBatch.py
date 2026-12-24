from __future__ import annotations
import datetime
import hashlib
import json
import os
import re
import shutil
import subprocess
import sys
import time
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple
from VirtualCircleCommon import MASTER_DIR, ROOT_DIR, ensure_assets
from VirtualCircleSplit import split_assembly_file
DLLPACK_BASE_REL = 'Assets/ae4c7e11acc1d072a82a20d9a181bd7f/05ae3014f9b9be7a033a47b91b17d732.bytes'
DLLPACK_PATCH_REL = 'Assets/ae4c7e11acc1d072a82a20d9a181bd7f/29f10f28529e1905c9f65dc73a78cd6a.bytes'

def _sha256(b: bytes) -> str:
    return hashlib.sha256(b).hexdigest()

def _default_key(root: Path, override: str='') -> str:
    if override and override.strip():
        return override.strip()
    env_k = os.environ.get('VC_DLLPACK_KEY', '').strip()
    if env_k:
        return env_k
    findings = root / 'VC_FINDINGS.md'
    if findings.is_file():
        m = re.search('"dllPackKey"\\s*:\\s*"([0-9A-Fa-f]{64})"', findings.read_text(encoding='utf-8', errors='replace'))
        if m:
            return m.group(1)
    return ''

def load_dllpack_entries(root: Path, base_path: Optional[Path]=None, patch_path: Optional[Path]=None, key: str='') -> Dict[str, Dict[str, Any]]:
    from VirtualCircleCrypto import Vdp2Archive
    base_p = Path(base_path) if base_path else root / DLLPACK_BASE_REL
    patch_p = Path(patch_path) if patch_path else root / DLLPACK_PATCH_REL
    key_hex = _default_key(root, key)
    if not key_hex:
        raise RuntimeError('未找到 dllPackKey（可用 --dllpack-key 或环境变量 VC_DLLPACK_KEY 指定）')
    out: Dict[str, Dict[str, Any]] = {}
    for label, p in (('base', base_p), ('patch', patch_p)):
        if not p.is_file():
            raise FileNotFoundError(f'DllPack 不存在: {p}')
        arc = Vdp2Archive.parse(p.read_bytes(), key_hex=key_hex)
        for name in sorted(arc.entries):
            if not name.endswith('.dll.bytes'):
                continue
            stem = name[:-len('.dll.bytes')]
            raw = arc.read(name)
            rec = out.setdefault(stem, {})
            rec[label] = {'entry': name, 'raw': raw, 'sha256': _sha256(raw), 'size': len(raw)}
    return out

def rebuild_all(entries: Dict[str, Dict[str, Any]], dll_dir: Path, root: Path, verbose: bool=True) -> Dict[str, Dict[str, Any]]:
    import VirtualCircleHotfix as vh
    dll_dir.mkdir(parents=True, exist_ok=True)
    vm = vh.CDPHVM()
    index: Dict[str, Dict[str, Any]] = {}
    names = sorted(entries)
    if verbose:
        print(f'[hotfix] 重建 {len(names)} 个热更程序集 ...', flush=True)
    for i, stem in enumerate(names, 1):
        rec = entries[stem]
        src = 'patch' if 'patch' in rec else 'base'
        raw = rec[src]['raw']
        t0 = time.time()
        err = None
        info = None
        pe = None
        try:
            pe, info = vh.rebuild_pe_from_dll(raw, vm=vm)
            dll_path = dll_dir / f'{stem}.dll'
            dll_path.write_bytes(pe)
        except Exception as exc:
            err = f'{type(exc).__name__}: {exc}'
        dt = round(time.time() - t0, 2)
        item = {'assembly': stem, 'source': src, 'input_entry': rec[src]['entry'], 'input_sha256': rec[src]['sha256'], 'input_size': rec[src]['size'], 'base_sha256': rec.get('base', {}).get('sha256'), 'patch_sha256': rec.get('patch', {}).get('sha256'), 'rebuilt_dll': f'MasterData/HotfixDLLs/{stem}.dll', 'rebuilt_sha256': _sha256(pe) if pe is not None else None, 'rebuilt_size': len(pe) if pe is not None else None, 'rebuild_sec': dt, 'rebuild_error': err, 'rebuild_info': info}
        index[stem] = item
        if verbose and (i % 10 == 0 or i == len(names) or err):
            print(f'[hotfix] rebuild [{i}/{len(names)}] {stem} {src} {dt}s err={err}', flush=True)
    (dll_dir / '_rebuild_tmp.json').write_text(json.dumps(index, ensure_ascii=False, indent=1), encoding='utf-8')
    return index

def _rename_decompiled_files(outdir: Path) -> None:
    for p in sorted(outdir.rglob('*.decompiled.cs')):
        target = p.with_name(p.name[:-len('.decompiled.cs')] + '.cs')
        if target.exists():
            target.unlink()
        p.rename(target)

def decompile_one(stem: str, dll_path: Path, dec_dir: Path, ref_dir: Path, timeout: int=2400) -> Tuple[str, Dict[str, Any]]:
    outdir = dec_dir / stem
    if outdir.exists():
        shutil.rmtree(outdir)
    outdir.mkdir(parents=True, exist_ok=True)
    cmd = ['ilspycmd', '-r', str(ref_dir), '-o', str(outdir), str(dll_path)]
    t0 = time.time()
    rc: Optional[int] = None
    out = ''
    err = ''
    try:
        cp = subprocess.run(cmd, capture_output=True, text=True, timeout=timeout)
        rc = cp.returncode
        out = cp.stdout or ''
        err = cp.stderr or ''
    except subprocess.TimeoutExpired:
        rc = -9
        err = f'TIMEOUT after {timeout}s'
    except Exception as exc:
        rc = -1
        err = f'{type(exc).__name__}: {exc}'
    dt = round(time.time() - t0, 2)
    _rename_decompiled_files(outdir)
    files: List[Dict[str, Any]] = []
    total = 0
    for p in sorted(outdir.rglob('*')):
        if p.is_file():
            sz = p.stat().st_size
            total += sz
            files.append({'path': p.relative_to(dec_dir).as_posix(), 'size': sz})
    return (stem, {'returncode': rc, 'decompile_sec': dt, 'decompiled_files': files, 'decompiled_file_count': len(files), 'decompiled_bytes': total, 'stderr_tail': err[-2000:] if err else '', 'stdout_tail': out[-500:] if out else ''})

def decompile_all(index: Dict[str, Dict[str, Any]], dll_dir: Path, dec_dir: Path, ref_dir: Path, workers: int=3, only: Optional[List[str]]=None, verbose: bool=True) -> Dict[str, Dict[str, Any]]:
    dec_dir.mkdir(parents=True, exist_ok=True)
    names = [s for s in sorted(index) if index[s].get('rebuild_error') is None]
    if only:
        names = [s for s in names if s in only]
    jobs = [(stem, dll_dir / f'{stem}.dll') for stem in names]
    if verbose:
        print(f'[hotfix] 反编译 {len(jobs)} 个程序集（ilspycmd -r {ref_dir}，{workers} 并发）...', flush=True)
    done = 0
    with ThreadPoolExecutor(max_workers=max(1, workers)) as ex:
        futs = {ex.submit(decompile_one, stem, path, dec_dir, ref_dir): stem for stem, path in jobs}
        for fut in as_completed(futs):
            stem = futs[fut]
            try:
                _, res = fut.result()
            except Exception as exc:
                res = {'returncode': -1, 'decompile_sec': 0, 'decompiled_files': [], 'decompiled_file_count': 0, 'decompiled_bytes': 0, 'stderr_tail': f'{type(exc).__name__}: {exc}', 'stdout_tail': ''}
            index[stem].update(res)
            done += 1
            if verbose:
                st = 'OK' if res.get('returncode') == 0 else f"FAIL rc={res.get('returncode')}"
                print(f"[hotfix] decompile [{done}/{len(jobs)}] {stem} {st} {res.get('decompile_sec')}s files={res.get('decompiled_file_count')} bytes={res.get('decompiled_bytes')}", flush=True)
    return index

def split_all(dec_dir: Path, only: Optional[List[str]]=None, verbose: bool=True) -> int:
    total = 0
    if not dec_dir.is_dir():
        return 0
    for asm_dir in sorted(dec_dir.iterdir()):
        if not asm_dir.is_dir():
            continue
        stem = asm_dir.name
        if only and stem not in only:
            continue
        single = asm_dir / f'{stem}.cs'
        if not single.is_file():
            continue
        res = split_assembly_file(single, asm_dir, delete_source=True)
        total += int(res.get('types', 0))
        if verbose:
            print(f"[hotfix] split {stem}: {res.get('types', 0)} types", flush=True)
    return total

def deobfuscate_all(master_dir: Path, dll_dir: Path, dec_dir: Path, jobs: int=3, only: Optional[List[str]]=None, verbose: bool=True) -> Dict[str, int]:
    import VirtualCircleObfuz as vo
    argv = ['--master', str(master_dir), '--hotfix-dir', str(dll_dir), '--decompiled-dir', str(dec_dir), '-j', str(jobs)]
    if only:
        argv += ['--only', ','.join(only)]
    rc = vo.main(argv)
    stats_path = dec_dir / '_obfuz_deobf.json'
    if stats_path.is_file():
        data = json.loads(stats_path.read_text(encoding='utf-8'))
        return data.get('totals', {})
    return {'rc': rc}

def write_index(root: Path, entries: Optional[Dict[str, Dict[str, Any]]], index: Dict[str, Dict[str, Any]], dll_dir: Path, dec_dir: Path, obfuz: Optional[Dict[str, int]]=None) -> Dict[str, Any]:
    deobf_total_bytes = 0
    deobf_file_count = 0
    deobf_asm_count = 0
    for stem, item in index.items():
        asm_dir = dec_dir / stem
        plain = asm_dir / f'{stem}.cs'
        cs_files = sorted(asm_dir.rglob('*.cs')) if asm_dir.is_dir() else []
        if cs_files:
            if plain.is_file():
                item['decompiled_file'] = f'MasterData/HotfixDecompiled/{stem}/{stem}.cs'
            else:
                item['decompiled_file'] = f'MasterData/HotfixDecompiled/{stem}/'
            item['decompiled_single_cs'] = plain.is_file()
            item['split_output'] = not plain.is_file() and len(cs_files) > 1
            item['cs_file_count'] = len(cs_files)
            item['decompiled_files'] = [{'path': f.relative_to(dec_dir).as_posix(), 'size': f.stat().st_size} for f in cs_files]
            item['decompiled_file_count'] = len(cs_files)
            item['decompiled_bytes'] = sum((f.stat().st_size for f in cs_files))
            item['has_decompiled_suffix'] = any((f.name.endswith('.decompiled.cs') for f in cs_files))
            item['deobfuscated_file'] = item['decompiled_file']
            item['deobfuscated_bytes'] = item['decompiled_bytes']
            deobf_total_bytes += item['deobfuscated_bytes']
            deobf_file_count += len(cs_files)
            deobf_asm_count += 1
        else:
            item['decompiled_file'] = None
            item['decompiled_single_cs'] = False
            item['split_output'] = False
            item['cs_file_count'] = 0
            item['deobfuscated_file'] = None
            item['deobfuscated_bytes'] = 0
        if 'decompiled_files' in item and isinstance(item['decompiled_files'], list):
            item['has_decompiled_suffix'] = any((str(f.get('path', '')).endswith('.decompiled.cs') for f in item['decompiled_files'] if isinstance(f, dict)))
    if obfuz:
        stats_path = dec_dir / '_obfuz_deobf.json'
        if stats_path.is_file():
            data = json.loads(stats_path.read_text(encoding='utf-8'))
            for stem, st in (data.get('assemblies') or {}).items():
                if stem in index and isinstance(st, dict):
                    index[stem]['deobf_stats'] = st
    decompile_ok = sum((1 for v in index.values() if v.get('returncode') == 0))
    decompile_failed = [k for k, v in index.items() if v.get('returncode') not in (None, 0)]
    rebuild_failed = [k for k, v in index.items() if v.get('rebuild_error')]
    summary: Dict[str, Any] = {'generated_at': datetime.datetime.now().isoformat(timespec='seconds'), 'reference_path': str(root / 'dll'), 'source_dllpacks': {'base': str(root / DLLPACK_BASE_REL), 'patch': str(root / DLLPACK_PATCH_REL)}, 'unique_assemblies': len(entries) if entries else len(index), 'from_base_only': sum((1 for v in entries.values() if 'patch' not in v)) if entries else sum((1 for v in index.values() if v.get('source') == 'base')), 'from_patch': sum((1 for v in entries.values() if 'patch' in v)) if entries else sum((1 for v in index.values() if v.get('source') == 'patch')), 'rebuild_ok': len(index) - len(rebuild_failed), 'rebuild_failed_count': len(rebuild_failed), 'decompile_ok': decompile_ok, 'decompile_failed_count': len(decompile_failed), 'decompile_failed': decompile_failed, 'total_decompiled_bytes': sum((v.get('decompiled_bytes', 0) or 0 for v in index.values())), 'total_decompile_sec': round(sum((v.get('decompile_sec', 0) or 0 for v in index.values())), 2), 'decompiled_suffix_removed': all((not v.get('has_decompiled_suffix') for v in index.values())) and (not list(dec_dir.glob('*/*.decompiled.cs'))), 'deobfuscated_assemblies': deobf_asm_count, 'deobfuscated_files': deobf_file_count, 'deobfuscated_total_bytes': deobf_total_bytes}
    if obfuz:
        summary['obfuz_deobf'] = obfuz
    out = {'summary': summary, 'assemblies': index}
    txt = json.dumps(out, ensure_ascii=False, indent=1)
    dec_dir.mkdir(parents=True, exist_ok=True)
    dll_dir.mkdir(parents=True, exist_ok=True)
    (dec_dir / '_index.json').write_text(txt, encoding='utf-8')
    (dll_dir / '_index.json').write_text(txt, encoding='utf-8')
    return summary

def run_hotfix(args: Any) -> int:
    ensure_assets()
    root = ROOT_DIR
    master = Path(getattr(args, 'master', '') or MASTER_DIR).resolve()
    dll_dir = master / 'HotfixDLLs'
    dec_dir = master / 'HotfixDecompiled'
    phase = str(getattr(args, 'phase', 'all') or 'all')
    workers = int(getattr(args, 'workers', 0) or getattr(args, 'jobs', 3) or 3)
    skip_obfuz = bool(getattr(args, 'skip_obfuz', False))
    only_raw = str(getattr(args, 'only', '') or '')
    only = [x.strip() for x in only_raw.split(',') if x.strip()] or None
    entries: Optional[Dict[str, Dict[str, Any]]] = None
    index: Dict[str, Dict[str, Any]] = {}
    if phase in ('all', 'rebuild'):
        base_p = Path(getattr(args, 'dllpack_base', '') or root / DLLPACK_BASE_REL)
        patch_p = Path(getattr(args, 'dllpack_patch', '') or root / DLLPACK_PATCH_REL)
        entries = load_dllpack_entries(root, base_p, patch_p, key=str(getattr(args, 'dllpack_key', '') or ''))
        if only:
            entries = {k: v for k, v in entries.items() if k in only}
        if phase == 'all' and (not getattr(args, 'force', False)) and (dec_dir / '_index.json').is_file():
            missing = []
            for stem in entries:
                asm_dir = dec_dir / stem
                if not (dll_dir / f'{stem}.dll').is_file() or not (asm_dir.is_dir() and any(asm_dir.rglob('*.cs'))):
                    missing.append(stem)
            if not missing:
                print('hotfix: ready', flush=True)
                return 0
        index = rebuild_all(entries, dll_dir, root, verbose=True)
    else:
        idx_file = dec_dir / '_index.json'
        tmp_file = dll_dir / '_rebuild_tmp.json'
        if idx_file.is_file():
            index = json.loads(idx_file.read_text(encoding='utf-8')).get('assemblies', {})
        elif tmp_file.is_file():
            index = json.loads(tmp_file.read_text(encoding='utf-8'))
        if only:
            index = {k: v for k, v in index.items() if k in only}
    if phase in ('all', 'decompile'):
        index = decompile_all(index, dll_dir, dec_dir, root / 'dll', workers=workers, only=only, verbose=True)
    obfuz_stats: Optional[Dict[str, int]] = None
    if phase in ('all', 'deobfuscate') and (not skip_obfuz):
        obfuz_stats = deobfuscate_all(master, dll_dir, dec_dir, jobs=workers, only=only, verbose=True)
        split_all(dec_dir, only=only, verbose=True)
    elif phase in ('all', 'decompile'):
        split_all(dec_dir, only=only, verbose=True)
    if obfuz_stats is None and (dec_dir / '_obfuz_deobf.json').is_file():
        try:
            obfuz_stats = json.loads((dec_dir / '_obfuz_deobf.json').read_text(encoding='utf-8')).get('totals', {})
        except Exception:
            obfuz_stats = None
    summary = write_index(root, entries, index, dll_dir, dec_dir, obfuz_stats)
    print('[hotfix] INDEX', json.dumps(summary, ensure_ascii=False), flush=True)
    return 0

def main(argv: Optional[List[str]]=None) -> int:
    import argparse
    ap = argparse.ArgumentParser(description='热更 DLL 重建/反编译/Obfuz 去混淆批量工具')
    ap.add_argument('--master', default='')
    ap.add_argument('--phase', choices=('all', 'rebuild', 'decompile', 'deobfuscate'), default='all')
    ap.add_argument('--only', default='')
    ap.add_argument('--workers', '-j', type=int, default=3)
    ap.add_argument('--skip-obfuz', action='store_true')
    ap.add_argument('--dllpack-base', default='')
    ap.add_argument('--dllpack-patch', default='')
    ap.add_argument('--dllpack-key', default='')
    args = ap.parse_args(argv)
    return run_hotfix(args)
if __name__ == '__main__':
    raise SystemExit(main())
