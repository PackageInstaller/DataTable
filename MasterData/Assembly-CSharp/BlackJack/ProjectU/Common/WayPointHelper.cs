using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class WayPointHelper
{
	public static OperationalActivityType _0024Gnb(int _1, out int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			_1 = 3103;
			return OperationalActivityType.OperationalActivityType_None;
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (configDataWayPointChapterInfo == null)
		{
			_1 = 3913;
			return OperationalActivityType.OperationalActivityType_None;
		}
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
		if (configDataWorldMapInfo == null)
		{
			_1 = 3116;
			return OperationalActivityType.OperationalActivityType_None;
		}
		_1 = 0;
		return configDataWorldMapInfo.Type._0024Fnb();
	}
}
