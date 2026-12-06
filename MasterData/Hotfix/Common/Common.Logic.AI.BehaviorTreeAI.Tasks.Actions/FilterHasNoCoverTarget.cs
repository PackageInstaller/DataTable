using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterHasNoCoverTarget : FilterPropertyRoleAction
{
	public SharedListOfPropertyRole Input;

	public SharedListOfPropertyRole Output;

	public override TaskStatus OnUpdate()
	{
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		foreach (Unique item in GetForeachCache(Input))
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject != null)
			{
				NCNLJOAEJGK target = battleObject.BHHDFGNPJGE;
				if (!BattleBtUtils.GetShieldAndDefend(m_GridMap, m_CoverQuery, target, m_BattleOwner.BHHDFGNPJGE))
				{
					Output.Value.Add(battleObject.LHDLJFHBFHA);
				}
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}

	public FilterHasNoCoverTarget()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
