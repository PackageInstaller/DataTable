using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.PlayerModule;

public class ItemManager : BasePlay<EBagEvent>
{
	public class ItemConfigData
	{
		public int itemType;

		public int itemID;

		public uint num;

		public int quality;

		public string icon;

		public string filterIcon;

		public string name;

		public string desc;

		public string icon_large;

		public string icon_mid;

		public string icon_small;
	}

	private static readonly Dictionary<DataConst.ResType, string> Type2Func = new Dictionary<DataConst.ResType, string>
	{
		[DataConst.ResType.hero] = "getHeroItem",
		[DataConst.ResType.commonItem] = "getCommonItem",
		[DataConst.ResType.pet] = "getPetItem",
		[DataConst.ResType.soulessence] = "getsoulessenceItem",
		[DataConst.ResType.currency] = "getCurrencyItem",
		[DataConst.ResType.mount] = "getMountItem",
		[DataConst.ResType.homeBuilding] = "getBuildingItem",
		[DataConst.ResType.petEgg] = "getGeneralPetEggItem",
		[DataConst.ResType.accessory] = "getAccessoryItem",
		[DataConst.ResType.playerTitle] = "getPlayerTitleData",
		[DataConst.ResType.stargift] = "getStarGiftData",
		[DataConst.ResType.enemy] = "getEnemyItem",
		[DataConst.ResType.goods] = "getGoodsItem",
		[DataConst.ResType.taskItem] = "getTaskItem",
		[DataConst.ResType.collectionTool] = "getCollectionToolItem",
		[DataConst.ResType.mountSaddle] = "getMountSaddleItem",
		[DataConst.ResType.playerDress] = "getPlayerDressItem",
		[DataConst.ResType.petCustomized] = "getPetCustomizedItem",
		[DataConst.ResType.book] = "getBookItem",
		[DataConst.ResType.reputation] = "getReputationItem",
		[DataConst.ResType.customAccessory] = "getCustomAccessoryItem",
		[DataConst.ResType.cloth] = "getClothItem",
		[DataConst.ResType.heroCloth] = "getHeroClothItem",
		[DataConst.ResType.homeDormItem] = "getHomeDormItem",
		[DataConst.ResType.emoji] = "getEmojiItem",
		[DataConst.ResType.chatBg] = "getChatBGItem",
		[DataConst.ResType.petSkin] = "getPetSkinItem",
		[DataConst.ResType.chatBubble] = "getChatBubbleItem",
		[DataConst.ResType.vehicle] = "getVehicleItem"
	};

	private Dictionary<int, Dictionary<int, ItemConfigData>> CachedItemConfig = new Dictionary<int, Dictionary<int, ItemConfigData>>();

	public ItemConfigData getItemConfig(int itemType, int itemID, params object[] extraArgs)
	{
		bool flag = extraArgs != null && extraArgs.Length != 0;
		if (!CachedItemConfig.ContainsKey(itemType))
		{
			CachedItemConfig.set_Item(itemType, new Dictionary<int, ItemConfigData>());
		}
		if (!flag && CachedItemConfig.get_Item(itemType).TryGetValue(itemID, out var value))
		{
			return value;
		}
		ItemConfigData itemConfigData = null;
		if (Type2Func.TryGetValue((DataConst.ResType)itemType, out var value2))
		{
			MethodInfo method = GetType().GetMethod(value2);
			if (method != null)
			{
				ParameterInfo[] parameters = method.GetParameters();
				object[] array;
				if (parameters.Length <= 1)
				{
					array = new object[1] { itemID };
				}
				else
				{
					array = new object[parameters.Length];
					array[0] = itemID;
					for (int i = 1; i < parameters.Length; i++)
					{
						int num = i - 1;
						if (num < extraArgs.Length)
						{
							array[i] = extraArgs[num];
						}
						else
						{
							array[i] = (parameters[i].HasDefaultValue ? parameters[i].DefaultValue : Type.Missing);
						}
					}
				}
				itemConfigData = method.Invoke(this, array) as ItemConfigData;
			}
		}
		if (!flag)
		{
			CachedItemConfig.get_Item(itemType).set_Item(itemID, itemConfigData);
		}
		return itemConfigData;
	}

