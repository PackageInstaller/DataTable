using System.ComponentModel;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

public enum BTCompareType
{
	[Description("小于")]
	LessThan,
	[Description("小于等于")]
	LessThanOrEqualTo,
	[Description("等于")]
	EqualTo,
	[Description("不等于")]
	NotEqualTo,
	[Description("大于等于")]
	GreaterThanOrEqualTo,
	[Description("大于")]
	GreaterThan
}
