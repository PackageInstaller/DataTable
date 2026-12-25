using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.UI;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Utility;

public static class CommonLogicUtil
{
	private static List<BagItem> m_randomItems = new List<BagItem>();

	private static List<BagItem> m_hideCountItems = new List<BagItem>();

	public static int GetCurCampId()
	{
		int result = GameStaticVar.gamePlayer._0024XmD(CampType.CampType_Normal);
		int p = 0;
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DiyMap, p2: false) && GameStaticVar.gamePlayer._0024AMD() != 0)
		{
			result = GameStaticVar.gamePlayer._0024AMD();
		}
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_OperationalActivity, out p))
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestival);
			if (FestivalUtility.IsOpen() && activityInfo._0024Fke().OperationalActivityParms.Count > 0)
			{
				result = activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return result;
	}

	public static long GetTimeStamp(DateTime p1)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(p1 - dateTime).TotalSeconds;
	}

	public static void ConvertItemsToBagItemBase(List<ItemInfo> p1, out List<BagItem> p2, int p3 = 1)
	{
		p2 = new List<BagItem>();
		if (p1 == null)
		{
			return;
		}
		foreach (ItemInfo item2 in p1)
		{
			BagItem item = new BagItem(item2.ItemType, item2.ItemId, item2.Count * p3);
			p2.Add(item);
		}
	}

	public static void ConvertDropIdToBagItemBase(int p1, out List<BagItem> p2)
	{
		p2 = new List<BagItem>();
		ConvertDropIdToBagItemBaseImp(p1, p2);
	}

	public static void CovertDropIdsToBagItem(IEnumerable<int> p1, List<BagItem> p2)
	{
		foreach (int item in p1)
		{
			ConvertDropIdToBagItemBaseImp(item, p2, p3: false);
		}
		p2.Sort(UIUtility.OnBagItemSort);
	}

	public static void ConvertDropIdToBagItemBaseImp(int p1, List<BagItem> p2, bool p3 = true)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		m_randomItems.Clear();
		m_hideCountItems.Clear();
		if (configDataDropGroupInfo.ShowItems == null || configDataDropGroupInfo.ShowItems.Count == 0)
		{
			GetRandomDropItems(configDataDropGroupInfo.RandomDropIds, p2);
			GetDropItems(configDataDropGroupInfo.ConstantDropIds, p2);
		}
		else
		{
			foreach (ItemInfo showItem in configDataDropGroupInfo.ShowItems)
			{
				BagItem p4 = new BagItem(showItem.ItemType, showItem.ItemId, showItem.Count);
				AddItem(p2, p4);
			}
		}
		if (p3)
		{
			p2.Sort(UIUtility.OnBagItemSort);
		}
		ResetItemsCount(p2);
		m_randomItems.Clear();
		m_hideCountItems.Clear();
	}

	public static void GetRandomDropItems(List<int> p1, List<BagItem> p2)
	{
		foreach (int item in p1)
		{
			ConfigDataRandomDropRewardInfo configDataRandomDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(item);
			if (configDataRandomDropRewardInfo == null)
			{
				continue;
			}
			foreach (ItemInfo showItem in configDataRandomDropRewardInfo.ShowItems)
			{
				BagItem p3 = new BagItem(showItem.ItemType, showItem.ItemId, showItem.Count);
				AddItem(p2, p3);
			}
		}
	}

	public static void GetDropItems(List<int> p1, List<BagItem> p2)
	{
		foreach (int item in p1)
		{
			ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(item);
			if (configDataDropRewardInfo == null)
			{
				continue;
			}
			RepeatedField<ItemInfo> dropRewards = configDataDropRewardInfo.DropRewards;
			bool isHideCount = configDataDropRewardInfo.IsHideCount;
			foreach (ItemInfo item2 in dropRewards)
			{
				int p3 = item2.Count;
				if (isHideCount)
				{
					p3 = 0;
				}
				BagItem p4 = new BagItem(item2.ItemType, item2.ItemId, p3);
				AddItem(p2, p4);
			}
		}
	}

	public static void AddItem(List<BagItem> p1, BagItem p2)
	{
		bool flag = false;
		if (p2.m_count == -1 && !ContainInList(p2, m_randomItems))
		{
			m_randomItems.Add(p2);
		}
		if (p2.m_count == 0 && !ContainInList(p2, m_hideCountItems))
		{
			m_hideCountItems.Add(p2);
		}
		foreach (BagItem item in p1)
		{
			if (item.m_itemId == p2.m_itemId && item.m_type == p2.m_type)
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

	private static bool ContainInList(BagItem p1, List<BagItem> p2)
	{
		if (p1 == null || p2 == null || p2.Count < 1)
		{
			return false;
		}
		BagItem bagItem = p2.Find((BagItem bagItem2) => bagItem2.m_itemId == p1.m_itemId && bagItem2.m_type == p1.m_type);
		return bagItem != null;
	}

	private static void ResetItemsCount(List<BagItem> p1)
	{
		foreach (BagItem item in p1)
		{
			if (ContainInList(item, m_randomItems) && (item.m_count > -1 || ContainInList(item, m_hideCountItems)))
			{
				item.m_count = 0;
			}
			else if (ContainInList(item, m_randomItems))
			{
				item.m_count = -1;
			}
		}
	}

	public static List<ConfigDataMissionInfo> GetReceivedMissionInfosByType(IEnumerable<int> p1, MissionType p2)
	{
		List<ConfigDataMissionInfo> list = new List<ConfigDataMissionInfo>();
		foreach (int item in p1)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null)
			{
				list.Add(configDataMissionInfo);
			}
		}
		List<ConfigDataMissionInfo> list2 = new List<ConfigDataMissionInfo>();
		foreach (ConfigDataMissionInfo item2 in list)
		{
			if (item2.MissionType == p2)
			{
				list2.Add(item2);
			}
		}
		return list2;
	}

	public static List<ILBGamePlayerProcessingMissionBase> FindProcessingCollectableMissionItems(List<ILBGamePlayerProcessingMissionBase> p1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (ILBGamePlayerProcessingMissionBase item in p1)
		{
			if (item._0024ije())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<ILBGamePlayerProcessingMissionBase> FindProcessingNonCollectableCompletMissionItems(List<ILBGamePlayerProcessingMissionBase> p1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (ILBGamePlayerProcessingMissionBase item in p1)
		{
			if (!item._0024ije())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<int> CheckAdventureWayPointEventBagFull(int p1)
	{
		List<int> list = new List<int>();
		ConvertDropIdToBagItemBase(p1, out var p2);
		List<int> pastActivityUnlockItemIdList = OperateActivityUIUtil.GetPastActivityUnlockItemIdList();
		foreach (BagItem item in p2)
		{
			if (pastActivityUnlockItemIdList.Contains(item.m_itemId) && GameStaticVar.gamePlayer._0024IID(item.m_type, item.m_itemId) <= GameStaticVar.gamePlayer._0024Sud(item.m_itemId, item.m_type))
			{
				list.Add(item.m_itemId);
			}
		}
		return list;
	}
}
