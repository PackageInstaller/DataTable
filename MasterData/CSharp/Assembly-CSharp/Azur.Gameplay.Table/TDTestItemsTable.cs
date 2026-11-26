using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTestItemsTable : TDBaseTable<TDTestItemsTable, TDTestItems, int>
{
	protected override string tableName => "test_items";

	protected override string fingerprint => "14939787f32f79e87a353a9c61629540";

	protected override TDTestItems OnGenData(TDTestItems data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "testItems", 1 }
		};
	}
}
