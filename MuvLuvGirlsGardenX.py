from __future__ import annotations

import argparse
import gzip
import io
import json
import os
import re
import threading
import uuid
from collections import defaultdict
from concurrent.futures import ThreadPoolExecutor, as_completed
from dataclasses import dataclass
from pathlib import Path
from typing import Any, Iterable, Optional
from urllib.parse import urljoin

import lz4.block
import msgpack
import requests
from rich.console import Console
from rich.progress import (
    BarColumn,
    MofNCompleteColumn,
    Progress,
    SpinnerColumn,
    TextColumn,
    TimeRemainingColumn,
)
from rich.table import Table

from MasterMap import ENUM_MAPPINGS, FIELD_TYPE_MAP, MASTER_SCHEMA_BY_ID, MASTER_SCHEMA_BY_NAME
from UnityCatalogReader import UnityCatalogReader

console = Console()

ROOT = Path(__file__).resolve().parent
ASSETS_DIR = ROOT / "Assets"
MASTER_DIR = ROOT / "MasterData"
CATALOG_DIR = ASSETS_DIR / "Catalogs"
BUNDLE_DIR = ASSETS_DIR / "BundleAssets"
DIRECT_DIR = ASSETS_DIR / "DirectAssets"
LOGICAL_MAP_PATH = ASSETS_DIR / "logical_map.json"
GUEST_TOKEN_PATH = ASSETS_DIR / ".guest_token.json"
DEFAULT_MASTER_BIN_PATH = ASSETS_DIR / "masterdata.bin"

# 来自 1.0.77 ApplicationConfiguration
CLIENT_VERSION = "91"
CLIENT_KEY = "ODUzfhA/RX/9Kg4LpcbP/Q=="
USER_AGENT = "com.Tivadar.Best.HTTP v3.1.0.0/Unity 6000.0.59f2"

ENV_PATH = "/api/Environment/EnvConfiguration"
MASTER_API_PATH = "/api/data/master"
HELLO_TOKEN_PATH = "/api/Account/getHelloToken"
REGISTER_GUEST_PATH = "/api/Account/registerGuestAccount"
ACCESS_TOKEN_PATH = "/api/Account/getAccessToken"

CATALOGS = ("catalog", "ui_catalog", "spine_catalog", "vfx_catalog", "sound_catalog")
RLP_MARK = "rlp"

DIRECT_BANNER_PREFIX = {
    "Gacha": "ImageFiles/Banners/Gacha/",
    "EventTop": "ImageFiles/Banners/Event/",
    "LimitedTimeShop": "ImageFiles/Banners/Shop/",
    "Subscription": "ImageFiles/Banners/Shop/",
    "Shop": "ImageFiles/Banners/Shop/",
    "LoginBonus": "ImageFiles/Banners/LoginBonus/",
    "Information": "ImageFiles/Banners/Functional/",
}
DIRECT_FIXED = (
    "GZ/dmm_products.json",
    "GZ/TextFiles/Policies/UserAgreements.json",
    "GZ/TextFiles/Licenses/License.txt",
    "GZ/TextFiles/GameSettings/GameParameters.json",
    "GZ/TextFiles/GameSettings/Stamp.json",
    "GZ/TextFiles/LocalizeStrings/ja.json",
    "GZ/TextFiles/LocalizeStrings/en.json",
    "GZ/TextFiles/LocalizeStrings/tc.json",
    "GZ/TextFiles/LocalizeStrings/sc.json",
    "Origin/VideoFiles/Title/title_movie.mp4",
)

MAX_WORKERS = 128
RETRIES = 4


@dataclass(frozen=True)
class ChannelPreset:
    name: str
    env_base: str
    x_platform: str
    x_device: str
    x_rating: str
    x_language: str
    bundle_variant: str
    direct_rating: str
    runtime_platform: str
    supports_guest_auth: bool
    note: str = ""


