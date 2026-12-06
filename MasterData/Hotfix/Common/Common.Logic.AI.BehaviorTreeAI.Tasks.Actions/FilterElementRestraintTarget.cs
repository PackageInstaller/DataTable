using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterElementRestraintTarget : FilterPropertyRoleAction
{
	public SharedListOfPropertyRole Input;

	public SharedSkillID SkillID;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole Output;

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(Input);
		GetAndCache(ref Output, out var t);
		int currentDistance = int.MaxValue;
		int baseValue = 1;
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (CNCNIMPHOAM.FCNOILMJIOH(m_Context, m_BattleOwner, battleObject, SkillID.Value))
			{
				TryCompareAddToOutput(ref baseValue, baseValue, CompareMode.Equal, ref currentDistance, DistanceMode.Linear, CompareMode.Less, Output, item, m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ, battleObject.BHHDFGNPJGE.GPNEDNDNELJ, SingleResult);
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}

	public FilterElementRestraintTarget()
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
