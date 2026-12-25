using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class TimesLimitEventDecorate : EventDecorateBase
{
	public static bool _0024mxc(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			return false;
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p1);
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

	public TimesLimitEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		List<ConfigDataWayPointEventGroupInfo> groups = m_event._0024DoE().Groups;
		if (groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo item in groups)
			{
				int num = m_dc._0024kmE(item.ID);
				if (item.TotalTimesLimit > 0 && item.TotalTimesLimit <= num)
				{
					p1 = 3121;
					return false;
				}
				int num2 = m_dc._0024KmE(item.ID);
				if (item.DailyTimesLimit > 0 && item.DailyTimesLimit <= num2)
				{
					p1 = 3122;
					return false;
				}
			}
		}
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_eventId);
		if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.TimesLimit > 0 && configDataWayPointEventLogicFuncInfo.TimesLimit <= m_dc._0024GmE(m_eventId))
		{
			p1 = 3121;
			return false;
		}
		return true;
	}

	private int _0024Mxc()
	{
		int num = int.MaxValue;
		List<ConfigDataWayPointEventGroupInfo> groups = m_event._0024DoE().Groups;
		if (groups != null)
		{
			foreach (ConfigDataWayPointEventGroupInfo item in groups)
			{
				m_dc._0024kmE(item.ID);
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

	public override bool _0024BoE(byte p1 = 0)
	{
		return m_dc._0024fmE(m_eventId, p1);
	}

	public override void _0024CoE(int p1)
	{
		int num = m_dc._0024GmE(m_eventId);
		m_dc._0024gmE(m_eventId, (sbyte)(num + 1));
		int num2 = m_dc._0024HmE(m_eventId);
		m_dc._0024hmE(m_eventId, (sbyte)(num2 + 1));
		base._0024CoE(p1);
	}

	public bool _0024nxc()
	{
		int num = _0024Mxc();
		return m_dc._0024GmE(m_eventId) >= num;
	}

	public int _0024Nxc()
	{
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		List<ConfigDataWayPointEventGroupInfo> groups = _0024DoE().Groups;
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
		int num3 = m_dc._0024HmE(m_eventId);
		int num4 = m_dc._0024GmE(m_eventId);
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
