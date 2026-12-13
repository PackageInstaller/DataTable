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
	public static bool CanOpen(bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Buddha, out _2))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_Buddha);
			}
			return false;
		}
		return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Buddha, _1);
	}

	public static bool IsActivityShowRedPoint(bool _1 = false)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_Buddha);
		if (!OperateActivityUIUtil.IsValidActivity(activityInfo) || !CanOpen(_1: false))
		{
			return false;
		}
		RepeatedField<ActivityParam> operationalActivityParms = activityInfo._0024QIe().OperationalActivityParms;
		int num = ((operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P1 : 0);
		if (!_1 && !HaveTodayOpened())
		{
			return true;
		}
		if (IsActivityAchievementPanelShowRedPoint(num))
		{
			return true;
		}
		return false;
	}

	public static bool IsActivityAchievementPanelShowRedPoint(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return false;
		}
		foreach (ILBGamePlayerProcessingMissionBase item in ((ProjectUPlayerContext)GameManager.Instance.PlayerContext).GamePlayer._0024lxD(MissionType.MissionType_Buddha))
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
			if (configDataMissionInfo != null && configDataBuddhaCityInfo.BuddhaTaskList.Contains(item._0024SHe()) && (item._0024tHe() || !configDataMissionInfo.IsClientHide) && item._0024tHe())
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
			int num = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
			projectUPlayerContext.GamePlayer._0024zzd(GameFunctionType.GameFunctionType_Buddha, 1);
			projectUPlayerContext.GamePlayer._0024Yzd(GameFunctionType.GameFunctionType_Buddha, 1, num);
		}
	}

	public static bool HaveTodayOpened()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		int  = 0;
		int num = ((currServerTime.Hour >= 5) ? currServerTime.DayOfYear : (currServerTime.DayOfYear - 1));
		projectUPlayerContext.GamePlayer._0024Zzd(GameFunctionType.GameFunctionType_Buddha, 1, out );
		return  >= num;
	}

	public static bool HaveDailyLevel(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null || configDataBuddhaCityInfo.DailyGroups.Count <= 0)
		{
			return false;
		}
		return true;
	}

	public static bool HaveStore(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return false;
		}
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null || configDataBuddhaCityInfo.StoreID <= 0)
		{
			return false;
		}
		return true;
	}

	public static int GetDailyLevelId(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024eud(_1);
	}

	public static int GetChallengeGroupId(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataBuddhaLevelGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaLevelGroupInfo())
		{
			if (item.Value.BuddhaId == _1 && item.Value.Type == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public static List<ConfigDataBuddhaAffixLevelInfo> GetGroupLevels(int _1, Comparison<ConfigDataBuddhaAffixLevelInfo> _1 = null)
	{
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
		if (configDataBuddhaLevelGroupInfo == null)
		{
			return null;
		}
		if (_1 == null)
		{
			_1 = BuddhaLevelCompareByPlayerLvlLess;
		}
		List<ConfigDataBuddhaAffixLevelInfo> list = new List<ConfigDataBuddhaAffixLevelInfo>();
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixLevelInfo> levelId2Info in configDataBuddhaLevelGroupInfo.LevelId2Infos)
		{
			list.Add(levelId2Info.Value);
		}
		list.Sort(_1);
		return list;
	}

	public static int GetFirstChanllengeLevelId(int _1)
	{
		List<ConfigDataBuddhaAffixLevelInfo> groupLevels = GetGroupLevels(GetChallengeGroupId(_1));
		if (groupLevels == null || groupLevels.Count < 1)
		{
			return 0;
		}
		return groupLevels.get_Item(0).ID;
	}

	public static int GetLastChanllengeLevelId(int _1)
	{
		List<ConfigDataBuddhaAffixLevelInfo> groupLevels = GetGroupLevels(GetChallengeGroupId(_1));
		if (groupLevels == null || groupLevels.Count < 1)
		{
			return 0;
		}
		return groupLevels.get_Item(groupLevels.Count - 1).ID;
	}

	public static bool isDangerous(int _1, int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return false;
		}
		return _1 > configDataBuddhaCityInfo.HardScore;
	}

	public static int GetPrevChallengeLevelId(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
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
			if (groupLevels.get_Item(i).ID == _1 && i > 0)
			{
				return groupLevels.get_Item(i - 1).ID;
			}
		}
		return 0;
	}

	public static int BuddhaLevelCompareByPlayerLvlLess(ConfigDataBuddhaAffixLevelInfo _1, ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return 0;
		}
		return _1.MinLevel - _1.MinLevel;
	}

	public static int GetAffixListScore(int _1, List<int> _1)
	{
		return BuddhaHelper._0024RnB(_1, _1);
	}

	public static bool isEnemyAffix(int _1, int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixInfo == null)
		{
			Debug.LogError($"浮屠城 isEnemyAffix 关卡或者affix 错误 affixid={_1},levelid={_1}");
			return false;
		}
		return configDataBuddhaAffixLevelInfo.EnemyAffixIds.IndexOf(_1) >= 0;
	}

	public static bool IsAffixUnLock(int _1, int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixInfo == null)
		{
			return true;
		}
		BuddhaUnitInfo buddhaUnitInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oKD(configDataBuddhaAffixLevelInfo.BuddhaId) : null);
		int levelHighestDifficultyScore = GetLevelHighestDifficultyScore(_1);
		if (configDataBuddhaAffixInfo.UnlockScore > 0)
		{
			return levelHighestDifficultyScore >= configDataBuddhaAffixInfo.UnlockScore;
		}
		if (configDataBuddhaAffixInfo.Price > 0)
		{
			return buddhaUnitInfo?.BoughtAffixIds.Contains(_1) ?? false;
		}
		return true;
	}

	public static bool IsAffixPrefix(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			if (item.Value.OwnedAffixIds.Contains(_1))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAffixSuffix(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			if (item.Value.UnlockAffixId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNewUI(int _1)
	{
		ConfigDataBuddhaCityInfo buddhaCityConfig = GetBuddhaCityConfig(_1);
		if (buddhaCityConfig != null && !string.IsNullOrEmpty(buddhaCityConfig.PrefabPath))
		{
			return buddhaCityConfig.AffixEffectGroup > 0;
		}
		return false;
	}

	public static BuddhaUnitInfo GetBuddhaInfo(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataBuddhaAffixLevelInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024oKD(configDataBuddhaAffixLevelInfo.BuddhaId);
	}

	public static ConfigDataBuddhaCityInfo GetBuddhaCityConfig(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (configDataBuddhaAffixLevelInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId);
	}

	public static EquipSeparatorType GetBuddhaCityEquipType(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		return ((configDataBuddhaAffixLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(configDataBuddhaAffixLevelInfo.BuddhaId) : null)?.EquipSeparatorType ?? EquipSeparatorType.EquipSeparatorType_Unknow;
	}

	public static int GetLevelHighestDifficultyScore(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataBuddhaAffixLevelInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return 0;
		}
		projectUPlayerContext.GamePlayer._0024oKD(configDataBuddhaAffixLevelInfo.BuddhaId);
		if (configDataBuddhaAffixLevelInfo.LevelType != BuddhaLevelType.BuddhaLevelType_Challenge)
		{
			return projectUPlayerContext.GamePlayer._0024qKD(_1);
		}
		return projectUPlayerContext.GamePlayer._0024pKD(configDataBuddhaAffixLevelInfo.Group);
	}

	public static int GetLevelRewardHighestScore(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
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

	public static ConfigDataItemInfo GetBuddhaSurportItemCnf(int _1)
	{
		ConfigDataBuddhaCityInfo configDataBuddhaCityInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaCityInfo(_1);
		if (configDataBuddhaCityInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataBuddhaCityInfo.BuddhaSupportPointItem);
	}

	public static int GetTotalScore2TotalItemNum(int _1)
	{
		if (_1 <= 0)
		{
			return 0;
		}
		return _1 + 1;
	}

	public static float GetElementHeight(EasyObjectPool _1, string _1)
	{
		PoolInfo poolInfo = ((null != _1) ? _1.GetPoolInfoByName(_1) : null);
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

	public static float Score2TowerHeight(EasyObjectPool _1, int _1, ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (null == _1 || _1 < 0 || _1 == null)
		{
			return 0f;
		}
		float num = 0f;
		float elementHeight = GetElementHeight(_1, BuddhaUIScoreItem.m_spPart0);
		if (_1 == 0)
		{
			return elementHeight;
		}
		int num2 = ((_1 < _1.ScoreMax) ? _1 : (_1 - 1));
		float num3 = ((_1 < _1.ScoreMax) ? 0f : GetElementHeight(_1, BuddhaUIScoreItem.m_spTopEven));
		num += elementHeight;
		for (int i = 1; i <= num2; i++)
		{
			num += GetElementHeight(_1, (i % 2 == 1) ? BuddhaUIScoreItem.m_spPart1 : BuddhaUIScoreItem.m_spPart2);
		}
		return num + num3;
	}

	public static float Score2Height(EasyObjectPool _1, int _1, ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (null == _1 || _1 < 0 || _1 == null)
		{
			return 0f;
		}
		if (_1 == 0)
		{
			return GetElementHeight(_1, BuddhaUIScoreItem.m_spPart0);
		}
		if (_1 == _1.ScoreMax)
		{
			return GetElementHeight(_1, BuddhaUIScoreItem.m_spTopEven);
		}
		string text = ((_1 % 2 == 1) ? BuddhaUIScoreItem.m_spPart1 : BuddhaUIScoreItem.m_spPart2);
		return GetElementHeight(_1, text);
	}
}
