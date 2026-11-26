using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDWorldMonsterAiMapTable : TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>
{
	public Dictionary<int, Dictionary<VString, int>> m_AIMapIdToNameDict = new Dictionary<int, Dictionary<VString, int>>();

	protected override string tableName => "world_monster_ai_map";

	protected override string fingerprint => "64c97c75ffa6c699ee2b2f720e97c6ef";

	protected override void ClearExtend()
	{
		m_AIMapIdToNameDict.Clear();
	}

	protected override void CompleteRowAdd(TDWorldMonsterAiMap tdData)
	{
		int unitId = tdData.unitId;
		VString stateEnumVStr = tdData.stateEnumVStr;
		int behavTreeId = tdData.behavTreeId;
		_ = tdData.id;
		if (!m_AIMapIdToNameDict.TryGetValue(unitId, out var value))
		{
			value = new Dictionary<VString, int>();
			m_AIMapIdToNameDict.Add(unitId, value);
		}
		value.TryAdd(stateEnumVStr, behavTreeId);
	}

	public static int GetBehaviorTreeId(int unitId, string stateEnum)
	{
		TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().m_AIMapIdToNameDict.TryGetValue(unitId, out var value) && value.TryGetValue(stateEnum.ToVString(), out var value2))
		{
			return value2;
		}
		if (TDBaseTable<TDWorldMonsterAiMapTable, TDWorldMonsterAiMap, int>.GetInstance().m_AIMapIdToNameDict.TryGetValue(0, out var value3) && value3.TryGetValue(stateEnum.ToVString(), out var value4))
		{
			return value4;
		}
		return 0;
	}

	protected override TDWorldMonsterAiMap OnGenData(TDWorldMonsterAiMap data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "unitId", 1 },
			{ "stateEnum", 2 },
			{ "behavTreeId", 3 }
		};
	}
}
