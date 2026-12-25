using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class RotaryTableUtils
{
	public const string DiceResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/shaizi/shaizi_Graphic_Prefab.prefab";

	public const string ActorResPath = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/maozhuanpan_ABS/mao/mao_Graphic_Prefab.prefab";

	public static int ExchangeTicketId => GetCurDiceTableSetting()?.OldCatCheckItemId ?? 400020405;

	public static UITask StartUITask(UIIntent p1)
	{
		ConfigDataDiceTableSetting curDiceTableSetting = GetCurDiceTableSetting();
		if (curDiceTableSetting == null)
		{
			return null;
		}
		return curDiceTableSetting.UIType switch
		{
			DiceTableUIType.DiceTableUIType_CatJourney => (UITask)RotaryTableUITask.StartTask(p1), 
			DiceTableUIType.DiceTableUIType_CatPickStar => CatPickUpUITask.StartUITask(p1), 
			_ => null, 
		};
	}

	public static UITask StartUITaskWithOpenShop(UIIntent p1)
	{
		ConfigDataDiceTableSetting curDiceTableSetting = GetCurDiceTableSetting();
		if (curDiceTableSetting == null)
		{
			return null;
		}
		return curDiceTableSetting.UIType switch
		{
			DiceTableUIType.DiceTableUIType_CatJourney => (UITask)RotaryTableUITask.StartTask(p1, null, (bool flag) =>
			{
				if (flag && UIManager.Instance.FindUITaskWithName(typeof(RotaryTableUITask).Name) is RotaryTableUITask rotaryTableUITask)
				{
					rotaryTableUITask.OnOpenExchangeBtnClick(null);
				}
			}), 
			DiceTableUIType.DiceTableUIType_CatPickStar => CatPickUpUITask.StartUITask(p1, (bool flag) =>
			{
				if (flag && UIManager.Instance.FindUITaskWithName(typeof(CatPickUpUITask).Name) is CatPickUpUITask catPickUpUITask)
				{
					catPickUpUITask.OnOpenExchangeBtnClick(null);
				}
			}), 
			_ => null, 
		};
	}

	public static bool CanEnterDice(bool p1 = false)
	{
		if (IsFuncOpen(p1))
		{
			return GetActivityId(p1) != 0;
		}
		return false;
	}

	public static ConfigDataDiceTableSetting GetCurDiceTableSetting()
	{
		int activityId = GetActivityId();
		if (activityId == 0)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataDiceTableSetting> item in ConfigDataLoader.Instance.GetAllConfigDataDiceTableSetting())
		{
			if (item.Value.ActivityID == activityId)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static ItemInfo GetCurDiceConsumeItem()
	{
		ConfigDataDiceTableSetting curDiceTableSetting = GetCurDiceTableSetting();
		if (curDiceTableSetting != null && curDiceTableSetting.DiceConsumeItemInfos.Count > 0)
		{
			return curDiceTableSetting.DiceConsumeItemInfos.get_Item(0);
		}
		return null;
	}

	public static int GetActivityId(bool p1 = false)
	{
		foreach (KeyValuePair<int, ConfigDataDiceTableSetting> item in ConfigDataLoader.Instance.GetAllConfigDataDiceTableSetting())
		{
			int p2 = 0;
			if (GameStaticVar.gamePlayer != null && item.Value != null && GameStaticVar.gamePlayer._0024CRD(item.Value.ActivityID, out p2))
			{
				return item.Value.ActivityID;
			}
		}
		if (p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return 0;
	}

	public static bool IsFuncOpen(bool p1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_CatDiceTable, p1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CatDiceTable, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CatDiceTable);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityInOperation(bool p1 = true)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null)
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6906);
			}
			return false;
		}
		if (!activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6907);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityRewardTimeEnd(bool p1 = true)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null)
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6906);
			}
			return true;
		}
		if (activityInfo._0024Jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			return true;
		}
		return false;
	}

	public static int GetHasExchangeTicketNum()
	{
		return GameStaticVar.gamePlayer._0024Sud(ExchangeTicketId, ItemType.ItemType_Item);
	}

	public static int GetCurrentCycle()
	{
		return GameStaticVar.gamePlayer._0024FRD();
	}

	public static bool HasGotCycleReward(int p1)
	{
		return GameStaticVar.gamePlayer._0024HRD()?.Contains(p1) ?? false;
	}

	public static bool IsCycleRewardCanGet()
	{
		if (!IsFuncOpen(p1: false))
		{
			return false;
		}
		if (IsActivityRewardTimeEnd(p1: false))
		{
			return false;
		}
		int activityId = GetActivityId();
		if (activityId == 0)
		{
			return false;
		}
		int currentCycle = GetCurrentCycle();
		foreach (ConfigDataDiceAroundRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataDiceAroundRewardInfo().Values)
		{
			if (value.OperationID == activityId && currentCycle >= value.Around && !HasGotCycleReward(value.Around))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsCycleRewardAllGot()
	{
		foreach (ConfigDataDiceAroundRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataDiceAroundRewardInfo().Values)
		{
			if (!HasGotCycleReward(value.Around))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckCanPlay(bool p1)
	{
		if (!IsFuncOpen())
		{
			return false;
		}
		if (!IsActivityInOperation())
		{
			return false;
		}
		return true;
	}

	public static void OnCostItemNotEnough(ItemInfo p1, UIIntent p2)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataItemInfo itemConfig = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		if (itemConfig == null)
		{
			return;
		}
		if (itemConfig.GetPathList.Count > 0)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotEnoughToPay), ConfigDataUtils._0024Shb(itemConfig.ItemNameStrKey)), () =>
			{
				ItemApproachExtension.StartUITaskByItemApproachData(itemConfig.GetPathList.get_Item(0), p2);
			}, null, MessageBoxType.Normal, p5: true);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024Shb(itemConfig.ItemNameStrKey)));
		}
	}

	public static int GetOnePrice()
	{
		return GetCurDiceConsumeItem()?.Count ?? 0;
	}

	public static int GetTenPrice()
	{
		ItemInfo curDiceConsumeItem = GetCurDiceConsumeItem();
		if (curDiceConsumeItem == null)
		{
			return 0;
		}
		return curDiceConsumeItem.Count * 10;
	}

	public static int GetCurrentCell()
	{
		return GameStaticVar.gamePlayer._0024ERD();
	}

	public static ItemInfo GetItemInfoByDropGroup(int p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(p1, list);
		ItemInfo result = ((list.Count > 0) ? list.get_Item(0) : null);
		list.Clear();
		return result;
	}

	public static List<ItemInfo> GetCurActivityRewardList()
	{
		int activityId = GetActivityId();
		List<ItemInfo> list = new List<ItemInfo>();
		List<ConfigDataDiceTableRewardInfo> list2 = new List<ConfigDataDiceTableRewardInfo>();
		foreach (KeyValuePair<int, ConfigDataDiceTableRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDiceTableRewardInfo())
		{
			if (item.Value.OperationID == activityId)
			{
				list2.Add(item.Value);
			}
		}
		list2.Sort((ConfigDataDiceTableRewardInfo p1, ConfigDataDiceTableRewardInfo p2) => p1.SlotIndex - p2.SlotIndex);
		foreach (ConfigDataDiceTableRewardInfo item2 in list2)
		{
			list.Add(GetItemInfoByDropGroup(item2.Reward));
		}
		return list;
	}

	public static void GetCurActivityCycleRewardList(List<ConfigDataDiceAroundRewardInfo> p1)
	{
		if (p1 == null)
		{
			return;
		}
		p1.Clear();
		int activityId = GetActivityId();
		foreach (ConfigDataDiceAroundRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataDiceAroundRewardInfo().Values)
		{
			if (value.OperationID == activityId)
			{
				p1.Add(value);
			}
		}
		p1.Sort((ConfigDataDiceAroundRewardInfo configDataDiceAroundRewardInfo, ConfigDataDiceAroundRewardInfo configDataDiceAroundRewardInfo2) => configDataDiceAroundRewardInfo.ID - configDataDiceAroundRewardInfo2.ID);
	}

	public static List<ExchangeStoreItem> GetStoreItemList(out int p1)
	{
		List<ExchangeStoreItem> list = new List<ExchangeStoreItem>();
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(GetActivityId());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogErrorFormat("DiceTable exchange storeId is null ! activityId = {0}", GetActivityId());
			p1 = 0;
			return list;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogErrorFormat("DiceTable exchange storeInfo is null , storeId = {0}", recycleStoreInstanceId.Value);
			p1 = 0;
			return list;
		}
		p1 = recycleStoreInstanceId.Value;
		foreach (ExchangeStoreItem item in exchangeStore._0024bib())
		{
			ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = item._0024NHb();
			if (configDataExchangeStoreItemInfo != null && (configDataExchangeStoreItemInfo.SoldOutShow || !item._0024RHb()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool CanBuyExchangeItem()
	{
		List<ExchangeStoreItem> storeItemList = GetStoreItemList(out var _);
		int hasExchangeTicketNum = GetHasExchangeTicketNum();
		foreach (ExchangeStoreItem item in storeItemList)
		{
			ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = item._0024NHb();
			if (configDataExchangeStoreItemInfo != null)
			{
				int p2 = 0;
				bool flag = item._0024ZHb(GameStaticVar.gamePlayer._0024wmD(), 1, out p2);
				bool flag2 = configDataExchangeStoreItemInfo.NeedItems.Count <= 0 || configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Count <= hasExchangeTicketNum;
				if (flag & flag2)
				{
					return true;
				}
			}
		}
		return false;
	}
}