CHANNELS: dict[str, ChannelPreset] = {
    "dmm": ChannelPreset(
        name="dmm",
        env_base="https://api-game.muvluv-girls-garden.com",
        x_platform="dmm",
        x_device="android",
        x_rating="adult",
        x_language="ja",
        bundle_variant="Default",
        direct_rating="X",
        runtime_platform="Android",
        supports_guest_auth=True,
        note="日服 DMM R18 (Android)",
    ),
    "dmm-normal": ChannelPreset(
        name="dmm-normal",
        env_base="https://api-game.muvluv-girls-garden.com",
        x_platform="dmm",
        x_device="android",
        x_rating="normal",
        x_language="ja",
        bundle_variant="Default",
        direct_rating="N",
        runtime_platform="Android",
        supports_guest_auth=True,
        note="日服 DMM 全年龄 (Android)",
    ),
    "googleplay": ChannelPreset(
        name="googleplay",
        env_base="https://api-game.muvluv-girls-garden.com",
        x_platform="google-play",
        x_device="android",
        x_rating="normal",
        x_language="ja",
        bundle_variant="Light",
        direct_rating="S",
        runtime_platform="Android",
        supports_guest_auth=True,
        note="日服 Google Play",
    ),
    "appstore": ChannelPreset(
        name="appstore",
        env_base="https://api-game.muvluv-girls-garden.com",
        x_platform="app-store",
        x_device="ios",
        x_rating="normal",
        x_language="ja",
        bundle_variant="Light",
        direct_rating="S",
        runtime_platform="iOS",
        supports_guest_auth=True,
        note="日服 App Store",
    ),
    "erolabs-asia": ChannelPreset(
        name="erolabs-asia",
        env_base="https://www.liminalprotocol.com",
        x_platform="erolabs",
        x_device="android",
        x_rating="adult",
        x_language="en",
        bundle_variant="Default",
        direct_rating="X",
        runtime_platform="Android",
        supports_guest_auth=False,
        note="Erolabs 亚服 (R18)",
    ),
    "erolabs-us": ChannelPreset(
        name="erolabs-us",
        env_base="https://api-game-eastus2.muvluv-girls-garden.com",
        x_platform="erolabs",
        x_device="android",
        x_rating="adult",
        x_language="en",
        bundle_variant="Default",
        direct_rating="X",
        runtime_platform="Android",
        supports_guest_auth=False,
        note="Erolabs 美服 (R18)",
    ),
    "steam-asia": ChannelPreset(
        name="steam-asia",
        env_base="https://api-game-eastasia.muvluv-girls-garden.com",
        x_platform="steamworks",
        x_device="client",
        x_rating="normal",
        x_language="en",
        bundle_variant="Light",
        direct_rating="S",
        runtime_platform="StandaloneWindows64",
        supports_guest_auth=False,
        note="Steam 亚服 (加补丁可用 --rating X --variant Default)",
    ),
    "johren-asia": ChannelPreset(
        name="johren-asia",
        env_base="https://api-game-eastasia.muvluv-girls-garden.com",
        x_platform="johren",
        x_device="web",
        x_rating="adult",
        x_language="en",
        bundle_variant="Default",
        direct_rating="X",
        runtime_platform="WebGL",
        supports_guest_auth=False,
        note="Johren 亚服 (R18 WebGL)",
    ),
    "nutaku-us": ChannelPreset(
        name="nutaku-us",
        env_base="https://api-game-eastus2.muvluv-girls-garden.com",
        x_platform="nutaku",
        x_device="web",
        x_rating="adult",
        x_language="en",
        bundle_variant="Guard",
        direct_rating="XG",
        runtime_platform="WebGL",
        supports_guest_auth=False,
        note="Nutaku 美服 (R18 WebGL)",
    ),
}

SESSION = requests.Session()
SESSION.headers.update({"User-Agent": USER_AGENT})


def normalize_url(url: str) -> str:
    return re.sub(r"(?<!:)//+", "/", url)


def make_api_headers(
    channel: ChannelPreset,
    *,
    language: Optional[str] = None,
    accept: str = "application/vnd.msgpack",
    token: str = "",
    content_type: Optional[str] = None,
) -> dict[str, str]:
    headers = {
        "User-Agent": USER_AGENT,
        "Accept": accept,
        "X-Platform": channel.x_platform,
        "X-Device": channel.x_device,
        "X-Rating": channel.x_rating,
        "X-Client-Version": CLIENT_VERSION,
        "X-Client-Key": CLIENT_KEY,
        "X-Language": language or channel.x_language,
        "X-Request-Id": str(uuid.uuid4()),
    }
    if content_type:
        headers["Content-Type"] = content_type
    if token:
        headers["Authorization"] = f"Bearer {token}"
    return headers


def conv(obj: Any) -> Any:
    if isinstance(obj, msgpack.Timestamp):
        return obj.to_datetime().isoformat()
    if isinstance(obj, dict):
        return {k: conv(v) for k, v in obj.items()}
    if isinstance(obj, list):
        return [conv(i) for i in obj]
    return obj


def decom(dat: list) -> bytes:
    sizes = list(msgpack.Unpacker(io.BytesIO(dat[0].data), raw=False, strict_map_key=False))
    out = bytearray()
    for i, block in enumerate(dat[1:]):
        if i < len(sizes):
            out.extend(lz4.block.decompress(block, uncompressed_size=sizes[i]))
    return bytes(out)


def restore(obj: Any, th: Optional[str] = None) -> Any:
    if th:
        if th.endswith("[]") and isinstance(obj, list):
            bt = th[:-2]
            return [restore(i, bt) for i in obj]

        if th.startswith("IDictionary<") and isinstance(obj, dict):
            m = re.search(r"IDictionary<([\w\.]+)\s*,\s*([\w\.]+)>", th)
            if m:
                kt, vt = m.groups()
                kt, vt = kt.split(".")[-1], vt.split(".")[-1]
                return {str(restore(k, kt)): restore(v, vt) for k, v in obj.items()}

        if th in MASTER_SCHEMA_BY_NAME and isinstance(obj, list):
            ro: dict[str, Any] = {"type": th}
            for i, fn in enumerate(MASTER_SCHEMA_BY_NAME[th]):
                if i < len(obj):
                    ro[fn] = restore(obj[i], FIELD_TYPE_MAP.get(th, {}).get(fn))
            return ro

        if th in ENUM_MAPPINGS and isinstance(obj, int):
            return ENUM_MAPPINGS[th].get(obj, obj)

    if isinstance(obj, list) and len(obj) == 2 and isinstance(obj[0], int) and obj[0] in MASTER_SCHEMA_BY_ID:
        tid, dat = obj
        cn, _ = MASTER_SCHEMA_BY_ID[tid]
        return restore(dat, cn)

    if isinstance(obj, dict):
        return {k: restore(v) for k, v in obj.items()}
    if isinstance(obj, list):
        return [restore(i) for i in obj]
    return obj


def unpack_msgpack_root(data: bytes) -> Any:
    unpacker = msgpack.Unpacker(io.BytesIO(data), raw=False, strict_map_key=False)
    objs = list(unpacker)
    if not objs:
        raise ValueError("empty msgpack")

    def one(raw_obj: Any) -> Any:
        if (
            isinstance(raw_obj, list)
            and raw_obj
            and isinstance(raw_obj[0], msgpack.ExtType)
            and raw_obj[0].code == 98
        ):
            return msgpack.unpackb(decom(raw_obj), raw=False, strict_map_key=False)
        return raw_obj

    if len(objs) == 1:
        return one(objs[0])
    return [one(o) for o in objs]


