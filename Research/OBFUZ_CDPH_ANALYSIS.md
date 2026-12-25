# 天地劫热更 Assembly-CSharp.dll：CDPH 解密核对与 Obfuz 去混淆分析

> 分析对象：
> - 热更包：`HotUpdate/Default/StandaloneWindows64/Assembly-CSharp.dll.bytes`（47,127,712 B，MD5 `8129FECEDB89AF52B28696266F3AE805`）
> - 重构建 DLL：`MasterData/HotFix/Assembly-CSharp.dll`（47,131,808 B，MD5 `5f62ec5abafb76f512734e62ef08d3f6`）
> - AOT 对照：`GameAssembly.dll` / `global-metadata.dat` / `cs/il2cpp.cs` / `dll/*.dll`

## 0. 结论速览

1. **不是 CDPH/HybridCLR 解密不一致。** 重建流程与 `GameAssembly.dll` 中实际加载器逐项吻合（见第 1 节）；把 AOT 侧独立来源的 `global-metadata.dat` 拿来对照，同样存在 `$c`、`$m`、`$1` 这类名字。
2. **`_a`、`_A`、`_b`、`_B` 与 `_1`、`_0024...` 都是显示层转义，不是解密错。** 原始元数据里名称是 `$a`、`$A`、`$b`、`$B`，所有方法参数名是字面量 `1`；`ilspycmd -p` 会把 `$` 转义成 `_0024`、把 `1` 显示成 `_1`，文件/目录名又把 `_0024` 省略成 `_`。
3. **真正原因是 Obfuz 3.x 的符号混淆**（只混淆名称，不加密代码/字符串）。当前程序集启用了“参数全部改名 + 部分类型/方法/私有字段改名”，未看到字符串/常量/字段/调用/控制流混淆产物。
4. **精确去混淆只能拿到构建时 symbol mapping 文件才能做**；热更包内没有该文件，名称又是顺序编号，原始名不可逆。可自动做的：
   - 全部参数名修复：190,863 个参数从 `1` 改为 `p1..p34`（按 SequenceNumber），彻底解决 `_1` 重名导致的假代码；
   - 从“薄包装类 → 接口”推导出 **123 个方法原始名**（覆盖 248 个 MethodDef，如 `$aAC → CanCastSkill`），已写入 `Research/recovered_names.json`；
   - 其余 4.3 万个改名方法/7,381 个私有字段/12 个类型无法自动还原原始名，但可正常阅读逻辑。

## 1. 与 HybridCLR 实际加载器逐项核对

### 1.1 容器结构

热更 `.bytes` 是 `CDPH` 容器，并非标准 PE：
- `0x00` `CDPH` magic，`+4` version=1；`+8` 起为 `_cdphKey` 指针（首个 dword=1）；`+0x10` 起 256 字节 key 材料；
- `0x110` 起 8 段长度前缀（4 字节对齐）的指令程序，本文件长度：`[256, 128, 128, 128, 16, 128, 16, 16]`；
- `0x460` 16 字节水印密文；`0x470` 起为类 CLI 头：metadata RVA=`0x10ac8c8`、metadata size=`0x1c453d4`、1 个段记录（RVA/file=0x490、size=0x2cf180c）；
- `0x490` 起为镜像数据区（包含静态字段数据、方法体和 metadata）。

### 1.2 IDA 中的实际加载器（GameAssembly.dll，基址 0x180000000）

