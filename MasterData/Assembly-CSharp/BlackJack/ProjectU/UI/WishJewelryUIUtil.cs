using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class WishJewelryUIUtil
{
	public static bool IsFuncOpen(bool p1 = false, int p2 = 0)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SelectWishJewelry, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SelectWishJewelry);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SelectWishJewelry, p1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = ((p2 == 0) ? GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SelectWishJewelry) : GameStaticVar.gamePlayer._0024XZD(p2));
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024fke() != OperationalActivityType.OperationalActivityType_SelectWishJewelry || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static WishJewelryPoolInfo GetPoolInfo(int p1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = GameStaticVar.gamePlayer._0024kee(p1);
		if (wishJewelryPoolInfo == null)
		{
			return new WishJewelryPoolInfo(p1);
		}
		return wishJewelryPoolInfo;
	}

	public static bool HasSelectJewelry(int p1)
	{
		WishJewelryPoolInfo poolInfo = GetPoolInfo(p1);
		int curTrackItemId = poolInfo.CurTrackItemId;
		if (curTrackItemId != 0)
		{
			return !poolInfo.SelectedCoreItemIds.Contains(curTrackItemId);
		}
		return false;
	}

	public static bool CanSelectJewelry(int p1)
	{
		WishJewelryPoolInfo poolInfo = GetPoolInfo(p1);
		return ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(poolInfo.Config.CoreGroupID).Items.Count - poolInfo.SelectedCoreItemIds.Count > poolInfo.Config.TrackUpTimes;
	}

	public static ILBSelectWishJewelryOperationalActivityBase GetActivity(int p1)
	{
		if (!OperateActivityUIUtil.IsActivityOpen(p1))
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024yZD(p1, ActivtyOpenLimitFlag.InOperation) as ILBSelectWishJewelryOperationalActivityBase;
	}

	public static bool HasGiftItems(int p1)
	{
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(p1);
		if (configDataWishJewelryOperationalInfo != null && configDataWishJewelryOperationalInfo.GiftItems != null)
		{
			return configDataWishJewelryOperationalInfo.GiftItems.Count > 0;
		}
		return false;
	}

	public static bool CanClaimGiftItems(int p1)
	{
		ILBSelectWishJewelryOperationalActivityBase activity = GetActivity(p1);
		if (activity != null && HasGiftItems(p1))
		{
			return !activity._0024Xke();
		}
		return false;
	}

	public static bool IsPoolNew(int p1, int p2)
	{
		if (!IsFuncOpen())
		{
			return false;
		}
		GetPoolInfo(p2);
		if (!GameStaticVar.gamePlayer._0024jee(p1, p2))
		{
			return false;
		}
		if (IsPoolClose(p2))
		{
			return false;
		}
		List<int> p3 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelectWishJewelry, p1, out p3);
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		return !p3.Contains(p2);
	}

	public static void AddPoolIdRead(int p1, int p2)
	{
		if (IsFuncOpen() && GameStaticVar.gamePlayer._0024jee(p1, p2))
		{
			List<int> p3 = null;
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_SelectWishJewelry, p1, out p3);
			if (p3 == null)
			{
				p3 = new List<int>();
			}
			if (!p3.Contains(p2))
			{
				p3.Add(p2);
				GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_SelectWishJewelry, p1);
				GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_SelectWishJewelry, p1, p3);
			}
		}
	}

	public static int CompareRewardId(int p1, int p2)
	{
		ConfigDataWishJewelryItemInfo configDataWishJewelryItemInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(p1);
		return ConfigDataLoader.Instance.GetConfigDataWishJewelryItemInfo(p2).Sort - configDataWishJewelryItemInfo.Sort;
	}

	public static bool IsPoolClose(int p1)
	{
		WishJewelryPoolInfo poolInfo = GetPoolInfo(p1);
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

	public static int GetExtraDrawRemainTime(int p1)
	{
		ILBSelectWishJewelryOperationalActivityBase activity = GetActivity(p1);
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(p1);
		if (activity == null || configDataWishJewelryOperationalInfo == null)
		{
			return 0;
		}
		return configDataWishJewelryOperationalInfo.ExtSelectTimeMax - activity._0024Wke();
	}

	public static List<ItemInfo> GetSelectNeedConsumeItems(int p1, int p2, bool p3, out int p4, out int p5)
	{
		ILBSelectWishJewelryOperationalActivityBase activity = GetActivity(p1);
		p4 = 0;
		p5 = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		WishJewelryPoolInfo poolInfo = GetPoolInfo(p2);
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
				int num2 = (int)((configDataItemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ckD((CurrencyType)configDataItemInfo.ID) : GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType));
				num = ((num != -1) ? Math.Min(num, num2 / singleConsumeItem.Count) : (num2 / singleConsumeItem.Count));
			}
		}
		int num3 = (p3 ? 1 : 5);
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
			p4 += num;
		}
		int num4 = num3 - num;
		if (num4 > 0)
		{
			ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(activity._0024eke());
			int val = configDataWishJewelryOperationalInfo.ExtSelectTimeMax - activity._0024Wke();
			num4 = Math.Min(num4, val);
			if (num4 > 0)
			{
				foreach (ItemInfo singleExtConsumeItem in configDataWishJewelryOperationalInfo.SingleExtConsumeItems)
				{
					ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleExtConsumeItem.ItemId);
					if (configDataItemInfo3 != null && singleExtConsumeItem.Count > 0)
					{
						int num5 = (int)((configDataItemInfo3.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ckD((CurrencyType)configDataItemInfo3.ID) : GameStaticVar.gamePlayer._0024Sud(configDataItemInfo3.ID, configDataItemInfo3.ItemType));
						num4 = Math.Min(num4, num5 / singleExtConsumeItem.Count);
					}
				}
			}
			if (num4 > 0)
			{
				p4 += num4;
				p5 += num4;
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
