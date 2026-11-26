using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDWorldMonsterActionMapTable : TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>
{
	public Dictionary<int, Dictionary<VString, WorldMonsterActionMapRowData>> m_ActionMapIdToNameDict;

	protected override string tableName => "world_monster_action_map";

	protected override string fingerprint => "67b9d84f9566ed3d88d62ebda140a12b";

	protected override void ClearExtend()
	{
		m_ActionMapIdToNameDict?.Clear();
		m_ActionMapIdToNameDict = null;
	}

	private void InitActionMapIdToNameDict()
	{
		TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().EnsureDataParsed();
		if (m_ActionMapIdToNameDict != null)
		{
			return;
		}
		m_ActionMapIdToNameDict = new Dictionary<int, Dictionary<VString, WorldMonsterActionMapRowData>>();
		foreach (KeyValuePair<int, TDWorldMonsterActionMap> item in TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance())
		{
			TDWorldMonsterActionMap value = item.Value;
			int unitId = value.unitId;
			VString stateEnumVStr = value.stateEnumVStr;
			int worldActId = value.worldActId;
			bool openRootMotion = value.openRootMotion == 1;
			_ = value.id;
			if (!m_ActionMapIdToNameDict.TryGetValue(unitId, out var value2))
			{
				value2 = new Dictionary<VString, WorldMonsterActionMapRowData>();
				m_ActionMapIdToNameDict.Add(unitId, value2);
			}
			value2.TryAdd(stateEnumVStr, new WorldMonsterActionMapRowData
			{
				ActId = worldActId,
				OpenRootMotion = openRootMotion
			});
		}
	}

	public static int GetActionActId(int unitId, string stateEnum)
	{
		if (!TryGetActionActId(unitId, stateEnum, out var actId))
		{
			return 0;
		}
		return actId;
	}

	public static bool TryGetActionActId(int unitId, string stateEnum, out int actId)
	{
		actId = 0;
		TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().InitActionMapIdToNameDict();
		if (string.IsNullOrEmpty(stateEnum))
		{
			return false;
		}
		if (!TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().m_ActionMapIdToNameDict.TryGetValue(unitId, out var value))
		{
			return false;
		}
		if (!value.TryGetValue(stateEnum.ToVString(), out var value2))
		{
			return false;
		}
		actId = value2.ActId;
		return true;
	}

	public static bool GetActionOpenRootMotion(int unitId, string stateEnum)
	{
		TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().InitActionMapIdToNameDict();
		if (string.IsNullOrEmpty(stateEnum))
		{
			return false;
		}
		if (!TDBaseTable<TDWorldMonsterActionMapTable, TDWorldMonsterActionMap, int>.GetInstance().m_ActionMapIdToNameDict.TryGetValue(unitId, out var value))
		{
			return false;
		}
		return value.GetValueOrDefault(stateEnum.ToVString()).OpenRootMotion;
	}

	protected override TDWorldMonsterActionMap OnGenData(TDWorldMonsterActionMap data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "unitId", 1 },
			{ "stateEnum", 2 },
			{ "worldActId", 3 },
			{ "openRootMotion", 4 }
		};
	}
}
