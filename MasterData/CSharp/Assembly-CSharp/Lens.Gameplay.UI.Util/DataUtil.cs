using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using BestHTTP.Extensions;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using ProtoBuf;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI.Util;

public static class DataUtil
{
	private static List<int> itemTypeOrder = new List<int>();

	private static List<List<string>> itemSmallTypeOrder = new List<List<string>>();

	public static int GetUuid2FightObjType(ulong uuid)
	{
		return (int)EntityManager.GetFightObjType(uuid);
	}

	public static int GetUuid2ConfigId(ulong uuid)
	{
		return (int)((uuid >> 32) & 0xFFFFFF);
	}

	public static void PopulateStoreDataList<T, T2>(List<T2> storeDataList, List<T> protoList) where T : IExtensible where T2 : IStoreData<T>, new()
	{
		for (int i = 0; i <= protoList.Count - 1; i++)
		{
			if (storeDataList.Count <= i)
			{
				storeDataList.Add(new T2());
			}
			storeDataList.get_Item(i).Populate(protoList.get_Item(i));
		}
		for (int num = storeDataList.Count - 1; num >= protoList.Count; num--)
		{
			storeDataList.RemoveAt(num);
		}
	}

	public static void OnHandleShowReward(int errCode, object o)
	{
		if (errCode == 0)
		{
			if (!(o is Rewards rewards))
			{
				MJLog.LogError("获取奖励数据失败", ELogModule.Home);
				return;
			}
			ParseRewardConfig(rewards.rewards, needSort: true);
			WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
			WorldAdapter.ShowCommonRewards(DataConst.tempDropRewardList, (int)rewards.src);
		}
	}

	public static void OnHandleShowRewardWithShowType(int errCode, object o, int showType, string title = null, bool needCombine = false)
	{
		if (errCode == 0)
		{
			if (!(o is Rewards rewards))
			{
				MJLog.LogError("[{0}] 获取奖励数据失败！预期的类型：{1}；得到：{2}", ELogModule.Home, "Rewards", o.GetType());
				return;
			}
			ParseRewardConfig(rewards.rewards, needSort: true);
			WorldHelper.GetRewardData(rewards, DataConst.tempDropRewardList);
			WorldAdapter.ShowCommonRewardsWithShowType(DataConst.tempDropRewardList, showType, title, needCombine);
		}
	}

	public static long GetUuid2PlayerId(ulong uuid)
	{
		return (long)(uuid & 0xFFFFFFFFu);
	}

