from __future__ import annotations

import argparse
import json
import struct
import zipfile
from pathlib import Path
from typing import Any, Optional

UNITY_FALLBACK_VERSION = "6000.0.59f2"

GAME_RATINGS = {
    0: "Normal",
    1: "Rated",
}

GAME_PLATFORMS = {
    0: "Unknown",
    1: "Dmm",
    2: "GooglePlay",
    3: "AppStore",
    4: "Johren",
    5: "Erolabs",
    6: "Nutaku",
    7: "Steamworks",
}

GAME_ENVIRONMENTS = {
    0: "Unknown",
    1: "Local",
    2: "Development",
    3: "Development01",
    4: "Review",
    5: "Staging",
    6: "Production",
    7: "Development02",
    8: "PreRegistration",
    9: "Development03",
    10: "Feature01",
    11: "Feature02",
    12: "Feature03",
}

UNITY_LOG_TYPES = {
    0: "Error",
    1: "Assert",
    2: "Warning",
    3: "Log",
    4: "Exception",
}

ADJUST_ENVIRONMENTS = {
    0: "Sandbox",
    1: "Production",
}

# 按 1.0.77 Assets.Configuration.ApplicationConfiguration (TypeDefIndex: 31603)
# 全部 [SerializeField] 声明顺序排列
CONFIG_FIELDS: tuple[tuple[str, str], ...] = (
    ("GameTitleNormal", "string"),
    ("GameTitleRated", "string"),
    ("GameEnglishTitleNormal", "string"),
    ("GameEnglishTitleRated", "string"),
    ("GameDemoTitle", "string"),
    ("GameRating", "int"),
    ("DisplayVersion", "string"),
    ("BundleVersion", "int"),
    ("GamePlatform", "int"),
    ("GameEnvironment", "int"),
    ("ServerEnvironmentUrl", "string"),
    ("AsiaServerEnvironmentUrl", "string"),
    ("UsServerEnvironmentUrl", "string"),
    ("ErolabsAsiaServerEnvironmentUrl", "string"),
    ("ErolabsUsServerEnvironmentUrl", "string"),
    ("InstanceLifetime", "int"),
    ("InstanceQuantityAllowance", "int"),
    ("ClientKey", "string"),
    ("IsSandbox", "bool"),
    ("IsDevelopmentBuild", "bool"),
    ("DisableUnityEditorPlatform", "bool"),
    ("EnableNoaDebugger", "bool"),
    ("DmmNormalApplicationId", "string"),
    ("DmmRatedApplicationId", "string"),
    ("GooglePlayApplicationId", "string"),
    ("JohrenApplicationId", "string"),
    ("JohrenTitleId", "string"),
    ("ErolabsApplicationId", "string"),
    ("ErolabsHyenaId", "string"),
    ("GoogleSignInWebClientId", "string"),
    ("AppStoreStoreId", "string"),
    ("SteamworksAppId", "uint"),
    ("MinimalLogLevel", "int"),
    ("AdjustToken", "string"),
    ("AdjustEnvironment", "int"),
    ("DmmAndroidApplicationId", "string"),
    ("DmmAndroidConsumerKey", "string"),
    ("DmmAndroidConsumerSecret", "string"),
    ("DmmAndroidXApplicationId", "string"),
    ("DmmAndroidXConsumerKey", "string"),
    ("DmmAndroidXConsumerSecret", "string"),
    ("DmmIPhoneApplicationId", "string"),
    ("DmmIPhoneConsumerKey", "string"),
    ("DmmIPhoneConsumerSecret", "string"),
    ("DmmIPhoneXApplicationId", "string"),
    ("DmmIPhoneXConsumerKey", "string"),
    ("DmmIPhoneXConsumerSecret", "string"),
    ("DmmIPhoneRedirectUrl", "string"),
    ("DmmIPhoneClientId", "string"),
    ("DmmIPhoneClientSecret", "string"),
    ("DmmIPhoneSecretKey", "string"),
    ("DmmIPhoneXRedirectUrl", "string"),
    ("DmmIPhoneXClientId", "string"),
    ("DmmIPhoneXClientSecret", "string"),
    ("DmmIPhoneXSecretKey", "string"),
    ("NutakuApplicationId", "string"),
    ("NutakuTitleId", "string"),
    ("NutakuStandaloneTitleId", "string"),
    ("ErolabsGameId", "int"),
    ("dmmWebglXIAPToken", "string"),
    ("dmmWebglIAPToken", "string"),
    ("dmmAndroidXIAPToken", "string"),
    ("dmmAndroidIAPToken", "string"),
    ("dmmIOSXIAPToken", "string"),
    ("dmmIOSIAPToken", "string"),
    ("dmmClientXIAPToken", "string"),
    ("dmmClientIAPToken", "string"),
)

