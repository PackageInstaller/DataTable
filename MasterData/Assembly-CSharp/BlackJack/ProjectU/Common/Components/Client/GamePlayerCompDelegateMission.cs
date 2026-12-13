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

	public void _0024PQd(int _1, DateTime _1)
	{
		m_dcBase._0024dQe(_1, _1);
	}

	public void _0024qQd(ProcessingDelegateMissionInfo _1)
	{
		_0024sQd(_1);
	}

	public void _0024QQd(int _1, bool _1)
	{
		if (_1)
		{
			m_dcBase._0024EQe(_1);
		}
		else
		{
			m_dcBase._0024fQe(_1);
		}
	}

	public IEnumerable<int> _0024rQd(DistrictType _1)
	{
		if (!m_compPrestigeBase._0024RRD(_1))
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in _0024HKD())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.District == _1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024RQd(PendingDelegateMissionInfo _1)
	{
		_0024WqB(_1);
	}

	public void _0024sQd(ProcessingDelegateMissionInfo _1)
	{
		_0024xqB(_1, out var _);
	}

	public void _0024SQd(WaitCooperateDelegateMissionInfo _1)
	{
		_0024XqB(_1);
	}

	public void _0024tQd(int _1)
	{
		if (_0024GKD(_1) != null)
		{
			_0024iKD(_1);
		}
		else if (_0024hKD(_1) != null)
		{
			_0024ZqB(_1);
		}
	}

	public void _0024TQd(int _1)
	{
		_0024UqB(_1);
	}
}
