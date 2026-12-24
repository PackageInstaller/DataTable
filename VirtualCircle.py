from __future__ import annotations
import argparse
import sys
import time
from pathlib import Path
from typing import Any, Dict, List, Optional
from rich.table import Table
from VirtualCircleCommon import ASSETS_DIR, DEFAULT_JOBS, GAME_TITLE, MASTER_DIR, MASTER_STATE_PATH, ROOT_DIR, console, ensure_assets, load_json_safe, write_json
__all__ = ['main', 'build_parser', 'run_masterdata', 'run_hotfix']

def _count_files(path: Path, pattern: str='*') -> int:
    if not path.is_dir():
        return 0
    return sum((1 for p in path.rglob(pattern) if p.is_file() and (not p.name.startswith('.'))))

def cmd_status(args: argparse.Namespace) -> int:
    assets_dir = Path(getattr(args, 'assets_dir', '') or ASSETS_DIR).resolve()
    master_dir = Path(getattr(args, 'master', '') or MASTER_DIR).resolve()
    mani = load_json_safe(assets_dir / '.manifest.json', {}) or {}
    md_state = load_json_safe(master_dir / '.masterdata_state.json', {}) or {}
    tbl = Table(title='本地导出状态')
    tbl.add_column('目录 / 项', style='cyan')
    tbl.add_column('数量 / 状态', justify='right', style='magenta')
    tbl.add_row('Assets 文件', f'{_count_files(assets_dir):,}')
    tbl.add_row('Assets/GameCfg (*.bytes)', f"{_count_files(assets_dir / 'GameCfg', '*.bytes'):,}")
    tbl.add_row('Assets 版本', str((mani.get('version') or {} if isinstance(mani, dict) else {}) or '-'))
    tbl.add_row('Assets 更新', str(mani.get('updated_at') or '无'))
    tbl.add_row('Assets 失败', str(int((mani.get('stats') or {}).get('failure_count', 0)) if isinstance(mani.get('stats'), dict) else 0))
    tbl.add_row('MasterData 更新', str(md_state.get('updated_at') or '无'))
    tbl.add_row('Tables (*.json)', f"{_count_files(master_dir / 'Tables', '*.json'):,}")
    tbl.add_row('Configs (*.json)', f"{_count_files(master_dir / 'Configs', '*.json'):,}")
    tbl.add_row('ExtraConfigs (*.json)', f"{_count_files(master_dir / 'ExtraConfigs', '*.json'):,}")
    tbl.add_row('HotfixSchema (*.json)', f"{_count_files(master_dir / 'HotfixSchema', '*.json'):,}")
    tbl.add_row('HotfixDLLs (*.dll)', f"{_count_files(master_dir / 'HotfixDLLs', '*.dll'):,}")
    tbl.add_row('HotfixDecompiled (*.cs)', f"{_count_files(master_dir / 'HotfixDecompiled', '*.cs'):,}")
    tbl.add_row('Lua (*.lua)', f"{_count_files(master_dir / 'Lua', '*.lua'):,}")
    console.print(tbl)
    return 0

def run_masterdata(args: argparse.Namespace) -> int:
    assets_dir = Path(getattr(args, 'assets_dir', '') or ASSETS_DIR).resolve()
    master_dir = Path(getattr(args, 'master', '') or MASTER_DIR).resolve()
    force = bool(getattr(args, 'force', False))
    jobs = int(getattr(args, 'jobs', DEFAULT_JOBS) or DEFAULT_JOBS)
    master_dir.mkdir(parents=True, exist_ok=True)
    if not (assets_dir / 'GameCfg').is_dir():
        console.print(f"缺少 {assets_dir / 'GameCfg'}")
        return 1
    skip_tables = bool(getattr(args, 'skip_tables', False))
    skip_configs = bool(getattr(args, 'skip_configs', False))
    skip_extra = bool(getattr(args, 'skip_extra', False))
    skip_lua = bool(getattr(args, 'skip_lua', False))
    only_lua = bool(getattr(args, 'only_lua', False))
    if only_lua:
        skip_tables = skip_configs = skip_extra = True
    from VirtualCircleSchema import load_schema
    schema = None
    if not (skip_tables and skip_configs):
        schema = load_schema(Path(args.cs) if getattr(args, 'cs', '') else None)
        console.print(f'Schema: {len(schema.classes):,} types')
    stats: Dict[str, Any] = {}
    failed = False
    if not skip_tables:
        try:
            from VirtualCircleTable import export_all_tables
            table_src = assets_dir / 'GameCfg' if (assets_dir / 'GameCfg' / 'Data').is_dir() else assets_dir
            res = export_all_tables(assets_dir=table_src, master_dir=master_dir, schema=schema, force=force)
            stats['tables'] = {k: res.get(k) for k in ('total_tables', 'data_files', 'ok', 'skip', 'fail', 'missing', 'total_rows', 'enums', 'failures')} if isinstance(res, dict) else {'result': str(res)}
            t = stats['tables']
            console.print(f"Tables: ok={t.get('ok', '-')} skip={t.get('skip', '-')} fail={t.get('fail', '-')} missing={t.get('missing', '-')} rows={t.get('total_rows', '-')}")
        except Exception as exc:
            failed = True
            console.print(f'Tables 失败: {type(exc).__name__}: {exc}')
    if not skip_configs:
        try:
            from VirtualCircleConfigData import export_configs
            res = export_configs(assets_dir=assets_dir, master_dir=master_dir, schema=schema, force=force)
            if isinstance(res, dict):
                stats['configs'] = {k: v for k, v in res.items() if not isinstance(v, (list, dict)) or k in ('counts', 'categories', 'total')}
            else:
                stats['configs'] = {'result': str(res)}
            c = stats['configs']
            console.print(f"Configs: ok={c.get('success', '-')} skip={c.get('skipped', '-')} fail={c.get('failed', '-')}")
        except Exception as exc:
            failed = True
            console.print(f'Configs 失败: {type(exc).__name__}: {exc}')
    if not skip_extra:
        try:
            from VirtualCircleExtraConfigs import export_extra_configs
            res = export_extra_configs(assets_dir=assets_dir, master_dir=master_dir, force=force, verbose=False)
            counts = res.get('counts', {}) if isinstance(res, dict) else {}
            stats['extra_configs'] = {'out_dir': str(master_dir / 'ExtraConfigs'), **counts}
            console.print(f"Extra: json={counts.get('loose_json', '-')} text={counts.get('bin_data_textassets', '-')} bundle={counts.get('bundle_textassets', '-')} so={counts.get('scriptable_objects', '-')} err={counts.get('errors', '-')}")
        except Exception as exc:
            failed = True
            console.print(f'Extra 失败: {type(exc).__name__}: {exc}')
    if not skip_lua:
        try:
            from VirtualCircleLua import run_lua
            lua_ns = argparse.Namespace(assets_dir=str(assets_dir), master=str(master_dir), force=force, jobs=jobs, scan_bundles=bool(getattr(args, 'scan_bundles', False)))
            rc = int(run_lua(lua_ns) or 0)
            stats['lua_rc'] = rc
            if rc != 0:
                failed = True
        except Exception as exc:
            failed = True
            console.print(f'Lua 失败: {type(exc).__name__}: {exc}')
    prev = load_json_safe(MASTER_STATE_PATH, {}) or {}
    prev.update({'updated_at': time.strftime('%Y-%m-%d %H:%M:%S'), 'assets_dir': str(assets_dir), 'stats': stats})
    write_json(MASTER_STATE_PATH, prev)
    console.print(f'MasterData: {master_dir}')
    return 1 if failed else 0

