using System;
using System.ComponentModel;

[Flags]
public enum GDIDJEPPIEM
{
	[Description("未分类")]
	Unknown = 0,
	[Description("被动，自身，不可扩充")]
	PassiveSelf = 1,
	[Description("主动，大招")]
	Manual = 2,
	[Description("主动，普攻")]
	Fire = PassiveSelf | Manual,
	[Description("主动，主动1,策划约束")]
	ActiveOne = 4,
	[Description("主动，主动2，策划约束")]
	ActiveTwo = PassiveSelf | ActiveOne,
	[Description("主动，主动3，策划约束")]
	ActiveThree = Manual | ActiveOne,
	[Description("主动，主动4，策划约束")]
	ActiveFour = Fire | ActiveOne,
	[Description("主动，主动5，策划约束")]
	ActiveFive = 8,
	[Description("主动，主动6，策划约束")]
	ActiveSix = PassiveSelf | ActiveFive,
	[Description("主动，主动7，策划约束")]
	ActiveSeven = Manual | ActiveFive,
	[Description("被动,仅用于机制不想被禁用,策划来约束")]
	PassiveSelfOnly = ActiveFour | ActiveFive,
	[Description("被动，天赋，可扩充")]
	PassiveGift = 0x14,
	[Description("被动，武器")]
	PassiveWeapon = 0x1E,
	[Description("被动，配件")]
	PassiveAccessories = 0x28,
	[Description("蓄力，取消，中断")]
	Charge = 0x32,
	[Description("支援技能")]
	Suppport = PassiveGift | PassiveAccessories,
	[Description("人形主动特殊技能")]
	SpecialActiveSkill = 0x46,
	[Description("人形被动特殊技能")]
	SpecialPassiveSkill = 0x47
}
