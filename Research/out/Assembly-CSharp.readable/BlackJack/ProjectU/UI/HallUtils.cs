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
		int p = 0;
		if (GameStaticVar.gamePlayer._0024bFe(out p))
		{
			SouShenAchievementUITask.UpdateRedPoint();
			UpdateRefinePoint();
		}
	}

	public static bool IsStoreOpen()
	{
		int p = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(GetConstConf().StoreId);
		if (configDataStoreInfo != null)
		{
			return GameStaticVar.gamePlayer._0024MBe(configDataStoreInfo.ActivityID, out p, ActivtyOpenLimitFlag.InOperation);
		}
		return false;
	}

	public static bool IsNewStore()
	{
		int num = ConfigDataLoader.Instance.GetConfigDataStoreInfo(GetConstConf().StoreId)?.ActivityID ?? 0;
		int p = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_SouShenGuildHall, 0, out p);
		if (num != 0)
		{
			return p != num;
		}
		return false;
	}

	private static void UpdateRefinePoint()
	{
		int p = 0;
		if (!GameStaticVar.gamePlayer._0024bFe(out p) || GameStaticVar.gamePlayer._0024DFe().OnlinedMonsterRefiners.Count == 0)
		{
			return;
		}
		string hallTime = LocalUserConfig.Instance.Data.m_hallTime;
		string p2 = Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_Refine);
		if (string.IsNullOrEmpty(hallTime))
		{
			Singleton<RedPointSystem>.Instance._0024WPb(p2, 1);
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
		Singleton<RedPointSystem>.Instance._0024WPb(p2, flag ? 1 : 0);
	}

	public static bool IsHallOpen(bool p1 = true)
	{
		int p2 = 0;
		bool flag = GameStaticVar.gamePlayer._0024bFe(out p2);
		if (p1 && !flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
		return flag;
	}

	public static bool IsDrawCardOpen(bool p1)
	{
		if (!GameStaticVar.gamePlayer._0024cFe(out var p2))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			return false;
		}
		if (GameStaticVar.gamePlayer._0024KFe() <= 0)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ShouShenTip5);
			}
			return false;
		}
		return true;
	}

	public static bool CanFormationCardGroup()
	{
		foreach (SouShenCardGroupInfo item in GameStaticVar.gamePlayer._0024jFe())
		{
			if (item._0024omb())
			{
				return true;
			}
		}
		return false;
	}
}
