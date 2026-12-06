using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterNoAppointBuffTarget : FilterPropertyRoleAction
{
	public SharedInt BuffID;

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
		List<Unique> foreachCache = GetForeachCache(Input);
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		int baseValue = 0;
		int currentDistance = 0;
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject != null && battleObject.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB) && AAKDAINNPBB.DGMNJDMNPKG(BuffID.Value) == null)
			{
				TryCompareAddToOutput(ref baseValue, 0, CompareMode.Equal, ref currentDistance, DistanceMode.Linear, CompareMode.Less, Output, item, m_BattleOwner.BHHDFGNPJGE.GPNEDNDNELJ, battleObject.BHHDFGNPJGE.GPNEDNDNELJ, SingleResult);
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}

	public FilterNoAppointBuffTarget()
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
