using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class BuddhaUIUtil
{
	public static bool CanOpen(bool p1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int p2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Buddha, out p2))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Buddha);
			}
			return false;
		}
		return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Buddha, p1);
	}

	public static bool IsActivityShowRedPoint(bool p1 = false)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_Buddha);
		if (!OperateActivityUIUtil.IsValidActivity(activityInfo) || !CanOpen(p1: false))
		{
			return false;
		}
		RepeatedField<ActivityParam> operationalActivityParms = activityInfo._0024Fke().OperationalActivityParms;
		int p2 = ((operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P1 : 0);
		if (!p1 && !HaveTodayOpened())
		{
			return true;
		}
		if (IsActivityAchievementPanelShowRedPoint(p2))
		{
			return true;
		}
		return false;
	}

	public static bool IsActivityAchievementPanelShowRedPoint(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null)
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in ((ProjectUPlayerContext)GameManager.Instance.PlayerContext).GamePlayer._0024nyD(MissionType.MissionType_Buddha))
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && configDataBuddhaCityInfo.BuddhaTaskList.Contains(item._0024Hje()) && (item._0024ije() || !configDataMissionInfo.IsClientHide) && item._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static void SetOpenRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
			int p = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
			projectUPlayerContext.GamePlayer._0024bAD(GameFunctionType.GameFunctionType_Buddha, 1);
			projectUPlayerContext.GamePlayer._0024AAD(GameFunctionType.GameFunctionType_Buddha, 1, p);
		}
	}

	public static bool HaveTodayOpened()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		int p = 0;
		int num = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		projectUPlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_Buddha, 1, out p);
		return p >= num;
	}

	public static bool HaveDailyLevel(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null || configDataBuddhaCityInfo.DailyGroups.Count <= 0)
		{
			return false;
		}
		return true;
	}

	public static bool HaveStore(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null || configDataBuddhaCityInfo.StoreID <= 0)
		{
			return false;
		}
		return true;
	}

	public static int GetDailyLevelId(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024gvd(p1);
	}

	public static int GetChallengeGroupId(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataBuddhaLevelGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaLevelGroupInfo())
		{
			if (item.Value.BuddhaId == p1 && item.Value.Type == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static List<ConfigDataBuddhaAffixLevelInfo> GetGroupLevels(int p1, Comparison<ConfigDataBuddhaAffixLevelInfo> p2 = null)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(p1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return null;
		}
		if (p2 == null)
		{
			p2 = BuddhaLevelCompareByPlayerLvlLess;
		}
		List<ConfigDataBuddhaAffixLevelInfo> list = new List<ConfigDataBuddhaAffixLevelInfo>();
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixLevelInfo> levelId2Info in configDataBuddhaLevelGroupInfo.LevelId2Infos)
		{
			list.Add(levelId2Info.Value);
		}
		list.Sort(p2);
		return list;
	}

	public static int GetFirstChanllengeLevelId(int p1)
	{
		List<ConfigDataBuddhaAffixLevelInfo> groupLevels = GetGroupLevels(GetChallengeGroupId(p1));
		if (groupLevels == null || groupLevels.Count < 1)
		{
			return 0;
		}
		return groupLevels.get_Item(0).ID;
	}

	public static int GetLastChanllengeLevelId(int p1)
	{
		List<ConfigDataBuddhaAffixLevelInfo> groupLevels = GetGroupLevels(GetChallengeGroupId(p1));
		if (groupLevels == null || groupLevels.Count < 1)
		{
			return 0;
		}
		return groupLevels.get_Item(groupLevels.Count - 1).ID;
	}

	public static bool isDangerous(int p1, int p2)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p2);
		if (configDataBuddhaCityInfo == null)
		{
			return false;
		}
		return p1 > configDataBuddhaCityInfo.HardScore;
	}

	public static int GetPrevChallengeLevelId(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			return 0;
		}
		List<ConfigDataBuddhaAffixLevelInfo> groupLevels = GetGroupLevels(GetChallengeGroupId(configDataBuddhaAffixLevelInfo.BuddhaId));
		if (groupLevels == null)
		{
			return 0;
		}
		for (int i = 0; i < groupLevels.Count; i++)
		{
			if (groupLevels.get_Item(i).ID == p1 && i > 0)
			{
				return groupLevels.get_Item(i - 1).ID;
			}
		}
		return 0;
	}

	public static int BuddhaLevelCompareByPlayerLvlLess(ConfigDataBuddhaAffixLevelInfo p1, ConfigDataBuddhaAffixLevelInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			return 0;
		}
		return p1.MinLevel - p2.MinLevel;
	}

	public static int GetAffixListScore(int p1, List<int> p2)
	{
		return BuddhaHelper._0024aoB(p1, p2);
	}

	public static bool isEnemyAffix(int p1, int p2)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixInfo == null)
		{
			Debug.LogError($"浮屠城 isEnemyAffix 关卡或者affix 错误 affixid={p2},levelid={p1}");
			return false;
		}
		return configDataBuddhaAffixLevelInfo.EnemyAffixIds.IndexOf(p2) >= 0;
	}

	public static bool IsAffixUnLock(int p1, int p2)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixInfo == null)
		{
			return true;
		}
		BuddhaUnitInfo buddhaUnitInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024qLD(configDataBuddhaAffixLevelInfo.BuddhaId) : null);
		int levelHighestDifficultyScore = GetLevelHighestDifficultyScore(p1);
		if (configDataBuddhaAffixInfo.UnlockScore > 0)
		{
			return levelHighestDifficultyScore >= configDataBuddhaAffixInfo.UnlockScore;
		}
		if (configDataBuddhaAffixInfo.Price > 0)
		{
			return buddhaUnitInfo?.BoughtAffixIds.Contains(p2) ?? false;
		}
		return true;
	}

	public static bool IsAffixPrefix(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			if (item.Value.OwnedAffixIds.Contains(p1))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAffixSuffix(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			if (item.Value.UnlockAffixId == p1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNewUI(int p1)
	{
		ConfigDataBuddhaCityInfo buddhaCityConfig = GetBuddhaCityConfig(p1);
		if (buddhaCityConfig != null && !string.IsNullOrEmpty(buddhaCityConfig.PrefabPath))
		{
			return buddhaCityConfig.AffixEffectGroup > 0;
		}
		return false;
	}

	public static BuddhaUnitInfo GetBuddhaInfo(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataBuddhaAffixLevelInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024qLD(configDataBuddhaAffixLevelInfo.BuddhaId);
	}

	public static ConfigDataBuddhaCityInfo GetBuddhaCityConfig(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
	}

	public static EquipSeparatorType GetBuddhaCityEquipType(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		return ((configDataBuddhaAffixLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId) : null)?.EquipSeparatorType ?? EquipSeparatorType.EquipSeparatorType_Unknow;
	}

	public static int GetLevelHighestDifficultyScore(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataBuddhaAffixLevelInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return 0;
		}
		projectUPlayerContext.GamePlayer._0024qLD(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaAffixLevelInfo.LevelType != BuddhaLevelType.BuddhaLevelType_Challenge)
		{
			return projectUPlayerContext.GamePlayer._0024sLD(p1);
		}
		return projectUPlayerContext.GamePlayer._0024rLD(configDataBuddhaAffixLevelInfo.Group);
	}

	public static int GetLevelRewardHighestScore(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		int num = 0;
		if (configDataBuddhaAffixLevelInfo == null)
		{
			return 0;
		}
		foreach (int scoreRewardId in configDataBuddhaAffixLevelInfo.ScoreRewardIds)
		{
			ConfigDataBuddhaScoreRewardInfo configDataBuddhaScoreRewardInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaScoreRewardInfo(scoreRewardId);
			if (configDataBuddhaScoreRewardInfo != null && num < configDataBuddhaScoreRewardInfo.Score)
			{
				num = configDataBuddhaScoreRewardInfo.Score;
			}
		}
		return num;
	}

	public static ConfigDataItemInfo GetBuddhaSurportItemCnf(int p1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(p1);
		if (configDataBuddhaCityInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataBuddhaCityInfo.BuddhaSupportPointItem);
	}

	public static int GetTotalScore2TotalItemNum(int p1)
	{
		if (p1 <= 0)
		{
			return 0;
		}
		return p1 + 1;
	}

	public static float GetElementHeight(EasyObjectPool p1, string p2)
	{
		PoolInfo poolInfo = ((null != p1) ? p1.GetPoolInfoByName(p2) : null);
		if (poolInfo == null)
		{
			return 0f;
		}
		LayoutElement component = poolInfo.prefab.GetComponent<LayoutElement>();
		RectTransform component2 = poolInfo.prefab.GetComponent<RectTransform>();
		if (!(null != component))
		{
			if (!(null != component2))
			{
				return 0f;
			}
			return component2.rect.height;
		}
		return component.preferredHeight;
	}

	public static float Score2TowerHeight(EasyObjectPool p1, int p2, ConfigDataBuddhaAffixLevelInfo p3)
	{
		if (null == p1 || p2 < 0 || p3 == null)
		{
			return 0f;
		}
		float num = 0f;
		float elementHeight = GetElementHeight(p1, BuddhaUIScoreItem.m_spPart0);
		if (p2 == 0)
		{
			return elementHeight;
		}
		int num2 = ((p2 < p3.ScoreMax) ? p2 : (p2 - 1));
		float num3 = ((p2 < p3.ScoreMax) ? 0f : GetElementHeight(p1, BuddhaUIScoreItem.m_spTopEven));
		num += elementHeight;
		for (int i = 1; i <= num2; i++)
		{
			num += GetElementHeight(p1, (i % 2 == 1) ? BuddhaUIScoreItem.m_spPart1 : BuddhaUIScoreItem.m_spPart2);
		}
		return num + num3;
	}

	public static float Score2Height(EasyObjectPool p1, int p2, ConfigDataBuddhaAffixLevelInfo p3)
	{
		if (null == p1 || p2 < 0 || p3 == null)
		{
			return 0f;
		}
		if (p2 == 0)
		{
			return GetElementHeight(p1, BuddhaUIScoreItem.m_spPart0);
		}
		if (p2 == p3.ScoreMax)
		{
			return GetElementHeight(p1, BuddhaUIScoreItem.m_spTopEven);
		}
		string p4 = ((p2 % 2 == 1) ? BuddhaUIScoreItem.m_spPart1 : BuddhaUIScoreItem.m_spPart2);
		return GetElementHeight(p1, p4);
	}
}
