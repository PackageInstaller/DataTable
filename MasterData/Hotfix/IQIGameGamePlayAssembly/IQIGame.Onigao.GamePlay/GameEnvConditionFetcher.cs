using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GameEnvConditionFetcher : Singleton<GameEnvConditionFetcher>, IConditionEnviromentPropFetcher
{
	private GameEnvConditionFetcher()
	{
	}

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEnviromentPropType type, IReadOnlyList<int> curValueParams)
	{
		DateTime serverTime = Singleton<GameServerModule>.Instance.ServerTime;
		switch (type)
		{
		case ConditionEnviromentPropType.Minute:
			return serverTime.Minute;
		case ConditionEnviromentPropType.Hour:
			return serverTime.Hour;
		case ConditionEnviromentPropType.Day:
			return serverTime.Day;
		case ConditionEnviromentPropType.Week:
			return (int)serverTime.DayOfWeek;
		case ConditionEnviromentPropType.Month:
			return serverTime.Month;
		case ConditionEnviromentPropType.Year:
			return serverTime.Year;
		case ConditionEnviromentPropType.TimeStamp:
			return Singleton<GameServerModule>.Instance.ServerTimestampSec;
		case ConditionEnviromentPropType.Random:
		{
			int maxExclusive = curValueParams.get_Item(0);
			return UnityEngine.Random.Range(0, maxExclusive);
		}
		case ConditionEnviromentPropType.ClientTimeDayHour:
			return Singleton<GameplayAreaManager>.Instance.curSceneArea.curDisplayTimeHour;
		case ConditionEnviromentPropType.OPERATION_EVENT_STATUS:
		{
			int key = curValueParams.get_Item(0);
			if (GameDataCenter.PlayerData.operationsEvent.opEventsInfos.TryGetValue(key, out var value))
			{
				return (int)value.status;
			}
			return 3;
		}
		default:
			LogicLog.LogFatal($"不支持的条件类型：2 - {type}");
			return 0;
		}
	}

	public IConditionEntityPropTypeFetcher GetPropFetcherById(int id)
	{
		throw new Exception("GameEnvConditionFetcher不支持返回实体");
	}
}