| 阶段 | 地址 | 行为 |
| --- | --- | --- |
| `Load` | `0x1805B1640` | 设置 imageData，调虚拟 `LoadCDPHHeader` → `LoadStreamHeaders` → `PostLoadStreams` → `ValidateStreams` → `LoadTables` → `PostLoadTables` |
| `LoadCDPHHeader` | `0x1805B16D0` | 解析 8 段指令、key=`image+0x10`、解密并校验水印 `Hello, HybridCLR`、读 metadata RVA/size 与段表 |
| VM `sub_18058E770` | `0x18058E770` | 256 操作码 CDPH 解密 VM；参数 `(prog, prog_len, key, buf, len)` |
| 分块封装 | `0x180590D60` | 以固定 chunk 调用 VM，最后一块用剩余长度 |
| `LoadStreamHeaders` | `0x1805B2B80` | 字段映射：`#~`→obj+160、`#Strings`→obj+64、`#US`→obj+88、`#GUID`→obj+136、`#Blob`→obj+112 |
| `PostLoadStreams` | `0x1805B4440` | instr1→`#Strings`、instr2→`#Blob`、instr3→`#US`、instr5→`#~`，**chunk=0x100** |
| `#US` 单条字符串 | `0x1805A6F20` | 读压缩长度后，用 **instr4、chunk=0x10** 解字符串内容 |
| TypeDef 行 | `0x1805B7530` | 按行用 **instr6、chunk=row_size(24)** 惰性解密并缓存 |
| IL 方法体 | `0x180590E00` | 用 **instr7、chunk=0x10** 惰性解密方法体 code 区并缓存 |
| `PostLoadTables` | `0x1805B4530` | 为 TypeDef 行解密标志数组分配内存（`sub_1805B7530` 使用） |
| global-metadata.dat | `0x1805CCD70` | 另一条独立链路（magic `0x1357FEDA` + `CODEPHIL`），与热更 DLL 无关 |

`instr0`（`#a` 256B）在以上热更 DLL 路径中未被使用；水印解密用的是硬编码的 `~i` (0..255 取反) 程序，不是 instr0。

### 1.3 与 `KalpaCdph.py` 的对应

| 数据 | 加载器 | `KalpaCdph.rebuild_cdph_dll` |
| --- | --- | --- |
| `#~` | instr5, 0x100 | `vms[5].decrypt_chunked(..., 0x100)` |
| `#Strings` | instr1, 0x100 | `vms[1]..., 0x100` |
| `#Blob` | instr2, 0x100 | `vms[2]..., 0x100` |
| `#US` | instr3, 0x100 | `vms[3]..., 0x100` |
| `#US` 条目 | instr4, 0x10 | `_decrypt_us_entries(..., vms[4])` |
| TypeDef 行 | instr6, row_size | 对所有 TypeDef 行 `vm6.run_inplace(row)` |
| IL code | instr7, 0x10 | tiny/fat 后仅对 code 区 `decrypt_chunked(..., 0x10)` |

其它核对：
- **VM 等价性**：用 Unicorn x64 直接调用 `GameAssembly.dll` 的 `sub_18058E770`，与 `KalpaCdph.CompiledVMProgram` 做 8 组随机 `(prog,key,state)` 测试（长度 1~1024）全部一致；用 `~i` 程序解 `0x460` 水印得到 `Hello, HybridCLR`。脚本见 `Research/verify_cdph_vm_win64.py`。
- **表布局**：本 DLL 的 TypeDef 起始计算值 `tpos[2]=0x2670`，`_locate_typedef_start` 没有产生偏移修正；TypeDef 行宽 24，MethodDef 行宽 20，Param 行宽 8。
- **IL body**：280,053 个 MethodDef 有非零 RVA，头部全部是合法 tiny(2)/fat(3) 头，没有异常 `ImplFlags`；14,416 个 `RVA=0` 为 abstract/runtime 方法。异常处理节未加密，try/catch 可正常反编译。
- **RVA 重定位**：MethodDef.Rva 与 FieldRVA.Rva 均已 +0x1000；抽查 FieldRVA 首项 `0x1490` 对应原容器 `0x490`，数据逐字节一致。
- **`#GUID`**：被清零（只影响 MVID，不影响反编译）。
- 注意：`Research/rebuild_all_dlls.py` 是旧版脚本，没有 FieldRVA 的 +0x1000 重定位，表行宽公式也较旧；当前 `MasterData/HotFix/Assembly-CSharp.dll` 是 `KalpaCdph.py` 生成的，已包含 FieldRVA 修复。

**结论：重建的解密结果与 Windows 实际加载器一致，未发现解密错位。**

## 2. Obfuz 混淆分析

### 2.1 为什么可以确定是 Obfuz，而不是解密错

