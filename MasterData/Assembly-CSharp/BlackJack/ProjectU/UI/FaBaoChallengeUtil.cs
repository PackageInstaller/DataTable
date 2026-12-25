using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class FaBaoChallengeUtil
{
	public static bool CanOpen(bool p1 = true)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBaoChallenge, p1))
		{
			return false;
		}
		if (GetCurrActivityId() <= 0)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		return true;
	}

	public static bool HaveRedMark()
	{
		if (!CanOpen(p1: false))
		{
			return false;
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(GetCurrActivityId());
		if (HaveMissionRedMark())
		{
			return true;
		}
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FaBaoChallenge, 0, out var p);
		if (p != GetCurrActivityId())
		{
			GameStaticVar.gamePlayer._0024aAD(GameFunctionType.GameFunctionType_FaBaoChallenge);
		}
		foreach (int levelId in configDataFaBaoChallengeActivityInfo.LevelIds)
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(levelId);
			if (configDataFaBaoChallengeLevelInfo != null)
			{
				GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FaBaoChallenge, configDataFaBaoChallengeLevelInfo.LevelDifficulty, out var p2);
				int num = GameStaticVar.gamePlayer._0024vTD(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0;
				if (p2 < num)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HaveMissionRedMark()
	{
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(GetCurrActivityId());
		if (configDataFaBaoChallengeActivityInfo == null || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		int num = 0;
		foreach (int missionId in configDataFaBaoChallengeActivityInfo.MissionIds)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				num++;
			}
		}
		return num > 0;
	}

	public static ConfigDataFaBaoChallengeLevelInfo GetFaBaoChallengeLevelConf(int p1, int p2)
	{
		foreach (int curActivityLevelId in GetCurActivityLevelIds())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeLevelInfo(curActivityLevelId);
			if (configDataFaBaoChallengeLevelInfo.LevelDifficulty == p1 && configDataFaBaoChallengeLevelInfo.LevelNumber == p2)
			{
				return configDataFaBaoChallengeLevelInfo;
			}
		}
		return null;
	}

	public static void GetLevelFabaoInfo(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		foreach (int curActivityLevelId in GetCurActivityLevelIds())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeLevelInfo(curActivityLevelId);
			if (configDataFaBaoChallengeLevelInfo != null && configDataFaBaoChallengeLevelInfo.LevelDifficulty == p1)
			{
				p2 = configDataFaBaoChallengeLevelInfo.FaBaoId;
				if (p3 < configDataFaBaoChallengeLevelInfo.FaBaoLevel)
				{
					p3 = configDataFaBaoChallengeLevelInfo.FaBaoLevel;
				}
			}
		}
	}

	public static bool IsPerfect(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		return GetAchieveNum(p1) == configDataBattleSceneInfo.BattleAchievementIds.Count;
	}

	public static int GetAchieveNum(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			if (AchievementUtility.IsAchievementCompleted(configDataBattleSceneInfo.BattleAchievementIds.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	public static List<int> GetCurActivityLevelIds()
	{
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(GetCurrActivityId());
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataFaBaoChallengeActivityInfo.LevelIds;
	}

	public static int GetCurrActivityId()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_FaBaoChallenge);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return iLBOperationalActivityBase._0024eke();
		}
		return 0;
	}

	public static void UpdateLocalOpenRedMark()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		List<int> curActivityLevelIds = GetCurActivityLevelIds();
		for (int i = 0; i < curActivityLevelIds.Count; i++)
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(curActivityLevelIds.get_Item(i));
			if (configDataFaBaoChallengeLevelInfo != null)
			{
				int num = gamePlayer._0024vTD(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0;
				int p = (gamePlayer._0024Kxd(configDataFaBaoChallengeLevelInfo.LevelDifficulty, num + 1) ? (num + 1) : num);
				SetLocalOpenHighNumber(configDataFaBaoChallengeLevelInfo.LevelDifficulty, p);
			}
		}
	}

	public static void SetLocalOpenHighNumber(int p1, int p2)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FaBaoChallenge, 0, out var p3);
			if (p3 != GetCurrActivityId())
			{
				gamePlayer._0024bAD(GameFunctionType.GameFunctionType_FaBaoChallenge, 0);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FaBaoChallenge, 0, GetCurrActivityId());
			}
			gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FaBaoChallenge, p1, out var p4);
			if (p4 != p2)
			{
				gamePlayer._0024bAD(GameFunctionType.GameFunctionType_FaBaoChallenge, p1);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FaBaoChallenge, p1, p2);
			}
		}
	}

	public static void RecordDifficult(int p1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024qkD() + "FaBaoChallenge", p1);
		PlayerPrefs.Save();
	}

	public static int GetDifficult()
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024qkD() + "FaBaoChallenge");
	}
}
