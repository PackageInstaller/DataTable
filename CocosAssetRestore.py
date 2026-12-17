from __future__ import annotations

import json
import os
import re
import shutil
import sys
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

B64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/"
_B64D = [-1] * 128
for _i, _c in enumerate(B64):
    _B64D[ord(_c)] = _i

HEX = "0123456789abcdef"
_DASH = {8, 13, 18, 23}  # 36字符UUID中连字符位置
_OUT = [i for i in range(36) if i not in _DASH]  # 32个有效位置

# 类型优先级：当多个 UUID 共享 paths 路径时（或同一 UUID 多子资源），用于确定主类型
_CONTENT_IMPORT_TYPES = {"cc.JsonAsset", "cc.TextAsset"}


def decode_uuid(s: str) -> str:
    """将 Cocos 22 位压缩 UUID 解码为标准 36 位带连字符 UUID。"""
    main = s.split("@")[0]
    if len(main) != 22:
        return s
    r = [""] * 36
    r[0], r[1] = main[0], main[1]
    idx = 2
    for i in range(2, 22, 2):
        a = _B64D[ord(main[i])]
        b = _B64D[ord(main[i + 1])]
        if a < 0 or b < 0:
            return s
        r[_OUT[idx]] = HEX[a >> 2]
        r[_OUT[idx + 1]] = HEX[((3 & a) << 2) | (b >> 4)]
        r[_OUT[idx + 2]] = HEX[15 & b]
        idx += 3
    for p in _DASH:
        r[p] = "-"
    return "".join(r)


def encode_uuid(s: str) -> str:
    """将标准 36 位 UUID 编码为 Cocos 22 位压缩 UUID。"""
    main = s.split("@")[0]
    hx = main.replace("-", "")
    if len(hx) != 32:
        return s
    r = hx[0:2]
    for i in range(2, 32, 3):
        v = int(hx[i : i + 3], 16)
        r += B64[v >> 6] + B64[v & 0x3F]
    return r


def clean_url(url: str) -> str:
    """规范化 Cocos paths URL，去除 db:// 与前缀斜杠。"""
    u = str(url).replace("\\", "/")
    u = re.sub(r"^db:/+", "", u)
    if u.startswith("assets/"):
        u = u[7:]
    parts = [p for p in u.split("/") if p not in ("", ".", "..")]
    return "/".join(parts)


def parse_cc_config(data: Dict[str, Any]) -> Dict[str, Any]:
    """解析 cc.config.json 字典为标准化索引结构。"""
    paths: Dict[int, Dict[str, Any]] = {}
    for k, v in (data.get("paths") or {}).items():
        idx = int(k)
        paths[idx] = {
            "url": v[0],
            "type_idx": v[1] if len(v) > 1 else 0,
            "sub_idx": v[2] if len(v) > 2 else 0,
        }

    return {
        "name": data.get("name", "unknown"),
        "import_base": data.get("importBase", "import"),
        "native_base": data.get("nativeBase", "native"),
        "uuids": data.get("uuids") or [],
        "paths": paths,
        "packs": data.get("packs") or {},
        "types": data.get("types") or [],
    }


def load_config(bundle_dir: str | os.PathLike[str]) -> Dict[str, Any]:
    """从本地 bundle 目录加载 cc.config.json。"""
    path = os.path.join(bundle_dir, "cc.config.json")
    if not os.path.isfile(path):
        raise FileNotFoundError(f"找不到 {path}")
    with open(path, "r", encoding="utf-8") as f:
        return parse_cc_config(json.load(f))


