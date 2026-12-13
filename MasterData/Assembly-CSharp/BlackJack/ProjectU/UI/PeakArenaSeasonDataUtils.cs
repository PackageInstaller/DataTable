using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaSeasonDataUtils
{
	public static Dictionary<int, IStaticActor> m_publicStaticActors = new Dictionary<int, IStaticActor>();

	private static ConfigDataPeakArenaCharStatisticSetupInfo m_charStatisticSetupInfo;

	private static Dictionary<int, List<ConfigDataPeakArenaBloodTitleInfo>> m_bloodTitleInfosByGroupId;

	public static bool UpdateAnySeasonHeroDataRedPoint(bool _1 = true)
	{
		bool flag = false;
		foreach (PeakArenaCharacterTotalInfo item in GameStaticVar.gamePlayer._0024HXD())
		{
			if (UpdateSeasonHeroDataRedPoint(item.CharId))
			{
				flag = true;
			}
			if (_1 & flag)
			{
				return true;
			}
		}
		return flag;
	}

	public static bool UpdateSeasonHeroDataRedPoint(int _1)
	{
		bool flag = HasSeasonHeroDataRedPoint(_1);
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_PEAKARENA_SEASONDATA_HERO_ITEM), _1);
		Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
		return flag;
	}

	public static bool HasHistorySeasonHeroDataRedPoint(int _1)
	{
		IEnumerable<PeakArenaPlayerSeasonInfo> enumerable = GameStaticVar.gamePlayer._0024GXD();
		if (enumerable == null)
		{
			return false;
		}
		Dictionary<int, PeakArenaCharacterSeasonInfo> dictionary = GameStaticVar.gamePlayer._0024hXD(_1)?.CharInfos;
		HashSet<int> hashSet = null;
		foreach (PeakArenaPlayerSeasonInfo item in enumerable)
		{
			if (item == null || item.SeasonId == _1 || item.CharInfos == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, PeakArenaCharacterSeasonInfo> charInfo in item.CharInfos)
			{
				PeakArenaCharacterSeasonInfo value = charInfo.Value;
				if (value == null)
				{
					continue;
				}
				int charId = value.CharId;
				if (charId > 0 && (dictionary == null || !dictionary.ContainsKey(charId)))
				{
					if (hashSet == null)
					{
						hashSet = new HashSet<int>();
					}
					if (hashSet.Add(charId) && HasSeasonHeroDataRedPoint(charId))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool HasSeasonHeroDataRedPoint(int _1)
	{
		PeakArenaCharacterTotalInfo charShowInfo = GameStaticVar.gamePlayer._0024iXD(_1);
		if (charShowInfo == null)
		{
			return false;
		}
		ConfigDataPeakArenaCharStatisticSetupInfo charStatisticSetupInfo = GetCharStatisticSetupInfo();
		if (charStatisticSetupInfo == null)
		{
			return false;
		}
		int bloodGroupId = GetBloodGroupId(_1, charStatisticSetupInfo);
		if (bloodGroupId <= 0)
		{
			return false;
		}
		List<ConfigDataPeakArenaBloodTitleInfo> bloodTitleInfos = GetBloodTitleInfos(bloodGroupId);
		if (bloodTitleInfos == null || bloodTitleInfos.Count == 0)
		{
			return false;
		}
		int num = bloodTitleInfos.FindIndex((ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo) => configDataPeakArenaBloodTitleInfo.ID == charShowInfo.UnlockBloodTitleId) + 1;
		if (num < bloodTitleInfos.Count)
		{
			return charShowInfo.ElitePoints >= bloodTitleInfos.get_Item(num).NeedElitePoints;
		}
		return false;
	}

	private static ConfigDataPeakArenaCharStatisticSetupInfo GetCharStatisticSetupInfo()
	{
		if (m_charStatisticSetupInfo == null)
		{
			m_charStatisticSetupInfo = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().LastOrDefault().Value;
		}
		return m_charStatisticSetupInfo;
	}

	private static List<ConfigDataPeakArenaBloodTitleInfo> GetBloodTitleInfos(int _1)
	{
		EnsureBloodTitleInfoCache();
		if (!m_bloodTitleInfosByGroupId.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	private static void EnsureBloodTitleInfoCache()
	{
		if (m_bloodTitleInfosByGroupId != null)
		{
			return;
		}
		m_bloodTitleInfosByGroupId = new Dictionary<int, List<ConfigDataPeakArenaBloodTitleInfo>>();
		foreach (KeyValuePair<int, ConfigDataPeakArenaBloodTitleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBloodTitleInfo())
		{
			ConfigDataPeakArenaBloodTitleInfo value = item.Value;
			if (value != null)
			{
				if (!m_bloodTitleInfosByGroupId.TryGetValue(value.GroupID, out var value2))
				{
					value2 = new List<ConfigDataPeakArenaBloodTitleInfo>();
					m_bloodTitleInfosByGroupId.Add(value.GroupID, value2);
				}
				value2.Add(value);
			}
		}
		foreach (KeyValuePair<int, List<ConfigDataPeakArenaBloodTitleInfo>> item2 in m_bloodTitleInfosByGroupId)
		{
			item2.Value.Sort((ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo, ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo2) =>
			{
				int num = configDataPeakArenaBloodTitleInfo.NeedElitePoints.CompareTo(configDataPeakArenaBloodTitleInfo2.NeedElitePoints);
				return (num == 0) ? configDataPeakArenaBloodTitleInfo.ID.CompareTo(configDataPeakArenaBloodTitleInfo2.ID) : num;
			});
		}
	}

	public static int GetBloodGroupId(int _1, ConfigDataPeakArenaCharStatisticSetupInfo _1)
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(_1) switch
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar => _1.AttackBloodGroupId, 
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar => _1.DefendBloodGroupId, 
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar => _1.HpBloodGroupId, 
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar => _1.WarriorBloodGroupId, 
			_ => 0, 
		};
	}

	public static List<int> GetTaskIds(int _1, ConfigDataPeakArenaCharStatisticSetupInfo _1)
	{
		return ConfigDataLoader.Instance.GetPeakArenaCharCategory(_1) switch
		{
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar => _1.AttackEliteTasks, 
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar => _1.DefendEliteTasks, 
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar => _1.HpEliteTasks, 
			PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar => _1.WarriorEliteTasks, 
			_ => new List<int>(0), 
		};
	}

	public static string GetCharSortTypeStr(PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.Lv:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Level);
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.Professsion:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildExpeditTypeCareer);
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.Property:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Character_Property);
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.battleTimes:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaStatistic_BattleTotal);
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.win:
			result = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaStatistic_WinRate);
			break;
		}
		return result;
	}

	public static IStaticActor GetPeakArenaPublicBoxStaticActorWithPast(int _1)
	{
		IStaticActor value = GameStaticVar.gamePlayer._0024YZD(_1);
		if (value == null && !m_publicStaticActors.TryGetValue(_1, out value))
		{
			int num = ((GamePlayer)GameStaticVar.gamePlayer)._0024wkB();
			value = StaticActor.Builder._0024ooB(_1, num, StaticActorSourceFromType.PresetLevelActorPool);
			m_publicStaticActors.Add(_1, value);
		}
		return value;
	}

	public static CharacterListItemUIController CreateCharacterListItemCtrl(GameObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath), _1.transform).AddPrefabController<CharacterListItemUIController>();
	}
}