def extract_api_result(data: bytes) -> Any:
    objs = unpack_msgpack_root(data)
    if isinstance(objs, list) and len(objs) >= 2:
        errors = objs[0]
        if errors:
            raise RuntimeError(f"API errors: {errors!r}")
        return objs[1]
    return objs


def dump_json(path: Path, obj: Any) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(obj, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def http_request(
    method: str,
    url: str,
    *,
    headers: Optional[dict] = None,
    data: Optional[bytes] = None,
    stream: bool = False,
    timeout: int = 60,
) -> requests.Response:
    last: Optional[Exception] = None
    for attempt in range(RETRIES):
        try:
            r = SESSION.request(method, url, headers=headers, data=data, stream=stream, timeout=timeout)
            r.raise_for_status()
            return r
        except Exception as e:
            last = e
            if attempt + 1 == RETRIES:
                break
    raise RuntimeError(f"{method} failed {url}: {last}")


def http_get(url: str, *, headers: Optional[dict] = None, stream: bool = False, timeout: int = 60) -> requests.Response:
    return http_request("GET", url, headers=headers, stream=stream, timeout=timeout)


def download_file(url: str, dest: Path, expected_size: int = 0) -> bool:
    dest.parent.mkdir(parents=True, exist_ok=True)
    if dest.exists() and expected_size > 0 and dest.stat().st_size == expected_size:
        return True
    if dest.exists() and expected_size <= 0 and dest.stat().st_size > 0:
        return True

    for attempt in range(RETRIES):
        try:
            headers = {}
            mode = "wb"
            pos = 0
            if dest.exists() and expected_size > 0:
                pos = dest.stat().st_size
                if pos == expected_size:
                    return True
                if pos > expected_size:
                    dest.unlink()
                    pos = 0
                elif pos > 0:
                    headers["Range"] = f"bytes={pos}-"
                    mode = "ab"

            r = SESSION.get(url, headers=headers, stream=True, timeout=60)
            if r.status_code == 200:
                mode, pos = "wb", 0
            elif r.status_code != 206:
                r.raise_for_status()

            with dest.open(mode) as f:
                for chunk in r.iter_content(1024 * 256):
                    if chunk:
                        f.write(chunk)

            if expected_size > 0 and dest.stat().st_size != expected_size:
                raise ValueError(f"size {dest.stat().st_size} != {expected_size}")
            return True
        except Exception as e:
            if attempt + 1 == RETRIES:
                console.print(f"[red]下载失败[/] {url}: {e}")
                if dest.exists():
                    dest.unlink(missing_ok=True)
                return False
    return False


def fetch_env(
    channel: ChannelPreset,
    *,
    language: Optional[str] = None,
    save: bool = True,
) -> dict[str, Any]:
    headers = make_api_headers(channel, language=language, accept="application/json")
    r = http_get(urljoin(channel.env_base, ENV_PATH), headers=headers)
    body = r.json()
    if body.get("errors"):
        raise RuntimeError(f"EnvConfiguration errors: {body['errors']}")
    env = body["result"]
    if not env or not env.get("assetsUrl"):
        raise RuntimeError(f"渠道 {channel.name} 返回了空的 EnvConfiguration: {env!r}")
    if save:
        dump_json(MASTER_DIR / "EnvConfiguration.json", env)
    return env


def rating_folder(env: dict[str, Any], override: Optional[str] = None) -> str:
    if override:
        return override
    return "X" if env.get("isAdult") else "N"


def bundle_base(
    env: dict[str, Any],
    channel: ChannelPreset,
    *,
    rating: Optional[str] = None,
    variant: Optional[str] = None,
    platform: Optional[str] = None,
) -> str:
    base = normalize_url(env["assetsUrl"].rstrip("/") + "/")
    r = rating_folder(env, rating)
    v = variant or channel.bundle_variant
    p = platform or channel.runtime_platform
    return f"{base}{r}/{v}/{p}/"


def direct_base(
    env: dict[str, Any],
    channel: ChannelPreset,
    *,
    rating: Optional[str] = None,
) -> str:
    base = normalize_url(env["staticContentUrl"].rstrip("/") + "/")
    r = rating or channel.direct_rating
    return f"{base}{r}/"


def _load_guest_cache() -> dict[str, Any]:
    if not GUEST_TOKEN_PATH.exists():
        return {}
    try:
        return json.loads(GUEST_TOKEN_PATH.read_text(encoding="utf-8"))
    except Exception:
        return {}


def _save_guest_cache(cache: dict[str, Any]) -> None:
    dump_json(GUEST_TOKEN_PATH, cache)


def _exchange_guest_access_token(
    api_base: str,
    channel: ChannelPreset,
    refresh_token: str,
    *,
    language: Optional[str] = None,
) -> str:
    headers = make_api_headers(
        channel,
        language=language,
        accept="application/vnd.msgpack",
        content_type="application/vnd.msgpack",
    )
    r = http_request(
        "POST",
        urljoin(api_base, ACCESS_TOKEN_PATH),
        headers=headers,
        data=msgpack.packb([refresh_token]),
        timeout=30,
    )
    res = extract_api_result(r.content)
    if not (isinstance(res, list) and res and isinstance(res[0], list) and len(res[0]) >= 2 and res[0][1]):
        raise RuntimeError(f"getAccessToken 返回异常: {res!r}")
    return str(res[0][1])


def obtain_guest_access_token(
    env: dict[str, Any],
    channel: ChannelPreset,
    *,
    language: Optional[str] = None,
    reset_guest: bool = False,
) -> str:
    """使用官方 Guest 三步认证链路（getHelloToken -> registerGuestAccount -> getAccessToken）获取 Bearer JWT。"""
    if not channel.supports_guest_auth:
        raise RuntimeError(
            f"渠道 {channel.name} ({channel.x_platform}) 未开放匿名 Guest 登录，请通过 --token 或环境变量 MLGGX_TOKEN 提供 JWT"
        )

    api_base = (env.get("backendUrl") or channel.env_base).rstrip("/")
    cache_key = f"{channel.name}|{api_base}"
    cache = _load_guest_cache()

    if not reset_guest and cache_key in cache and cache[cache_key].get("refresh_token"):
        try:
            token = _exchange_guest_access_token(
                api_base, channel, cache[cache_key]["refresh_token"], language=language
            )
            console.print(f"[green]Guest[/] 已使用缓存 RefreshToken 换取 AccessToken ({channel.name})")
            return token
        except Exception as e:
            console.print(f"[yellow]缓存的 Guest RefreshToken 失效，重新注册[/]: {e}")

    headers = make_api_headers(
        channel,
        language=language,
        accept="application/vnd.msgpack",
        content_type="application/vnd.msgpack",
    )
    r1 = http_request("POST", urljoin(api_base, HELLO_TOKEN_PATH), headers=headers, data=b"", timeout=30)
    res1 = extract_api_result(r1.content)
    if not (isinstance(res1, list) and res1 and isinstance(res1[0], list) and len(res1[0]) >= 2 and res1[0][1]):
        raise RuntimeError(f"getHelloToken 返回异常: {res1!r}")
    hello_token = str(res1[0][1])

    headers2 = make_api_headers(
        channel,
        language=language,
        accept="application/vnd.msgpack",
        content_type="application/vnd.msgpack",
    )
    r2 = http_request(
        "POST",
        urljoin(api_base, REGISTER_GUEST_PATH),
        headers=headers2,
        data=msgpack.packb([hello_token]),
        timeout=30,
    )
    res2 = extract_api_result(r2.content)
    outcome = res2[1] if isinstance(res2, list) and len(res2) >= 2 else None
    if not (isinstance(res2, list) and res2 and isinstance(res2[0], list) and len(res2[0]) >= 2 and res2[0][1]):
        outcome_map = {1: "Success", 2: "InvalidToken", 3: "ExpiredToken", 4: "InvalidIpAddress", 5: "Restricted"}
        outcome_name = outcome_map.get(outcome, str(outcome))
        raise RuntimeError(
            f"registerGuestAccount 失败 (Outcome={outcome_name})；若触发同 IP 频控(Restricted)，请稍后再试或使用 --token"
        )

    refresh_token = str(res2[0][1])
    cache[cache_key] = {"refresh_token": refresh_token}
    _save_guest_cache(cache)

    access_token = _exchange_guest_access_token(api_base, channel, refresh_token, language=language)
    try:
        cache_disp = str(GUEST_TOKEN_PATH.relative_to(ROOT))
    except ValueError:
        cache_disp = str(GUEST_TOKEN_PATH)
    console.print(f"[green]Guest[/] 已注册游客并换取 AccessToken（RefreshToken 已缓存至 {cache_disp}）")
    return access_token


def sync_catalogs(cdn_base: str, names: Iterable[str] = CATALOGS) -> dict[str, Path]:
    CATALOG_DIR.mkdir(parents=True, exist_ok=True)
    out: dict[str, Path] = {}
    for name in names:
        hash_url = f"{cdn_base}{name}.hash"
        bin_url = f"{cdn_base}{name}.bin"
        hash_path = CATALOG_DIR / f"{name}.hash"
        bin_path = CATALOG_DIR / f"{name}.bin"
        json_path = CATALOG_DIR / f"{name}.json"

        remote_hash = http_get(hash_url).text.strip()
        local_hash = hash_path.read_text(encoding="utf-8").strip() if hash_path.exists() else ""
        need = remote_hash != local_hash or not bin_path.exists()
        if need:
            console.print(f"[cyan]catalog[/] {name} {remote_hash}")
            if not download_file(bin_url, bin_path):
                raise RuntimeError(f"catalog bin failed: {name}")
            hash_path.write_text(remote_hash + "\n", encoding="utf-8")
        else:
            console.print(f"[dim]catalog skip[/] {name} ({remote_hash})")

        reader = UnityCatalogReader(str(bin_path))
        reader.export_to_json(str(json_path), flat_structure=True)
        out[name] = bin_path
        console.print(f"  → {len(reader.get_asset_list())} locations")
    return out


def collect_remote_bundles(catalog_paths: dict[str, Path]) -> tuple[dict[str, int], list[dict[str, Any]]]:
    """返回 {bundle_name: size} 与 logical_map 条目。"""
    bundles: dict[str, int] = {}
    logical: list[dict[str, Any]] = []
    seen_logical: set[str] = set()

    for cat, path in catalog_paths.items():
        reader = UnityCatalogReader(str(path))
        for asset in reader.get_asset_list():
            iid = asset["internal_id"]
            pk = str(asset["primary_key"])
            provider = asset["provider_id"]

            if "AssetBundleProvider" in provider and RLP_MARK in iid:
                name = pk if pk.endswith(".bundle") else iid.split("/")[-1]
                size = int(asset.get("bundle_size") or 0)
                bundles[name] = max(bundles.get(name, 0), size)

            if "BundledAssetProvider" in provider and ("/" in pk or pk.startswith("GameUi")):
                deps = []
                for dep in asset.get("dependencies") or []:
                    di = dep.get("internal_id") or ""
                    if RLP_MARK in di:
                        deps.append(dep.get("primary_key") or di.split("/")[-1])
                if deps and pk not in seen_logical:
                    seen_logical.add(pk)
                    logical.append(
                        {
                            "key": pk,
                            "catalog": cat,
                            "internal_id": iid,
                            "bundles": deps,
                            "resource_type": (asset.get("resource_type") or {}).get("class_name"),
                        }
                    )
    return bundles, logical


def sync_bundles(cdn_base: str, bundles: dict[str, int]) -> None:
    BUNDLE_DIR.mkdir(parents=True, exist_ok=True)
    items = sorted(bundles.items())
    if not items:
        console.print("[yellow]无远程 bundle[/]")
        return

    ok = fail = 0
    lock = threading.Lock()

    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        TimeRemainingColumn(),
        console=console,
    ) as progress:
        task = progress.add_task("bundles", total=len(items))

        def one(name: str, size: int) -> None:
            nonlocal ok, fail
            dest = BUNDLE_DIR / name
            url = f"{cdn_base}{name}"
            good = download_file(url, dest, expected_size=size)
            with lock:
                if good:
                    ok += 1
                else:
                    fail += 1
                progress.advance(task)

        with ThreadPoolExecutor(max_workers=MAX_WORKERS) as ex:
            futs = [ex.submit(one, n, s) for n, s in items]
            for f in as_completed(futs):
                f.result()

    console.print(f"[green]bundles[/] ok={ok} fail={fail} dir={BUNDLE_DIR}")


