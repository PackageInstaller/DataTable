using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeLaborEfficiencyTable : TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>
{
	protected override string tableName => "home_labor_efficiency";

	protected override string fingerprint => "0d0c433c7cc6b3f14c9625138da113fc";

	protected override TDHomeLaborEfficiency OnGenData(TDHomeLaborEfficiency data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "TimeReduct", 1 },
			{ "SeedRecycle", 2 },
			{ "SeedHarvest", 3 },
			{ "WaterTimeReduct", 4 },
			{ "AccessoryTimeReduct", 5 },
			{ "GatherTimeReduct", 6 },
			{ "EggTimeReduct", 7 },
			{ "PastureTimeReduct", 8 }
		};
	}
}
