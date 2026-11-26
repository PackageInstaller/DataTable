using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySmeltTable : TDBaseTable<TDAccessorySmeltTable, TDAccessorySmelt, int>
{
	protected override string tableName => "accessory_smelt";

	protected override string fingerprint => "36702d50150f04e258044bdd769ff2ae";

	protected override TDAccessorySmelt OnGenData(TDAccessorySmelt data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "decompose_upperlimit_1", 0 },
			{ "decompose_upperlimit_2", 1 },
			{ "decompose_item_1", 2 },
			{ "decompose_item_2", 3 },
			{ "decompose_building_group", 4 }
		};
	}
}
