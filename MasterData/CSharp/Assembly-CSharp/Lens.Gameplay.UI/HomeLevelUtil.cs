using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine.Rendering;

namespace Lens.Gameplay.UI;

public static class HomeLevelUtil
{
	private static Dictionary<int, List<RewardData>> rewardDataCache = new Dictionary<int, List<RewardData>>();

	public static List<RewardData> GetRewardDataByLevel(int homeLevel)
	{
		homeLevel = ((homeLevel == 0) ? 1 : homeLevel);
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(homeLevel);
		if (!rewardDataCache.TryGetValue(homeLevel, out var value))
		{
			if (string.IsNullOrEmpty(data.level_reward))
			{
				return null;
			}
			value = DataUtil.ParseRewardConfig(data.level_reward);
			value.Sort((RewardData a, RewardData b) =>
			{
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(a.itemType, a.itemId);
				ItemManager.ItemConfigData itemConfig2 = AzurWorld.ItemMgr.getItemConfig(b.itemType, b.itemId);
				if (itemConfig == null || itemConfig2 == null)
				{
					return 0;
				}
				return (itemConfig.quality == itemConfig2.quality) ? (itemConfig.itemID - itemConfig2.itemID) : (itemConfig2.quality - itemConfig.quality);
			});
			rewardDataCache.set_Item(homeLevel, value);
		}
		return value;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool TryGetTitle(List<RewardData> rewards, out string titleName)
	{
		titleName = string.Empty;
		if (rewards == null || rewards.Count == 0)
		{
			return false;
		}
		foreach (RewardData reward in rewards)
		{
			if (reward.itemType == 17)
			{
				TDPlayerTitle data = TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(reward.itemId);
				if (data == null)
				{
					return false;
				}
				titleName = data.name.value;
				return true;
			}
		}
		return false;
	}

	public static List<HomeLevelComparedData> CalculateScrollRendererCount(int oldLevel, int latestLevel)
	{
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(oldLevel);
		TDHomeLevel data2 = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(latestLevel);
		List<HomeLevelComparedData> list = new List<HomeLevelComparedData>();
		HomeStoreModule_CultivationLevel levelModule = StoreManager.GetStore<HomeStore>().LevelModule;
		for (EHomeLevelPropertyType eHomeLevelPropertyType = EHomeLevelPropertyType.WorkerMax; eHomeLevelPropertyType < EHomeLevelPropertyType.Max; eHomeLevelPropertyType++)
		{
			if (!levelModule.HomeLevelProperties.TryGetValue(eHomeLevelPropertyType, out var value))
			{
				continue;
			}
			HomeLevelComparedData homeLevelComparedData = ClassManager.Get<HomeLevelComparedData>();
			homeLevelComparedData.LatestLevel = latestLevel;
			homeLevelComparedData.OldLevel = oldLevel;
			homeLevelComparedData.Property = value;
			homeLevelComparedData.PropertyType = eHomeLevelPropertyType;
			bool flag = false;
			switch (eHomeLevelPropertyType)
			{
			case EHomeLevelPropertyType.WorkerMax:
			{
				int freeworkCount = GetFreeworkCount();
				int num6 = data2.worker_max + freeworkCount;
				if (num6 > 0)
				{
					homeLevelComparedData.LatestValue = num6;
					if (data == null)
					{
						flag = true;
					}
					else if (data.worker_max != data2.worker_max)
					{
						homeLevelComparedData.OldValue = data.worker_max + freeworkCount;
						flag = true;
					}
				}
				break;
			}
			case EHomeLevelPropertyType.TableFoodMax:
			{
				int num = HomeUtil.OnGetDefaultPetTableTrough();
				int num2 = data2.table_food_max + num;
				if (num2 > 0)
				{
					homeLevelComparedData.LatestValue = num2;
					if (data == null)
					{
						flag = true;
					}
					else if (data.table_food_max != data2.table_food_max)
					{
						homeLevelComparedData.OldValue = data.table_food_max + num;
						flag = true;
					}
				}
				break;
			}
			case EHomeLevelPropertyType.PastureWokerMax:
			{
				int ranchWorkCount = GetRanchWorkCount();
				int num7 = data2.pasture_woker_max + ranchWorkCount;
				if (num7 > 0)
				{
					homeLevelComparedData.LatestValue = num7;
					if (data == null)
					{
						flag = true;
					}
					else if (data.pasture_woker_max != data2.pasture_woker_max)
					{
						homeLevelComparedData.OldValue = data.pasture_woker_max + ranchWorkCount;
						flag = true;
					}
				}
				break;
			}
			case EHomeLevelPropertyType.HomeTaskID:
			{
				for (int num5 = latestLevel; num5 >= oldLevel + 1; num5--)
				{
					TDHomeLevel data8 = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(num5);
					if (data8 != null && data8.home_task_id > 0)
					{
						homeLevelComparedData.PropertyType = EHomeLevelPropertyType.HomeTaskID;
						homeLevelComparedData.OldValue = null;
						homeLevelComparedData.LatestValue = TDBaseTable<TDTaskTable, TDTask, int>.GetData(data8.home_task_id).name;
						list.Add(homeLevelComparedData);
						homeLevelComparedData = ClassManager.Get<HomeLevelComparedData>();
						homeLevelComparedData.LatestLevel = latestLevel;
						homeLevelComparedData.OldLevel = oldLevel;
						homeLevelComparedData.Property = value;
						homeLevelComparedData.PropertyType = eHomeLevelPropertyType;
					}
				}
				break;
			}
			case EHomeLevelPropertyType.RewardTitle:
			{
				int num8 = oldLevel;
				while (num8++ <= latestLevel)
				{
					if (TryGetTitle(GetRewardDataByLevel(latestLevel), out var titleName))
					{
						homeLevelComparedData.LatestValue = titleName;
						homeLevelComparedData.OldValue = null;
						list.Add(homeLevelComparedData);
						homeLevelComparedData = ClassManager.Get<HomeLevelComparedData>();
						homeLevelComparedData.LatestLevel = latestLevel;
						homeLevelComparedData.OldLevel = oldLevel;
						homeLevelComparedData.Property = value;
						homeLevelComparedData.PropertyType = eHomeLevelPropertyType;
					}
				}
				break;
			}
			case EHomeLevelPropertyType.HomeSeedQuality:
			{
				Dictionary<int, List<int>> dictionary = DictionaryPool<int, List<int>>.Get();
				dictionary.Clear();
				for (int j = oldLevel + 1; j <= latestLevel; j++)
				{
					TDHomeLevel data4 = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData(j);
					if (data4.unlockCropUpgrade == null)
					{
						continue;
					}
					for (int k = 0; k < data4.unlockCropUpgrade.Count; k++)
					{
						int num3 = data4.unlockCropUpgrade.get_Item(k);
						TDHomeSeeds data5 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(num3);
						if (dictionary.TryGetValue(data5.cropID, out var value2))
						{
							value2.Add(num3);
							continue;
						}
						value2 = ListPool<int>.Get();
						value2.Clear();
						value2.Add(num3);
						dictionary.Add(data5.cropID, value2);
					}
				}
				foreach (var (_, list3) in dictionary)
				{
					if (list3.Count > 0)
					{
						TDHomeSeeds data6 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(list3.get_Item(0));
						TDHomeSeeds data7 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(list3.get_Item(list3.Count - 1));
						homeLevelComparedData.OldValue = data6.cropStar - 1;
						homeLevelComparedData.LatestValue = data7.cropStar;
						homeLevelComparedData.title = string.Format(TDWordsTable.GetValue(value.WordsKey), data6.cropName.value);
						list.Add(homeLevelComparedData);
						homeLevelComparedData = ClassManager.Get<HomeLevelComparedData>();
						homeLevelComparedData.LatestLevel = latestLevel;
						homeLevelComparedData.OldLevel = oldLevel;
						homeLevelComparedData.Property = value;
						homeLevelComparedData.PropertyType = eHomeLevelPropertyType;
						ListPool<int>.Release(list3);
					}
				}
				dictionary.Clear();
				DictionaryPool<int, List<int>>.Release(dictionary);
				break;
			}
			case EHomeLevelPropertyType.BuildingNumMax:
			{
				IReadOnlyList<HomeLevelBuildingGroupInfo> buildingGroupChangesBetweenLevels = TDHomeLevelTable.GetBuildingGroupChangesBetweenLevels(oldLevel, latestLevel);
				for (int i = 0; i < buildingGroupChangesBetweenLevels.Count; i++)
				{
					HomeLevelBuildingGroupInfo homeLevelBuildingGroupInfo = buildingGroupChangesBetweenLevels.get_Item(i);
					if (!homeLevelBuildingGroupInfo.IsShowInHomeLevel)
					{
						continue;
					}
					TDHomeBuildingGroup data3 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(homeLevelBuildingGroupInfo.BuildGroupId);
					if (data3.rowOffset != 0)
					{
						if (TryGetSpecialBuildingLevelProperty(homeLevelBuildingGroupInfo.BuildGroupId, out var property))
						{
							homeLevelComparedData.Property = property;
							homeLevelComparedData.PropertyType = EHomeLevelPropertyType.DryFarmlandNumMax;
						}
						homeLevelComparedData.OldValue = ((oldLevel == 0) ? null : ((object)(homeLevelBuildingGroupInfo.MaxCount - homeLevelBuildingGroupInfo.AddNum)));
						homeLevelComparedData.LatestValue = homeLevelBuildingGroupInfo.MaxCount;
						homeLevelComparedData.title = string.Format(TDWordsTable.GetValue(homeLevelComparedData.Property.WordsKey), data3.name.value);
						list.Add(homeLevelComparedData);
						homeLevelComparedData = ClassManager.Get<HomeLevelComparedData>();
						homeLevelComparedData.LatestLevel = latestLevel;
						homeLevelComparedData.OldLevel = oldLevel;
						homeLevelComparedData.Property = value;
						homeLevelComparedData.PropertyType = eHomeLevelPropertyType;
					}
				}
				break;
			}
			}
			if (flag)
			{
				list.Add(homeLevelComparedData);
			}
			else
			{
				ClassManager.Free(homeLevelComparedData);
			}
		}
		list.Sort(HomeLevelComparedData.COMPARER);
		return list;
	}

	private static bool TryGetSpecialBuildingLevelProperty(int buildingGroup, out HomeLevelProperty property)
	{
		switch (buildingGroup)
		{
		case 2016:
			return StoreManager.GetStore<HomeStore>().LevelModule.HomeLevelProperties.TryGetValue(EHomeLevelPropertyType.DryFarmlandNumMax, out property);
		case 2033:
			return StoreManager.GetStore<HomeStore>().LevelModule.HomeLevelProperties.TryGetValue(EHomeLevelPropertyType.RichFarmlandNumMax, out property);
		default:
			property = null;
			return false;
		}
	}

	private static int GetBuildingNum(int groupId)
	{
		int num = 0;
		if (!TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().BuildingGroupMapping.TryGetValue(groupId, out var value))
		{
			return num;
		}
		foreach (int item in value)
		{
			TDHomeBuildingNum data = TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetData(item);
			if (AzurWorld.ConditionMgr.CheckCond(data.unlockCondition))
			{
				num += data.addNum;
				continue;
			}
			break;
		}
		return num;
	}

	private static int GetFreeworkCount()
	{
		return TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION);
	}

	private static int GetRanchWorkCount(int blockIndex = 0)
	{
		uint key = TDHomeBlockTable.GetIdsByBlockType(2).get_Item(blockIndex);
		return TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetData((int)StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(key).lv).petLimit;
	}

	public static int GetHomeCollectionWorkingLimit()
	{
		return 0;
	}
}