- `global-metadata.dat`（AOT 侧，由 IL2CPP 构建产出，不经过 CDPH 热更解密）原始字符串堆中就有 `$c`、`$m`、`$I` 等；例如在 `0x50cc1e` 附近可见 `...Obfuz.Runtime\0...$I\0$c\01\0$Byc...`。
- `cs/il2cpp.cs` 中 IAIAgent 的方法名显示为 `_FaC`、`_gaC` 等，即 Il2CppInspector 把 `$` 替换成了 `_`；参数 `_1` 即原始参数名 `1`。
- `dll/Assembly-CSharp.dll` / `dll/Obfuz.Runtime.dll` 是 Il2CppInspector 生成的参考程序集（带 `[Token]`、`[Address]`，方法体为空）。**它们会把命名空间里的 `$` 去掉**（`$a`→`a`、`$c`→`c`），但类型/成员名中的 `$` 保留（`$m`、`$I`、`$FaC`）。所以热更 DLL 的 TypeRef `$c.$m` 对照参考 DLL 的 `c.$m` 不是不一致。
- 程序集内存在 `Obfuz.EncryptionVM.GeneratedEncryptionVirtualMachine` 和 `Obfuz.*` 特性定义；但热更 `Assembly-CSharp` 对 `Obfuz.Runtime` 的引用**只有基类 `$c.$m` 一条**。

### 2.2 版本与命名规律

- 参数名全部是字面量 `1`，与 **Obfuz v3.0.0 / v3.1.0** 的 `NameMakerBase.GetNewName(ParamDef)` 行为一致（直接 `return "1"`）；v4.0.0 才改为 `_{Sequence}`。
- 混淆名前缀为 `$`；v3.x `NameScope` 用固定字母表 `[a,A,b,B,...,z,Z]` 按“重命名顺序”生成 `$a`、`$A`、`$b`...（超过 52 个后 `$aA`、...）。**名称只是顺序编号，不含原始名信息**。
- 非 Debug 模式（Debug 模式会生成 `$OriginalName`，这里明显不是）。

### 2.3 实际混淆范围（本 DLL 统计）

| 元数据 | 总数 | 被改名 | 说明 |
| --- | ---: | ---: | --- |
| TypeDef | 30,075 | 12 | 全是顶层非 public 辅助类型，命名空间归并为 `$a`(9)、`$A`(1)、`$b`(1)、`$B`(1) |
| MethodDef | 295,170 | 43,567 | 含 31,219 个 public、12,348 个非 public；分布在 3,788 个类型 |
| Field | 173,599 | 7,381 | 全部是 private 字段 |
| Param | 190,866 | 190,863 | 全部为字面量 `1`；余 3 条为返回值参数（空名） |

- 这 12 个类型可从代码看出语义（但不等于原始名）：CRC32 工具、LCG 随机数、若干 behaviac 任务、Dijkstra 数据、本地化 helper、PeakArena 接口扩展。其余 30k+ 类型名保留。
- 被改名的 public 方法多是接口/虚方法实现（Obfuz 对虚方法组统一改名）以及部分静态/普通方法；公开包装类如 `AIAgent.CanCastSkill` 被保留，所以形成了“可读包装名 → `$` 接口方法”的恢复入口。
- **没有其它 Obfuz pass 的痕迹**：
  - 未见 `EncryptionService` 调用、未见字符串/常量密文，字符串均为明文；
  - 未见 `$Obfuz$ConstFieldHolder$*` / `$Obfuz$ProxyCall*` 等 ConstEncrypt/EvalStack/Expr/ControlFlow/CallObfus 产物；
  - 未见 Obfuz.Runtime 的其它类型引用（如 `ObfuscationInstincts`、`EncryptionService<T>`）；
  - `GeneratedEncryptionVirtualMachine` 只是生成的运行时类本身，本程序集方法没有调用它。
  - 因此本文的“去混淆”只涉及**符号名**；不存在需要额外解密的字符串/常量/方法体。

### 2.4 与 AOT / 旧版本的差异（也是容易误判的坑）

- 当前热更与本地 AOT 的 Obfuz 映射基本一致（如当前 `$FaC` ↔ AOT `il2cpp.cs` 的 `_FaC`），但**版本并非完全一致**：AOT 参考有 30,071 个 TypeDef / 295,135 个 MethodDef，热更有 30,075 / 295,170。真实新增类型 1 个：`BlackJack.ProjectU.Common.ActorBufDodgeBySkillGroup`；其余差异多为编译器生成类型 `<>c__DisplayClass*` 的编号平移。DHE 热更允许新增类型/方法，这是正常现象；但不要拿本地 AOT 当逐项 1:1 对照。
- 旧 git 提交里的反编译树来自旧版本热更：例如旧 `AIAgent.CanCastSkill` 调用 `m_impl.$fZc`，当前是 `m_impl.$aAC`；旧 `IAIAgent` 方法名为 `$Kzc` 等。**Obfuz 映射在版本间会变化**，旧树名字不能套到当前 DLL，恢复映射也必须按版本重新生成。
- 当前 `Assembly-CSharp` 中没有 `[ObfuzIgnore]` 等特性残留（Obfuz 清理过），Obfuz.Runtime 自身保留 `ObfuzIgnoreAttribute` 等定义。

