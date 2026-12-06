using System.ComponentModel;

public enum KGAEEHOLANE
{
	[Description("None")]
	None,
	[Description("未通过触发概率")]
	RandomMissed,
	[Description("Condition未通过")]
	ConditionPass,
	[Description("Buff死亡或被禁止")]
	DieOrForbid
}
