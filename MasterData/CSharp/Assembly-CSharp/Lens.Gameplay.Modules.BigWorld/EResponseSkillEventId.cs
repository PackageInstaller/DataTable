using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EResponseSkillEventId
{
	[Description("自动技能")]
	[InspectorName("自动技能")]
	AutoSkill = 0,
	[Description("响应按键行为")]
	[InspectorName("响应按键行为")]
	OnInputKey = 5,
	[Description("坐骑攻击")]
	[InspectorName("坐骑攻击")]
	ResponseMountAttack = 7,
	[Description("释放普攻")]
	[InspectorName("释放普攻")]
	NormalAttack = 10,
	[Description("释放重击")]
	[InspectorName("释放重击")]
	Thump = 20,
	[Description("释放闪击")]
	[InspectorName("释放闪击")]
	Strike = 30,
	[Description("极限反击")]
	[InspectorName("极限反击")]
	CounterAttack = 40,
	[Description("下落攻击")]
	[InspectorName("下落攻击")]
	FallingAttack = 50,
	[Description("闪避")]
	[InspectorName("闪避")]
	Dodge = 60,
	[Description("完美闪避")]
	[InspectorName("完美闪避")]
	PerfectDodge = 70,
	[Description("小技能")]
	[InspectorName("小技能")]
	SmallAttack = 80,
	[Description("大招")]
	[InspectorName("大招")]
	GreatAttack = 90,
	[Description("留场技")]
	[InspectorName("留场技")]
	StayAttck = 100,
	[Description("入场技")]
	[InspectorName("入场技")]
	EntrySkill = 105,
	[Description("充能技")]
	[InspectorName("充能技")]
	ChargeAttack = 150,
	[Description("低血量")]
	[InspectorName("低血量")]
	LowHP = 200,
	[Description("合击")]
	[InspectorName("合击")]
	ResponseBreak = 300
}
