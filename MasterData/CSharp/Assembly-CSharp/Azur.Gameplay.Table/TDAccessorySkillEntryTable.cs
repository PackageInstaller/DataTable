using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySkillEntryTable : TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>
{
	protected override string tableName => "accessory_skillEntry";

	protected override string fingerprint => "6a7f8623c884f697ffe10bc6d76ac000";

	public static List<TDAccessorySkillEntry> GetTplsByAccessoryIdAndStar(int accessoryId, int star)
	{
		Dictionary<int, TDAccessorySkillEntry> dictionary = new Dictionary<int, TDAccessorySkillEntry>();
		Dictionary<int, TDAccessorySkillEntry> dictionary2 = new Dictionary<int, TDAccessorySkillEntry>();
		foreach (KeyValuePair<int, TDAccessorySkillEntry> item in TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance())
		{
			TDAccessorySkillEntry value = item.Value;
			if (value.groupId != accessoryId)
			{
				continue;
			}
			int subAttrId = value.subAttrId;
			if (value.star == star)
			{
				dictionary.set_Item(subAttrId, value);
			}
			else if (!dictionary.ContainsKey(subAttrId))
			{
				if (!dictionary2.TryGetValue(subAttrId, out var value2))
				{
					dictionary2.set_Item(subAttrId, value);
				}
				else if (ShouldReplace(value2, value, star))
				{
					dictionary2.set_Item(subAttrId, value);
				}
			}
		}
		HashSet<int> hashSet = new HashSet<int>(dictionary.Keys);
		foreach (int key in dictionary2.Keys)
		{
			hashSet.Add(key);
		}
		List<TDAccessorySkillEntry> list = new List<TDAccessorySkillEntry>(hashSet.Count);
		foreach (int item2 in hashSet)
		{
			TDAccessorySkillEntry value4;
			if (dictionary.TryGetValue(item2, out var value3))
			{
				list.Add(value3);
			}
			else if (dictionary2.TryGetValue(item2, out value4))
			{
				list.Add(value4);
			}
		}
		return list;
	}

	private static bool ShouldReplace(TDAccessorySkillEntry existing, TDAccessorySkillEntry tpl, int star)
	{
		bool flag = existing.star < star;
		bool flag2 = tpl.star < star;
		if (flag & flag2)
		{
			return tpl.star > existing.star;
		}
		if (!flag && !flag2)
		{
			return tpl.star < existing.star;
		}
		return flag2;
	}

	public static int GetFirstUnlockLevel(int groupId, int subAttrId)
	{
		int result = 0;
		foreach (KeyValuePair<int, TDAccessorySkillEntry> item in TDBaseTable<TDAccessorySkillEntryTable, TDAccessorySkillEntry, int>.GetInstance())
		{
			TDAccessorySkillEntry value = item.Value;
			if (value.groupId == groupId && value.subAttrId == subAttrId)
			{
				result = value.star;
				break;
			}
		}
		return result;
	}

	protected override TDAccessorySkillEntry OnGenData(TDAccessorySkillEntry data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "subAttrId", 2 },
			{ "star", 3 },
			{ "skillId", 4 },
			{ "skillLv", 5 }
		};
	}
}
