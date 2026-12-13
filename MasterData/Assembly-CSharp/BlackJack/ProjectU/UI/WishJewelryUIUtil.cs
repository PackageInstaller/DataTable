using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class WishJewelryUIUtil
{
	public static bool IsFuncOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_SelectWishJewelry, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelectWishJewelry);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SelectWishJewelry, _1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_SelectWishJewelry);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static WishJewelryPoolInfo GetPoolInfo(int _1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = GameStaticVar.gamePlayer._0024DXD(_1);
		if (wishJewelryPoolInfo == null)
		{
			return new WishJewelryPoolInfo(_1);
		}
		return wishJewelryPoolInfo;
	}

	public static bool HasSelectJewelry(int _1)
	{
		WishJewelryPoolInfo poolInfo = GetPoolInfo(_1);
		int curTrackItemId = poolInfo.CurTrackItemId;
		if (curTrackItemId != 0)
		{
			return !poolInfo.SelectedCoreItemIds.Contains(curTrackItemId);
		}
		return false;
	}

	public static bool CanSelectJewelry(int _1)
	{
		WishJewelryPoolInfo poolInfo = GetPoolInfo(_1);
		return ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(poolInfo.Config.CoreGroupID).Items.Count - poolInfo.SelectedCoreItemIds.Count > poolInfo.Config.TrackUpTimes;
	}

	public static ILBSelectWishJewelryOperationalActivityBase GetActivity(int _1)
	{
		if (!OperateActivityUIUtil.IsActivityOpen(_1))
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024ETD(_1, ActivtyOpenLimitFlag.InOperation) as ILBSelectWishJewelryOperationalActivityBase;
	}

	public static bool HasGiftItems(int _1)
	{
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024cXD(_1);
		if (configDataWishJewelryOperationalInfo != null && configDataWishJewelryOperationalInfo.GiftItems != null)
		{
			return configDataWishJewelryOperationalInfo.GiftItems.Count > 0;
		}
		return false;
	}

	public static bool CanClaimGiftItems(int _1)
	{
		ILBSelectWishJewelryOperationalActivityBase activity = GetActivity(_1);
		if (activity != null && HasGiftItems(_1))
		{
			return !activity._0024WCe();
		}
		return false;
	}

	public static bool IsPoolNew(int _1, int _1)
	{
		if (!IsFuncOpen())
		{
			return false;
		}
		GetPoolInfo(_1);
		if (!GameStaticVar.gamePlayer._0024CXD(_1, _1))
		{
			return false;
		}
		if (IsPoolClose(_1))
		{
			return false;
		}
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_SelectWishJewelry, _1, out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		return !_2.Contains(_1);
	}

	public static void AddPoolIdRead(int _1, int _1)
	{
		if (IsFuncOpen() && GameStaticVar.gamePlayer._0024CXD(_1, _1))
		{
			List<int> _2 = null;
			GameStaticVar.gamePlayer._0024RUd(GameFunctionType.GameFunctionType_SelectWishJewelry, _1, out _2);
			if (_2 == null)
			{
				_2 = new List<int>();
			}
			if (!_2.Contains(_1))
			{
				_2.Add(_1);
				GameStaticVar.gamePlayer._0024rUd(GameFunctionType.GameFunctionType_SelectWishJewelry, _1);
				GameStaticVar.gamePlayer._0024QUd(GameFunctionType.GameFunctionType_SelectWishJewelry, _1, _2);
			}
		}
	}

	public static int CompareRewardId(int _1, int _1)
	{
		ConfigDataWishJewelryItemInfo configDataWishJewelryItemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(_1);
		return ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(_1).Sort - configDataWishJewelryItemInfo.Sort;
	}

	public static bool IsPoolClose(int _1)
	{
		WishJewelryPoolInfo poolInfo = GetPoolInfo(_1);
		if (poolInfo == null)
		{
			return false;
		}
		if (poolInfo.IsClosed)
		{
			return true;
		}
		ConfigDataWishJewelryGroupInfo configDataWishJewelryGroupInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(poolInfo.Config.CoreGroupID);
		if (poolInfo.SelectedCoreItemIds.Count == configDataWishJewelryGroupInfo.Items.Count)
		{
			return true;
		}
		return false;
	}

	public static int GetExtraDrawRemainTime(int _1)
	{
		ILBSelectWishJewelryOperationalActivityBase activity = GetActivity(_1);
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024cXD(_1);
		if (activity == null || configDataWishJewelryOperationalInfo == null)
		{
			return 0;
		}
		return configDataWishJewelryOperationalInfo.ExtSelectTimeMax - activity._0024VCe();
	}

	public static List<ItemInfo> GetSelectNeedConsumeItems(int _1, int _1, bool _1, out int _1, out int _1)
	{
		ILBSelectWishJewelryOperationalActivityBase activity = GetActivity(_1);
		_1 = 0;
		_1 = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		WishJewelryPoolInfo poolInfo = GetPoolInfo(_1);
		if (poolInfo == null || poolInfo.Config == null || activity == null)
		{
			return list;
		}
		int num = -1;
		foreach (ItemInfo singleConsumeItem in poolInfo.Config.SingleConsumeItems)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleConsumeItem.ItemId);
			if (configDataItemInfo != null && singleConsumeItem.Count > 0)
			{
				int num2 = (int)((configDataItemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024BeD((CurrencyType)configDataItemInfo.ID) : GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType));
				num = ((num != -1) ? Math.Min(num, num2 / singleConsumeItem.Count) : (num2 / singleConsumeItem.Count));
			}
		}
		int num3 = (_1 ? 1 : 5);
		if (num == -1)
		{
			num = 0;
		}
		else if (num > num3)
		{
			num = num3;
		}
		if (num > 0)
		{
			foreach (ItemInfo singleConsumeItem2 in poolInfo.Config.SingleConsumeItems)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleConsumeItem2.ItemId);
				if (configDataItemInfo2 != null && singleConsumeItem2.Count > 0)
				{
					ItemInfo item = new ItemInfo
					{
						ItemId = configDataItemInfo2.ID,
						ItemType = configDataItemInfo2.ItemType,
						Count = singleConsumeItem2.Count * num
					};
					list.Add(item);
				}
			}
			_1 += num;
		}
		int num4 = num3 - num;
		if (num4 > 0)
		{
			ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024cXD(activity._0024dCe());
			int val = configDataWishJewelryOperationalInfo.ExtSelectTimeMax - activity._0024VCe();
			num4 = Math.Min(num4, val);
			if (num4 > 0)
			{
				foreach (ItemInfo singleExtConsumeItem in configDataWishJewelryOperationalInfo.SingleExtConsumeItems)
				{
					ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleExtConsumeItem.ItemId);
					if (configDataItemInfo3 != null && singleExtConsumeItem.Count > 0)
					{
						int num5 = (int)((configDataItemInfo3.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024BeD((CurrencyType)configDataItemInfo3.ID) : GameStaticVar.gamePlayer._0024MOd(configDataItemInfo3.ID, configDataItemInfo3.ItemType));
						num4 = Math.Min(num4, num5 / singleExtConsumeItem.Count);
					}
				}
			}
			if (num4 > 0)
			{
				_1 += num4;
				_1 += num4;
				foreach (ItemInfo singleExtConsumeItem2 in configDataWishJewelryOperationalInfo.SingleExtConsumeItems)
				{
					ConfigDataItemInfo configDataItemInfo4 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleExtConsumeItem2.ItemId);
					if (configDataItemInfo4 != null && singleExtConsumeItem2.Count > 0)
					{
						ItemInfo item2 = new ItemInfo
						{
							ItemId = configDataItemInfo4.ID,
							ItemType = configDataItemInfo4.ItemType,
							Count = singleExtConsumeItem2.Count * num4
						};
						list.Add(item2);
					}
				}
			}
		}
		return list;
	}
}
