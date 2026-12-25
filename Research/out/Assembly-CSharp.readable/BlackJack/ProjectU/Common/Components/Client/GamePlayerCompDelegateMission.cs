using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDelegateMission : GamePlayerCompDelegateMissionBase, IGamePlayerCompDelegateMission, IGamePlayerCompDelegateMissionBase, IGamePlayerComp, IGamePlayerDelegateMissionBase, IGamePlayerDelegateMission
{
	public GamePlayerCompDelegateMission(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public void _0024Vwd(int p1, DateTime p2)
	{
		m_dcBase._0024mye(p1, p2);
	}

	public void _0024wwd(ProcessingDelegateMissionInfo p1)
	{
		_0024ywd(p1);
	}

	public void _0024Wwd(int p1, bool p2)
	{
		if (p2)
		{
			m_dcBase._0024Nye(p1);
		}
		else
		{
			m_dcBase._0024oye(p1);
		}
	}

	public IEnumerable<int> _0024xwd(DistrictType p1)
	{
		if (!m_compPrestigeBase._0024lyD(p1))
		{
			return null;
		}
		List<int> list = new List<int>();
		foreach (int item in _0024ZQD())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.District == p1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024Xwd(PendingDelegateMissionInfo p1)
	{
		_0024asB(p1);
	}

	public void _0024ywd(ProcessingDelegateMissionInfo p1)
	{
		_0024AsB(p1, out var _);
	}

	public void _0024Ywd(WaitCooperateDelegateMissionInfo p1)
	{
		_0024bsB(p1);
	}

	public void _0024zwd(int p1)
	{
		if (_0024YQD(p1) != null)
		{
			_0024arD(p1);
		}
		else if (_0024zQD(p1) != null)
		{
			_0024dsB(p1);
		}
	}

	public void _0024Zwd(int p1)
	{
		_0024yRB(p1);
	}
}
