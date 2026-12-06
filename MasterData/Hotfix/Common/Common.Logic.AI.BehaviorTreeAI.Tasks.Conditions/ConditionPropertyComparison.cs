using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionPropertyComparison : BattleCondition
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

	public SharedListOfPropertyRole InputRole;

	[Tooltip("The operation to perform")]
	public Operation operation;

	public SharedRoleProperty SearchProperty1;

	public SharedRoleProperty SearchProperty2;

	[Tooltip("The second integer")]
	public SharedInt integer2;

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
	}

	public override TaskStatus OnUpdate()
	{
		int num = 0;
		if (!InputRole.IsNone && InputRole.Value.Count == 1)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(InputRole.Value.get_Item(0));
			num = GetRolePropertyValue(battleObject, SearchProperty1.Value, SearchProperty2.Value);
		}
		else
		{
			num = GetRolePropertyValue(m_BattleOwner, SearchProperty1.Value, SearchProperty2.Value);
		}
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