def build_mapping(cfg: Dict[str, Any]) -> Dict[str, Dict[str, Any]]:
    """构建压缩/标准 UUID 到逻辑路径及资源类型的映射。

    注意同一基础 UUID 可能同时关联 ImageAsset 与子资源（/spriteFrame、/texture）：
    优先保留无 `@` 后缀的基础条目；若仅有带 `@` 的条目，则剔除末尾子资源段。
    """
    mp: Dict[str, Dict[str, Any]] = {}
    uuids = cfg["uuids"]
    paths = cfg["paths"]
    packs = cfg["packs"]
    types = cfg["types"]

    # 先写子资源 fallback，再写基础资源覆盖
    for pass_base in (False, True):
        for idx, info in paths.items():
            if idx >= len(uuids):
                continue
            raw = uuids[idx]
            is_sub = "@" in raw
            if is_sub == pass_base:
                continue

            main_short = raw.split("@")[0]
            if len(main_short) == 36 and "-" in main_short:
                main_short = encode_uuid(main_short)
            main_std = decode_uuid(main_short)

            type_idx = info["type_idx"]
            type_name = types[type_idx] if 0 <= type_idx < len(types) else ""
            url = info["url"]
            if is_sub and (url.endswith("/spriteFrame") or url.endswith("/texture")):
                url = url.rsplit("/", 1)[0]

            entry = {
                "url": clean_url(url),
                "type": type_name,
                "uuid": main_std,
                "is_pack": False,
            }
            mp[main_short] = entry
            mp[main_std] = entry

    for pack_short, indices in packs.items():
        main = pack_short.split("@")[0]
        contained: List[str] = []
        for idx in indices:
            if idx < len(uuids):
                raw = uuids[idx]
                m = raw.split("@")[0]
                if len(m) == 36 and "-" in m:
                    m = encode_uuid(m)
                contained.append(m)
        mp[main] = {"url": f"_pack/{main}", "type": "pack", "is_pack": True, "contains": contained}
        for sub in contained:
            if sub not in mp:
                mp[sub] = {"url": f"_pack/{main}/{sub}", "type": "pack_sub", "is_pack": True}

    return mp


def build_url_to_uuid_map(cfg: Dict[str, Any]) -> Dict[str, Dict[str, str]]:
    """构建 `logical_url -> {"uuid": ..., "type": ..., "short": ...}` 查找表（以无 `@` 主资源为准）。"""
    out: Dict[str, Dict[str, str]] = {}
    uuids = cfg["uuids"]
    types = cfg["types"]
    for idx, info in cfg["paths"].items():
        if idx >= len(uuids):
            continue
        raw = uuids[idx]
        if "@" in raw:
            continue
        short_u = raw if len(raw) != 36 else encode_uuid(raw)
        std_u = decode_uuid(short_u)
        type_idx = info["type_idx"]
        type_name = types[type_idx] if 0 <= type_idx < len(types) else ""
        url = clean_url(info["url"])
        out[url] = {"uuid": std_u, "short": short_u, "type": type_name}
    return out


def find_uuid_entry(
    filename_no_ext: str,
    cfg: Dict[str, Any],
    mapping: Dict[str, Dict[str, Any]],
) -> Optional[Dict[str, Any]]:
    """根据文件名（支持 36位UUID / 22位压缩UUID / 9位pack前缀）查找映射项。"""
    name = filename_no_ext.split("@")[0]
    if name in mapping:
        return mapping[name]
    if len(name) == 36 and "-" in name:
        c = encode_uuid(name)
        if c in mapping:
            return mapping[c]
    elif len(name) == 22:
        std = decode_uuid(name)
        if std in mapping:
            return mapping[std]
    # packs 短前缀匹配
    for u in cfg.get("uuids") or ():
        m = u.split("@")[0]
        if m.startswith(name) and m in mapping:
            return mapping[m]
    return None


