using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldVirtualStateSyncTable : TDBaseTable<TDWorldVirtualStateSyncTable, TDWorldVirtualStateSync, int>
{
	protected override string tableName => "world_virtual_state_sync";

	protected override string fingerprint => "70bf8a9402817111778818c418b497ba";

	protected override TDWorldVirtualStateSync OnGenData(TDWorldVirtualStateSync data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "scene_id", 1 },
			{ "and_condition", 2 },
			{ "or_condition", 3 },
			{ "result", 4 }
		};
	}
}
