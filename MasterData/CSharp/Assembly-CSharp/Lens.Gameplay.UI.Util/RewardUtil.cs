using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.UI.Util;

public static class RewardUtil
{
	public static RewardData GetFirstRewardData(string rewardsStr)
	{
		if (string.IsNullOrEmpty(rewardsStr))
		{
			return default;
		}
		string value = rewardsStr.Split('|')[0];
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		value.ToListInt(list);
		if (list.Count < 3)
		{
			return default;
		}
		RewardData result = new RewardData
		{
			itemType = list.get_Item(0),
			itemId = list.get_Item(1),
			itemNum = list.get_Item(2)
		};
		AzurCollectionPool<List<int>, int>.Release(list);
		return result;
	}

	public static RewardData GetCostData(List<List<int>> costs)
	{
		if (costs != null && costs.Count > 0 && costs.get_Item(0).Count > 2)
		{
			List<int> list = costs.get_Item(0);
			return new RewardData
			{
				itemType = list.get_Item(0),
				itemId = list.get_Item(1),
				itemNum = list.get_Item(2)
			};
		}
		return default;
	}

	public static List<RewardData> GetRewardDataList(string rewardsStr)
	{
		List<RewardData> list = AzurCollectionPool<List<RewardData>, RewardData>.Get();
		list.Clear();
		if (string.IsNullOrEmpty(rewardsStr))
		{
			return list;
		}
		string[] array = rewardsStr.Split('|');
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		string[] array2 = array;
		foreach (string value in array2)
		{
			list2.Clear();
			value.ToListInt(list2);
			if (list2.Count >= 3)
			{
				RewardData item = new RewardData
				{
					itemType = list2.get_Item(0),
					itemId = list2.get_Item(1),
					itemNum = list2.get_Item(2)
				};
				list.Add(item);
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list2);
		return list;
	}

	public static string GetRewardName(RewardData data)
	{
		switch ((DataConst.ResType)data.itemType)
		{
		case DataConst.ResType.hero:
			return TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.commonItem:
			return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.pet:
			return TDBaseTable<TDPetTable, TDPet, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.soulessence:
			return TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.currency:
		case DataConst.ResType.reputation:
			return TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.mount:
			return TDBaseTable<TDMountTable, TDMount, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.homeBuilding:
			return TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.petEgg:
			return TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.accessory:
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.playerTitle:
			return TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.taskItem:
			return TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.customAccessory:
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(data.itemId).accessoryId).name.value;
		case DataConst.ResType.collectionTool:
			return TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.mountSaddle:
			return TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.playerDress:
			return TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.petCustomized:
			return TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(data.itemId).petId).name.value;
		case DataConst.ResType.petSkin:
			return TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.homeDormItem:
			return TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(data.itemId).name.value;
		case DataConst.ResType.cloth:
		{
			TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(data.itemId);
			if (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex != EPlayerSexType.Male)
			{
				return data2.nameF.value;
			}
			return data2.nameM.value;
		}
		case DataConst.ResType.vehicle:
			return TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(data.itemId).name.value;
		default:
			return string.Empty;
		}
	}

	public static string GetRewardIcon(RewardData data)
	{
		switch ((DataConst.ResType)data.itemType)
		{
		case DataConst.ResType.hero:
			return GetIconByIndex(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.itemId).avatarTexture, 2);
		case DataConst.ResType.commonItem:
			return GetIconByIndex(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(data.itemId).icon);
		case DataConst.ResType.pet:
			return GetIconByIndex(TDBaseTable<TDPetTable, TDPet, int>.GetData(data.itemId).petIcon);
		case DataConst.ResType.soulessence:
			return GetIconByIndex(TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId).icon);
		case DataConst.ResType.currency:
		case DataConst.ResType.reputation:
			return GetIconByIndex(TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.itemId).icon);
		case DataConst.ResType.mount:
			return TDBaseTable<TDMountTable, TDMount, int>.GetData(data.itemId).icon ?? string.Empty;
		case DataConst.ResType.homeBuilding:
			return GetIconByIndex(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(data.itemId).objId).objIcon);
		case DataConst.ResType.petEgg:
			return GetIconByIndex(TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(data.itemId).eggImg);
		case DataConst.ResType.accessory:
			return GetIconByIndex(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(data.itemId).texture);
		case DataConst.ResType.playerTitle:
			return GetIconByIndex(TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(data.itemId).icon);
		case DataConst.ResType.taskItem:
			return GetIconByIndex(TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(data.itemId).icon);
		case DataConst.ResType.customAccessory:
			return GetIconByIndex(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(data.itemId).accessoryId).texture);
		case DataConst.ResType.collectionTool:
			return GetIconByIndex(TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(data.itemId).icon);
		case DataConst.ResType.mountSaddle:
			return GetIconByIndex(TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetData(data.itemId).icon);
		case DataConst.ResType.playerDress:
			return GetIconByIndex(TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(data.itemId).icon);
		case DataConst.ResType.petCustomized:
			return GetIconByIndex(TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(data.itemId).petId).petIcon);
		case DataConst.ResType.petSkin:
			return TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(data.itemId).icon[0];
		case DataConst.ResType.homeDormItem:
			return GetIconByIndex(TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(data.itemId).icon);
		case DataConst.ResType.cloth:
		{
			TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(data.itemId);
			if (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex != EPlayerSexType.Male)
			{
				return data2.iconF[0];
			}
			return data2.iconM[0];
		}
		case DataConst.ResType.heroCloth:
			return GetIconByIndex(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.itemId).icon);
		case DataConst.ResType.vehicle:
			return TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(data.itemId).icon[0];
		default:
			return string.Empty;
		}
	}

	public static int GetRewardQuality(RewardData data)
	{
		switch ((DataConst.ResType)data.itemType)
		{
		case DataConst.ResType.hero:
			return TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.commonItem:
			return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.pet:
			return TDBaseTable<TDPetTable, TDPet, int>.GetData(data.itemId).gradeScore;
		case DataConst.ResType.soulessence:
			return TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.currency:
		case DataConst.ResType.reputation:
			return TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.itemId).quality;
		case DataConst.ResType.mount:
			return TDBaseTable<TDMountTable, TDMount, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.homeBuilding:
			return TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(data.itemId).objId).objRare;
		case DataConst.ResType.petEgg:
			return TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.accessory:
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.playerTitle:
			return TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.taskItem:
			return TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.customAccessory:
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(data.itemId).accessoryId).rarity;
		case DataConst.ResType.collectionTool:
			return TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.mountSaddle:
			return TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.playerDress:
			return TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.petCustomized:
			return TDBaseTable<TDPetTable, TDPet, int>.GetData(TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(data.itemId).petId).gradeScore;
		case DataConst.ResType.petSkin:
			return TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.homeDormItem:
			return TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(data.itemId).rarity;
		case DataConst.ResType.vehicle:
			return TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(data.itemId).rarity;
		default:
			return 0;
		}
	}

	public static LangString GetRewardDesc(RewardData data)
	{
		switch ((DataConst.ResType)data.itemType)
		{
		case DataConst.ResType.hero:
			return TDBaseTable<TDHeroTable, TDHero, int>.GetData(data.itemId).dec;
		case DataConst.ResType.commonItem:
			return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(data.itemId).desc;
		case DataConst.ResType.pet:
			return TDBaseTable<TDPetTable, TDPet, int>.GetData(data.itemId).desc;
		case DataConst.ResType.soulessence:
			return TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId).desc;
		case DataConst.ResType.currency:
			return TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(data.itemId).desc;
		case DataConst.ResType.cloth:
		{
			TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(data.itemId);
			if (AzurWorld.playerMgr.myPlayerData.baseInfoData.sex != EPlayerSexType.Male)
			{
				return data2.descF;
			}
			return data2.descM;
		}
		case DataConst.ResType.petSkin:
			return TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(data.itemId).desc;
		case DataConst.ResType.homeDormItem:
			return TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(data.itemId).itemDesc;
		case DataConst.ResType.heroCloth:
			return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.itemId).desc;
		case DataConst.ResType.vehicle:
			return TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(data.itemId).desc;
		default:
			return new LangString();
		}
	}

	public static LangString GetRewardSpecialDesc(RewardData data)
	{
		if (data.itemType == 3)
		{
			return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(data.itemId).specialDesc;
		}
		return new LangString();
	}

	private static string GetIconByIndex(string[] icons, int index = 0)
	{
		if (icons == null || index < 0 || icons.Length <= index)
		{
			return string.Empty;
		}
		return icons[index] ?? string.Empty;
	}

	public static (int type, int id) GetFirstPairFromRewardStr(string arr)
	{
		if (arr == null)
		{
			return (type: 0, id: 0);
		}
		string[] array = arr.Split('#');
		if (array.Length != 0)
		{
			if (array[0] == null)
			{
				return (type: 0, id: 0);
			}
			int.TryParse(array[0], out var result);
			int.TryParse(array[1], out var result2);
			return (type: result, id: result2);
		}
		return (type: 0, id: 0);
	}
}
