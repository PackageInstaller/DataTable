using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CloudGalleryHelper
{
	public static ConfigDataCloudGalleryDifficultyInfo GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType p1)
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return null;
		}
		try
		{
			ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(num.Value);
			for (int i = 0; i < configDataCloudGalleryEntryInfo.DifficultyIdList.Count; i++)
			{
				int p2 = configDataCloudGalleryEntryInfo.DifficultyIdList.get_Item(i);
				ConfigDataCloudGalleryDifficultyInfo configDataCloudGalleryDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryDifficultyInfo(p2);
				if (configDataCloudGalleryDifficultyInfo.Difficulty == p1)
				{
					return configDataCloudGalleryDifficultyInfo;
				}
			}
			return null;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}

	public static int? CurrentEntryId()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_CloudGallery).FirstOrDefault();
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		int num = iLBOperationalActivityBase._0024eke();
		foreach (KeyValuePair<int, ConfigDataCloudGalleryEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCloudGalleryEntryInfo())
		{
			if (item.Value.ActivityId == num)
			{
				return item.Key;
			}
		}
		return null;
	}

	public static ConfigDataCloudGalleryEntryInfo GetEntryInfo()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			Debug.LogError("活动不存在");
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(num.Value);
	}

	public static bool HasActiveLevelList()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return false;
		}
		int p;
		return GameStaticVar.gamePlayer._0024SqD(num.Value, out p);
	}

	public static bool IsFormationBonusMax()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return true;
		}
		ConfigDataCloudGalleryEntryInfo configDataCloudGalleryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryEntryInfo(num.Value);
		int num2 = 0;
		int scoreUpCharacterAddition = configDataCloudGalleryEntryInfo.ScoreUpCharacterAddition;
		int scoreAdditionLimit = configDataCloudGalleryEntryInfo.ScoreAdditionLimit;
		foreach (int item in BattleStaticVar.mainBattle._0024tyC(BattleStaticVar.hostTeamControllerId))
		{
			if (IsBonusActor(item))
			{
				num2 += scoreUpCharacterAddition;
			}
		}
		return num2 >= scoreAdditionLimit;
	}

	public static bool IsBonusActor(int p1)
	{
		return GetEntryInfo().ScoreUpCharacterIdList.Contains(p1);
	}

	public static int ActorLeftUseCount(int p1)
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = GetEntryInfo();
		return entryInfo.CharacterUseCountLimit - GameStaticVar.gamePlayer._0024jwd(entryInfo.ID, p1);
	}

	public static bool IsRewardReceived(int p1)
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = GetEntryInfo();
		if (entryInfo == null)
		{
			return false;
		}
		if (!entryInfo.ScoreRewardIdList.Contains(p1))
		{
			return false;
		}
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024Hwd(entryInfo.ID, out p2))
		{
			return false;
		}
		return entryInfo.ScoreRewardIdList.IndexOf(p1) <= entryInfo.ScoreRewardIdList.IndexOf(p2);
	}

	public static bool CanGetReward(int p1)
	{
		if (IsRewardReceived(p1))
		{
			return false;
		}
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(p1);
		if (configDataCloudGalleryScoreRewardInfo == null)
		{
			return false;
		}
		int num = CurrentTotalScore();
		if (configDataCloudGalleryScoreRewardInfo.Score > num)
		{
			return false;
		}
		if (HasPassedHardMode())
		{
			return true;
		}
		int p2 = FirstRewardIdAfterPassHardMode();
		ConfigDataCloudGalleryScoreRewardInfo configDataCloudGalleryScoreRewardInfo2 = ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(p2);
		if (configDataCloudGalleryScoreRewardInfo2 == null)
		{
			return true;
		}
		return configDataCloudGalleryScoreRewardInfo.Score < configDataCloudGalleryScoreRewardInfo2.Score;
	}

	public static int CurrentTotalScore()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024iwd(num.Value);
	}

	public static int GetPlayerTotalBonusActorCount()
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = GetEntryInfo();
		int num = 0;
		foreach (int scoreUpCharacterId in entryInfo.ScoreUpCharacterIdList)
		{
			if (GameStaticVar.gamePlayer._0024snD(scoreUpCharacterId) != null)
			{
				num++;
			}
		}
		return num;
	}

	public static bool HasPassedHardMode()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024Iwd(num.Value, GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard).ID);
	}

	public static int FirstRewardIdAfterPassHardMode()
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = GetEntryInfo();
		if (entryInfo == null)
		{
			return 0;
		}
		try
		{
			ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo = GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard);
			foreach (int scoreRewardId in entryInfo.ScoreRewardIdList)
			{
				foreach (CloudGalleryCondInfo unlockCondition in ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(scoreRewardId).UnlockConditions)
				{
					if (unlockCondition.CondType == CloudGalleryConditionType.CloudGalleryConditionType_CompleteDifficultyRound && unlockCondition.P1 == currentActivityDifficultyInfo.ID)
					{
						return scoreRewardId;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return 0;
		}
		return 0;
	}

	public static int CurrentCanStartLevelId()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return 0;
		}
		int p = 0;
		GameStaticVar.gamePlayer._0024SqD(num.Value, out p);
		return p;
	}

	public static int CurrentCanStartLevelIndex()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return 0;
		}
		int p = 0;
		GameStaticVar.gamePlayer._0024SqD(num.Value, out p);
		IEnumerable<CloudGalleryLevelInfo> enumerable = GameStaticVar.gamePlayer._0024hwd(num.Value);
		int num2 = 0;
		foreach (CloudGalleryLevelInfo item in enumerable)
		{
			if (item.LevelId == p)
			{
				return num2;
			}
			num2++;
		}
		return 0;
	}

	public static int CurrentLevelListTotalScore()
	{
		int? num = CurrentEntryId();
		if (!num.HasValue)
		{
			return 0;
		}
		int num2 = 0;
		foreach (CloudGalleryLevelInfo item in GameStaticVar.gamePlayer._0024hwd(num.Value))
		{
			num2 += item.ObtainedScore;
		}
		return num2;
	}

	public static int CurrentScoreRewardIndex()
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = GetEntryInfo();
		int num = CurrentTotalScore();
		if (entryInfo == null)
		{
			return 0;
		}
		int result = 0;
		for (int i = 0; i < entryInfo.ScoreRewardIdList.Count; i++)
		{
			int p = entryInfo.ScoreRewardIdList.get_Item(i);
			if (ConfigDataLoader.Instance.GetConfigDataCloudGalleryScoreRewardInfo(p).Score > num)
			{
				break;
			}
			result = i;
		}
		return result;
	}

	public static int GetEntryIdByDifficultyId(int p1)
	{
		foreach (ConfigDataCloudGalleryEntryInfo value in ConfigDataLoader.Instance.GetAllConfigDataCloudGalleryEntryInfo().Values)
		{
			if (value.DifficultyIdList.Contains(p1))
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static bool IsCurrentDifficultyHard()
	{
		ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo = GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard);
		int item = CurrentCanStartLevelId();
		return currentActivityDifficultyInfo.LevelIdList.Contains(item);
	}

	public static bool IsCloudGalleryOpen(bool p1)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CloudGallery, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CloudGallery);
			}
			return false;
		}
		return true;
	}

	public static bool HasAnyRewardCanReceive()
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = GetEntryInfo();
		if (entryInfo == null)
		{
			return false;
		}
		foreach (int scoreRewardId in entryInfo.ScoreRewardIdList)
		{
			if (CanGetReward(scoreRewardId))
			{
				return true;
			}
		}
		return false;
	}
}
