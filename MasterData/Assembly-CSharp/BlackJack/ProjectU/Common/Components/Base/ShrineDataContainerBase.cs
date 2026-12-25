using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShrineDataContainerBase : IShrineDataContainerBase
{
	private ShrineDataSectionBase _0024Itb;

	public void _0024MiE(ShrineDataSectionBase p1)
	{
		_0024Itb = p1;
	}

	public int _0024niE()
	{
		return _0024Itb.m_curTributePeriod;
	}

	public void _0024NiE(int p1)
	{
		_0024Itb.m_curTributePeriod = p1;
		_0024Itb._0024wHd();
	}

	public void _0024oiE()
	{
		_0024Itb.m_curTributePeriod = 0;
		_0024Itb._0024wHd();
	}

	public int _0024OiE()
	{
		return _0024Itb.m_lastTributePeriod;
	}

	public void _0024piE(int p1)
	{
		_0024Itb.m_lastTributePeriod += p1;
		_0024Itb._0024wHd();
	}

	public void _0024PiE()
	{
		_0024Itb.m_lastTributePeriod = 0;
		_0024Itb._0024wHd();
	}

	public DateTime _0024qiE()
	{
		return _0024Itb.m_startTime;
	}

	public void _0024QiE(DateTime p1)
	{
		_0024Itb.m_startTime = p1;
		_0024Itb._0024wHd();
	}

	public int _0024riE()
	{
		return _0024Itb.m_dailyTributeTimes;
	}

	public void _0024RiE()
	{
		_0024Itb.m_dailyTributeTimes++;
		_0024Itb._0024wHd();
	}

	public void _0024siE(int p1)
	{
		_0024Itb.m_dailyTributeTimes += p1;
		_0024Itb._0024wHd();
	}

	public void _0024SiE()
	{
		_0024Itb.m_dailyTributeTimes = 0;
		_0024Itb._0024wHd();
	}

	public int _0024tiE()
	{
		return _0024Itb.m_accumulateTributeTimes;
	}

	public void _0024TiE()
	{
		_0024Itb.m_accumulateTributeTimes++;
		_0024Itb._0024wHd();
	}

	public void _0024uiE(int p1)
	{
		_0024Itb.m_accumulateTributeTimes += p1;
		_0024Itb._0024wHd();
	}

	public int _0024UiE()
	{
		return _0024Itb.m_lastTributeTimes;
	}

	public void _0024viE(int p1)
	{
		_0024Itb.m_lastTributeTimes = p1;
		_0024Itb._0024wHd();
	}

	public void _0024ViE(ShrineState p1)
	{
		_0024Itb.m_shrineState = p1;
		_0024Itb._0024wHd();
	}

	public ShrineState _0024wiE()
	{
		return _0024Itb.m_shrineState;
	}

	public void _0024WiE(ShrineState p1)
	{
		_0024Itb.m_lastShrineState = p1;
		_0024Itb._0024wHd();
	}

	public ShrineState _0024xiE()
	{
		return _0024Itb.m_lastShrineState;
	}

	public void _0024XiE(int p1)
	{
		_0024Itb.m_dailyRewardList.Add(p1);
		_0024Itb._0024wHd();
	}

	public HashSet<int> _0024yiE()
	{
		return _0024Itb.m_dailyRewardList;
	}

	public void _0024YiE()
	{
		_0024Itb.m_dailyRewardList.Clear();
		_0024Itb._0024wHd();
	}

	public void _0024ziE(int p1)
	{
		_0024Itb.m_accumulateRewardList.Add(p1);
		_0024Itb._0024wHd();
	}

	public HashSet<int> _0024ZiE()
	{
		return _0024Itb.m_accumulateRewardList;
	}

	public void _0024aIE(int p1, int p2)
	{
		_0024Itb.m_bonusRewardDic.set_Item(p1, p2);
		_0024Itb._0024wHd();
	}

	public int _0024AIE(int p1)
	{
		if (_0024Itb.m_bonusRewardDic.ContainsKey(p1))
		{
			return _0024Itb.m_bonusRewardDic.get_Item(p1);
		}
		return 0;
	}

	public void _0024bIE()
	{
		_0024Itb.m_bonusRewardDic.Clear();
		_0024Itb._0024wHd();
	}

	public int _0024BIE()
	{
		return _0024Itb.m_shrineShowId;
	}

	public void _0024cIE(int p1)
	{
		if (_0024Itb.m_shrineShowId != p1)
		{
			_0024Itb.m_shrineShowId = p1;
			_0024Itb._0024wHd();
		}
	}
}