def _maybe_gunzip(data: bytes) -> bytes:
    if len(data) >= 2 and data[0] == 0x1F and data[1] == 0x8B:
        return gzip.decompress(data)
    return data


def fetch_direct(url: str, dest: Path, *, quiet_404: bool = True) -> bool:
    dest.parent.mkdir(parents=True, exist_ok=True)
    if dest.exists() and dest.stat().st_size > 0:
        return True
    try:
        r = SESSION.get(url, timeout=60, headers={"User-Agent": USER_AGENT, "Accept-Encoding": "identity"})
        if r.status_code == 404:
            if not quiet_404:
                console.print(f"[dim]404[/] {url}")
            return False
        r.raise_for_status()
        dest.write_bytes(_maybe_gunzip(r.content))
        return True
    except Exception as e:
        console.print(f"[red]direct fail[/] {url}: {e}")
        return False


def collect_direct_jobs(master_by_type: dict[str, list[dict]]) -> list[tuple[str, str]]:
    tex = "ASTC"
    jobs: list[tuple[str, str]] = []
    seen: set[str] = set()

    def add(cdn_rel: str, local_rel: Optional[str] = None) -> None:
        local_rel = local_rel or cdn_rel
        if local_rel.endswith(".gz"):
            local_rel = local_rel[:-3]
        if cdn_rel not in seen:
            seen.add(cdn_rel)
            jobs.append((cdn_rel, local_rel))

    for rel in DIRECT_FIXED:
        if rel.startswith("GZ/"):
            add(f"{rel}.gz" if not rel.endswith(".gz") else rel, rel)
        else:
            add(rel, rel)

    for row in master_by_type.get("BannerMaster", []):
        path = row.get("ImageStaticPath")
        if not path:
            continue
        jt = str(row.get("JumpType") or "")
        prefix = DIRECT_BANNER_PREFIX.get(jt, "ImageFiles/Banners/Gacha/")
        if path == "Information":
            prefix = "ImageFiles/Banners/Functional/"
        rel = f"{tex}/{prefix}{path}.astc.gz"
        add(rel, f"{tex}/{prefix}{path}.astc")

    for row in master_by_type.get("LoginBonusMaster", []):
        for field, folder in (
            ("BackgroundAssetId", "ImageFiles/Backgrounds/LoginBonus/"),
            ("AssetId", "ImageFiles/Logos/LoginBonus/"),
        ):
            aid = row.get(field)
            if aid is None or aid == "":
                continue
            rel = f"{tex}/{folder}{aid}.astc.gz"
            add(rel, f"{tex}/{folder}{aid}.astc")

    for row in master_by_type.get("GachaMaster", []):
        for field, folder in (
            ("BannerAssetId", "ImageFiles/Banners/Gacha/"),
            ("LogoAssetId", "ImageFiles/Logos/Gacha/"),
        ):
            aid = row.get(field)
            if not aid:
                continue
            rel = f"{tex}/{folder}{aid}.astc.gz"
            add(rel, f"{tex}/{folder}{aid}.astc")
        if row.get("BackgroundAssetType") in (4, "DirectAssetTexture") and row.get("BackgroundAssetId"):
            aid = row["BackgroundAssetId"]
            rel = f"{tex}/ImageFiles/Backgrounds/Gacha/{aid}.astc.gz"
            add(rel, f"{tex}/ImageFiles/Backgrounds/Gacha/{aid}.astc")

    for row in master_by_type.get("EventMaster", []):
        aid = row.get("LogoAssetId")
        if aid:
            rel = f"{tex}/ImageFiles/Logos/Event/{aid}.astc.gz"
            add(rel, f"{tex}/ImageFiles/Logos/Event/{aid}.astc")

    return jobs


