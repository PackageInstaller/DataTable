using System;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class StrangeMazeUtil
{
	public static int GetStrangeMazeMapId()
	{
		return GetStrangeMazeConf()?.WorldMapId ?? 7;
	}

	public static ConfigDataStrangeMazeInfo GetStrangeMazeConf()
	{
		ConfigDataStrangeMazeInfo configDataStrangeMazeInfo = ConfigDataLoader.Instance.GetConfigDataStrangeMazeInfo(2);
		if (configDataStrangeMazeInfo == null)
		{
			return ConfigDataLoader.Instance.GetConfigDataStrangeMazeInfo(1);
		}
		return configDataStrangeMazeInfo;
	}

	public static void ReocordStrangeMazeTime()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			LocalUserConfig.Instance.Data.NewYearEnterTime = playerContext.GetCurrServerTime();
			LocalUserConfig.Instance.Save();
		}
	}

	public static bool UpdateStrangeMazeMission()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		bool result = false;
		bool flag = false;
		if (!IsNewYearOpen())
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_DAILY, 0);
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_CHALLENGE, 0);
			return false;
		}
		flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024lxD(MissionType.MissionType_StrangeMazeDaily).ToList())
		{
			if (item._0024tHe())
			{
				result = true;
				flag = true;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_DAILY, flag ? 1 : 0);
		flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item2 in playerContext.GamePlayer._0024lxD(MissionType.MissionType_StrangeMazeChallenge).ToList())
		{
			if (item2._0024tHe())
			{
				result = true;
				flag = true;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_CHALLENGE, flag ? 1 : 0);
		return result;
	}

	public static bool IsStrgangeMazeHasRedPoint()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear, _1: false))
		{
			return false;
		}
		DateTime newYearEnterTime = LocalUserConfig.Instance.Data.NewYearEnterTime;
		DateTime currServerTime = playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			if (newYearEnterTime.Day != currServerTime.Day)
			{
				return true;
			}
			if (UpdateStrangeMazeMission())
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool IsNewYearFirstIn()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		DateTime newYearEnterTime = LocalUserConfig.Instance.Data.NewYearEnterTime;
		if (iLBOperationalActivityBase != null && !iLBOperationalActivityBase._0024tIe(newYearEnterTime) && iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			return true;
		}
		return false;
	}

	public static bool IsNewYearOpen()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear, _1: false))
		{
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			return true;
		}
		return false;
	}

	public static bool HasExchangeNewGood(int _1)
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(_1);
		if (!recycleStoreInstanceId.HasValue)
		{
			return false;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			return false;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024vhb())
		{
			if (IsExchangeItemNew(exchangeStore.Conf.StoreID, item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasExchangeNewGoodByStoreId(int _1)
	{
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(_1);
		if (exchangeStore == null)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(exchangeStore.Conf.ActivityID);
		if (activityInfo == null || !activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		return HasExchangeNewGood(exchangeStore.Conf.ActivityID);
	}

	public static bool IsExchangeItemNew(StoreId _1, ExchangeStoreItem _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		int playerBuyMinLevel = _1._0024Hhb().PlayerBuyMinLevel;
		int num = GameStaticVar.gamePlayer._0024uiD();
		if (_1._0024ohb() == StoreItemUnlockType.StoreItemUnlockType_None && num >= playerBuyMinLevel)
		{
			if (_1._0024Lhb())
			{
				return false;
			}
			int _2 = 0;
			if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_ExchangeStore, _1._0024hhb(), out _2))
			{
				if (_2 == 0)
				{
					return true;
				}
				return _2 != (int)_1;
			}
			return true;
		}
		return false;
	}

	public static void AddExchangeItemNew(StoreId _1, ExchangeStoreItem _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null || _1._0024Lhb() || _1._0024ohb() != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			return;
		}
		int playerBuyMinLevel = _1._0024Hhb().PlayerBuyMinLevel;
		if (GameStaticVar.gamePlayer._0024uiD() >= playerBuyMinLevel)
		{
			int num = _1._0024hhb();
			int _2 = 0;
			if (playerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_ExchangeStore, num, out _2))
			{
				playerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_ExchangeStore, num);
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_ExchangeStore, num, (int)_1);
			}
			else
			{
				playerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_ExchangeStore, num, (int)_1);
			}
		}
	}
}
