using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSystemFiltertypeTable : TDBaseTable<TDSystemFiltertypeTable, TDSystemFiltertype, int>
{
	protected override string tableName => "system_filtertype";

	protected override string fingerprint => "d026eaaca24aae637dc7f864182786ae";

	protected override TDSystemFiltertype OnGenData(TDSystemFiltertype data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "filterTypeName", 1 },
			{ "filterTable", 2 },
			{ "filterKey", 3 },
			{ "filterName", 4 },
			{ "filterContent", 5 },
			{ "iconDisplay", 6 },
			{ "maskType", 7 }
		};
	}
}
