using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Support")]
[TaskDescription("获取主动支援技能")]
internal class GetSupportSkillId : BattleAction
{
	public SharedSkillID SupportSkillId;

	public override TaskStatus OnUpdate()
	{
		if (m_BattleOwner.NLCEOGLCJCH != FEEBKCEFLHH.eSupport)
		{
			return TaskStatus.Failure;
		}
		if (m_BattleOwner.CIDMEPDFGNC(out KLAMDHJEEBM AAKDAINNPBB))
		{
			uint num = AAKDAINNPBB.IKKIMBMIBJE();
			if (num != 0)
			{
				SupportSkillId.Value = num;
				return TaskStatus.Success;
			}
		}
		return TaskStatus.Failure;
	}
}
