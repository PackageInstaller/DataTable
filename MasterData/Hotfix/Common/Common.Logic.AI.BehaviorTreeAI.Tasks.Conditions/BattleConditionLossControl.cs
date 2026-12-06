using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class BattleConditionLossControl : BattleCondition
{
	public SharedUInt AIControlTag;

	public override TaskStatus OnUpdate()
	{
		if (!AIControlTag.IsNone && m_BattleOwner.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
		{
			foreach (EGIAOLOPOLM item in AAKDAINNPBB.DIKIAIPKKEG)
			{
				if (item != null && item.OOFNHKBPKHK.INGIJDFEDDP == AIControlTag.Value && !item.LADOMFNPHAO)
				{
					return TaskStatus.Success;
				}
			}
		}
		return TaskStatus.Failure;
	}
}
