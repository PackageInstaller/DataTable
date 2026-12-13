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
		int result = GameStaticVar.gamePlayer._0024VlD(CampType.CampType_Normal);
		int  = 0;
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_DiyMap, _1: false) && GameStaticVar.gamePlayer._0024YlD() != 0)
		{
			result = GameStaticVar.gamePlayer._0024YlD();
		}
		if (GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_OperationalActivity, out ))
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestival);
			if (FestivalUtility.IsOpen() && activityInfo._0024QIe().OperationalActivityParms.Count > 0)
			{
				result = activityInfo._0024QIe().OperationalActivityParms.get_Item(0).P1;
			}
		}
		return result;
	}

	public static long GetTimeStamp(DateTime _1)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		return (long)(_1 - dateTime).TotalSeconds;
	}

	public static void ConvertItemsToBagItemBase(List<ItemInfo> _1, out List<BagItem> _1, int _1 = 1)
	{
		_1 = new List<BagItem>();
		if (_1 == null)
		{
			return;
		}
		foreach (ItemInfo item2 in _1)
		{
			BagItem item = new BagItem(item2.ItemType, item2.ItemId, item2.Count * _1);
			_1.Add(item);
		}
	}

	public static void ConvertDropIdToBagItemBase(int _1, out List<BagItem> _1)
	{
		_1 = new List<BagItem>();
		ConvertDropIdToBagItemBaseImp(_1, _1);
	}

	public static void CovertDropIdsToBagItem(IEnumerable<int> _1, List<BagItem> _1)
	{
		foreach (int item in _1)
		{
			ConvertDropIdToBagItemBaseImp(item, _1, _1: false);
		}
		_1.Sort(UIUtility.OnBagItemSort);
	}

	public static void ConvertDropIdToBagItemBaseImp(int _1, List<BagItem> _1, bool _1 = true)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		m_randomItems.Clear();
		m_hideCountItems.Clear();
		if (configDataDropGroupInfo.ShowItems == null || configDataDropGroupInfo.ShowItems.Count == 0)
		{
			GetRandomDropItems(configDataDropGroupInfo.RandomDropIds, _1);
			GetDropItems(configDataDropGroupInfo.ConstantDropIds, _1);
		}
		else
		{
			foreach (ItemInfo showItem in configDataDropGroupInfo.ShowItems)
			{
				BagItem bagItem = new BagItem(showItem.ItemType, showItem.ItemId, showItem.Count);
				AddItem(_1, bagItem);
			}
		}
		if (_1)
		{
			_1.Sort(UIUtility.OnBagItemSort);
		}
		ResetItemsCount(_1);
		m_randomItems.Clear();
		m_hideCountItems.Clear();
	}

	public static void GetRandomDropItems(List<int> _1, List<BagItem> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataRandomDropRewardInfo configDataRandomDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(item);
			if (configDataRandomDropRewardInfo == null)
			{
				continue;
			}
			foreach (ItemInfo showItem in configDataRandomDropRewardInfo.ShowItems)
			{
				BagItem bagItem = new BagItem(showItem.ItemType, showItem.ItemId, showItem.Count);
				AddItem(_1, bagItem);
			}
		}
	}

	public static void GetDropItems(List<int> _1, List<BagItem> _1)
	{
		foreach (int item in _1)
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
				int num = item2.Count;
				if (isHideCount)
				{
					num = 0;
				}
				BagItem bagItem = new BagItem(item2.ItemType, item2.ItemId, num);
				AddItem(_1, bagItem);
			}
		}
	}

	public static void AddItem(List<BagItem> _1, BagItem _1)
	{
		bool flag = false;
		if (_1.m_count == -1 && !ContainInList(_1, m_randomItems))
		{
			m_randomItems.Add(_1);
		}
		if (_1.m_count == 0 && !ContainInList(_1, m_hideCountItems))
		{
			m_hideCountItems.Add(_1);
		}
		foreach (BagItem item in _1)
		{
			if (item.m_itemId == _1.m_itemId && item.m_type == _1.m_type)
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

	private static bool ContainInList(BagItem _1, List<BagItem> _1)
	{
		if (_1 == null || _1 == null || _1.Count < 1)
		{
			return false;
		}
		BagItem bagItem = _1.Find((BagItem bagItem2) => bagItem2.m_itemId == _1.m_itemId && bagItem2.m_type == _1.m_type);
		return bagItem != null;
	}

	private static void ResetItemsCount(List<BagItem> _1)
	{
		foreach (BagItem item in _1)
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

	public static List<ConfigDataMissionInfo> GetReceivedMissionInfosByType(IEnumerable<int> _1, MissionType _1)
	{
		List<ConfigDataMissionInfo> list = new List<ConfigDataMissionInfo>();
		foreach (int item in _1)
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
			if (item2.MissionType == _1)
			{
				list2.Add(item2);
			}
		}
		return list2;
	}

	public static List<ILBGamePlayerProcessingMissionBase> FindProcessingCollectableMissionItems(List<ILBGamePlayerProcessingMissionBase> _1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			if (item._0024tHe())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<ILBGamePlayerProcessingMissionBase> FindProcessingNonCollectableCompletMissionItems(List<ILBGamePlayerProcessingMissionBase> _1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		foreach (ILBGamePlayerProcessingMissionBase item in _1)
		{
			if (!item._0024tHe())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static List<int> CheckAdventureWayPointEventBagFull(int _1)
	{
		List<int> list = new List<int>();
		ConvertDropIdToBagItemBase(_1, out var _2);
		List<int> pastActivityUnlockItemIdList = OperateActivityUIUtil.GetPastActivityUnlockItemIdList();
		foreach (BagItem item in _2)
		{
			if (pastActivityUnlockItemIdList.Contains(item.m_itemId) && GameStaticVar.gamePlayer._0024GHD(item.m_type, item.m_itemId) <= GameStaticVar.gamePlayer._0024Qtd(item.m_itemId, item.m_type))
			{
				list.Add(item.m_itemId);
			}
		}
		return list;
	}
}
