using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class RuneStore : BaseStore
{
	private Dictionary<int, int> m_HadGiftNumDic = new Dictionary<int, int>();

	public static RuneStore GetStore()
	{
		return StoreManager.GetStore<RuneStore>();
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
	}

	public List<TDCommonItem> OnGetAllGiftList()
	{
		return TDCommonItemTable.OnGetAllFixAndSelectGiftList();
	}

	public bool OnCheckCanCompose(int composeID, int composeNum, out List<RewardData> composeList)
	{
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
		Dictionary<int, Dictionary<int, int>> curCost = new Dictionary<int, Dictionary<int, int>>();
		if (OnComputeCanCompose(composeID, composeNum, dictionary, curCost, null, isUseGift: true, isAddMapCost: true))
		{
			composeList = OnGetRewardList(dictionary);
			return true;
		}
		composeList = null;
		return false;
	}

	public bool OnCheckCanCompose(int composeID, int composeNum, Dictionary<int, Dictionary<int, int>> mapCostCache, Dictionary<int, Dictionary<int, int>> curCostCache, Dictionary<int, Dictionary<int, int>> tmpCostCache, bool isUesGift, bool isAddMap)
	{
		return OnComputeCanCompose(composeID, composeNum, mapCostCache, curCostCache, tmpCostCache, isUesGift, isAddMap);
	}

	public bool OnCheckCanGetByGiftBag(RewardData cost, bool isUseGift, Dictionary<int, Dictionary<int, int>> costMap, Dictionary<int, Dictionary<int, int>> curCost, Dictionary<int, Dictionary<int, int>> threeCost, bool isAddMap = true)
	{
		int itemNum = cost.itemNum;
		if (itemNum <= 0)
		{
			MJLog.LogError("CheckCanCompose needItemNum <= 0, ItemId = {0},  ItemType = {1}", cost.itemId, cost.itemType);
			return true;
		}
		if (curCost == null)
		{
			curCost = new Dictionary<int, Dictionary<int, int>>();
		}
		int num = OnGetNumByTypeWithId(costMap, cost.itemType, cost.itemId);
		int num2 = OnGetNumByTypeWithId(curCost, cost.itemType, cost.itemId);
		int num3 = OnGetNumByTypeWithId(threeCost, cost.itemType, cost.itemId);
		int itemNum2 = AzurWorld.ItemMgr.GetItemNum(cost.itemType, cost.itemId);
		itemNum2 -= num + num2 + num3;
		if (itemNum2 >= itemNum)
		{
			OnAddNumByTypeWithId(threeCost ?? curCost, cost.itemType, cost.itemId, itemNum);
			if (isAddMap)
			{
				OnAddNumByTypeWithId((threeCost != null) ? curCost : costMap, cost.itemType, cost.itemId, itemNum);
			}
			return true;
		}
		itemNum -= itemNum2;
		if (!isUseGift)
		{
			return false;
		}
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
		OnAddNumByTypeWithId(dictionary, cost.itemType, cost.itemId, itemNum2);
		Dictionary<int, int> dictionary2 = OnGetRefreshBagGiftNum();
		foreach (TDCommonItem item in OnGetAllItemsInGift(cost.itemId, cost.itemType))
		{
			int id = item.id;
			List<RewardData> list = item.OnGetGiftBagRewardList();
			if (!dictionary2.TryGetValue(id, out var value))
			{
				continue;
			}
			int num4 = OnGetNumByTypeWithId(costMap, 3, id);
			int num5 = OnGetNumByTypeWithId(curCost, 3, id);
			int num6 = OnGetNumByTypeWithId(dictionary, 3, id);
			int num7 = OnGetNumByTypeWithId(threeCost, 3, id);
			value -= num4 + num5 + num6 + num7;
			if (value <= 0)
			{
				continue;
			}
			foreach (RewardData item2 in list)
			{
				int itemId = item2.itemId;
				int itemType = item2.itemType;
				int itemNum3 = item2.itemNum;
				if (itemId == cost.itemId && itemType == cost.itemType)
				{
					int num8 = Mathf.CeilToInt((float)itemNum * 1f / (float)itemNum3);
					if (num8 <= value)
					{
						itemNum = 0;
						OnAddNumByTypeWithId(dictionary, 3, id, num8);
					}
					else
					{
						itemNum -= value * itemNum3;
						OnAddNumByTypeWithId(dictionary, 3, id, value);
					}
					break;
				}
			}
			if (itemNum <= 0)
			{
				break;
			}
		}
		bool flag = itemNum == 0;
		if (flag)
		{
			if (threeCost == null)
			{
				OnMergeCostMap(curCost, dictionary);
			}
			else
			{
				OnMergeCostMap(threeCost, dictionary);
			}
			if (isAddMap)
			{
				if (threeCost == null)
				{
					OnMergeCostMap(costMap, dictionary);
					return flag;
				}
				OnMergeCostMap(curCost, dictionary);
			}
		}
		return flag;
	}

	public int OnGetNumByTypeWithId(Dictionary<int, Dictionary<int, int>> costMap, int itemType, int itemId)
	{
		if (costMap == null)
		{
			return 0;
		}
		if (costMap.TryGetValue(itemType, out var value) && value.TryGetValue(itemId, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public void OnAddNumByTypeWithId(Dictionary<int, Dictionary<int, int>> costMap, int itemType, int itemId, int itemNum)
	{
		if (costMap == null || itemNum == 0)
		{
			return;
		}
		if (costMap.TryGetValue(itemType, out var value))
		{
			if (value.TryGetValue(itemId, out var value2))
			{
				value.set_Item(itemId, value2 + itemNum);
			}
			else
			{
				value.set_Item(itemId, itemNum);
			}
		}
		else
		{
			costMap.set_Item(itemType, new Dictionary<int, int> { { itemId, itemNum } });
		}
	}

	public List<RewardData> OnGetRewardList(Dictionary<int, Dictionary<int, int>> itemDic)
	{
		if (itemDic == null)
		{
			return null;
		}
		List<RewardData> list = new List<RewardData>(10);
		foreach (KeyValuePair<int, Dictionary<int, int>> item2 in itemDic)
		{
			int key = item2.Key;
			foreach (KeyValuePair<int, int> item3 in item2.Value)
			{
				RewardData item = new RewardData
				{
					itemType = key,
					itemId = item3.Key,
					itemNum = item3.Value
				};
				list.Add(item);
			}
		}
		return list;
	}

	public List<RewardData> OnGetRewardList(Dictionary<int, Dictionary<int, int>> itemDic, RewardData excludeData)
	{
		if (itemDic == null)
		{
			return null;
		}
		List<RewardData> list = new List<RewardData>(10);
		foreach (KeyValuePair<int, Dictionary<int, int>> item2 in itemDic)
		{
			int key = item2.Key;
			foreach (KeyValuePair<int, int> item3 in item2.Value)
			{
				if (excludeData.itemType != key || excludeData.itemId != item3.Key)
				{
					RewardData item = new RewardData
					{
						itemType = key,
						itemId = item3.Key,
						itemNum = item3.Value
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	public Dictionary<int, int> OnGetRefreshBagGiftNum()
	{
		m_HadGiftNumDic.Clear();
		foreach (TDCommonItem item in TDCommonItemTable.OnGetAllFixAndSelectGiftList())
		{
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(item.id);
			if (itemNumByItemId > 0)
			{
				m_HadGiftNumDic.Add(item.id, itemNumByItemId);
			}
		}
		return m_HadGiftNumDic;
	}

	public List<TDCommonItem> OnGetAllItemsInGift(int itemID, int itemType, bool isHadInBag = true)
	{
		List<TDCommonItem> list = TDCommonItemTable.OnGetAllFixAndSelectGiftList();
		List<TDCommonItem> list2 = new List<TDCommonItem>();
		foreach (TDCommonItem item in list)
		{
			List<RewardData> list3 = item.OnGetGiftBagRewardList();
			if (list3 == null || list3.Count == 0 || (isHadInBag && AzurWorld.BagMgr.getItemNumByItemId(item.id) <= 0))
			{
				continue;
			}
			foreach (RewardData item2 in list3)
			{
				if (item2.itemId == itemID && item2.itemType == itemType)
				{
					list2.Add(item);
					break;
				}
			}
		}
		return list2;
	}

	public bool OnCheckIsCanMaterialByRuneId(int talentRuneId, bool useGiftBag = true, Dictionary<int, Dictionary<int, int>> mapCostCache = null, bool isAddMapCost = false, bool canCompose = true)
	{
		if (mapCostCache == null)
		{
			mapCostCache = new Dictionary<int, Dictionary<int, int>>();
		}
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
		TDTalentRune data = TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetData(talentRuneId);
		if (data == null)
		{
			return false;
		}
		int runeItem = data.runeItem;
		if (!OnComputeCanCompose(runeItem, 1, mapCostCache, dictionary, null, useGiftBag, isAddMapCost: true, canCompose))
		{
			return false;
		}
		foreach (List<int> item in data.equipRuneCoin)
		{
			if (item == null || item.Count < 2)
			{
				continue;
			}
			int itemId = item.get_Item(0);
			int num = item.get_Item(1);
			int num2 = OnGetNumByTypeWithId(mapCostCache, 10, itemId);
			int num3 = OnGetNumByTypeWithId(dictionary, 10, itemId);
			int itemNum = AzurWorld.ItemMgr.GetItemNum(DataConst.ResType.currency, itemId);
			itemNum -= num2 + num3;
			if (itemNum < num)
			{
				if (!useGiftBag)
				{
					return false;
				}
				RewardData cost = new RewardData
				{
					itemType = 10,
					itemId = itemId,
					itemNum = num - itemNum
				};
				OnAddNumByTypeWithId(dictionary, 10, itemId, itemNum);
				if (!OnCheckCanGetByGiftBag(cost, isUseGift: true, mapCostCache, dictionary, null, isAddMap: false))
				{
					return false;
				}
			}
			else
			{
				OnAddNumByTypeWithId(dictionary, 10, itemId, num);
			}
		}
		int equipRuneThroughCoin = data.equipRuneThroughCoin;
		int itemId2 = 2;
		int itemNum2 = AzurWorld.ItemMgr.GetItemNum(DataConst.ResType.currency, itemId2);
		int num4 = OnGetNumByTypeWithId(mapCostCache, 10, itemId2);
		int num5 = OnGetNumByTypeWithId(dictionary, 10, itemId2);
		itemNum2 -= num4 + num5;
		if (itemNum2 < equipRuneThroughCoin)
		{
			if (!useGiftBag)
			{
				return false;
			}
			RewardData cost2 = new RewardData
			{
				itemType = 10,
				itemId = itemId2,
				itemNum = equipRuneThroughCoin - itemNum2
			};
			OnAddNumByTypeWithId(dictionary, 10, itemId2, itemNum2);
			if (!OnCheckCanGetByGiftBag(cost2, isUseGift: true, mapCostCache, dictionary, null, isAddMap: false))
			{
				return false;
			}
		}
		else
		{
			OnAddNumByTypeWithId(dictionary, 10, itemId2, equipRuneThroughCoin);
		}
		if (isAddMapCost)
		{
			OnMergeCostMap(mapCostCache, dictionary);
		}
		return true;
	}

	public bool OnComputeCanCompose(int composeID, int composeNum, Dictionary<int, Dictionary<int, int>> costMap, Dictionary<int, Dictionary<int, int>> curCost = null, Dictionary<int, Dictionary<int, int>> tmpCostCache = null, bool isUseGift = true, bool isAddMapCost = false, bool canCompose = true, HashSet<int> hadList = null)
	{
		if (hadList != null && hadList.Contains(composeID))
		{
			return false;
		}
		if (hadList == null)
		{
			hadList = new HashSet<int>();
		}
		if (costMap == null)
		{
			costMap = new Dictionary<int, Dictionary<int, int>>();
		}
		if (curCost == null)
		{
			curCost = new Dictionary<int, Dictionary<int, int>>();
		}
		if (tmpCostCache == null)
		{
			tmpCostCache = new Dictionary<int, Dictionary<int, int>>();
		}
		int itemType = 3;
		int num = OnGetNumByTypeWithId(costMap, itemType, composeID);
		int num2 = OnGetNumByTypeWithId(curCost, itemType, composeID);
		int num3 = OnGetNumByTypeWithId(tmpCostCache, itemType, composeID);
		int itemNum = AzurWorld.ItemMgr.GetItemNum(itemType, composeID);
		itemNum -= num + num2 + num3;
		if (itemNum >= composeNum)
		{
			OnAddNumByTypeWithId(tmpCostCache, itemType, composeID, composeNum);
			if (isAddMapCost)
			{
				OnAddNumByTypeWithId(curCost, itemType, composeID, composeNum);
			}
			return true;
		}
		bool flag = false;
		TDTalentRuneCompose data = TDBaseTable<TDTalentRuneComposeTable, TDTalentRuneCompose, int>.GetData(composeID);
		if (data == null || !WorldAdapter.CheckConditionIsComplete(data.condition, isGroup: true))
		{
			hadList.Add(composeID);
			flag = true;
			canCompose = false;
		}
		if (canCompose)
		{
			OnAddNumByTypeWithId(tmpCostCache, itemType, composeID, itemNum);
			composeNum -= itemNum;
			foreach (CommonItem item in data.OnGetItemList())
			{
				int num4 = (int)item.itemNum * composeNum;
				int itemNum2 = AzurWorld.ItemMgr.GetItemNum((int)item.itemType, (int)item.itemId);
				int num5 = OnGetNumByTypeWithId(costMap, (int)item.itemType, (int)item.itemId);
				int num6 = OnGetNumByTypeWithId(curCost, (int)item.itemType, (int)item.itemId);
				int num7 = OnGetNumByTypeWithId(tmpCostCache, (int)item.itemType, (int)item.itemId);
				int num8 = itemNum2 - (num5 + num6 + num7);
				if (num8 >= num4)
				{
					OnAddNumByTypeWithId(tmpCostCache, (int)item.itemType, (int)item.itemId, num4);
					continue;
				}
				num4 -= num8;
				OnAddNumByTypeWithId(tmpCostCache, (int)item.itemType, (int)item.itemId, num8);
				if (TDTalentRuneComposeTable.IsComposeMaterial((int)item.itemId))
				{
					if (OnComputeCanCompose((int)item.itemId, num4, costMap, curCost, tmpCostCache, isUseGift: false, isAddMapCost: false, canCompose: true, hadList))
					{
						continue;
					}
					flag = true;
					break;
				}
				flag = true;
				break;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			tmpCostCache.Clear();
			if (!isUseGift)
			{
				hadList.Add(composeID);
				return false;
			}
			RewardData cost = new RewardData
			{
				itemType = 3,
				itemId = composeID,
				itemNum = composeNum
			};
			if (!OnCheckCanGetByGiftBag(cost, isUseGift: true, costMap, curCost, tmpCostCache, isAddMap: false))
			{
				hadList.Add(composeID);
				return false;
			}
		}
		if (isAddMapCost)
		{
			OnMergeCostMap(curCost, tmpCostCache);
		}
		return true;
	}

	public void OnMergeCostMap(Dictionary<int, Dictionary<int, int>> target, Dictionary<int, Dictionary<int, int>> source)
	{
		if (target == null || source == null)
		{
			return;
		}
		foreach (KeyValuePair<int, Dictionary<int, int>> item in source)
		{
			foreach (KeyValuePair<int, int> item2 in item.Value)
			{
				OnAddNumByTypeWithId(target, item.Key, item2.Key, item2.Value);
			}
		}
	}

	public bool OnGetCheckAllCanGrantList(List<int> needGrantList, bool useGiftBag, bool canCompose, out List<int> canGrantList, out List<RewardData> canGrantMaterialsRewardList)
	{
		canGrantList = new List<int>();
		canGrantMaterialsRewardList = new List<RewardData>();
		if (needGrantList == null || needGrantList.Count == 0)
		{
			return false;
		}
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>(6);
		bool flag = false;
		for (int i = 0; i < needGrantList.Count; i++)
		{
			int num = needGrantList.get_Item(i);
			if (OnCheckIsCanMaterialByRuneId(num, useGiftBag, dictionary, isAddMapCost: true, canCompose))
			{
				flag = true;
				canGrantList.Add(num);
			}
			else
			{
				canGrantList.Add(0);
			}
		}
		if (flag)
		{
			canGrantMaterialsRewardList = OnGetRewardList(dictionary);
		}
		return flag;
	}

	public bool OnGetCheckIsEnoughAllGrant(List<int> needGrantList, bool useGiftBag, bool canCompose)
	{
		if (needGrantList == null || needGrantList.Count == 0)
		{
			return false;
		}
		Dictionary<int, Dictionary<int, int>> mapCostCache = new Dictionary<int, Dictionary<int, int>>(6);
		bool result = true;
		for (int i = 0; i < needGrantList.Count; i++)
		{
			int talentRuneId = needGrantList.get_Item(i);
			if (!OnCheckIsCanMaterialByRuneId(talentRuneId, useGiftBag, mapCostCache, isAddMapCost: true, canCompose))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void RequestComposeRune(int runeID, List<CommonItem> totalCosts, int num = 1, bool equip = true, OnNetMsgCallback cb = null)
	{
		CSComposeRune cSComposeRune = ProtoFactory.Get<CSComposeRune>();
		cSComposeRune.itemId = (uint)runeID;
		cSComposeRune.num = (uint)num;
		cSComposeRune.equip = equip;
		foreach (CommonItem totalCost in totalCosts)
		{
			cSComposeRune.costItems.Add(new TypeItem
			{
				itemId = totalCost.itemId,
				itemNum = totalCost.itemNum,
				itemType = totalCost.itemType
			});
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoComposeRune, cSComposeRune, (int errorCode, object response) =>
		{
			if (errorCode != 0)
			{
				MJLog.LogError("合成星赐失败:{0}", runeID);
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_bag_useSuccess"));
			}
			cb?.Invoke(errorCode, response);
		});
	}

	public void RequestComposeRuneByGift(int runeID, List<RewardData> totalCosts, int num, bool equip = true, OnNetMsgCallback cb = null)
	{
		CSComposeRune cSComposeRune = ProtoFactory.Get<CSComposeRune>();
		cSComposeRune.itemId = (uint)runeID;
		cSComposeRune.num = (uint)num;
		cSComposeRune.equip = equip;
		cSComposeRune.oneKey = true;
		cSComposeRune.useGiftItem = true;
		foreach (RewardData totalCost in totalCosts)
		{
			cSComposeRune.costItems.Add(new TypeItem
			{
				itemId = (uint)totalCost.itemId,
				itemNum = (uint)totalCost.itemNum,
				itemType = (uint)totalCost.itemType
			});
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoComposeRune, cSComposeRune, (int errorCode, object response) =>
		{
			if (errorCode != 0)
			{
				MJLog.LogError("合成星赐失败:{0}", runeID);
			}
			cb?.Invoke(errorCode, response);
		});
	}
}
