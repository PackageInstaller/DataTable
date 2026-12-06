using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionIsInAlarm : BattleCondition
{
	public override TaskStatus OnUpdate()
	{
		if (m_BattleOwner.OPBFJDLPIAP)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}
}
