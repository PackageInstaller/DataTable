using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementType
{
	[InspectorName("无")]
	None = 0,
	[InspectorName("伤害")]
	DamageElement = 1,
	[InspectorName("属性变更")]
	ChangePropertyElement = 2,
	[InspectorName("效果")]
	EffectElement = 3,
	[InspectorName("控制")]
	ControlElement = 4,
	[InspectorName("触发")]
	TriggerElement = 5,
	[InspectorName("免疫")]
	ImmuneElement = 6,
	[InspectorName("护盾")]
	ShieldElement = 7,
	[InspectorName("Buff")]
	BuffElement = 8,
	[InspectorName("能量")]
	SpElement = 9,
	[InspectorName("冻结帧")]
	FreezeFrameElement = 10,
	[InspectorName("FX特效")]
	FxElement = 11,
	[InspectorName("召唤")]
	SummonElement = 12,
	[InspectorName("特殊持续状态")]
	SpecialElement = 13,
	[InspectorName("层数控制")]
	LayerControlElement = 14,
	[InspectorName("共鸣残响")]
	StackElement = 15,
	[InspectorName("共鸣残响消耗")]
	ConsumePackElement = 16,
	[InspectorName("位移")]
	DisplacementElement = 17,
	[InspectorName("切换子技能")]
	SwitchSkillIndexElement = 18,
	[InspectorName("锁血")]
	LockHpElement = 19,
	[InspectorName("改变索敌目标")]
	ChangeLockTargetElement = 20,
	[InspectorName("改变奇波对战当前Cost值")]
	ChangeKiBoVersusCostElement = 21,
	[InspectorName("改变当前Break")]
	ChangeBreak = 22,
	[InspectorName("条件选择")]
	ConditionalSelectionElement = 23,
	[InspectorName("宠物变身")]
	PetHensin = 24,
	[InspectorName("强制切换主控角色")]
	ForceChangeHeroElement = 25,
	[InspectorName("修改对目标怪物的仇恨值")]
	ChangeMonsterThreat = 26,
	[InspectorName("受伤累计")]
	AccumulatedHit = 27,
	[InspectorName("隐身")]
	Stealth = 28,
	[InspectorName("复活")]
	Revive = 29,
	[InspectorName("区域检测")]
	Area = 30,
	[InspectorName("轨道组选择")]
	TrackGroupSelectElement = 31,
	[InspectorName("Dot伤害")]
	DotDamageElement = 32,
	[InspectorName("派对状态")]
	PartyState = 33,
	[InspectorName("收回奇波")]
	ArenaControlElement = 34,
	[InspectorName("检测调谐变动")]
	AccumulatedConsume = 35,
	[InspectorName("护盾血条显示")]
	ShieldBarElement = 36,
	[InspectorName("局部卡帧")]
	LocalStaggerElement = 37,
	[InspectorName("累计血量变化")]
	AccumulatedBloodChange = 38,
	[InspectorName("清除血量衰减累计数值")]
	ClearBloodDecayCount = 39,
	[InspectorName("广播事件")]
	BoardCastElement = 40,
	[InspectorName("天气控制")]
	WeatherControlElement = 41,
	[InspectorName("引导移动")]
	GuideMoveElement = 42,
	[InspectorName("LinkElement")]
	LinkElement = 43,
	[InspectorName("变色")]
	ChangeMaterialParams = 44,
	[InspectorName("技能CD暂停")]
	PauseSkillCD = 50
}
