using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OldWorldClassicDataContainerBase : IOldWorldClassicDataContainerBase
{
	private OldWorldClassicDataSectionBase _0024BPb;

	public virtual void _0024UZd(OldWorldClassicDataSectionBase _1)
	{
		_0024BPb = _1;
	}

	public bool _0024Uwe()
	{
		return _0024BPb.m_weeklyCurrencyGet;
	}

	public void _0024vwe(bool _1)
	{
		_0024BPb.m_weeklyCurrencyGet = _1;
		_0024BPb._0024scd();
	}

	public List<GameFunctionType> _0024Vwe()
	{
		return _0024BPb.m_weeklyTreasureBoxGet;
	}

	public void _0024wwe(GameFunctionType _1)
	{
		if (!_0024BPb.m_weeklyTreasureBoxGet.Contains(_1))
		{
			_0024BPb.m_weeklyTreasureBoxGet.Add(_1);
			_0024BPb._0024scd();
		}
	}

	public void _0024Wwe()
	{
		_0024BPb.m_weeklyTreasureBoxGet.Clear();
		_0024BPb._0024scd();
	}

	public List<List<GameFunctionType>> _0024xwe()
	{
		return _0024BPb.m_openFunctionTypeOnWeeklyRefresh;
	}

	public void _0024Xwe(List<GameFunctionType> _1)
	{
		_0024BPb.m_openFunctionTypeOnWeeklyRefresh.Add(_1);
		if (_0024BPb.m_openFunctionTypeOnWeeklyRefresh.Count > 7)
		{
			_0024BPb.m_openFunctionTypeOnWeeklyRefresh.RemoveAt(0);
		}
		_0024BPb._0024scd();
	}

	public void _0024ywe()
	{
		_0024BPb.m_openFunctionTypeOnWeeklyRefresh.Clear();
		_0024BPb._0024scd();
	}

	public void _0024Ywe(DateTime _1)
	{
		_0024BPb.m_lastCurrencyRefreshTime = _1;
		_0024BPb._0024scd();
	}

	public DateTime _0024zwe()
	{
		return _0024BPb.m_lastCurrencyRefreshTime;
	}
}
