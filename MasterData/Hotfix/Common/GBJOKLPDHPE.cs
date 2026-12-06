using System;
using System.ComponentModel;

[Flags]
public enum GBJOKLPDHPE : long
{
	[Description("全部正常")]
	AllGood = 0L,
	[Description("【在CD中】")]
	InCoolDown = 1L,
	[Description("【攻击格子找不到】")]
	AttackGridNotBeFounded = 4L,
	[Description("【被禁用】")]
	BeForbbiden = 8L,
	[Description("【浓度不足】")]
	PotentialNotEnough = 0x10L,
	[Description("【主动技能无法释放】")]
	ManualAbilityNotEnable = 0x20L,
	[Description("【普攻无法释放】")]
	NormalAbilityNotEnable = 0x40L,
	[Description("【被动无法释放】")]
	PassiveAbilityNotEnable = 0x80L,
	[Description("【技能点不足】")]
	AbilityPointNotEnought = 0x100L,
	[Description("【CastCondition检测不过】")]
	CastConditionNotPermit = 0x200L,
	[Description("【选十字方向技能计算的方向无法释放】")]
	ChooseCrossAbilityAngleNotPermit = 0x400L,
	[Description("【目标类型不匹配】")]
	TargetTypeNotMatch = 0x800L,
	[Description("【Maker处于警戒状态】")]
	MakerIsInAlarm = 0x1000L,
	[Description("【Target处于不可见状态】")]
	TargetIsInvisible = 0x2000L,
	[Description("【目标角色非法】")]
	TargetInvalid = 0x4000L,
	[Description("【释放次数不足】")]
	CastCountNotEnough = 0x8000L,
	[Description("【筛选参照单位持有Buff 失败】")]
	SelectAdditionBuffFailed = 0x10000L,
	[Description("【支援技能的能量不足】")]
	SupportSkillEnergyNotEnough = 0x20000L,
	[Description("【支援技能未找到可释放的目标战场】")]
	SupportUnFoundTargetField = 0x40000L,
	[Description("【特殊能量不足】")]
	SpecialEnergyNotEnough = 0x80000L,
	[Description("【魂技未激活】")]
	SoulSkillNotActivated = 0x100000L
}
