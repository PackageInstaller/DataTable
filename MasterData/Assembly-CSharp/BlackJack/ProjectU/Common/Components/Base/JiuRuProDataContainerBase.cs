using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuRuProDataContainerBase : IJiuRuProDataContainerBase
{
	private JiuRuProDataSectionBase _0024qSb;

	public virtual void _0024QFD(JiuRuProDataSectionBase p1)
	{
		_0024qSb = p1;
	}

	public void _0024DCE(int p1)
	{
		_0024qSb.m_entryInfos.Remove(p1);
		_0024qSb._0024wHd();
	}

	public void _0024eCE(int p1, int p2)
	{
		if (p2 >= 0)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = _0024ECE(p1);
			if (jiuRuProEntryInfo != null)
			{
				jiuRuProEntryInfo.TopLevel = p2;
				_0024qSb._0024wHd();
			}
		}
	}

	public JiuRuProEntryInfo _0024ECE(int p1)
	{
		_0024qSb.m_entryInfos.TryGetValue(p1, out var value);
		return value;
	}

	public JiuRuProEntryInfo _0024fCE(int p1, DateTime p2, DateTime p3)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ECE(p1);
		if (jiuRuProEntryInfo != null)
		{
			return jiuRuProEntryInfo;
		}
		jiuRuProEntryInfo = new JiuRuProEntryInfo
		{
			EntryId = p1,
			StartTime = p2,
			EndTime = p3
		};
		_0024qSb.m_entryInfos.set_Item(p1, jiuRuProEntryInfo);
		_0024qSb._0024wHd();
		return jiuRuProEntryInfo;
	}

	public void _0024FCE(int p1, List<int> p2)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ECE(p1);
		if (jiuRuProEntryInfo != null)
		{
			jiuRuProEntryInfo.SelectAffixIds.Clear();
			if (p2 != null)
			{
				jiuRuProEntryInfo.SelectAffixIds.AddRange(p2);
			}
			_0024qSb._0024wHd();
		}
	}

	public void _0024gCE(int p1, int p2, int p3, int p4)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ECE(p1);
		if (jiuRuProEntryInfo != null)
		{
			jiuRuProEntryInfo.TotalBattleNum++;
			if (jiuRuProEntryInfo.BattleHeighLevel < p2)
			{
				jiuRuProEntryInfo.BattleHeighLevel = p2;
				jiuRuProEntryInfo.BattleHeighLevelRound = p3;
			}
			else if (jiuRuProEntryInfo.BattleHeighLevel == p2 && jiuRuProEntryInfo.BattleHeighLevelRound > p3)
			{
				jiuRuProEntryInfo.BattleHeighLevelRound = p3;
			}
			if (jiuRuProEntryInfo.TopLevel < p4)
			{
				jiuRuProEntryInfo.TopLevel = p4;
			}
			_0024qSb._0024wHd();
		}
	}

	public IEnumerable<JiuRuProEntryInfo> _0024GCE(DateTime p1)
	{
		foreach (KeyValuePair<int, JiuRuProEntryInfo> entryInfo in _0024qSb.m_entryInfos)
		{
			JiuRuProEntryInfo value = entryInfo.Value;
			if (p1 > value.EndTime && !value.GetRankReward)
			{
				yield return value;
			}
		}
	}

	public void _0024hCE(int p1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024ECE(p1);
		if (jiuRuProEntryInfo != null && !jiuRuProEntryInfo.GetRankReward)
		{
			jiuRuProEntryInfo.GetRankReward = true;
			_0024qSb._0024wHd();
		}
	}
}
