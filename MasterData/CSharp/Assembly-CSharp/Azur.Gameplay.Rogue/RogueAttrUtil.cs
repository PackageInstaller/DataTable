using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Rogue;

public static class RogueAttrUtil
{
	public static List<RogueItemBattleAttribute> GetRogueItemAttr(List<int> dragonLst, Dictionary<int, int> dragonLevel, List<int> carpIdLst)
	{
		List<RogueItemBattleAttribute> list = new List<RogueItemBattleAttribute>();
		List<RogueItemBattleAttribute> rogueDragonLstAttr = GetRogueDragonLstAttr(dragonLst, dragonLevel);
		List<RogueItemBattleAttribute> rogueCarpLstAttr = GetRogueCarpLstAttr(carpIdLst);
		foreach (RogueItemBattleAttribute item in rogueDragonLstAttr)
		{
			if (item != null)
			{
				list.Add(item);
			}
		}
		foreach (RogueItemBattleAttribute item2 in rogueCarpLstAttr)
		{
			if (item2 != null)
			{
				list.Add(item2);
			}
		}
		if (list.Count > 0)
		{
			list = RogueMergeBattleAttr(list);
		}
		return list;
	}

	public static List<RogueItemBattleAttribute> GetRogueDragonExclusiveAttr(int dragonId, int level, List<int> carpIdLst)
	{
		RogueItemBattleAttribute rogueDragonAttr = GetRogueDragonAttr(dragonId, level);
		List<RogueItemBattleAttribute> list = GetRogueCarpLstAttr(carpIdLst);
		if (rogueDragonAttr != null)
		{
			list.Add(rogueDragonAttr);
		}
		if (list.Count > 0)
		{
			list = RogueMergeBattleAttr(list);
		}
		return list;
	}

	public static List<RogueItemBattleAttribute> GetRogueDragonLstAttr(List<int> dragonLst, Dictionary<int, int> dragonLevel)
	{
		List<RogueItemBattleAttribute> list = new List<RogueItemBattleAttribute>();
		if (dragonLst != null)
		{
			foreach (int item in dragonLst)
			{
				if (dragonLevel.TryGetValue(item, out var value))
				{
					RogueItemBattleAttribute rogueDragonAttr = GetRogueDragonAttr(item, value);
					if (rogueDragonAttr != null)
					{
						list.Add(rogueDragonAttr);
					}
				}
			}
		}
		if (list.Count > 0)
		{
			list = RogueMergeBattleAttr(list);
		}
		return list;
	}

	public static List<RogueItemBattleAttribute> GetRogueCarpLstAttr(List<int> carpIdLst)
	{
		List<RogueItemBattleAttribute> list = new List<RogueItemBattleAttribute>();
		if (carpIdLst != null)
		{
			foreach (int item in carpIdLst)
			{
				RogueItemBattleAttribute rogueCarpAttr = GetRogueCarpAttr(item);
				if (rogueCarpAttr != null)
				{
					list.Add(rogueCarpAttr);
				}
			}
		}
		if (list.Count > 0)
		{
			list = RogueMergeBattleAttr(list);
		}
		return list;
	}

	public static RogueItemBattleAttribute GetRogueDragonAttr(int dragonId, int level)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(dragonId);
		if (data == null || level > data.maxLevel || data.battleInfoId.Count <= 0)
		{
			return null;
		}
		RogueItemBattleAttribute rogueItemBattleAttribute = new RogueItemBattleAttribute();
		rogueItemBattleAttribute.Id = data.battleInfoId.get_Item(0);
		rogueItemBattleAttribute.Value = data.battleInfoValue.get_Item(level);
		TDBattleInfo data2 = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(rogueItemBattleAttribute.Id);
		if (data2 != null)
		{
			rogueItemBattleAttribute.order = rogueItemBattleAttribute.Value + ((data2.sort == 0) ? 99 : data2.sort) * 100000000;
			rogueItemBattleAttribute.isRatio = data2.isRatio;
		}
		return rogueItemBattleAttribute;
	}

	public static RogueItemBattleAttribute GetRogueCarpAttr(int carpId)
	{
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(carpId);
		if (data == null || data.battleInfoId.Count <= 0)
		{
			return null;
		}
		RogueItemBattleAttribute rogueItemBattleAttribute = new RogueItemBattleAttribute();
		rogueItemBattleAttribute.Id = data.battleInfoId.get_Item(0);
		rogueItemBattleAttribute.Value = data.battleInfoValue.get_Item(0);
		TDBattleInfo data2 = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(rogueItemBattleAttribute.Id);
		if (data2 != null)
		{
			rogueItemBattleAttribute.order = rogueItemBattleAttribute.Value + ((data2.sort == 0) ? 99 : data2.sort) * 100000000;
			rogueItemBattleAttribute.isRatio = data2.isRatio;
		}
		return rogueItemBattleAttribute;
	}

	public static List<RogueItemBattleAttribute> RogueMergeBattleAttr(List<RogueItemBattleAttribute> battleAttr)
	{
		List<RogueItemBattleAttribute> list = new List<RogueItemBattleAttribute>();
		foreach (RogueItemBattleAttribute battleAttribute in battleAttr)
		{
			RogueItemBattleAttribute rogueItemBattleAttribute = list.Find((RogueItemBattleAttribute _) => _.Id == battleAttribute.Id);
			if (rogueItemBattleAttribute == null)
			{
				list.Add(battleAttribute);
			}
			else if (battleAttribute.Value != 0)
			{
				rogueItemBattleAttribute.Value += battleAttribute.Value;
				rogueItemBattleAttribute.order += battleAttribute.Value;
			}
		}
		return list;
	}
}
