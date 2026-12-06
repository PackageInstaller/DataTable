using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetSkillList : BattleAction
{
	public SharedListOfSkill SkillList;

	public override TaskStatus OnUpdate()
	{
		if (!SkillList.IsNone && m_BattleOwner != null)
		{
			SkillList.Value.Clear();
			BattleBtUtils.GetRoleAllSkillList(m_BattleOwner, SkillList.Value);
			if (SkillList.Value.Count <= 0)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}
}
