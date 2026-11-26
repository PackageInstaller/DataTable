using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonItemTypeIconTable : TDBaseTable<TDCommonItemTypeIconTable, TDCommonItemTypeIcon, int>
{
	protected override string tableName => "common_item_type_icon";

	protected override string fingerprint => "7585fe026b4ad9ed76c8dddaaec39ca4";

	protected override TDCommonItemTypeIcon OnGenData(TDCommonItemTypeIcon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "tabId", 0 },
			{ "name", 1 },
			{ "icon", 2 }
		};
	}
}