	public ItemConfigData getHeroItem(int itemID)
	{
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemID);
		string[] avatarTexture = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(itemID).avatarTexture;
		string iconByIndex = GetIconByIndex(avatarTexture);
		string iconByIndex2 = GetIconByIndex(avatarTexture, 1);
		string iconByIndex3 = GetIconByIndex(avatarTexture, 2);
		return new ItemConfigData
		{
			name = data.name.value,
			icon_large = iconByIndex,
			icon_mid = (iconByIndex2 ?? string.Empty),
			icon_small = (iconByIndex3 ?? string.Empty),
			icon = (iconByIndex3 ?? string.Empty),
			quality = data.rarity,
			desc = data.dec.value
		};
	}

	public ItemConfigData getCommonItem(int itemID)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemID);
		if (data.id == 0)
		{
			MJLog.LogError("[ItemManager] CommonItem not found: {0}", itemID);
			return new ItemConfigData();
		}
		string text = string.Empty;
		if (data.icon != null && data.icon.Length != 0)
		{
			text = data.icon[0];
		}
		string filterIcon = text;
		if (data.filterIcon != null && data.filterIcon.Length != 0)
		{
			filterIcon = data.filterIcon[0];
		}
		int rarity = data.rarity;
		return new ItemConfigData
		{
			name = data.name.value,
			icon = text,
			filterIcon = filterIcon,
			quality = rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getBookItem(int itemID)
	{
		TDLibraryReadings data = TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetData(itemID);
		TDLibrarySeries? tplBySubId = TDLibrarySeriesTable.GetTplBySubId(itemID);
		if (!tplBySubId.HasValue)
		{
			MJLog.LogError("[ItemManager] LibrarySeries not found for subId: {0}", itemID);
			return new ItemConfigData();
		}
		string name = (string.IsNullOrEmpty(data.chapter.value) ? tplBySubId.Value.name.value : data.chapter.value);
		string iconByIndex = GetIconByIndex(tplBySubId.Value.icon);
		return new ItemConfigData
		{
			name = name,
			icon = iconByIndex,
			quality = 4,
			desc = tplBySubId.Value.intro.value
		};
	}

	public ItemConfigData getReputationItem(int itemID)
	{
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemID);
		string value = data.name.value;
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = value,
			icon = iconByIndex,
			quality = data.quality,
			desc = data.desc.value
		};
	}

	public ItemConfigData getClothItem(int itemID)
	{
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(itemID);
		return new ItemConfigData
		{
			name = TDClothingItemTable.getName(itemID),
			icon = TDClothingItemTable.getIcon(itemID),
			quality = data.rarity,
			desc = TDClothingItemTable.getDesc(itemID)
		};
	}

	public ItemConfigData getHeroClothItem(int itemID)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getAccessoryItem(int itemID)
	{
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.texture);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getCustomAccessoryItem(int itemID)
	{
		int accessoryId = TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(itemID).accessoryId;
		return getAccessoryItem(accessoryId);
	}

	public ItemConfigData getPetItem(int petConfigId, bool isSpecial = false)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId);
		int isSpecial2 = (isSpecial ? 1 : 0);
		string name = data.GetName(isSpecial2);
		string petPixelIcon = GetPetPixelIcon(data, isSpecial2);
		return new ItemConfigData
		{
			name = name,
			icon = petPixelIcon,
			quality = 4,
			desc = name
		};
	}

	private string GetPetPixelIcon(TDPet pet, int isSpecial)
	{
		if (isSpecial > 0 && pet.petPixelIconSp != null && pet.petPixelIconSp.Count > 0)
		{
			int num = isSpecial - 1;
			if (num >= 0 && num < pet.petPixelIconSp.Count)
			{
				List<string> list = pet.petPixelIconSp.get_Item(num);
				if (list != null && list.Count > 0)
				{
					return list.get_Item(0);
				}
			}
		}
		return GetIconByIndex(pet.petPixelIcon);
	}

	public ItemConfigData getPetCustomizedItem(int petCustomizedConfigId)
	{
		int petId = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(petCustomizedConfigId).petId;
		int isSpecial = 0;
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId);
		string name = data.GetName(isSpecial);
		string petPixelIcon = GetPetPixelIcon(data, isSpecial);
		return new ItemConfigData
		{
			name = name,
			icon = petPixelIcon,
			quality = 4,
			desc = name
		};
	}

	public ItemConfigData getBuildingItem(int itemID)
	{
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(data.objId).objIcon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			desc = data.desc.value,
			quality = 0
		};
	}

	public ItemConfigData getsoulessenceItem(int itemID)
	{
		TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon, 1);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getCurrencyItem(int itemID)
	{
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		string iconByIndex2 = GetIconByIndex(data.iconSmall);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			icon_small = iconByIndex2,
			quality = data.quality,
			desc = data.desc.value
		};
	}

	public ItemConfigData getMountItem(int itemID)
	{
		TDMount data = TDBaseTable<TDMountTable, TDMount, int>.GetData(itemID);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = (data.icon ?? string.Empty),
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getGeneralPetEggItem(int itemID)
	{
		TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.eggImg);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getPlayerTitleData(int itemID)
	{
		TDPlayerTitle data = TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			desc = data.desc.value,
			quality = data.rarity
		};
	}

	public ItemConfigData getEnemyItem(int itemID)
	{
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.avatarTexture);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			desc = data.desc.value,
			quality = 0
		};
	}

	public ItemConfigData getGoodsItem(int itemID)
	{
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.goodsName.value,
			icon = iconByIndex,
			desc = string.Empty,
			quality = data.rarity
		};
	}

	public ItemConfigData getTaskItem(int itemID)
	{
		TDTaskItem data = TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getMountSaddleItem(int itemID)
	{
		TDMountSaddle data = TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetData(itemID);
		if (data.id == 0)
		{
			return new ItemConfigData
			{
				name = string.Empty,
				icon = string.Empty,
				quality = 0,
				desc = string.Empty
			};
		}
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getCollectionToolItem(int itemID)
	{
		TDCollectionTool data = TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getPlayerDressItem(int itemID)
	{
		TDPlayercardDress data = TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getHomeDormItem(int itemID)
	{
		TDHomeDormItem data = TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.itemDesc.value
		};
	}

	public ItemConfigData getEmojiItem(int itemID)
	{
		TDChatEmoji data = TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getChatBGItem(int itemID)
	{
		TDChatBg data = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getPetSkinItem(int itemID)
	{
		TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getVehicleItem(int itemID)
	{
		TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	public ItemConfigData getChatBubbleItem(int itemID)
	{
		TDChatBubble data = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(itemID);
		string iconByIndex = GetIconByIndex(data.icon);
		return new ItemConfigData
		{
			name = data.name.value,
			icon = iconByIndex,
			quality = data.rarity,
			desc = data.desc.value
		};
	}

	private string GetIconByIndex(string[] icons, int index = 0)
	{
		if (icons == null || index < 0 || icons.Length <= index)
		{
			return string.Empty;
		}
		return icons[index] ?? string.Empty;
	}

	public int GetItemGrade(int itemType, int itemId)
	{
		if (itemType != 3)
		{
			return 0;
		}
		return TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).itemGrade;
	}

	public int GetItemShowStarNum(int itemType, int itemId)
	{
		switch (itemType)
		{
		case 1:
			return getItemConfig(itemType, itemId).quality + 1;
		case 9:
		case 15:
		case 33:
			return 0;
		default:
			return GetItemGrade(itemType, itemId);
		}
	}

	public string GetIcon(int itemType, int itemId)
	{
		return getItemConfig(itemType, itemId).icon;
	}

	public int GetQuality(int itemType, int itemId)
	{
		return getItemConfig(itemType, itemId).quality;
	}

	public int GetItemQuality(int itemType, int itemId)
	{
		switch (itemType)
		{
		case 3:
		{
			TDCommonItem data5 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
			if (data5.id == 0)
			{
				return 0;
			}
			return data5.rarity;
		}
		case 10:
			return TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemId).quality;
		case 15:
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(itemId).rarity;
		case 14:
			return TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(itemId).rarity;
		case 1:
			return TDBaseTable<TDHeroTable, TDHero, int>.GetData(itemId).rarity;
		case 9:
			return TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId).rarity;
		case 24:
			return TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(itemId).rarity;
		case 20:
			return TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(itemId).rarity;
		case 25:
		{
			TDMountSaddle data3 = TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>.GetData(itemId);
			if (data3.id > 0)
			{
				return data3.rarity;
			}
			return 0;
		}
		case 33:
			return TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(itemId).accessoryId).rarity;
		case 37:
			return TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(itemId).rarity;
		case 40:
			return TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(itemId).rarity;
		case 26:
		{
			TDPlayercardDress data8 = TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(itemId);
			if (data8.id > 0)
			{
				return data8.rarity;
			}
			return 0;
		}
		case 18:
		{
			TDStargift data7 = TDBaseTable<TDStargiftTable, TDStargift, int>.GetData(itemId);
			if (data7.id > 0)
			{
				return data7.rarity;
			}
			return 0;
		}
		case 12:
		{
			TDMount data6 = TDBaseTable<TDMountTable, TDMount, int>.GetData(itemId);
			if (data6.id > 0)
			{
				return data6.rarity;
			}
			return 0;
		}
		case 51:
		{
			TDGoods data4 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(itemId);
			if (data4.goodsId > 0)
			{
				return data4.rarity;
			}
			return 0;
		}
		case 5:
		case 28:
		case 30:
			return 4;
		case 13:
		case 52:
			return 0;
		case 29:
			return TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemId).quality;
		case 34:
		{
			TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(itemId);
			if (data2.id > 0)
			{
				return data2.rarity;
			}
			return 0;
		}
		case 39:
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(itemId);
			if (data.clothingid > 0)
			{
				return data.rarity;
			}
			return 0;
		}
		case 17:
			return TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetData(itemId).rarity;
		case 22:
			return TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetData(itemId).rarity;
		case 41:
			return TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(itemId).rarity;
		default:
			return 0;
		}
	}

	public int GetItemNum(int itemType, int itemId)
	{
		int num = 0;
		return itemType switch
		{
			3 => AzurWorld.BagMgr.getItemNumByItemId(itemId), 
			10 => (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(itemId), 
			13 => HomeStore.GetStore().GetHomeBagBuildData(itemId).TotalNum, 
			25 => AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)itemId) ? 1 : 0, 
			_ => LuaShitManager.L_ItemTplManager.DoFunc<int, int, int>("getItemNum", itemType, itemId), 
		};
	}

	public int GetItemNum(DataConst.ResType itemType, int itemId)
	{
		return GetItemNum((int)itemType, itemId);
	}

	public int GetNameLength(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return 0;
		}
		return CountUnicodeScalars(name);
	}

	public string GetSplitName(string value, int maxCount)
	{
		if (value == null || maxCount <= 0)
		{
			return value;
		}
		int num = 0;
		int length = 0;
		for (int i = 0; i < value.Length; i++)
		{
			if (char.IsHighSurrogate(value.get_Chars(i)) && i + 1 < value.Length && char.IsLowSurrogate(value.get_Chars(i + 1)))
			{
				i++;
				length = i + 1;
			}
			else
			{
				length = i + 1;
			}
			num++;
			if (num >= maxCount)
			{
				break;
			}
		}
		if (num < CountUnicodeScalars(value))
		{
			return value.Substring(0, length) + "...";
		}
		return value;
	}

	private static int CountUnicodeScalars(string value)
	{
		int num = 0;
		for (int i = 0; i < value.Length; i++)
		{
			if (char.IsHighSurrogate(value.get_Chars(i)) && i + 1 < value.Length && char.IsLowSurrogate(value.get_Chars(i + 1)))
			{
				i++;
			}
			num++;
		}
		return num;
	}
}
