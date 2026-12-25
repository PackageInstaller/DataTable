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

	public static ConfigDataSixXuanXuLevelInfo GetLevelConfig(int p1, SixXuanXuLevelType p2)
	{
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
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
			if (value != null && value.LevelGroupId == configDataSixXuanXuEntryInfo.LevelGroupId && value.LevelType == p2)
			{
				return value;
			}
		}
		return null;
	}

	public static List<ConfigDataSixXuanXuLevelInfo> GetLayerLevelConfigs(int p1, int p2)
	{
		List<ConfigDataSixXuanXuLevelInfo> list = new List<ConfigDataSixXuanXuLevelInfo>();
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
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
			if (value != null && value.LevelGroupId == configDataSixXuanXuEntryInfo.LevelGroupId && value.Layer == p2)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo, ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo2) => configDataSixXuanXuLevelInfo.ID.CompareTo(configDataSixXuanXuLevelInfo2.ID));
		return list;
	}

	public static bool IsOperationalEntryOpen(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 == null || p1.ActivityId <= 0 || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		return OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(p1.ActivityId));
	}

	public static bool IsEntryOpen(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (!p1.IsResident)
		{
			return IsOperationalEntryOpen(p1);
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
		list.Sort((ConfigDataSixXuanXuEntryInfo p1, ConfigDataSixXuanXuEntryInfo p2) => p1.ID.CompareTo(p2.ID));
		return list;
	}

	public static IEnumerable<ConfigDataSixXuanXuLevelInfo> GetAllLevelConfigs(int p1)
	{
		ConfigDataSixXuanXuEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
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

	public static int GetMaxLayer(int p1)
	{
		int num = 0;
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(p1))
		{
			num = Math.Max(num, allLevelConfig.Layer);
		}
		return num;
	}

	public static int GetLayerByLevelId(int p1, int p2)
	{
		ConfigDataSixXuanXuLevelInfo configDataSixXuanXuLevelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p2);
		if (configDataSixXuanXuLevelInfo == null)
		{
			return 0;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuLevelInfo.LevelGroupId != configDataSixXuanXuEntryInfo.LevelGroupId)
		{
			return 0;
		}
		return configDataSixXuanXuLevelInfo.Layer;
	}

	public static int GetDefaultLayer(int p1, int p2)
	{
		int layerByLevelId = GetLayerByLevelId(p1, p2);
		if (layerByLevelId > 0)
		{
			return layerByLevelId;
		}
		bool flag = false;
		int result = 1;
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(p1))
		{
			flag = true;
			result = allLevelConfig.Layer;
			if (!IsLevelLocked(p1, allLevelConfig) && !IsLevelUnlockTimeLocked(p1, allLevelConfig) && !IsLevelCompleted(p1, allLevelConfig.ID))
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

	public static bool IsChallengeLevelTimeUnlock(int p1)
	{
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(p1))
		{
			if (IsChallengeLevel(allLevelConfig) && !IsLevelUnlockTimeLocked(p1, allLevelConfig))
			{
				return true;
			}
		}
		return false;
	}

	public static SixXuanXuCompletionInfo GetCompletionInfo(int p1)
	{
		SixXuanXuCompletionInfo sixXuanXuCompletionInfo = new SixXuanXuCompletionInfo();
		bool flag = false;
		foreach (ConfigDataSixXuanXuLevelInfo allLevelConfig in GetAllLevelConfigs(p1))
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
				if (IsLevelCompleted(p1, allLevelConfig.ID))
				{
					sixXuanXuCompletionInfo.CompletedCount++;
				}
			}
		}
		if (flag)
		{
			SixXuanXuCompletionInfo challengeDamageRewardCompletionInfo = GetChallengeDamageRewardCompletionInfo(p1);
			sixXuanXuCompletionInfo.CompletedCount += challengeDamageRewardCompletionInfo.CompletedCount;
			sixXuanXuCompletionInfo.TotalCount += challengeDamageRewardCompletionInfo.TotalCount;
		}
		return sixXuanXuCompletionInfo;
	}

	public static SixXuanXuCompletionInfo GetChallengeDamageRewardCompletionInfo(int p1)
	{
		SixXuanXuCompletionInfo sixXuanXuCompletionInfo = new SixXuanXuCompletionInfo();
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		foreach (ConfigDataSixXuanXuDamageRewardInfo damageRewardConfig in GetDamageRewardConfigs(p1))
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

	public static bool IsLevelCompleted(int p1, int p2)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		if (entryInfo != null && entryInfo.CompletedLevelIds != null)
		{
			return entryInfo.CompletedLevelIds.Contains(p2);
		}
		return false;
	}

	public static bool IsLevelLocked(int p1, ConfigDataSixXuanXuLevelInfo p2)
	{
		if (p2 == null || p2.PreLevelId <= 0)
		{
			return false;
		}
		return !IsLevelCompleted(p1, p2.PreLevelId);
	}

	public static bool IsLevelUnlockTimeLocked(int p1, ConfigDataSixXuanXuLevelInfo p2)
	{
		if (!TryGetLevelUnlockTime(p1, p2, out var p3) || GameStaticVar.playerContext == null)
		{
			return false;
		}
		return GameStaticVar.playerContext.GetCurrServerTime() < p3;
	}

	public static bool TryGetLevelUnlockTime(int p1, ConfigDataSixXuanXuLevelInfo p2, out DateTime p3)
	{
		p3 = DateTime.MinValue;
		if (p2 == null || p2.UnlockDayAfterActiveStart <= 0)
		{
			return false;
		}
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
		if (configDataSixXuanXuEntryInfo == null || configDataSixXuanXuEntryInfo.IsResident || configDataSixXuanXuEntryInfo.ActivityId <= 0)
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(configDataSixXuanXuEntryInfo.ActivityId);
		if (activityInfo == null)
		{
			return false;
		}
		p3 = activityInfo._0024Gke().AddDays(p2.UnlockDayAfterActiveStart);
		return true;
	}

	public static string GetLevelUnlockTimeLockTip(int p1, ConfigDataSixXuanXuLevelInfo p2)
	{
		if (!TryGetLevelUnlockTime(p1, p2, out var p3) || GameStaticVar.playerContext == null)
		{
			return string.Empty;
		}
		TimeSpan timeSpan = p3 - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock2), UIUtility.TimeSpanToString3(timeSpan, "0"));
	}

	public static SixXuanXuEntryInfo GetEntryInfo(int p1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return null;
		}
		IEnumerable<SixXuanXuEntryInfo> enumerable = GameStaticVar.gamePlayer._0024DcD();
		if (enumerable == null)
		{
			return null;
		}
		foreach (SixXuanXuEntryInfo item in enumerable)
		{
			if (item != null && item.EntryId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public static IEnumerable<ConfigDataSixXuanXuTalismanInfo> GetTalismanConfigs(int p1)
	{
		ConfigDataSixXuanXuEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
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

	public static bool IsTalismanUnlocked(int p1, int p2)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		if (entryInfo != null && entryInfo.UnlockedTalismanIds != null)
		{
			return entryInfo.UnlockedTalismanIds.Contains(p2);
		}
		return false;
	}

	public static List<int> GetEquippedTalismanIds(int p1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		if (entryInfo == null || entryInfo.EquippedTalismanIds == null)
		{
			return new List<int>();
		}
		return entryInfo.EquippedTalismanIds;
	}

	public static bool IsTalismanEquipped(int p1, int p2)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		if (entryInfo != null && entryInfo.EquippedTalismanIds != null)
		{
			return entryInfo.EquippedTalismanIds.Contains(p2);
		}
		return false;
	}

	private static IEnumerable<ConfigDataSixXuanXuTalismanSlotInfo> EnumerateTalismanSlotConfigs(int p1)
	{
		ConfigDataSixXuanXuEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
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

	private static bool IsTalismanSlotUnlocked(int p1, ConfigDataSixXuanXuTalismanSlotInfo p2)
	{
		if (p2 != null && GameStaticVar.gamePlayer != null)
		{
			return GameStaticVar.gamePlayer._0024yfe(p1, p2.UnlockConditions);
		}
		return false;
	}

	public static void FillTalismanSlotViewDataList(int p1, IList<int> p2, List<SixXuanXuTalismanSlotViewData> p3)
	{
		if (p3 == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataSixXuanXuTalismanSlotInfo item in EnumerateTalismanSlotConfigs(p1))
		{
			bool flag = IsTalismanSlotUnlocked(p1, item);
			int num3 = Math.Max(0, item.SlotNum);
			if (flag)
			{
				num2 += num3;
			}
			for (int i = 0; i < num3; i++)
			{
				SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData = null;
				if (num < p3.Count)
				{
					sixXuanXuTalismanSlotViewData = p3.get_Item(num);
				}
				else
				{
					sixXuanXuTalismanSlotViewData = new SixXuanXuTalismanSlotViewData();
					p3.Add(sixXuanXuTalismanSlotViewData);
				}
				sixXuanXuTalismanSlotViewData.TalismanId = 0;
				sixXuanXuTalismanSlotViewData.SlotConfig = item;
				sixXuanXuTalismanSlotViewData.IsSelected = false;
				sixXuanXuTalismanSlotViewData.IsUnlocked = flag;
				num++;
			}
		}
		if (num < p3.Count)
		{
			p3.RemoveRange(num, p3.Count - num);
		}
		p3.Sort((SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData2, SixXuanXuTalismanSlotViewData sixXuanXuTalismanSlotViewData3) =>
		{
			if (sixXuanXuTalismanSlotViewData2.IsUnlocked && !sixXuanXuTalismanSlotViewData3.IsUnlocked)
			{
				return -1;
			}
			return (!sixXuanXuTalismanSlotViewData2.IsUnlocked && sixXuanXuTalismanSlotViewData3.IsUnlocked) ? 1 : sixXuanXuTalismanSlotViewData2.SlotConfig.ID.CompareTo(sixXuanXuTalismanSlotViewData3.SlotConfig.ID);
		});
		int num4 = 0;
		int num5 = p2?.Count ?? 0;
		if (num5 > num2)
		{
			Debug.LogErrorFormat("SixXuanXu FillTalismanSlotViewDataList equipped count overflow, entryId:{0}, equippedCount:{1}, unlockedSlotCount:{2}", p1, num5, num2);
		}
		for (int num6 = 0; num6 < p3.Count; num6++)
		{
			if (num4 >= num5)
			{
				break;
			}
			p3.get_Item(num6).TalismanId = p2.get_Item(num4++);
		}
	}

	public static int GetUnlockedSlotCount(int p1)
	{
		int num = 0;
		if (GameStaticVar.gamePlayer == null)
		{
			return num;
		}
		foreach (ConfigDataSixXuanXuTalismanSlotInfo item in EnumerateTalismanSlotConfigs(p1))
		{
			if (item != null && IsTalismanSlotUnlocked(p1, item))
			{
				num += Math.Max(0, item.SlotNum);
			}
		}
		return num;
	}

	public static int GetMaxSlotCount(int p1)
	{
		int num = 0;
		foreach (ConfigDataSixXuanXuTalismanSlotInfo item in EnumerateTalismanSlotConfigs(p1))
		{
			if (item != null)
			{
				num += Math.Max(0, item.SlotNum);
			}
		}
		return num;
	}

	public static List<ConfigDataSixXuanXuDamageRewardInfo> GetDamageRewardConfigs(int p1)
	{
		List<ConfigDataSixXuanXuDamageRewardInfo> list = new List<ConfigDataSixXuanXuDamageRewardInfo>();
		ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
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

	public static bool HasDamageRewardRedPoint(int p1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		if (entryInfo == null || entryInfo.ClaimedDamageRewardStageIds == null)
		{
			return false;
		}
		int bossLevelDamage = GetBossLevelDamage(p1);
		foreach (ConfigDataSixXuanXuDamageRewardInfo damageRewardConfig in GetDamageRewardConfigs(p1))
		{
			if (bossLevelDamage >= damageRewardConfig.NeedDamage && !entryInfo.ClaimedDamageRewardStageIds.Contains(damageRewardConfig.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> GetLimitedMissionIds(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 == null || p1.ActivityId <= 0)
		{
			return null;
		}
		Dictionary<int, List<int>> allRelatedActivityMissions = ConfigDataLoader.Instance.GetAllRelatedActivityMissions();
		List<int> value = null;
		allRelatedActivityMissions.TryGetValue(p1.ActivityId, out value);
		return value;
	}

	public static bool HasLimitedMission(ConfigDataSixXuanXuEntryInfo p1)
	{
		List<int> limitedMissionIds = GetLimitedMissionIds(p1);
		if (IsOperationalEntryOpen(p1) && limitedMissionIds != null)
		{
			return limitedMissionIds.Count > 0;
		}
		return false;
	}

	public static bool HasMissionRedPoint(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (p1 == null || !HasLimitedMission(p1))
		{
			return false;
		}
		return CommonActivityAchievementUITask.HasRedPoint(GetLimitedMissionIds(p1));
	}

	public static string GetTalismanQualityStateName(Rarity p1)
	{
		return p1 switch
		{
			Rarity.Rarity_N => "N", 
			Rarity.Rarity_R => "R", 
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_SSR => "SSR", 
			Rarity.Rarity_LLR => "LLR", 
			_ => "Normal", 
		};
	}

	public static SixXuanXuLevelRecordInfo GetLevelRecord(int p1, int p2)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
		if (entryInfo == null || entryInfo.LevelRecords == null)
		{
			return null;
		}
		SixXuanXuLevelRecordInfo value = null;
		entryInfo.LevelRecords.TryGetValue(p2, out value);
		return value;
	}

	public static bool IsChallengeLevel(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.LevelType != SixXuanXuLevelType.SixXuanXuLevelType_ChallengeSingle)
		{
			return p1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE;
		}
		return true;
	}

	public static bool IsSmallLevel(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 != null)
		{
			return p1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Small;
		}
		return false;
	}

	public static bool IsBigLevel(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 != null)
		{
			return p1.LevelType == SixXuanXuLevelType.SixXuanXuLevelType_Big;
		}
		return false;
	}

	public static ConfigDataBattleSceneInfo GetBattleSceneConfig(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId);
	}

	public static string GetLevelName(ConfigDataSixXuanXuLevelInfo p1)
	{
		ConfigDataBattleSceneInfo battleSceneConfig = GetBattleSceneConfig(p1);
		if (battleSceneConfig == null)
		{
			return string.Empty;
		}
		return ConfigDataUtils._0024Shb(battleSceneConfig.SceneNameStrKey);
	}

	public static string GetWinCondition(ConfigDataSixXuanXuLevelInfo p1)
	{
		ConfigDataBattleSceneInfo battleSceneConfig = GetBattleSceneConfig(p1);
		if (battleSceneConfig == null)
		{
			return string.Empty;
		}
		return ConfigDataUtils._0024Shb(battleSceneConfig.AttackWinDescStrKey);
	}

	public static List<BagItem> GetFirstRewardItems(ConfigDataSixXuanXuLevelInfo p1)
	{
		if (p1 == null || p1.FirstReward <= 0)
		{
			return new List<BagItem>();
		}
		List<BagItem> p2 = null;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.FirstReward, out p2);
		return p2 ?? new List<BagItem>();
	}

	public static int GetChallengeLevelDamage(int p1, int p2)
	{
		SixXuanXuLevelRecordInfo levelRecord = GetLevelRecord(p1, p2);
		if (levelRecord == null || levelRecord.ChallengeRecord == null)
		{
			return 0;
		}
		return levelRecord.ChallengeRecord.Damage;
	}

	public static int GetBossLevelDamage(int p1)
	{
		SixXuanXuEntryInfo entryInfo = GetEntryInfo(p1);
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
		int p = GameStaticVar.gamePlayer._0024KKd(0);
		return IsChallengeLevel(ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(p));
	}

	public static List<SixXuanXuAchievementRewardInfo> GetAchievementRewardInfos(ConfigDataSixXuanXuLevelInfo p1)
	{
		List<SixXuanXuAchievementRewardInfo> list = new List<SixXuanXuAchievementRewardInfo>();
		ConfigDataBattleSceneInfo battleSceneConfig = GetBattleSceneConfig(p1);
		if (battleSceneConfig == null || battleSceneConfig.BattleAchievementIds == null)
		{
			return list;
		}
		foreach (int battleAchievementId in battleSceneConfig.BattleAchievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(battleAchievementId);
			if (configDataBattleAchievementInfo != null && configDataBattleAchievementInfo.Reward > 0)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataBattleAchievementInfo.Reward, out var p2);
				if (p2 != null && p2.Count > 0)
				{
					ConfigDataSixXuanXuAchievementInfo configDataSixXuanXuAchievementInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuAchievementInfo(battleAchievementId);
					list.Add(new SixXuanXuAchievementRewardInfo
					{
						AchievementId = battleAchievementId,
						Title = ((configDataSixXuanXuAchievementInfo != null) ? configDataSixXuanXuAchievementInfo.Name : string.Empty),
						Reward = p2.get_Item(0),
						IsComplete = GameStaticVar.gamePlayer._0024yKd(battleAchievementId)
					});
				}
			}
		}
		return list;
	}
}