def run_hotfix(args: argparse.Namespace) -> int:
    from VirtualCircleHotfixBatch import run_hotfix as _run_hotfix
    return int(_run_hotfix(args) or 0)

def _add_shared_args(p: argparse.ArgumentParser) -> None:
    p.add_argument('--assets-dir', default='', help='Assets 目录')
    p.add_argument('--master', default='', help='MasterData 目录')
    p.add_argument('-j', '--jobs', type=int, default=DEFAULT_JOBS, help='并发数')
    p.add_argument('--force', action='store_true', help='忽略缓存，强制重做')

def _add_masterdata_args(p: argparse.ArgumentParser) -> None:
    _add_shared_args(p)
    p.add_argument('--cs', default='', help='cs/il2cpp.cs')
    p.add_argument('--skip-tables', action='store_true', help='跳过数据表')
    p.add_argument('--skip-configs', action='store_true', help='跳过配置')
    p.add_argument('--skip-extra', action='store_true', help='跳过额外配置')
    p.add_argument('--skip-lua', action='store_true', help='跳过 Lua')
    p.add_argument('--only-lua', action='store_true', help='只导出 Lua')
    p.add_argument('--scan-bundles', action='store_true', help='扫描 bundle 内 Lua')

def _add_hotfix_args(p: argparse.ArgumentParser) -> None:
    p.add_argument('--master', default='', help='MasterData 目录')
    p.add_argument('--phase', choices=('all', 'rebuild', 'decompile', 'deobfuscate'), default='all', help='阶段')
    p.add_argument('--only', default='', help='程序集列表')
    p.add_argument('--workers', '-j', type=int, default=3, help='并发数')
    p.add_argument('--skip-obfuz', action='store_true', help='跳过 Obfuz 后处理')
    p.add_argument('--force', action='store_true', help='强制重做')
    p.add_argument('--dllpack-base', default='', help='base DllPack')
    p.add_argument('--dllpack-patch', default='', help='patch DllPack')
    p.add_argument('--dllpack-key', default='', help='dllPackKey')

def build_parser() -> argparse.ArgumentParser:
    ap = argparse.ArgumentParser(prog='VirtualCircle.py', description='虚环工具链')
    sub = ap.add_subparsers(dest='command', title='子命令')
    p_status = sub.add_parser('status', aliases=('check',), help='本地状态')
    p_status.add_argument('--assets-dir', default='', help='Assets 目录')
    p_status.add_argument('--master', default='', help='MasterData 目录')
    p_status.set_defaults(func=cmd_status)
    p_md = sub.add_parser('masterdata', aliases=('data',), help='导出数据到 MasterData')
    _add_masterdata_args(p_md)
    p_md.set_defaults(func=run_masterdata)
    p_hotfix = sub.add_parser('hotfix', aliases=('hotfix-dll', 'decompile'), help='重建/反编译热更 DLL')
    _add_hotfix_args(p_hotfix)
    p_hotfix.set_defaults(func=run_hotfix)
    return ap

def main(argv: Optional[List[str]]=None) -> int:
    ap = build_parser()
    args = ap.parse_args(argv)
    if not getattr(args, 'command', None):
        ap.print_help()
        return 0
    ensure_assets()
    return int(args.func(args))
if __name__ == '__main__':
    sys.exit(main())
