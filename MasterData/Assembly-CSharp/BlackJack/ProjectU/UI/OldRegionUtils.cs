using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class OldRegionUtils
{
	public static ConfigDataOldRegionCopyInfo GetOldRegionInfoByType(OldRegionCopyType _1)
	{
		int? num = GameStaticVar.gamePlayer._0024ETd();
		Dictionary<int, ConfigDataOldRegionCopyInfo> allConfigDataOldRegionCopyInfo = ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo();
		ConfigDataOldRegionCopyInfo configDataOldRegionCopyInfo = null;
		foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in allConfigDataOldRegionCopyInfo)
		{
			if (item.Value.CopyType == _1 && item.Value.m_oldRegionInfo != null && item.Value.m_oldRegionInfo.ID == num)
			{
				configDataOldRegionCopyInfo = item.Value;
			}
		}
		if (configDataOldRegionCopyInfo == null)
		{
			foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item2 in allConfigDataOldRegionCopyInfo)
			{
				if (item2.Value.CopyType == _1)
				{
					configDataOldRegionCopyInfo = item2.Value;
				}
			}
		}
		return configDataOldRegionCopyInfo;
	}

	public static void GetBattleAchCount(int _1, out int _1, out int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		_1 = 0;
		_1 = 0;
		if (configDataBattleSceneInfo == null)
		{
			return;
		}
		_1 = configDataBattleSceneInfo.BattleAchievementIds.Count;
		foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
		{
			if (GameStaticVar.gamePlayer._0024ufd(battleAchievementId))
			{
				_1++;
			}
		}
	}

	public static bool CanSinlgeLevelIn(ConfigDataOldRegionLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024eTd();
		_ = _1.m_belongCopyInfo;
		int preLevel = _1.PreLevel;
		if (preLevel == 0 || GameStaticVar.gamePlayer._0024wUD(preLevel))
		{
			return true;
		}
		return false;
	}

	public static bool CanOldRegionLevelIn(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle, _1))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegion, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024ETd().HasValue)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(7905);
			}
			return false;
		}
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(_1);
		if (configDataOldRegionLevelInfo == null || configDataOldRegionLevelInfo.m_belongCopyInfo == null)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(7905);
			}
			return false;
		}
		ConfigDataOldRegionCopyInfo belongCopyInfo = configDataOldRegionLevelInfo.m_belongCopyInfo;
		if (!belongCopyInfo.IsInOpenTimeRange(GameStaticVar.playerContext.GetCurrServerTime()) || !GameStaticVar.gamePlayer._0024vPd())
		{
			TipWindowUITask.ShowTipWindow(7906, TipWindowUITask.TipType.Normal);
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024kkD(belongCopyInfo.OpenCondition, out var _2))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			return false;
		}
		if (belongCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
		{
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegionTeam, _1))
			{
				return false;
			}
			return true;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_OldRegionSingle, _1))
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
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle, _1: false))
		{
			return false;
		}
		int? num = GameStaticVar.gamePlayer._0024ETd();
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
			if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionTeamBattle, _1: false))
			{
				return false;
			}
			int? num = GameStaticVar.gamePlayer._0024ETd();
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
		int? num = GameStaticVar.gamePlayer._0024ETd();
		if (num.HasValue)
		{
			bool flag = GameStaticVar.gamePlayer._0024lUd(GameFunctionType.GameFunctionType_OldRegionBattle, num.Value) && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OldRegionBattle, _1: false);
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_OLDREGION, (!flag) ? 1 : 0);
		}
	}

	public static void AddOldRedPoint()
	{
		int? num = GameStaticVar.gamePlayer._0024ETd();
		if (num.HasValue)
		{
			if (!GameStaticVar.gamePlayer._0024lUd(GameFunctionType.GameFunctionType_OldRegionBattle, num.Value))
			{
				GameStaticVar.gamePlayer._0024mUd(GameFunctionType.GameFunctionType_OldRegionBattle);
				GameStaticVar.gamePlayer._0024NUd(GameFunctionType.GameFunctionType_OldRegionBattle, num.Value);
			}
			UpdateOldRegionRedPoint();
		}
	}
}
