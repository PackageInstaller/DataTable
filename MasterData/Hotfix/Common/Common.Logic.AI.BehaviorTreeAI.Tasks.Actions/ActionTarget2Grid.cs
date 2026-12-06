using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionTarget2Grid : FilterAction
{
	public SharedListOfPropertyRole Target;

	public SharedListOfGrid OutputGrid;

	public override TaskStatus OnUpdate()
	{
		if (OutputGrid.IsNone)
		{
			return TaskStatus.Failure;
		}
		OutputGrid.Value.Clear();
		if (Target.IsNone)
		{
			OutputGrid.Value.Add(m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ);
		}
		else
		{
			foreach (Unique item in Target.Value)
			{
				NCNLJOAEJGK nCNLJOAEJGK = GetBattleObject(item)?.BHHDFGNPJGE;
				if (nCNLJOAEJGK != null)
				{
					if (OutputGrid.Value.Contains(nCNLJOAEJGK.GPNEDNDNELJ))
					{
						NKPCJIMOOLG.HCACLDKOOCC($"ActionTarget2Grid error occured, repeat grid:{{{nCNLJOAEJGK} id:{nCNLJOAEJGK.GPNEDNDNELJ}}}");
					}
					OutputGrid.Value.Add(nCNLJOAEJGK.GPNEDNDNELJ);
				}
			}
		}
		return TaskStatus.Success;
	}
}
