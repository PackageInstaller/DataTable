using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeLaborCapacityTable : TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>
{
	protected override string tableName => "home_labor_capacity";

	protected override string fingerprint => "4f013e6ef6778ea31b31ae7e4b56887d";

	protected override void ClearExtend()
	{
	}

	protected override TDHomeLaborCapacity OnGenData(TDHomeLaborCapacity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "laborCapacityId", 0 },
			{ "laborCapacityName", 1 },
			{ "laborType", 2 },
			{ "subBehaviourTree", 3 },
			{ "icon", 4 },
			{ "backgroundIcon", 5 },
			{ "bevTree", 6 },
			{ "satietyScore", 7 }
		};
	}
}
