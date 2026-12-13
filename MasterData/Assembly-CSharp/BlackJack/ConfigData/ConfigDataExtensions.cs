using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ConfigData;

public static class ConfigDataExtensions
{
	private static Dictionary<int, ConfigDataCharacterShowInfo> m_skinId2CharacterShowInfo;

	public static int GetAngerSkillIdByAngerSlotIdAndPoint(this IConfigDataLoader _1, int _1, int _1)
	{
		return _1.GetConfigDataSkillAngerSlotInfo(_1).AngerSkillIds.get_Item(_1);
	}

	public static bool CheckSkillIsRange(this IConfigDataLoader _1, int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = _1.GetConfigDataSkillInfo(_1);
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet).SkillGroupList.ContainsForSkillGroup(SkillGroup.SkillGroup_Range);
	}

	public static bool CheckSkillIsMelee(this IConfigDataLoader _1, int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = _1.GetConfigDataSkillInfo(_1);
		return ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet).SkillGroupList.ContainsForSkillGroup(SkillGroup.SkillGroup_Melee);
	}

	public static bool ContainsForSkillGroup(this List<SkillGroup> _1, SkillGroup _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (SkillGroup item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataInnerPowerUnitInfo GetInnerInfo(this IConfigDataLoader _1, int _1, InnerPowerBranch _1, int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = _1.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return null;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(_1);
		if (_1 < 1 || list.Count < _1)
		{
			return null;
		}
		return list.get_Item(_1 - 1);
	}

	public static ConfigDataInnerPowerUnitInfo GetInnerInfoByCharLev(this IConfigDataLoader _1, int _1, InnerPowerBranch _1, int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = _1.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo == null || configDataInnerPowerInfo.Branch2Units == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return null;
		}
		foreach (ConfigDataInnerPowerUnitInfo item in configDataInnerPowerInfo.Branch2Units.get_Item(_1))
		{
			if (item.NeedCharLevel == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static ConfigDataSoulRarityInfo GetRarityInfo(this IConfigDataLoader _1, Rarity _1)
	{
		foreach (KeyValuePair<int, ConfigDataSoulRarityInfo> item in _1.GetAllConfigDataSoulRarityInfo())
		{
			if (item.Value.Rarity == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static int GetSoulReachableLevel(this IConfigDataLoader _1, int _1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSoulLevelInfo> item in _1.GetAllConfigDataSoulLevelInfo())
		{
			if (item.Value.NeedPlayerLevel <= _1 && item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static ConfigDataSoulTypeInfo GetSoulTypeInfo(this IConfigDataLoader _1, SoulStoneType _1)
	{
		foreach (KeyValuePair<int, ConfigDataSoulTypeInfo> item in _1.GetAllConfigDataSoulTypeInfo())
		{
			if (_1 == item.Value.Type)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static ConfigDataCharacterShowInfo GetCharacterShowInfoByHeadSkinId(this IConfigDataLoader _1, int _1)
	{
		if (m_skinId2CharacterShowInfo == null)
		{
			Dictionary<int, ConfigDataCharacterShowInfo> allConfigDataCharacterShowInfo = _1.GetAllConfigDataCharacterShowInfo();
			m_skinId2CharacterShowInfo = new Dictionary<int, ConfigDataCharacterShowInfo>(Enumerable.Count(allConfigDataCharacterShowInfo));
			foreach (KeyValuePair<int, ConfigDataCharacterShowInfo> item in allConfigDataCharacterShowInfo)
			{
				m_skinId2CharacterShowInfo.set_Item(item.Value.SkinId, item.Value);
			}
		}
		if (m_skinId2CharacterShowInfo.ContainsKey(_1))
		{
			return m_skinId2CharacterShowInfo.get_Item(_1);
		}
		return null;
	}

	public static void ClearConfigDataCacheForGM()
	{
		m_skinId2CharacterShowInfo = null;
	}

	public static ItemInfo Copy(this ItemInfo _1)
	{
		return new ItemInfo
		{
			ItemType = _1.ItemType,
			ItemId = _1.ItemId,
			Count = _1.Count
		};
	}

	public static string ToString(this ItemInfo _1, char _1 = ',')
	{
		return "Type:" + _1.ItemType.ToString() + _1 + "ID:" + _1.ItemId + _1 + "Count:" + _1.Count;
	}

	public static void InitBufCategorySetMatchCache(this ConfigDataActorBufInfo _1, IEnumerable<KeyValuePair<int, ConfigDataBufCategorySetInfo>> _1)
	{
		if (_1 == null)
		{
			_1.BufCategorySetMatchCache = null;
			return;
		}
		Dictionary<int, bool> dictionary = null;
		foreach (KeyValuePair<int, ConfigDataBufCategorySetInfo> item in _1)
		{
			if (IsMatchBufCategorySet(_1, item.Value))
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<int, bool>();
				}
				dictionary.Add(item.Key, value: true);
			}
		}
		_1.BufCategorySetMatchCache = dictionary;
	}

	public static bool ContainsBufCategorySet(this ConfigDataActorBufInfo _1, int _1, ConfigDataBufCategorySetInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		bool value = default;
		return (_1.BufCategorySetMatchCache?.TryGetValue(_1, out value) ?? false) & value;
	}

	private static bool IsMatchBufCategorySet(ConfigDataActorBufInfo _1, ConfigDataBufCategorySetInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (BufCategory category in _1.Categories)
		{
			if (_1.Categories.ContainsForBufCategory(category))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSubsetOfCategory(this ConfigDataActorBufInfo _1, IEnumerable<BufCategory> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (BufCategory item in _1)
		{
			if (_1.Categories.ContainsForBufCategory(item))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForBufCategory(this List<BufCategory> _1, BufCategory _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == BufCategory.BufCategory_All)
		{
			return true;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForBufFuncType(this List<BufFuncType> _1, BufFuncType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (BufFuncType item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForProcessType(this List<ProcessType> _1, ProcessType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (ProcessType item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForCareerType(this List<CareerType> _1, CareerType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (CareerType item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForSkillTargetGridSelectCondType(this List<SkillTargetGridSelectCondType> _1, SkillTargetGridSelectCondType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (SkillTargetGridSelectCondType item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForSkillFuncType(this List<SkillFuncType> _1, SkillFuncType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (SkillFuncType item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsForFightLogicFlag(this List<FightLogicFlag> _1, FightLogicFlag _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		foreach (FightLogicFlag item in _1)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataHomeTravelCityLevelInfo GetHomeTravelCityLevelConf(this IConfigDataLoader _1, int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityLevelInfo> item in _1.GetAllConfigDataHomeTravelCityLevelInfo())
		{
			if (item.Value.CityId == _1 && item.Value.Level == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static void GetCharacterSkinExcludeGroupSkinIds(this IConfigDataLoader _1, ref List<int> _1)
	{
		foreach (KeyValuePair<int, ConfigDataCharacterGroupSkinInfo> item in _1.GetAllConfigDataCharacterGroupSkinInfo())
		{
			if (_1.Intersect(item.Value.SKinIds).Count() == item.Value.SKinIds.Count)
			{
				_1.Remove(item.Value.SKinIds.First());
			}
		}
	}

	public static int GetMainSkinIdInGroup(this IConfigDataLoader _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataCharacterGroupSkinInfo> item in _1.GetAllConfigDataCharacterGroupSkinInfo())
		{
			if (item.Value.SKinIds.Contains(_1))
			{
				return item.Value.SKinIds.get_Item(0);
			}
		}
		return _1;
	}

	public static IList<int> GetStarsToTargetCliqueLevelsWithoutEventLevel(this IConfigDataLoader _1, CliqueChallengeCliqueType _1, CliqueChallengeLevelType _1, int _1)
	{
		CliqueChallengeLevelType trueChallengeMode = _1;
		if (_1 == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
		{
			trueChallengeMode = CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle;
		}
		int targetCliqueLevel = _1.GetConfigDataCliqueChallengeLevelInfo(_1).Level;
		return ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo().Where((KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> keyValuePair = keyValuePair2;
			if (keyValuePair.Value.CliqueType == _1)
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

	public static int GetCharacterStarMaxLevelByStepId(this IConfigDataLoader _1, int _1)
	{
		if (_1.GetConfigDataCharacterStargazingStepInfo(_1) == null)
		{
			return 0;
		}
		return _1.GetAllConfigDataCharacterStargazingLevelInfo().Where((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.StepId == _1;
		}).Select((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.Level;
		})
			.Max();
	}

	public static bool HasDamageFlag(this ConfigDataTearlessGateDamageInfo _1, TearlessGateDamageFlag _1)
	{
		return ((uint)_1.DamageFlag & (uint)_1) != 0;
	}

	public static ConfigDataRiftReviewDifficultyInfo GetConfigDataRiftReviewDifficultyInfoByDifficulty(this IConfigDataLoader _1, RiftChapterDifficult _1)
	{
		foreach (KeyValuePair<int, ConfigDataRiftReviewDifficultyInfo> item in _1.GetAllConfigDataRiftReviewDifficultyInfo())
		{
			ConfigDataRiftReviewDifficultyInfo value = item.Value;
			if (value.Difficulty == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static ConfigDataRiftReviewLevelInfo GetConfigDataRiftReviewLevelInfoByBattleSceneId(this IConfigDataLoader _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataRiftReviewLevelInfo> item in _1.GetAllConfigDataRiftReviewLevelInfo())
		{
			ConfigDataRiftReviewLevelInfo value = item.Value;
			if (value.BattleSceneId == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static ConfigDataCTriditionalStyleExtCharsInfo GetCTriditionalStyleExtCharsInfoByGroupAndChar(this IConfigDataLoader _1, int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataCTriditionalStyleExtCharsInfo> item in _1.GetAllConfigDataCTriditionalStyleExtCharsInfo())
		{
			ConfigDataCTriditionalStyleExtCharsInfo value = item.Value;
			if (value.GroupId == _1 && value.CharId == _1)
			{
				return value;
			}
		}
		return null;
	}
}
