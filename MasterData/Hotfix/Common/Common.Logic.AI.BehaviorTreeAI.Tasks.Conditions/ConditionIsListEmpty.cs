using System.Collections;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionIsListEmpty : BattleCondition
{
	public SharedVariable Value;

	public override TaskStatus OnUpdate()
	{
		if (Value.IsNone)
		{
			return TaskStatus.Failure;
		}
		if (Value.GetValue() is ICollection collection)
		{
			if (collection.Count != 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}
}
