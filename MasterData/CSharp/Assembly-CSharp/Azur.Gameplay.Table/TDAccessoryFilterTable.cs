using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryFilterTable : TDBaseTable<TDAccessoryFilterTable, TDAccessoryFilter, int>
{
	protected override string tableName => "accessory_filter";

	protected override string fingerprint => "e1e2961e8466d28de8014dc49114bea0";

	protected override TDAccessoryFilter OnGenData(TDAccessoryFilter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "battleinfoID", 3 }
		};
	}
}