## 3. 去混淆：能做什么、不能做什么

### 3.1 根本限制

- Obfuz 原始名只存在于构建时的 symbol mapping 文件（v3.1 默认路径 `Assets/Obfuz/SymbolObfus/symbol-mapping.xml`，Debug 映射 `symbol-mapping-debug.xml`）。该文件不在客户端热更包内，也不在 AOT 里。
- 没有 mapping 时，4.3 万个方法名、7.4 千个字段名、12 个类型名无法从字节码反推出原名；`$` 名只是顺序编号。
- 参数名无法恢复原语义名（如 `skill`、`grid`），但可以按位置唯一化。

### 3.2 可自动完成的部分

1. **参数名修复（全部 190,863 个）**：按 `Param.SequenceNumber` 改名为 `p1..p34`，同一方法内唯一。解决 `_1` 重名造成的“看起来像把参数传了五次”的假象。
2. **薄包装→接口名称恢复（123 个方法名 / 248 个 MethodDef）**：
   - `AIAgent` → `IAIAgent`、`CastSkillAIAgent` → `ICastSkillAIAgent`、`PredictSkillAIAgent` → `IPredictSkillAIAgent` 三个包装类；
   - 以及 `StaticActor` → `ICommonActorCompInnerPower` 的 2 个方法。
   - 结果在 `Research/recovered_names.json`；如 `$aAC → CanCastSkill`、`$FaC → GetRandomBattleGridFromMaxCostBattleGrids`。
3. 如果未来能拿到**该版本**的 `symbol-mapping.xml`，可用 Obfuz 自带的 `DeobfuscateStackTrace` 或自行读取 XML 对全部符号重命名；也可用映射 XML 替换本次的启发式映射。

### 3.3 已落地工具与验证

| 文件 | 作用 |
| --- | --- |
| `Research/obfuz_name_recovery.py` | 从 ilspycmd 反编译树中，按“薄包装委派 + 签名一致”恢复接口方法名，输出 JSON；当前恢复 123 个，冲突 0 |
| `Research/recovered_names.json` | 当前热更版本的恢复映射（逐条含证据文件、接口名） |
| `Research/obfuz_deobf.py` | 对重建 DLL 做参数名修复，并可选应用恢复映射；把 `#Strings` 堆搬到文件尾追加新字符串，更新流头/CLI metadataSize/PE 节大小 |
| `Research/out/Assembly-CSharp.readable.dll` | 已应用参数修复 + 123 个恢复名的可反编译 DLL（50,827,648 B） |
| `Research/out/Assembly-CSharp.readable/` | 用该 DLL 完成的全量 ilspycmd 工程反编译树（18,825 个 `.cs`，130 MB） |
| `Research/verify_cdph_vm_win64.py` | Unicorn x64 调用 GameAssembly.dll 的 CDPH VM，与 Python VM 交叉验证（水印 + 8/8 随机测试） |

复现命令：
```bash
cd /home/rikka/DataTable

# 1) 对当前版本反编译树推导恢复名（注意：需用未应用名字映射的反编译树；每次换版本重新推导）
python3 Research/obfuz_name_recovery.py MasterData/Assembly-CSharp Research/recovered_names.json

# 2) 只修复参数（不做名字恢复）
python3 Research/obfuz_deobf.py MasterData/HotFix/Assembly-CSharp.dll Research/out/Assembly-CSharp.params.dll

# 3) 参数修复 + 应用恢复名
python3 Research/obfuz_deobf.py MasterData/HotFix/Assembly-CSharp.dll \
    Research/out/Assembly-CSharp.readable.dll --name-map Research/recovered_names.json

# 4) 之后用现有方式反编译；-r dll 用于解析 AOT 引用
ilspycmd -p --nested-directories --disable-updatecheck -r dll \
    -o <输出目录> Research/out/Assembly-CSharp.readable.dll
```

