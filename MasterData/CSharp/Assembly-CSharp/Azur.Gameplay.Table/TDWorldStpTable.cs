using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldStpTable : TDBaseTable<TDWorldStpTable, TDWorldStp, int>
{
	private Dictionary<int, List<int>> m_worldMapToCityId = new Dictionary<int, List<int>>();

	private Dictionary<int, List<WorldMapSTPData>> m_worldMapAOIDict = new Dictionary<int, List<WorldMapSTPData>>();

	private Dictionary<int, Dictionary<int, List<int>>> m_tag2STPIdDict = new Dictionary<int, Dictionary<int, List<int>>>();

	protected override string tableName => "world_stp";

	protected override string fingerprint => "e9b99c4432c932ea164da89b0ac988fe";

	public static IReadOnlyList<WorldMapSTPData> GetMapAOI(int cityId)
	{
		TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().EnsureDataParsed();
		TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().m_worldMapAOIDict.TryGetValue(cityId, out var value);
		return value;
	}

	public static IReadOnlyList<int> GetMapSTP(int cityId)
	{
		TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().EnsureDataParsed();
		TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().m_worldMapToCityId.TryGetValue(cityId, out var value);
		return value;
	}

	public static IReadOnlyList<int> GetTagRelatedSTP(int mapId, int tag)
	{
		TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDWorldStpTable, TDWorldStp, int>.GetInstance().m_tag2STPIdDict.TryGetValue(mapId, out var value) && value.TryGetValue(tag, out var value2))
		{
			return value2;
		}
		return null;
	}

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDWorldStp tdData)
	{
		int sceneId = tdData.sceneId;
		int commonTag = tdData.commonTag;
		int id = tdData.id;
		if (!m_worldMapToCityId.TryGetValue(sceneId, out var value))
		{
			value = new List<int>();
			m_worldMapToCityId.Add(sceneId, value);
		}
		if (!value.Contains(id))
		{
			value.Add(id);
		}
		if (commonTag != 0)
		{
			if (!m_tag2STPIdDict.TryGetValue(sceneId, out var value2))
			{
				value2 = new Dictionary<int, List<int>>(100);
				m_tag2STPIdDict.set_Item(sceneId, value2);
			}
			if (!value2.TryGetValue(commonTag, out var value3))
			{
				value3 = new List<int>();
				value2.set_Item(commonTag, value3);
			}
			value3.Add(id);
		}
	}

	protected override TDWorldStp OnGenData(TDWorldStp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(21)
		{
			{ "id", 0 },
			{ "sceneId", 1 },
			{ "position", 2 },
			{ "rotation", 3 },
			{ "isBorn", 4 },
			{ "radius", 5 },
			{ "capacity", 6 },
			{ "coolTime", 7 },
			{ "commonTag", 8 },
			{ "stpTag", 9 },
			{ "needTag", 10 },
			{ "conditionList", 11 },
			{ "precisePosition", 12 },
			{ "aoiRange", 13 },
			{ "specialIdle", 14 },
			{ "minPlayTime", 15 },
			{ "isRandomAction", 16 },
			{ "stpActionList", 17 },
			{ "useSpecialPrecisePosition", 18 },
			{ "specialPrecisePosition", 19 },
			{ "specialPreciseTransitionTime", 20 }
		};
	}
}
