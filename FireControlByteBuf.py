from __future__ import annotations

import struct


class ByteBuf:
    """Luban.Serialization.ByteBuf 的读取实现（《少女前线：火力控制》配置表使用）。

    整数都是变长编码；ReadSize / ReadString 为长度前缀；ReadFloat 为原始 float32。
    """

    __slots__ = ("data", "pos")

    def __init__(self, data: bytes):
        self.data = data
        self.pos = 0

    @property
    def size(self) -> int:
        """对应 C# 的 _buf.Size（剩余可读字节数）。"""
        return len(self.data) - self.pos

    @property
    def remaining(self) -> int:
        return len(self.data) - self.pos

    def read_byte(self) -> int:
        value = self.data[self.pos]
        self.pos += 1
        return value

    def read_bool(self) -> bool:
        return self.read_byte() != 0

    def read_uint(self) -> int:
        d, i = self.data, self.pos
        b0 = d[i]
        if b0 < 0x80:
            self.pos = i + 1
            return b0
        if b0 < 0xC0:
            value = ((b0 & 0x3F) << 8) | d[i + 1]
            self.pos = i + 2
            return value
        if b0 < 0xE0:
            value = ((b0 & 0x1F) << 16) | (d[i + 1] << 8) | d[i + 2]
            self.pos = i + 3
            return value
        if b0 < 0xF0:
            value = ((b0 & 0x0F) << 24) | (d[i + 1] << 16) | (d[i + 2] << 8) | d[i + 3]
            self.pos = i + 4
            return value
        value = (d[i + 1] << 24) | (d[i + 2] << 16) | (d[i + 3] << 8) | d[i + 4]
        self.pos = i + 5
        return value & 0xFFFFFFFF

    def read_ulong(self) -> int:
        d, i = self.data, self.pos
        b0 = d[i]
        if b0 < 0x80:
            self.pos = i + 1
            return b0
        if b0 < 0xC0:
            value = ((b0 & 0x3F) << 8) | d[i + 1]
            self.pos = i + 2
            return value
        if b0 < 0xE0:
            value = ((b0 & 0x1F) << 16) | (d[i + 1] << 8) | d[i + 2]
            self.pos = i + 3
            return value
        if b0 < 0xF0:
            value = ((b0 & 0x0F) << 24) | (d[i + 1] << 16) | (d[i + 2] << 8) | d[i + 3]
            self.pos = i + 4
            return value
        if b0 < 0xF8:
            low = (d[i + 1] << 24) | (d[i + 2] << 16) | (d[i + 3] << 8) | d[i + 4]
            high = b0 & 0x07
            self.pos = i + 5
            return (high << 32) | (low & 0xFFFFFFFF)
        if b0 < 0xFC:
            low = (d[i + 2] << 24) | (d[i + 3] << 16) | (d[i + 4] << 8) | d[i + 5]
            high = ((b0 & 0x03) << 8) | d[i + 1]
            self.pos = i + 6
            return (high << 32) | (low & 0xFFFFFFFF)
        if b0 < 0xFE:
            low = (d[i + 3] << 24) | (d[i + 4] << 16) | (d[i + 5] << 8) | d[i + 6]
            high = ((b0 & 0x01) << 16) | (d[i + 1] << 8) | d[i + 2]
            self.pos = i + 7
            return (high << 32) | (low & 0xFFFFFFFF)
        if b0 < 0xFF:
            low = (d[i + 4] << 24) | (d[i + 5] << 16) | (d[i + 6] << 8) | d[i + 7]
            high = (d[i + 1] << 16) | (d[i + 2] << 8) | d[i + 3]
            self.pos = i + 8
            return ((high & 0xFFFFFFFF) << 32) | (low & 0xFFFFFFFF)
        low = (d[i + 5] << 24) | (d[i + 6] << 16) | (d[i + 7] << 8) | d[i + 8]
        high = (d[i + 1] << 24) | (d[i + 2] << 16) | (d[i + 3] << 8) | d[i + 4]
        self.pos = i + 9
        return ((high & 0xFFFFFFFF) << 32) | (low & 0xFFFFFFFF)

    def read_int(self) -> int:
        value = self.read_uint()
        return value - 0x100000000 if value >= 0x80000000 else value

    def read_long(self) -> int:
        value = self.read_ulong()
        return value - 0x10000000000000000 if value >= 0x8000000000000000 else value

    def read_short(self) -> int:
        b0 = self.data[self.pos]
        if b0 < 0x80:
            self.pos += 1
            return b0 if b0 < 0x80 else b0 - 0x100
        if b0 < 0xC0:
            value = ((b0 & 0x3F) << 8) | self.data[self.pos + 1]
            self.pos += 2
            return value if value < 0x8000 else value - 0x10000
        if b0 == 0xFF:
            value = (self.data[self.pos + 1] << 8) | self.data[self.pos + 2]
            self.pos += 3
            return value if value < 0x8000 else value - 0x10000
        raise ValueError("非法的 ReadShort 编码")

    def read_size(self) -> int:
        return self.read_uint()

    def read_float(self) -> float:
        value = struct.unpack_from("<f", self.data, self.pos)[0]
        self.pos += 4
        return value

    def read_double(self) -> float:
        value = struct.unpack_from("<d", self.data, self.pos)[0]
        self.pos += 8
        return value

    def read_string(self) -> str:
        length = self.read_size()
        if length <= 0:
            return ""
        raw = self.data[self.pos:self.pos + length]
        self.pos += length
        return raw.decode("utf-8", "replace")

    def read_bytes(self) -> bytes:
        length = self.read_size()
        if length <= 0:
            return b""
        raw = self.data[self.pos:self.pos + length]
        self.pos += length
        return raw
