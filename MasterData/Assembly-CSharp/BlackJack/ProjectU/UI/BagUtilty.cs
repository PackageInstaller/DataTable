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
	public static ConfigDataSoulRarityInfo GetSoulRarityInfoByParticleId(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSoulRarityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulRarityInfo())
		{
			if (item.Value.SoulParticleId == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static void ShowLockTip(ItemType _1, bool _1)
	{
		StringTableId stringTableId = StringTableId.StringTableId_ItemLock;
		if (_1 != ItemType.ItemType_Soul)
		{
			stringTableId = (_1 ? StringTableId.StringTableId_ItemLock : StringTableId.StringTableId_ItemUnLock);
		}
		else
		{
			stringTableId = (_1 ? StringTableId.StringTableId_SoulLock : StringTableId.StringTableId_SoulUnlock);
		}
		TipWindowUITask.ShowTipWindow(stringTableId);
	}

	public static void UpdateRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		IEnumerable<BagItem> enumerable = projectUPlayerContext.GamePlayer._0024Otd<BagItem>(BagType.BagType_Item);
		bool flag = false;
		foreach (BagItem item in enumerable)
		{
			if (item != null && item.ItemConfig != null && item.ItemConfig.FunType == ItemFunType.ItemFunType_ComposeRecipe && item.ItemConfig.FunParams.Count == 3)
			{
				int num = item.ItemConfig.FunParams.get_Item(2);
				flag = item.m_count >= num;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BAG_ITEM_ITEMCOMPOSE, flag ? 1 : 0);
	}

	public static bool CheckBagOverflowWithBagType(BagType _1)
	{
		if (_1 != BagType.BagType_EnchantmentScroll && _1 != BagType.BagType_Soul)
		{
			return false;
		}
		int num = MaxBagCapacityByBagType(_1);
		return GetBagItemCountByBagType(_1) >= num;
	}

	public static int MaxBagCapacityByBagType(BagType _1)
	{
		return GameStaticVar.gamePlayer._0024ytd(_1);
	}

	public static int GetBagItemCountByBagType(BagType _1)
	{
		int num = 0;
		IEnumerable<BagItem> enumerable = ((ProjectUPlayerContext)GameManager.Instance.PlayerContext).GamePlayer._0024Otd<BagItem>(_1);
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

	public static long GetItemNum(int _1, ItemType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0L;
		}
		if (_1 == ItemType.ItemType_Currency)
		{
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(_1);
			return projectUPlayerContext.GamePlayer._0024ajD(configDataCurrencyInfo.CurrencyType);
		}
		return projectUPlayerContext.GamePlayer._0024Qtd(_1, _1);
	}

	public static void SetContentTxt(Text _1, string _1)
	{
		if (_1 is UnderscoreLinkText)
		{
			((UnderscoreLinkText)_1).SetContentText(_1);
		}
		else
		{
			_1.text = UnderscoreLinkText.ReplaceLink(_1);
		}
	}

	public static long GetItemNum(int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (projectUPlayerContext == null || configDataItemInfo == null)
		{
			return 0L;
		}
		if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
		{
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(_1);
			return projectUPlayerContext.GamePlayer._0024ajD(configDataCurrencyInfo.CurrencyType);
		}
		return projectUPlayerContext.GamePlayer._0024Qtd(_1, configDataItemInfo.ItemType);
	}

	public static void UseItemNetTask(BagItem _1, int _1, int _1, List<int> _1 = null, Action<List<BagItem>> _1 = null)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_ItemLock, _1.m_itemId))
		{
			return;
		}
		ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_itemId);
		ItemUseNetTask itemUseNetTask = new ItemUseNetTask(_1.m_itemId, _1.m_type, _1, _1, _1);
		itemUseNetTask.EventOnStop += (Task task) =>
		{
			ItemUseNetTask itemUseNetTask2 = task as ItemUseNetTask;
			if (itemUseNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1(itemUseNetTask2.Items);
					_1 = null;
					Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(itemUseNetTask2.Result);
			}
		};
		itemUseNetTask.Start();
	}

	public static int BagItemRareCompare(BagItem _1, BagItem _1)
	{
		_ = _1.ItemConfig.FunType;
		_ = _1.ItemConfig.FunType;
		int num = _1.ItemConfig.Rarity - _1.ItemConfig.Rarity;
		int result = _1.m_itemId - _1.m_itemId;
		int num2 = 0;
		if (num != 0)
		{
			return num;
		}
		return result;
	}

	public static int BagItemRareCompare2(BagItem _1, BagItem _1)
	{
		ItemFunType funType = _1.ItemConfig.FunType;
		ItemFunType funType2 = _1.ItemConfig.FunType;
		int sortNumByFunType = GetSortNumByFunType(funType);
		int sortNumByFunType2 = GetSortNumByFunType(funType2);
		int num = ((_1.ItemConfig != null) ? _1.ItemConfig.RewardSortIndex : 0);
		int num2 = ((_1.ItemConfig != null) ? _1.ItemConfig.RewardSortIndex : 0);
		int num3 = sortNumByFunType2 - sortNumByFunType;
		int num4 = _1.ItemConfig.Rarity - _1.ItemConfig.Rarity;
		int result = _1.m_itemId - _1.m_itemId;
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

	public static int CompareJewelryByRarityAndIdDesc(BagItem _1, BagItem _1, int _1 = 1)
	{
		Rarity rarity = ((_1 != null && _1.ItemConfig != null) ? _1.ItemConfig.Rarity : Rarity.Rarity_None);
		int num = ((_1 != null && _1.ItemConfig != null) ? _1.ItemConfig.Rarity : Rarity.Rarity_None).CompareTo(rarity);
		if (num != 0)
		{
			if (_1 < 0)
			{
				return -num;
			}
			return num;
		}
		int num2 = (_1?.m_itemId ?? 0).CompareTo(_1?.m_itemId ?? 0);
		if (num2 != 0)
		{
			return num2;
		}
		return (_1?.InstanceId ?? 0).CompareTo(_1?.InstanceId ?? 0);
	}

	public static int GetSortNumByFunType(ItemFunType _1)
	{
		return _1 switch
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

	public static bool TryShowBagSoulFullWarning(UIIntent _1, bool _1 = false)
	{
		int num = GameStaticVar.gamePlayer._0024std<SoulItemInfo>(ItemType.ItemType_Soul).Count();
		int num2 = GameStaticVar.gamePlayer._0024ytd(BagType.BagType_Soul);
		if (num >= num2)
		{
			if (_1)
			{
				CommonUITask.Instance.ShowMarquee(StringTableId.StringTableId_BagFullTip.GetString(), _1: true);
			}
			else
			{
				BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, _1);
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
			SoulBagNearFullWarningImpl(_1, _1);
			return false;
		}
		return false;
	}

	public static void SoulBagNearFullWarningImpl(UIIntent _1, bool _1 = false, Action _1 = null)
	{
		if (_1)
		{
			CommonUITask.Instance.ShowMarquee(StringTableId.StringTableId_BagSoulCountWarningTip.GetString(), _1: true);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.BagNearFullWarning))
		{
			BagFullTipUITask bagFullTipUITask = BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, _1, null, _1: false);
			if (bagFullTipUITask != null && _1 != null)
			{
				bagFullTipUITask.EventOnCancelButtonClick -= _1;
				bagFullTipUITask.EventOnCancelButtonClick += _1;
			}
		}
		else
		{
			_1?.Invoke();
		}
	}

	public static bool ShowBagSoulFullWarning(UIIntent _1, bool _1 = false)
	{
		int num = GameStaticVar.gamePlayer._0024std<SoulItemInfo>(ItemType.ItemType_Soul).Count();
		int num2 = GameStaticVar.gamePlayer._0024ytd(BagType.BagType_Soul);
		if (num >= num2)
		{
			if (_1)
			{
				CommonUITask.Instance.ShowMarquee(StringTableId.StringTableId_BagFullTip.GetString(), _1: true);
			}
			else
			{
				BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_Soul, _1);
			}
			return true;
		}
		return false;
	}

	public static bool CheckShowNearFullTip(UIIntent _1, bool _1 = false, Action _1 = null)
	{
		int num = GameStaticVar.gamePlayer._0024std<SoulItemInfo>(ItemType.ItemType_Soul).Count();
		int num2 = GameStaticVar.gamePlayer._0024ytd(BagType.BagType_Soul);
		ConfigDataBagInfo bagInfoByType = ConfigDataLoader.Instance.GetBagInfoByType(BagType.BagType_Soul);
		int extraCapacity = Math.Max(0, num2 - bagInfoByType.Capacity);
		KeyValuePair<int, ConfigDataSoulExtraCapacityInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataSoulExtraCapacityInfo().FirstOrDefault((KeyValuePair<int, ConfigDataSoulExtraCapacityInfo> keyValuePair2) => keyValuePair2.Value.ExtraCapacity == extraCapacity);
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (num >= keyValuePair.Value.SoulCapacityWarningLine)
		{
			SoulBagNearFullWarningImpl(_1, _1, _1);
			return true;
		}
		return false;
	}

	public static int GetWorldRiftBattleTicketNum()
	{
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
		return GameStaticVar.gamePlayer._0024Qtd(num, ItemType.ItemType_Item);
	}
}
