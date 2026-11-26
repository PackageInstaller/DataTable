using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldAreaTriggerTable : TDBaseTable<TDWorldAreaTriggerTable, TDWorldAreaTrigger, int>
{
	protected override string tableName => "world_area_trigger";

	protected override string fingerprint => "3a5c95b486a3699a3c85f3fcf6b80b09";

	protected override TDWorldAreaTrigger OnGenData(TDWorldAreaTrigger data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "assetPath", 1 }
		};
	}
}
