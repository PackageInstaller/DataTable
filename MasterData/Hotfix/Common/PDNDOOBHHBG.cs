using System;
using System.ComponentModel;

[Flags]
public enum PDNDOOBHHBG : ulong
{
	[Description("类型/普攻")]
	BasicAttack = 0x10uL,
	[Description("类型/大招")]
	Ultimate = 0x40uL,
	[Description("类型/主动技能")]
	ActiveSkill = 0x20uL,
	[Description("类型/主动技能1")]
	ActiveSkill1 = 0x8000uL,
	[Description("类型/主动技能2")]
	ActiveSkill2 = 0x10000uL,
	[Description("类型/被动技能")]
	PassiveSkill = 4uL,
	[Description("伤害")]
	Damage = 1uL,
	[Description("治疗")]
	Healing = 2uL,
	[Description("防护")]
	Protection = 0x200000000uL,
	[Description("主动位移")]
	ActiveMovement = 0x100uL,
	[Description("单体伤害")]
	SingleTargetDamage = 0x4000uL,
	[Description("范围伤害")]
	AoEDamage = 0x800uL,
	[Description("单体治疗")]
	SingleTargetHealing = 0x2000000uL,
	[Description("范围治疗")]
	AoEHealing = 0x4000000uL,
	[Description("伤害和治疗")]
	DamageAndHealing = 0x800000000uL,
	[Description("被动攻击")]
	PassiveAttack = 0x80uL,
	[Description("GM指令")]
	GMCommand = 0x400uL,
	[Description("特殊攻击")]
	SpecialAttack = 0x1000uL,
	[Description("怪物特攻")]
	MonsterSpecial = 0x80000000uL,
	[Description("技能中触发")]
	TriggerInSkill = 0x2000uL,
	[Description("造成别人位移")]
	CauseMovement = 0x100000uL,
	[Description("稳态伤害")]
	SteadyDamage = 0x400000uL,
	[Description("消耗导染")]
	ConsumeEnergy = 0x200uL,
	[Description("回合外")]
	OutOfTurn = 0x20000uL,
	[Description("不消耗导染")]
	NoEnergyConsume = 0x40000uL,
	[Description("真实伤害")]
	TrueDamage = 0x80000uL,
	[Description("元素技能")]
	ElementalSkill = 0x200000uL,
	[Description("减速技能")]
	SlowSkill = 0x1000000uL,
	[Description("支援")]
	Support = 0x8000000uL,
	[Description("反击")]
	CounterAttack = 0x10000000uL,
	[Description("先攻")]
	FirstStrike = 0x100000000uL,
	[Description("临机支援")]
	TacticalSupport = 0x1000000000uL,
	[Description("额外计入预算")]
	ExtraBudget = 0x40000000uL,
	[Description("个人专属tag")]
	PersonalTag = 0x400000000uL,
	[Description("Buff治疗")]
	BuffHealing = 0x2000000000uL,
	[Description("投射式AOE(已无实际监听)")]
	ProjectileAOE = 0x4000000000uL,
	[Description("刀类武器")]
	AttackNearby = 0x20000000uL,
	[Description("生成法术场的技能")]
	CreateSpellField = 0x8000000000uL,
	[Description("行动支援")]
	ActionSupport = 0x10000000000uL,
	[Description("周长本技能")]
	WeekSkillTag = 0x20000000000uL,
	[Description("破稳转伤技能")]
	BrokeWillHurt = 0x40000000000uL,
	[Description("支援小队技能")]
	SupportTeamSkill = 0x80000000000uL,
	[Description("buff触发伤害技能")]
	BuffReleaseHurtSkill = 0x100000000000uL,
	[Description("额外主动技能")]
	ExtraSkill = 0x200000000000uL,
	[Description("人形特殊技能")]
	GunSpecialSkill = 0x400000000000uL
}
