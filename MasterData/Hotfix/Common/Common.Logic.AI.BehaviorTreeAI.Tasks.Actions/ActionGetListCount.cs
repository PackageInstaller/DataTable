using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetListCount : BattleAction
{
	public SharedListOfSkill SkillList;

	public SharedListOfGrid GridList;

	public SharedListOfPropertyRole TargetList;

	public SharedUInt Count;

	public override TaskStatus OnUpdate()
	{
		if (!Count.IsNone)
		{
			int value = 0;
			if (!SkillList.IsNone)
			{
				value = SkillList.Value.Count;
			}
			else if (!GridList.IsNone)
			{
				value = GridList.Value.Count;
			}
			else if (!TargetList.IsNone)
			{
				value = TargetList.Value.Count;
			}
			Count.Value = (uint)value;
		}
		return TaskStatus.Success;
	}
}
