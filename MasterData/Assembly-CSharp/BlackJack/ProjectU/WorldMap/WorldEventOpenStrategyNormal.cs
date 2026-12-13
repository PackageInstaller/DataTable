using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.WorldMap;

public class WorldEventOpenStrategyNormal : WorldEventOpenStrategyBase
{
	public override WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int _1)
	{
		IPointNode pointNode = m_playerContext.GamePlayer._0024jWD(_1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return null;
		}
		int _2 = 0;
		WorldWayPointEventInfo worldWayPointEventInfo = null;
		foreach (IPointEvent item in pointNode._0024wME())
		{
			if (item._0024jME(out _2))
			{
				if (worldWayPointEventInfo == null)
				{
					worldWayPointEventInfo = item._0024LME();
				}
				else if (worldWayPointEventInfo.EventId < item._0024LME().EventId)
				{
					worldWayPointEventInfo = item._0024LME();
				}
			}
		}
		if (pointNode._0024rME() == WayPointState.Unlock && worldWayPointEventInfo == null)
		{
			foreach (IPointEvent item2 in pointNode._0024wME())
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(item2._0024LME().EventId);
				if (configDataWayPointEventInfo == null)
				{
					continue;
				}
				int _3 = 0;
				if (!item2._0024kME(0) && m_playerContext.GamePlayer._0024aPD(configDataWayPointEventInfo.DisplayCondition, out _3))
				{
					ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item2._0024LME().EventId);
					if (configDataWayPointEventLogicFuncInfo == null || !configDataWayPointEventLogicFuncInfo.UnLockHide)
					{
						worldWayPointEventInfo = item2._0024LME();
					}
					break;
				}
			}
		}
		return worldWayPointEventInfo;
	}

	public override int GetHappeningEventCountOnWayPoint(int _1)
	{
		IPointNode pointNode = m_playerContext.GamePlayer._0024jWD(_1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return 0;
		}
		HashSet<IPointEvent> hashSet = pointNode._0024wME();
		int num = 0;
		foreach (IPointEvent item in hashSet)
		{
			if (item._0024LME().Config != null && item._0024jME(out var _))
			{
				num++;
			}
		}
		return num;
	}

	public override bool CanEventStart(IPointEvent _1)
	{
		if (_1._0024LME().Config == null)
		{
			return false;
		}
		if (_1._0024jME(out var _))
		{
			return true;
		}
		return false;
	}
}
