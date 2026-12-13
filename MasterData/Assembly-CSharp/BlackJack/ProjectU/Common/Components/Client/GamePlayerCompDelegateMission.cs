using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDelegateMission : GamePlayerCompDelegateMissionBase, IGamePlayerCompDelegateMission, IGamePlayerCompDelegateMissionBase, IGamePlayerComp, IGamePlayerDelegateMissionBase, IGamePlayerDelegateMission
{
	public GamePlayerCompDelegateMission(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public void _0024Tvd(int _1, DateTime _1)
	{
		m_dcBase._0024xWe(_1, _1);
	}

	public void _0024uvd(ProcessingDelegateMissionInfo _1)
	{
		_0024wvd(_1);
	}

	public void _0024Uvd(int _1, bool _1)
	{
		if (_1)
		{
			m_dcBase._0024YWe(_1);
		}
		else
		{
			m_dcBase._0024zWe(_1);
		}
	}

	public IEnumerable<int> _0024vvd(DistrictType _1)
	{
		if (!m_compPrestigeBase._0024jxD(_1))
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in _0024XPD())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.District == _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024Vvd(PendingDelegateMissionInfo _1)
	{
		_0024RrB(_1);
	}

	public void _0024wvd(ProcessingDelegateMissionInfo _1)
	{
		_0024srB(_1, out var _);
	}

	public void _0024Wvd(WaitCooperateDelegateMissionInfo _1)
	{
		_0024SrB(_1);
	}

	public void _0024xvd(int _1)
	{
		if (_0024WPD(_1) != null)
		{
			_0024yPD(_1);
		}
		else if (_0024xPD(_1) != null)
		{
			_0024UrB(_1);
		}
	}

	public void _0024Xvd(int _1)
	{
		_0024PrB(_1);
	}
}