修复前后示例（`ProjectU.BT.AIAgent`）：
```csharp
// 修复前（ilspycmd -p 转义后）
public bool CanCastSkill(ActorSkillBase _1, BattleGrid _1, BattleActorChar _1, List<BattleActorChar> _1, ref List<SkillCastPreview> _1)
{
    return m_impl._0024aAC(_1, _1, _1, _1, ref _1);
}

// 修复后
public bool CanCastSkill(ActorSkillBase p1, BattleGrid p2, BattleActorChar p3, List<BattleActorChar> p4, ref List<SkillCastPreview> p5)
{
    return m_impl.CanCastSkill(p1, p2, p3, p4, ref p5);
}
```
`_a/_a.cs` 的 CRC 方法也能恢复正确语义：
```csharp
// 修复前：_1 = _0024hb[(_1 ^ _1) & 0xFF] ^ (_1 >> 8);  （两个 _1 实际是不同参数，肉眼无法分辨）
// 修复后：p1 = $hb[(p1 ^ p2) & 0xFF] ^ (p1 >> 8);
```
验证结果：对 `Research/out/Assembly-CSharp.readable.dll` 用 ilspycmd 反编译 `AIAgent`、`IAIAgent`、`BattleActorCompAI`、`$a.$a`、`GeneratedEncryptionVirtualMachine`、`ICommonActorCompInnerPower` 均正常；完整 `-p` 反编译产出 `Research/out/Assembly-CSharp.readable/`（18,825 个 `.cs`，与现有反编译树数量一致），无错误/告警输出。

## 4. 其它坑与检查清单

1. **`_0024`/`_1`/`_a` 是 ILSpy 工程模式转义**：控制台模式 `ilspycmd -t <type>` 或 `--il` 会直接显示原始 `$`、`1`（不可编译但能看真实名字）；`-p` 的 `_0024` 是合法 C# 转义，`_a` 只是文件名 sanitizer 去掉 `_0024`。
2. **`#~` 的 TypeDef 行是二次加密的**：`#~` 流先整体用 instr5 解密，TypeDef 行再逐行用 instr6 解密；不要“先解一次 TypeDef 行然后重跑脚本”或重复解。
3. **`#US` 是两段式**：整条 `#US` 流用 instr3 (chunk 0x100)，每个字符串内容再用 instr4 (chunk 0x10)。
4. **IL 方法体只加密 code 区**（tiny 头后 / fat 头 +12 后，长度取 code size），异常处理表不加密；`#GUID` 不加密（重建时清零即可）。
5. **AOT 参考程序集是 Il2CppInspector 生成的假程序集**：命名空间丢 `$`、`il2cpp.cs` 把 `$` 变 `_`；不要把 `c.$m` vs `$c.$m`、`_FaC` vs `$FaC` 当解密不一致。
6. **旧 `Research/rebuild_all_dlls.py` 缺 FieldRVA 重定位**；如自己重跑，用 `KalpaCdph.py` 或确认 FieldRVA 已 +0x1000。
7. **当前热更比本地 AOT 略新**（多 `ActorBufDodgeBySkillGroup` 等）；不要用本地 AOT 方法/类型数逐项对照，也不要把旧 git 树的符号映射当当前映射。
8. **Obfuz 映射每版变化**：`recovered_names.json` 只对当前热更版本有效；换包后先重反编译、再跑 `obfuz_name_recovery.py`，不要直接复用旧映射键名。
9. **不要把可读 DLL 覆盖回 `MasterData/HotFix/Assembly-CSharp.dll`**（流水线的 state 以源 `.bytes` 的 md5/size 判断是否最新）；保持原重建 DLL 不变，可读版本另存。
10. **性能**：对 47 MB / 30k 类型，`dnfile` 全量加载约需 1~2 分钟；`ilspycmd --dump-table` 只需数秒，针对单类型用 `ilspycmd -t` 即可（本次分析即改用 ilspycmd/自写元数据解析）。

## 5. 建议的后续路线

- 若目标只是继续逆向/读逻辑：直接用 `Research/out/Assembly-CSharp.readable.dll` 反编译；参数已唯一，123 个接口方法已具名，其余 `$` 名保持一致的可导航性。
- 若目标是把全部符号还原：向构建侧要当前版本 Obfuz 的 `symbol-mapping.xml`（或在 CI/构建机缓存中找），这是唯一能 100% 还原的途径；拿到后用 Obfuz 的 `DeobfuscateStackTrace` 或根据 XML 重建映射。
- 若没有 mapping：可继续沿“包装类/接口/委托/反射字符串”人工补名；注意 Obfuz 已通过规则/`[ObfuzIgnore]` 保留了所有必须保留的名字，剩下的 `$` 名没有被字符串或反射引用，硬恢复不会有额外信息。
- 流水线接入已经完成，见第 6 节。

