using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OldWorldClassicDataContainerBase : IOldWorldClassicDataContainerBase
{
	private OldWorldClassicDataSectionBase _0024ysb;

	public virtual void _0024sED(OldWorldClassicDataSectionBase _1)
	{
		_0024ysb = _1;
	}

	public bool _0024ddE()
	{
		return _0024ysb.m_weeklyCurrencyGet;
	}

	public void _0024DdE(bool _1)
	{
		_0024ysb.m_weeklyCurrencyGet = _1;
		_0024ysb._0024uGd();
	}

	public List<GameFunctionType> _0024edE()
	{
		return _0024ysb.m_weeklyTreasureBoxGet;
	}

	public void _0024EdE(GameFunctionType _1)
	{
		if (!_0024ysb.m_weeklyTreasureBoxGet.Contains(_1))
		{
			_0024ysb.m_weeklyTreasureBoxGet.Add(_1);
			_0024ysb._0024uGd();
		}
	}

	public void _0024fdE()
	{
		_0024ysb.m_weeklyTreasureBoxGet.Clear();
		_0024ysb._0024uGd();
	}

	public List<List<GameFunctionType>> _0024FdE()
	{
		return _0024ysb.m_openFunctionTypeOnWeeklyRefresh;
	}

	public void _0024gdE(List<GameFunctionType> _1)
	{
		_0024ysb.m_openFunctionTypeOnWeeklyRefresh.Add(_1);
		if (_0024ysb.m_openFunctionTypeOnWeeklyRefresh.Count > 7)
		{
			_0024ysb.m_openFunctionTypeOnWeeklyRefresh.RemoveAt(0);
		}
		_0024ysb._0024uGd();
	}

	public void _0024GdE()
	{
		_0024ysb.m_openFunctionTypeOnWeeklyRefresh.Clear();
		_0024ysb._0024uGd();
	}

	public void _0024hdE(DateTime _1)
	{
		_0024ysb.m_lastCurrencyRefreshTime = _1;
		_0024ysb._0024uGd();
	}

	public DateTime _0024HdE()
	{
		return _0024ysb.m_lastCurrencyRefreshTime;
	}
}