ENUM_FIELD_TABLES = {
    "GameRating": GAME_RATINGS,
    "GamePlatform": GAME_PLATFORMS,
    "GameEnvironment": GAME_ENVIRONMENTS,
    "MinimalLogLevel": UNITY_LOG_TYPES,
    "AdjustEnvironment": ADJUST_ENVIRONMENTS,
}


class BinaryParser:
    def __init__(self, data: bytes, offset: int = 0):
        self.data = data
        self.offset = offset

    def _align(self) -> None:
        """将当前偏移量移动到最近的 4 字节边界。"""
        self.offset = (self.offset + 3) & ~3

    def _ensure(self, size: int) -> None:
        if self.offset + size > len(self.data):
            raise EOFError(
                f"读取越界: offset=0x{self.offset:X}, need={size}, total=0x{len(self.data):X}"
            )

    def read_int(self) -> int:
        self._ensure(4)
        val = struct.unpack_from("<i", self.data, self.offset)[0]
        self.offset += 4
        return val

    def read_uint(self) -> int:
        self._ensure(4)
        val = struct.unpack_from("<I", self.data, self.offset)[0]
        self.offset += 4
        return val

    def read_long(self) -> int:
        self._ensure(8)
        val = struct.unpack_from("<q", self.data, self.offset)[0]
        self.offset += 8
        return val

    def read_bool(self) -> bool:
        self._ensure(1)
        val = self.data[self.offset] != 0
        self.offset += 1
        self._align()
        return val

    def read_string(self) -> str:
        length = self.read_int()
        if not (0 <= length <= len(self.data) - self.offset):
            raise ValueError(
                f"无效字符串长度 {length} @ offset=0x{self.offset - 4:X}"
            )
        string_data = self.data[self.offset : self.offset + length]
        self.offset += length
        self._align()
        return string_data.decode("utf-8", errors="replace")


def _detect_fields_offset(raw_bytes: bytes) -> tuple[Optional[str], int]:
    """解析 Unity MonoBehaviour 标准头（m_GameObject/m_Enabled/m_Script/m_Name）定位字段起始偏移。"""
    if len(raw_bytes) >= 0x20:
        try:
            p = BinaryParser(raw_bytes, 0)
            p.read_int()  # m_GameObject.m_FileID
            p.read_long()  # m_GameObject.m_PathID
            p.read_bool()  # m_Enabled (+ align4)
            p.read_int()  # m_Script.m_FileID
            p.read_long()  # m_Script.m_PathID
            name = p.read_string()  # m_Name
            if "Application" in name or "Configuration" in name:
                return name, p.offset
        except Exception:
            pass
    return None, 0


