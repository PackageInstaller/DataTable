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
	public override WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		IPointNode pointNode = projectUPlayerContext.GamePlayer._0024RrD(_1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return null;
		}
		WorldWayPointEventInfo worldWayPointEventInfo = base.GetHappeningEventInfoOnWayPoint(_1);
		int _2 = 0;
		if (pointNode._0024AFE() == WayPointState.Completed && worldWayPointEventInfo == null && IsActivityOpen())
		{
			foreach (IPointEvent item in pointNode._0024FFE())
			{
				ConfigDataWayPointEventInfo config = item._0024vfE().Config;
				if (!projectUPlayerContext.GamePlayer._0024kkD(config.UnlockCondition, out _2))
				{
					continue;
				}
				ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024vfE().EventId);
				if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.CompleteShow)
				{
					if (worldWayPointEventInfo == null)
					{
						worldWayPointEventInfo = item._0024vfE();
					}
					else if (worldWayPointEventInfo.EventId < item._0024vfE().EventId)
					{
						worldWayPointEventInfo = item._0024vfE();
					}
				}
			}
		}
		return worldWayPointEventInfo;
	}

	public override int GetHappeningEventCountOnWayPoint(int _1)
	{
		IPointNode pointNode = m_playerContext.GamePlayer._0024RrD(_1);
		if (pointNode == null)
		{
			Debug.Log("GetHappeningEventInfoOnWayPoint ,node is null");
			return 0;
		}
		HashSet<IPointEvent> hashSet = pointNode._0024FFE();
		int num = 0;
		int _2 = 0;
		foreach (IPointEvent item in hashSet)
		{
			ConfigDataWayPointEventInfo config = item._0024vfE().Config;
			if (config == null)
			{
				continue;
			}
			if (item._0024SfE(out var _))
			{
				num++;
			}
			else if (m_playerContext.GamePlayer._0024kkD(config.UnlockCondition, out _2) && IsActivityOpen())
			{
				ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024vfE().EventId);
				if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.CompleteShow)
				{
					num++;
				}
			}
		}
		return num;
	}

	public override bool CanEventStart(IPointEvent _1)
	{
		ConfigDataWayPointEventInfo config = _1._0024vfE().Config;
		if (config == null)
		{
			return false;
		}
		bool flag = base.CanEventStart(_1);
		int _2 = 0;
		if (!flag && IsActivityOpen() && m_playerContext.GamePlayer._0024kkD(config.UnlockCondition, out _2))
		{
			ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1._0024vfE().EventId);
			if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.CompleteShow)
			{
				flag = true;
			}
		}
		return flag;
	}

	public bool IsActivityOpen()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear, _1: false))
		{
			return false;
		}
		DateTime currServerTime = m_playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_playerContext.GamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(currServerTime))
		{
			return true;
		}
		return false;
	}
}
