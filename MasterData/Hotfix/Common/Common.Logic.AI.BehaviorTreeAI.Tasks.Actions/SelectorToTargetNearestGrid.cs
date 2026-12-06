using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
[TaskDescription("此节点使用的是寻路距离")]
internal class SelectorToTargetNearestGrid : FilterGridAction
{
	public SharedListOfPropertyRole InputRole;

	public SharedListOfGrid InputGrid;

	public SharedBool SingleResult;

	public SharedListOfGrid OutputGrid;

	private readonly List<NCNLJOAEJGK> m_PerfectPathFull = new List<NCNLJOAEJGK>();

	private readonly List<NCNLJOAEJGK> m_UnReducePath = new List<NCNLJOAEJGK>();

	private readonly HCPODNHBODK m_AIPathFind = new HCPODNHBODK();

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		m_AIPathFind.LPKNPCOLKDJ = m_PerfectPathFull;
		m_AIPathFind.KPNBJLOBBKF = m_UnReducePath;
	}

	public override TaskStatus OnUpdate()
	{
		int minLength = int.MaxValue;
		GetAndCache(ref OutputGrid, out var t);
		OutputGrid.Value.Clear();
		if (InputGrid.IsNone)
		{
			List<uint> foreachCache = GetForeachCache(InputGrid);
			foreach (Unique item in InputRole.Value)
			{
				ABHGBNFAPKH aBHGBNFAPKH = null;
				foreach (KeyValuePair<KPMGCBPIFBH, ABHGBNFAPKH> item2 in m_AIDecideStaticCache.NMDFJLOKFBK)
				{
					if (Unique.DPCKPIFHMEG(item2.Key.LHDLJFHBFHA, item))
					{
						aBHGBNFAPKH = item2.Value;
						break;
					}
				}
				if (aBHGBNFAPKH != null && foreachCache.Contains(aBHGBNFAPKH.OJECABPCDMO.GPNEDNDNELJ))
				{
					int currentLength = aBHGBNFAPKH.DMMIEAOIJAI;
					SetValue(ref minLength, currentLength, aBHGBNFAPKH.OJECABPCDMO.GPNEDNDNELJ);
				}
			}
		}
		else
		{
			foreach (Unique item3 in InputRole.Value)
			{
				KPMGCBPIFBH battleObject = GetBattleObject(item3);
				if (battleObject == null)
				{
					continue;
				}
				AKMOPIFGKBB iEELGIJIDAL = new AKMOPIFGKBB(battleObject);
				foreach (uint item4 in InputGrid.Value)
				{
					NCNLJOAEJGK cONEILLICCH = m_GridMap.EFNOKNLJFLE(item4);
					m_AIPathFind.GGMBBFPLMHH();
					m_AIDecideStaticCache.PMGBFDEGGDF.FCLCKDEFONL(cONEILLICCH, iEELGIJIDAL, m_AIPathFind, m_BattleRole);
					if (m_AIPathFind.JEKAKGCNFDD)
					{
						int currentLength2 = DACJDNDJMAG.PHJCPBEEPGH(m_AIPathFind.LPKNPCOLKDJ, battleObject.BHHDFGNPJGE);
						SetValue(ref minLength, currentLength2, item4);
					}
				}
			}
		}
		return ReturnAndGetResult(ref OutputGrid, t);
	}

	private void SetValue(ref int minLength, int currentLength, uint gridID)
	{
		if (minLength < currentLength)
		{
			return;
		}
		uint num = gridID;
		if (SingleResult.Value)
		{
			if (minLength == num && OutputGrid.Value.Count > 0)
			{
				num = Math.Max(gridID, OutputGrid.Value.get_Item(0));
			}
			OutputGrid.Value.Clear();
		}
		else if (minLength != num)
		{
			OutputGrid.Value.Clear();
		}
		OutputGrid.Value.Add(num);
		minLength = currentLength;
	}
}
