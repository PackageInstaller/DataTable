using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("筛选绝对阵营/相对阵营 为 N 的所有单位")]
[TaskCategory("BattleOnly/Action")]
internal class FilterStageSide : FilterPropertyRoleAction
{
	public SharedBool RVA;

	public SharedStageSide AbstractFilterStageSide;

	public SharedUInt RelativelyFilterStageSide;

	public SharedListOfPropertyRole Input;

	public SharedListOfPropertyRole Output;

	[Tooltip("不包含自己")]
	public bool DontContainSelf;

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
		StageSide gGNMENPODEC = m_BattleOwner.HPMLIOLJFFH;
		foreach (Unique item in foreachCache)
		{
			StageSide? stageSide = GetBattleObject(item)?.HPMLIOLJFFH;
			if (!stageSide.HasValue)
			{
				continue;
			}
			if (RVA.Value)
			{
				if (stageSide == AbstractFilterStageSide.Value)
				{
					Output.Value.Add(item);
				}
				continue;
			}
			switch (RelativelyFilterStageSide.Value)
			{
			case 1u:
				if (FEIGEFKHBMM.KNHLHBEEDKK(stageSide.Value, gGNMENPODEC))
				{
					Output.Value.Add(item);
				}
				break;
			case 2u:
				if (FEIGEFKHBMM.OOGGGLJHJKG(stageSide.Value, gGNMENPODEC))
				{
					Output.Value.Add(item);
				}
				break;
			}
		}
		if (DontContainSelf)
		{
			for (int i = 0; i < Output.Value.Count; i++)
			{
				if (Output.Value.get_Item(i).Equals(m_BattleOwner.LHDLJFHBFHA))
				{
					Output.Value.RemoveAt(i);
					break;
				}
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}

	public FilterStageSide()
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
