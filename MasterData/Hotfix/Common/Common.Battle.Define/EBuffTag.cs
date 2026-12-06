using System;
using System.ComponentModel;

namespace Common.Battle.Define;

[Flags]
public enum EBuffTag : ulong
{
	[Description("增益")]
	Buff = 1uL,
	[Description("减益")]
	Debuff = 2uL,
	[Description("可驱散")]
	Dispellable = 8uL,
	[Description("中性")]
	Neutral = 0x10uL,
	[Description("控制/控制")]
	Control = 0x20uL,
	[Description("控制/嘲讽")]
	Taunt = 0x80000uL,
	[Description("控制/恐惧")]
	Fear = 0x100000uL,
	[Description("控制/魅惑")]
	Charm = 0x200000uL,
	[Description("控制/眩晕")]
	Stun = 0x400000uL,
	[Description("控制/狂暴")]
	Rage = 0x10000000uL,
	[Description("控制/睡眠")]
	Sleep = 0x20000000uL,
	[Description("控制/狂乱")]
	Chaos = 0x20000000000000uL,
	[Description("特性/防御")]
	Defense = 0x40uL,
	[Description("特性/攻击")]
	Attack = 4uL,
	[Description("特性/减速")]
	Slow = 0x80uL,
	[Description("特性/伏击")]
	Ambush = 0x100uL,
	[Description("特性/支援")]
	Support = 0x400uL,
	[Description("特性/监视")]
	Surveillance = 0x800uL,
	[Description("特性/掩护")]
	Cover = 0x1000uL,
	[Description("特性/持续伤害")]
	DoT = 0x40000uL,
	[Description("特性/真实伤害")]
	TrueDamage = 0x800000uL,
	[Description("特性/真实稳态伤害")]
	TrueSteadyDamage = 0x1000000uL,
	[Description("特性/护盾")]
	Shield = 0x2000000uL,
	[Description("特性/完整再动")]
	FullAction = 0x200uL,
	[Description("特性/再移动")]
	ReMove = 0x4000000uL,
	[Description("特性/再攻击")]
	ReAttack = 0x8000000uL,
	[Description("特性/再动后触发额外主动")]
	ReactSkill = 0x20000000000uL,
	[Description("特性/不会被位移(不被推拉和传送")]
	Nodisplacement = 0x200000000uL,
	[Description("特性/潜行")]
	Stealth = 0x4000000000uL,
	[Description("特性/禁止移动")]
	Nomove = 0x40000000000uL,
	[Description("ys/燃烧")]
	Burn = 0x2000uL,
	[Description("ys/电导")]
	Conductivity = 0x4000uL,
	[Description("ys/冷凝")]
	Condensation = 0x8000uL,
	[Description("ys/酸蚀")]
	Corrosion = 0x10000uL,
	[Description("ys/浊刻")]
	Decay = 0x20000uL,
	[Description("元素")]
	Element = 0x8000000000uL,
	[Description("通用/淬火")]
	Quenching = 0x100000000uL,
	[Description("通用/冰盾")]
	IceShield = 0x400000000uL,
	[Description("通用/雪崩")]
	Avalanche = 0x10000000000uL,
	[Description("额外计入预算")]
	ExtraBudget = 0x40000000uL,
	[Description("个人专属buff")]
	PersonalBuff = 0x80000000uL,
	[Description("武器专属buff")]
	WeaponBuff = 0x800000000uL,
	[Description("溢火")]
	Overflow = 0x1000000000uL,
	[Description("指令禁止")]
	CommandBlock = 0x2000000000uL,
	[Description("亡语触发")]
	Deathrattle = 0x80000000000uL,
	[Description("减少受到治疗")]
	ReducedHealing = 0x100000000000uL,
	[Description("rouge火芯片")]
	RougeFireChip = 0x200000000000uL,
	[Description("rouge冰芯片")]
	RougeIceChip = 0x400000000000uL,
	[Description("rouge电芯片")]
	RougeElectricChip = 0x800000000000uL,
	[Description("rouge酸芯片")]
	RougeCorrosiveChip = 0x1000000000000uL,
	[Description("rouge水芯片")]
	RougeWaterChip = 0x2000000000000uL,
	[Description("rouge通用芯片")]
	RougeUniversalChip = 0x4000000000000uL,
	[Description("rouge芯片套装")]
	RougeChipSet = 0x8000000000000uL,
	[Description("破稳转伤")]
	SuppBroTransDamage = 0x10000000000000uL
}
