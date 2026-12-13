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

	public static UITask StartUITask(UIIntent _1)
	{
		ConfigDataDiceTableSetting curDiceTableSetting = GetCurDiceTableSetting();
		if (curDiceTableSetting == null)
		{
			return null;
		}
		return curDiceTableSetting.UIType switch
		{
			DiceTableUIType.DiceTableUIType_CatJourney => (UITask)RotaryTableUITask.StartTask(_1), 
			DiceTableUIType.DiceTableUIType_CatPickStar => CatPickUpUITask.StartUITask(_1), 
			_ => null, 
		};
	}

	public static UITask StartUITaskWithOpenShop(UIIntent _1)
	{
		ConfigDataDiceTableSetting curDiceTableSetting = GetCurDiceTableSetting();
		if (curDiceTableSetting == null)
		{
			return null;
		}
		return curDiceTableSetting.UIType switch
		{
			DiceTableUIType.DiceTableUIType_CatJourney => (UITask)RotaryTableUITask.StartTask(_1, null, (bool flag) =>
			{
				if (flag && UIManager.Instance.FindUITaskWithName(typeof(RotaryTableUITask).Name) is RotaryTableUITask rotaryTableUITask)
				{
					rotaryTableUITask.OnOpenExchangeBtnClick(null);
				}
			}), 
			DiceTableUIType.DiceTableUIType_CatPickStar => CatPickUpUITask.StartUITask(_1, (bool flag) =>
			{
				if (flag && UIManager.Instance.FindUITaskWithName(typeof(CatPickUpUITask).Name) is CatPickUpUITask catPickUpUITask)
				{
					catPickUpUITask.OnOpenExchangeBtnClick(null);
				}
			}), 
			_ => null, 
		};
	}

	public static bool CanEnterDice(bool _1 = false)
	{
		if (IsFuncOpen(_1))
		{
			return GetActivityId(_1) != 0;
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

	public static int GetActivityId(bool _1 = false)
	{
		foreach (KeyValuePair<int, ConfigDataDiceTableSetting> item in ConfigDataLoader.Instance.GetAllConfigDataDiceTableSetting())
		{
			int _2 = 0;
			if (GameStaticVar.gamePlayer != null && item.Value != null && GameStaticVar.gamePlayer._0024KlD(item.Value.ActivityID, out _2))
			{
				return item.Value.ActivityID;
			}
		}
		if (_1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return 0;
	}

	public static bool IsFuncOpen(bool _1 = true)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_CatDiceTable, _1))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_CatDiceTable, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_CatDiceTable);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityInOperation(bool _1 = true)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6906);
			}
			return false;
		}
		if (!activityInfo._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6907);
			}
			return false;
		}
		return true;
	}

	public static bool IsActivityRewardTimeEnd(bool _1 = true)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(GetActivityId());
		if (activityInfo == null)
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6906);
			}
			return true;
		}
		if (activityInfo._0024ICe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			return true;
		}
		return false;
	}

	public static int GetHasExchangeTicketNum()
	{
		return GameStaticVar.gamePlayer._0024MOd(ExchangeTicketId, ItemType.ItemType_Item);
	}

	public static int GetCurrentCycle()
	{
		return GameStaticVar.gamePlayer._0024NlD();
	}

	public static bool HasGotCycleReward(int _1)
	{
		return GameStaticVar.gamePlayer._0024PlD()?.Contains(_1) ?? false;
	}

	public static bool IsCycleRewardCanGet()
	{
		if (!IsFuncOpen(_1: false))
		{
			return false;
		}
		if (IsActivityRewardTimeEnd(_1: false))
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

	public static bool CheckCanPlay(bool _1)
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

	public static void OnCostItemNotEnough(ItemInfo _1, UIIntent _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataItemInfo itemConfig = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		if (itemConfig == null)
		{
			return;
		}
		if (itemConfig.GetPathList.Count > 0)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotEnoughToPay), ConfigDataUtils._0024kGb(itemConfig.ItemNameStrKey)), () =>
			{
				ItemApproachExtension.StartUITaskByItemApproachData(itemConfig.GetPathList.get_Item(0), _1);
			}, null, MessageBoxType.Normal, _1: true);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotEnough), ConfigDataUtils._0024kGb(itemConfig.ItemNameStrKey)));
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
		return GameStaticVar.gamePlayer._0024MlD();
	}

	public static ItemInfo GetItemInfoByDropGroup(int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(_1, list);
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
		list2.Sort((ConfigDataDiceTableRewardInfo configDataDiceTableRewardInfo, ConfigDataDiceTableRewardInfo configDataDiceTableRewardInfo2) => configDataDiceTableRewardInfo.SlotIndex - configDataDiceTableRewardInfo2.SlotIndex);
		foreach (ConfigDataDiceTableRewardInfo item2 in list2)
		{
			list.Add(GetItemInfoByDropGroup(item2.Reward));
		}
		return list;
	}

	public static void GetCurActivityCycleRewardList(List<ConfigDataDiceAroundRewardInfo> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_1.Clear();
		int activityId = GetActivityId();
		foreach (ConfigDataDiceAroundRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataDiceAroundRewardInfo().Values)
		{
			if (value.OperationID == activityId)
			{
				_1.Add(value);
			}
		}
		_1.Sort((ConfigDataDiceAroundRewardInfo configDataDiceAroundRewardInfo, ConfigDataDiceAroundRewardInfo configDataDiceAroundRewardInfo2) => configDataDiceAroundRewardInfo.ID - configDataDiceAroundRewardInfo2.ID);
	}

	public static List<ExchangeStoreItem> GetStoreItemList(out int _1)
	{
		List<ExchangeStoreItem> list = new List<ExchangeStoreItem>();
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(GetActivityId());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogErrorFormat("DiceTable exchange storeId is null ! activityId = {0}", GetActivityId());
			_1 = 0;
			return list;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Urd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogErrorFormat("DiceTable exchange storeInfo is null , storeId = {0}", recycleStoreInstanceId.Value);
			_1 = 0;
			return list;
		}
		_1 = recycleStoreInstanceId.Value;
		foreach (ExchangeStoreItem item in exchangeStore._0024Shb())
		{
			ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = item._0024fhb();
			if (configDataExchangeStoreItemInfo != null && (configDataExchangeStoreItemInfo.SoldOutShow || !item._0024jhb()))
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
			ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = item._0024fhb();
			if (configDataExchangeStoreItemInfo != null)
			{
				int _2 = 0;
				bool flag = item._0024rhb(GameStaticVar.gamePlayer._0024VgD(), 1, out _2);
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