def sync_direct(cdn_base: str, jobs: list[tuple[str, str]]) -> None:
    if not jobs:
        return
    ok = fail = 0
    lock = threading.Lock()
    with Progress(
        SpinnerColumn(),
        TextColumn("[progress.description]{task.description}"),
        BarColumn(),
        MofNCompleteColumn(),
        console=console,
    ) as progress:
        task = progress.add_task("direct", total=len(jobs))

        def one(cdn_rel: str, local_rel: str) -> None:
            nonlocal ok, fail
            url = f"{cdn_base}{cdn_rel}"
            dest = DIRECT_DIR / local_rel
            good = fetch_direct(url, dest)
            with lock:
                ok += int(good)
                fail += int(not good)
                progress.advance(task)

        with ThreadPoolExecutor(max_workers=MAX_WORKERS) as ex:
            futs = [ex.submit(one, a, b) for a, b in jobs]
            for f in as_completed(futs):
                f.result()
    console.print(f"[green]direct[/] ok={ok} fail={fail} (404 计入 fail，可忽略)")


def fetch_master_manifest(
    env: dict[str, Any],
    channel: ChannelPreset,
    token: str,
    *,
    language: Optional[str] = None,
) -> dict[str, Any]:
    api_base = (env.get("backendUrl") or channel.env_base).rstrip("/")
    headers = make_api_headers(
        channel,
        language=language,
        accept="application/vnd.msgpack",
        token=token,
    )
    r = http_get(urljoin(api_base, MASTER_API_PATH), headers=headers)
    data = extract_api_result(r.content)
    if not (isinstance(data, list) and len(data) >= 4):
        raise RuntimeError(f"unexpected master manifest: {data!r}")
    manifest = {
        "Uri": data[0],
        "SasToken": data[1],
        "Version": data[2],
        "PublishTimestamp": data[3],
    }
    dump_json(MASTER_DIR / "_manifest.json", manifest)
    return manifest


