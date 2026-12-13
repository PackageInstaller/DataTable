using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuRuProDataContainerBase : IJiuRuProDataContainerBase
{
	private JiuRuProDataSectionBase _0024xpb;

	public virtual void _0024rZd(JiuRuProDataSectionBase _1)
	{
		_0024xpb = _1;
	}

	public void _0024UUe(int _1)
	{
		_0024xpb.m_entryInfos.Remove(_1);
		_0024xpb._0024scd();
	}

	public void _0024vUe(int _1, int _1)
	{
		if (_1 >= 0)
		{
			JiuRuProEntryInfo jiuRuProEntryInfo = _0024VUe(_1);
			if (jiuRuProEntryInfo != null)
			{
				jiuRuProEntryInfo.TopLevel = _1;
				_0024xpb._0024scd();
			}
		}
	}

	public JiuRuProEntryInfo _0024VUe(int _1)
	{
		_0024xpb.m_entryInfos.TryGetValue(_1, out var value);
		return value;
	}

	public JiuRuProEntryInfo _0024wUe(int _1, DateTime _1, DateTime _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VUe(_1);
		if (jiuRuProEntryInfo != null)
		{
			return jiuRuProEntryInfo;
		}
		jiuRuProEntryInfo = new JiuRuProEntryInfo
		{
			EntryId = _1,
			StartTime = _1,
			EndTime = _1
		};
		_0024xpb.m_entryInfos.set_Item(_1, jiuRuProEntryInfo);
		_0024xpb._0024scd();
		return jiuRuProEntryInfo;
	}

	public void _0024WUe(int _1, List<int> _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VUe(_1);
		if (jiuRuProEntryInfo != null)
		{
			jiuRuProEntryInfo.SelectAffixIds.Clear();
			if (_1 != null)
			{
				jiuRuProEntryInfo.SelectAffixIds.AddRange(_1);
			}
			_0024xpb._0024scd();
		}
	}

	public void _0024xUe(int _1, int _1, int _1, int _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VUe(_1);
		if (jiuRuProEntryInfo != null)
		{
			jiuRuProEntryInfo.TotalBattleNum++;
			if (jiuRuProEntryInfo.BattleHeighLevel < _1)
			{
				jiuRuProEntryInfo.BattleHeighLevel = _1;
				jiuRuProEntryInfo.BattleHeighLevelRound = _1;
			}
			else if (jiuRuProEntryInfo.BattleHeighLevel == _1 && jiuRuProEntryInfo.BattleHeighLevelRound > _1)
			{
				jiuRuProEntryInfo.BattleHeighLevelRound = _1;
			}
			if (jiuRuProEntryInfo.TopLevel < _1)
			{
				jiuRuProEntryInfo.TopLevel = _1;
			}
			_0024xpb._0024scd();
		}
	}

	public IEnumerable<JiuRuProEntryInfo> _0024XUe(DateTime _1)
	{
		foreach (KeyValuePair<int, JiuRuProEntryInfo> entryInfo in _0024xpb.m_entryInfos)
		{
			JiuRuProEntryInfo value = entryInfo.Value;
			if (_1 > value.EndTime && !value.GetRankReward)
			{
				yield return value;
			}
		}
	}

	public void _0024yUe(int _1)
	{
		JiuRuProEntryInfo jiuRuProEntryInfo = _0024VUe(_1);
		if (jiuRuProEntryInfo != null && !jiuRuProEntryInfo.GetRankReward)
		{
			jiuRuProEntryInfo.GetRankReward = true;
			_0024xpb._0024scd();
		}
	}
}
