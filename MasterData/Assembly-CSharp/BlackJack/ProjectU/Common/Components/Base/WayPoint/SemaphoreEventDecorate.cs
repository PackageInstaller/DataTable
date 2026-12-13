using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.WayPoint;

public class SemaphoreEventDecorate : EventDecorateBase
{
	public static bool _0024TRc(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.Groups == null || configDataWayPointEventInfo.Groups.Count == 0)
		{
			return false;
		}
		return configDataWayPointEventInfo.Groups.FindIndex((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo) => configDataWayPointEventGroupInfo.ReleaseEventIds.Count > 0) >= 0;
	}

	public SemaphoreEventDecorate(IPointEvent _1)
		: base(_1)
	{
	}

	public override bool _0024SfE(out int _1, int _1 = 0)
	{
		if (!base._0024SfE(out _1, _1))
		{
			return false;
		}
		if (_0024VfE().Groups == null)
		{
			return true;
		}
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = _0024VfE().Groups.Find((ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo2) => configDataWayPointEventGroupInfo2.ReleaseEventIds.Count > 0);
		if (configDataWayPointEventGroupInfo == null)
		{
			return true;
		}
		int num = 0;
		foreach (int eventId in configDataWayPointEventGroupInfo.EventIds)
		{
			if (m_dc._0024xdE(eventId, 0))
			{
				num++;
			}
		}
		foreach (int releaseEventId in configDataWayPointEventGroupInfo.ReleaseEventIds)
		{
			if (m_dc._0024xdE(releaseEventId, 0))
			{
				num--;
			}
		}
		return num <= 0;
	}
}
