using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class HallUtils
{
	public const string FunDescPrefab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodDescUIPrefab.prefab";

	public static ConfigDataSouShenConstInfo GetConstConf()
	{
		return ConfigDataLoader.Instance.GetConfigDataSouShenConstInfo(1);
	}

	public static void UpdateRedPoint()
	{
		int  = 0;
		if (GameStaticVar.gamePlayer._0024See(out ))
		{
			SouShenAchievementUITask.UpdateRedPoint();
			UpdateRefinePoint();
		}
	}

	public static bool IsStoreOpen()
	{
		int  = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(GetConstConf().StoreId);
		if (configDataStoreInfo != null)
		{
			return GameStaticVar.gamePlayer._0024KAe(configDataStoreInfo.ActivityID, out , ActivtyOpenLimitFlag.InOperation);
		}
		return false;
	}

	public static bool IsNewStore()
	{
		int num = ConfigDataLoader.Instance.GetConfigDataStoreInfo(GetConstConf().StoreId)?.ActivityID ?? 0;
		int  = 0;
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_SouShenGuildHall, 0, out );
		if (num != 0)
		{
			return  != num;
		}
		return false;
	}

	private static void UpdateRefinePoint()
	{
		int  = 0;
		if (!GameStaticVar.gamePlayer._0024See(out ) || GameStaticVar.gamePlayer._0024vee().OnlinedMonsterRefiners.Count == 0)
		{
			return;
		}
		string hallTime = LocalUserConfig.Instance.Data.m_hallTime;
		string text = Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_Refine);
		if (string.IsNullOrEmpty(hallTime))
		{
			Singleton<RedPointSystem>.Instance._0024ppb(text, 1);
			return;
		}
		ConfigDataSouShenConstInfo constConf = GetConstConf();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime dateTime = DateTime.Parse(hallTime);
		int num = 0;
		if (currServerTime.Hour >= constConf.GuildHallRefreshTime.get_Item(2))
		{
			num = constConf.GuildHallRefreshTime.get_Item(2);
		}
		else if (currServerTime.Hour < constConf.GuildHallRefreshTime.get_Item(2) && currServerTime.Hour >= constConf.GuildHallRefreshTime.get_Item(1))
		{
			num = constConf.GuildHallRefreshTime.get_Item(1);
		}
		else if (currServerTime.Hour >= constConf.GuildHallRefreshTime.get_Item(0))
		{
			num = constConf.GuildHallRefreshTime.get_Item(0);
		}
		bool flag = false;
		if (dateTime.Year < currServerTime.Year || dateTime.DayOfYear < currServerTime.DayOfYear)
		{
			flag = true;
			if (dateTime.Year == currServerTime.Year && dateTime.DayOfYear == currServerTime.DayOfYear - 1 && dateTime.Hour >= constConf.GuildHallRefreshTime.get_Item(2))
			{
				flag = false;
			}
		}
		else if (dateTime.Hour < num)
		{
			flag = true;
		}
		Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
	}

	public static bool IsHallOpen(bool _1 = true)
	{
		int _2 = 0;
		bool flag = GameStaticVar.gamePlayer._0024See(out _2);
		if (_1 && !flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	public static bool IsDrawCardOpen(bool _1)
	{
		if (!GameStaticVar.gamePlayer._0024Tee(out var _2))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024cEe() <= 0)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ShouShenTip5);
			}
			return false;
		}
		return true;
	}

	public static bool CanFormationCardGroup()
	{
		foreach (SouShenCardGroupInfo item in GameStaticVar.gamePlayer._0024AEe())
		{
			if (item._0024iLb())
			{
				return true;
			}
		}
		return false;
	}
}
