using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class BagUtilty
{
	public static ConfigDataSoulRarityInfo GetSoulRarityInfoByParticleId(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataSoulRarityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulRarityInfo())
		{
			if (item.Value.SoulParticleId == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static void ShowLockTip(ItemType p1, bool p2)
	{
		StringTableId stringTableId = StringTableId.StringTableId_ItemLock;
		if (p1 != ItemType.ItemType_Soul)
		{
			stringTableId = (p2 ? StringTableId.StringTableId_ItemLock : StringTableId.StringTableId_ItemUnLock);
		}
		else
		{
			stringTableId = (p2 ? StringTableId.StringTableId_SoulLock : StringTableId.StringTableId_SoulUnlock);
		}
		TipWindowUITask.ShowTipWindow(stringTableId);
	}

	public static void UpdateRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Qud<BagItem>(BagType.BagType_Item);
		bool flag = false;
		foreach (BagItem item in enumerable)
		{
			if (item != null && item.ItemConfig != null && item.ItemConfig.FunType == ItemFunType.ItemFunType_ComposeRecipe && item.ItemConfig.FunParams.Count == 3)
			{
				int num = item.ItemConfig.FunParams.get_Item(2);
				flag = item.m_count >= num;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BAG_ITEM_ITEMCOMPOSE, flag ? 1 : 0);
	}

	public static bool CheckBagOverflowWithBagType(BagType p1)
	{
		if (p1 != BagType.BagType_EnchantmentScroll && p1 != BagType.BagType_Soul)
		{
			return false;
		}
		int num = MaxBagCapacityByBagType(p1);
		return GetBagItemCountByBagType(p1) >= num;
	}

	public static int MaxBagCapacityByBagType(BagType p1)
	{
		return GameStaticVar.gamePlayer._0024aUd(p1);
	}

	public static int GetBagItemCountByBagType(BagType p1)
	{
		int num = 0;
		IEnumerable<BagItem> enumerable = ((ProjectUPlayerContext)GameManager.Instance.PlayerContext).GamePlayer._0024Qud<BagItem>(p1);
		if (enumerable != null)
		{
			foreach (BagItem item in enumerable)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
				if (configDataItemInfo != null && !configDataItemInfo.Hidden)
				{
					num += item.m_count;
				}
			}
		}
		return num;
	}

	public static long GetItemNum(int p1, ItemType p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0L;
		}
		if (p2 == ItemType.ItemType_Currency)
		{
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(p1);
			return projectUPlayerContext.GamePlayer._0024ckD(configDataCurrencyInfo.CurrencyType);
		}
		return projectUPlayerContext.GamePlayer._0024Sud(p1, p2);
	}

	public static void SetContentTxt(Text p1, string p2)
	{
		if (p1 is UnderscoreLinkText)
		{
			((UnderscoreLinkText)p1).SetContentText(p2);
		}
		else
		{
			p1.text = UnderscoreLinkText.ReplaceLink(p2);
		}
	}

	public static long GetItemNum(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (projectUPlayerContext == null || configDataItemInfo == null)
		{
			return 0L;
		}
		if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
		{
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(p1);
			return projectUPlayerContext.GamePlayer._0024ckD(configDataCurrencyInfo.CurrencyType);
		}
		return projectUPlayerContext.GamePlayer._0024Sud(p1, configDataItemInfo.ItemType);
	}

	public static void UseItemNetTask(BagItem p1, int p2, int p3, List<int> p4 = null, Action<List<BagItem>> p5 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, p1.m_itemId))
		{
			return;
		}
		ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId);
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(p1.m_itemId, p1.m_type, p2, p3, p4);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				if (p5 != null)
				{
					p5(itemUseNetTask2.Items);
					p5 = null;
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	public static int BagItemRareCompare(BagItem p1, BagItem p2)
	{
		_ = p1.ItemConfig.FunType;
		_ = p2.ItemConfig.FunType;
		int num = p2.ItemConfig.Rarity - p1.ItemConfig.Rarity;
		int result = p1.m_itemId - p2.m_itemId;
		int num2 = 0;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	public static int BagItemRareCompare2(BagItem p1, BagItem p2)
	{
		ItemFunType funType = p1.ItemConfig.FunType;
		ItemFunType funType2 = p2.ItemConfig.FunType;
		int sortNumByFunType = GetSortNumByFunType(funType);
		int sortNumByFunType2 = GetSortNumByFunType(funType2);
		int num = ((p1.ItemConfig != null) ? p1.ItemConfig.RewardSortIndex : 0);
		int num2 = ((p2.ItemConfig != null) ? p2.ItemConfig.RewardSortIndex : 0);
		int num3 = sortNumByFunType2 - sortNumByFunType;
		int num4 = p2.ItemConfig.Rarity - p1.ItemConfig.Rarity;
		int result = p1.m_itemId - p2.m_itemId;
		int num5 = num2 - num;
		int num6 = 0;
		if (num3 != 0)
		{
			return num3;
		}
		if (num4 != 0)
		{
			return num4;
		}
		if (num5 != 0)
		{
			return num5;
		}
		return result;
	}

	public static int CompareJewelryByRarityAndIdDesc(BagItem p1, BagItem p2, int p3 = 1)
	{
		Rarity rarity = ((p1 != null && p1.ItemConfig != null) ? p1.ItemConfig.Rarity : Rarity.Rarity_None);
		int num = ((p2 != null && p2.ItemConfig != null) ? p2.ItemConfig.Rarity : Rarity.Rarity_None).CompareTo(rarity);
		if (num != 0)
		{
			if (p3 < 0)
			{
				return -num;
			}
			return num;
		}
		int num2 = (p2?.m_itemId ?? 0).CompareTo(p1?.m_itemId ?? 0);
		if (num2 != 0)
		{
			return num2;
		}
		return (p1?.InstanceId ?? 0).CompareTo(p2?.InstanceId ?? 0);
	}

	public static int GetSortNumByFunType(ItemFunType p1)
	{
		return p1 switch
		{
			ItemFunType.ItemFunType_SelfSkinBox => 10, 
			ItemFunType.ItemFunType_TreasureBox => 9, 
			ItemFunType.ItemFunType_SelfTreasureBox => 8, 
			ItemFunType.ItemFunType_AddEnergy => 7, 
			ItemFunType.ItemFunType_SoulParticle => 6, 
			ItemFunType.ItemFunType_ComposeRecipe => 5, 
			_ => 0, 
		};
	}

	public static bool TryShowBagSoulFullWarning(UIIntent p1, bool p2 = false)
	{
		int num = GameStaticVar.gamePlayer._0024uud<SoulItemInfo>(ItemType.ItemType_Soul).Count();
		int num2 = GameStaticVar.gamePlayer._0024aUd(BagType.BagType_Soul);
		if (num >= num2)
		{
			if (p2)
			{
				CommonUITask.Instance.ShowMarquee(StringTableId.StringTableId_BagFullTip.GetString(), p2: true);
			}
			else
			{
				BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, p1);
			}
			return true;
		}
		ConfigDataBagInfo bagInfoByType = ConfigDataLoader.Instance.GetBagInfoByType(BagType.BagType_Soul);
		int extraCapacity = Math.Max(0, num2 - bagInfoByType.Capacity);
		KeyValuePair<int, ConfigDataSoulExtraCapacityInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataSoulExtraCapacityInfo().FirstOrDefault((KeyValuePair<int, ConfigDataSoulExtraCapacityInfo> keyValuePair2) => keyValuePair2.Value.ExtraCapacity == extraCapacity);
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (num >= keyValuePair.Value.SoulCapacityWarningLine)
		{
			SoulBagNearFullWarningImpl(p1, p2);
			return false;
		}
		return false;
	}

	public static void SoulBagNearFullWarningImpl(UIIntent p1, bool p2 = false, Action p3 = null)
	{
		if (p2)
		{
			CommonUITask.Instance.ShowMarquee(StringTableId.StringTableId_BagSoulCountWarningTip.GetString(), p2: true);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.BagNearFullWarning))
		{
			BagFullTipUITask bagFullTipUITask = BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, p1, null, p4: false);
			if (bagFullTipUITask != null && p3 != null)
			{
				bagFullTipUITask.EventOnCancelButtonClick -= p3;
				bagFullTipUITask.EventOnCancelButtonClick += p3;
			}
		}
		else
		{
			p3?.Invoke();
		}
	}

	public static bool ShowBagSoulFullWarning(UIIntent p1, bool p2 = false)
	{
		int num = GameStaticVar.gamePlayer._0024uud<SoulItemInfo>(ItemType.ItemType_Soul).Count();
		int num2 = GameStaticVar.gamePlayer._0024aUd(BagType.BagType_Soul);
		if (num >= num2)
		{
			if (p2)
			{
				CommonUITask.Instance.ShowMarquee(StringTableId.StringTableId_BagFullTip.GetString(), p2: true);
			}
			else
			{
				BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, p1);
			}
			return true;
		}
		return false;
	}

	public static bool CheckShowNearFullTip(UIIntent p1, bool p2 = false, Action p3 = null)
	{
		int num = GameStaticVar.gamePlayer._0024uud<SoulItemInfo>(ItemType.ItemType_Soul).Count();
		int num2 = GameStaticVar.gamePlayer._0024aUd(BagType.BagType_Soul);
		ConfigDataBagInfo bagInfoByType = ConfigDataLoader.Instance.GetBagInfoByType(BagType.BagType_Soul);
		int extraCapacity = Math.Max(0, num2 - bagInfoByType.Capacity);
		KeyValuePair<int, ConfigDataSoulExtraCapacityInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataSoulExtraCapacityInfo().FirstOrDefault((KeyValuePair<int, ConfigDataSoulExtraCapacityInfo> keyValuePair2) => keyValuePair2.Value.ExtraCapacity == extraCapacity);
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (num >= keyValuePair.Value.SoulCapacityWarningLine)
		{
			SoulBagNearFullWarningImpl(p1, p2, p3);
			return true;
		}
		return false;
	}

	public static int GetWorldRiftBattleTicketNum()
	{
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
		return GameStaticVar.gamePlayer._0024Sud(p, ItemType.ItemType_Item);
	}
}
