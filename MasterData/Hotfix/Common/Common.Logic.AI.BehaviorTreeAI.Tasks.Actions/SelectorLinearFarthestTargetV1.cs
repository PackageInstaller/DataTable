using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorLinearFarthestTargetV1 : FilterPropertyRoleAction
{
	public SharedListOfPropertyRole Center;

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
		if (!Center.IsNone && Center.Value.Count > 1)
		{
			return TaskStatus.Failure;
		}
		Unique uid = ((Center.IsNone || Center.Value.Count == 0) ? m_BattleOwner.LHDLJFHBFHA : Center.Value.get_Item(0));
		int num = int.MinValue;
		NCNLJOAEJGK end = GetBattleObject(uid).BHHDFGNPJGE;
		List<Unique> foreachCache = GetForeachCache(Input);
		GetAndCache(ref Output, out var t);
		Output.Value.Clear();
		foreach (Unique item in foreachCache)
		{
			KPMGCBPIFBH battleObject = GetBattleObject(item);
			if (battleObject == null)
			{
				continue;
			}
			int num2 = FilterAction.CalculateGridPointLength(battleObject.BHHDFGNPJGE, end);
			if (num2 < num)
			{
				continue;
			}
			Unique unique = battleObject.LHDLJFHBFHA;
			if (SingleResult.Value)
			{
				if (num2 == num && Output.Value.Count > 0)
				{
					unique = (Unique.FNCJFNAMCBH(unique, Output.Value.get_Item(0)) ? unique : Output.Value.get_Item(0));
				}
				Output.Value.Clear();
			}
			else if (num2 != num)
			{
				Output.Value.Clear();
			}
			Output.Value.Add(unique);
			num = num2;
		}
		return ReturnAndGetResult(ref Output, t);
	}

	public SelectorLinearFarthestTargetV1()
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
