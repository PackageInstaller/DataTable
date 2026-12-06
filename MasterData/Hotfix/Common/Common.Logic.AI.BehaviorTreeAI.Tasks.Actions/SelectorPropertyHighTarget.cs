using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorPropertyHighTarget : FilterPropertyRoleAction
{
	public SharedRoleProperty SearchProperty1;

	public SharedRoleProperty SearchProperty2;

	public SharedListOfPropertyRole Input;

	public SharedBool SingleResult;

	public SharedListOfPropertyRole Output;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		int baseValue = int.MinValue;
		int currentDistance = int.MaxValue;
		List<Unique> foreachCache = GetForeachCache(Input);
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject != null)
			{
				int rolePropertyValue = GetRolePropertyValue(battleObject, SearchProperty1.Value, SearchProperty2.Value);
				TryCompareAddToOutput(ref baseValue, rolePropertyValue, CompareMode.Great, ref currentDistance, DistanceMode.Path, CompareMode.Less, Output, item, m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ, battleObject.BHHDFGNPJGE.GPNEDNDNELJ, SingleResult);
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}

	public SelectorPropertyHighTarget()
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
