using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionSkillValid : BattleCondition
{
	public SharedSkillID m_SkillID;

	public override TaskStatus OnUpdate()
	{
		CGDNCFOLPIG cGDNCFOLPIG = null;
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		foreach (CGDNCFOLPIG item in AAKDAINNPBB.EPBFGENJKFI)
		{
			if (item.IMMLAELBCLA == m_SkillID.Value)
			{
				cGDNCFOLPIG = item;
				break;
			}
		}
		if (cGDNCFOLPIG == null)
		{
			return TaskStatus.Failure;
		}
		if (!cGDNCFOLPIG.ECEIJDOKKNF())
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}
}
