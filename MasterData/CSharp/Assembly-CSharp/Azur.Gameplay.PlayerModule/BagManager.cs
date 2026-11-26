using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class BagManager : BasePlay<EBagEvent>
{
	public class DebtItem : IClass
	{
		public int itemType;

		public int itemId;

		public long itemNum;

		uint IClass.objIndex { get; set; }

		int IClass.version { get; set; }

		void IClass.OnReset()
		{
		}
	}

	public class BagItemData
	{
		public ulong guid;

		public int itemId;

		public int itemNum;

		public int deadTime;

		public int itemType;

		public Dictionary<string, object> exts;
	}

	public class SnackBagBase
	{
		public long guid;
	}

	public class SnackBagCostTipData
	{
		public ulong MountUid;

		public int ItemId;

		public string PetName;

		public string ItemName;

		public int SatietyGain;
	}

	public class PetEggDataInfo
	{
		public ulong guid;

		public int itemType;

		public uint itemId;

		public int itemNum;

		public string icon;

		public int isWild;

		public int quality;

		public uint[] eggAffix;
	}

	public class CapturePetBallInfo
	{
		public string name;

		public string icon;

		public int quality;

		public string desc;

		public int id;

		public int num;
	}

	public class CapturePetBallNumInfo
	{
		public int id;

		public int num;
	}

	private const int m_giftOneTimeUseMaxLimit = 1000;

	private const int m_giftForEquipOneTimeUseMaxLimit = 10;

	private static readonly Dictionary<BagConst.bagUseType, string> bagUseFuncMap = new Dictionary<BagConst.bagUseType, string>
	{
		{
			BagConst.bagUseType.fixGift,
			"pageBagUseGift"
		},
		{
			BagConst.bagUseType.randomGift,
			"pageBagUseGift"
		},
		{
			BagConst.bagUseType.selectGift,
			"pageBagUseGift"
		},
		{
			BagConst.bagUseType.fixedGiftPack,
			"pageBagUseGift"
		},
		{
			BagConst.bagUseType.randomGiftPack,
			"pageBagUseGift"
		},
		{
			BagConst.bagUseType.customizedGiftPack,
			"pageBagUseGift"
		},
		{
			BagConst.bagUseType.customizedSoulGiftPack,
			"pageBagSoulEssenceSelect"
		},
		{
			BagConst.bagUseType.customizedHeroGiftPack,
			"pageBagChoose"
		},
		{
			BagConst.bagUseType.hp,
			"pageBagUseFood"
		},
		{
			BagConst.bagUseType.starHealingAndHp,
			"pageBagUseFood"
		},
		{
			BagConst.bagUseType.starHealing,
			"pageBagUseFood"
		},
		{
			BagConst.bagUseType.resurrection,
			"pageBagUseFood"
		},
		{
			BagConst.bagUseType.buff,
			"pageBagUseFood"
		},
		{
			BagConst.bagUseType.fish,
			"pageBagUseExchange"
		},
		{
			BagConst.bagUseType.staminaRestore,
			"pageBagUseStamina"
		},
		{
			BagConst.bagUseType.potion,
			"pageBagUsePotion"
		}
	};

	private static readonly int[] SoulEssenceBoxItemIds = new int[3] { 1810001, 1810002, 1810003 };

	private Dictionary<int, int> m_shortcut2QuickItemBarItemIdDic = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();

	private HashSet<int> m_quickItemBarItemIdSet = AzurCollectionPool<HashSet<int>, int>.Get();

	private Dictionary<int, DebtItem> m_debtInfoDic = AzurCollectionPool<Dictionary<int, DebtItem>, KeyValuePair<int, DebtItem>>.Get();

	private float m_snackBagTipInterval = 2f;

	private TimerComponent m_snackBagTipTimer;

	public bool isInit;

	public int ForbiddenUse = 3;

	public Dictionary<ulong, BagItemData> itemDicByGuid = new Dictionary<ulong, BagItemData>();

	public Dictionary<int, List<ulong>> itemId2GuidListMap = new Dictionary<int, List<ulong>>();

	public Dictionary<int, BagItemData> itemDic = new Dictionary<int, BagItemData>();

	public Dictionary<int, SnackBagBase> mountSnackBag = new Dictionary<int, SnackBagBase>();

	public Dictionary<int, SnackBag> allSnackBag = new Dictionary<int, SnackBag>();

	public Queue<SnackBagCostTipData> snackBagCostTipQueue = new Queue<SnackBagCostTipData>();

	public bool snackBagCostTipShowing;

	public int scanUsingItemId;

	private static readonly List<int> PetCatchLensItemIds = new List<int> { 1800001, 1800002, 1800003 };

	private ExpireChange expireItemDic;

	protected override void OnCreate()
	{
		base.OnCreate();
		RegisterNetListener();
	}

	public static string GetPageNameByUseType(BagConst.bagUseType useType)
	{
		if (!bagUseFuncMap.TryGetValue(useType, out var value))
		{
			return null;
		}
		return value;
	}

	private void ShowNormalMsgByKey(string key)
	{
		string value = TDWordsTable.GetValue(key);
		if (!string.IsNullOrEmpty(value))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	public int GetMaxCanUseNum(int itemId, int? ownNumParam = null)
	{
		int num = ownNumParam ?? getItemNumByItemId(itemId);
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		if (data == null || data.useType != 16)
		{
			switch (data.useType)
			{
			case 1:
			case 2:
			case 3:
				return Math.Min(num, 1000);
			case 24:
			case 25:
			case 26:
			{
				int num2 = Math.Min(num, 10);
				if (!IsSoulEssenceBox(itemId))
				{
					return num2;
				}
				return Math.Min(num2, GetSoulEssenceBoxRemain());
			}
			default:
				return num;
			}
		}
		return GetMaxCanUseNumStamina(itemId, num);
	}

	private int GetMaxCanUseNumStamina(int itemId, int ownNum)
	{
		LuaTable table = LuaShitManager.GetTable("L_PlayerStore");
		int t = LuaShitManager.GetTable("L_Const").Get<LuaTable>("currencyType").Get<int>("stamina");
		long num = table.DoFunc<int, long>("getCurrencyNum", t);
		long num2 = table.DoFunc<long>("getStaminaLimit");
		if (!TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().HasKey(itemId))
		{
			return ownNum;
		}
		List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId, showErrorTips: false).useFunction;
		int num3 = ((useFunction != null && useFunction.Count > 0) ? useFunction.get_Item(0) : 0);
		if (num3 <= 0)
		{
			return ownNum;
		}
		long val = (long)Math.Ceiling((double)(num2 - num) / (double)num3);
		val = Math.Min(val, ownNum);
		return (int)Math.Max(1L, val);
	}

	private static bool IsSoulEssenceBox(int itemId)
	{
		return Array.IndexOf(SoulEssenceBoxItemIds, itemId) >= 0;
	}

	private int GetSoulEssenceBoxRemain()
	{
		int intVal = TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal;
		int soulEssenceListCount = AzurWorld.SoulEssenceMgr.getSoulEssenceListCount();
		return Math.Max(intVal - soulEssenceListCount, 1);
	}

	public Dictionary<int, BagItemData> getAllItem()
	{
		return itemDic;
	}

	public uint GetMaxCanUseNumFood(int itemId, ulong heroGuid = 0uL)
	{
		if (!TDBaseTable<TDFoodTable, TDFood, int>.GetInstance().HasKey(itemId))
		{
			return 1u;
		}
		TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId, showErrorTips: false);
		_ = data.foodType;
		List<List<int>> foodCharge = data.foodCharge;
		int charge = data.charge;
		double num = 0.0;
		double val = 0.0;
		if (heroGuid == 0L)
		{
			if (charge == 0)
			{
				return 1u;
			}
			val = CalculateTeamFoodCanUseNum(charge);
		}
		else
		{
			num = CalculateSingleHeroFoodFunc(foodCharge, heroGuid);
			if (num > 0.0)
			{
				long num2 = (long)Singleton<AttributeManager>.Instance.GetAttValueByHeroGuid(heroGuid, 5);
				long num3 = (long)AzurWorld.formationMgr.GetFormationHeroHp(heroGuid);
				val = Math.Ceiling((double)(num2 - num3) / num);
			}
		}
		int itemNum = getItemNum(itemId);
		return (uint)Math.Max(1.0, Math.Min(val, itemNum));
	}

	public BagItemData getItem(int itemId)
	{
		if (itemDic == null || itemId <= 0)
		{
			return null;
		}
		itemDic.TryGetValue(itemId, out var value);
		return value;
	}

	public int getItemNumByItemId(int itemId)
	{
		BagItemData item = getItem(itemId);
		int debtNum = GetDebtNum(itemId);
		if (item == null)
		{
			return -debtNum;
		}
		return item.itemNum - debtNum;
	}

	public BagItemData getItemByGuid(ulong guid)
	{
		if (itemDicByGuid == null || guid == 0L)
		{
			return null;
		}
		itemDicByGuid.TryGetValue(guid, out var value);
		return value;
	}

	private double CalculateTeamFoodCanUseNum(int charge)
	{
		LuaTable table = LuaShitManager.GetTable("L_StarHealingStore");
		if (table == null)
		{
			return 0.0;
		}
		LuaTable luaTable = table.DoFunc<LuaTable>("getCharge");
		if (luaTable == null)
		{
			return 0.0;
		}
		long num = table.DoFunc<long>("getMaxCharge");
		long num2 = luaTable.Get<long>("cur_value");
		if (charge <= 0)
		{
			return 0.0;
		}
		return Math.Ceiling((double)(num - num2) / (double)charge);
	}

	private double CalculateSingleHeroFoodFunc(List<List<int>> foodCharge, ulong heroGuid)
	{
		if (foodCharge == null || foodCharge.Count == 0)
		{
			return 0.0;
		}
		long num = (long)Singleton<AttributeManager>.Instance.GetAttValueByHeroGuid(heroGuid, 5);
		double num2 = 0.0;
		int num3 = (LuaShitManager.GetTable("L_Const")?.Get<LuaTable>("HPRechargeType"))?.Get<int>("HPRT_VALUE") ?? 0;
		for (int i = 0; i < foodCharge.Count; i++)
		{
			List<int> list = foodCharge.get_Item(i);
			if (list != null && list.Count >= 2)
			{
				int num4 = list.get_Item(0);
				int num5 = list.get_Item(1);
				num2 = ((num4 != num3) ? (num2 + (double)num5 / 10000.0 * (double)num) : (num2 + (double)num5));
			}
		}
		return num2;
	}

	public List<ulong> getGuidListByItemId(int itemId)
	{
		if (itemId2GuidListMap == null || itemId <= 0)
		{
			return null;
		}
		itemId2GuidListMap.TryGetValue(itemId, out var value);
		return value;
	}

	public int getItemNumByGuid(ulong guid)
	{
		return getItemByGuid(guid)?.itemNum ?? 0;
	}

	public int GetItemNumByGuid(ulong itemGuid)
	{
		return getItemNumByGuid(itemGuid);
	}

	public List<BagItemData> GetCommonItemByItemId(int itemId)
	{
		List<BagItemData> list = new List<BagItemData>();
		if (itemId <= 0 || itemId2GuidListMap == null || itemDicByGuid == null)
		{
			return list;
		}
		if (!itemId2GuidListMap.TryGetValue(itemId, out var value) || value == null || value.Count == 0)
		{
			return list;
		}
		foreach (ulong item in value)
		{
			if (itemDicByGuid.TryGetValue(item, out var value2) && value2 != null && TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(value2.itemId) != null)
			{
				list.Add(value2);
			}
		}
		list.Sort((BagItemData a, BagItemData b) => a.guid.CompareTo(b.guid));
		return list;
	}

	public List<int> GetStackCommonItemData(int itemId)
	{
		List<int> list = new List<int>();
		foreach (BagItemData item in GetCommonItemByItemId(itemId))
		{
			list.Add(item.itemNum);
		}
		return list;
	}

	public List<BagItemData> GetItemListByBgItemType(int itemType)
	{
		List<BagItemData> list = new List<BagItemData>();
		foreach (BagItemData value in itemDicByGuid.Values)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(value.itemId);
			if (data != null && data.type == itemType)
			{
				list.Add(value);
			}
		}
		list.Sort((BagItemData a, BagItemData b) =>
		{
			int num = a.itemId.CompareTo(b.itemId);
			return (num != 0) ? num : a.guid.CompareTo(b.guid);
		});
		return list;
	}

	public List<CapturePetBallInfo> GetAllCapturePetBall()
	{
		List<CapturePetBallInfo> list = new List<CapturePetBallInfo>();
		foreach (KeyValuePair<int, TDCommonItem> item in TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance())
		{
			TDCommonItem value = item.Value;
			if (value.id > 0 && value.type == 410)
			{
				int id = value.id;
				int itemNumByItemId = getItemNumByItemId(id);
				list.Add(new CapturePetBallInfo
				{
					name = (value.name?.ToString() ?? string.Empty),
					icon = ((value.icon != null && value.icon.Length != 0) ? value.icon[0] : string.Empty),
					quality = value.rarity,
					desc = (value.desc?.ToString() ?? string.Empty),
					id = id,
					num = itemNumByItemId
				});
			}
		}
		list.Sort((CapturePetBallInfo a, CapturePetBallInfo b) => a.id.CompareTo(b.id));
		return list;
	}

	public List<BagItemData> getAllItemListInBagByTag(int bagType, int bagSubType)
	{
		if (itemDic == null || itemDic.Count == 0)
		{
			return new List<BagItemData>();
		}
		bool flag = bagSubType > 0 && bagSubType != 201;
		List<BagItemData> list = new List<BagItemData>();
		foreach (BagItemData value in itemDic.Values)
		{
			if (value != null && value.itemId > 0)
			{
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(value.itemId);
				if (!(data == null) && data.bagType == bagType && (!flag || data.subType == bagSubType))
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public int getItemNum(int itemId)
	{
		BagItemData item = getItem(itemId);
		int debtNum = GetDebtNum(itemId);
		if (item == null)
		{
			return -debtNum;
		}
		return item.itemNum - debtNum;
	}

	public int GetDebtNum(int itemId)
	{
		int result = 0;
		if (m_debtInfoDic.ContainsKey(itemId))
		{
			long num = m_debtInfoDic.get_Item(itemId).itemNum;
			if (num > int.MaxValue)
			{
				MJLog.LogError("欠债超过int.MaxValue");
				num = 2147483647L;
			}
			result = (int)num;
		}
		return result;
	}

	public void setScanUsingItemId(int itemId)
	{
		scanUsingItemId = itemId;
	}

	public int getScanUsingItemId()
	{
		return scanUsingItemId;
	}

	public bool checkScanUsingItem(int itemId)
	{
		if (scanUsingItemId == 0)
		{
			return false;
		}
		return scanUsingItemId == itemId;
	}

	public int getCurScanDefultEquip()
	{
		if (PetCatchLensItemIds == null || PetCatchLensItemIds.Count == 0)
		{
			return 0;
		}
		foreach (int petCatchLensItemId in PetCatchLensItemIds)
		{
			if (getItemNumByItemId(petCatchLensItemId) > 0)
			{
				return petCatchLensItemId;
			}
		}
		return 0;
	}

	public SnackBag getSnackBag(int snackBagType)
	{
		if (allSnackBag == null)
		{
			return null;
		}
		allSnackBag.TryGetValue(snackBagType, out var value);
		return value;
	}

	public SnackSlot getSnackBagSlot(int snackType, int slotId)
	{
		SnackBag snackBag = getSnackBag(snackType);
		if (snackBag == null || snackBag.items == null)
		{
			return null;
		}
		if (slotId < 0 || slotId >= snackBag.items.Count)
		{
			return null;
		}
		return snackBag.items.get_Item(slotId);
	}

	public int getSnackBagThreshold(int snackType)
	{
		SnackBag snackBag = getSnackBag(snackType);
		if (snackBag == null)
		{
			if ((long)snackType == 2)
			{
				return TDGameTable.GetData("SATIETY_AUTOMATIC_USE_ROLE").intVal;
			}
			if ((long)snackType == 1)
			{
				return TDGameTable.GetData("SATIETY_AUTOMATIC_USE_MOUNT").intVal;
			}
			return 0;
		}
		return (int)snackBag.num;
	}

	public int GetItemIdOfQuickItemBarByShortcut(int quickItemBarShortcut)
	{
		if (m_shortcut2QuickItemBarItemIdDic.TryGetValue(quickItemBarShortcut, out var value))
		{
			return value;
		}
		return -1;
	}

	public int GetQuickItemBarShortcutByItemId(int itemId)
	{
		foreach (KeyValuePair<int, int> item in m_shortcut2QuickItemBarItemIdDic)
		{
			int key = item.Key;
			if (item.Value == itemId)
			{
				return key;
			}
		}
		return -1;
	}

	public bool IsItemInQuickItemBar(int itemId)
	{
		return m_quickItemBarItemIdSet.Contains(itemId);
	}

	public int GetFirstEmptyQuickItemBarShortcut()
	{
		for (int i = 1; i <= 6; i++)
		{
			if (!m_shortcut2QuickItemBarItemIdDic.ContainsKey(i))
			{
				return i;
			}
		}
		return -1;
	}

	public List<CellBasicItemParams> GetSoulEssenceDataList()
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		List<SoulEssenceManager.SoulessenceItem> soulEssenceList = AzurWorld.SoulEssenceMgr.getSoulEssenceList();
		if (soulEssenceList == null)
		{
			return list;
		}
		int itemType = 9;
		foreach (SoulEssenceManager.SoulessenceItem item in soulEssenceList)
		{
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(item.soulEssenceId);
			if (data.id != 0)
			{
				string customIcon = string.Empty;
				if (data.icon != null && data.icon.Length > 1)
				{
					customIcon = data.icon[1];
				}
				else if (data.icon != null && data.icon.Length != 0)
				{
					customIcon = data.icon[0];
				}
				list.Add(new CellBasicItemParams
				{
					itemType = itemType,
					guid = (ulong)item.guid,
					itemId = item.soulEssenceId,
					customIcon = customIcon,
					qualityLineActive = true,
					noTip = true,
					limitType = 1
				});
			}
		}
		return list;
	}

	public List<CellBasicItemParams> GetAccessoryDataList(int? selectSubType = null)
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		int? num = null;
		if (selectSubType.HasValue)
		{
			num = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(selectSubType.Value).value;
		}
		Dictionary<int, AccessoryManager.AccessoryItem> heroAccessory = AzurWorld.AccessoryMgr.getHeroAccessory();
		if (heroAccessory == null || heroAccessory.Count == 0)
		{
			return list;
		}
		int itemType = 15;
		foreach (KeyValuePair<int, AccessoryManager.AccessoryItem> item in heroAccessory)
		{
			AccessoryManager.AccessoryItem value = item.Value;
			TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(value.accessoryId);
			if (data.id != 0 && (!selectSubType.HasValue || !num.HasValue || data.type == num.Value))
			{
				list.Add(new CellBasicItemParams
				{
					itemType = itemType,
					guid = (ulong)value.guid,
					itemId = value.accessoryId,
					qualityLineActive = true,
					noTip = true,
					limitType = 1
				});
			}
		}
		return list;
	}

	public List<CellBasicItemParams> GetTaskPropDataList()
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		List<Lens.Gameplay.UI.TaskItem> taskItems = AzurWorld.TaskMgr.GetTaskItems();
		if (taskItems == null || taskItems.Count == 0)
		{
			return list;
		}
		int itemType = 20;
		foreach (Lens.Gameplay.UI.TaskItem item in taskItems)
		{
			uint itemId = (uint)item.itemId;
			TDTaskItem data = TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData((int)itemId);
			if (data.id != 0 && data.inBag == 1 && item.itemNum != 0)
			{
				string customIcon = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
				list.Add(new CellBasicItemParams
				{
					guid = itemId,
					itemId = (int)itemId,
					itemType = itemType,
					itemNum = item.itemNum,
					customIcon = customIcon,
					qualityLineActive = true,
					noTip = true,
					limitType = 1
				});
			}
		}
		list.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
		{
			int rarity = TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(a.itemId).rarity;
			int rarity2 = TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetData(b.itemId).rarity;
			int num = -rarity.CompareTo(rarity2);
			return (num != 0) ? num : a.guid.CompareTo(b.guid);
		});
		return list;
	}

	public List<CellBasicItemParams> GetPetEggDataList()
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		LuaTable luaTable = table.DoFunc<LuaTable>("csGetPetEggList");
		if (luaTable == null)
		{
			return list;
		}
		int itemType = 14;
		int length = luaTable.Length;
		Dictionary<(uint, string), PetEggDataInfo> dictionary = new Dictionary<(uint, string), PetEggDataInfo>();
		for (int i = 1; i <= length; i++)
		{
			LuaTable luaTable2 = luaTable.Get<LuaTable>(i);
			if (luaTable2 == null)
			{
				continue;
			}
			ulong num = luaTable2.Get<ulong>("guid");
			if (table.DoFunc<ulong, bool>("checkIsEggHatch", num))
			{
				continue;
			}
			uint num2 = luaTable2.Get<uint>("configId");
			if (TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().HasKey((int)num2))
			{
				TDPetEgg tpl = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData((int)num2, showErrorTips: false);
				string eggImgIcon = TDPetEggTable.GetEggImgIcon(in tpl);
				LuaTable luaTable3 = luaTable2.Get<LuaTable>("main_parents");
				int isWild = ((luaTable3 == null || luaTable3.Length == 0) ? 1 : 0);
				PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData((uint)num);
				uint[] array = null;
				if (eggData != null && eggData.affixList != null)
				{
					array = eggData.affixList.ToArray();
				}
				if (array != null)
				{
					Array.Sort(array);
				}
				string item = ((array != null) ? string.Join(",", array) : "");
				if (dictionary.TryGetValue((num2, item), out var value))
				{
					value.itemNum++;
					continue;
				}
				dictionary.set_Item((num2, item), new PetEggDataInfo
				{
					guid = num,
					itemType = itemType,
					itemId = num2,
					icon = eggImgIcon,
					isWild = isWild,
					quality = tpl.rarity,
					itemNum = 1
				});
			}
		}
		List<PetEggDataInfo> list2 = new List<PetEggDataInfo>(dictionary.Values);
		list2.Sort((PetEggDataInfo a, PetEggDataInfo b) =>
		{
			int num3 = -a.quality.CompareTo(b.quality);
			if (num3 != 0)
			{
				return num3;
			}
			num3 = a.itemId.CompareTo(b.itemId);
			return (num3 != 0) ? num3 : a.guid.CompareTo(b.guid);
		});
		foreach (PetEggDataInfo item2 in list2)
		{
			list.Add(new CellBasicItemParams
			{
				guid = item2.guid,
				itemType = itemType,
				itemId = (int)item2.itemId,
				itemNum = item2.itemNum,
				customIcon = item2.icon,
				qualityLineActive = true,
				noTip = true,
				limitType = 1
			});
		}
		return list;
	}

	public List<CellBasicItemParams> GetCommonItemDataList(int? bagType = null, int? subType = null)
	{
		List<CellBasicItemParams> list = new List<CellBasicItemParams>();
		if (itemDicByGuid == null || itemDicByGuid.Count == 0)
		{
			return list;
		}
		int num = 3;
		foreach (BagItemData value in itemDicByGuid.Values)
		{
			if (value == null || value.itemId <= 0 || value.itemNum <= 0 || value.itemType != num)
			{
				continue;
			}
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(value.itemId);
			if (!(data == null) && (!bagType.HasValue || data.bagType == bagType.Value) && (!subType.HasValue || subType.Value <= 0 || subType.Value == 201 || data.subType == subType.Value))
			{
				string customIcon = string.Empty;
				if (data.icon != null && data.icon.Length != 0)
				{
					customIcon = data.icon[0];
				}
				list.Add(new CellBasicItemParams
				{
					guid = value.guid,
					itemId = value.itemId,
					itemType = num,
					itemNum = value.itemNum,
					customIcon = customIcon,
					deadTime = value.deadTime,
					qualityLineActive = true,
					noTip = true,
					limitType = 1
				});
			}
		}
		return list;
	}

	public bool isLimitItem(int itemId)
	{
		return TDCommonTimelimitItemTable.IsExpiredItem(itemId);
	}

	public bool isHasLimitItems()
	{
		int num = (int)TimeUtility.NowServer;
		if (itemDic != null && itemDic.Count > 0)
		{
			foreach (KeyValuePair<int, BagItemData> item in itemDic)
			{
				BagItemData value = item.Value;
				if (value != null && value.itemId > 0 && value.itemNum > 0 && value.deadTime > 0 && value.deadTime > num)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsHasLimitItembyType(int? bagType = null, int? subType = null)
	{
		List<BagItemData> allItemListInBagByTag = getAllItemListInBagByTag(bagType.GetValueOrDefault(), subType.GetValueOrDefault());
		for (int i = 0; i < allItemListInBagByTag.Count; i++)
		{
			int num = (int)TimeUtility.NowServer;
			if (allItemListInBagByTag.get_Item(i).deadTime > num)
			{
				return true;
			}
		}
		return false;
	}

	public string GetFoodBuff(int itemId)
	{
		if (getItem(itemId) == null)
		{
			return string.Empty;
		}
		switch (TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).type)
		{
		case 355:
		{
			int foodType = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId).foodType;
			return $"UI/Atlas/FoodType/tex_icon_foodtype_tag_0{foodType}.png";
		}
		case 701:
		{
			int medicinType = TDBaseTable<TDMedicineTable, TDMedicine, int>.GetData(itemId).medicinType;
			if (medicinType != 0)
			{
				return $"UI/Atlas/MedicineType/tex_icon_medicineType_tag_0{medicinType}.png";
			}
			break;
		}
		}
		return string.Empty;
	}

	public SnackSlot GetSnackBagSlot(int snackType, int slotId)
	{
		SnackBag snackBag = getSnackBag(snackType);
		if (snackBag == null || snackBag.items == null)
		{
			return null;
		}
		if (slotId < 0 || slotId >= snackBag.items.Count)
		{
			return null;
		}
		return snackBag.items.get_Item(slotId);
	}

	public bool GetIsSnackBagSlotEmpty(int snackType, int slotId)
	{
		SnackBag snackBag = getSnackBag(snackType);
		if (snackBag == null || snackBag.items == null)
		{
			return true;
		}
		if (slotId < 0 || slotId >= snackBag.items.Count)
		{
			return true;
		}
		SnackSlot snackSlot = snackBag.items.get_Item(slotId);
		if (snackSlot != null)
		{
			return snackSlot.itemId == 0;
		}
		return true;
	}

	public SnackBag GetSnackBag(int snackBagType)
	{
		if (allSnackBag == null)
		{
			return null;
		}
		allSnackBag.TryGetValue(snackBagType, out var value);
		return value;
	}

	public int GetSnackBagThreshold(int snackType)
	{
		SnackBag snackBag = getSnackBag(snackType);
		if (snackBag == null)
		{
			if ((long)snackType == 2)
			{
				return TDGameTable.GetData("SATIETY_AUTOMATIC_USE_ROLE").intVal;
			}
			if ((long)snackType == 1)
			{
				return TDGameTable.GetData("SATIETY_AUTOMATIC_USE_MOUNT").intVal;
			}
			return 0;
		}
		return (int)snackBag.num;
	}

	public ExpireChange getExpiredItems()
	{
		return expireItemDic;
	}

	private void RegisterNetListener()
	{
		ListenNetMsg(CSProtoIDType.CSProtoItemExpireChangeNtf, OnSyncExpiredItems);
		ListenNetMsg(CSProtoIDType.CSProtoAllSnackBagInfoSync, OnSocket_CSProtoAllSnackBagInfoSync);
		ListenNetMsg(CSProtoIDType.CSProtoShortcutDataSync, OnSocket_CSProtoShortcutDataSync);
		ListenNetMsg(CSProtoIDType.SCProtoMallDebtPackSync, OnSocket_SCProtoMallDebtPackSync);
		ListenNetMsg(CSProtoIDType.CSProtoSnackBagCostNotify, OnSocket_CSProtoSnackBagCostNotify);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	private void OnSyncExpiredItems(int errorcode, object msgdata)
	{
		expireItemDic = msgdata as ExpireChange;
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.ExpiredItemsChange);
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		if (args.GetString(0) == "PageMountSnackBag")
		{
			TryShowNextSnackBagCostTip(panelCloseCb: true);
		}
	}

	private void OnSocket_CSProtoAllSnackBagInfoSync(int errorcode, object msgdata)
	{
		if (msgdata is AllSnackBagInfo data)
		{
			rsp_allSnackBagInfoSync(data);
		}
	}

	private void OnSocket_CSProtoSnackBagCostNotify(int errorcode, object msgdata)
	{
		if (msgdata is SCSnackBagCostNotify notify)
		{
			OnReceiveAllSnackBagInfoBefore(notify);
		}
	}

	private void OnReceiveAllSnackBagInfoBefore(SCSnackBagCostNotify notify)
	{
		if (notify == null || notify.costItems == null || notify.costItems.Count == 0 || notify.bagType != 1)
		{
			return;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(StoreManager.GetStore<PetStore>().GetPet(notify.targetId)?.configId ?? 0);
		string petName = ((data != null) ? data.name.value : null);
		if (UIManager.GetPageStatus("PageMountSnackBag") != EUIStatus.Showed)
		{
			AzurWorld.mountMgr.PlayMountSnackRecoverEffect(notify.targetId);
		}
		uint num = notify.satietyVal;
		if (num == 0)
		{
			return;
		}
		foreach (SnackSlot costItem in notify.costItems)
		{
			if (costItem != null)
			{
				int itemId = (int)costItem.itemId;
				TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
				TDFood data3 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
				int num2 = ((data3 != null) ? (data3.satietyScore * (int)costItem.itemNum) : ((int)costItem.itemNum));
				int num3 = (int)Mathf.Max(0f, Math.Min(num2, num));
				if (num3 > 0)
				{
					num = (uint)Mathf.Max(0, (int)num - num3);
					snackBagCostTipQueue.Enqueue(new SnackBagCostTipData
					{
						MountUid = notify.targetId,
						ItemId = itemId,
						PetName = petName,
						ItemName = ((data2 != null) ? data2.name.value : null),
						SatietyGain = num3
					});
				}
			}
		}
		TryShowNextSnackBagCostTip();
	}

	private void TryShowNextSnackBagCostTip(bool panelCloseCb = false)
	{
		if (snackBagCostTipShowing || snackBagCostTipQueue == null || snackBagCostTipQueue.Count == 0 || UIManager.GetPageStatus("PageMountSnackBag") == EUIStatus.Showed)
		{
			return;
		}
		SnackBagCostTipData snackBagCostTipData = snackBagCostTipQueue.Dequeue();
		if (panelCloseCb)
		{
			AzurWorld.mountMgr.PlayMountSnackRecoverEffect(snackBagCostTipData.MountUid);
		}
		snackBagCostTipShowing = true;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(0, snackBagCostTipData.PetName);
		luaTable.Set(1, snackBagCostTipData.ItemName);
		luaTable.Set(2, snackBagCostTipData.SatietyGain);
		float num = TDGameTable.QueryFloat(ConstType.EFFECT_TO_TIP_INTERVAL_SEC);
		if (num > 0f)
		{
			DelayShowSnackBagTips(luaTable, num, () =>
			{
				snackBagCostTipShowing = false;
				DelayShowNextSnackBagCostTip(m_snackBagTipInterval);
			});
		}
		else
		{
			LuaShitManager.FlyMsgManager.DoAction("showNormalMsgByKey", "ui_kibo_snackbag_tips3_notice", luaTable);
			DelayShowNextSnackBagCostTip(m_snackBagTipInterval);
		}
	}

	private void DelayShowNextSnackBagCostTip(float delaySec)
	{
		if (m_snackBagTipTimer == null)
		{
			m_snackBagTipTimer = new TimerComponent();
		}
		m_snackBagTipTimer.AddTimerOnce("SnackBagNextTip", (float dt) =>
		{
			snackBagCostTipShowing = false;
			TryShowNextSnackBagCostTip();
		}, delaySec);
	}

	private void OnSocket_CSProtoShortcutDataSync(int errorCode, object msgData)
	{
		rsp_shortcutDataSync(msgData as SCShortcutBaseSync);
	}

	private void OnSocket_SCProtoMallDebtPackSync(int errorCode, object msgData)
	{
		rsp_mallDebtPackSync(msgData as DebtPackInfo);
	}

	public void ReqUseItem(int itemId, uint itemNum = 1u, ulong[] args = null, Action<Rewards> callback = null, bool dontShowReward = false)
	{
		CSUseItem cSUseItem = ProtoFactory.Get<CSUseItem>();
		cSUseItem.itemid = (uint)itemId;
		cSUseItem.num = itemNum;
		cSUseItem.args = args;
		NetManager.SendMessage(CSProtoIDType.CSProtoUseItem, cSUseItem, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				if (msgData == null)
				{
					callback?.Invoke(null);
				}
				else
				{
					TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
					switch ((BagConst.bagUseType)data.useType)
					{
					case BagConst.bagUseType.foodBook:
					{
						LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
						luaTable.Set(0, data.name);
						LuaShitManager.FlyMsgManager.DoAction("showNormalMsgByKey", "notice_bag_cookbook", luaTable);
						break;
					}
					case BagConst.bagUseType.techPoint:
						HomeUtil.OpenHomeTechPointTip();
						break;
					case BagConst.bagUseType.monthCard:
						StoreManager.GetStore<ShopStore>().ReqPopupRewards();
						break;
					}
					if (msgData is Rewards rewards)
					{
						if (rewards.rewards != null && !dontShowReward)
						{
							LuaShitManager.GetTable("L_RewardManager").DoAction("ShowReward", rewards.rewards, rewards.src);
						}
						_ = rewards.seq;
						if (rewards.seq != 0 && args != null && args.Length > 1)
						{
							LuaTable value = LuaShitManager.GetTable("L_PetStore").DoFunc<ulong, ulong, LuaTable>("getPetGene", args[0], rewards.seq);
							if (data.type == 406)
							{
								LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
								luaOptions.table.Set("gene", value);
								UIManager.Open("pageGeneLvUp", luaOptions);
							}
							else if (data.type == 408 && !string.IsNullOrEmpty(TDSkillLevelTable.GetSkillLevel((int)rewards.seq, 1).id))
							{
								LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
								luaOptions2.table.Set("gene", value);
								UIManager.Open("pageGeneReward", luaOptions2);
							}
						}
						if (callback != null)
						{
							Rewards rewards2 = rewards;
							DataUtil.ParseRewardConfig(rewards2.rewards, needSort: true);
							callback(rewards2);
						}
					}
					else
					{
						string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(errorCode);
						AzurWorld.FlymsgManager.ShowNormalMsg(nameByErrCode);
						callback?.Invoke(null);
					}
				}
			}
		});
	}

	public void ReqBatchUseItem(List<int> itemIdList, List<int> itemNumList, List<ulong[]> args, bool isShowReward = true, Action<Rewards> callback = null)
	{
		if (itemIdList == null || itemNumList == null || itemIdList.Count == 0 || itemIdList.Count != itemNumList.Count)
		{
			callback?.Invoke(null);
			return;
		}
		CSBatchUseItem cSBatchUseItem = ProtoFactory.Get<CSBatchUseItem>();
		for (int i = 0; i < itemIdList.Count; i++)
		{
			if (itemIdList.get_Item(i) > 0 && itemNumList.get_Item(i) > 0)
			{
				CSUseItem cSUseItem = ProtoFactory.Get<CSUseItem>();
				cSUseItem.itemid = (uint)itemIdList.get_Item(i);
				cSUseItem.num = (uint)itemNumList.get_Item(i);
				cSUseItem.args = ((args != null && i < args.Count) ? args.get_Item(i) : null);
				cSBatchUseItem.items.Add(cSUseItem);
			}
		}
		if (cSBatchUseItem.items.Count == 0)
		{
			callback?.Invoke(null);
			return;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoBatchUseItem, cSBatchUseItem, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				if (msgData is Rewards rewards)
				{
					DataUtil.ParseRewardConfig(rewards.rewards, needSort: true);
					if ((rewards.rewards != null) & isShowReward)
					{
						List<WorldRewardData> list = new List<WorldRewardData>();
						WorldHelper.GetRewardData(rewards, list);
						if (list.Count > 0)
						{
							WorldAdapter.showRewards(list, isFly: false, null, rewards.src);
						}
					}
					if (callback != null)
					{
						callback(rewards);
					}
				}
				else
				{
					callback?.Invoke(null);
				}
			}
			else
			{
				callback?.Invoke(null);
			}
		});
	}

	public void reqExchangeItem(LuaTable paramTable, Action<LuaTable> callback = null, bool disableRewardPage = false)
	{
		if (paramTable == null)
		{
			callback?.Invoke(null);
			return;
		}
		CSExchangeItemReq cSExchangeItemReq = ProtoFactory.Get<CSExchangeItemReq>();
		cSExchangeItemReq.itemId = paramTable.Get<uint>("itemId");
		cSExchangeItemReq.itemType = paramTable.Get<uint>("itemType");
		if (paramTable.ContainsKey("itemNum"))
		{
			cSExchangeItemReq.itemNum = paramTable.Get<uint>("itemNum");
		}
		else
		{
			cSExchangeItemReq.itemNum = 1u;
		}
		if (cSExchangeItemReq.itemType == 10 && (cSExchangeItemReq.itemId == 901 || cSExchangeItemReq.itemId == 902))
		{
			CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
			cSUint.u32 = cSExchangeItemReq.itemNum;
			NetManager.SendMessage(CSProtoIDType.CSProtoMallExchangeDiamond, cSUint, (int errCode, object rspData) =>
			{
				if (errCode == 0)
				{
					Rewards rewards = rspData as Rewards;
					List<WorldRewardData> list = new List<WorldRewardData>();
					WorldHelper.GetRewardData(rewards, list);
					if (list.Count != 0)
					{
						WorldAdapter.ShowCommonRewardsWithShowType(list, 3);
					}
					callback?.Invoke(null);
				}
			});
			return;
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoExchangeItem, cSExchangeItemReq, (int errCode, object rspData) =>
		{
			if (errCode == 0)
			{
				if (rspData is Rewards { rewards: not null } rewards)
				{
					List<WorldRewardData> list = new List<WorldRewardData>();
					WorldHelper.GetRewardData(rewards, list);
					if (list.Count > 0)
					{
						WorldAdapter.showRewards(list, isFly: false, null, rewards.src);
					}
				}
				callback?.Invoke(null);
			}
			else
			{
				string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(errCode);
				AzurWorld.FlymsgManager.ShowNormalMsg(nameByErrCode);
				callback?.Invoke(null);
			}
		});
	}

	public void UseBagItem(int itemId, ulong guid, Action callback = null)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		BagConst.bagUseType useType = (BagConst.bagUseType)data.useType;
		switch (useType)
		{
		case BagConst.bagUseType.capturePet:
		{
			if (!LuaShitManager.GetTable("L_PetManager").DoFunc<bool>("judgeCanCatchPet"))
			{
				callback?.Invoke();
				return;
			}
			int rarity = data.rarity;
			long num = LuaShitManager.GetTable("L_PlayerStore").DoFunc<long>("getPlayerId");
			PlayerPrefsUtility.SetInt(string.Format("{0}_{1}", num, "SelectedCapturePetBall"), rarity, forceNoEncrypt: true);
			LuaShitManager.GetTable("L_PlayerManager").DoAction("firePetCatch");
			callback?.Invoke();
			return;
		}
		case BagConst.bagUseType.scan:
		{
			int lastScanId = getScanUsingItemId();
			bool flag = checkScanUsingItem(itemId);
			int targetItemId = ((!flag) ? itemId : 0);
			CSMovePetLenReq cSMovePetLenReq = ProtoFactory.Get<CSMovePetLenReq>();
			cSMovePetLenReq.itemId = (uint)targetItemId;
			NetManager.SendMessage(CSProtoIDType.CSProtoMovePetLen, cSMovePetLenReq, (int errCode, object msgData) =>
			{
				if (errCode == 0)
				{
					setScanUsingItemId(targetItemId);
					if (targetItemId != 0)
					{
						string data2 = string.Format(TDWordsTable.GetValue("notice_lens_working"), TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(targetItemId).name);
						AzurWorld.FlymsgManager.ShowNormalMsg(data2);
					}
					EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.BagScanChange, VarList.Get().AddInt(lastScanId).AddInt(itemId)
						.AddBool(targetItemId != 0));
				}
				callback?.Invoke();
			});
			return;
		}
		case BagConst.bagUseType.monthCard:
		{
			int systemId3 = 64;
			if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemId3))
			{
				callback?.Invoke();
				return;
			}
			string value3 = data.name.value;
			string txtContent3 = string.Format(TDWordsTable.GetValue("notice_monthly_card_item"), value3);
			PageCommonTipParams pageCommonTipParams3 = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams3.txtContent = txtContent3;
			pageCommonTipParams3.confirmCallback = () =>
			{
				if (StoreManager.GetStore<MonthCardStore>().CheckAndShowPurchaseLimit())
				{
					callback?.Invoke();
				}
				else
				{
					ReqUseItem(itemId, 1u, null, (Rewards rewards) =>
					{
						callback?.Invoke();
					});
				}
			};
			pageCommonTipParams3.cancelCallback = () =>
			{
				callback?.Invoke();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams3);
			return;
		}
		case BagConst.bagUseType.battlePass:
		{
			int systemId2 = 65;
			if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemId2))
			{
				callback?.Invoke();
				return;
			}
			string value2 = data.name.value;
			string txtContent2 = string.Format(TDWordsTable.GetValue("notice_battle_pass_advanced_item"), value2);
			PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams2.txtContent = txtContent2;
			pageCommonTipParams2.confirmCallback = () =>
			{
				if (StoreManager.GetStore<BattlePassStore>().CheckAndShowPurchaseLimit())
				{
					callback?.Invoke();
				}
				else
				{
					ReqUseItem(itemId, 1u, null, (Rewards rewards) =>
					{
						callback?.Invoke();
					});
				}
			};
			pageCommonTipParams2.cancelCallback = () =>
			{
				callback?.Invoke();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams2);
			return;
		}
		case BagConst.bagUseType.battlePassPremium:
		{
			int systemId = 65;
			if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemId))
			{
				callback?.Invoke();
				return;
			}
			string value = data.name.value;
			string txtContent = string.Format(TDWordsTable.GetValue("notice_battle_pass_luxury_item"), value);
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = txtContent;
			pageCommonTipParams.confirmCallback = () =>
			{
				if (StoreManager.GetStore<BattlePassStore>().CheckAndShowPurchaseLimit())
				{
					callback?.Invoke();
				}
				else
				{
					ReqUseItem(itemId, 1u, null, (Rewards rewards) =>
					{
						callback?.Invoke();
					});
				}
			};
			pageCommonTipParams.cancelCallback = () =>
			{
				callback?.Invoke();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return;
		}
		}
		string pageNameByUseType = GetPageNameByUseType(useType);
		if (!string.IsNullOrEmpty(pageNameByUseType))
		{
			switch (useType)
			{
			case BagConst.bagUseType.customizedHeroGiftPack:
			{
				PageBagChooseOptions pageBagChooseOptions = ClassManager.Get<PageBagChooseOptions>();
				pageBagChooseOptions.itemId = itemId;
				UIManager.Open(pageNameByUseType, pageBagChooseOptions);
				break;
			}
			case BagConst.bagUseType.customizedSoulGiftPack:
				if (BattlePassStore.CheckIsBattlePassSoulEssenceSelectItem(3, itemId))
				{
					BattlePassSoulEssenceSelectOptions battlePassSoulEssenceSelectOptions = ClassManager.Get<BattlePassSoulEssenceSelectOptions>();
					battlePassSoulEssenceSelectOptions.itemId = itemId;
					UIManager.Open("pageBattlePassSoulEssenceSelect", battlePassSoulEssenceSelectOptions);
				}
				else
				{
					PageStarSoulEssenceSelectOptions pageStarSoulEssenceSelectOptions = ClassManager.Get<PageStarSoulEssenceSelectOptions>();
					pageStarSoulEssenceSelectOptions.itemId = itemId;
					UIManager.Open(pageNameByUseType, pageStarSoulEssenceSelectOptions);
				}
				break;
			default:
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("guid", guid);
				luaOptions.table.Set("itemId", itemId);
				luaOptions.table.Set("callback", callback);
				UIManager.Open(pageNameByUseType, luaOptions);
				break;
			}
			}
		}
		else if (TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>.GetData((int)useType).useType == 1)
		{
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions2.table.Set("itemId", itemId);
			if (callback != null)
			{
				luaOptions2.table.Set("callback", callback);
			}
			UIManager.Open("pageBagUseCommon", luaOptions2);
		}
		else if (useType == BagConst.bagUseType.detector)
		{
			UseDetectorItem(itemId, callback);
		}
		else
		{
			ReqUseItem(itemId, 1u, null, (Rewards luaTable) =>
			{
				callback?.Invoke();
			});
		}
	}

	public void UseBagItem_QuickItemBar(int itemId, ulong guid, Action callback = null)
	{
		TDQuickbarItem data = TDBaseTable<TDQuickbarItemTable, TDQuickbarItem, int>.GetData(itemId);
		if (data == null)
		{
			MJLog.LogError("[快捷道具栏] 使用了一个不该在道具栏内的道具 itemId:{0}", itemId, ELogModule.Home);
		}
		else if (data.isQuickBarNeedConfirm == 1)
		{
			UseBagItem(itemId, guid, callback);
		}
		else
		{
			UseBagItem_QuickItemBar_NoSelectPage(itemId, callback);
		}
	}

	private void UseBagItem_QuickItemBar_NoSelectPage(int itemId, Action callback = null)
	{
		switch ((BagConst.bagUseType)TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).useType)
		{
		case BagConst.bagUseType.buff:
			ReqUseItem(itemId, 1u, new ulong[2], (Rewards luaTable) =>
			{
				callback?.Invoke();
			});
			break;
		case BagConst.bagUseType.potion:
			UseBagItem_QuickItemBar_NoSelectPage_ReqUsePotion(itemId, callback);
			break;
		case BagConst.bagUseType.detector:
			UseDetectorItem(itemId, null, callback);
			break;
		default:
			MJLog.LogError("[快捷道具栏] 意料之外的使用类型道具 itemId:{0}", itemId, ELogModule.Home);
			break;
		}
	}

	private void UseBagItem_QuickItemBar_NoSelectPage_ReqUsePotion(int itemId, Action callback = null)
	{
		TDMedicine data = TDBaseTable<TDMedicineTable, TDMedicine, int>.GetData(itemId);
		if (data == null)
		{
			MJLog.LogError("[快捷道具栏] 使用了一个无 medicine 配置的药品道具 itemId:{0}", itemId, ELogModule.Home);
			return;
		}
		FormationManager formationMgr = AzurWorld.formationMgr;
		uint curFormationType = formationMgr.GetCurFormationType();
		uint usingTeamIndex = formationMgr.GetUsingTeamIndex(curFormationType);
		List<ulong> formationPosData = formationMgr.GetFormationPosData(curFormationType, usingTeamIndex);
		if (data.medicineTarget == 1)
		{
			ReqUseItem(itemId, 1u, new ulong[1] { formationPosData.SafeGetData(0) }, (Rewards luaTable) =>
			{
				callback?.Invoke();
			});
		}
		else
		{
			ReqUseItem(itemId, 1u, formationPosData.ToArray(), (Rewards luaTable) =>
			{
				callback?.Invoke();
			});
		}
	}

	public void UseDetectorItem(int itemId, Action callback = null, Action successCallback = null)
	{
		AzurWorld.service.map.mapObjectDetect.FindNearestUncompletedWorldObject(itemId, (MapObjectDetect.EObjectCheckResult success, int mapId) =>
		{
			switch (success)
			{
			case MapObjectDetect.EObjectCheckResult.Success:
				if (mapId == 0)
				{
					ShowNormalMsgByKey("notice_map_track_item_used_failed");
				}
				else
				{
					LuaShitManager.FlyMsgManager.DoFunc<string, string>("showNormalMsgByKey", "notice_map_track_item_used_succeed");
					UIManager.Close("pageBag");
					UIManager.Close("pageMainMenu");
					MapNodeBase trackNode = StoreManager.GetStore<MapStore>().SetMapDetectorTraceWithNode(itemId, mapId);
					UIManager.Open("pageBigMap", new PageBigMapOptions
					{
						trackNode = trackNode
					});
					successCallback?.Invoke();
				}
				return;
			case MapObjectDetect.EObjectCheckResult.UseItemLimitInMap:
				ShowNormalMsgByKey("notice_map_track_item_used_map_not_match");
				break;
			}
			callback?.Invoke();
		});
	}

	public void rsp_syncBagInfo(BagInfo bagInfo)
	{
		if (bagInfo == null || bagInfo.items == null)
		{
			return;
		}
		List<Protocal.Cs.CommonItem> items = bagInfo.items;
		HashSet<int> hashSet = new HashSet<int>();
		if (items.Count > 0)
		{
			for (int i = 0; i < items.Count; i++)
			{
				Protocal.Cs.CommonItem commonItem = items.get_Item(i);
				int num = (int)commonItem.itemid;
				ulong guid = commonItem.guid;
				if (num == 0 && itemDicByGuid.TryGetValue(guid, out var value))
				{
					num = value.itemId;
				}
				hashSet.Add(num);
				if (commonItem.itemnum < 1)
				{
					if (itemDicByGuid.ContainsKey(guid))
					{
						itemDicByGuid.Remove(guid);
					}
					if (itemId2GuidListMap.TryGetValue(num, out var value2))
					{
						value2.Remove(guid);
						if (value2.Count == 0)
						{
							itemId2GuidListMap.Remove(num);
						}
					}
					continue;
				}
				if (!itemDicByGuid.TryGetValue(guid, out var value3))
				{
					value3 = new BagItemData
					{
						guid = guid,
						itemId = num,
						itemNum = 0,
						deadTime = 0,
						itemType = 0
					};
					itemDicByGuid.set_Item(guid, value3);
					if (!itemId2GuidListMap.TryGetValue(num, out var value4))
					{
						value4 = new List<ulong>();
						itemId2GuidListMap.set_Item(num, value4);
					}
					if (!value4.Contains(guid))
					{
						value4.Add(guid);
					}
					AzurWorld.RedDotMgr.MarkDirtyTree("HeroHead_%s");
				}
				value3.itemNum = (int)commonItem.itemnum;
				value3.deadTime = (int)commonItem.deadtime;
				value3.itemType = (int)((commonItem.itemtype == 0) ? 3 : commonItem.itemtype);
			}
		}
		foreach (int item in hashSet)
		{
			RebuildItemDicEntry(item);
		}
		RefreshShortcutDataOnSyncBagInfo();
		isInit = true;
		VarList varList = VarList.Get();
		varList.AddObject(bagInfo.items);
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.BagChange, varList);
		LuaShitManager.GetTable("L_ReddotStore").DoAction("onBagChange");
	}

	public void rsp_allSnackBagInfoSync(AllSnackBagInfo data)
	{
		if (data == null || data.bags == null)
		{
			return;
		}
		foreach (SnackBag bag in data.bags)
		{
			if (bag != null)
			{
				allSnackBag.set_Item((int)bag.type, bag);
			}
		}
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.refreshSnackBag);
	}

	public void req_CSProtoOperateSnackBag(CSOperateSnackBag data, OnNetMsgCallback callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoOperateSnackBag, data, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
		});
	}

	public void req_CSProtoSetSnackBagNum(CSSetSnackBagNum data, OnNetMsgCallback callback = null)
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoSetSnackBagNum, data, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData);
		});
	}

	public void rsp_syncMountSnackBag(Dictionary<int, SnackBagBase> data)
	{
		if (data == null)
		{
			return;
		}
		if (mountSnackBag == null)
		{
			mountSnackBag = new Dictionary<int, SnackBagBase>();
		}
		foreach (KeyValuePair<int, SnackBagBase> datum in data)
		{
			if (datum.Value != null)
			{
				mountSnackBag.set_Item(datum.Key, datum.Value);
			}
		}
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.MountSnackBagChange);
	}

	public void rsp_shortcutDataSync(SCShortcutBaseSync msgData)
	{
		List<ShortcutItemInfo> itemInfos = msgData.itemInfos;
		if (isInit)
		{
			for (int i = 0; i < itemInfos.Count; i++)
			{
				ShortcutItemInfo shortcutItemInfo = itemInfos.get_Item(i);
				int slotId = (int)shortcutItemInfo.slotId;
				int itemId = (int)shortcutItemInfo.itemId;
				if (getItemNumByItemId(itemId) <= 0)
				{
					req_removeShortcutItem(slotId, itemId);
					return;
				}
			}
		}
		Dictionary<int, int> dictionary = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		dictionary.Clear();
		HashSet<int> hashSet = AzurCollectionPool<HashSet<int>, int>.Get();
		hashSet.Clear();
		for (int j = 0; j < itemInfos.Count; j++)
		{
			ShortcutItemInfo shortcutItemInfo2 = itemInfos.get_Item(j);
			int slotId2 = (int)shortcutItemInfo2.slotId;
			int itemId2 = (int)shortcutItemInfo2.itemId;
			dictionary.set_Item(slotId2, itemId2);
			hashSet.Add(itemId2);
		}
		if (!CheckIsShortcutDataChange(dictionary, hashSet))
		{
			AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dictionary);
			AzurCollectionPool<HashSet<int>, int>.Release(hashSet);
			return;
		}
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_shortcut2QuickItemBarItemIdDic);
		m_shortcut2QuickItemBarItemIdDic = dictionary;
		AzurCollectionPool<HashSet<int>, int>.Release(m_quickItemBarItemIdSet);
		m_quickItemBarItemIdSet = hashSet;
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.ShortcutDataSync);
	}

	public void rsp_mallDebtPackSync(DebtPackInfo msgData)
	{
		if (msgData == null)
		{
			return;
		}
		m_debtInfoDic.Clear();
		foreach (DebtInfo debtList in msgData.debtLists)
		{
			DebtItem debtItem = ClassManager.Get<DebtItem>();
			debtItem.itemType = (int)debtList.itemType;
			debtItem.itemId = (int)debtList.itemId;
			debtItem.itemNum = (long)debtList.itemDebt;
			m_debtInfoDic.set_Item((int)debtList.itemId, debtItem);
		}
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.DebtChange);
	}

	private bool CheckIsShortcutDataChange(Dictionary<int, int> newShortcut2QuickItemBarItemIdDic, HashSet<int> newQuickItemBarItemIdSet)
	{
		if (newShortcut2QuickItemBarItemIdDic.Count != m_shortcut2QuickItemBarItemIdDic.Count)
		{
			return true;
		}
		foreach (KeyValuePair<int, int> item in newShortcut2QuickItemBarItemIdDic)
		{
			int key = item.Key;
			int value = item.Value;
			if (!m_shortcut2QuickItemBarItemIdDic.TryGetValue(key, out var value2) || value2 != value)
			{
				return true;
			}
		}
		if (newQuickItemBarItemIdSet.Count != m_quickItemBarItemIdSet.Count)
		{
			return true;
		}
		foreach (int item2 in newQuickItemBarItemIdSet)
		{
			if (!m_quickItemBarItemIdSet.Contains(item2))
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshShortcutDataOnSyncBagInfo()
	{
		foreach (KeyValuePair<int, int> item in m_shortcut2QuickItemBarItemIdDic)
		{
			int key = item.Key;
			int value = item.Value;
			if (getItemNumByItemId(value) <= 0)
			{
				req_removeShortcutItem(key, value);
				break;
			}
		}
	}

	public void req_addShortcutItem(int srcItemId, int targetShortCut)
	{
		m_shortcut2QuickItemBarItemIdDic.set_Item(targetShortCut, srcItemId);
		m_quickItemBarItemIdSet.Add(srcItemId);
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.ShortcutDataSync);
		CSShortcutKeySet cSShortcutKeySet = ProtoFactory.Get<CSShortcutKeySet>();
		cSShortcutKeySet.type = ShortcutKeyType.SKTItem;
		cSShortcutKeySet.item = ProtoFactory.Get<ExchangeShortcutItem>();
		cSShortcutKeySet.item.srcItem = ProtoFactory.Get<ShortcutItemInfo>();
		cSShortcutKeySet.item.srcItem.slotId = 0u;
		cSShortcutKeySet.item.srcItem.itemId = (uint)srcItemId;
		cSShortcutKeySet.item.tarItem = ProtoFactory.Get<ShortcutItemInfo>();
		cSShortcutKeySet.item.tarItem.slotId = (uint)targetShortCut;
		cSShortcutKeySet.item.tarItem.itemId = 0u;
		NetManager.SendMessage(CSProtoIDType.CSProtoShortcutKeySet, cSShortcutKeySet);
	}

	public void req_removeShortcutItem(int srcShortcut, int srcItemId)
	{
		m_shortcut2QuickItemBarItemIdDic.TryRemove(srcShortcut);
		m_quickItemBarItemIdSet.TryRemove(srcItemId);
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.ShortcutDataSync);
		CSShortcutKeySet cSShortcutKeySet = ProtoFactory.Get<CSShortcutKeySet>();
		cSShortcutKeySet.type = ShortcutKeyType.SKTItem;
		cSShortcutKeySet.item = ProtoFactory.Get<ExchangeShortcutItem>();
		cSShortcutKeySet.item.srcItem = ProtoFactory.Get<ShortcutItemInfo>();
		cSShortcutKeySet.item.srcItem.slotId = (uint)srcShortcut;
		cSShortcutKeySet.item.srcItem.itemId = (uint)srcItemId;
		cSShortcutKeySet.item.tarItem = null;
		NetManager.SendMessage(CSProtoIDType.CSProtoShortcutKeySet, cSShortcutKeySet);
	}

	public void req_exchangeShortcutItem(int srcShortcut, int srcItemId, int targetShortcut, int targetItemId)
	{
		if (targetItemId == -1)
		{
			m_shortcut2QuickItemBarItemIdDic.TryRemove(srcShortcut);
		}
		else
		{
			m_shortcut2QuickItemBarItemIdDic.set_Item(srcShortcut, targetItemId);
		}
		if (srcItemId == -1)
		{
			m_shortcut2QuickItemBarItemIdDic.TryRemove(targetShortcut);
		}
		else
		{
			m_shortcut2QuickItemBarItemIdDic.set_Item(targetShortcut, srcItemId);
		}
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.ShortcutDataSync);
		CSShortcutKeySet cSShortcutKeySet = ProtoFactory.Get<CSShortcutKeySet>();
		cSShortcutKeySet.type = ShortcutKeyType.SKTItem;
		cSShortcutKeySet.item = ProtoFactory.Get<ExchangeShortcutItem>();
		cSShortcutKeySet.item.srcItem = ProtoFactory.Get<ShortcutItemInfo>();
		cSShortcutKeySet.item.srcItem.slotId = (uint)srcShortcut;
		cSShortcutKeySet.item.srcItem.itemId = (uint)srcItemId;
		cSShortcutKeySet.item.tarItem = ProtoFactory.Get<ShortcutItemInfo>();
		cSShortcutKeySet.item.tarItem.slotId = (uint)targetShortcut;
		cSShortcutKeySet.item.tarItem.itemId = ((targetItemId != -1) ? ((uint)targetItemId) : 0u);
		NetManager.SendMessage(CSProtoIDType.CSProtoShortcutKeySet, cSShortcutKeySet);
	}

	private void DelayShowSnackBagTips(LuaTable luaParam, float delaySec, Action onComplete = null)
	{
		if (m_snackBagTipTimer == null)
		{
			m_snackBagTipTimer = new TimerComponent();
		}
		m_snackBagTipTimer.AddTimerOnce("SnackBagTipDelay", (float dt) =>
		{
			LuaShitManager.FlyMsgManager.DoAction("showNormalMsgByKey", "ui_kibo_snackbag_tips3_notice", luaParam);
			onComplete?.Invoke();
		}, delaySec);
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_snackBagTipTimer != null)
		{
			m_snackBagTipTimer.OnUpdate(deltaTime);
		}
	}

	protected override void OnDispose()
	{
		if (itemDic != null)
		{
			itemDic.Clear();
		}
		if (mountSnackBag != null)
		{
			mountSnackBag.Clear();
		}
		if (allSnackBag != null)
		{
			allSnackBag.Clear();
		}
		if (snackBagCostTipQueue != null)
		{
			snackBagCostTipQueue.Clear();
		}
		snackBagCostTipShowing = false;
		if (itemDicByGuid != null)
		{
			itemDicByGuid.Clear();
		}
		if (itemId2GuidListMap != null)
		{
			itemId2GuidListMap.Clear();
		}
		scanUsingItemId = 0;
		if (m_snackBagTipTimer != null)
		{
			m_snackBagTipTimer.ClearTimer();
			m_snackBagTipTimer = null;
		}
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
	}

	public void ClearExpireItem()
	{
		if (expireItemDic != null)
		{
			expireItemDic = null;
		}
	}

	private void RebuildItemDicEntry(int itemId)
	{
		if (!itemId2GuidListMap.TryGetValue(itemId, out var value) || value.Count == 0)
		{
			itemDic.Remove(itemId);
			return;
		}
		int num = 0;
		int num2 = 0;
		int itemType = 0;
		ulong num3 = 0uL;
		foreach (ulong item in value)
		{
			if (itemDicByGuid.TryGetValue(item, out var value2))
			{
				num += value2.itemNum;
				if (value2.deadTime > 0 && (num2 == 0 || value2.deadTime < num2))
				{
					num2 = value2.deadTime;
				}
				itemType = value2.itemType;
				if (num3 == 0L)
				{
					num3 = item;
				}
			}
		}
		if (!itemDic.TryGetValue(itemId, out var value3))
		{
			value3 = new BagItemData();
			itemDic.set_Item(itemId, value3);
		}
		value3.guid = num3;
		value3.itemId = itemId;
		value3.itemNum = num;
		value3.deadTime = num2;
		value3.itemType = itemType;
	}
}
