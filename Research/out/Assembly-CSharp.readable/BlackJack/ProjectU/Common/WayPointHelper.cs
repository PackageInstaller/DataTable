using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class WayPointHelper
{
	public static OperationalActivityType _0024qNb(int p1, out int p2)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			p2 = 3103;
			return OperationalActivityType.OperationalActivityType_None;
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (configDataWayPointChapterInfo == null)
		{
			p2 = 3913;
			return OperationalActivityType.OperationalActivityType_None;
		}
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
		if (configDataWorldMapInfo == null)
		{
			p2 = 3116;
			return OperationalActivityType.OperationalActivityType_None;
		}
		p2 = 0;
		return configDataWorldMapInfo.Type._0024pNb();
	}
}
