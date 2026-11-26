using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingProductionTable : TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>
{
	protected override string tableName => "home_building_production";

	protected override string fingerprint => "0834a0b3d4fa874e3dcfea0cd5603a31";

	protected override TDHomeBuildingProduction OnGenData(TDHomeBuildingProduction data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "groupId", 2 },
			{ "tab", 3 },
			{ "productionQueueNum", 4 },
			{ "petSize", 5 },
			{ "petHomeAttribute", 6 },
			{ "laborType", 7 },
			{ "productListype", 8 },
			{ "reduceSatietyScoreBefore", 9 }
		};
	}
}
