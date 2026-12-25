using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldEventOpenStrategyStarangeMaze : WorldEventOpenStrategyNormal
{
	public override WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		IPointNode pointNode = projectUPlayerContext.GamePlayer._0024lXD(p1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return null;
		}
		WorldWayPointEventInfo worldWayPointEventInfo = base.GetHappeningEventInfoOnWayPoint(p1);
		int p2 = 0;
		if (pointNode._0024IoE() == WayPointState.Completed && worldWayPointEventInfo == null && IsActivityOpen())
		{
			foreach (IPointEvent item in pointNode._0024NoE())
			{
				ConfigDataWayPointEventInfo config = item._0024doE().Config;
				if (!projectUPlayerContext.GamePlayer._0024cQD(config.UnlockCondition, out p2))
				{
					continue;
				}
				ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024doE().EventId);
				if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.CompleteShow)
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
		int p2 = 0;
		foreach (IPointEvent item in hashSet)
		{
			ConfigDataWayPointEventInfo config = item._0024doE().Config;
			if (config == null)
			{
				continue;
			}
			if (item._0024AoE(out var _))
			{
				num++;
			}
			else if (m_playerContext.GamePlayer._0024cQD(config.UnlockCondition, out p2) && IsActivityOpen())
			{
				ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024doE().EventId);
				if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.CompleteShow)
				{
					num++;
				}
			}
		}
		return num;
	}

	public override bool CanEventStart(IPointEvent p1)
	{
		ConfigDataWayPointEventInfo config = p1._0024doE().Config;
		if (config == null)
		{
			return false;
		}
		bool flag = base.CanEventStart(p1);
		int p2 = 0;
		if (!flag && IsActivityOpen() && m_playerContext.GamePlayer._0024cQD(config.UnlockCondition, out p2))
		{
			ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p1._0024doE().EventId);
			if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.CompleteShow)
			{
				flag = true;
			}
		}
		return flag;
	}

	public bool IsActivityOpen()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear, p2: false))
		{
			return false;
		}
		DateTime currServerTime = m_playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(currServerTime))
		{
			return true;
		}
		return false;
	}
}
