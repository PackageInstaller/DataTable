using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionOutputProgramVariable : FilterAction
{
	public SharedListOfGrid movableGrids;

	public SharedListOfPropertyRole AliveRoles;

	public SharedListOfSkill Skills;

	public override TaskStatus OnUpdate()
	{
		if (!movableGrids.IsNone)
		{
			movableGrids.Value.Clear();
			foreach (NCNLJOAEJGK item in m_AIDecideStaticCache.OPNELKGHPMJ)
			{
				movableGrids.Value.Add(item.GPNEDNDNELJ);
			}
		}
		if (!AliveRoles.IsNone)
		{
			AliveRoles.Value.Clear();
			foreach (KPMGCBPIFBH item2 in m_AIDecideStaticCache.GONMLBFEMIM)
			{
				AliveRoles.Value.Add(item2.LHDLJFHBFHA);
			}
		}
		if (!Skills.IsNone)
		{
			BattleBtUtils.GetRoleAllSkillList(m_BattleOwner, Skills.Value);
		}
		return TaskStatus.Success;
	}
}
