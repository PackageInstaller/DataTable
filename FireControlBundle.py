from __future__ import annotations

import json
import multiprocessing
import zipfile
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

from rich.console import Console
from rich.progress import Progress

from FireControlCrypto import discover_key, find_metadata, md5_bytes, xor_decrypt

DATA_DIR = "OuterPackage/Bundles/Android"
METainfo_NAME = "assetbundlemetainfo.json"
APK_CANDIDATES = ("split_UnityDataAssetPack.apk",)
APK_BUNDLE_PREFIX = "assets/Bundles/Android/"
CONFIG_PATH_MARKER = "assets/gameres/configs/bin"
ASSEMBLY_PATH_MARKER = "assets/gameres/assemblies/"
LANGUAGE_PATH_MARKER = "assets/gameres/configs/language/"


class BundleManager:
    """负责加密 AssetBundle 的解密、落盘与资产逻辑路径还原。"""

    def __init__(
        self,
        project_dir: Path,
        assets_dir: Path,
        master_dir: Path,
        console: Console | None = None,
    ):
        self.project_dir = Path(project_dir)
        self.assets_dir = Path(assets_dir)
        self.master_dir = Path(master_dir)
        self.console = console or Console()
        self.data_dir = self.project_dir / DATA_DIR
        self.output_dir = self.assets_dir / "Bundles" / "Android"
        self.paths_file = self.master_dir / "AssetPaths.json"
        self.index_file = self.master_dir / "AssetIndex.json"
        self.rename_file = self.master_dir / "BundleRename.json"
        self.rename_map = self._load_rename_map()
        self._key: bytes | None = None
        self.metainfo = self._load_metainfo()

    # -- 逻辑路径映射 -------------------------------------------------------
    def _load_rename_map(self) -> dict[str, str]:
        if not self.rename_file.exists():
            return {}
        try:
            return {str(k): str(v) for k, v in json.loads(self.rename_file.read_text(encoding="utf-8")).items()}
        except Exception:  # noqa: BLE001
            return {}

    def _save_rename_map(self) -> None:
        self.master_dir.mkdir(parents=True, exist_ok=True)
        self.rename_file.write_text(
            json.dumps(self.rename_map, ensure_ascii=False, indent=2) + "\n", encoding="utf-8"
        )

    def bundle_files(self) -> list[Path]:
        return sorted(self.assets_dir.rglob("*.ab"))

    def has_bundles(self) -> bool:
        return bool(self.bundle_files())

    # -- 基础 ---------------------------------------------------------------
    def _load_metainfo(self) -> dict[str, str]:
        path = self.data_dir / METainfo_NAME
        if not path.exists():
            return {}
        try:
            payload = json.loads(path.read_text(encoding="utf-8", errors="replace"))
            result: dict[str, str] = {}
            for info in payload.get("infos", []):
                for item in info.get("assetsInfos", []):
                    result[item["assetPath"]] = str(item.get("md5") or "").lower()
            return result
        except Exception:  # noqa: BLE001
            return {}

    @property
    def key(self) -> bytes:
        if self._key is None:
            sample = next(iter(sorted(self.data_dir.glob("*.ab"))), None)
            self._key = discover_key(find_metadata(self.project_dir), sample)
        return self._key

    def iter_encrypted_bundles(self):
        """遍历本地目录与 APK 内的全部加密包，产出 (相对路径, 名称, 读取函数)。"""
        if self.data_dir.is_dir():
            for path in sorted(self.data_dir.glob("*.ab")):
                yield f"Bundles/Android/{path.name}", path.name, (lambda p=path: p.read_bytes())
        for apk_name in APK_CANDIDATES:
            apk_path = self.project_dir / apk_name
            if not apk_path.exists():
                continue
            with zipfile.ZipFile(apk_path) as archive:
                names = [n for n in archive.namelist() if n.startswith(APK_BUNDLE_PREFIX) and n.endswith(".ab")]
                local = {p.name for p in self.data_dir.glob("*.ab")} if self.data_dir.is_dir() else set()
                for name in sorted(names):
                    base = name.rsplit("/", 1)[-1]
                    if base in local:
                        continue
                    yield f"Bundles/Android/{base}", base, (lambda a=archive, n=name: a.read(n))

    def count_bundles(self) -> int:
        total = len(list(self.data_dir.glob("*.ab"))) if self.data_dir.is_dir() else 0
        local = {p.name for p in self.data_dir.glob("*.ab")} if self.data_dir.is_dir() else set()
        for apk_name in APK_CANDIDATES:
            apk_path = self.project_dir / apk_name
            if not apk_path.exists():
                continue
            with zipfile.ZipFile(apk_path) as archive:
                extra = [
                    name for name in archive.namelist()
                    if name.startswith(APK_BUNDLE_PREFIX) and name.endswith(".ab")
                    and name.rsplit("/", 1)[-1] not in local
                ]
            total += len(extra)
        return total

    def decrypt_all(self, force: bool = False, progress: Progress | None = None) -> dict[str, int]:
        self.output_dir.mkdir(parents=True, exist_ok=True)
        task = None
        if progress is not None:
            task = progress.add_task("[cyan]解密 AssetBundle...", total=self.count_bundles())
        stats = {"ok": 0, "skip": 0, "fail": 0}
        # 直接迭代生成器，保证 APK 句柄在读取期间保持打开
        for rel_path, name, reader in self.iter_encrypted_bundles():
            target = self.assets_dir / rel_path
            renamed = self.rename_map.get(name)
            try:
                if not force and renamed and (self.assets_dir / renamed).exists():
                    stats["skip"] += 1
                    if progress is not None and task is not None:
                        progress.advance(task)
                    continue
                raw = reader()
                expected = self.metainfo.get(name)
                if expected and md5_bytes(raw) != expected:
                    raise ValueError("源文件 md5 与 assetbundlemetainfo 不一致")
                if target.exists() and not force and target.stat().st_size == len(raw):
                    stats["skip"] += 1
                else:
                    target.parent.mkdir(parents=True, exist_ok=True)
                    target.write_bytes(xor_decrypt(raw, self.key))
                    stats["ok"] += 1
            except Exception as ex:  # noqa: BLE001 - 单个包失败不影响整体
                stats["fail"] += 1
                self.console.print(f"[yellow]解密失败[/yellow] {name}: {type(ex).__name__}: {ex}")
            if progress is not None and task is not None:
                progress.advance(task)
        return stats

    # -- 逻辑路径 -----------------------------------------------------------
    def scan_asset_paths(self, force: bool = False) -> dict[str, list[str]]:
        """扫描 Assets 下所有已解密包，得到 {包相对路径: [包内资产逻辑路径]}。"""
        if self.paths_file.exists() and not force:
            try:
                return json.loads(self.paths_file.read_text(encoding="utf-8"))
            except Exception:  # noqa: BLE001
                pass
        files = self.bundle_files()
        if not files:
            raise FileNotFoundError("Assets 下还没有解密后的 AssetBundle，请先执行 decrypt")
        keys = [str(p.relative_to(self.assets_dir)) for p in files]
        try:
            context = multiprocessing.get_context("fork")
        except ValueError:
            context = None
        with ProcessPoolExecutor(max_workers=8, mp_context=context) as pool:
            results = list(pool.map(_scan_bundle, [str(p) for p in files], chunksize=8))
        mapping: dict[str, list[str]] = {}
        for key, (_, paths) in zip(keys, results):
            if paths:
                mapping[key] = paths
        self._write_mapping(mapping)
        return mapping

    def _write_mapping(self, mapping: dict[str, list[str]]) -> None:
        self.master_dir.mkdir(parents=True, exist_ok=True)
        self.paths_file.write_text(json.dumps(mapping, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        index: dict[str, str] = {}
        for key, paths in mapping.items():
            for path in paths:
                index.setdefault(path, key)
        self.index_file.write_text(json.dumps(index, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    def rename_bundles(self, force: bool = False) -> dict[str, int]:
        """把 Assets/Bundles/Android/<hash>.ab 改成它包含资产的最长公共目录 + .ab。"""
        mapping = self.scan_asset_paths(force=force)
        prefix = "Bundles/Android/"
        stats = {"renamed": 0, "skip": 0, "conflict": 0}
        new_mapping: dict[str, list[str]] = {}
        used: set[str] = set()
        for key in sorted(mapping):
            assets = mapping[key]
            if not key.startswith(prefix):
                new_mapping[key] = assets
                used.add(key)
                continue
            source = self.assets_dir / key
            if not source.exists():
                stats["skip"] += 1
                continue
            base = _common_directory(assets) + ".ab"
            target = base
            counter = 1
            while target in used or (self.assets_dir / target).exists():
                target = f"{base[:-3]}_{counter}.ab"
                counter += 1
                stats["conflict"] += 1
            destination = self.assets_dir / target
            destination.parent.mkdir(parents=True, exist_ok=True)
            source.replace(destination)
            self.rename_map[source.name] = target
            new_mapping[target] = assets
            used.add(target)
            stats["renamed"] += 1
        self._write_mapping(new_mapping)
        self._save_rename_map()
        return stats

    def locate_bundle(self, marker: str) -> Path:
        """按资产逻辑路径前缀定位所在包。"""
        mapping = self.scan_asset_paths()
        for key, paths in mapping.items():
            if any(path.startswith(marker) for path in paths):
                target = self.assets_dir / key
                if target.exists():
                    return target
        raise FileNotFoundError(f"未找到包含 {marker} 的 AssetBundle")


def _common_directory(paths: list[str]) -> str:
    directories = [path.rsplit("/", 1)[0] for path in paths if "/" in path]
    if not directories:
        return "assets"
    prefix = directories[0]
    for directory in directories[1:]:
        while prefix and not (directory == prefix or directory.startswith(prefix + "/")):
            prefix = prefix.rsplit("/", 1)[0] if "/" in prefix else ""
    return prefix or "assets"


def _normalize_path(path: str) -> str:
    """容器里的路径大小写不统一（少量场景包是 Assets/GameRes/...），统一到 assets/...。"""
    if path.startswith("Assets/"):
        return "assets/" + path[len("Assets/"):].lower()
    return path


def _scan_bundle(path_str: str) -> tuple[str, list[str]]:
    import UnityPy

    path = Path(path_str)
    try:
        environment = UnityPy.load(path.read_bytes())
        paths: list[str] = []
        for obj in environment.objects:
            if obj.type.name != "AssetBundle":
                continue
            tree = obj.read_typetree()
            for entry in tree.get("m_Container", []):
                paths.append(_normalize_path(entry[0]))
        return path.name, sorted(set(paths))
    except Exception:  # noqa: BLE001 - 解析失败的包只跳过
        return path.name, []