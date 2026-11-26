using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Azur.Gameplay.Modules;

public static class ItemHelper
{
	private static HashSet<int> m_ItemIdsCache = new HashSet<int>();

	private static int m_ItemSmallTypeCache;

	private static List<Lens.Gameplay.UI.TaskItem> m_TaskItemsCache = new List<Lens.Gameplay.UI.TaskItem>();

	public static EItemType ToEItemType(this EItemBigType itemBigType)
	{
		return (EItemType)itemBigType;
	}

	public static void GetItemsByType(List<GenericItemInfo> resultList, EItemType itemType, int itemSmallType)
	{
		m_ItemSmallTypeCache = itemSmallType;
		GetItemsByLuaFilter(resultList, itemType, CheckItemSmallType);
	}

	public static void GetItemsByItemIds(List<GenericItemInfo> resultList, EItemType itemType, List<int> itemIds)
	{
		m_ItemIdsCache.Clear();
		foreach (int itemId in itemIds)
		{
			if (!m_ItemIdsCache.Contains(itemId))
			{
				m_ItemIdsCache.Add(itemId);
			}
		}
		if (itemType == EItemType.TaskItem)
		{
			GetTaskItemsByFilter(resultList, CheckTaskItemId);
		}
		else
		{
			GetItemsByLuaFilter(resultList, itemType, CheckItemId);
		}
		m_ItemIdsCache.Clear();
	}

	public static void GetTaskItemsByFilter(List<GenericItemInfo> resultList, Func<Lens.Gameplay.UI.TaskItem, bool> filter)
	{
		m_TaskItemsCache.Clear();
		m_TaskItemsCache.AddRange(AzurWorld.TaskMgr.GetTaskItems());
		foreach (Lens.Gameplay.UI.TaskItem item in m_TaskItemsCache)
		{
			if (filter(item))
			{
				GenericItemInfo itemConfig = GetItemConfig(EItemType.TaskItem, item.itemId);
				resultList.Add(new GenericItemInfo
				{
					itemBigType = EItemType.TaskItem,
					itemId = item.itemId,
					itemNum = item.itemNum,
					quality = itemConfig.quality
				});
			}
		}
	}

	public static void GetItemsByLuaFilter(List<GenericItemInfo> resultList, EItemType itemType, Func<LuaTable, bool> filter)
	{
		resultList.Clear();
		LuaTable allItems = GetAllItems(itemType);
		LuaFunction toInfoFunc = GetToInfoFunction(itemType);
		if (toInfoFunc == null)
		{
			MJLog.LogError("No ToInfoFunction {0}", itemType);
		}
		bool ignoreHide = itemType == EItemType.Pet;
		allItems.ForEach((long key, LuaTable item) =>
		{
			if (item != null)
			{
				LuaTable luaTable = toInfoFunc.Func<LuaTable, LuaTable>(item);
				if (luaTable != null)
				{
					bool flag = luaTable.TryGet<bool>("hide");
					int num = luaTable.TryGet<int>("itemNum");
					int itemId = luaTable.TryGet<int>("itemId");
					if ((ignoreHide || !flag) && num > 0 && filter(luaTable))
					{
						LuaTable itemConfigLua = GetItemConfigLua(itemType, itemId);
						GenericItemInfo item2 = new GenericItemInfo
						{
							hide = flag,
							itemBigType = itemType,
							itemSmallType = luaTable.TryGet<int>("itemType"),
							itemId = itemId,
							itemNum = num,
							quality = itemConfigLua.TryGet<int>("quality"),
							guid = luaTable.TryGet<ulong>("guid")
						};
						resultList.Add(item2);
					}
				}
			}
		});
	}

	private static bool CheckTaskItemId(Lens.Gameplay.UI.TaskItem itemInfo)
	{
		return m_ItemIdsCache.Contains(itemInfo.itemId);
	}

	private static bool CheckItemId(LuaTable itemInfo)
	{
		int item = itemInfo.TryGet<int>("itemId");
		return m_ItemIdsCache.Contains(item);
	}

	private static bool CheckItemSmallType(LuaTable itemInfo)
	{
		return itemInfo.TryGet<int>("itemType") == m_ItemSmallTypeCache;
	}

	private static TValue TryGet<TValue>(this LuaTable table, string key)
	{
		return table.TryGet<string, TValue>(key);
	}

	private static TValue TryGet<TKey, TValue>(this LuaTable table, TKey key)
	{
		if (table.ContainsKey(key))
		{
			return table.Get<TValue>(key);
		}
		return default;
	}

	private static LuaTable GetAllItems(EItemType itemType)
	{
		return LuaShitManager.L_ItemTplManager.DoFunc<int, LuaTable>("getAllItemsOfBigType", (int)itemType);
	}

	private static LuaFunction GetToInfoFunction(EItemType itemType)
	{
		return LuaShitManager.L_ItemTplManager.DoFunc<int, LuaFunction>("getToInfoFunction", (int)itemType);
	}

	public static LuaTable GetItemConfigLua(EItemType itemType, int itemId)
	{
		return LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", (int)itemType, itemId);
	}

	public static GenericItemInfo GetItemConfig(EItemType itemType, int itemId)
	{
		LuaTable itemConfigLua = GetItemConfigLua(itemType, itemId);
		return new GenericItemInfo
		{
			itemBigType = itemType,
			itemId = itemId,
			itemNum = itemConfigLua.TryGet<int>("num"),
			quality = itemConfigLua.TryGet<int>("quality")
		};
	}

	public static void ReqSubmitItem(ESubmitPageShowType subType, int taskId, int nodeId, int index, List<GenericItemInfo> items, Action callback)
	{
		CSTaskSubmitItem cSTaskSubmitItem = ProtoFactory.Get<CSTaskSubmitItem>();
		cSTaskSubmitItem.taskId = (uint)taskId;
		cSTaskSubmitItem.nodeId = (uint)nodeId;
		cSTaskSubmitItem.nodeIndex = (uint)index;
		foreach (GenericItemInfo item in items)
		{
			TaskSubmitItem taskSubmitItem = ProtoFactory.Get<TaskSubmitItem>();
			taskSubmitItem.itemId = (uint)item.itemId;
			taskSubmitItem.itemCount = (uint)item.itemNum;
			taskSubmitItem.itemType = (uint)item.itemBigType;
			taskSubmitItem.itemGuid = item.guid;
			cSTaskSubmitItem.items.Add(taskSubmitItem);
		}
		NetManager.SendMessage(GetProtoIdType(subType), cSTaskSubmitItem, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
			else
			{
				WorldAdapter.ShowFlyMsg("notice_takeAction", isWordsKey: true);
			}
		});
	}

	public static CSProtoIDType GetProtoIdType(ESubmitPageShowType subType)
	{
		return subType switch
		{
			ESubmitPageShowType.TargetItem => CSProtoIDType.CSProtoTaskSubmitItem, 
			ESubmitPageShowType.TypeItem => CSProtoIDType.CSProtoTaskSubmitItemType, 
			ESubmitPageShowType.ChooseItem => CSProtoIDType.CSProtoTaskSubmitItemChoose, 
			_ => throw new ArgumentException("showType"), 
		};
	}

	public static void Test()
	{
	}
}
