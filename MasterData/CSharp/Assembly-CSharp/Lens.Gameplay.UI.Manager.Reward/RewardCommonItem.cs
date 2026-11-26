using System.Collections.Generic;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.UI.Manager.Reward;

public class RewardCommonItem
{
	public int itemtype;

	public int itemid;

	public int itemnum;

	public int more_itemnum;

	public ulong guid;

	public uint[] exts;

	public int sort_arg1;

	public int sort_arg2;

	public bool full_resonance;

	public List<RewardCommonItem> varitems;

	public List<RewardCommonItem> displayItems;

	public static RewardCommonItem FromCommonItem(Protocal.Cs.CommonItem item)
	{
		if (item == null)
		{
			return null;
		}
		return new RewardCommonItem
		{
			itemtype = (int)item.itemtype,
			itemid = (int)item.itemid,
			itemnum = (int)item.itemnum,
			more_itemnum = (int)item.moreItemnum,
			guid = item.guid,
			exts = item.exts,
			sort_arg1 = (int)item.sortArg1,
			sort_arg2 = (int)item.sortArg2,
			full_resonance = item.fullResonance,
			varitems = FromProtocalCommonItemList(item.varitems),
			displayItems = FromProtocalCommonItemList(item.displayItems)
		};
	}

	public static List<RewardCommonItem> FromProtocalCommonItemList(List<Protocal.Cs.CommonItem> table)
	{
		if (table == null)
		{
			return null;
		}
		List<RewardCommonItem> list = new List<RewardCommonItem>(table.Count);
		foreach (Protocal.Cs.CommonItem item in table)
		{
			list.Add(FromCommonItem(item));
		}
		return list;
	}

	public static RewardCommonItem FromCommonItem(CommonItem item)
	{
		if (item == null)
		{
			return null;
		}
		return new RewardCommonItem
		{
			itemtype = (int)item.itemType,
			itemid = (int)item.itemId,
			itemnum = (int)item.itemNum,
			guid = item.guid,
			exts = item.exts,
			sort_arg1 = (int)item.sortArg1,
			sort_arg2 = (int)item.sortArg2,
			full_resonance = item.fullResonance,
			varitems = FromProtocalCommonItemList(item.varitems),
			displayItems = FromProtocalCommonItemList(item.displayItems)
		};
	}

	public static List<RewardCommonItem> FromCommonItemList(List<CommonItem> table)
	{
		List<RewardCommonItem> list = new List<RewardCommonItem>(table.Count);
		foreach (CommonItem item in table)
		{
			list.Add(FromCommonItem(item));
		}
		return list;
	}

	public static RewardCommonItem FormCommonItem(Protocal.Cs.CommonItem item)
	{
		return new RewardCommonItem
		{
			itemtype = (int)item.itemtype,
			itemid = (int)item.itemid,
			itemnum = (int)item.itemnum,
			more_itemnum = (int)item.moreItemnum,
			guid = item.guid,
			exts = item.exts,
			sort_arg1 = (int)item.sortArg1,
			sort_arg2 = (int)item.sortArg2,
			full_resonance = item.fullResonance,
			varitems = FromProtocalCommonItemList(item.varitems),
			displayItems = FromProtocalCommonItemList(item.displayItems)
		};
	}

	public static List<RewardCommonItem> FromLuaTable(LuaTable table)
	{
		List<RewardCommonItem> list = new List<RewardCommonItem>();
		if (table == null)
		{
			return list;
		}
		if (table.ContainsKey("Count"))
		{
			int num = table.Get<int>("Count");
			for (int i = 0; i < num; i++)
			{
				list.Add(FromLuaRow(table.Get<object>(i)));
			}
			return list;
		}
		int length = table.Length;
		for (int j = 1; j <= length; j++)
		{
			if (table.ContainsKey(j))
			{
				list.Add(FromLuaRow(table.Get<object>(j)));
			}
		}
		return list;
	}

	public static RewardCommonItem FromLuaRow(object rowObj)
	{
		if (rowObj is RewardCommonItem result)
		{
			return result;
		}
		if (rowObj is Protocal.Cs.CommonItem item)
		{
			return FromCommonItem(item);
		}
		if (!(rowObj is LuaTable luaTable))
		{
			return null;
		}
		RewardCommonItem rewardCommonItem = new RewardCommonItem();
		if (luaTable.ContainsKey("itemtype"))
		{
			rewardCommonItem.itemtype = luaTable.Get<int>("itemtype");
		}
		else if (luaTable.ContainsKey("itemType"))
		{
			rewardCommonItem.itemtype = luaTable.Get<int>("itemType");
		}
		if (luaTable.ContainsKey("itemid"))
		{
			rewardCommonItem.itemid = luaTable.Get<int>("itemid");
		}
		else if (luaTable.ContainsKey("itemId"))
		{
			rewardCommonItem.itemid = luaTable.Get<int>("itemId");
		}
		if (luaTable.ContainsKey("itemnum"))
		{
			rewardCommonItem.itemnum = luaTable.Get<int>("itemnum");
		}
		else if (luaTable.ContainsKey("itemNum"))
		{
			rewardCommonItem.itemnum = luaTable.Get<int>("itemNum");
		}
		if (luaTable.ContainsKey("more_itemnum"))
		{
			rewardCommonItem.more_itemnum = luaTable.Get<int>("more_itemnum");
		}
		else if (luaTable.ContainsKey("moreItemnum"))
		{
			rewardCommonItem.more_itemnum = luaTable.Get<int>("moreItemnum");
		}
		if (luaTable.ContainsKey("guid"))
		{
			rewardCommonItem.guid = luaTable.Get<ulong>("guid");
		}
		if (luaTable.ContainsKey("sort_arg1"))
		{
			rewardCommonItem.sort_arg1 = luaTable.Get<int>("sort_arg1");
		}
		if (luaTable.ContainsKey("sort_arg2"))
		{
			rewardCommonItem.sort_arg2 = luaTable.Get<int>("sort_arg2");
		}
		if (luaTable.ContainsKey("full_resonance"))
		{
			rewardCommonItem.full_resonance = luaTable.Get<bool>("full_resonance");
		}
		else if (luaTable.ContainsKey("fullResonance"))
		{
			rewardCommonItem.full_resonance = luaTable.Get<bool>("fullResonance");
		}
		if (luaTable.ContainsKey("exts"))
		{
			rewardCommonItem.exts = luaTable.Get<uint[]>("exts");
		}
		if (luaTable.ContainsKey("varitems") || luaTable.ContainsKey("varItems"))
		{
			object obj = (luaTable.ContainsKey("varitems") ? luaTable.Get<object>("varitems") : luaTable.Get<object>("varItems"));
			if (obj is LuaTable table)
			{
				rewardCommonItem.varitems = FromLuaTable(table);
			}
			else if (obj is List<Protocal.Cs.CommonItem> table2)
			{
				rewardCommonItem.varitems = FromProtocalCommonItemList(table2);
			}
		}
		if (luaTable.ContainsKey("displayItems") || luaTable.ContainsKey("displayitems"))
		{
			object obj2 = (luaTable.ContainsKey("displayItems") ? luaTable.Get<object>("displayItems") : luaTable.Get<object>("displayitems"));
			if (obj2 is LuaTable table3)
			{
				rewardCommonItem.displayItems = FromLuaTable(table3);
			}
			else if (obj2 is List<Protocal.Cs.CommonItem> table4)
			{
				rewardCommonItem.displayItems = FromProtocalCommonItemList(table4);
			}
		}
		return rewardCommonItem;
	}
}
