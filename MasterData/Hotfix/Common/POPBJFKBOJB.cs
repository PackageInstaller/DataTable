using System.ComponentModel;

internal enum POPBJFKBOJB
{
	[Description("空")]
	None,
	[Description("player1造成X次伤害时")]
	Player1AttackCount,
	[Description("player1攻击有减益效果的目标(使用伤害tag的技能攻击单位)")]
	Player1AttackDeBuff,
	[Description("player1单位受到治疗时")]
	Player1OnHealing,
	[Description("player1获得指定buff type的buff时")]
	Player1GetBuffForType,
	[Description("player1单位行动结束时")]
	Player1ObjectActionEnd,
	[Description("player1回合 结束或开始")]
	Player1CampState,
	[Description("大汇合 结束或开始")]
	BigCampState,
	[Description("player1 释放指定tag技能后")]
	Player1CastSpecificSkill
}
