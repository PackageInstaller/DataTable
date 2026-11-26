using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExploreMapGroupTable : TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>
{
	private readonly Dictionary<int, List<TDExploreMapGroup>> m_groupsByMapId = new Dictionary<int, List<TDExploreMapGroup>>();

	protected override string tableName => "explore_map_group";

	protected override string fingerprint => "cd67102521144d310b897a7ebf613cb5";

	protected override void ClearExtend()
	{
		m_groupsByMapId.Clear();
	}

	protected override void CompleteRowAdd(TDExploreMapGroup tdData)
	{
		if (!m_groupsByMapId.TryGetValue(tdData.mapId, out var value))
		{
			value = new List<TDExploreMapGroup>();
			m_groupsByMapId.Add(tdData.mapId, value);
		}
		if (!value.Contains(tdData))
		{
			value.Add(tdData);
		}
	}

	public static List<TDExploreMapGroup> GetGroupsByMapId(int mapId)
	{
		TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDExploreMapGroupTable, TDExploreMapGroup, int>.GetInstance().m_groupsByMapId.TryGetValue(mapId, out var value))
		{
			return new List<TDExploreMapGroup>();
		}
		return value;
	}

	public static TDExploreMapGroup GetFirstGroupByMapId(int mapId)
	{
		List<TDExploreMapGroup> groupsByMapId = GetGroupsByMapId(mapId);
		if (groupsByMapId.Count <= 0)
		{
			return default;
		}
		return groupsByMapId.get_Item(0);
	}

	public static HashSet<int> GetGroupIdsByMapId(int mapId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (TDExploreMapGroup item in GetGroupsByMapId(mapId))
		{
			hashSet.Add(item.id);
		}
		return hashSet;
	}

	protected override TDExploreMapGroup OnGenData(TDExploreMapGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "exploreGroupName", 1 },
			{ "mapId", 2 },
			{ "reward", 3 },
			{ "levelMax", 4 },
			{ "prefabSetting", 5 },
			{ "panelDesc", 6 },
			{ "scanDesc", 7 },
			{ "prefabSettingLocation", 8 }
		};
	}
}
