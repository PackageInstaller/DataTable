using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class TimesLimitEventDecorate : EventDecorateBase
{
	public static bool _0024rwc(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return false;
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.TimesLimit != 0)
		{
			return true;
		}
		if (configDataWayPointEventInfo.Groups == null)
		{
			return false;
		}
		return configDataWayPointEventInfo.Groups.FindIndex((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo) => configDataWayPointEventGroupInfo.TotalTimesLimit != 0 || configDataWayPointEventGroupInfo.DailyTimesLimit != 0) > -1;
	}

	public TimesLimitEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024jME(out int _1, int _1 = 0)
	{
		if (!base._0024jME(out _1, _1))
		{
			return false;
		}
		List<ConfigDataWayPointEventGroupInfo> groups = m_event._0024mME().Groups;
		if (groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo item in groups)
			{
				int num = m_dc._0024SKE(item.ID);
				if (item.TotalTimesLimit > 0 && item.TotalTimesLimit <= num)
				{
					_1 = 3121;
					return false;
				}
				int num2 = m_dc._0024tKE(item.ID);
				if (item.DailyTimesLimit > 0 && item.DailyTimesLimit <= num2)
				{
					_1 = 3122;
					return false;
				}
			}
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.TimesLimit > 0 && configDataWayPointEventLogicFuncInfo.TimesLimit <= m_dc._0024pKE(m_eventId))
		{
			_1 = 3121;
			return false;
		}
		return true;
	}

	private int _0024Rwc()
	{
		int num = int.MaxValue;
		List<ConfigDataWayPointEventGroupInfo> groups = m_event._0024mME().Groups;
		if (groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo item in groups)
			{
				m_dc._0024SKE(item.ID);
				if (item.TotalTimesLimit > 0)
				{
					num = Math.Min(num, item.TotalTimesLimit);
				}
			}
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.TimesLimit > 0)
		{
			num = Math.Min(num, configDataWayPointEventLogicFuncInfo.TimesLimit);
		}
		return num;
	}

	public override bool _0024kME(byte _1 = 0)
	{
		return m_dc._0024NKE(m_eventId, _1);
	}

	public override void _0024lME(int _1)
	{
		int num = m_dc._0024pKE(m_eventId);
		m_dc._0024OKE(m_eventId, (sbyte)(num + 1));
		int num2 = m_dc._0024qKE(m_eventId);
		m_dc._0024PKE(m_eventId, (sbyte)(num2 + 1));
		base._0024lME(_1);
	}

	public bool _0024swc()
	{
		int num = _0024Rwc();
		return m_dc._0024pKE(m_eventId) >= num;
	}

	public int _0024Swc()
	{
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		List<ConfigDataWayPointEventGroupInfo> groups = _0024mME().Groups;
		if (groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo item in groups)
			{
				if (item.DailyTimesLimit > 0)
				{
					num = Math.Min(num, item.DailyTimesLimit);
				}
				if (item.TotalTimesLimit > 0)
				{
					num2 = Math.Min(num, item.TotalTimesLimit);
				}
			}
		}
		int num3 = m_dc._0024qKE(m_eventId);
		int num4 = m_dc._0024pKE(m_eventId);
		if (m_logicData == null)
		{
			return num;
		}
		if (m_logicData.TimesLimit > 0)
		{
			num2 = Math.Min(num2, m_logicData.TimesLimit);
		}
		if (num != int.MaxValue)
		{
			return num - num3;
		}
		return num2 - num4;
	}
}
