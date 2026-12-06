using System;
using System.ComponentModel;

[Flags]
public enum PGGFGHILPNM
{
	kNone = 0,
	[Description("回合外增伤")]
	kOutOfTurn = 1,
	[Description("导染技能增伤")]
	kPotentialSkill = 2,
	[Description("AOE伤害增伤")]
	kAOE = 4,
	[Description("单体伤害增伤")]
	kSingleTargetSkill = 8,
	[Description("非导染技能增伤")]
	kNotPotentialSkill = 0x10,
	[Description("真实伤害")]
	kReal = 0x20
}
