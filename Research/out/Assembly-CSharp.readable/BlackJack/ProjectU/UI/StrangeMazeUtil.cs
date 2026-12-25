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
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_DAILY, 0);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_CHALLENGE, 0);
			return false;
		}
		flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024nyD(MissionType.MissionType_StrangeMazeDaily).ToList())
		{
			if (item._0024ije())
			{
				result = true;
				flag = true;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_DAILY, flag ? 1 : 0);
		flag = false;
		foreach (ILBGamePlayerProcessingMissionBase item2 in playerContext.GamePlayer._0024nyD(MissionType.MissionType_StrangeMazeChallenge).ToList())
		{
			if (item2._0024ije())
			{
				result = true;
				flag = true;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STRANGEMAZE_MISSION_CHALLENGE, flag ? 1 : 0);
		return result;
	}

	public static bool IsStrgangeMazeHasRedPoint()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear, p2: false))
		{
			return false;
		}
		DateTime newYearEnterTime = LocalUserConfig.Instance.Data.NewYearEnterTime;
		DateTime currServerTime = playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(currServerTime))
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
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		DateTime currServerTime = playerContext.GetCurrServerTime();
		DateTime newYearEnterTime = LocalUserConfig.Instance.Data.NewYearEnterTime;
		if (iLBOperationalActivityBase != null && !iLBOperationalActivityBase._0024ike(newYearEnterTime) && iLBOperationalActivityBase._0024ike(currServerTime))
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
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NewYear, p2: false))
		{
			return false;
		}
		DateTime currServerTime = playerContext.GetCurrServerTime();
		ILBOperationalActivityBase iLBOperationalActivityBase = playerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_StrangeMaze);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(currServerTime))
		{
			return true;
		}
		return false;
	}

	public static bool HasExchangeNewGood(int p1)
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(p1);
		if (!recycleStoreInstanceId.HasValue)
		{
			return false;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			return false;
		}
		foreach (ExchangeStoreItem item in exchangeStore._0024bib())
		{
			if (IsExchangeItemNew(exchangeStore.Conf.StoreID, item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasExchangeNewGoodByStoreId(int p1)
	{
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(p1);
		if (exchangeStore == null)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(exchangeStore.Conf.ActivityID);
		if (activityInfo == null || !activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		return HasExchangeNewGood(exchangeStore.Conf.ActivityID);
	}

	public static bool IsExchangeItemNew(StoreId p1, ExchangeStoreItem p2)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		int playerBuyMinLevel = p2._0024NHb().PlayerBuyMinLevel;
		int num = GameStaticVar.gamePlayer._0024wjD();
		if (p2._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_None && num >= playerBuyMinLevel)
		{
			if (p2._0024RHb())
			{
				return false;
			}
			int p3 = 0;
			if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_ExchangeStore, p2._0024nHb(), out p3))
			{
				if (p3 == 0)
				{
					return true;
				}
				return p3 != (int)p1;
			}
			return true;
		}
		return false;
	}

	public static void AddExchangeItemNew(StoreId p1, ExchangeStoreItem p2)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null || p2._0024RHb() || p2._0024uHb() != StoreItemUnlockType.StoreItemUnlockType_None)
		{
			return;
		}
		int playerBuyMinLevel = p2._0024NHb().PlayerBuyMinLevel;
		if (GameStaticVar.gamePlayer._0024wjD() >= playerBuyMinLevel)
		{
			int p3 = p2._0024nHb();
			int p4 = 0;
			if (playerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_ExchangeStore, p3, out p4))
			{
				playerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_ExchangeStore, p3);
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_ExchangeStore, p3, (int)p1);
			}
			else
			{
				playerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_ExchangeStore, p3, (int)p1);
			}
		}
	}
}
