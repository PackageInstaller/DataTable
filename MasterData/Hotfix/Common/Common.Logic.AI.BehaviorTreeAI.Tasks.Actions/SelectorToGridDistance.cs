using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorToGridDistance : FilterAction
{
	[Tooltip("InputTargetGrid是否作为起点 False: 作为终点 True: 作为起点")]
	public bool TargetGridAsStartPoint;

	public SharedListOfGrid InputTargetGrid;

	public SharedListOfGrid InputGrid;

	public SharedBool SingleResult;

	public SharedListOfGrid OutputGrid;

	public bool bFarthest;

	[Tooltip("False: 寻路距离 True: 曼哈顿距离")]
	public bool bManhattanDist = true;

	[Tooltip("距离相同的情况下，选择更小的GridId，只在SingleResult为ture时生效")]
	public bool bChooseSmallerGird;

	private HCPODNHBODK m_AIPathFind;

	public override void OnStart()
	{
		if (!bManhattanDist && m_AIPathFind == null)
		{
			m_AIPathFind = new HCPODNHBODK
			{
				LPKNPCOLKDJ = new List<NCNLJOAEJGK>(),
				KPNBJLOBBKF = new List<NCNLJOAEJGK>()
			};
		}
	}

	public override TaskStatus OnUpdate()
	{
		if (InputTargetGrid.IsNone || InputTargetGrid.Value.Count > 1)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"SelectorToGridDistance InputTargetGrid is None:{InputTargetGrid.IsNone} InputTargetGrid.Value.Count:{InputTargetGrid.Value?.Count ?? (-1)}");
			return TaskStatus.Failure;
		}
		List<uint> foreachCache = GetForeachCache(InputGrid);
		GetAndCache(ref OutputGrid, out var t);
		OutputGrid.Value.Clear();
		int recordDist = -1;
		uint num = ((InputTargetGrid.Value.Count > 0) ? InputTargetGrid.Value.get_Item(0) : m_BattleOwner.BMIIGAFHLBN);
		foreach (uint item in foreachCache)
		{
			int dist = (TargetGridAsStartPoint ? CalculateDistance(num, item) : CalculateDistance(item, num));
			SetValue(ref recordDist, dist, item);
		}
		return ReturnAndGetResult(ref OutputGrid, t);
	}

	private int CalculateDistance(uint startGridId, uint targetGridID)
	{
		if (startGridId == targetGridID)
		{
			return 0;
		}
		if (bManhattanDist)
		{
			return OEOECJDKKGM.MKPBIDFIDEH(OEOECJDKKGM.PNLPOAPCPPF(startGridId), OEOECJDKKGM.MGPCLHCKCHA(startGridId), OEOECJDKKGM.PNLPOAPCPPF(targetGridID), OEOECJDKKGM.MGPCLHCKCHA(targetGridID));
		}
		m_AIPathFind.GGMBBFPLMHH();
		NCNLJOAEJGK cONEILLICCH = m_GridMap.EFNOKNLJFLE(startGridId);
		NCNLJOAEJGK nCNLJOAEJGK = m_GridMap.EFNOKNLJFLE(targetGridID);
		m_AIDecideStaticCache.PMGBFDEGGDF.FCLCKDEFONL(cONEILLICCH, new AKMOPIFGKBB(nCNLJOAEJGK), m_AIPathFind, m_BattleRole);
		if (!m_AIPathFind.JEKAKGCNFDD)
		{
			return -1;
		}
		return DACJDNDJMAG.PHJCPBEEPGH(m_AIPathFind.LPKNPCOLKDJ, nCNLJOAEJGK);
	}

	private void SetValue(ref int recordDist, int dist, uint gridID)
	{
		if (dist < 0 || (recordDist >= 0 && ((bFarthest && recordDist > dist) || (!bFarthest && recordDist < dist))))
		{
			return;
		}
		uint item = gridID;
		if (SingleResult.Value)
		{
			if (recordDist == dist && OutputGrid.Value.Count > 0)
			{
				item = (bChooseSmallerGird ? Math.Min(gridID, OutputGrid.Value.get_Item(0)) : Math.Max(gridID, OutputGrid.Value.get_Item(0)));
			}
			OutputGrid.Value.Clear();
		}
		else if (recordDist != dist)
		{
			OutputGrid.Value.Clear();
		}
		OutputGrid.Value.Add(item);
		recordDist = dist;
	}
}
