using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryCustomedTable : TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>
{
	protected override string tableName => "accessory_customed";

	protected override string fingerprint => "17202f087b9f7d8f9a84143c4ff4f3f4";

	protected override TDAccessoryCustomed OnGenData(TDAccessoryCustomed data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "accessoryId", 1 },
			{ "extra", 2 },
			{ "kiboScore", 3 },
			{ "score", 4 },
			{ "scoreLimit", 5 },
			{ "grade", 6 },
			{ "quality", 7 }
		};
	}
}
