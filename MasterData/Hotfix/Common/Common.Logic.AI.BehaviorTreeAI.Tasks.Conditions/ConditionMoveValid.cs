using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionMoveValid : BattleCondition
{
	public override TaskStatus OnUpdate()
	{
		if (m_AIDecideStaticCache.OPNELKGHPMJ.Count <= 1)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}
}
