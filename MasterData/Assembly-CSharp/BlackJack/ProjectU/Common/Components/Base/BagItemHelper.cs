using System;
using System.Collections.Generic;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public static class BagItemHelper
{
	private static int _0024Nib = 0;

	private static readonly ThreadSaftyRandom _0024oib = new ThreadSaftyRandom();

	private static readonly List<ActorSign> _0024Oib = new List<ActorSign>
	{
		ActorSign.ActorSign_Fire,
		ActorSign.ActorSign_Ice,
		ActorSign.ActorSign_Electricity,
		ActorSign.ActorSign_Light,
		ActorSign.ActorSign_Shadow,
		ActorSign.ActorSign_Dusk
	};

	public static List<BagItem> _0024omB(ItemType p1, int p2, int p3, List<BagItem> p4 = null)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (configDataItemInfo == null)
		{
			DebugUtility._0024WDb("找不到物品 ID:" + p2);
			if (p4 != null)
			{
				return p4;
			}
			return new List<BagItem>();
		}
		if (configDataItemInfo.ItemType != p1)
		{
			DebugUtility._0024WDb("创建物品指定的类型和配置的类型不匹配");
			if (p4 != null)
			{
				return p4;
			}
			return new List<BagItem>();
		}
		List<BagItem> list = ((p4 == null) ? new List<BagItem>() : p4);
		if (_0024xmB(p1))
		{
			for (int i = 0; i < p3; i++)
			{
				InstanceBagItem instanceBagItem = _0024ymB(p1, p2);
				if (instanceBagItem != null)
				{
					list.Add(instanceBagItem);
				}
			}
		}
		else
		{
			BagItem item = new BagItem(p1, p2, p3);
			list.Add(item);
		}
		return list;
	}

	public static List<BagItem> _0024OmB(ItemInfo p1, List<BagItem> p2 = null)
	{
		return _0024omB(p1.ItemType, p1.ItemId, p1.Count, p2);
	}

	public static List<BagItem> _0024pmB(List<ItemInfo> p1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (ItemInfo item in p1)
		{
			_0024OmB(item, list);
		}
		return list;
	}

	public static SoulItemInfo _0024PmB(int p1, List<CommonPropertyInfo> p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1) == null)
		{
			return null;
		}
		long p3 = _0024zmB(ItemType.ItemType_Soul);
		SoulItemInfo soulItemInfo = new SoulItemInfo(ItemType.ItemType_Soul, p1, p3);
		if (p2 != null)
		{
			soulItemInfo.AdvanceProperties.AddRange(p2);
		}
		return soulItemInfo;
	}

	public static SoulItemInfo _0024qmB(int p1, int p2, List<CommonPropertyInfo> p3 = null)
	{
		if (p2 <= 0)
		{
			DebugUtility._0024WDb("魂魄Level不能小于0 ");
			return null;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1) == null)
		{
			return null;
		}
		SoulItemInfo soulItemInfo = _0024ymB(ItemType.ItemType_Soul, p1) as SoulItemInfo;
		soulItemInfo.Level = p2;
		if (p3 != null && p3.Count > 0)
		{
			soulItemInfo.AdvanceProperties = p3;
		}
		return soulItemInfo;
	}

	public static ItemFunType _0024QmB(ItemType p1, int p2)
	{
		ItemFunType result = ItemFunType.ItemFunType_None;
		if ((uint)(p1 - 1) <= 2u)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
			if (configDataItemInfo != null)
			{
				result = configDataItemInfo.FunType;
			}
		}
		else
		{
			result = ItemFunType.ItemFunType_None;
		}
		return result;
	}

	public static bool _0024rmB(this ItemType p1)
	{
		if (p1 == ItemType.ItemType_MountainArtifact || p1 == ItemType.ItemType_Shenlinjindan)
		{
			return true;
		}
		return false;
	}

	public static int _0024RmB(BagItem p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		switch (p1.m_type)
		{
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_SpecialItem:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_HuanShouCrystal:
			return ConfigDataLoader.Instance.GetConfigDataItemDecomposeInfo(p1.m_itemId)?.DecomposeDropID ?? 0;
		default:
			return 0;
		}
	}

	public static Rarity _0024smB(ItemType p1, int p2)
	{
		switch (p1)
		{
		case ItemType.ItemType_Character:
			return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).Rarity;
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_Currency:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_SouShenOriginalCard:
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(p2).Rarity;
		default:
			return Rarity.Rarity_None;
		}
	}

	public static string _0024SmB(ItemType p1, int p2)
	{
		switch (p1)
		{
		case ItemType.ItemType_Character:
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			return ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId).Head;
		}
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_Currency:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_SouShenOriginalCard:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
			if (configDataItemInfo == null)
			{
				DebugUtility._0024wDb("Cant find item icon " + p1.ToString() + " " + p2);
				return "";
			}
			return configDataItemInfo.ItemIcon;
		}
		default:
			DebugUtility._0024wDb("Cant find item icon " + p1.ToString() + " " + p2);
			return "";
		}
	}

	public static string _0024tmB(ItemType p1, int p2)
	{
		switch (p1)
		{
		case ItemType.ItemType_Character:
			return ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).CharacterDescStrKey);
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_Currency:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_SouShenOriginalCard:
			return ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataItemInfo(p2).ItemDescStrKey);
		default:
			DebugUtility._0024wDb("Cant find item des " + p1.ToString() + " " + p2);
			return "";
		}
	}

	public static string _0024TmB(ItemType p1, int p2)
	{
		switch (p1)
		{
		case ItemType.ItemType_Character:
			return ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2).NameStrKey);
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_Currency:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_SouShenOriginalCard:
			return ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataItemInfo(p2).ItemNameStrKey);
		default:
			DebugUtility._0024wDb("Cant find item name " + p1.ToString() + " " + p2);
			return "";
		}
	}

	public static string _0024umB(ItemType p1, int p2)
	{
		return UIUtility.GetItemFrame(_0024smB(p1, p2));
	}

	public static ItemFunType _0024UmB(ItemType p1, int p2)
	{
		switch (p1)
		{
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_Character:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_Currency:
		case ItemType.ItemType_MountainArtifact:
		case ItemType.ItemType_SouShenOriginalCard:
		case ItemType.ItemType_ULRBoxItem:
			return ItemFunType.ItemFunType_None;
		case ItemType.ItemType_CharacterFragment:
		case ItemType.ItemType_Item:
		case ItemType.ItemType_Material:
		case ItemType.ItemType_SpecialItem:
		case ItemType.ItemType_Recipe:
		case ItemType.ItemType_FabaoLinbao:
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(p2).FunType;
		default:
			DebugUtility._0024wDb("Cant find item ItemFunType " + p1.ToString() + " " + p2);
			return ItemFunType.ItemFunType_None;
		}
	}

	public static List<BagItem> _0024vmB(IEnumerable<BagItem> p1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in p1)
		{
			if (item._0024Zeb())
			{
				list.Add(item);
				continue;
			}
			bool flag = false;
			foreach (BagItem item2 in list)
			{
				if (item2.m_type == item.m_type && item2.m_itemId == item.m_itemId)
				{
					item2.m_count += item.m_count;
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(item._0024fid());
			}
		}
		return list;
	}

	public static void _0024VmB(List<BagItem> p1, BagItem p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		bool flag = false;
		foreach (BagItem item in p1)
		{
			if (item.InstanceId == p2.InstanceId)
			{
				item.m_count += p2.m_count;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			p1.Add(p2);
		}
	}

	public static void _0024wmB(List<BagItem> p1, IEnumerable<BagItem> p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		foreach (BagItem item in p2)
		{
			_0024VmB(p1, item);
		}
	}

	public static BagType _0024WmB(ItemType p1)
	{
		foreach (KeyValuePair<int, ConfigDataItemType2BagType> item in ConfigDataLoader.Instance.GetAllConfigDataItemType2BagType())
		{
			if (item.Value.ItemType == p1)
			{
				return item.Value.BagType;
			}
		}
		return BagType.BagType_None;
	}

	public static bool _0024xmB(ItemType p1)
	{
		switch (p1)
		{
		case ItemType.ItemType_Soul:
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_HomeSceneCustomizeObject:
		case ItemType.ItemType_FabaoLinbao:
		case ItemType.ItemType_HuanShouCrystal:
			return true;
		default:
			return false;
		}
	}

	public static List<ItemInfo> _0024XmB(IEnumerable<ItemInfo> p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ItemInfo item in p1)
		{
			bool flag = false;
			foreach (ItemInfo item2 in list)
			{
				if (item2.ItemType == item.ItemType && item2.ItemId == item.ItemId)
				{
					item2.Count += item.Count;
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(item.Copy());
			}
		}
		return list;
	}

	public static InstanceBagItem _0024ymB(ItemType p1, int p2, InstanceBagItemInitInfo p3 = null)
	{
		long p4 = _0024zmB(p1);
		InstanceBagItem result = null;
		switch (p1)
		{
		case ItemType.ItemType_Soul:
		{
			SoulItemInfo soulItemInfo = new SoulItemInfo(ItemType.ItemType_Soul, p2, p4);
			InstanceBagItemInitInfo4Soul instanceBagItemInitInfo4Soul = (InstanceBagItemInitInfo4Soul)p3;
			if (instanceBagItemInitInfo4Soul != null && instanceBagItemInitInfo4Soul.PropertyInfoList != null && instanceBagItemInitInfo4Soul.PropertyInfoList.Count > 0)
			{
				soulItemInfo.AdvanceProperties = instanceBagItemInitInfo4Soul.PropertyInfoList;
			}
			else
			{
				soulItemInfo.AdvanceProperties = _0024YmB(p2);
			}
			result = soulItemInfo;
			break;
		}
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_HomeSceneCustomizeObject:
		case ItemType.ItemType_FabaoLinbao:
			result = new InstanceBagItem(p1, p2, p4);
			break;
		case ItemType.ItemType_HuanShouCrystal:
		{
			InstanceBagItemInitInfo4HuanShouCrystal instanceBagItemInitInfo4HuanShouCrystal = (InstanceBagItemInitInfo4HuanShouCrystal)p3;
			SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = new SBSectHuanShouCrystalItemInfo(p1, p2, p4);
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(p2);
			if (configDataSBSectHuanShouCrystalInfo == null)
			{
				return null;
			}
			sBSectHuanShouCrystalItemInfo.InstanceInfo.CrystalId = p2;
			sBSectHuanShouCrystalItemInfo.InstanceInfo.TotalExp = 0;
			sBSectHuanShouCrystalItemInfo.InstanceInfo.EvolveTimes = 0;
			sBSectHuanShouCrystalItemInfo.InstanceInfo.IsReset = false;
			SBSectHuanShouCrystalTermInfo sBSectHuanShouCrystalTermInfo;
			if (instanceBagItemInitInfo4HuanShouCrystal != null && instanceBagItemInitInfo4HuanShouCrystal.FixInitTermId != 0)
			{
				sBSectHuanShouCrystalTermInfo = new SBSectHuanShouCrystalTermInfo();
				sBSectHuanShouCrystalTermInfo.SlotIdx = 1;
				sBSectHuanShouCrystalTermInfo.Rarity = (SBSectHuanShouCrystalTermRarity)instanceBagItemInitInfo4HuanShouCrystal.FixInitTermRarity;
				sBSectHuanShouCrystalTermInfo.TermType = instanceBagItemInitInfo4HuanShouCrystal.FixInitTermId;
			}
			else
			{
				sBSectHuanShouCrystalTermInfo = SelfBuildHelper4HuanShou._0024HIc(_0024oib, configDataSBSectHuanShouCrystalInfo.Type, 1, null);
			}
			if (sBSectHuanShouCrystalTermInfo == null)
			{
				DebugUtility._0024WDb("Product HuanShou Crystal Generate Term Fail for " + p2);
				return null;
			}
			sBSectHuanShouCrystalItemInfo.InstanceInfo.TermList.Add(sBSectHuanShouCrystalTermInfo);
			int index = _0024oib.Next(0, _0024Oib.Count);
			sBSectHuanShouCrystalItemInfo.InstanceInfo.OriginElement = _0024Oib.get_Item(index);
			result = sBSectHuanShouCrystalItemInfo;
			break;
		}
		}
		return result;
	}

	private static List<CommonPropertyInfo> _0024YmB(int p1)
	{
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, List<ConfigDataSoulRandomPropertyInfo>> item in configDataSoulStoneInfo.SubGroup2Info)
		{
			int weight = 0;
			item.Value.ForEach((ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo2) =>
			{
				weight += configDataSoulRandomPropertyInfo2.Weight;
			});
			list.Add(item.Key);
			list2.Add(weight);
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity);
		int num = Math.Min(list.Count, configDataSoulRarityInfo.Count);
		_0024oib.ShuffleWithWeight(list, list2);
		Dictionary<int, int> property2Weight = new Dictionary<int, int>();
		List<CommonPropertyInfo> list3 = new List<CommonPropertyInfo>();
		for (int num2 = 0; num2 < num; num2++)
		{
			property2Weight.Clear();
			configDataSoulStoneInfo.SubGroup2Info.get_Item(list.get_Item(num2)).ForEach((ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo2) =>
			{
				property2Weight.set_Item(configDataSoulRandomPropertyInfo2.ID, configDataSoulRandomPropertyInfo2.Weight);
			});
			int randomBumberByAccumulateWeight = _0024oib.GetRandomBumberByAccumulateWeight(property2Weight);
			ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo = ConfigDataLoader.Instance.GetConfigDataSoulRandomPropertyInfo(randomBumberByAccumulateWeight);
			list3.Add(new CommonPropertyInfo
			{
				Id = configDataSoulRandomPropertyInfo.PropertyId,
				Value = configDataSoulRandomPropertyInfo.PropertyValue
			});
		}
		return list3;
	}

	private static long _0024zmB(ItemType p1)
	{
		int p2 = Interlocked.Increment(ref _0024Nib);
		return _0024ZmB(p1, p2);
	}

	public static long _0024ZmB(ItemType p1, int p2)
	{
		uint num = Convert.ToUInt32(p2);
		ulong num2 = Convert.ToUInt64(DateTime.Now.Ticks);
		return (long)((ulong)((long)p1 << 56) | (((num2 >> 24) & 0xFFFFFFFFFFFFL) << 17) | (num & 0x1FFFF));
	}
}
