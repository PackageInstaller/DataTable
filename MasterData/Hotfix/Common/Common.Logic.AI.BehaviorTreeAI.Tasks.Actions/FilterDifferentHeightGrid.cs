using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class FilterDifferentHeightGrid : FilterAction
{
	public SharedListOfGrid InputGrid;

	public SharedBool IsSelectAll;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		List<uint> list;
		if (IsSelectAll.Value)
		{
			list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			m_GridMap.DOMFAOFFAHA(list);
		}
		else
		{
			list = GetForeachCache(InputGrid);
		}
		GetAndCache(ref OutputGrids, out var t);
		foreach (uint item in list)
		{
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item);
			if (m_BattleOwner.BHHDFGNPJGE.BEKHOLNEJPB != nCNLJOAEJGK.BEKHOLNEJPB && !OutputGrids.Value.Contains(item))
			{
				OutputGrids.Value.Add(item);
			}
		}
		if (IsSelectAll.Value)
		{
			JNIOMFNJBID.EJCOJJOOHFG(list);
		}
		return ReturnAndGetResult(ref OutputGrids, t);
	}
}