	private static void InitRwdOrderConfig()
	{
		if (itemTypeOrder != null && itemTypeOrder.Count != 0)
		{
			return;
		}
		string text = TDGameTable.QueryString(ConstType.COMMON_REWARD_ORDER);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(",");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split("#");
				int item = int.Parse(array2[0]);
				itemTypeOrder.Add(item);
				if (array2.Length > 1)
				{
					List<string> list = new List<string>();
					itemSmallTypeOrder.Add(list);
					string[] array3 = array2[1].Split("|");
					for (int j = 0; j < array3.Length; j++)
					{
						int num = int.Parse(array3[j]);
						string item2 = item + "_" + num;
						list.Add(item2);
					}
				}
			}
		}
		else
		{
			MJLog.LogError("game表中未找到COMMON_REWARD_ORDER配置");
		}
	}

	public static List<CommonItem> ParseLuaServerRewardConfig(LuaTable rewards, bool needSort = false, LuaTable orders = null)
	{
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		InitRwdOrderConfig();
		for (int i = 1; i <= rewards.Length; i++)
		{
			Protocal.Cs.CommonItem commonItem = rewards.Get<Protocal.Cs.CommonItem>(i);
			Protocal.Cs.CommonItem commonItem2 = new Protocal.Cs.CommonItem
			{
				itemid = commonItem.itemid,
				itemtype = commonItem.itemtype,
				itemnum = commonItem.itemnum,
				sortArg1 = commonItem.sortArg1,
				sortArg2 = commonItem.sortArg2,
				exts = commonItem.exts,
				guid = commonItem.guid
			};
			if (commonItem.varitems != null)
			{
				commonItem2.varitems.AddRange(commonItem.varitems);
			}
			if (commonItem.displayItems != null)
			{
				commonItem2.displayItems.AddRange(commonItem.displayItems);
			}
			list.Add(commonItem2);
		}
		List<RewardData> list2 = new List<RewardData>();
		if (orders != null && orders.Length > 0)
		{
			RewardData item = default;
			for (int j = 1; j <= orders.Length; j++)
			{
				CommonItem commonItem3 = orders.Get<CommonItem>(j);
				item.itemId = (int)commonItem3.itemId;
				item.itemNum = (int)commonItem3.itemNum;
				item.itemType = (int)commonItem3.itemType;
				list2.Add(item);
			}
		}
		return ParseRewardConfig(list, needSort, list2);
	}

	public static List<CommonItem> ParseLuaRewardConfig(LuaTable rewards, bool needSort = false, LuaTable orders = null, bool needCombine = false)
	{
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		InitRwdOrderConfig();
		for (int i = 1; i <= rewards.Length; i++)
		{
			CommonItem commonItem = rewards.Get<CommonItem>(i);
			Protocal.Cs.CommonItem commonItem2 = new Protocal.Cs.CommonItem
			{
				itemid = commonItem.itemId,
				itemtype = commonItem.itemType,
				itemnum = commonItem.itemNum,
				sortArg1 = commonItem.sortArg1,
				sortArg2 = commonItem.sortArg2,
				exts = commonItem.exts,
				guid = commonItem.guid
			};
			if (commonItem.varitems != null)
			{
				commonItem2.varitems.AddRange(commonItem.varitems);
			}
			if (commonItem.displayItems != null)
			{
				commonItem2.displayItems.AddRange(commonItem.displayItems);
			}
			list.Add(commonItem2);
		}
		List<RewardData> list2 = new List<RewardData>();
		if (orders != null && orders.Length > 0)
		{
			RewardData item = default;
			for (int j = 1; j <= orders.Length; j++)
			{
				CommonItem commonItem3 = orders.Get<CommonItem>(j);
				item.itemId = (int)commonItem3.itemId;
				item.itemNum = (int)commonItem3.itemNum;
				item.itemType = (int)commonItem3.itemType;
				list2.Add(item);
			}
		}
		return ParseRewardConfig(list, needSort, list2, needCombine);
	}

	public static List<CommonItem> ParseAndSortClientRewardConfig(List<RewardData> listRewards, bool needCombine = false)
	{
		if (listRewards == null)
		{
			return new List<CommonItem>();
		}
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>(listRewards.Count);
		for (int i = 0; i < listRewards.Count; i++)
		{
			RewardData rewardData = listRewards.get_Item(i);
			Protocal.Cs.CommonItem commonItem = new Protocal.Cs.CommonItem
			{
				itemtype = (uint)rewardData.itemType,
				itemid = (uint)rewardData.itemId,
				itemnum = (uint)rewardData.itemNum
			};
			PopulateClientRewardSortArgs(commonItem);
			list.Add(commonItem);
		}
		return ParseRewardConfig(list, needSort: true, null, needCombine);
	}

	private static void PopulateClientRewardSortArgs(Protocal.Cs.CommonItem reward)
	{
		if (reward != null && reward.itemtype == 3)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)reward.itemid);
			if (!(data == null))
			{
				reward.sortArg1 = (uint)data.rarity;
				reward.sortArg2 = (uint)data.type;
			}
		}
	}

	public static List<CommonItem> ParseRewardConfig(List<Protocal.Cs.CommonItem> listRewards, bool needSort = false, List<RewardData> listOrder = null, bool needCombine = false)
	{
		int maxOrder = 9999999;
		List<CommonItem> list = new List<CommonItem>();
		InitRwdOrderConfig();
		if (listRewards != null)
		{
			if (needSort)
			{
				if (listOrder == null || listOrder.Count == 0)
				{
					listRewards.Sort((Protocal.Cs.CommonItem a, Protocal.Cs.CommonItem b) =>
					{
						int num = maxOrder;
						int num2 = maxOrder;
						int num3 = maxOrder;
						int num4 = maxOrder;
						for (int j = 0; j < itemSmallTypeOrder.Count; j++)
						{
							if (itemSmallTypeOrder.get_Item(j).IndexOf(a.itemtype + "_" + a.sortArg2) != -1)
							{
								num = j;
							}
							if (itemSmallTypeOrder.get_Item(j).IndexOf(a.itemtype + "_0") != -1)
							{
								num3 = j;
							}
							if (itemSmallTypeOrder.get_Item(j).IndexOf(b.itemtype + "_" + b.sortArg2) != -1)
							{
								num2 = j;
							}
							if (itemSmallTypeOrder.get_Item(j).IndexOf(b.itemtype + "_0") != -1)
							{
								num4 = j;
							}
						}
						if (num == maxOrder)
						{
							num = num3;
						}
						if (num2 == maxOrder)
						{
							num2 = num4;
						}
						if (num != num2)
						{
							return num.CompareTo(num2);
						}
						if (a.sortArg1 != b.sortArg1)
						{
							return b.sortArg1.CompareTo(a.sortArg1);
						}
						if (num != maxOrder && a.sortArg2 != b.sortArg2)
						{
							int num5 = itemSmallTypeOrder.get_Item(num).IndexOf(a.itemtype + "_" + a.sortArg2);
							int num6 = itemSmallTypeOrder.get_Item(num2).IndexOf(b.itemtype + "_" + b.sortArg2);
							if (num5 == -1)
							{
								num5 = maxOrder;
							}
							if (num6 == -1)
							{
								num6 = maxOrder;
							}
							return num5.CompareTo(num6);
						}
						return a.itemid.CompareTo(b.itemid);
					});
				}
				else
				{
					listRewards.Sort((Protocal.Cs.CommonItem a, Protocal.Cs.CommonItem b) =>
					{
						int num = listOrder.FindIndex((RewardData order) => order.itemId == a.itemid);
						int num2 = listOrder.FindIndex((RewardData order) => order.itemId == b.itemid);
						if (num == -1)
						{
							num = 9999999;
						}
						if (num2 == -1)
						{
							num2 = 9999999;
						}
						return (num != num2) ? num.CompareTo(num2) : a.itemid.CompareTo(b.itemid);
					});
				}
			}
			int i;
			for (i = 0; i < listRewards.Count; i++)
			{
				bool flag = false;
				if (needCombine)
				{
					CommonItem commonItem = list.Find((CommonItem x) => x.itemId == listRewards.get_Item(i).itemid);
					if (commonItem != null)
					{
						commonItem.itemNum += listRewards.get_Item(i).itemnum;
					}
					else
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					CommonItem commonItem2 = new CommonItem();
					commonItem2.Populate(listRewards.get_Item(i));
					list.Add(commonItem2);
				}
			}
		}
		else
		{
			MJLog.LogError("listRewards为空！");
		}
		return list;
	}

	public static List<int> SplitItemNumByStack(int itemId, int itemType, int itemNum)
	{
		List<int> list = new List<int>();
		if (itemType == 3)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
			if (data != null && data.stackNum > 0)
			{
				int stackNum = data.stackNum;
				int num = itemNum;
				while (num > 0)
				{
					int num2 = ((num >= stackNum) ? stackNum : num);
					list.Add(num2);
					num -= num2;
				}
				return list;
			}
		}
		list.Add(itemNum);
		return list;
	}

	public static bool TryParseRewardGroup(object protocal, out List<CommonItem> basicGroup, out List<CommonItem> extraGroup, bool needSort = false, List<RewardData> listOrder = null)
	{
		basicGroup = null;
		extraGroup = null;
		List<Protocal.Cs.CommonItem> list = null;
		if (protocal is Rewards rewards)
		{
			list = rewards.rewards;
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}
		List<Protocal.Cs.CommonItem> list2 = new List<Protocal.Cs.CommonItem>(list.Count);
		List<Protocal.Cs.CommonItem> list3 = new List<Protocal.Cs.CommonItem>();
		for (int i = 0; i < list.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem = list.get_Item(i);
			if (commonItem.src == 0)
			{
				AddRewardToGroup(list2, commonItem);
			}
			else
			{
				AddRewardToGroup(list3, commonItem);
			}
		}
		basicGroup = ParseRewardConfig(list2, needSort, listOrder);
		extraGroup = ParseRewardConfig(list3, needSort, listOrder);
		return true;
	}

	private static bool CanCombineReward(uint itemType)
	{
		if (itemType != 15 && itemType != 33 && itemType != 9)
		{
			return itemType != 14;
		}
		return false;
	}

	private static void AddRewardToGroup(List<Protocal.Cs.CommonItem> group, Protocal.Cs.CommonItem reward)
	{
		if (CanCombineReward(reward.itemtype))
		{
			for (int i = 0; i < group.Count; i++)
			{
				if (group.get_Item(i).itemid == reward.itemid)
				{
					group.get_Item(i).itemnum += reward.itemnum;
					return;
				}
			}
		}
		group.Add(reward);
	}

	public static List<RewardData> ParseRewardConfig(List<List<int>> rewardConfList)
	{
		if (rewardConfList == null || rewardConfList.Count <= 0)
		{
			return null;
		}
		List<RewardData> list = new List<RewardData>();
		foreach (List<int> rewardConf in rewardConfList)
		{
			if (rewardConf.Count >= 3)
			{
				list.Add(new RewardData
				{
					itemType = rewardConf.get_Item(0),
					itemId = rewardConf.get_Item(1),
					itemNum = rewardConf.get_Item(2)
				});
			}
		}
		return list;
	}

	public static List<RewardData> ParseRewardConfig(string rewardstr, bool needSort = false, string orderRwdStr = "")
	{
		if (string.IsNullOrEmpty(rewardstr))
		{
			return null;
		}
		List<RewardData> list2;
		if (!needSort || string.IsNullOrEmpty(orderRwdStr))
		{
			List<RewardData> list = new List<RewardData>();
			string[] array = rewardstr.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('#');
				int itemType = array2[0].ToInt32();
				int itemId = array2[1].ToInt32();
				RewardData item = new RewardData
				{
					itemType = itemType,
					itemId = itemId
				};
				if (array2.Length > 2)
				{
					int itemNum = array2[2].ToInt32();
					item.itemNum = itemNum;
				}
				list.Add(item);
			}
			list2 = list;
		}
		else
		{
			List<Protocal.Cs.CommonItem> list3 = new List<Protocal.Cs.CommonItem>();
			string[] array3 = rewardstr.Split('|');
			for (int j = 0; j < array3.Length; j++)
			{
				string[] array4 = array3[j].Split('#');
				uint itemtype = array4[0].ToUInt();
				uint itemid = array4[1].ToUInt();
				uint itemnum = array4[2].ToUInt();
				Protocal.Cs.CommonItem commonItem = new Protocal.Cs.CommonItem();
				commonItem.itemtype = itemtype;
				commonItem.itemid = itemid;
				commonItem.itemnum = itemnum;
				list3.Add(commonItem);
			}
			List<RewardData> list4 = new List<RewardData>();
			string[] array5 = orderRwdStr.Split('|');
			for (int k = 0; k < array5.Length; k++)
			{
				string[] array6 = array5[k].Split('#');
				int itemType2 = array6[0].ToInt32();
				int itemId2 = array6[1].ToInt32();
				int itemNum2 = array6[2].ToInt32();
				list4.Add(new RewardData
				{
					itemType = itemType2,
					itemId = itemId2,
					itemNum = itemNum2
				});
			}
			List<CommonItem> list5 = ParseRewardConfig(list3, needSort: true, list4);
			list2 = new List<RewardData>();
			for (int l = 0; l < list5.Count; l++)
			{
				CommonItem commonItem2 = list5.get_Item(l);
				list2.Add(new RewardData
				{
					itemType = (int)commonItem2.itemType,
					itemId = (int)commonItem2.itemId,
					itemNum = (int)commonItem2.itemNum
				});
			}
		}
		return list2;
	}

	public static List<RangeRewardData> ParseRangeRewardConfig(string rewardstr)
	{
		List<RangeRewardData> list = new List<RangeRewardData>();
		string[] array = rewardstr.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			int itemType = array2[0].ToInt32();
			int itemId = array2[1].ToInt32();
			int num = array2[2].ToInt32();
			int num2 = num;
			if (array2.Length > 3)
			{
				num2 = array2[3].ToInt32();
			}
			RangeRewardData item = new RangeRewardData
			{
				itemType = itemType,
				itemId = itemId,
				itemNum1 = num,
				itemNum2 = num2
			};
			if (num == -1)
			{
				TDDungeonEntrustRewardchance data = TDBaseTable<TDDungeonEntrustRewardchanceTable, TDDungeonEntrustRewardchance, int>.GetData(num2);
				if (data != null)
				{
					item.itemNumTxt = data.name.value;
				}
				else
				{
					item.itemNumTxt = "ErrConfig";
				}
			}
			else if (num == num2)
			{
				item.itemNumTxt = $"{num}";
			}
			else
			{
				item.itemNumTxt = $"{num}~{num2}";
			}
			list.Add(item);
		}
		return list;
	}

	public static List<RangeRewardData> ParseRangeRewardConfig(List<List<int>> rewardList)
	{
		List<RangeRewardData> list = new List<RangeRewardData>();
		for (int i = 0; i < rewardList.Count; i++)
		{
			List<int> list2 = rewardList.get_Item(i);
			int itemType = list2.get_Item(0);
			int itemId = list2.get_Item(1);
			int num = list2.get_Item(2);
			int num2 = num;
			if (list2.Count > 3)
			{
				num2 = list2.get_Item(3);
			}
			RangeRewardData item = new RangeRewardData
			{
				itemType = itemType,
				itemId = itemId,
				itemNum1 = num,
				itemNum2 = num2
			};
			if (num == -1)
			{
				TDDungeonEntrustRewardchance data = TDBaseTable<TDDungeonEntrustRewardchanceTable, TDDungeonEntrustRewardchance, int>.GetData(num2);
				if (data != null)
				{
					item.itemNumTxt = data.name.value;
				}
				else
				{
					item.itemNumTxt = "ErrConfig";
				}
			}
			else if (num == num2)
			{
				item.itemNumTxt = $"{num}";
			}
			else
			{
				item.itemNumTxt = $"{num}~{num2}";
			}
			list.Add(item);
		}
		return list;
	}

	public static List<RewardData> ParseSimpleRewardConfig(string rewardstr)
	{
		List<RewardData> list = new List<RewardData>();
		string[] array = rewardstr.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('#');
			int itemType = array2[0].ToInt32();
			int itemId = array2[1].ToInt32();
			list.Add(new RewardData
			{
				itemType = itemType,
				itemId = itemId
			});
		}
		return list;
	}

	public static List<RewardData> ParseDropRewardConfig(int dropId, bool applyMaxItemNum = false)
	{
		List<RewardData> list = new List<RewardData>();
		Dictionary<int, HashSet<int>> containDic = new Dictionary<int, HashSet<int>>();
		ParseDropRewardConfig(dropId, list, containDic, applyMaxItemNum);
		return list;
	}

	public static bool IsItemsEnough(List<RewardData> itemList, bool showTip = false)
	{
		if (itemList == null || itemList.Count <= 0)
		{
			return true;
		}
		for (int i = 0; i < itemList.Count; i++)
		{
			if (AzurWorld.BagMgr.getItemNumByItemId(itemList.get_Item(i).itemId) < itemList.get_Item(i).itemNum)
			{
				if (showTip)
				{
					AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_common_lackItem"));
				}
				return false;
			}
		}
		return true;
	}

	public static bool IsItemsEnoughByList(List<List<int>> itemList, bool showTip = false)
	{
		if (itemList == null || itemList.Count <= 0)
		{
			return true;
		}
		for (int i = 0; i < itemList.Count; i++)
		{
			if (itemList.get_Item(i).Count >= 3 && AzurWorld.BagMgr.getItemNumByItemId(itemList.get_Item(i).get_Item(1)) < itemList.get_Item(i).get_Item(2))
			{
				if (showTip)
				{
					AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_common_lackItem"));
				}
				return false;
			}
		}
		return true;
	}

	private static void ParseDropRewardConfig(int dropId, List<RewardData> rewards, Dictionary<int, HashSet<int>> containDic, bool applyMaxItemNum = false)
	{
		List<int> list = new List<int>();
		TDDropTable.TryGetDropList(dropId, list);
		for (int i = 0; i < list.Count; i++)
		{
			TDDrop data = TDBaseTable<TDDropTable, TDDrop, int>.GetData(list.get_Item(i));
			if (data.type == 27)
			{
				ParseDropRewardConfig(data.itemId, rewards, containDic, applyMaxItemNum);
			}
			else if (CheckContainDicNewAdd(data, containDic))
			{
				RewardData item = new RewardData
				{
					itemId = data.itemId,
					itemType = data.type
				};
				if (applyMaxItemNum)
				{
					item.itemNum = data.maxValue;
				}
				rewards.Add(item);
			}
		}
	}

	private static bool CheckContainDicNewAdd(TDDrop dropData, Dictionary<int, HashSet<int>> containDic)
	{
		if (!containDic.TryGetValue(dropData.type, out var value))
		{
			value = new HashSet<int>();
			containDic.Add(dropData.type, value);
		}
		return value.Add(dropData.itemId);
	}

	public static List<RewardData> MergeRewardData(List<RewardData> L1, List<RewardData> L2)
	{
		Dictionary<(int, int), RewardData> dictionary = new Dictionary<(int, int), RewardData>();
		foreach (RewardData item in L1)
		{
			(int, int) key = (item.itemType, item.itemId);
			if (dictionary.TryGetValue(key, out var value))
			{
				value.itemNum += item.itemNum;
				dictionary.set_Item(key, value);
				continue;
			}
			dictionary.set_Item(key, new RewardData
			{
				itemType = item.itemType,
				itemId = item.itemId,
				itemNum = item.itemNum
			});
		}
		foreach (RewardData item2 in L2)
		{
			(int, int) key2 = (item2.itemType, item2.itemId);
			if (dictionary.TryGetValue(key2, out var value2))
			{
				value2.itemNum += item2.itemNum;
				dictionary.set_Item(key2, value2);
				continue;
			}
			dictionary.set_Item(key2, new RewardData
			{
				itemType = item2.itemType,
				itemId = item2.itemId,
				itemNum = item2.itemNum
			});
		}
		List<RewardData> list = new List<RewardData>(dictionary.Count);
		foreach (KeyValuePair<(int, int), RewardData> item3 in dictionary)
		{
			list.Add(item3.Value);
		}
		return list;
	}

	public static List<CommonItem> OnParseToCommonItemList(List<List<int>> itemList)
	{
		if (itemList == null)
		{
			return new List<CommonItem>(1);
		}
		List<CommonItem> list = new List<CommonItem>(itemList.Count);
		foreach (List<int> item2 in itemList)
		{
			CommonItem item = new CommonItem
			{
				itemType = (uint)item2.get_Item(0),
				itemId = (uint)item2.get_Item(1),
				itemNum = (uint)item2.get_Item(2)
			};
			list.Add(item);
		}
		return list;
	}

	public static int GetBuildingCount(EHomeBuildGroupType groupType)
	{
		return HomeUtil.GetBuildingCount((int)groupType);
	}

	public static int GetBuildingCount(int groupId)
	{
		return HomeUtil.GetBuildingCount(groupId);
	}

	public static int GetBasicCountByHomeLevel(EHomeLevelPropertyType type)
	{
		return HomeUtil.GetBasicCountByHomeLevel(type);
	}

	public static int GetHomeCollectionWorkingLimit()
	{
		return HomeUtil.GetHomeCollectionWorkingLimit();
	}

	public static int GetPetStationedWorkingLimit()
	{
		return HomeUtil.GetPetStationedWorkingLimit();
	}
}
