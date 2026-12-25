using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ConfigData;

public static class ConfigDataExtensions
{
	private static Dictionary<int, ConfigDataCharacterShowInfo> m_skinId2CharacterShowInfo;

	public static int GetAngerSkillIdByAngerSlotIdAndPoint(this IConfigDataLoader p1, int p2, int p3)
	{
		return p1.GetConfigDataSkillAngerSlotInfo(p2).AngerSkillIds.get_Item(p3);
	}

	public static bool CheckSkillIsRange(this IConfigDataLoader p1, int p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = p1.GetConfigDataSkillInfo(p2);
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet).SkillGroupList.ContainsForSkillGroup(SkillGroup.SkillGroup_Range);
	}

	public static bool CheckSkillIsMelee(this IConfigDataLoader p1, int p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = p1.GetConfigDataSkillInfo(p2);
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet).SkillGroupList.ContainsForSkillGroup(SkillGroup.SkillGroup_Melee);
	}

	public static bool ContainsForSkillGroup(this List<SkillGroup> p1, SkillGroup p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (SkillGroup item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataInnerPowerUnitInfo GetInnerInfo(this IConfigDataLoader p1, int p2, InnerPowerBranch p3, int p4)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = p1.GetConfigDataInnerPowerInfo(p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p3))
		{
			return null;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(p3);
		if (p4 < 1 || list.Count < p4)
		{
			return null;
		}
		return list.get_Item(p4 - 1);
	}

	public static ConfigDataInnerPowerUnitInfo GetInnerInfoByCharLev(this IConfigDataLoader p1, int p2, InnerPowerBranch p3, int p4)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = p1.GetConfigDataInnerPowerInfo(p2);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p3))
		{
			return null;
		}
		foreach (ConfigDataInnerPowerUnitInfo item in configDataInnerPowerInfo.Branch2Units.get_Item(p3))
		{
			if (item.NeedCharLevel == p4)
			{
				return item;
			}
		}
		return null;
	}

	public static ConfigDataSoulRarityInfo GetRarityInfo(this IConfigDataLoader p1, Rarity p2)
	{
		foreach (KeyValuePair<int, ConfigDataSoulRarityInfo> item in p1.GetAllConfigDataSoulRarityInfo())
		{
			if (item.Value.Rarity == p2)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static int GetSoulReachableLevel(this IConfigDataLoader p1, int p2)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSoulLevelInfo> item in p1.GetAllConfigDataSoulLevelInfo())
		{
			if (item.Value.NeedPlayerLevel <= p2 && item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static ConfigDataSoulTypeInfo GetSoulTypeInfo(this IConfigDataLoader p1, SoulStoneType p2)
	{
		foreach (KeyValuePair<int, ConfigDataSoulTypeInfo> item in p1.GetAllConfigDataSoulTypeInfo())
		{
			if (p2 == item.Value.Type)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static ConfigDataCharacterShowInfo GetCharacterShowInfoByHeadSkinId(this IConfigDataLoader p1, int p2)
	{
		if (m_skinId2CharacterShowInfo == null)
		{
			Dictionary<int, ConfigDataCharacterShowInfo> allConfigDataCharacterShowInfo = p1.GetAllConfigDataCharacterShowInfo();
			m_skinId2CharacterShowInfo = new Dictionary<int, ConfigDataCharacterShowInfo>(Enumerable.Count(allConfigDataCharacterShowInfo));
			foreach (KeyValuePair<int, ConfigDataCharacterShowInfo> item in allConfigDataCharacterShowInfo)
			{
				m_skinId2CharacterShowInfo.set_Item(item.Value.SkinId, item.Value);
			}
		}
		if (m_skinId2CharacterShowInfo.ContainsKey(p2))
		{
			return m_skinId2CharacterShowInfo.get_Item(p2);
		}
		return null;
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_skinId2CharacterShowInfo = null;
	}

	public static ItemInfo Copy(this ItemInfo p1)
	{
		return new ItemInfo
		{
			ItemType = p1.ItemType,
			ItemId = p1.ItemId,
			Count = p1.Count
		};
	}

	public static string ToString(this ItemInfo p1, char p2 = ',')
	{
		return "Type:" + p1.ItemType.ToString() + p2 + "ID:" + p1.ItemId + p2 + "Count:" + p1.Count;
	}

	public static void InitBufCategorySetMatchCache(this ConfigDataActorBufInfo p1, IEnumerable<KeyValuePair<int, ConfigDataBufCategorySetInfo>> p2)
	{
		if (p2 == null)
		{
			p1.BufCategorySetMatchCache = null;
			return;
		}
		Dictionary<int, bool> dictionary = null;
		foreach (KeyValuePair<int, ConfigDataBufCategorySetInfo> item in p2)
		{
			if (IsMatchBufCategorySet(p1, item.Value))
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<int, bool>();
				}
				dictionary.Add(item.Key, value: true);
			}
		}
		p1.BufCategorySetMatchCache = dictionary;
	}

	public static bool ContainsBufCategorySet(this ConfigDataActorBufInfo p1, int p2, ConfigDataBufCategorySetInfo p3)
	{
		if (p3 == null)
		{
			return false;
		}
		bool value = default;
		return (p1.BufCategorySetMatchCache?.TryGetValue(p2, out value) ?? false) & value;
	}

	private static bool IsMatchBufCategorySet(ConfigDataActorBufInfo p1, ConfigDataBufCategorySetInfo p2)
	{
		if (p2 == null)
		{
			return false;
		}
		foreach (BufCategory category in p1.Categories)
		{
			if (p2.Categories.ContainsForBufCategory(category))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSubsetOfCategory(this ConfigDataActorBufInfo p1, IEnumerable<BufCategory> p2)
	{
		if (p2 == null)
		{
			return false;
		}
		foreach (BufCategory item in p2)
		{
			if (p1.Categories.ContainsForBufCategory(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForBufCategory(this List<BufCategory> p1, BufCategory p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 == BufCategory.BufCategory_All)
		{
			return true;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForBufFuncType(this List<BufFuncType> p1, BufFuncType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (BufFuncType item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForProcessType(this List<ProcessType> p1, ProcessType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (ProcessType item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForCareerType(this List<CareerType> p1, CareerType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (CareerType item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForSkillTargetGridSelectCondType(this List<SkillTargetGridSelectCondType> p1, SkillTargetGridSelectCondType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (SkillTargetGridSelectCondType item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForSkillFuncType(this List<SkillFuncType> p1, SkillFuncType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (SkillFuncType item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForFightLogicFlag(this List<FightLogicFlag> p1, FightLogicFlag p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			return false;
		}
		foreach (FightLogicFlag item in p1)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataHomeTravelCityLevelInfo GetHomeTravelCityLevelConf(this IConfigDataLoader p1, int p2, int p3)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityLevelInfo> item in p1.GetAllConfigDataHomeTravelCityLevelInfo())
		{
			if (item.Value.CityId == p2 && item.Value.Level == p3)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static void GetCharacterSkinExcludeGroupSkinIds(this IConfigDataLoader p1, ref List<int> p2)
	{
		foreach (KeyValuePair<int, ConfigDataCharacterGroupSkinInfo> item in p1.GetAllConfigDataCharacterGroupSkinInfo())
		{
			if (p2.Intersect(item.Value.SKinIds).Count() == item.Value.SKinIds.Count)
			{
				p2.Remove(item.Value.SKinIds.First());
			}
		}
	}

	public static int GetMainSkinIdInGroup(this IConfigDataLoader p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataCharacterGroupSkinInfo> item in p1.GetAllConfigDataCharacterGroupSkinInfo())
		{
			if (item.Value.SKinIds.Contains(p2))
			{
				return item.Value.SKinIds.get_Item(0);
			}
		}
		return p2;
	}

	public static IList<int> GetStarsToTargetCliqueLevelsWithoutEventLevel(this IConfigDataLoader p1, CliqueChallengeCliqueType p2, CliqueChallengeLevelType p3, int p4)
	{
		CliqueChallengeLevelType trueChallengeMode = p3;
		if (p3 == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
		{
			trueChallengeMode = CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle;
		}
		int targetCliqueLevel = p1.GetConfigDataCliqueChallengeLevelInfo(p4).Level;
		return ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo().Where((KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair = keyValuePair2;
			if (keyValuePair.Value.CliqueType == p2)
			{
				keyValuePair = keyValuePair2;
				return keyValuePair.Value.LevelType == trueChallengeMode;
			}
			return false;
		}).Where((KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.Level <= targetCliqueLevel;
		})
			.Select((KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair2) =>
			{
				KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair = keyValuePair2;
				return keyValuePair.Value.ID;
			})
			.ToList();
	}

	public static int GetCharacterStarMaxLevelByStepId(this IConfigDataLoader p1, int p2)
	{
		if (p1.GetConfigDataCharacterStargazingStepInfo(p2) == null)
		{
			return 0;
		}
		return p1.GetAllConfigDataCharacterStargazingLevelInfo().Where((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.StepId == p2;
		}).Select((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.Level;
		})
			.Max();
	}

	public static bool HasDamageFlag(this ConfigDataTearlessGateDamageInfo p1, TearlessGateDamageFlag p2)
	{
		return ((uint)p1.DamageFlag & (uint)p2) != 0;
	}

	public static ConfigDataRiftReviewDifficultyInfo GetConfigDataRiftReviewDifficultyInfoByDifficulty(this IConfigDataLoader p1, RiftChapterDifficult p2)
	{
		foreach (KeyValuePair<int, ConfigDataRiftReviewDifficultyInfo> item in p1.GetAllConfigDataRiftReviewDifficultyInfo())
		{
			ConfigDataRiftReviewDifficultyInfo value = item.Value;
			if (value.Difficulty == p2)
			{
				return value;
			}
		}
		return null;
	}

	public static ConfigDataRiftReviewLevelInfo GetConfigDataRiftReviewLevelInfoByBattleSceneId(this IConfigDataLoader p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataRiftReviewLevelInfo> item in p1.GetAllConfigDataRiftReviewLevelInfo())
		{
			ConfigDataRiftReviewLevelInfo value = item.Value;
			if (value.BattleSceneId == p2)
			{
				return value;
			}
		}
		return null;
	}

	public static ConfigDataCTriditionalStyleExtCharsInfo GetCTriditionalStyleExtCharsInfoByGroupAndChar(this IConfigDataLoader p1, int p2, int p3)
	{
		foreach (KeyValuePair<int, ConfigDataCTriditionalStyleExtCharsInfo> item in p1.GetAllConfigDataCTriditionalStyleExtCharsInfo())
		{
			ConfigDataCTriditionalStyleExtCharsInfo value = item.Value;
			if (value.GroupId == p2 && value.CharId == p3)
			{
				return value;
			}
		}
		return null;
	}
}
