using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class RefreshEventDecorate : TimesLimitEventDecorate
{
	public RefreshEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024SfE(out int _1, int _1 = 0)
	{
		if (!base._0024SfE(out _1, _1))
		{
			return false;
		}
		if (!_0024TfE(0))
		{
			return true;
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return true;
		}
		IWayPointEnv wayPointEnv = _0024xfE()._0024sfE();
		DateTime dateTime = wayPointEnv._0024NJe();
		DateTime dateTime2 = m_dc._0024BDE(m_eventId);
		switch (configDataWayPointEventLogicFuncInfo.RefreshType)
		{
		case WayPointEventRefreshType.WayPointEventRefreshType_Daily:
		{
			if (dateTime2 == DateTime.MinValue)
			{
				return true;
			}
			DateTime date = wayPointEnv._0024oJe(dateTime).Date;
			DateTime date2 = wayPointEnv._0024oJe(dateTime2).Date;
			if ((date - date2).Days >= configDataWayPointEventLogicFuncInfo.RefreshParam1)
			{
				return true;
			}
			_1 = 3123;
			return false;
		}
		case WayPointEventRefreshType.WayPointEventRefreshType_Seconds:
			if (dateTime > dateTime2.AddSeconds(configDataWayPointEventLogicFuncInfo.RefreshParam1))
			{
				return true;
			}
			_1 = 3123;
			return false;
		default:
			return true;
		}
	}

	public override void _0024UfE(int _1)
	{
		int num = _0024tRc() - 1;
		if (num > 0)
		{
			int num2 = m_dc._0024YdE(m_eventId);
			m_dc._0024ydE(m_eventId, (sbyte)(num2 + num));
			int num3 = m_dc._0024ZdE(m_eventId);
			m_dc._0024zdE(m_eventId, (sbyte)(num3 + num));
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo != null)
		{
			WayPointEventRefreshType refreshType = configDataWayPointEventLogicFuncInfo.RefreshType;
			if ((uint)(refreshType - 1) <= 1u)
			{
				DateTime dateTime = _0024xfE()._0024sfE()._0024NJe();
				m_dc._0024bDE(m_eventId, dateTime);
			}
		}
		base._0024UfE(_1);
	}

	public int _0024tRc()
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo == null || !configDataWayPointEventLogicFuncInfo.IsSuperpositionReward)
		{
			return 1;
		}
		int num = 0;
		if (_0024VfE().Groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo group in _0024VfE().Groups)
			{
				if (group.ActivityId > 0)
				{
					num = group.ActivityId;
					break;
				}
			}
		}
		bool flag = false;
		DateTime dateTime = m_dc._0024BDE(m_eventId);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xfE()._0024sfE()._0024PJe(num);
		if (dateTime == DateTime.MinValue || dateTime == DateTime.MaxValue)
		{
			if (iLBOperationalActivityBase == null)
			{
				return 1;
			}
			dateTime = iLBOperationalActivityBase._0024FCe();
			flag = true;
		}
		IWayPointEnv wayPointEnv = _0024xfE()._0024sfE();
		DateTime dateTime2 = wayPointEnv._0024NJe();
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
			DateTime date = wayPointEnv._0024oJe(dateTime2).Date;
			DateTime date2 = wayPointEnv._0024oJe(dateTime).Date;
			val = (date - date2).Days / configDataWayPointEventLogicFuncInfo.RefreshParam1;
			val = (flag ? (val + 1) : val);
			break;
		}
		case WayPointEventRefreshType.WayPointEventRefreshType_Seconds:
			val = ((configDataWayPointEventLogicFuncInfo.RefreshParam1 <= 0) ? 1 : ((dateTime2 - dateTime).Seconds / configDataWayPointEventLogicFuncInfo.RefreshParam1));
			break;
		}
		val = Math.Max(1, val);
		return Math.Min(val, _0024WRc());
	}
}
