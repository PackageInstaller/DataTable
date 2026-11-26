using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFoodTypeTable : TDBaseTable<TDFoodTypeTable, TDFoodType, int>
{
	protected override string tableName => "food_type";

	protected override string fingerprint => "38c3b1859c7b636b144a5afe359d7367";

	protected override TDFoodType OnGenData(TDFoodType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "typeName", 1 },
			{ "typeIcon", 2 },
			{ "titleIcon", 3 },
			{ "buttonIcon", 4 }
		};
	}
}
