using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorFarthestGrid : FilterAction
{
	public SharedListOfGrid InputGrids;

	public SharedListOfPropertyRole InputTargets;

	public SharedBool SingleResult = true;

	public bool SmallestGridId;

	public bool NearestDistance;

	public SharedListOfGrid OutputGrids;

	public override TaskStatus OnUpdate()
	{
		List<uint> foreachCache = GetForeachCache(InputGrids);
		List<Unique> foreachCache2 = GetForeachCache(InputTargets);
		GetAndCache(ref OutputGrids, out var t);
		int recordDist = -1;
		foreach (uint item in foreachCache)
		{
			NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(item);
			if (nCNLJOAEJGK == null || !m_GridMap.BJLHJLFKMMM(nCNLJOAEJGK))
			{
				continue;
			}
			int num = 0;
			foreach (Unique item2 in foreachCache2)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item2);
				if (battleObject != null)
				{
					num += OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, battleObject.BHHDFGNPJGE.HMAFMFPMMAA, battleObject.BHHDFGNPJGE.PDJKLHDPGMC);
				}
			}
			SetValue(ref recordDist, num, item);
		}
		return ReturnAndGetResult(ref OutputGrids, t);
	}

	private void SetValue(ref int recordDist, int dist, uint gridID)
	{
		if (dist < 0 || (recordDist >= 0 && ((!NearestDistance && recordDist > dist) || (NearestDistance && recordDist < dist))))
		{
			return;
		}
		uint item = gridID;
		if (SingleResult.Value)
		{
			if (recordDist == dist && OutputGrids.Value.Count > 0)
			{
				item = (SmallestGridId ? Math.Min(gridID, OutputGrids.Value.get_Item(0)) : Math.Max(gridID, OutputGrids.Value.get_Item(0)));
			}
			OutputGrids.Value.Clear();
		}
		else if (recordDist != dist)
		{
			OutputGrids.Value.Clear();
		}
		OutputGrids.Value.Add(item);
		recordDist = dist;
	}
}