def resolve_manifest_relpath(
    manifest_rel: str,
    bundle_mappings: Dict[str, Tuple[Dict[str, Any], Dict[str, Dict[str, Any]]]],
    separate_import_meta: bool = True,
) -> Tuple[str, str]:
    """将热更清单中的相对路径（如 `assets/slm2pixels/native/00/0006fc21...atlas`）
    解析为 `Assets/` 下的逻辑目标相对路径及分类标签。

    返回 `(dest_rel_path, kind)`:
    - `native`: `assets/<bundle>/native/...` -> `<bundle>/<logical_url><ext>`
    - `asset_json`: `cc.JsonAsset` / `cc.TextAsset` -> `<bundle>/<logical_url>.json`
    - `import_meta`: 其余 `import/*.json` 描述符 -> `_import/<bundle>/import/...`
    - `meta`: `cc.config.json` / `index.js` -> `<bundle>/<filename>`
    - `script`: `src/...` / `jsb-adapter/...` -> 原样保留
    """
    norm = manifest_rel.replace("\\", "/").lstrip("/")
    parts = norm.split("/")
    if len(parts) >= 3 and parts[0] == "assets":
        bundle = parts[1]
        sub = parts[2]
        rest = "/".join(parts[3:])
        pair = bundle_mappings.get(bundle)

        if sub == "native" and pair is not None:
            cfg, mp = pair
            fname = parts[-1]
            stem, ext = os.path.splitext(fname)
            entry = find_uuid_entry(stem, cfg, mp)
            if entry and not entry.get("is_pack") and entry.get("url"):
                url = entry["url"]
                if ext and not url.lower().endswith(ext.lower()):
                    return f"{bundle}/{url}{ext}", "native"
                return f"{bundle}/{url}", "native"
            return f"{bundle}/_unmapped_native/{rest}", "native"

        if sub == "import":
            fname = parts[-1]
            stem, ext = os.path.splitext(fname)
            if pair is not None:
                cfg, mp = pair
                entry = find_uuid_entry(stem, cfg, mp)
                if (
                    entry
                    and not entry.get("is_pack")
                    and entry.get("type") in _CONTENT_IMPORT_TYPES
                    and entry.get("url")
                ):
                    url = entry["url"]
                    if ext and not url.lower().endswith(ext.lower()):
                        return f"{bundle}/{url}{ext}", "asset_json"
                    return f"{bundle}/{url}", "asset_json"
            if separate_import_meta:
                return f"_import/{bundle}/import/{rest}", "import_meta"
            return f"{bundle}/import/{rest}", "import_meta"

        return "/".join(parts[1:]), "meta"

    return norm, "script"


def restore_bundle(
    bundle_dir: str | os.PathLike[str],
    out_dir: Optional[str | os.PathLike[str]] = None,
    separate_import_meta: bool = True,
) -> Path:
    """将本地单个 Cocos Bundle 目录（含 cc.config.json, import/, native/）还原为逻辑路径。"""
    bundle_path = Path(bundle_dir).resolve()
    cfg = load_config(bundle_path)
    mp = build_mapping(cfg)
    bundle_name = cfg["name"] or bundle_path.name

    if out_dir is None:
        dest_root = bundle_path.parent / f"{bundle_name}_restored"
    else:
        dest_root = Path(out_dir).resolve()

    bundle_mappings = {bundle_name: (cfg, mp)}
    import_base = cfg["import_base"]
    native_base = cfg["native_base"]

    copied = 0
    skipped = 0
    for base_name in (native_base, import_base):
        sub_dir = bundle_path / base_name
        if not sub_dir.is_dir():
            continue
        std_kind = "native" if base_name == native_base else "import"
        for src in sub_dir.rglob("*"):
            if not src.is_file():
                continue
            rel_sub = src.relative_to(sub_dir).as_posix()
            pseudo_rel = f"assets/{bundle_name}/{std_kind}/{rel_sub}"
            dest_rel, _kind = resolve_manifest_relpath(
                pseudo_rel, bundle_mappings, separate_import_meta=separate_import_meta
            )
            # 若目标已带 bundle_name/ 前缀则去掉，直接输出到 dest_root 下
            if dest_rel.startswith(f"{bundle_name}/"):
                dest_rel = dest_rel[len(bundle_name) + 1 :]
            elif dest_rel.startswith(f"_import/{bundle_name}/"):
                dest_rel = "_import/" + dest_rel[len(f"_import/{bundle_name}/") :]
            full_dest = dest_root / dest_rel
            full_dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(src, full_dest)
            copied += 1

    print(f"Bundle: {bundle_name} -> {dest_root} (映射 {len(mp)} 条, 还原 {copied} 个文件, 跳过 {skipped})")
    return dest_root


def main() -> None:
    if len(sys.argv) < 2:
        print("用法: python CocosAssetRestore.py <bundle_dir> [out_dir]")
        sys.exit(1)
    bundle_dir = sys.argv[1]
    out_dir = sys.argv[2] if len(sys.argv) > 2 else None
    if not os.path.isdir(bundle_dir):
        sys.exit(f"目录不存在: {bundle_dir}")
    restore_bundle(bundle_dir, out_dir=out_dir)


if __name__ == "__main__":
    main()
