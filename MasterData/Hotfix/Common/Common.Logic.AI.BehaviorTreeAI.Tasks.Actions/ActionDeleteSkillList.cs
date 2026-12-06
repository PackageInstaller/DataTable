using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionDeleteSkillList : BattleAction
{
	public SharedListOfSkill SkillList;

	public SharedListOfSkill ExcludeIds;

	public SharedSkillID ExcludeId;

	public override TaskStatus OnUpdate()
	{
		bool flag = IsAllExclude();
		if (!flag && !SkillList.IsNone && SkillList.Value.Count > 0)
		{
			if (!ExcludeIds.IsNone && ExcludeIds.Value.Count > 0)
			{
				foreach (uint item in ExcludeIds.Value)
				{
					RemoveAll(item);
				}
			}
			if (!ExcludeId.IsNone)
			{
				RemoveAll(ExcludeId.Value);
			}
		}
		if (!flag && SkillList.Value.Count != 0)
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}

	private bool IsAllExclude()
	{
		if (!SkillList.IsNone && SkillList.Value.Count > 0)
		{
			bool isNone = ExcludeId.IsNone;
			bool isNone2 = ExcludeIds.IsNone;
			foreach (uint item in SkillList.Value)
			{
				if ((isNone || item != ExcludeId.Value) && (isNone2 || !ExcludeIds.Value.Contains(item)))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private void RemoveAll(uint skillId)
	{
		for (int num = SkillList.Value.Count - 1; num >= 0; num--)
		{
			if (SkillList.Value.get_Item(num) == skillId)
			{
				SkillList.Value.RemoveAt(num);
			}
		}
	}
}
