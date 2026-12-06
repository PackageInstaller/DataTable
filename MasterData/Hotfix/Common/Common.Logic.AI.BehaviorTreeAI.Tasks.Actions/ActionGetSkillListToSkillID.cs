using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetSkillListToSkillID : BattleAction
{
	public SharedListOfSkill SkillList;

	public SharedSkillID OutputSkillId;

	public override TaskStatus OnUpdate()
	{
		if (SkillList.IsNone)
		{
			return TaskStatus.Failure;
		}
		OutputSkillId.Value = ((SkillList.Value.Count > 0) ? SkillList.Value.get_Item(0) : 0u);
		return TaskStatus.Success;
	}
}