def download_master_bin(env: dict[str, Any], manifest: dict[str, Any], dest: Path) -> Path:
    base = normalize_url(env["masterDataUrl"].rstrip("/") + "/")
    url = base + manifest["Uri"].lstrip("/") + manifest["SasToken"]
    console.print(f"[cyan]master bin[/] {manifest['Uri']} (v{manifest['Version']})")
    if dest.exists():
        dest.unlink()
    if not download_file(url, dest):
        raise RuntimeError("masterdata download failed")
    return dest


def export_master_tables(records: list[Any], version: Any) -> dict[str, list[dict]]:
    MASTER_DIR.mkdir(parents=True, exist_ok=True)
    by: dict[str, list[dict]] = defaultdict(list)
    unknown = 0
    for r in records:
        if isinstance(r, dict) and "type" in r:
            t = r["type"]
            by[t].append({k: v for k, v in r.items() if k != "type"})
        else:
            unknown += 1
            by["_unknown"].append(r if not isinstance(r, dict) else r)

    keep = {f"{t}.json" for t in by} | {"_package.json", "_manifest.json", "EnvConfiguration.json"}
    for p in MASTER_DIR.glob("*.json"):
        if p.name not in keep:
            p.unlink()

    for t, rows in by.items():
        dump_json(MASTER_DIR / f"{t}.json", rows)

    dump_json(
        MASTER_DIR / "_package.json",
        {"version": version, "tables": sorted(by), "row_count": sum(len(v) for v in by.values()), "unknown": unknown},
    )
    console.print(f"[green]MasterData[/] tables={len(by)} version={version} unknown={unknown} → {MASTER_DIR}")
    return by


def process_master_bin(path: Path) -> dict[str, list[dict]]:
    data = path.read_bytes()
    unpacker = msgpack.Unpacker(raw=True, strict_map_key=False)
    unpacker.feed(data)
    root = next(unpacker)
    if (
        isinstance(root, list)
        and len(root) > 1
        and isinstance(root[0], msgpack.ExtType)
        and root[0].code == 98
    ):
        payload = decom(root)
        obj = msgpack.unpackb(payload, raw=False, strict_map_key=False)
    else:
        obj = msgpack.unpackb(data, raw=False, strict_map_key=False)
    restored = conv(restore(obj))
    if not (isinstance(restored, list) and len(restored) >= 2):
        raise RuntimeError("bad master package")
    return export_master_tables(restored[0], restored[1])


def load_local_master_tables() -> dict[str, list[dict]]:
    out: dict[str, list[dict]] = {}
    if not MASTER_DIR.exists():
        return out
    for p in MASTER_DIR.glob("*.json"):
        if p.name.startswith("_") or p.name == "EnvConfiguration.json":
            continue
        try:
            data = json.loads(p.read_text(encoding="utf-8"))
            if isinstance(data, list):
                out[p.stem] = data
        except Exception:
            continue
    return out


