using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementTriggerEventType
{
	None = 1000,
	[InspectorName("造成伤害前")]
	BeforeDamage = 1,
	[InspectorName("造成伤害后")]
	AfterDamage = 2,
	[InspectorName("受到伤害前")]
	BeforeReceiveDamage = 3,
	[InspectorName("受到伤害后")]
	AfterReceiveDamage = 4,
	[InspectorName("释放技能前")]
	BeforeSkill = 5,
	[InspectorName("释放技能后")]
	AfterSkill = 6,
	[InspectorName("死亡前")]
	BeforeDie = 7,
	[InspectorName("死亡后")]
	AfterDie = 8,
	[InspectorName("获取元素前")]
	BeforeGetElement = 9,
	[InspectorName("获取元素后")]
	AfterGetElement = 10,
	[InspectorName("失去元素前")]
	BeforeLostElement = 11,
	[InspectorName("失去元素后")]
	AfterLostElement = 12,
	[InspectorName("HP或MaxHP发生变化")]
	OnHpChange = 13,
	[InspectorName("SP发生变化")]
	OnSpChange = 14,
	BeforeHeroSwitchStay = 15,
	[InspectorName("受到治疗前")]
	BeforeReceiveHeal = 16,
	[InspectorName("受到治疗后")]
	AfterReceiveHeal = 17,
	BeforeBreakVitals = 22,
	AfterBreakVitals = 23,
	[InspectorName("造成暴击伤害前")]
	BeforeCriticalDamage = 25,
	[InspectorName("受到暴击伤害后")]
	AfterReceiveCriticalDamage = 26,
	[InspectorName("进入break状态")]
	EnterWeakBreakState = 27,
	[InspectorName("退出break状态")]
	ExitWeakBreakState = 271,
	[InspectorName("计算闪避前")]
	BeforeComputeDodge = 28,
	[InspectorName("计算闪避后")]
	AfterComputeDodge = 29,
	[InspectorName("奇波上场")]
	KiBoEnterBattle = 30,
	[InspectorName("受到可反制伤害之前")]
	BeforeCountermeasuresDamage = 31,
	[InspectorName("击杀事件")]
	KillEvent = 32,
	[InspectorName("参与击杀事件")]
	ParticipateKillEvent = 33,
	[InspectorName("切入")]
	SwitchEnter = 34,
	[InspectorName("切出")]
	SwitchExit = 35,
	[InspectorName("卸载技能")]
	UnloadSkill = 36,
	[InspectorName("怪物自身血条切换")]
	MonsterHpIndexChange = 37,
	[InspectorName("攻击造成怪物血条发生切换")]
	AttackHpIndexChange = 38,
	[InspectorName("实际受到伤害后")]
	AfterReceiveDamageActually = 39,
	[InspectorName("添加护盾时")]
	OnGotShield = 40,
	[InspectorName("护盾受击时")]
	OnShieldHurt = 41,
	[InspectorName("失去护盾时")]
	OnLostShield = 42,
	[InspectorName("造成治疗前")]
	BeforeHeal = 43,
	[InspectorName("造成治疗后")]
	AfterHeal = 44,
	[InspectorName("技能帧事件")]
	CastingSkillFrame = 45,
	[InspectorName("坐骑状态变更")]
	ChangeMountMoveType = 46,
	[InspectorName("进入战斗")]
	EnterBattle = 47,
	[InspectorName("离开战斗")]
	LeaveBattle = 48,
	[InspectorName("奇波能量充满时")]
	OnSpFull = 49,
	[InspectorName("奇波登场时")]
	OnKiboEnter = 50,
	[InspectorName("奇波退场时")]
	OnKiboExit = 51,
	[InspectorName("角色弹反成功")]
	HeroReboundSuccess = 52,
	[InspectorName("元素转换")]
	ElementConvert = 53,
	[InspectorName("造成break")]
	DealBreak = 54,
	[InspectorName("造成暴击伤害后")]
	AfterCriticalDamage = 55
}
