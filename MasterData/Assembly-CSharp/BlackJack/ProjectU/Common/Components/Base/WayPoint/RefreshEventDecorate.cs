using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class RefreshEventDecorate : TimesLimitEventDecorate
{
	public RefreshEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		if (!_0024BoE(0))
		{
			return true;
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return true;
		}
		IWayPointEnv wayPointEnv = _0024foE()._0024aoE();
		DateTime dateTime = wayPointEnv._0024Wre();
		DateTime dateTime2 = m_dc._0024JmE(m_eventId);
		switch (configDataWayPointEventLogicFuncInfo.RefreshType)
		{
		case WayPointEventRefreshType.WayPointEventRefreshType_Daily:
		{
			if (dateTime2 == DateTime.MinValue)
			{
				return true;
			}
			DateTime date = wayPointEnv._0024xre(dateTime).Date;
			DateTime date2 = wayPointEnv._0024xre(dateTime2).Date;
			if ((date - date2).Days >= configDataWayPointEventLogicFuncInfo.RefreshParam1)
			{
				return true;
			}
			p1 = 3123;
			return false;
		}
		case WayPointEventRefreshType.WayPointEventRefreshType_Seconds:
			if (dateTime > dateTime2.AddSeconds(configDataWayPointEventLogicFuncInfo.RefreshParam1))
			{
				return true;
			}
			p1 = 3123;
			return false;
		default:
			return true;
		}
	}

	public override void _0024CoE(int p1)
	{
		int num = _0024kxc() - 1;
		if (num > 0)
		{
			int num2 = m_dc._0024GmE(m_eventId);
			m_dc._0024gmE(m_eventId, (sbyte)(num2 + num));
			int num3 = m_dc._0024HmE(m_eventId);
			m_dc._0024hmE(m_eventId, (sbyte)(num3 + num));
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo != null)
		{
			WayPointEventRefreshType refreshType = configDataWayPointEventLogicFuncInfo.RefreshType;
			if ((uint)(refreshType - 1) <= 1u)
			{
				DateTime p2 = _0024foE()._0024aoE()._0024Wre();
				m_dc._0024jmE(m_eventId, p2);
			}
		}
		base._0024CoE(p1);
	}

	public int _0024kxc()
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo == null || !configDataWayPointEventLogicFuncInfo.IsSuperpositionReward)
		{
			return 1;
		}
		int p = 0;
		if (_0024DoE().Groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo group in _0024DoE().Groups)
			{
				if (group.ActivityId > 0)
				{
					p = group.ActivityId;
					break;
				}
			}
		}
		bool flag = false;
		DateTime dateTime = m_dc._0024JmE(m_eventId);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024foE()._0024aoE()._0024Yre(p);
		if (dateTime == DateTime.MinValue || dateTime == DateTime.MaxValue)
		{
			if (iLBOperationalActivityBase == null)
			{
				return 1;
			}
			dateTime = iLBOperationalActivityBase._0024Gke();
			flag = true;
		}
		IWayPointEnv wayPointEnv = _0024foE()._0024aoE();
		DateTime dateTime2 = wayPointEnv._0024Wre();
		int val = 1;
		switch (configDataWayPointEventLogicFuncInfo.RefreshType)
		{
		case WayPointEventRefreshType.WayPointEventRefreshType_Daily:
		{
			if (configDataWayPointEventLogicFuncInfo.RefreshParam1 <= 0)
			{
				val = 1;
				break;
			}
			DateTime date = wayPointEnv._0024xre(dateTime2).Date;
			DateTime date2 = wayPointEnv._0024xre(dateTime).Date;
			val = (date - date2).Days / configDataWayPointEventLogicFuncInfo.RefreshParam1;
			val = (flag ? (val + 1) : val);
			break;
		}
		case WayPointEventRefreshType.WayPointEventRefreshType_Seconds:
			val = ((configDataWayPointEventLogicFuncInfo.RefreshParam1 <= 0) ? 1 : ((dateTime2 - dateTime).Seconds / configDataWayPointEventLogicFuncInfo.RefreshParam1));
			break;
		}
		val = Math.Max(1, val);
		return Math.Min(val, _0024Nxc());
	}
}
