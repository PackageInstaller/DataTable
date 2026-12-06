using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionHasBuffType : BattleCondition
{
	public ulong BuffType;

	public override TaskStatus OnUpdate()
	{
		if (m_BattleOwner.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
		{
			foreach (EGIAOLOPOLM item in AAKDAINNPBB.DIKIAIPKKEG)
			{
				if (!item.LADOMFNPHAO && (item.OOFNHKBPKHK.NFFKJPBFJEF & BuffType) != 0L)
				{
					return TaskStatus.Success;
				}
			}
		}
		return TaskStatus.Failure;
	}
}
