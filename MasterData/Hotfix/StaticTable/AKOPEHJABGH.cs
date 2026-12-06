using System.ComponentModel;

public enum AKOPEHJABGH
{
	None,
	[Description("释放者回合开始")]
	TurnStart,
	[Description("释放者回合结束")]
	TurnEnd,
	[Description("大回合开始")]
	BigCampBegin,
	[Description("大回合结束")]
	BigCampEnd
}
