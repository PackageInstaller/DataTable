using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CTriditionalStyleDataContainerBase : ICTriditionalStyleDataContainerBase
{
	private CTriditionalStyleDataSectionBase _0024mRb;

	public virtual void _0024aED(CTriditionalStyleDataSectionBase _1)
	{
		_0024mRb = _1;
	}

	public IEnumerable<CTriditionalStyleEntryInfo> _0024DUe()
	{
		foreach (KeyValuePair<int, CTriditionalStyleEntryInfo> entryInfo in _0024mRb.m_entryInfos)
		{
			yield return entryInfo.Value;
		}
	}

	public CTriditionalStyleEntryInfo _0024eUe(int _1)
	{
		if (_0024mRb.m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024EUe(int _1)
	{
		if (_0024mRb.m_entryInfos.Remove(_1))
		{
			_0024mRb._0024uGd();
		}
	}

	public CTriditionalStyleEntryInfo _0024fUe(int _1, DateTime _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eUe(_1);
		if (cTriditionalStyleEntryInfo != null)
		{
			return cTriditionalStyleEntryInfo;
		}
		cTriditionalStyleEntryInfo = new CTriditionalStyleEntryInfo(_1);
		cTriditionalStyleEntryInfo.StartTime = _1;
		_0024mRb.m_entryInfos.set_Item(_1, cTriditionalStyleEntryInfo);
		_0024mRb._0024uGd();
		return cTriditionalStyleEntryInfo;
	}

	public CTriditionalStyleLevelInfo _0024FUe(int _1, int _1, bool _1 = true)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eUe(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return null;
		}
		CTriditionalStyleLevelInfo value = null;
		if (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(_1, out value) && _1)
		{
			value = new CTriditionalStyleLevelInfo(_1);
			cTriditionalStyleEntryInfo.LevelInfos.set_Item(value.LevelId, value);
			_0024mRb._0024uGd();
		}
		return value;
	}

	public void _0024gUe(int _1, int _1)
	{
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024FUe(_1, _1);
		if (cTriditionalStyleLevelInfo != null && !cTriditionalStyleLevelInfo.FirstPass)
		{
			cTriditionalStyleLevelInfo.FirstPass = true;
			_0024mRb._0024uGd();
		}
	}

	public void _0024GUe(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eUe(_1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.InfinitTopDamage < _1)
		{
			cTriditionalStyleEntryInfo.InfinitTopDamage = _1;
			_0024mRb._0024uGd();
		}
	}

	public void _0024hUe(int _1, int _1, Dictionary<int, int> _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eUe(_1);
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024FUe(_1, _1, _1: false);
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
		_0024mRb._0024uGd();
	}

	public bool _0024HUe(int _1, int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eUe(_1);
		if (cTriditionalStyleEntryInfo == null || _1 <= 0 || _1 < 0)
		{
			return false;
		}
		if (cTriditionalStyleEntryInfo.ExtInfTopDamage.TryGetValue(_1, out var value) && _1 <= value)
		{
			return false;
		}
		cTriditionalStyleEntryInfo.ExtInfTopDamage.set_Item(_1, _1);
		_0024mRb._0024uGd();
		return true;
	}

	public void _0024iUe(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024eUe(_1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.ExtRewardRank < 0 && _1 >= 0)
		{
			cTriditionalStyleEntryInfo.ExtRewardRank = _1;
			_0024mRb._0024uGd();
		}
	}
}