def cmd_status(args: argparse.Namespace) -> None:
    if args.all_channels:
        table = Table(title="各渠道 EnvConfiguration & Catalog 状态（无需 JWT）")
        table.add_column("Channel", style="cyan")
        table.add_column("Guest", style="green")
        table.add_column("Backend")
        table.add_column("Bundle CDN")
        table.add_column("catalog.hash")
        for ch in CHANNELS.values():
            try:
                env = fetch_env(ch, save=False)
                bbase = bundle_base(env, ch)
                r = SESSION.get(f"{bbase}catalog.hash", timeout=10)
                chash = r.text.strip()[:12] if r.status_code == 200 else f"HTTP {r.status_code}"
                table.add_row(
                    ch.name,
                    "YES" if ch.supports_guest_auth else "NO",
                    env.get("backendUrl") or "-",
                    bbase,
                    chash,
                )
            except Exception as e:
                table.add_row(ch.name, "YES" if ch.supports_guest_auth else "NO", f"[red]{e}[/]", "-", "-")
        console.print(table)
        return

    ch = CHANNELS[args.channel]
    env = fetch_env(ch, language=args.lang, save=False)
    bbase = bundle_base(env, ch, rating=args.rating, variant=args.variant, platform=args.platform)
    dbase = direct_base(env, ch, rating=args.rating)

    console.print(f"[bold cyan]渠道[/]: {ch.name} ({ch.note})")
    console.print(f"  Backend   : {env.get('backendUrl')}")
    console.print(f"  Bundle CDN: {bbase}")
    console.print(f"  Direct CDN: {dbase}")
    console.print(f"  Master CDN: {env.get('masterDataUrl')}")
    console.print(f"  Guest Auth: {'支持（免手动 JWT）' if ch.supports_guest_auth else '不支持（需 --token）'}")

    cat_table = Table(title="Catalog Hash 对比")
    cat_table.add_column("Catalog")
    cat_table.add_column("Local")
    cat_table.add_column("Remote")
    cat_table.add_column("Status")
    for name in CATALOGS:
        lp = CATALOG_DIR / f"{name}.hash"
        lh = lp.read_text(encoding="utf-8").strip() if lp.exists() else "-"
        try:
            rh = http_get(f"{bbase}{name}.hash", timeout=15).text.strip()
        except Exception as e:
            rh = f"ERR: {e}"
        status = "[green]最新[/]" if lh == rh else "[yellow]需更新[/]"
        cat_table.add_row(name, lh, rh, status)
    console.print(cat_table)

    pkg_path = MASTER_DIR / "_package.json"
    if pkg_path.exists():
        pkg = json.loads(pkg_path.read_text(encoding="utf-8"))
        console.print(
            f"[blue]本地 MasterData[/]: version={pkg.get('version')} tables={len(pkg.get('tables', []))} rows={pkg.get('row_count')}"
        )
    else:
        console.print("[yellow]本地 MasterData[/]: 尚未导出")

    bundle_cnt = sum(1 for _ in BUNDLE_DIR.glob("*.bundle")) if BUNDLE_DIR.exists() else 0
    console.print(f"[blue]本地 BundleAssets[/]: {bundle_cnt} 个文件 | Guest缓存: {'有' if GUEST_TOKEN_PATH.exists() else '无'}")


def cmd_catalog(args: argparse.Namespace) -> tuple[dict[str, int], list[dict[str, Any]], str, dict[str, Any]]:
    ch = CHANNELS[args.channel]
    ASSETS_DIR.mkdir(parents=True, exist_ok=True)
    MASTER_DIR.mkdir(parents=True, exist_ok=True)

    env = fetch_env(ch, language=args.lang, save=True)
    bbase = bundle_base(env, ch, rating=args.rating, variant=args.variant, platform=args.platform)
    console.print(f"[blue]bundle CDN[/] {bbase}")

    cat_names = [c.strip() for c in args.catalogs.split(",") if c.strip()]
    catalog_paths = sync_catalogs(bbase, cat_names)
    bundles, logical = collect_remote_bundles(catalog_paths)
    dump_json(LOGICAL_MAP_PATH, {"count": len(logical), "entries": logical})
    console.print(f"[green]logical keys[/] {len(logical)} remote bundles={len(bundles)}")
    return bundles, logical, bbase, env


def cmd_masterdata(args: argparse.Namespace) -> dict[str, list[dict]]:
    ch = CHANNELS[args.channel]
    ASSETS_DIR.mkdir(parents=True, exist_ok=True)
    MASTER_DIR.mkdir(parents=True, exist_ok=True)

    if args.master_bin:
        if not args.master_bin.exists():
            raise FileNotFoundError(f"未找到本地 masterdata.bin: {args.master_bin}")
        console.print(f"[cyan]离线解析[/] {args.master_bin}")
        return process_master_bin(args.master_bin)

    env = fetch_env(ch, language=args.lang, save=True)
    token = (args.token or "").strip()

    manifest: Optional[dict[str, Any]] = None
    if token:
        manifest = fetch_master_manifest(env, ch, token, language=args.lang)
    elif ch.supports_guest_auth:
        guest_token = obtain_guest_access_token(
            env, ch, language=args.lang, reset_guest=args.reset_guest
        )
        manifest = fetch_master_manifest(env, ch, guest_token, language=args.lang)
    else:
        man_path = MASTER_DIR / "_manifest.json"
        if man_path.exists():
            console.print(f"[yellow]渠道 {ch.name} 不支持匿名 Guest，复用本地 _manifest.json[/]")
            manifest = json.loads(man_path.read_text(encoding="utf-8"))
        else:
            raise RuntimeError(
                f"渠道 {ch.name} 不支持匿名 Guest 登录，请传入 --token / 环境变量 MLGGX_TOKEN，或使用 --master-bin 离线解析"
            )

    pkg_path = MASTER_DIR / "_package.json"
    if not args.force and pkg_path.exists():
        pkg = json.loads(pkg_path.read_text(encoding="utf-8"))
        if str(pkg.get("version")) == str(manifest.get("Version")):
            console.print(f"[green]MasterData 已是最新[/] version={manifest['Version']}（加 --force 可强制重导）")
            return load_local_master_tables()

    bin_path = DEFAULT_MASTER_BIN_PATH
    download_master_bin(env, manifest, bin_path)
    return process_master_bin(bin_path)


