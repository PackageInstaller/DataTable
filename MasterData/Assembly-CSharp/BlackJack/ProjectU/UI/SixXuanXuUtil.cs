using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class SixXuanXuUtil
{
	public const string TalismanItemPrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanJiFuItem.prefab";

	public static UIIntent GetMainUITaskIntent()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(SixXuanXuLevelUITask).Name);
		return ((uITaskBase != null) ? (uITaskBase.CurrentIntent as UIIntentReturnable) : null)?.PrevTaskIntent;
	}

	public static ConfigDataSixXuanXuLevelInfo GetLevelConfig(int _1, SixXuanXuLevelType _1)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null)
		{
			return null;
		}
		Dictionary<int, ConfigDataSixXuanXuLevelInfo> allConfigDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuLevelInfo();
		if (allConfigDataSixXuanXuLevelInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuLevelInfo> item in allConfigDataSixXuanXuLevelInfo)
		{
			ConfigDataSixXuanXuLevelInfo value = item.Value;
			if (value != null && value.LevelGroupId == configDataSixXuanXuEntryInfo.LevelGroupId && value.LevelType == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static List<ConfigDataSixXuanXuLevelInfo> GetLayerLevelConfigs(int _1, int _1)
	{
		List<ConfigDataSixXuanXuLevelInfo> list = new List<ConfigDataSixXuanXuLevelInfo>();
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null)
		{
			return list;
		}
		Dictionary<int, ConfigDataSixXuanXuLevelInfo> allConfigDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuLevelInfo();
		if (allConfigDataSixXuanXuLevelInfo == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuLevelInfo> item in allConfigDataSixXuanXuLevelInfo)
		{
			ConfigDataSixXuanXuLevelInfo value = item.Value;
			if (value != null && value.LevelGroupId == configDataSixXuanXuEntryInfo.LevelGroupId && value.Layer == _1)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo, ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo2) => configDataSixXuanXuLevelInfo.ID.CompareTo(configDataSixXuanXuLevelInfo2.ID));
		return list;
	}

	public static bool IsOperationalEntryOpen(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null || _1.ActivityId <= 0 || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		return OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(_1.ActivityId));
	}

	public static bool IsEntryOpen(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!_1.IsResident)
		{
			return IsOperationalEntryOpen(_1);
		}
		return true;
	}

	public static List<ConfigDataSixXuanXuEntryInfo> GetEntryConfigs()
	{
		List<ConfigDataSixXuanXuEntryInfo> list = new List<ConfigDataSixXuanXuEntryInfo>();
		Dictionary<int, ConfigDataSixXuanXuEntryInfo> allConfigDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuEntryInfo();
		if (allConfigDataSixXuanXuEntryInfo == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuEntryInfo> item in allConfigDataSixXuanXuEntryInfo)
		{
			ConfigDataSixXuanXuEntryInfo value = item.Value;
			if (value != null)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo, ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo2) => configDataSixXuanXuEntryInfo.ID.CompareTo(configDataSixXuanXuEntryInfo2.ID));
		return list;
	}

	public static IEnumerable<ConfigDataSixXuanXuLevelInfo> GetAllLevelConfigs(int _1)
	{
		ConfigDataSixXuanXuEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (entryConfig == null)
		{
			yield break;
		}
		Dictionary<int, ConfigDataSixXuanXuLevelInfo> allConfigDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuLevelInfo();
		if (allConfigDataSixXuanXuLevelInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuLevelInfo> item in allConfigDataSixXuanXuLevelInfo)
		{
			ConfigDataSixXuanXuLevelInfo value = item.Value;
			if (value != null && value.LevelGroupId == entryConfig.LevelGroupId)
			{
				yield return value;
			}
		}
	}

	public static int GetMaxLayer(int _1)
	{
		int num = 0;
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(_1))
		{
			num = Math.Max(num, allLevelConfig.Layer);
		}
		return num;
	}

	public static int GetLayerByLevelId(int _1, int _1)
	{
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(_1);
		if (configDataSixXuanXuLevelInfo == null)
		{
			return 0;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuLevelInfo.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId)
		{
			return 0;
		}
		return configDataSixXuanXuLevelInfo.Layer;
	}

	public static int GetDefaultLayer(int _1, int _1)
	{
		int layerByLevelId = GetLayerByLevelId(_1, _1);
		if (layerByLevelId > 0)
		{
			return layerByLevelId;
		}
		bool flag = false;
		int result = 1;
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(_1))
		{
			flag = true;
			result = allLevelConfig.Layer;
			if (!IsLevelLocked(_1, allLevelConfig) && !IsLevelUnlockTimeLocked(_1, allLevelConfig) && !IsLevelCompleted(_1, allLevelConfig.ID))
			{
				return allLevelConfig.Layer;
			}
		}
		if (!flag)
		{
			return 1;
		}
		return result;
	}

	public static bool IsChallengeLevelTimeUnlock(int _1)
	{
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(_1))
		{
			if (IsChallengeLevel(allLevelConfig) && !IsLevelUnlockTimeLocked(_1, allLevelConfig))
			{
				return true;
			}
		}
		return false;
	}

	public static SixXuanXuCompletionInfo GetCompletionInfo(int _1)
	{
		SixXuanXuCompletionInfo sixXuanXuCompletionInfo = new SixXuanXuCompletionInfo();
		bool flag = false;
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(_1))
		{
			if (IsBigLevel(allLevelConfig))
			{
				foreach (SixXuanXuAchievementRewardInfo achievementRewardInfo in GetAchievementRewardInfos(allLevelConfig))
				{
					sixXuanXuCompletionInfo.TotalCount++;
					if (achievementRewardInfo.IsComplete)
					{
						sixXuanXuCompletionInfo.CompletedCount++;
					}
				}
			}
			else if (IsChallengeLevel(allLevelConfig))
			{
				flag = true;
			}
			else
			{
				sixXuanXuCompletionInfo.TotalCount++;
				if (IsLevelCompleted(_1, allLevelConfig.ID))
				{
					sixXuanXuCompletionInfo.CompletedCount++;
				}
			}
		}
		if (flag)
		{
			SixXuanXuCompletionInfo challengeDamageRewardCompletionInfo = GetChallengeDamageRewardCompletionInfo(_1);
			sixXuanXuCompletionInfo.CompletedCount += challengeDamageRewardCompletionInfo.CompletedCount;
			sixXuanXuCompletionInfo.TotalCount += challengeDamageRewardCompletionInfo.TotalCount;
		}
		return sixXuanXuCompletionInfo;
	}

	public static SixXuanXuCompletionInfo GetChallengeDamageRewardCompletionInfo(int _1)
	{
		SixXuanXuCompletionInfo sixXuanXuCompletionInfo = new SixXuanXuCompletionInfo();
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		foreach (ConfigDataSixXuanXuDamageRewardInfo damageRewardConfig in GetDamageRewardConfigs(_1))
		{
			if (damageRewardConfig != null)
			{
				sixXuanXuCompletionInfo.TotalCount++;
				if (entryInfo != null && entryInfo.ClaimedDamageRewardStageIds != null && entryInfo.ClaimedDamageRewardStageIds.Contains(damageRewardConfig.ID))
				{
					sixXuanXuCompletionInfo.CompletedCount++;
				}
			}
		}
		return sixXuanXuCompletionInfo;
	}

	public static bool IsLevelCompleted(int _1, int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo != null && entryInfo.CompletedLevelIds != null)
		{
			return entryInfo.CompletedLevelIds.Contains(_1);
		}
		return false;
	}

	public static bool IsLevelLocked(int _1, ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 == null || _1.PreLevelId <= 0)
		{
			return false;
		}
		return !IsLevelCompleted(_1, _1.PreLevelId);
	}

	public static bool IsLevelUnlockTimeLocked(int _1, ConfigDataSixXuanXuLevelInfo _1)
	{
		if (!TryGetLevelUnlockTime(_1, _1, out var _2) || GameStaticVar.playerContext == null)
		{
			return false;
		}
		return GameStaticVar.playerContext.GetCurrServerTime() < _2;
	}

	public static bool TryGetLevelUnlockTime(int _1, ConfigDataSixXuanXuLevelInfo _1, out DateTime _1)
	{
		_1 = DateTime.MinValue;
		if (_1 == null || _1.UnlockDayAfterActiveStart <= 0)
		{
			return false;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuEntryInfo.IsResident || configDataSixXuanXuEntryInfo.ActivityId <= 0)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(configDataSixXuanXuEntryInfo.ActivityId);
		if (activityInfo == null)
		{
			return false;
		}
		_1 = activityInfo._0024FCe().AddDays(_1.UnlockDayAfterActiveStart);
		return true;
	}

	public static string GetLevelUnlockTimeLockTip(int _1, ConfigDataSixXuanXuLevelInfo _1)
	{
		if (!TryGetLevelUnlockTime(_1, _1, out var _2) || GameStaticVar.playerContext == null)
		{
			return string.Empty;
		}
		TimeSpan timeSpan = _2 - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmBossUnlock2), UIUtility.TimeSpanToString3(timeSpan, "0"));
	}

	public static SixXuanXuEntryInfo GetEntryInfo(int _1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return null;
		}
		IEnumerable<SixXuanXuEntryInfo> enumerable = GameStaticVar.gamePlayer._0024Rwd();
		if (enumerable == null)
		{
			return null;
		}
		foreach (SixXuanXuEntryInfo item in enumerable)
		{
			if (item != null && item.EntryId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static IEnumerable<ConfigDataSixXuanXuTalismanInfo> GetTalismanConfigs(int _1)
	{
		ConfigDataSixXuanXuEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (entryConfig == null)
		{
			yield break;
		}
		Dictionary<int, ConfigDataSixXuanXuTalismanInfo> allConfigDataSixXuanXuTalismanInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanInfo();
		if (allConfigDataSixXuanXuTalismanInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanInfo> item in allConfigDataSixXuanXuTalismanInfo)
		{
			ConfigDataSixXuanXuTalismanInfo value = item.Value;
			if (value != null && !value.IsDeriveTalisman && value.GroupId == entryConfig.TalismanGroupId)
			{
				yield return value;
			}
		}
	}

	public static bool IsTalismanUnlocked(int _1, int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo != null && entryInfo.UnlockedTalismanIds != null)
		{
			return entryInfo.UnlockedTalismanIds.Contains(_1);
		}
		return false;
	}

	public static List<int> GetEquippedTalismanIds(int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo == null || entryInfo.EquippedTalismanIds == null)
		{
			return new List<int>();
		}
		return entryInfo.EquippedTalismanIds;
	}

	public static bool IsTalismanEquipped(int _1, int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo != null && entryInfo.EquippedTalismanIds != null)
		{
			return entryInfo.EquippedTalismanIds.Contains(_1);
		}
		return false;
	}

	private static IEnumerable<ConfigDataSixXuanXuTalismanSlotInfo> EnumerateTalismanSlotConfigs(int _1)
	{
		ConfigDataSixXuanXuEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (entryConfig == null)
		{
			yield break;
		}
		Dictionary<int, ConfigDataSixXuanXuTalismanSlotInfo> allConfigDataSixXuanXuTalismanSlotInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuTalismanSlotInfo();
		if (allConfigDataSixXuanXuTalismanSlotInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuTalismanSlotInfo> item in allConfigDataSixXuanXuTalismanSlotInfo)
		{
			ConfigDataSixXuanXuTalismanSlotInfo value = item.Value;
			if (value != null && value.GroupId == entryConfig.SlotGroupId)
			{
				yield return value;
			}
		}
	}

	private static bool IsTalismanSlotUnlocked(int _1, ConfigDataSixXuanXuTalismanSlotInfo _1)
	{
		if (_1 != null && GameStaticVar.gamePlayer != null)
		{
			return GameStaticVar.gamePlayer._0024RYD(_1, _1.UnlockConditions);
		}
		return false;
	}

	public static void FillTalismanSlotViewDataList(int _1, IList<int> _1, List<SixXuanXuTalismanSlotViewData> _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataSixXuanXuTalismanSlotInfo item in EnumerateTalismanSlotConfigs(_1))
		{
			bool flag = IsTalismanSlotUnlocked(_1, item);
			int num3 = Math.Max(0, item.SlotNum);
			if (flag)
			{
				num2 += num3;
			}
			for (int i = 0; i < num3; i++)
			{
				SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData = null;
				if (num < _1.Count)
				{
					sixXuanXuTalismanSlotViewData = _1.get_Item(num);
				}
				else
				{
					sixXuanXuTalismanSlotViewData = new SixXuanXuTalismanSlotViewData();
					_1.Add(sixXuanXuTalismanSlotViewData);
				}
				sixXuanXuTalismanSlotViewData.TalismanId = 0;
				sixXuanXuTalismanSlotViewData.SlotConfig = item;
				sixXuanXuTalismanSlotViewData.IsSelected = false;
				sixXuanXuTalismanSlotViewData.IsUnlocked = flag;
				num++;
			}
		}
		if (num < _1.Count)
		{
			_1.RemoveRange(num, _1.Count - num);
		}
		_1.Sort((SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData2, SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData3) =>
		{
			if (sixXuanXuTalismanSlotViewData2.IsUnlocked && !sixXuanXuTalismanSlotViewData3.IsUnlocked)
			{
				return -1;
			}
			return (!sixXuanXuTalismanSlotViewData2.IsUnlocked && sixXuanXuTalismanSlotViewData3.IsUnlocked) ? 1 : sixXuanXuTalismanSlotViewData2.SlotConfig.ID.CompareTo(sixXuanXuTalismanSlotViewData3.SlotConfig.ID);
		});
		int num4 = 0;
		int num5 = _1?.Count ?? 0;
		if (num5 > num2)
		{
			Debug.LogErrorFormat("SixXuanXu FillTalismanSlotViewDataList equipped count overflow, entryId:{0}, equippedCount:{1}, unlockedSlotCount:{2}", _1, num5, num2);
		}
		for (int num6 = 0; num6 < _1.Count; num6++)
		{
			if (num4 >= num5)
			{
				break;
			}
			_1.get_Item(num6).TalismanId = _1.get_Item(num4++);
		}
	}

	public static int GetUnlockedSlotCount(int _1)
	{
		int num = 0;
		if (GameStaticVar.gamePlayer == null)
		{
			return num;
		}
		foreach (ConfigDataSixXuanXuTalismanSlotInfo item in EnumerateTalismanSlotConfigs(_1))
		{
			if (item != null && IsTalismanSlotUnlocked(_1, item))
			{
				num += Math.Max(0, item.SlotNum);
			}
		}
		return num;
	}

	public static int GetMaxSlotCount(int _1)
	{
		int num = 0;
		foreach (ConfigDataSixXuanXuTalismanSlotInfo item in EnumerateTalismanSlotConfigs(_1))
		{
			if (item != null)
			{
				num += Math.Max(0, item.SlotNum);
			}
		}
		return num;
	}

	public static List<ConfigDataSixXuanXuDamageRewardInfo> GetDamageRewardConfigs(int _1)
	{
		List<ConfigDataSixXuanXuDamageRewardInfo> list = new List<ConfigDataSixXuanXuDamageRewardInfo>();
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(_1);
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuEntryInfo.DamageRewardGroupId <= 0)
		{
			return list;
		}
		Dictionary<int, ConfigDataSixXuanXuDamageRewardInfo> allConfigDataSixXuanXuDamageRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuDamageRewardInfo();
		if (allConfigDataSixXuanXuDamageRewardInfo == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSixXuanXuDamageRewardInfo> item in allConfigDataSixXuanXuDamageRewardInfo)
		{
			ConfigDataSixXuanXuDamageRewardInfo value = item.Value;
			if (value != null && value.GroupId == configDataSixXuanXuEntryInfo.DamageRewardGroupId)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo, ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo2) => configDataSixXuanXuDamageRewardInfo.StageIndex.CompareTo(configDataSixXuanXuDamageRewardInfo2.StageIndex));
		return list;
	}

	public static bool HasDamageRewardRedPoint(int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo == null || entryInfo.ClaimedDamageRewardStageIds == null)
		{
			return false;
		}
		int bossLevelDamage = GetBossLevelDamage(_1);
		foreach (ConfigDataSixXuanXuDamageRewardInfo damageRewardConfig in GetDamageRewardConfigs(_1))
		{
			if (bossLevelDamage >= damageRewardConfig.NeedDamage && !entryInfo.ClaimedDamageRewardStageIds.Contains(damageRewardConfig.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> GetLimitedMissionIds(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null || _1.ActivityId <= 0)
		{
			return null;
		}
		Dictionary<int, List<int>> allRelatedActivityMissions = ConfigDataLoader.Instance.GetAllRelatedActivityMissions();
		List<int> value = null;
		allRelatedActivityMissions.TryGetValue(_1.ActivityId, out value);
		return value;
	}

	public static bool HasLimitedMission(ConfigDataSixXuanXuEntryInfo _1)
	{
		List<int> limitedMissionIds = GetLimitedMissionIds(_1);
		if (IsOperationalEntryOpen(_1) && limitedMissionIds != null)
		{
			return limitedMissionIds.Count > 0;
		}
		return false;
	}

	public static bool HasMissionRedPoint(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (_1 == null || !HasLimitedMission(_1))
		{
			return false;
		}
		return CommonActivityAchievementUITask.HasRedPoint(GetLimitedMissionIds(_1));
	}

	public static string GetTalismanQualityStateName(Rarity _1)
	{
		return _1 switch
		{
			Rarity.Rarity_N => "N", 
			Rarity.Rarity_R => "R", 
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_SSR => "SSR", 
			Rarity.Rarity_LLR => "LLR", 
			_ => "Normal", 
		};
	}

	public static SixXuanXuLevelRecordInfo GetLevelRecord(int _1, int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo == null || entryInfo.LevelRecords == null)
		{
			return null;
		}
		SixXuanXuLevelRecordInfo value = null;
		entryInfo.LevelRecords.TryGetValue(_1, out value);
		return value;
	}

	public static bool IsChallengeLevel(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_ChallengeSingle)
		{
			return _1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE;
		}
		return true;
	}

	public static bool IsSmallLevel(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null)
		{
			return _1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Small;
		}
		return false;
	}

	public static bool IsBigLevel(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 != null)
		{
			return _1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Big;
		}
		return false;
	}

	public static ConfigDataBattleSceneInfo GetBattleSceneConfig(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
	}

	public static string GetLevelName(ConfigDataSixXuanXuLevelInfo _1)
	{
		ConfigDataBattleSceneInfo battleSceneConfig = GetBattleSceneConfig(_1);
		if (battleSceneConfig == null)
		{
			return string.Empty;
		}
		return ConfigDataUtils._0024kGb(battleSceneConfig.SceneNameStrKey);
	}

	public static string GetWinCondition(ConfigDataSixXuanXuLevelInfo _1)
	{
		ConfigDataBattleSceneInfo battleSceneConfig = GetBattleSceneConfig(_1);
		if (battleSceneConfig == null)
		{
			return string.Empty;
		}
		return ConfigDataUtils._0024kGb(battleSceneConfig.AttackWinDescStrKey);
	}

	public static List<BagItem> GetFirstRewardItems(ConfigDataSixXuanXuLevelInfo _1)
	{
		if (_1 == null || _1.FirstReward <= 0)
		{
			return new List<BagItem>();
		}
		List<BagItem> _2 = null;
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.FirstReward, out _2);
		return _2 ?? new List<BagItem>();
	}

	public static int GetChallengeLevelDamage(int _1, int _1)
	{
		SixXuanXuLevelRecordInfo levelRecord = GetLevelRecord(_1, _1);
		if (levelRecord == null || levelRecord.ChallengeRecord == null)
		{
			return 0;
		}
		return levelRecord.ChallengeRecord.Damage;
	}

	public static int GetBossLevelDamage(int _1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(_1);
		if (entryInfo == null || entryInfo.LastRankScore <= 0)
		{
			return 0;
		}
		return entryInfo.LastRankScore;
	}

	public static bool IsChallengeBattle()
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024Gfd(0);
		return IsChallengeLevel(ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(num));
	}

	public static List<SixXuanXuAchievementRewardInfo> GetAchievementRewardInfos(ConfigDataSixXuanXuLevelInfo _1)
	{
		List<SixXuanXuAchievementRewardInfo> list = new List<SixXuanXuAchievementRewardInfo>();
		ConfigDataBattleSceneInfo battleSceneConfig = GetBattleSceneConfig(_1);
		if (battleSceneConfig == null || battleSceneConfig.BattleAchievementIds == null)
		{
			return list;
		}
		foreach (int battleAchievementId in battleSceneConfig.BattleAchievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchievementId);
			if (configDataBattleAchievementInfo != null && configDataBattleAchievementInfo.Reward > 0)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataBattleAchievementInfo.Reward, out var _2);
				if (_2 != null && _2.Count > 0)
				{
					ConfigDataSixXuanXuAchievementInfo configDataSixXuanXuAchievementInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuAchievementInfo(battleAchievementId);
					list.Add(new SixXuanXuAchievementRewardInfo
					{
						AchievementId = battleAchievementId,
						Title = ((configDataSixXuanXuAchievementInfo != null) ? configDataSixXuanXuAchievementInfo.Name : string.Empty),
						Reward = _2.get_Item(0),
						IsComplete = GameStaticVar.gamePlayer._0024ufd(battleAchievementId)
					});
				}
			}
		}
		return list;
	}
}
