using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFoodGroupTable : TDBaseTable<TDFoodGroupTable, TDFoodGroup, int>
{
	protected override string tableName => "food_group";

	protected override string fingerprint => "1dc170d0d3c7745d3c37ebe59ad19e57";

	protected override TDFoodGroup OnGenData(TDFoodGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "foodType", 2 },
			{ "icon", 3 },
			{ "isNeedPet", 4 },
			{ "unlockLevel", 5 }
		};
	}
}