## 6. 已完成：masterdata 流水线接入

`KalpaOfUniverse.py masterdata` 现在会自动走 Obfuz 去混淆（经 `KalpaCdph.decrypt_and_decompile_hotupdate_dll(..., obfuz_deobf=True)`）：

1. 新增顶层模块 `KalpaObfuz.py`：
   - `deobfuscate_dll(src, dst, name_map=None)`：参数名修复 + 可选方法名回填（只改 MethodDef.Name / Param.Name 索引）；
   - `recover_names_from_tree(tree)`：从当前版本反编译树恢复“薄包装类 -> 接口”方法名；
   - `find_name_collisions(dll, name_map)`：检查恢复名是否与非方法符号（Type/Field/Property/Event/MemberRef 等）重名；
   - `apply_name_map_to_tree(tree, name_map)`：C# 词法级 token 替换（跳过注释、字符串、字符字面量、插值字符串）；
   - `save_recovered_names(path, result)`。
2. `KalpaCdph.decrypt_and_decompile_hotupdate_dll` 的新流程：
   - 原始重建 DLL 仍写入 `MasterData/HotFix/Assembly-CSharp.dll`（不被覆盖；当前 md5 仍为 `5f62ec5a...`）；
   - 生成仅含参数修复的 `Assembly-CSharp.readable.dll`（再反编译）；
   - 反编译完成后，从刚生成的 `MasterData/Assembly-CSharp` 自动恢复当前版本方法名（当前 123 个，检查重名后过滤）；
   - 把恢复名 token 写回刚反编译出的 C# 树（当前 15 个文件 / 402 处），并重新生成带恢复名的 `Assembly-CSharp.readable.dll`；
   - 写出 `Assembly-CSharp.readable.names.json`（含证据）；状态记录在 `MasterData/.hotfix_dll_state.json`：`obfuz_enabled`、`obfuz_version`、`obfuz_stage`、`obfuz_names`、`obfuz_tree_files`、`obfuz_tree_tokens`、`readable_size` 等。
3. 新鲜度/开关：
   - 源 `.bytes` 的 md5/size 变化或 `--force` 时自动重做；
   - 状态中 `obfuz_version` / `obfuz_stage=names` / 产物存在时，二次运行直接跳过；
   - `masterdata --no-obfuz` 可回退旧行为（直接反编译原始重建 DLL）；
   - `--no-decompile` 仍只做重建，不进入反编译/去混淆流程。
4. 端到端验证（2026-12-25）：
   - 全新临时目录 run1：重建 4.5s + 参数修复 0.2s + ilspycmd 91.5s；恢复 123 个方法名、树中替换 402 处/15 个文件，产出 18,825 个 `.cs`；状态完整；
   - run2：命中状态，直接“已是最新/跳过反编译”；
   - 真实 `MasterData` 已用集成流程刷新：`MasterData/HotFix/Assembly-CSharp.dll`（47,131,808 B，md5 `5f62ec5a...`）、`Assembly-CSharp.readable.dll`（50,827,648 B，md5 `191ef050...`）、`Assembly-CSharp.readable.names.json`、`MasterData/Assembly-CSharp`（18,825 个 `.cs`，`AIAgent.CanCastSkill(p1..p5)` 已调用 `m_impl.CanCastSkill`）。
   - `--no-obfuz` 回退路径已单独验证：直接反编译原始重建 DLL，树中仍是 `_1` 参数，状态为 `obfuz_enabled=false`、`obfuz_stage=disabled`；在 deobf/raw 两种模式之间切换会触发重新反编译，不会误用旧模式下的树（用 fake ilspycmd 验证了状态机）。
   - 说明：树内名称采用“反编译后 token 回填”，不重跑 ilspycmd；因此个别局部变量名可能与“先改 DLL 再反编译”的结果略有差异（当前仅 `BattleActorCompAI.cs` 有此现象，属纯命名差异，不影响语义）。若要求完全一致，可用 `Assembly-CSharp.readable.dll` 再反编译一次。
