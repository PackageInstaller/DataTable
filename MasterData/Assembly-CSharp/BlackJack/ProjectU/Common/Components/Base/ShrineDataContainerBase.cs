using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShrineDataContainerBase : IShrineDataContainerBase
{
	private ShrineDataSectionBase _0024mSb;

	public void _0024wGE(ShrineDataSectionBase _1)
	{
		_0024mSb = _1;
	}

	public int _0024WGE()
	{
		return _0024mSb.m_curTributePeriod;
	}

	public void _0024xGE(int _1)
	{
		_0024mSb.m_curTributePeriod = _1;
		_0024mSb._0024uGd();
	}

	public void _0024XGE()
	{
		_0024mSb.m_curTributePeriod = 0;
		_0024mSb._0024uGd();
	}

	public int _0024yGE()
	{
		return _0024mSb.m_lastTributePeriod;
	}

	public void _0024YGE(int _1)
	{
		_0024mSb.m_lastTributePeriod += _1;
		_0024mSb._0024uGd();
	}

	public void _0024zGE()
	{
		_0024mSb.m_lastTributePeriod = 0;
		_0024mSb._0024uGd();
	}

	public DateTime _0024ZGE()
	{
		return _0024mSb.m_startTime;
	}

	public void _0024ahE(DateTime _1)
	{
		_0024mSb.m_startTime = _1;
		_0024mSb._0024uGd();
	}

	public int _0024AhE()
	{
		return _0024mSb.m_dailyTributeTimes;
	}

	public void _0024bhE()
	{
		_0024mSb.m_dailyTributeTimes++;
		_0024mSb._0024uGd();
	}

	public void _0024BhE(int _1)
	{
		_0024mSb.m_dailyTributeTimes += _1;
		_0024mSb._0024uGd();
	}

	public void _0024chE()
	{
		_0024mSb.m_dailyTributeTimes = 0;
		_0024mSb._0024uGd();
	}

	public int _0024ChE()
	{
		return _0024mSb.m_accumulateTributeTimes;
	}

	public void _0024dhE()
	{
		_0024mSb.m_accumulateTributeTimes++;
		_0024mSb._0024uGd();
	}

	public void _0024DhE(int _1)
	{
		_0024mSb.m_accumulateTributeTimes += _1;
		_0024mSb._0024uGd();
	}

	public int _0024ehE()
	{
		return _0024mSb.m_lastTributeTimes;
	}

	public void _0024EhE(int _1)
	{
		_0024mSb.m_lastTributeTimes = _1;
		_0024mSb._0024uGd();
	}

	public void _0024fhE(ShrineState _1)
	{
		_0024mSb.m_shrineState = _1;
		_0024mSb._0024uGd();
	}

	public ShrineState _0024FhE()
	{
		return _0024mSb.m_shrineState;
	}

	public void _0024ghE(ShrineState _1)
	{
		_0024mSb.m_lastShrineState = _1;
		_0024mSb._0024uGd();
	}

	public ShrineState _0024GhE()
	{
		return _0024mSb.m_lastShrineState;
	}

	public void _0024hhE(int _1)
	{
		_0024mSb.m_dailyRewardList.Add(_1);
		_0024mSb._0024uGd();
	}

	public HashSet<int> _0024HhE()
	{
		return _0024mSb.m_dailyRewardList;
	}

	public void _0024ihE()
	{
		_0024mSb.m_dailyRewardList.Clear();
		_0024mSb._0024uGd();
	}

	public void _0024IhE(int _1)
	{
		_0024mSb.m_accumulateRewardList.Add(_1);
		_0024mSb._0024uGd();
	}

	public HashSet<int> _0024jhE()
	{
		return _0024mSb.m_accumulateRewardList;
	}

	public void _0024JhE(int _1, int _1)
	{
		_0024mSb.m_bonusRewardDic.set_Item(_1, _1);
		_0024mSb._0024uGd();
	}

	public int _0024khE(int _1)
	{
		if (_0024mSb.m_bonusRewardDic.ContainsKey(_1))
		{
			return _0024mSb.m_bonusRewardDic.get_Item(_1);
		}
		return 0;
	}

	public void _0024KhE()
	{
		_0024mSb.m_bonusRewardDic.Clear();
		_0024mSb._0024uGd();
	}

	public int _0024lhE()
	{
		return _0024mSb.m_shrineShowId;
	}

	public void _0024LhE(int _1)
	{
		if (_0024mSb.m_shrineShowId != _1)
		{
			_0024mSb.m_shrineShowId = _1;
			_0024mSb._0024uGd();
		}
	}
}
