using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryInterimTable : TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>
{
	protected override string tableName => "accessory_interim";

	protected override string fingerprint => "43c4bdda6de7a635eb5e60b1295fd5b0";

	protected override TDAccessoryInterim OnGenData(TDAccessoryInterim data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "accessoryid", 1 },
			{ "level", 2 },
			{ "mainAttr", 3 },
			{ "accessorysub", 4 }
		};
	}
}
