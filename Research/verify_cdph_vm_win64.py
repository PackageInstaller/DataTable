#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""用 Unicorn x64 直接调用 Windows GameAssembly.dll 的 CDPH VM 函数，与 KalpaCdph 的纯 Python VM 交叉验证。

验证对象：
  - GameAssembly.dll 内 sub_18058E770（CDPH 256 操作码 VM，IDA 基址 0x180000000）
  - KalpaCdph.CompiledVMProgram（生产解密流程使用的纯 Python 实现）

用法：
  python3 verify_cdph_vm_win64.py [GameAssembly.dll] [Assembly-CSharp.dll.bytes]
"""
from __future__ import annotations

import argparse
import random
import struct
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import KalpaCdph as K  # noqa: E402

VM_FUNC = 0x18058E770
IMAGE_BASE = 0x180000000


def build_emu(game_dll: Path):
    import pefile
    from unicorn import Uc, UC_ARCH_X86, UC_MODE_64, UC_PROT_ALL

    pe = pefile.PE(str(game_dll), fast_load=True)
    size = pe.OPTIONAL_HEADER.SizeOfImage
    raw = game_dll.read_bytes()
    mu = Uc(UC_ARCH_X86, UC_MODE_64)
    mu.mem_map(IMAGE_BASE, (size + 0xFFF) & ~0xFFF, UC_PROT_ALL)
    mu.mem_write(IMAGE_BASE, raw[:pe.OPTIONAL_HEADER.SizeOfHeaders])
    for sec in pe.sections:
        data = sec.get_data()
        if data:
            mu.mem_write(IMAGE_BASE + sec.VirtualAddress, data)
    mu.mem_map(0x60000000, 0x10000, UC_PROT_ALL)  # prog/key/state
    mu.mem_map(0x70000000, 0x200000, UC_PROT_ALL)  # stack
    return mu


def run_win(mu, prog: bytes, key: bytes, state: bytes) -> bytes:
    from unicorn.x86_const import (
        UC_X86_REG_R8, UC_X86_REG_R9, UC_X86_REG_RCX, UC_X86_REG_RDX, UC_X86_REG_RSP,
    )
    prog_a, key_a, state_a = 0x60000000, 0x60001000, 0x60002000
    sentinel = 0x180000000
    st = bytes(state)
    mu.mem_write(prog_a, prog)
    mu.mem_write(key_a, key)
    mu.mem_write(state_a, st)
    sp = 0x70180000
    mu.mem_write(sp, struct.pack('<Q', sentinel))
    mu.mem_write(sp + 0x28, struct.pack('<I', len(st)))  # 第 5 个参数（Windows x64 ABI）
    mu.reg_write(UC_X86_REG_RSP, sp)
    mu.reg_write(UC_X86_REG_RCX, prog_a)
    mu.reg_write(UC_X86_REG_RDX, len(prog))
    mu.reg_write(UC_X86_REG_R8, key_a)
    mu.reg_write(UC_X86_REG_R9, state_a)
    mu.emu_start(VM_FUNC, sentinel, count=200_000_000)
    return bytes(mu.mem_read(state_a, len(st)))


def run_py(prog: bytes, key: bytes, state: bytes) -> bytes:
    vm = K.CompiledVMProgram(prog, key)
    buf = bytearray(state)
    vm.run_inplace(buf)
    return bytes(buf)


def main() -> int:
    game_dir = Path('/home/rikka/Games/天地劫')
    ap = argparse.ArgumentParser()
    ap.add_argument('game_dll', nargs='?', type=Path, default=game_dir / 'GameAssembly.dll')
    ap.add_argument('bytes', nargs='?', type=Path,
                    default=Path('/home/rikka/DataTable/HotUpdate/Default/StandaloneWindows64/Assembly-CSharp.dll.bytes'))
    args = ap.parse_args()
    mu = build_emu(args.game_dll)

    raw = args.bytes.read_bytes()
    key, wm = raw[16:272], raw[0x460:0x470]
    wm_prog = bytes((~i) & 0xFF for i in range(256))
    out = run_win(mu, wm_prog, key, wm)
    print('水印:', out, 'python:', run_py(wm_prog, key, wm))
    assert out == b'Hello, HybridCLR'

    random.seed(1)
    ok = 0
    n_tests = 8
    for _ in range(n_tests):
        prog = bytes(random.randrange(256) for _ in range(256))
        k = bytes(random.randrange(256) for _ in range(256))
        n = random.choice([1, 2, 7, 15, 16, 17, 32, 100, 256, 1024])
        st = bytes(random.randrange(256) for _ in range(n))
        w, p = run_win(mu, prog, k, st), run_py(prog, k, st)
        same = w == p
        ok += same
        print(f'随机测试 {n=}: {"一致" if same else "不一致"}')
    print(f'结果: {ok}/{n_tests} 一致')
    return 0 if ok == n_tests else 1


if __name__ == '__main__':
    raise SystemExit(main())
