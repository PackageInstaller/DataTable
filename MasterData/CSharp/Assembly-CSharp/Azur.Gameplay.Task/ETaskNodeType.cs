using System;

namespace Azur.Gameplay.Task;

public enum ETaskNodeType
{
	StartNode = 10,
	[Obsolete("[不合适的类型] 行为节点后续将会删除，此处仅仅只做数据保留用")]
	ActionNode = 20,
	[Obsolete("[不合适的类型] 持续行为节点后续将会删除，此处仅仅只做数据保留用")]
	RemainActionNode = 21,
	ConditionNode = 30,
	BeforConditionNode = 31,
	FailedConditionNode = 32,
	ForceConditionNode = 33,
	BranchConditionNode = 34,
	EndNode = 50,
	[Obsolete("[不合适的类型] 跳转节点后续将会删除，此处仅仅只做数据保留用")]
	JumpNode = 60,
	SaveNode = 70
}
