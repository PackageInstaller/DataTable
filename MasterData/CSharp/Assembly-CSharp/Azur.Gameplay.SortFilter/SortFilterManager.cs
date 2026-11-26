using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.SortFilter.Providers;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.SortFilter;

public class SortFilterManager
{
	private static SortFilterManager s_Instance;

	private readonly Dictionary<int, ISortValueProvider> m_SortProviders = new Dictionary<int, ISortValueProvider>();

	private readonly Dictionary<int, IFilterMatcher> m_FilterMatchers = new Dictionary<int, IFilterMatcher>();

	public static SortFilterManager Instance
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = new SortFilterManager();
				s_Instance.Init();
			}
			return s_Instance;
		}
	}

	private void Init()
	{
		RegisterSortProvider(15, new AccessorySortValueProvider());
		RegisterSortProvider(1, new HeroSortValueProvider());
		RegisterSortProvider(5, new PetSortValueProvider());
		RegisterSortProvider(3, new CommonItemSortValueProvider());
		RegisterSortProvider(9, new SoulEssenceSortValueProvider());
		RegisterSortProvider(53, new HeroEncyclopediaSortValueProvider());
		RegisterFilterMatcher(15, new AccessoryFilterMatcher());
		RegisterFilterMatcher(1, new HeroFilterMatcher());
		RegisterFilterMatcher(5, new PetFilterMatcher());
		RegisterFilterMatcher(9, new SoulEssenceFilterMatcher());
	}

	public void RegisterSortProvider(int itemType, ISortValueProvider provider)
	{
		m_SortProviders.set_Item(itemType, provider);
	}

	public void RegisterFilterMatcher(int itemType, IFilterMatcher matcher)
	{
		m_FilterMatchers.set_Item(itemType, matcher);
	}

	public ISortValueProvider GetSortProvider(int itemType)
	{
		m_SortProviders.TryGetValue(itemType, out var value);
		return value;
	}

	public IFilterMatcher GetFilterMatcher(int itemType)
	{
		m_FilterMatchers.TryGetValue(itemType, out var value);
		return value;
	}

	public SortFilterInstance<T> CreateInstance<T>(int systemId, Func<T, SortFilterIdentity> resolver, Action sortCallback = null, Action filterCallback = null)
	{
		return new SortFilterInstance<T>(systemId, resolver, this, sortCallback, filterCallback);
	}

	public (int sortParaType, int subParam) GetSortPara(int sortKeyId)
	{
		List<int> sortPara = TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetData(sortKeyId).sortPara;
		if (sortPara == null || sortPara.Count == 0)
		{
			return (sortParaType: 0, subParam: 0);
		}
		int item = sortPara.get_Item(0);
		int item2 = ((sortPara.Count > 1) ? sortPara.get_Item(1) : 0);
		return (sortParaType: item, subParam: item2);
	}

	public bool GetIsAscending(int sortKeyId)
	{
		return TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetData(sortKeyId).isAscending == 1;
	}

	public int GetSystemFilterId(int systemId)
	{
		return TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).filterConfig;
	}

	public List<int> GetDefaultSortKeyList(int systemFilterId)
	{
		TDSystemFilter data = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId);
		int sortComponents = data.sortComponents;
		List<int> list = new List<int>();
		List<int> solidSortKey = data.solidSortKey;
		if (solidSortKey != null)
		{
			foreach (int item in solidSortKey)
			{
				list.Add(item);
			}
		}
		List<List<int>> sortType = data.sortType;
		if (sortComponents == 3)
		{
			if (sortType != null && sortType.Count > 0)
			{
				List<int> list2 = sortType.get_Item(0);
				if (list2 != null && list2.Count > 0)
				{
					list.Add(list2.get_Item(0));
				}
			}
		}
		else
		{
			List<int> sortPicks = data.sortPicks;
			if (sortPicks != null)
			{
				int sortPicksLimit = data.sortPicksLimit;
				for (int i = 0; i < sortPicks.Count && i < sortPicksLimit; i++)
				{
					list.Add(sortPicks.get_Item(i));
				}
			}
		}
		List<int> subSortKey = data.subSortKey;
		if (subSortKey != null)
		{
			foreach (int item2 in subSortKey)
			{
				list.Add(item2);
			}
		}
		return list;
	}

	public Dictionary<int, List<int>> GetDefaultFilterKeyDic(int systemFilterId)
	{
		int filterComponents = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).filterComponents;
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		if (filterComponents == 3)
		{
			dictionary.set_Item(11, new List<int> { 5 });
		}
		return dictionary;
	}

	public HashSet<int> GetConstSortKeySet(int systemFilterId)
	{
		TDSystemFilter data = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId);
		HashSet<int> hashSet = new HashSet<int>();
		List<int> solidSortKey = data.solidSortKey;
		if (solidSortKey != null)
		{
			foreach (int item in solidSortKey)
			{
				hashSet.Add(item);
			}
		}
		List<int> subSortKey = data.subSortKey;
		if (subSortKey != null)
		{
			foreach (int item2 in subSortKey)
			{
				hashSet.Add(item2);
			}
		}
		return hashSet;
	}

	public List<List<int>> GetFilterConfig(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).filterConfig;
	}

	public List<List<int>> GetSortTypeGroups(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).sortType;
	}

	public List<int> ConvertIdListIfNeeded(int filterTypeId, List<int> idList)
	{
		TDSystemFiltertype data = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId);
		if (data.filterTable != "system_filterContent" || data.filterKey != "id")
		{
			return idList;
		}
		List<int> list = new List<int>(idList.Count);
		foreach (int id in idList)
		{
			TDSystemFiltercontent data2 = TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetData(id);
			if (data2.id != 0 && data2.enumId != 0)
			{
				list.Add(data2.enumId);
			}
			else
			{
				list.Add(id);
			}
		}
		return list;
	}

	public int GetFilterComponents(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).filterComponents;
	}

	public int GetSortComponents(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).sortComponents;
	}

	public bool GetIsReverseOpen(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).isReverseOpen == 1;
	}

	public List<int> GetSolidSortKey(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).solidSortKey;
	}

	public List<int> GetSubSortKey(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).subSortKey;
	}

	public List<int> GetSortPicks(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).sortPicks;
	}

	public int GetSortPicksLimit(int systemFilterId)
	{
		return TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).sortPicksLimit;
	}

	public string GetSortGroupName(int systemFilterId, int index)
	{
		List<LangString> groupName = TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>.GetData(systemFilterId).groupName;
		if (groupName == null || index < 0 || index >= groupName.Count)
		{
			return string.Empty;
		}
		return groupName.get_Item(index).value;
	}

	public string GetSortTypeName(int sortKeyId)
	{
		return TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetData(sortKeyId).sortTypeName.value;
	}

	public string[] GetSortOptionIcon(int sortKeyId)
	{
		return TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetData(sortKeyId).optionIcon;
	}

	public int GetSortMaskType(int sortKeyId)
	{
		return TDBaseTable<TDSystemSorttypeTable, TDSystemSorttype, int>.GetData(sortKeyId).maskType;
	}

	public string GetFilterTypeName(int filterTypeId)
	{
		return TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId).filterTypeName.value;
	}

	public int GetFilterMaskType(int filterTypeId)
	{
		return TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId).maskType;
	}

	public int GetNotDefaultFirstSortKey(int systemFilterId, List<int> sortKeyList)
	{
		List<int> solidSortKey = GetSolidSortKey(systemFilterId);
		List<int> subSortKey = GetSubSortKey(systemFilterId);
		if (sortKeyList == null)
		{
			return 0;
		}
		foreach (int sortKey in sortKeyList)
		{
			if ((solidSortKey == null || !solidSortKey.Contains(sortKey)) && (subSortKey == null || !subSortKey.Contains(sortKey)))
			{
				return sortKey;
			}
		}
		return 0;
	}

	public List<int> GetFilterContentTargetTDIdList(int filterTypeId)
	{
		TDSystemFiltertype data = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId);
		List<int> filterContent = data.filterContent;
		if (filterContent != null && filterContent.Count > 0)
		{
			return filterContent;
		}
		List<int> list = new List<int>();
		string filterTable = data.filterTable;
		switch (filterTable)
		{
		case "system_filterContent":
			foreach (KeyValuePair<int, TDSystemFiltercontent> item in TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetInstance())
			{
				list.Add(item.Key);
			}
			break;
		case "rarity":
			foreach (KeyValuePair<int, TDRarity> item2 in TDBaseTable<TDRarityTable, TDRarity, int>.GetInstance())
			{
				list.Add(item2.Key);
			}
			break;
		case "element_type":
			foreach (KeyValuePair<int, TDElementType> item3 in TDBaseTable<TDElementTypeTable, TDElementType, int>.GetInstance())
			{
				list.Add(item3.Key);
			}
			break;
		case "groups":
			foreach (KeyValuePair<int, TDGroups> item4 in TDBaseTable<TDGroupsTable, TDGroups, int>.GetInstance())
			{
				list.Add(item4.Key);
			}
			break;
		case "profession":
			foreach (KeyValuePair<int, TDProfession> item5 in TDBaseTable<TDProfessionTable, TDProfession, int>.GetInstance())
			{
				list.Add(item5.Key);
			}
			break;
		case "species":
			foreach (KeyValuePair<int, TDSpecies> item6 in TDBaseTable<TDSpeciesTable, TDSpecies, int>.GetInstance())
			{
				list.Add(item6.Key);
			}
			break;
		case "food_type":
			foreach (KeyValuePair<int, TDFoodType> item7 in TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetInstance())
			{
				list.Add(item7.Key);
			}
			break;
		case "accessory_set":
			foreach (KeyValuePair<int, TDAccessorySet> item8 in TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetInstance())
			{
				list.Add(item8.Key);
			}
			break;
		case "pet_grade":
			foreach (KeyValuePair<int, TDPetGrade> item9 in TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance())
			{
				list.Add(item9.Key);
			}
			break;
		case "pet_dna_type":
			foreach (KeyValuePair<int, TDPetDnaType> item10 in TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetInstance())
			{
				list.Add(item10.Key);
			}
			break;
		case "library_category":
			foreach (KeyValuePair<int, TDLibraryCategory> item11 in TDBaseTable<TDLibraryCategoryTable, TDLibraryCategory, int>.GetInstance())
			{
				list.Add(item11.Key);
			}
			break;
		case "illustratedhandbook_enemy":
			foreach (KeyValuePair<int, TDIllustratedhandbookEnemy> item12 in TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance())
			{
				list.Add(item12.Key);
			}
			break;
		case "reward_type":
			foreach (KeyValuePair<int, TDRewardType> item13 in TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetInstance())
			{
				list.Add(item13.Key);
			}
			break;
		case "home_labor_type":
			foreach (KeyValuePair<int, TDHomeLaborType> item14 in TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetInstance())
			{
				list.Add(item14.Key);
			}
			break;
		case "battle_tag":
			foreach (KeyValuePair<int, TDBattleTag> item15 in TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetInstance())
			{
				list.Add(item15.Key);
			}
			break;
		default:
			MJLog.LogError("FilterTypeId{0}目前未支持filterTable{1}，需要请联系对应策划程序处理", filterTypeId, filterTable, ELogModule.SortFilter);
			break;
		}
		return list;
	}

	public int GetFilterContentTargetTDIdByIndex(int filterTypeId, int index)
	{
		List<int> filterContent = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId).filterContent;
		if (filterContent != null && filterContent.Count > 0)
		{
			if (index >= filterContent.Count)
			{
				MJLog.LogError("筛选排序 FilterType：{0} 尝试获取Index：{1} 越界，请检查配置和逻辑", filterTypeId, index, ELogModule.SortFilter);
				return index;
			}
			return filterContent.get_Item(index);
		}
		return index;
	}

	public int GetFilterOptionValue(int filterTypeId, int targetTDID)
	{
		TDSystemFiltertype data = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId);
		if (data.id == 0)
		{
			return 0;
		}
		string filterTable = data.filterTable;
		if (data.filterKey != "id")
		{
			MJLog.LogError("FilterTypeId{0}目前system_filtertype的filterKey仅支持Id，需要请联系对应策划程序处理", filterTypeId, ELogModule.SortFilter);
			return 0;
		}
		switch (filterTable)
		{
		case "system_filterContent":
			return TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetData(targetTDID).id;
		case "common_item_type":
			return TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetData(targetTDID).id;
		case "rarity":
			return TDBaseTable<TDRarityTable, TDRarity, int>.GetData(targetTDID).id;
		case "element_type":
			return TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(targetTDID).id;
		case "groups":
			return TDBaseTable<TDGroupsTable, TDGroups, int>.GetData(targetTDID).id;
		case "profession":
			return TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(targetTDID).id;
		case "species":
			return TDBaseTable<TDSpeciesTable, TDSpecies, int>.GetData(targetTDID).id;
		case "food_type":
			return TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetData(targetTDID).id;
		case "accessory_set":
			return TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(targetTDID).id;
		case "pet_grade":
			return TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetData(targetTDID).id;
		case "pet_dna_type":
			return TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetData(targetTDID).id;
		case "library_category":
			return TDBaseTable<TDLibraryCategoryTable, TDLibraryCategory, int>.GetData(targetTDID).id;
		case "illustratedhandbook_enemy":
			return TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetData(targetTDID).id;
		case "reward_type":
			return TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetData(targetTDID).id;
		case "home_labor_type":
			return TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData(targetTDID).id;
		case "battle_tag":
			return TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetData(targetTDID).id;
		default:
			MJLog.LogError("FilterTypeId{0}目前未支持filterTable{1}，需要请联系对应策划程序处理", filterTypeId, filterTable, ELogModule.SortFilter);
			return 0;
		}
	}

	public string GetFilterTypeIconDisplay(int filterTypeId, int targetTDID)
	{
		TDSystemFiltertype data = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId);
		if (data.id == 0)
		{
			return string.Empty;
		}
		string filterTable = data.filterTable;
		string iconDisplay = data.iconDisplay;
		string result = string.Empty;
		if (iconDisplay == null || iconDisplay == string.Empty)
		{
			return result;
		}
		bool flag = false;
		if (!(filterTable == "food_type"))
		{
			if (filterTable == "pet_dna_type" && iconDisplay == "icon")
			{
				result = TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetData(targetTDID).icon.GetValueOrDefault(0);
				flag = true;
			}
		}
		else if (iconDisplay == "buttonIcon")
		{
			result = TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetData(targetTDID).buttonIcon.GetValueOrDefault(0);
			flag = true;
		}
		if (!flag)
		{
			MJLog.LogError("FilterTypeId{0}目前未支持filterTable{1}对应{2}的图片获取", filterTypeId, filterTable, iconDisplay, ELogModule.SortFilter);
		}
		return result;
	}

	public string GetFilterOptionName(int filterTypeId, int targetTDID)
	{
		TDSystemFiltertype data = TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>.GetData(filterTypeId);
		if (data.id == 0)
		{
			return string.Empty;
		}
		string filterTable = data.filterTable;
		string filterName = data.filterName;
		string result = string.Empty;
		bool flag = false;
		switch (filterTable)
		{
		case "system_filterContent":
		{
			TDSystemFiltercontent data9 = TDBaseTable<TDSystemFiltercontentTable, TDSystemFiltercontent, int>.GetData(targetTDID);
			if (filterName == "filterContent")
			{
				result = data9.filterContent.value;
				flag = true;
			}
			break;
		}
		case "common_item_type":
		{
			TDCommonItemType data17 = TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>.GetData(targetTDID);
			if (filterName == "typeName")
			{
				result = data17.typeName.value;
				flag = true;
			}
			break;
		}
		case "rarity":
		{
			TDRarity data13 = TDBaseTable<TDRarityTable, TDRarity, int>.GetData(targetTDID);
			switch (filterName)
			{
			case "rarityName":
				result = data13.rarityName.value;
				flag = true;
				break;
			case "name":
				result = data13.name.value;
				flag = true;
				break;
			case "equipFilter":
				result = data13.equipFilter.value;
				flag = true;
				break;
			}
			break;
		}
		case "element_type":
		{
			TDElementType data5 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data5.name.value;
				flag = true;
			}
			break;
		}
		case "groups":
		{
			TDGroups data15 = TDBaseTable<TDGroupsTable, TDGroups, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data15.name.value;
				flag = true;
			}
			break;
		}
		case "profession":
		{
			TDProfession data11 = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data11.name.value;
				flag = true;
			}
			break;
		}
		case "species":
		{
			TDSpecies data7 = TDBaseTable<TDSpeciesTable, TDSpecies, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data7.name.value;
				flag = true;
			}
			break;
		}
		case "food_type":
		{
			TDFoodType data3 = TDBaseTable<TDFoodTypeTable, TDFoodType, int>.GetData(targetTDID);
			if (filterName == "typeName")
			{
				result = data3.typeName.value;
				flag = true;
			}
			break;
		}
		case "accessory_set":
		{
			TDAccessorySet data16 = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data16.name.value;
				flag = true;
			}
			break;
		}
		case "pet_grade":
		{
			TDPetGrade data14 = TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data14.name;
				flag = true;
			}
			break;
		}
		case "pet_dna_type":
		{
			TDPetDnaType data12 = TDBaseTable<TDPetDnaTypeTable, TDPetDnaType, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data12.name.value;
				flag = true;
			}
			break;
		}
		case "library_category":
		{
			TDLibraryCategory data10 = TDBaseTable<TDLibraryCategoryTable, TDLibraryCategory, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data10.name.value;
				flag = true;
			}
			break;
		}
		case "illustratedhandbook_enemy":
		{
			TDIllustratedhandbookEnemy data8 = TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetData(targetTDID);
			if (filterName == "handbookenemytype")
			{
				result = data8.handbookenemytype.ToString();
				flag = true;
			}
			break;
		}
		case "reward_type":
		{
			TDRewardType data6 = TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetData(targetTDID);
			if (filterName == "desc")
			{
				result = data6.desc.value;
				flag = true;
			}
			break;
		}
		case "home_labor_type":
		{
			TDHomeLaborType data4 = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData(targetTDID);
			if (filterName == "name")
			{
				result = data4.name.value;
				flag = true;
			}
			break;
		}
		case "battle_tag":
		{
			TDBattleTag data2 = TDBaseTable<TDBattleTagTable, TDBattleTag, int>.GetData(targetTDID);
			if (filterName == "title")
			{
				result = data2.title.value;
				flag = true;
			}
			break;
		}
		}
		if (!flag)
		{
			MJLog.LogError("FilterTypeId{0}目前未支持filterTable{1}对应{2}的名称获取", filterTypeId, filterTable, filterName, ELogModule.SortFilter);
		}
		return result;
	}

	public void Dispose()
	{
		m_SortProviders.Clear();
		m_FilterMatchers.Clear();
		s_Instance = null;
	}
}
