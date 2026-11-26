using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAssetLoadPriorityTable : TDBaseTable<TDAssetLoadPriorityTable, TDAssetLoadPriority, int>
{
	protected override string tableName => "asset_load_priority";

	protected override string fingerprint => "161ba446c2a779e6e64109dec5442e8b";

	protected override TDAssetLoadPriority OnGenData(TDAssetLoadPriority data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "key", 1 },
			{ "priority", 2 }
		};
	}
}
