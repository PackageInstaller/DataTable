using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSystemFilterTable : TDBaseTable<TDSystemFilterTable, TDSystemFilter, int>
{
	protected override string tableName => "system_filter";

	protected override string fingerprint => "e534097fdbb1cf49482c3ec6b0784db9";

	protected override void ClearExtend()
	{
	}

	protected override TDSystemFilter OnGenData(TDSystemFilter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "filterComponents", 1 },
			{ "filterConfig", 2 },
			{ "sortComponents", 3 },
			{ "isReverseOpen", 4 },
			{ "sortType", 5 },
			{ "sortPicks", 6 },
			{ "sortPicksLimit", 7 },
			{ "solidSortKey", 8 },
			{ "subSortKey", 9 },
			{ "groupName", 10 }
		};
	}
}
