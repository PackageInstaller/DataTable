using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterHasCoverGrid : FilterPropertyRoleAction
{
	public SharedListOfGrid InputGrid;

	public SharedListOfPropertyRole InputRole;

	public SharedListOfGrid Output;

	private readonly Func<KPMGCBPIFBH, bool> CachePredicate;

	public FilterHasCoverGrid()
	{
		CachePredicate = (KPMGCBPIFBH s) => m_BattleOwner.JLDGECCJPBH(s);
	}

	public override TaskStatus OnUpdate()
	{
		List<uint> foreachCache = GetForeachCache(InputGrid);
		GetAndCache(ref Output, out var t);
		List<Unique> foreachCache2 = GetForeachCache(InputRole, CachePredicate);
		Output.Value.Clear();
		foreach (uint item in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item);
			if (nCNLJOAEJGK == null)
			{
				continue;
			}
			foreach (Unique item2 in foreachCache2)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item2);
				if (battleObject != null && BattleBtUtils.GetShieldAndDefend(m_GridMap, m_CoverQuery, nCNLJOAEJGK, battleObject.BHHDFGNPJGE))
				{
					Output.Value.Add(item);
					break;
				}
			}
		}
		return ReturnAndGetResult(ref Output, t);
	}
}
