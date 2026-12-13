using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShrineDataContainerBase : IShrineDataContainerBase
{
	private ShrineDataSectionBase _0024PPb;

	public void _0024NaE(ShrineDataSectionBase _1)
	{
		_0024PPb = _1;
	}

	public int _0024oaE()
	{
		return _0024PPb.m_curTributePeriod;
	}

	public void _0024OaE(int _1)
	{
		_0024PPb.m_curTributePeriod = _1;
		_0024PPb._0024scd();
	}

	public void _0024paE()
	{
		_0024PPb.m_curTributePeriod = 0;
		_0024PPb._0024scd();
	}

	public int _0024PaE()
	{
		return _0024PPb.m_lastTributePeriod;
	}

	public void _0024qaE(int _1)
	{
		_0024PPb.m_lastTributePeriod += _1;
		_0024PPb._0024scd();
	}

	public void _0024QaE()
	{
		_0024PPb.m_lastTributePeriod = 0;
		_0024PPb._0024scd();
	}

	public DateTime _0024raE()
	{
		return _0024PPb.m_startTime;
	}

	public void _0024RaE(DateTime _1)
	{
		_0024PPb.m_startTime = _1;
		_0024PPb._0024scd();
	}

	public int _0024saE()
	{
		return _0024PPb.m_dailyTributeTimes;
	}

	public void _0024SaE()
	{
		_0024PPb.m_dailyTributeTimes++;
		_0024PPb._0024scd();
	}

	public void _0024taE(int _1)
	{
		_0024PPb.m_dailyTributeTimes += _1;
		_0024PPb._0024scd();
	}

	public void _0024TaE()
	{
		_0024PPb.m_dailyTributeTimes = 0;
		_0024PPb._0024scd();
	}

	public int _0024uaE()
	{
		return _0024PPb.m_accumulateTributeTimes;
	}

	public void _0024UaE()
	{
		_0024PPb.m_accumulateTributeTimes++;
		_0024PPb._0024scd();
	}

	public void _0024vaE(int _1)
	{
		_0024PPb.m_accumulateTributeTimes += _1;
		_0024PPb._0024scd();
	}

	public int _0024VaE()
	{
		return _0024PPb.m_lastTributeTimes;
	}

	public void _0024waE(int _1)
	{
		_0024PPb.m_lastTributeTimes = _1;
		_0024PPb._0024scd();
	}

	public void _0024WaE(ShrineState _1)
	{
		_0024PPb.m_shrineState = _1;
		_0024PPb._0024scd();
	}

	public ShrineState _0024xaE()
	{
		return _0024PPb.m_shrineState;
	}

	public void _0024XaE(ShrineState _1)
	{
		_0024PPb.m_lastShrineState = _1;
		_0024PPb._0024scd();
	}

	public ShrineState _0024yaE()
	{
		return _0024PPb.m_lastShrineState;
	}

	public void _0024YaE(int _1)
	{
		_0024PPb.m_dailyRewardList.Add(_1);
		_0024PPb._0024scd();
	}

	public HashSet<int> _0024zaE()
	{
		return _0024PPb.m_dailyRewardList;
	}

	public void _0024ZaE()
	{
		_0024PPb.m_dailyRewardList.Clear();
		_0024PPb._0024scd();
	}

	public void _0024aAE(int _1)
	{
		_0024PPb.m_accumulateRewardList.Add(_1);
		_0024PPb._0024scd();
	}

	public HashSet<int> _0024AAE()
	{
		return _0024PPb.m_accumulateRewardList;
	}

	public void _0024bAE(int _1, int _1)
	{
		_0024PPb.m_bonusRewardDic.set_Item(_1, _1);
		_0024PPb._0024scd();
	}

	public int _0024BAE(int _1)
	{
		if (_0024PPb.m_bonusRewardDic.ContainsKey(_1))
		{
			return _0024PPb.m_bonusRewardDic.get_Item(_1);
		}
		return 0;
	}

	public void _0024cAE()
	{
		_0024PPb.m_bonusRewardDic.Clear();
		_0024PPb._0024scd();
	}

	public int _0024CAE()
	{
		return _0024PPb.m_shrineShowId;
	}

	public void _0024dAE(int _1)
	{
		if (_0024PPb.m_shrineShowId != _1)
		{
			_0024PPb.m_shrineShowId = _1;
			_0024PPb._0024scd();
		}
	}
}
