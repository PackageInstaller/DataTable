using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDProductsCollectionTable : TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>
{
	protected override string tableName => "products_collection";

	protected override string fingerprint => "23031ba01de8cf86735ed285f1acd094";

	protected override TDProductsCollection OnGenData(TDProductsCollection data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "dropShow", 1 },
			{ "dropUnlockLevelShow", 2 },
			{ "homeDropId", 3 },
			{ "dropType", 4 },
			{ "rareDropTime", 5 },
			{ "satietyScore", 6 },
			{ "technologyExp", 7 }
		};
	}
}
