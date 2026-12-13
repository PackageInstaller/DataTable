using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CTriditionalStyleDataContainerBase : ICTriditionalStyleDataContainerBase
{
	private CTriditionalStyleDataSectionBase _0024POb;

	public virtual void _0024CZd(CTriditionalStyleDataSectionBase _1)
	{
		_0024POb = _1;
	}

	public IEnumerable<CTriditionalStyleEntryInfo> _0024Joe()
	{
		foreach (KeyValuePair<int, CTriditionalStyleEntryInfo> entryInfo in _0024POb.m_entryInfos)
		{
			yield return entryInfo.Value;
		}
	}

	public CTriditionalStyleEntryInfo _0024koe(int _1)
	{
		if (_0024POb.m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024Koe(int _1)
	{
		if (_0024POb.m_entryInfos.Remove(_1))
		{
			_0024POb._0024scd();
		}
	}

	public CTriditionalStyleEntryInfo _0024loe(int _1, DateTime _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024koe(_1);
		if (cTriditionalStyleEntryInfo != null)
		{
			return cTriditionalStyleEntryInfo;
		}
		cTriditionalStyleEntryInfo = new CTriditionalStyleEntryInfo(_1);
		cTriditionalStyleEntryInfo.StartTime = _1;
		_0024POb.m_entryInfos.set_Item(_1, cTriditionalStyleEntryInfo);
		_0024POb._0024scd();
		return cTriditionalStyleEntryInfo;
	}

	public CTriditionalStyleLevelInfo _0024Loe(int _1, int _1, bool _1 = true)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024koe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return null;
		}
		CTriditionalStyleLevelInfo value = null;
		if (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(_1, out value) && _1)
		{
			value = new CTriditionalStyleLevelInfo(_1);
			cTriditionalStyleEntryInfo.LevelInfos.set_Item(value.LevelId, value);
			_0024POb._0024scd();
		}
		return value;
	}

	public void _0024moe(int _1, int _1)
	{
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024Loe(_1, _1);
		if (cTriditionalStyleLevelInfo != null && !cTriditionalStyleLevelInfo.FirstPass)
		{
			cTriditionalStyleLevelInfo.FirstPass = true;
			_0024POb._0024scd();
		}
	}

	public void _0024Moe(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024koe(_1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.InfinitTopDamage < _1)
		{
			cTriditionalStyleEntryInfo.InfinitTopDamage = _1;
			_0024POb._0024scd();
		}
	}

	public void _0024noe(int _1, int _1, Dictionary<int, int> _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024koe(_1);
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024Loe(_1, _1, _1: false);
		if (cTriditionalStyleLevelInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (!cTriditionalStyleLevelInfo.HisTopProps.TryGetValue(item.Key, out var value) || item.Value > value)
			{
				cTriditionalStyleLevelInfo.HisTopProps.set_Item(item.Key, item.Value);
			}
			value = 0;
			cTriditionalStyleEntryInfo.TotalProps.TryGetValue(item.Key, out value);
			value += item.Value;
			cTriditionalStyleEntryInfo.TotalProps.set_Item(item.Key, value);
		}
		_0024POb._0024scd();
	}

	public bool _0024Noe(int _1, int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024koe(_1);
		if (cTriditionalStyleEntryInfo == null || _1 <= 0 || _1 < 0)
		{
			return false;
		}
		if (cTriditionalStyleEntryInfo.ExtInfTopDamage.TryGetValue(_1, out var value) && _1 <= value)
		{
			return false;
		}
		cTriditionalStyleEntryInfo.ExtInfTopDamage.set_Item(_1, _1);
		_0024POb._0024scd();
		return true;
	}

	public void _0024ooe(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024koe(_1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.ExtRewardRank < 0 && _1 >= 0)
		{
			cTriditionalStyleEntryInfo.ExtRewardRank = _1;
			_0024POb._0024scd();
		}
	}
}
