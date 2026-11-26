using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonExclusiveItemTable : TDBaseTable<TDCommonExclusiveItemTable, TDCommonExclusiveItem, int>
{
	protected override string tableName => "common_exclusive_item";

	protected override string fingerprint => "317a1f42cbd19b5bda18ca2a012f6747";

	protected override TDCommonExclusiveItem OnGenData(TDCommonExclusiveItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "itemId", 2 },
			{ "groupid", 3 },
			{ "priority", 4 }
		};
	}
}
