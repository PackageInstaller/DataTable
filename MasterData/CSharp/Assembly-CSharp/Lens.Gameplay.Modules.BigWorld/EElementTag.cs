using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementTag
{
	All = -1,
	None = 0,
	[Description("永久")]
	[InspectorName("永久")]
	Eternal = 11,
	[Description("治疗(附带飘字效果)")]
	[InspectorName("治疗(附带飘字效果)")]
	Heal = 21,
	[Description("伤害")]
	[InspectorName("伤害")]
	Damage = 22,
	[Description("火属性")]
	[InspectorName("火属性")]
	Fire = 31,
	[Description("风属性")]
	[InspectorName("风属性")]
	Wind = 32,
	[Description("地属性")]
	[InspectorName("地属性")]
	Earth = 33,
	[Description("木属性")]
	[InspectorName("木属性")]
	Wood = 34,
	[Description("冰属性")]
	[InspectorName("冰属性")]
	Ice = 35,
	[Description("水属性")]
	[InspectorName("水属性")]
	Aqua = 36,
	[Description("雷属性")]
	[InspectorName("雷属性")]
	Thunder = 37,
	[Description("光属性")]
	[InspectorName("光属性")]
	Lumiere = 38,
	[Description("暗属性")]
	[InspectorName("暗属性")]
	Dark = 39,
	[Description("共鸣")]
	[InspectorName("共鸣")]
	Resonance = 41,
	[Description("残响")]
	[InspectorName("残响")]
	Reverberation = 42,
	[Description("共鸣超限")]
	[InspectorName("共鸣超限")]
	ResonanceOverLimit = 43,
	[Description("残响超限（废弃）")]
	[InspectorName("残响超限（废弃）")]
	ReverberationOverLimit = 44,
	[Description("残响消耗（废弃）")]
	[InspectorName("残响消耗（废弃）")]
	ReverberationConsume = 45,
	[Description("共鸣消耗")]
	[InspectorName("共鸣消耗")]
	ResonanceConsume = 46,
	[Description("破绽")]
	[InspectorName("破绽")]
	Vitals = 51,
	[Description("护盾(附带飘字效果)")]
	[InspectorName("护盾(附带飘字效果)")]
	Shield = 52,
	[Description("Buff")]
	[InspectorName("Buff")]
	Buff = 53,
	[Description("DeBuff")]
	[InspectorName("DeBuff")]
	DeBuff = 54,
	[Description("控制")]
	[InspectorName("控制")]
	Control = 55,
	[Description("霸体(附带飘字效果)")]
	[InspectorName("霸体(附带飘字效果)")]
	SuperArmor = 56,
	[Description("无敌(附带飘字效果)")]
	[InspectorName("无敌(附带飘字效果)")]
	Invincible = 57,
	[Description("冷却缩减(附带飘字效果)")]
	[InspectorName("冷却缩减(附带飘字效果)")]
	ReduceCD = 58,
	[Description("解谜")]
	[InspectorName("解谜")]
	Puzzle = 59,
	[Description("因子")]
	[InspectorName("因子")]
	Gene = 60,
	[Description("流血(附带飘字效果)")]
	[InspectorName("流血(附带飘字效果)")]
	Bleeding = 100,
	[Description("中毒(附带飘字效果)")]
	[InspectorName("中毒(附带飘字效果)")]
	Poisoning = 101,
	[Description("冰冻(附带飘字效果)")]
	[InspectorName("冰冻(附带飘字效果)")]
	Frozen = 102,
	[Description("眩晕(附带飘字效果)")]
	[InspectorName("眩晕(附带飘字效果)")]
	Vertigo = 103,
	[Description("嘲讽(附带飘字效果)")]
	[InspectorName("嘲讽(附带飘字效果)")]
	Mockery = 104,
	[Description("束缚(附带飘字效果)")]
	[InspectorName("束缚(附带飘字效果)")]
	Bound = 105,
	[Description("诅咒")]
	Curse = 106,
	[Description("灼烧")]
	Burn = 107,
	[Description("引爆累计伤害")]
	[InspectorName("引爆累计伤害")]
	TriggerAccumulatedHit = 201,
	[Description("隐身")]
	[InspectorName("隐身")]
	Stealth = 202,
	[Description("狂暴")]
	[InspectorName("狂暴")]
	Rage = 203,
	[Description("无法星结")]
	[InspectorName("无法星结")]
	DisableCatch = 204,
	[Description("[伤害类型]普攻")]
	[InspectorName("[伤害类型]普攻")]
	NormalAttack = 300,
	[Description("[伤害类型]重击")]
	[InspectorName("[伤害类型]重击")]
	Skill1 = 301,
	[Description("[伤害类型]技能")]
	[InspectorName("[伤害类型]技能")]
	Skill2 = 302,
	[Description("[伤害类型]大招")]
	[InspectorName("[伤害类型]大招")]
	UltraSkill = 303,
	[Description("[伤害类型]闪A")]
	[InspectorName("[伤害类型]闪A")]
	EvadeAttack = 304,
	[Description("[伤害类型]弹反反击")]
	[InspectorName("[伤害类型]弹反反击")]
	ReboundCounterattack = 305,
	[Description("[伤害类型]极限反击")]
	[InspectorName("[伤害类型]极限反击")]
	EvadeBoostAttack = 306,
	[Description("[伤害类型]Overdrive")]
	[InspectorName("[伤害类型]Overdrive")]
	Overdrive = 307,
	[Description("[伤害类型]调谐伤害")]
	[InspectorName("[伤害类型]调谐伤害")]
	Disorder = 308,
	[Description("[伤害类型]宠物技能")]
	[InspectorName("[伤害类型]宠物技能")]
	PetSkill = 309,
	[Description("[伤害类型]宠物大招")]
	[InspectorName("[伤害类型]宠物大招")]
	PetUltraSkill = 310,
	[Description("[伤害类型]宠物合击")]
	[InspectorName("[伤害类型]宠物合击")]
	PetJointStrikeSkill = 311,
	[Description("[伤害类型]Dot伤害")]
	[InspectorName("[伤害类型]Dot伤害")]
	DotDamage = 312,
	[Description("[伤害类型]真实伤害")]
	[InspectorName("[伤害类型]真实伤害")]
	RealDamage = 313,
	[Description("[伤害类型]下落攻击")]
	[InspectorName("[伤害类型]下落攻击")]
	AerialAttack = 314,
	[Description("[伤害类型]入场技能")]
	[InspectorName("[伤害类型]入场技能")]
	EnterSkill = 315,
	[Description("[伤害类型]留场技能")]
	[InspectorName("[伤害类型]留场技能")]
	ExitSkill = 316,
	[Description("[伤害类型]雷电球")]
	[InspectorName("[伤害类型]雷电球")]
	ThunderBall = 317,
	[Description("[伤害类型]攻城")]
	[InspectorName("[伤害类型]攻城")]
	Siege = 318,
	[Description("被动技能")]
	[InspectorName("被动技能")]
	PassiveSkill = 500,
	[Description("角色定弦专用")]
	[InspectorName("角色定弦专用")]
	HeroGrade = 501,
	[Description("Boss关键技能")]
	[InspectorName("Boss关键技能")]
	BossKeySkill = 900,
	[Description("玩家所有实体")]
	PlayerAllEntity = 1000,
	[Description("玩家所有英雄(对象类型反选Pet)")]
	PlayerAllHeroes = 1001,
	[Description("玩家所有宠物(对象类型反选Hero)")]
	PlayerAllPets = 1002,
	[Description("战场所有怪物")]
	AllMonsters = 1003,
	[Description("玩家")]
	OnlyPlayer = 1004,
	[Description("飞行挑战冲刺能量")]
	[InspectorName("飞行挑战")]
	FlightTravelRushSp = 2000,
	[Description("肉鸽")]
	[InspectorName("肉鸽")]
	Rogue = 9000,
	[Description("深渊")]
	Abbys = 9001,
	[Description("无法复制")]
	CannotCopy = 9999,
	[Description("系统机制(无法免疫，无法加成)")]
	System = 10000
}
