using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionRoundComparison : BattleCondition
{
	public enum Operation
	{
		LessThan,
		LessThanOrEqualTo,
		EqualTo,
		NotEqualTo,
		GreaterThanOrEqualTo,
		GreaterThan
	}

	[Tooltip("The operation to perform")]
	public Operation operation;

	[Tooltip("The second integer")]
	public SharedInt integer2;

	public override TaskStatus OnUpdate()
	{
		int num = mBattleField.MFHPALHOEEK.EJJHKBHIGPH;
		switch (operation)
		{
		case Operation.LessThan:
			if (num >= integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.LessThanOrEqualTo:
			if (num > integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.EqualTo:
			if (num != integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.NotEqualTo:
			if (num == integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.GreaterThanOrEqualTo:
			if (num < integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		case Operation.GreaterThan:
			if (num <= integer2.Value)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		default:
			return TaskStatus.Failure;
		}
	}

	public override void OnReset()
	{
		operation = Operation.LessThan;
		integer2.Value = 0;
	}
}
