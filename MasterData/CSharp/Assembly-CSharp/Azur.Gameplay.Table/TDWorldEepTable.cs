using System.Collections.Generic;
using Azur.Gameplay.Filter;
using Azur.Gameplay.Range;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDWorldEepTable : TDBaseTable<TDWorldEepTable, TDWorldEep, int>
{
	private Dictionary<int, List<int>> m_IdsToCityDict = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, RangeData> m_OverrideTriggerDataCache = new Dictionary<int, RangeData>();

	private readonly Dictionary<int, FilterRulesData<FilterInstanceData>> m_OverrideFilterRulesDataCache = new Dictionary<int, FilterRulesData<FilterInstanceData>>();

	private readonly Dictionary<int, List<Vector3>> m_OverridePositionListCache = new Dictionary<int, List<Vector3>>();

	internal Dictionary<int, RangeData> OverrideTriggerDataCache => m_OverrideTriggerDataCache;

	internal Dictionary<int, FilterRulesData<FilterInstanceData>> OverrideFilterRulesDataCache => m_OverrideFilterRulesDataCache;

	internal Dictionary<int, List<Vector3>> OverridePositionListCache => m_OverridePositionListCache;

	protected override string tableName => "world_eep";

	protected override string fingerprint => "d983d21542e0841c4cba442e1d9ed406";

	public static IReadOnlyList<int> GetIdListByCityId(int cityId)
	{
		TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldEepTable, TDWorldEep, int>.GetInstance().m_IdsToCityDict.TryGetValue(cityId, out var value))
		{
			return null;
		}
		return value;
	}

	protected override void ClearExtend()
	{
		m_IdsToCityDict.Clear();
		m_OverrideTriggerDataCache.Clear();
		m_OverrideFilterRulesDataCache.Clear();
		m_OverridePositionListCache.Clear();
	}

	protected override void CompleteRowAdd(TDWorldEep tdData)
	{
		int id = tdData.id;
		int worldMapID = tdData.worldMapID;
		if (!m_IdsToCityDict.TryGetValue(worldMapID, out var value))
		{
			value = new List<int>();
			m_IdsToCityDict.Add(worldMapID, value);
		}
		value.Add(id);
	}

	protected override TDWorldEep OnGenData(TDWorldEep data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "worldMapID", 2 },
			{ "position", 3 },
			{ "rotation", 4 },
			{ "cd", 5 },
			{ "repeatLimit", 6 },
			{ "templateList", 7 },
			{ "overridePosition", 8 },
			{ "overrideTriggerParam", 9 },
			{ "overrideFilterRules", 10 },
			{ "targetGroupId", 11 }
		};
	}
}
