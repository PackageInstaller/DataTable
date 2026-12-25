using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.WorldMap;

public class WorldEventOpenStrategyNormal : WorldEventOpenStrategyBase
{
	public override WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int p1)
	{
		IPointNode pointNode = m_playerContext.GamePlayer._0024lXD(p1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return null;
		}
		int p2 = 0;
		WorldWayPointEventInfo worldWayPointEventInfo = null;
		foreach (IPointEvent item in pointNode._0024NoE())
		{
			if (item._0024AoE(out p2))
			{
				if (worldWayPointEventInfo == null)
				{
					worldWayPointEventInfo = item._0024doE();
				}
				else if (worldWayPointEventInfo.EventId < item._0024doE().EventId)
				{
					worldWayPointEventInfo = item._0024doE();
				}
			}
		}
		if (pointNode._0024IoE() == WayPointState.Unlock && worldWayPointEventInfo == null)
		{
			foreach (IPointEvent item2 in pointNode._0024NoE())
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(item2._0024doE().EventId);
				if (configDataWayPointEventInfo == null)
				{
					continue;
				}
				int p3 = 0;
				if (!item2._0024BoE(0) && m_playerContext.GamePlayer._0024cQD(configDataWayPointEventInfo.DisplayCondition, out p3))
				{
					ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item2._0024doE().EventId);
					if (configDataWayPointEventLogicFuncInfo == null || !configDataWayPointEventLogicFuncInfo.UnLockHide)
					{
						worldWayPointEventInfo = item2._0024doE();
					}
					break;
				}
			}
		}
		return worldWayPointEventInfo;
	}

	public override int GetHappeningEventCountOnWayPoint(int p1)
	{
		IPointNode pointNode = m_playerContext.GamePlayer._0024lXD(p1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return 0;
		}
		HashSet<IPointEvent> hashSet = pointNode._0024NoE();
		int num = 0;
		foreach (IPointEvent item in hashSet)
		{
			if (item._0024doE().Config != null && item._0024AoE(out var _))
			{
				num++;
			}
		}
		return num;
	}

	public override bool CanEventStart(IPointEvent p1)
	{
		if (p1._0024doE().Config == null)
		{
			return false;
		}
		if (p1._0024AoE(out var _))
		{
			return true;
		}
		return false;
	}
}
