using System;
using System.ComponentModel;

[Flags]
public enum AHJPBGLDBBE
{
	[Description("一切正常")]
	AllGood = 0,
	[Description("初始格子被阻挡")]
	OriginalGridBeBlocked = 2,
	[Description("出掩体格子被阻挡")]
	BesideGridBeBlocked = 4,
	[Description("无法找到攻击格")]
	CannotFindAttackGrid = 8,
	[Description("判定为同一格")]
	CompareSameGrid = 0x10,
	[Description("目标死亡")]
	TargetDead = 0x20,
	[Description("施法者死亡")]
	CasterDead = 0x40,
	[Description("特定标签判定失败：27and28号tag")]
	SpecificTagIllegal = 0x80,
	[Description("Mould22,Caster未移动施法失败")]
	MouldCheckFailed = 0x100,
	[Description("冲锋传送无法触及")]
	SpecificChargeFailed = 0x200,
	[Description("施法者处于标记死亡状态")]
	CasterMarkDead = 0x400
}
