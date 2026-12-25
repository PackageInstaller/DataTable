using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class OldRegionUtils
{
	public static ConfigDataOldRegionCopyInfo GetOldRegionInfoByType(OldRegionCopyType p1)
	{
		int? num = GameStaticVar.gamePlayer._0024Qzd();
		Dictionary<int, ConfigDataOldRegionCopyInfo> allConfigDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo();
		ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = null;
		foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in allConfigDataOldRegionCopyInfo)
		{
			if (item.Value.CopyType == p1 && item.Value.m_oldRegionInfo != null && item.Value.m_oldRegionInfo.ID == num)
			{
				configDataOldRegionCopyInfo = item.Value;
			}
		}
		if (configDataOldRegionCopyInfo == null)
		{
			foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item2 in allConfigDataOldRegionCopyInfo)
			{
				if (item2.Value.CopyType == p1)
				{
					configDataOldRegionCopyInfo = item2.Value;
				}
			}
		}
		return configDataOldRegionCopyInfo;
	}

	public static void GetBattleAchCount(int p1, out int p2, out int p3)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		p3 = 0;
		p2 = 0;
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		p2 = configDataBattleSceneInfo.BattleAchievementIds.Count;
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			if (GameStaticVar.gamePlayer._0024yKd(battleAchievementId))
			{
				p3++;
			}
		}
	}

	public static bool CanSinlgeLevelIn(ConfigDataOldRegionLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024qzd();
		_ = p1.m_belongCopyInfo;
		int preLevel = p1.PreLevel;
		if (preLevel == 0 || GameStaticVar.gamePlayer._0024Pbe(preLevel))
		{
			return true;
		}
		return false;
	}

	public static bool CanOldRegionLevelIn(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle, p2))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegion, p2))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024Qzd().HasValue)
		{
			if (p2)
			{
				CommonUtility.ShowErrorCodeStringInfo(7905);
			}
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(p1);
		if (configDataOldRegionLevelInfo == null || configDataOldRegionLevelInfo.m_belongCopyInfo == null)
		{
			if (p2)
			{
				CommonUtility.ShowErrorCodeStringInfo(7905);
			}
			return false;
		}
		ConfigDataOldRegionCopyInfo belongCopyInfo = configDataOldRegionLevelInfo.m_belongCopyInfo;
		if (!belongCopyInfo.IsInOpenTimeRange(GameStaticVar.playerContext.GetCurrServerTime()) || !GameStaticVar.gamePlayer._0024bVd())
		{
			TipWindowUITask.ShowTipWindow(7906, TipWindowUITask.TipType.Normal);
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024cQD(belongCopyInfo.OpenCondition, out var p3))
		{
			if (p2)
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
			}
			return false;
		}
		if (belongCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
		{
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegionTeam, p2))
			{
				return false;
			}
			return true;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegionSingle, p2))
		{
			return false;
		}
		return true;
	}

	public static bool IsShowRegion()
	{
		if (GameStaticVar.playerContext == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle, p2: false))
		{
			return false;
		}
		int? num = GameStaticVar.gamePlayer._0024Qzd();
		if (!num.HasValue)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(num.Value) == null)
		{
			return false;
		}
		return true;
	}

	public static bool IsRegionTeamOpen()
	{
		if (IsShowRegion())
		{
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionTeamBattle, p2: false))
			{
				return false;
			}
			int? num = GameStaticVar.gamePlayer._0024Qzd();
			foreach (int copy in ConfigDataLoader.Instance.GetConfigDataOldRegionInfo(num.Value).CopyList)
			{
				ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(copy);
				if (configDataOldRegionCopyInfo != null && configDataOldRegionCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
				{
					return configDataOldRegionCopyInfo.IsInOpenTimeRange(GameStaticVar.playerContext.GetCurrServerTime());
				}
			}
			return false;
		}
		return false;
	}

	public static void UpdateOldRegionRedPoint()
	{
		int? num = GameStaticVar.gamePlayer._0024Qzd();
		if (num.HasValue)
		{
			bool flag = GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_OldRegionBattle, num.Value) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle, p2: false);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OLDREGION, (!flag) ? 1 : 0);
		}
	}

	public static void AddOldRedPoint()
	{
		int? num = GameStaticVar.gamePlayer._0024Qzd();
		if (num.HasValue)
		{
			if (!GameStaticVar.gamePlayer._0024xaD(GameFunctionType.GameFunctionType_OldRegionBattle, num.Value))
			{
				GameStaticVar.gamePlayer._0024yaD(GameFunctionType.GameFunctionType_OldRegionBattle);
				GameStaticVar.gamePlayer._0024ZaD(GameFunctionType.GameFunctionType_OldRegionBattle, num.Value);
			}
			UpdateOldRegionRedPoint();
		}
	}
}
