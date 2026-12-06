using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterDeleteTargetRangeGrid : FilterPropertyRoleAction
{
	public SharedListOfPropertyRole InputRole;

	public SharedUInt Range;

	public SharedListOfGrid InputGrid;

	public SharedListOfGrid OutputGrid;

	private readonly Func<KPMGCBPIFBH, bool> CachePredicate;

	public FilterDeleteTargetRangeGrid()
	{
		CachePredicate = (KPMGCBPIFBH s) => m_BattleOwner.JLDGECCJPBH(s);
	}

	public override TaskStatus OnUpdate()
	{
		List<Unique> foreachCache = GetForeachCache(InputRole, CachePredicate);
		List<uint> foreachCache2 = GetForeachCache(InputGrid);
		uint value = Range.Value;
		foreach (Unique item in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK = GetBattleObject(item)?.BHHDFGNPJGE;
			if (nCNLJOAEJGK == null)
			{
				continue;
			}
			for (ushort num = (ushort)(nCNLJOAEJGK.HMAFMFPMMAA - value); num < nCNLJOAEJGK.HMAFMFPMMAA + value + 1; num++)
			{
				for (ushort num2 = (ushort)(nCNLJOAEJGK.PDJKLHDPGMC - value); num2 < nCNLJOAEJGK.PDJKLHDPGMC + value + 1; num2++)
				{
					foreachCache2.Remove(OEOECJDKKGM.OOMJHFMKNCA(num, num2));
				}
			}
		}
		if (foreachCache2.Count < 0)
		{
			return TaskStatus.Failure;
		}
		OutputGrid.Value.Clear();
		OutputGrid.Value.AddRange(foreachCache2);
		return TaskStatus.Success;
	}
}