def cmd_assets(args: argparse.Namespace, *, master_by: Optional[dict[str, list[dict]]] = None) -> None:
    ch = CHANNELS[args.channel]
    bundles, _, bbase, env = cmd_catalog(args)
    dbase = direct_base(env, ch, rating=args.rating)
    console.print(f"[blue]direct CDN[/] {dbase}")

    if not args.skip_bundles:
        sync_bundles(bbase, bundles)

    if not args.skip_direct:
        tables = master_by if master_by is not None else load_local_master_tables()
        jobs = collect_direct_jobs(tables)
        sync_direct(dbase, jobs)


def cmd_schema(args: argparse.Namespace) -> None:
    from GenerateMasterMap import generate

    cs_path = Path(args.cs)
    out_path = Path(args.out)
    if not cs_path.exists():
        raise FileNotFoundError(f"未找到 C# dump 文件: {cs_path}")
    generate(cs_path, out_path)
    console.print(f"[green]Schema 已生成[/] {cs_path} → {out_path}")


def build_parser() -> argparse.ArgumentParser:
    shared = argparse.ArgumentParser(add_help=False)
    shared.add_argument(
        "--channel",
        default="dmm",
        choices=tuple(CHANNELS.keys()),
        help="渠道预设（默认 dmm；支持 erolabs-asia / erolabs-us / steam-asia / johren-asia / nutaku-us / googleplay / appstore）",
    )
    shared.add_argument("--rating", choices=("X", "N"), help="覆盖分级目录 (X / N)")
    shared.add_argument("--variant", choices=("Default", "Light", "Guard"), help="覆盖 BundleAssets 变体目录")
    shared.add_argument(
        "--platform",
        choices=("Android", "iOS", "StandaloneWindows64", "WebGL"),
        help="覆盖 Unity 运行平台目录（默认随渠道预设）",
    )
    shared.add_argument("--lang", default=None, help="覆盖 X-Language 请求头（默认随渠道预设）")

    parser = argparse.ArgumentParser(
        description="《Muv-Luv Girls Garden》资产清单、热更资源与数据表同步工具"
    )
    sub = parser.add_subparsers(dest="command", required=True)

    p_status = sub.add_parser("status", parents=[shared], help="查看远程环境配置、Catalog Hash 与本地导出状态（无需 JWT）")
    p_status.add_argument("--all-channels", action="store_true", help="探测全部渠道的 EnvConfiguration 与 catalog.hash")

    p_cat = sub.add_parser("catalog", parents=[shared], help="仅同步并解析 Addressables Catalog 到 Assets/Catalogs/（无需 JWT）")
    p_cat.add_argument("--catalogs", default=",".join(CATALOGS), help="逗号分隔 catalog 名")

    p_master = sub.add_parser(
        "masterdata",
        aliases=["data"],
        parents=[shared],
        help="拉取并反序列化数据表到 MasterData/（日服默认 Guest 免手动 JWT）",
    )
    p_master.add_argument("--token", default=os.environ.get("MLGGX_TOKEN", ""), help="可选：手动指定 Bearer JWT")
    p_master.add_argument("--master-bin", type=Path, help="离线解析本地 masterdata.bin")
    p_master.add_argument("--force", action="store_true", help="忽略本地版本缓存强制重新下载解析")
    p_master.add_argument("--reset-guest", action="store_true", help="清除缓存的 Guest RefreshToken 并重新注册")

    p_assets = sub.add_parser("assets", parents=[shared], help="同步 Catalog、BundleAssets 与 DirectAssets 到 Assets/（无需 JWT）")
    p_assets.add_argument("--catalogs", default=",".join(CATALOGS), help="逗号分隔 catalog 名")
    p_assets.add_argument("--skip-bundles", action="store_true", help="跳过下载 BundleAssets")
    p_assets.add_argument("--skip-direct", action="store_true", help="跳过下载 DirectAssets")

    p_schema = sub.add_parser("schema", help="从 cs/il2cpp.cs 重新生成 MasterMap.py")
    p_schema.add_argument("--cs", default=str(ROOT / "cs" / "il2cpp.cs"), help="il2cpp.cs 路径")
    p_schema.add_argument("--out", default=str(ROOT / "MasterMap.py"), help="输出 MasterMap.py 路径")

    p_all = sub.add_parser("all", parents=[shared], help="依次执行 masterdata 与 assets")
    p_all.add_argument("--token", default=os.environ.get("MLGGX_TOKEN", ""), help="可选：手动指定 Bearer JWT")
    p_all.add_argument("--master-bin", type=Path, help="离线解析本地 masterdata.bin")
    p_all.add_argument("--force", action="store_true", help="强制重新下载解析 MasterData")
    p_all.add_argument("--reset-guest", action="store_true", help="清除缓存的 Guest RefreshToken 并重新注册")
    p_all.add_argument("--catalogs", default=",".join(CATALOGS), help="逗号分隔 catalog 名")
    p_all.add_argument("--skip-bundles", action="store_true", help="跳过下载 BundleAssets")
    p_all.add_argument("--skip-direct", action="store_true", help="跳过下载 DirectAssets")

    return parser


def main() -> None:
    parser = build_parser()
    args = parser.parse_args()

    if args.command == "status":
        cmd_status(args)
    elif args.command == "catalog":
        cmd_catalog(args)
    elif args.command in ("masterdata", "data"):
        cmd_masterdata(args)
    elif args.command == "assets":
        cmd_assets(args)
    elif args.command == "schema":
        cmd_schema(args)
    elif args.command == "all":
        master_by = cmd_masterdata(args)
        cmd_assets(args, master_by=master_by)

    console.print("[bold green]done[/]")


if __name__ == "__main__":
    main()
