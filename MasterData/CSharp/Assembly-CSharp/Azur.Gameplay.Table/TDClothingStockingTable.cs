using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDClothingStockingTable : TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>
{
	protected override string tableName => "clothing_stocking";

	protected override string fingerprint => "f8e48fd2084027f6912c26052d20bb9b";

	protected override TDClothingStocking OnGenData(TDClothingStocking data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "icon", 1 },
			{ "color", 2 },
			{ "baseMapCfg", 3 },
			{ "denierCfg", 4 },
			{ "range", 5 },
			{ "initialValue", 6 },
			{ "mainColor", 7 },
			{ "fresnelMax", 8 },
			{ "fresnelMin", 9 },
			{ "matParam", 10 }
		};
	}
}
