using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonWorldRepairTable : TDBaseTable<TDCommonWorldRepairTable, TDCommonWorldRepair, int>
{
	protected override string tableName => "common_world_repair";

	protected override string fingerprint => "3b16ba390da4d5c0948d270ab1dcd98e";

	protected override void ClearExtend()
	{
	}

	protected override TDCommonWorldRepair OnGenData(TDCommonWorldRepair data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "reward", 1 },
			{ "cityId", 2 },
			{ "worldmapId", 3 },
			{ "cost", 4 }
		};
	}
}
