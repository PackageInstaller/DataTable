using System;
using System.Collections.Generic;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public static class BagItemHelper
{
	private static int _0024qHb = 0;

	private static readonly ThreadSaftyRandom _0024QHb = new ThreadSaftyRandom();

	private static readonly List<ActorSign> _0024rHb = new List<ActorSign>
	{
		ActorSign.ActorSign_Fire,
		ActorSign.ActorSign_Ice,
		ActorSign.ActorSign_Electricity,
		ActorSign.ActorSign_Light,
		ActorSign.ActorSign_Shadow,
		ActorSign.ActorSign_Dusk
	};

	public static List<BagItem> _0024FLB(ItemType _1, int _1, int _1, List<BagItem> _1 = null)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			DebugUtility._0024rdb("找不到物品 ID:" + _1);
			if (_1 != null)
			{
				return _1;
			}
			return new List<BagItem>();
		}
		if (configDataItemInfo.ItemType != _1)
		{
			DebugUtility._0024rdb("创建物品指定的类型和配置的类型不匹配");
			if (_1 != null)
			{
				return _1;
			}
			return new List<BagItem>();
		}
		List<BagItem> list = ((_1 == null) ? new List<BagItem>() : _1);
		if (_0024OLB(_1))
		{
			for (int i = 0; i < _1; i++)
			{
				InstanceBagItem instanceBagItem = _0024PLB(_1, _1);
				if (instanceBagItem != null)
				{
					list.Add(instanceBagItem);
				}
			}
		}
		else
		{
			BagItem item = new BagItem(_1, _1, _1);
			list.Add(item);
		}
		return list;
	}

	public static List<BagItem> _0024gLB(ItemInfo _1, List<BagItem> _1 = null)
	{
		return _0024FLB(_1.ItemType, _1.ItemId, _1.Count, _1);
	}

	public static List<BagItem> _0024GLB(List<ItemInfo> _1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (ItemInfo item in _1)
		{
			_0024gLB(item, list);
		}
		return list;
	}

	public static SoulItemInfo _0024hLB(int _1, List<CommonPropertyInfo> _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1) == null)
		{
			return null;
		}
		long num = _0024QLB(ItemType.ItemType_Soul);
		SoulItemInfo soulItemInfo = new SoulItemInfo(ItemType.ItemType_Soul, _1, num);
		if (_1 != null)
		{
			soulItemInfo.AdvanceProperties.AddRange(_1);
		}
		return soulItemInfo;
	}

	public static SoulItemInfo _0024HLB(int _1, int _1, List<CommonPropertyInfo> _1 = null)
	{
		if (_1 <= 0)
		{
			DebugUtility._0024rdb("魂魄Level不能小于0 ");
			return null;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1) == null)
		{
			return null;
		}
		SoulItemInfo soulItemInfo = _0024PLB(ItemType.ItemType_Soul, _1) as SoulItemInfo;
		soulItemInfo.Level = _1;
		if (_1 != null && _1.Count > 0)
		{
			soulItemInfo.AdvanceProperties = _1;
		}
		return soulItemInfo;
	}

	public static ItemFunType _0024iLB(ItemType _1, int _1)
	{
		ItemFunType result = ItemFunType.ItemFunType_None;
		if ((uint)(_1 - 1) <= 2u)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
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

	public static bool _0024ILB(this ItemType _1)
	{
		if (_1 == ItemType.ItemType_MountainArtifact || _1 == ItemType.ItemType_Shenlinjindan)
		{
			return true;
		}
		return false;
	}

	public static int _0024jLB(BagItem _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		switch (_1.m_type)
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
			return ConfigDataLoader.Instance.GetConfigDataItemDecomposeInfo(_1.m_itemId)?.DecomposeDropID ?? 0;
		default:
			return 0;
		}
	}

	public static Rarity _0024JLB(ItemType _1, int _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_Character:
			return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).Rarity;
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
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).Rarity;
		default:
			return Rarity.Rarity_None;
		}
	}

	public static string _0024kLB(ItemType _1, int _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_Character:
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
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
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo == null)
			{
				DebugUtility._0024Qdb("Cant find item icon " + _1.ToString() + " " + _1);
				return "";
			}
			return configDataItemInfo.ItemIcon;
		}
		default:
			DebugUtility._0024Qdb("Cant find item icon " + _1.ToString() + " " + _1);
			return "";
		}
	}

	public static string _0024KLB(ItemType _1, int _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_Character:
			return ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).CharacterDescStrKey);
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
			return ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).ItemDescStrKey);
		default:
			DebugUtility._0024Qdb("Cant find item des " + _1.ToString() + " " + _1);
			return "";
		}
	}

	public static string _0024lLB(ItemType _1, int _1)
	{
		switch (_1)
		{
		case ItemType.ItemType_Character:
			return ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1).NameStrKey);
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
			return ConfigDataUtils._0024MGb(ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).ItemNameStrKey);
		default:
			DebugUtility._0024Qdb("Cant find item name " + _1.ToString() + " " + _1);
			return "";
		}
	}

	public static string _0024LLB(ItemType _1, int _1)
	{
		return UIUtility.GetItemFrame(_0024JLB(_1, _1));
	}

	public static ItemFunType _0024mLB(ItemType _1, int _1)
	{
		switch (_1)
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
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1).FunType;
		default:
			DebugUtility._0024Qdb("Cant find item ItemFunType " + _1.ToString() + " " + _1);
			return ItemFunType.ItemFunType_None;
		}
	}

	public static List<BagItem> _0024MLB(IEnumerable<BagItem> _1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in _1)
		{
			if (item._0024uDb())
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
				list.Add(item._0024dhd());
			}
		}
		return list;
	}

	public static void _0024nLB(List<BagItem> _1, BagItem _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		bool flag = false;
		foreach (BagItem item in _1)
		{
			if (item.InstanceId == _1.InstanceId)
			{
				item.m_count += _1.m_count;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_1.Add(_1);
		}
	}

	public static void _0024NLB(List<BagItem> _1, IEnumerable<BagItem> _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			_0024nLB(_1, item);
		}
	}

	public static BagType _0024oLB(ItemType _1)
	{
		foreach (KeyValuePair<int, ConfigDataItemType2BagType> item in ConfigDataLoader.Instance.GetAllConfigDataItemType2BagType())
		{
			if (item.Value.ItemType == _1)
			{
				return item.Value.BagType;
			}
		}
		return BagType.BagType_None;
	}

	public static bool _0024OLB(ItemType _1)
	{
		switch (_1)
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

	public static List<ItemInfo> _0024pLB(IEnumerable<ItemInfo> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ItemInfo item in _1)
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

	public static InstanceBagItem _0024PLB(ItemType _1, int _1, InstanceBagItemInitInfo _1 = null)
	{
		long num = _0024QLB(_1);
		InstanceBagItem result = null;
		switch (_1)
		{
		case ItemType.ItemType_Soul:
		{
			SoulItemInfo soulItemInfo = new SoulItemInfo(ItemType.ItemType_Soul, _1, num);
			InstanceBagItemInitInfo4Soul instanceBagItemInitInfo4Soul = (InstanceBagItemInitInfo4Soul)_1;
			if (instanceBagItemInitInfo4Soul != null && instanceBagItemInitInfo4Soul.PropertyInfoList != null && instanceBagItemInitInfo4Soul.PropertyInfoList.Count > 0)
			{
				soulItemInfo.AdvanceProperties = instanceBagItemInitInfo4Soul.PropertyInfoList;
			}
			else
			{
				soulItemInfo.AdvanceProperties = _0024qLB(_1);
			}
			result = soulItemInfo;
			break;
		}
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_HomeSceneCustomizeObject:
		case ItemType.ItemType_FabaoLinbao:
			result = new InstanceBagItem(_1, _1, num);
			break;
		case ItemType.ItemType_HuanShouCrystal:
		{
			InstanceBagItemInitInfo4HuanShouCrystal instanceBagItemInitInfo4HuanShouCrystal = (InstanceBagItemInitInfo4HuanShouCrystal)_1;
			SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = new SBSectHuanShouCrystalItemInfo(_1, _1, num);
			ConfigDataSBSectHuanShouCrystalInfo configDataSBSectHuanShouCrystalInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalInfo(_1);
			if (configDataSBSectHuanShouCrystalInfo == null)
			{
				return null;
			}
			sBSectHuanShouCrystalItemInfo.InstanceInfo.CrystalId = _1;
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
				sBSectHuanShouCrystalTermInfo = SelfBuildHelper4HuanShou._0024THc(_0024QHb, configDataSBSectHuanShouCrystalInfo.Type, 1, null);
			}
			if (sBSectHuanShouCrystalTermInfo == null)
			{
				DebugUtility._0024rdb("Product HuanShou Crystal Generate Term Fail for " + _1);
				return null;
			}
			sBSectHuanShouCrystalItemInfo.InstanceInfo.TermList.Add(sBSectHuanShouCrystalTermInfo);
			int index = _0024QHb.Next(0, _0024rHb.Count);
			sBSectHuanShouCrystalItemInfo.InstanceInfo.OriginElement = _0024rHb.get_Item(index);
			result = sBSectHuanShouCrystalItemInfo;
			break;
		}
		}
		return result;
	}

	private static List<CommonPropertyInfo> _0024qLB(int _1)
	{
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1);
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
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(configDataItemInfo.Rarity);
		int num = Math.Min(list.Count, configDataSoulRarityInfo.Count);
		_0024QHb.ShuffleWithWeight(list, list2);
		Dictionary<int, int> property2Weight = new Dictionary<int, int>();
		List<CommonPropertyInfo> list3 = new List<CommonPropertyInfo>();
		for (int num2 = 0; num2 < num; num2++)
		{
			property2Weight.Clear();
			configDataSoulStoneInfo.SubGroup2Info.get_Item(list.get_Item(num2)).ForEach((ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo2) =>
			{
				property2Weight.set_Item(configDataSoulRandomPropertyInfo2.ID, configDataSoulRandomPropertyInfo2.Weight);
			});
			int randomBumberByAccumulateWeight = _0024QHb.GetRandomBumberByAccumulateWeight(property2Weight);
			ConfigDataSoulRandomPropertyInfo configDataSoulRandomPropertyInfo = ConfigDataLoader.Instance.GetConfigDataSoulRandomPropertyInfo(randomBumberByAccumulateWeight);
			list3.Add(new CommonPropertyInfo
			{
				Id = configDataSoulRandomPropertyInfo.PropertyId,
				Value = configDataSoulRandomPropertyInfo.PropertyValue
			});
		}
		return list3;
	}

	private static long _0024QLB(ItemType _1)
	{
		int num = Interlocked.Increment(ref _0024qHb);
		return _0024rLB(_1, num);
	}

	public static long _0024rLB(ItemType _1, int _1)
	{
		uint num = Convert.ToUInt32(_1);
		ulong num2 = Convert.ToUInt64(DateTime.Now.Ticks);
		return (long)((ulong)((long)_1 << 56) | (((num2 >> 24) & 0xFFFFFFFFFFFFL) << 17) | (num & 0x1FFFF));
	}
}
