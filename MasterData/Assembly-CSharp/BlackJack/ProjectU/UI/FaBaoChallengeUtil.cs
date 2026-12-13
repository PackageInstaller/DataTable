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
	public static bool CanOpen(bool _1 = true)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FaBaoChallenge, _1))
		{
			return false;
		}
		if (GetCurrActivityId() <= 0)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return false;
		}
		return true;
	}

	public static bool HaveRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(GetCurrActivityId());
		if (HaveMissionRedMark())
		{
			return true;
		}
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FaBaoChallenge, 0, out var );
		if ( != GetCurrActivityId())
		{
			GameStaticVar.gamePlayer._0024yzd(GameFunctionType.GameFunctionType_FaBaoChallenge);
		}
		foreach (int levelId in configDataFaBaoChallengeActivityInfo.LevelIds)
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(levelId);
			if (configDataFaBaoChallengeLevelInfo != null)
			{
				GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FaBaoChallenge, configDataFaBaoChallengeLevelInfo.LevelDifficulty, out var _2);
				int num = GameStaticVar.gamePlayer._0024tSD(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0;
				if (_2 < num)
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
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
			{
				num++;
			}
		}
		return num > 0;
	}

	public static ConfigDataFaBaoChallengeLevelInfo GetFaBaoChallengeLevelConf(int _1, int _1)
	{
		foreach (int curActivityLevelId in GetCurActivityLevelIds())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeLevelInfo(curActivityLevelId);
			if (configDataFaBaoChallengeLevelInfo.LevelDifficulty == _1 && configDataFaBaoChallengeLevelInfo.LevelNumber == _1)
			{
				return configDataFaBaoChallengeLevelInfo;
			}
		}
		return null;
	}

	public static void GetLevelFabaoInfo(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (int curActivityLevelId in GetCurActivityLevelIds())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeLevelInfo(curActivityLevelId);
			if (configDataFaBaoChallengeLevelInfo != null && configDataFaBaoChallengeLevelInfo.LevelDifficulty == _1)
			{
				_1 = configDataFaBaoChallengeLevelInfo.FaBaoId;
				if (_1 < configDataFaBaoChallengeLevelInfo.FaBaoLevel)
				{
					_1 = configDataFaBaoChallengeLevelInfo.FaBaoLevel;
				}
			}
		}
	}

	public static bool IsPerfect(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		return GetAchieveNum(_1) == configDataBattleSceneInfo.BattleAchievementIds.Count;
	}

	public static int GetAchieveNum(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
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
		ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_FaBaoChallenge);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return iLBOperationalActivityBase._0024pIe();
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
				int num = gamePlayer._0024tSD(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0;
				int num2 = (gamePlayer._0024Iwd(configDataFaBaoChallengeLevelInfo.LevelDifficulty, num + 1) ? (num + 1) : num);
				SetLocalOpenHighNumber(configDataFaBaoChallengeLevelInfo.LevelDifficulty, num2);
			}
		}
	}

	public static void SetLocalOpenHighNumber(int _1, int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FaBaoChallenge, 0, out var _2);
			if (_2 != GetCurrActivityId())
			{
				gamePlayer._0024zzd(GameFunctionType.GameFunctionType_FaBaoChallenge, 0);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FaBaoChallenge, 0, GetCurrActivityId());
			}
			gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FaBaoChallenge, _1, out var _3);
			if (_3 != _1)
			{
				gamePlayer._0024zzd(GameFunctionType.GameFunctionType_FaBaoChallenge, _1);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FaBaoChallenge, _1, _1);
			}
		}
	}

	public static void RecordDifficult(int _1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024ojD() + "FaBaoChallenge", _1);
		PlayerPrefs.Save();
	}

	public static int GetDifficult()
	{
		return PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024ojD() + "FaBaoChallenge");
	}
}
