using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryMainTable : TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>
{
	private static Dictionary<int, int> m_groupBattleInfoCache;

	private static Dictionary<int, List<TDAccessoryMain>> m_groupLevelCache;

	protected override string tableName => "accessory_main";

	protected override string fingerprint => "9aeef0934c6733ef35aeab930a90f2a4";

	private static void EnsureBattleInfoTypeCache()
	{
		if (m_groupBattleInfoCache != null)
		{
			return;
		}
		m_groupBattleInfoCache = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDAccessoryMain> item in TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance())
		{
			TDAccessoryMain value = item.Value;
			if (!m_groupBattleInfoCache.ContainsKey(value.groupId))
			{
				m_groupBattleInfoCache.set_Item(value.groupId, (value.battleInfo.Count > 0) ? value.battleInfo.get_Item(0) : 0);
			}
		}
	}

	public static List<TDAccessoryMain> GetTplsByGroupIdAndLevel(int groupId, int level)
	{
		int key = groupId * 100 + level;
		if (m_groupLevelCache != null && m_groupLevelCache.TryGetValue(key, out var value))
		{
			return value;
		}
		value = new List<TDAccessoryMain>();
		foreach (KeyValuePair<int, TDAccessoryMain> item in TDBaseTable<TDAccessoryMainTable, TDAccessoryMain, int>.GetInstance())
		{
			TDAccessoryMain value2 = item.Value;
			if (value2.groupId == groupId && value2.level == level)
			{
				value.Add(value2);
			}
		}
		if (m_groupLevelCache == null)
		{
			m_groupLevelCache = new Dictionary<int, List<TDAccessoryMain>>();
		}
		m_groupLevelCache.set_Item(key, value);
		return value;
	}

	public static int GetBattleInfoByGroupId(int groupId)
	{
		EnsureBattleInfoTypeCache();
		if (!m_groupBattleInfoCache.TryGetValue(groupId, out var value))
		{
			return 0;
		}
		return value;
	}

	protected override TDAccessoryMain OnGenData(TDAccessoryMain data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "mainAttrId", 2 },
			{ "AttrType", 3 },
			{ "level", 4 },
			{ "battleInfo", 5 },
			{ "battleInfoName", 6 },
			{ "value", 7 },
			{ "patternId", 8 }
		};
	}
}
