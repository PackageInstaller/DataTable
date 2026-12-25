using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class SemaphoreEventDecorate : EventDecorateBase
{
	public static bool _0024Kxc(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.Groups == null || configDataWayPointEventInfo.Groups.Count == 0)
		{
			return false;
		}
		return configDataWayPointEventInfo.Groups.FindIndex((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo) => configDataWayPointEventGroupInfo.ReleaseEventIds.Count > 0) >= 0;
	}

	public SemaphoreEventDecorate(IPointEvent p1)
		: base(p1)
	{
	}

	public override bool _0024AoE(out int p1, int p2 = 0)
	{
		if (!base._0024AoE(out p1, p2))
		{
			return false;
		}
		if (_0024DoE().Groups == null)
		{
			return true;
		}
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = _0024DoE().Groups.Find((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo2) => configDataWayPointEventGroupInfo2.ReleaseEventIds.Count > 0);
		if (configDataWayPointEventGroupInfo == null)
		{
			return true;
		}
		int num = 0;
		foreach (int eventId in configDataWayPointEventGroupInfo.EventIds)
		{
			if (m_dc._0024fmE(eventId, 0))
			{
				num++;
			}
		}
		foreach (int releaseEventId in configDataWayPointEventGroupInfo.ReleaseEventIds)
		{
			if (m_dc._0024fmE(releaseEventId, 0))
			{
				num--;
			}
		}
		return num <= 0;
	}
}
