using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OldWorldClassicDataContainerBase : IOldWorldClassicDataContainerBase
{
	private OldWorldClassicDataSectionBase _0024USb;

	public virtual void _0024uFD(OldWorldClassicDataSectionBase p1)
	{
		_0024USb = p1;
	}

	public bool _0024TeE()
	{
		return _0024USb.m_weeklyCurrencyGet;
	}

	public void _0024ueE(bool p1)
	{
		_0024USb.m_weeklyCurrencyGet = p1;
		_0024USb._0024wHd();
	}

	public List<GameFunctionType> _0024UeE()
	{
		return _0024USb.m_weeklyTreasureBoxGet;
	}

	public void _0024veE(GameFunctionType p1)
	{
		if (!_0024USb.m_weeklyTreasureBoxGet.Contains(p1))
		{
			_0024USb.m_weeklyTreasureBoxGet.Add(p1);
			_0024USb._0024wHd();
		}
	}

	public void _0024VeE()
	{
		_0024USb.m_weeklyTreasureBoxGet.Clear();
		_0024USb._0024wHd();
	}

	public List<List<GameFunctionType>> _0024weE()
	{
		return _0024USb.m_openFunctionTypeOnWeeklyRefresh;
	}

	public void _0024WeE(List<GameFunctionType> p1)
	{
		_0024USb.m_openFunctionTypeOnWeeklyRefresh.Add(p1);
		if (_0024USb.m_openFunctionTypeOnWeeklyRefresh.Count > 7)
		{
			_0024USb.m_openFunctionTypeOnWeeklyRefresh.RemoveAt(0);
		}
		_0024USb._0024wHd();
	}

	public void _0024xeE()
	{
		_0024USb.m_openFunctionTypeOnWeeklyRefresh.Clear();
		_0024USb._0024wHd();
	}

	public void _0024XeE(DateTime p1)
	{
		_0024USb.m_lastCurrencyRefreshTime = p1;
		_0024USb._0024wHd();
	}

	public DateTime _0024yeE()
	{
		return _0024USb.m_lastCurrencyRefreshTime;
	}
}
