from __future__ import annotations
import json
import os
import shutil
from pathlib import Path
from typing import Any, List, Optional
from rich.console import Console
GAME_TITLE = '虚环 / VirtualCircle'
ROOT_DIR = Path(__file__).resolve().parent
ASSETS_DIR = ROOT_DIR / 'Assets'
MASTER_DIR = ROOT_DIR / 'MasterData'
MASTER_STATE_PATH = MASTER_DIR / '.masterdata_state.json'
DEFAULT_JOBS = 8
console = Console()

def fmt_bytes(n: Optional[int]) -> str:
    if n is None:
        return '-'
    v = float(n)
    for unit in ('B', 'KB', 'MB', 'GB', 'TB'):
        if v < 1024.0 or unit == 'TB':
            return f'{v:.1f} {unit}' if unit != 'B' else f'{int(v)} B'
        v /= 1024.0
    return f'{n} B'

def load_json_safe(path: Path, default: Any=None) -> Any:
    try:
        with open(path, 'r', encoding='utf-8') as f:
            return json.load(f)
    except Exception:
        return default

def write_json(path: Path, data: Any, indent: int=2) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_suffix(path.suffix + '.tmp')
    with open(tmp, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=indent)
        f.write('\n')
    os.replace(tmp, path)

def write_text(path: Path, text: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    tmp = path.with_suffix(path.suffix + '.tmp')
    with open(tmp, 'w', encoding='utf-8') as f:
        f.write(text)
    os.replace(tmp, path)

def find_source_root() -> Optional[Path]:
    cands: List[Path] = []
    env = os.environ.get('VC_SOURCE_ROOT') or os.environ.get('VC_HOME')
    if env:
        cands.append(Path(env).expanduser())
    for cfg in ('source_root.txt', '.source_root'):
        cp = ROOT_DIR / cfg
        if cp.is_file():
            try:
                txt = cp.read_text(encoding='utf-8').strip()
            except OSError:
                txt = ''
            if txt:
                p = Path(txt).expanduser()
                cands.append(p if p.is_absolute() else ROOT_DIR / p)
    for c in cands:
        try:
            c = c.resolve()
        except OSError:
            continue
        if c != ROOT_DIR and ((c / 'Assets' / 'GameCfg').is_dir() or (c / 'MasterData' / 'Tables').is_dir()):
            return c
    return None

def ensure_assets() -> Optional[Path]:
    src = find_source_root()
    if src is None:
        return None
    changed = False
    for name in ('Assets', 'cs', 'dll'):
        s = src / name
        d = ROOT_DIR / name
        if s.exists() and (not d.exists()):
            try:
                d.symlink_to(s, target_is_directory=True)
            except OSError:
                shutil.copytree(s, d)
            changed = True
    for name in ('VC_FINDINGS.md',):
        s = src / name
        d = ROOT_DIR / name
        if s.is_file() and (not d.exists()):
            shutil.copy2(s, d)
            changed = True
    src_md = src / 'MasterData'
    dst_md = ROOT_DIR / 'MasterData'
    if src_md.is_dir():
        if not dst_md.exists():
            shutil.copytree(src_md, dst_md)
            changed = True
        else:
            for child in src_md.iterdir():
                t = dst_md / child.name
                if t.exists():
                    continue
                if child.is_dir():
                    shutil.copytree(child, t)
                else:
                    shutil.copy2(child, t)
                changed = True
    if changed:
        console.print(f'sync: {src}')
    return src