def parse_application_configuration(
    raw_bytes: bytes, offset: Optional[int] = None
) -> dict[str, Any]:
    asset_name: Optional[str] = None
    if offset is None:
        asset_name, start_offset = _detect_fields_offset(raw_bytes)
    else:
        start_offset = offset

    parser = BinaryParser(raw_bytes, start_offset)
    config: dict[str, Any] = {}
    if asset_name is not None:
        config["_AssetName"] = asset_name

    for field_name, field_type in CONFIG_FIELDS:
        if field_type == "string":
            config[field_name] = parser.read_string()
        elif field_type == "int":
            config[field_name] = parser.read_int()
        elif field_type == "uint":
            config[field_name] = parser.read_uint()
        elif field_type == "long":
            config[field_name] = parser.read_long()
        elif field_type == "bool":
            config[field_name] = parser.read_bool()
        else:
            raise ValueError(f"不支持的字段类型: {field_type}")

    config["_ParsedBytes"] = parser.offset
    config["_TotalBytes"] = len(raw_bytes)
    return config


def _extract_monobehaviour_from_unity_bytes(data: bytes) -> Optional[bytes]:
    try:
        import UnityPy
    except ImportError:
        return None

    UnityPy.config.FALLBACK_UNITY_VERSION = UNITY_FALLBACK_VERSION
    try:
        env = UnityPy.load(data)
    except Exception:
        return None

    for obj in env.objects:
        if obj.type.name != "MonoBehaviour":
            continue
        raw = obj.get_raw_data()
        if b"Application Configuration" in raw or b"EnvConfiguration" in raw:
            return raw
    return None


def load_raw_bytes(path: Path) -> bytes:
    if not path.is_file():
        raise FileNotFoundError(f"未找到文件: {path}")

    # 1. APK / ZIP：扫描 assets/bin/Data/ 内含配置资产的 serialized file
    if zipfile.is_zipfile(path):
        with zipfile.ZipFile(path) as zf:
            for name in zf.namelist():
                if not name.startswith("assets/bin/Data/") or name.endswith("/"):
                    continue
                if "global-metadata" in name or name.endswith(".json"):
                    continue
                blob = zf.read(name)
                if b"Application Configuration" not in blob and b"EnvConfiguration" not in blob:
                    continue
                extracted = _extract_monobehaviour_from_unity_bytes(blob)
                if extracted is not None:
                    return extracted
        raise RuntimeError(f"未在压缩包 {path} 中找到 ApplicationConfiguration MonoBehaviour")

    # 2. Unity serialized asset 或原始 MonoBehaviour 二进制
    data = path.read_bytes()
    extracted = _extract_monobehaviour_from_unity_bytes(data)
    if extracted is not None:
        return extracted
    return data


def load_application_configuration(
    path: Path, offset: Optional[int] = None
) -> dict[str, Any]:
    raw_bytes = load_raw_bytes(path)
    return parse_application_configuration(raw_bytes, offset=offset)


def format_value(key: str, value: Any, *, show_tokens: bool = False) -> str:
    if key in ENUM_FIELD_TABLES and isinstance(value, int):
        label = ENUM_FIELD_TABLES[key].get(value, "Unknown")
        return f"{label} ({value})"
    if not show_tokens and isinstance(value, str) and len(value) > 120:
        return f"{value[:48]}... (len={len(value)})"
    return str(value)


def main() -> None:
    ap = argparse.ArgumentParser(
        description="解析《Muv-Luv Girls Garden》1.0.77+ ApplicationConfiguration（支持 APK / Unity 资产文件 / 原始 MonoBehaviour）"
    )
    ap.add_argument(
        "path",
        type=Path,
        help="APK 路径、assets/bin/Data/<hash> 资产文件或已提取的 MonoBehaviour 原始二进制",
    )
    ap.add_argument("--offset", type=lambda s: int(s, 0), default=None, help="手动指定字段起始偏移（默认自动识别）")
    ap.add_argument("--json", action="store_true", help="以 JSON 格式输出全部字段")
    ap.add_argument("--show-tokens", action="store_true", help="文本模式下完整打印超长 IAP Token")
    args = ap.parse_args()

    config = load_application_configuration(args.path, offset=args.offset)

    if args.json:
        print(json.dumps(config, ensure_ascii=False, indent=2))
        return

    for key, value in config.items():
        print(f"{key}: {format_value(key, value, show_tokens=args.show_tokens)}")


if __name__ == "__main__":
    main()
