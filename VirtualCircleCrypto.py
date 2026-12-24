from __future__ import annotations
import hashlib
import hmac
import os
import struct
import zlib
from dataclasses import dataclass
from pathlib import Path
from typing import Dict, List, Optional, Tuple, Union
DLLPACK_VDP2_MAGIC = b'VDP2'
DLLPACK_HEADER_SIZE = 20
DLLPACK_FORMAT_VERSION = 2
DLLPACK_FLAG_ENCRYPTED = 1
DLLPACK_KEYSTREAM_SIZE = 4096
DLLPACK_KEY_LENGTH = 32

def normalize_header_key(header_key: Union[str, bytes, None]) -> Optional[bytes]:
    if header_key is None:
        return None
    if isinstance(header_key, (bytes, bytearray)):
        raw = bytes(header_key)
        if len(raw) == 32:
            return raw
        text = raw.decode('ascii', 'ignore')
    else:
        text = str(header_key)
    text = text.strip()
    if text.lower().startswith('0x'):
        text = text[2:]
    if not text:
        return None
    try:
        key = bytes.fromhex(text)
    except ValueError as exc:
        raise ValueError('invalid dllPackKey') from exc
    if len(key) != 32:
        raise ValueError('dllPackKey must be 32 bytes')
    return key

def _xor_repeating(data: bytes, keystream: bytes) -> bytes:
    if not data:
        return b''
    kl = len(keystream)
    return bytes((b ^ keystream[i % kl] for i, b in enumerate(data)))

def derive_dllpack_key(raw_key: bytes) -> bytes:
    return hashlib.sha256(raw_key).digest()

def derive_dllpack_keystream(derived_key: bytes) -> bytes:
    out = bytearray()
    ctr = 0
    while len(out) < DLLPACK_KEYSTREAM_SIZE:
        out += hmac.new(derived_key, struct.pack('>I', ctr), hashlib.sha256).digest()
        ctr += 1
    return bytes(out[:DLLPACK_KEYSTREAM_SIZE])

def dllpack_keystream(key_hex: Union[str, bytes, None]) -> bytes:
    raw = normalize_header_key(key_hex)
    if raw is None:
        raise ValueError('dllPackKey required')
    return derive_dllpack_keystream(derive_dllpack_key(raw))

def is_vdp2_encrypted(data: bytes) -> bool:
    return len(data) >= DLLPACK_HEADER_SIZE and data[:4] == DLLPACK_VDP2_MAGIC

def decrypt_dllpack(data: bytes, key_hex: Union[str, bytes, None]=None) -> bytes:
    data = bytes(data)
    if not is_vdp2_encrypted(data):
        return data
    flags = struct.unpack_from('<H', data, 6)[0]
    if not flags & DLLPACK_FLAG_ENCRYPTED:
        return data
    ks = dllpack_keystream(key_hex)
    return data[:DLLPACK_HEADER_SIZE] + _xor_repeating(data[DLLPACK_HEADER_SIZE:], ks)

@dataclass
class Vdp2Entry:
    name: str
    offset: int
    length: int
    crc32: int

class Vdp2Archive:

    def __init__(self, data: bytes, key_hex: Union[str, bytes, None]=None, verify_crc: bool=True) -> None:
        if not is_vdp2_encrypted(data):
            raise ValueError('not VDP2')
        data = bytes(data)
        version, flags, entry_count, data_offset, header_crc = struct.unpack_from('<HHIII', data, 4)
        if version != DLLPACK_FORMAT_VERSION:
            raise ValueError(f'unsupported VDP2 version: {version}')
        if data_offset < DLLPACK_HEADER_SIZE or data_offset > len(data):
            raise ValueError(f'bad VDP2 dataOffset: {data_offset}')
        self.version = version
        self.flags = flags
        self.entry_count = entry_count
        self.data_offset = data_offset
        self.header_crc = header_crc
        self.encrypted = bool(flags & DLLPACK_FLAG_ENCRYPTED)
        self.raw = decrypt_dllpack(data, key_hex) if self.encrypted else data
        self.data = self.raw[self.data_offset:]
        self.entries: Dict[str, Vdp2Entry] = {}
        off = DLLPACK_HEADER_SIZE
        for _ in range(entry_count):
            if off + 2 > self.data_offset:
                raise ValueError('VDP2 entry table overflow')
            name_len, = struct.unpack_from('<H', self.raw, off)
            off += 2
            name_raw = self.raw[off:off + name_len]
            if len(name_raw) != name_len:
                raise ValueError('VDP2 entry name overflow')
            off += name_len
            name = name_raw.rstrip(b'\x00').decode('utf-8', 'replace')
            if off + 12 > self.data_offset:
                raise ValueError('VDP2 entry fields overflow')
            entry_offset, entry_length, crc = struct.unpack_from('<III', self.raw, off)
            off += 12
            if entry_offset + entry_length > len(self.data):
                raise ValueError(f'VDP2 entry data overflow: {name}')
            self.entries[name] = Vdp2Entry(name=name, offset=entry_offset, length=entry_length, crc32=crc)
        self.entries_end = off

    @classmethod
    def parse(cls, data: bytes, key_hex: Union[str, bytes, None]=None, verify_crc: bool=True) -> 'Vdp2Archive':
        return cls(data, key_hex=key_hex, verify_crc=verify_crc)

    def list_files(self) -> List[str]:
        return list(self.entries.keys())

    def locate(self, name: str) -> Optional[Vdp2Entry]:
        norm = str(name).replace('\\', '/').lstrip('/')
        if norm in self.entries:
            return self.entries[norm]
        low = norm.lower()
        for key, ent in self.entries.items():
            if key.lower() == low:
                return ent
        return None

    def read(self, name: str, verify_crc: bool=True) -> bytes:
        ent = self.locate(name)
        if ent is None:
            raise FileNotFoundError(f'entry not found: {name}')
        blob = self.data[ent.offset:ent.offset + ent.length]
        if verify_crc:
            got = zlib.crc32(blob) & 4294967295
            if got != ent.crc32:
                raise ValueError(f'VDP2 CRC32 mismatch ({name}): got={got:#010x}, expect={ent.crc32:#010x}')
        return blob

    def extract_to(self, dest_dir: Union[str, os.PathLike], verify_crc: bool=True) -> List[Path]:
        base = Path(dest_dir)
        written: List[Path] = []
        for name in self.entries:
            rel = name.replace('\\', '/').lstrip('/')
            if not rel or '..' in rel.split('/'):
                raise ValueError(f'invalid VDP2 entry path: {name!r}')
            out = base / rel
            out.parent.mkdir(parents=True, exist_ok=True)
            out.write_bytes(self.read(name, verify_crc=verify_crc))
            written.append(out)
        return written

def parse_vdp2(data: bytes, key_hex: Union[str, bytes, None]=None) -> Vdp2Archive:
    return Vdp2Archive(data, key_hex=key_hex)
