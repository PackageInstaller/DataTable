using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CTriditionalStyleDataContainerBase : ICTriditionalStyleDataContainerBase
{
	private CTriditionalStyleDataSectionBase _0024Isb;

	public virtual void _0024cFD(CTriditionalStyleDataSectionBase p1)
	{
		_0024Isb = p1;
	}

	public IEnumerable<CTriditionalStyleEntryInfo> _0024SVe()
	{
		foreach (KeyValuePair<int, CTriditionalStyleEntryInfo> entryInfo in _0024Isb.m_entryInfos)
		{
			yield return entryInfo.Value;
		}
	}

	public CTriditionalStyleEntryInfo _0024tVe(int p1)
	{
		if (_0024Isb.m_entryInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024TVe(int p1)
	{
		if (_0024Isb.m_entryInfos.Remove(p1))
		{
			_0024Isb._0024wHd();
		}
	}

	public CTriditionalStyleEntryInfo _0024uVe(int p1, DateTime p2)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024tVe(p1);
		if (cTriditionalStyleEntryInfo != null)
		{
			return cTriditionalStyleEntryInfo;
		}
		cTriditionalStyleEntryInfo = new CTriditionalStyleEntryInfo(p1);
		cTriditionalStyleEntryInfo.StartTime = p2;
		_0024Isb.m_entryInfos.set_Item(p1, cTriditionalStyleEntryInfo);
		_0024Isb._0024wHd();
		return cTriditionalStyleEntryInfo;
	}

	public CTriditionalStyleLevelInfo _0024UVe(int p1, int p2, bool p3 = true)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024tVe(p1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return null;
		}
		CTriditionalStyleLevelInfo value = null;
		if (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(p2, out value) && p3)
		{
			value = new CTriditionalStyleLevelInfo(p2);
			cTriditionalStyleEntryInfo.LevelInfos.set_Item(value.LevelId, value);
			_0024Isb._0024wHd();
		}
		return value;
	}

	public void _0024vVe(int p1, int p2)
	{
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024UVe(p1, p2);
		if (cTriditionalStyleLevelInfo != null && !cTriditionalStyleLevelInfo.FirstPass)
		{
			cTriditionalStyleLevelInfo.FirstPass = true;
			_0024Isb._0024wHd();
		}
	}

	public void _0024VVe(int p1, int p2)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024tVe(p1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.InfinitTopDamage < p2)
		{
			cTriditionalStyleEntryInfo.InfinitTopDamage = p2;
			_0024Isb._0024wHd();
		}
	}

	public void _0024wVe(int p1, int p2, Dictionary<int, int> p3)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024tVe(p1);
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024UVe(p1, p2, p3: false);
		if (cTriditionalStyleLevelInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in p3)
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
		_0024Isb._0024wHd();
	}

	public bool _0024WVe(int p1, int p2, int p3)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024tVe(p1);
		if (cTriditionalStyleEntryInfo == null || p3 <= 0 || p2 < 0)
		{
			return false;
		}
		if (cTriditionalStyleEntryInfo.ExtInfTopDamage.TryGetValue(p2, out var value) && p3 <= value)
		{
			return false;
		}
		cTriditionalStyleEntryInfo.ExtInfTopDamage.set_Item(p2, p3);
		_0024Isb._0024wHd();
		return true;
	}

	public void _0024xVe(int p1, int p2)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024tVe(p1);
		if (cTriditionalStyleEntryInfo != null && cTriditionalStyleEntryInfo.ExtRewardRank < 0 && p2 >= 0)
		{
			cTriditionalStyleEntryInfo.ExtRewardRank = p2;
			_0024Isb._0024wHd();
		}
	}
}
