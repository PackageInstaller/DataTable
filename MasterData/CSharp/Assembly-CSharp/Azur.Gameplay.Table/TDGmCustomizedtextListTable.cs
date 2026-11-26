using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGmCustomizedtextListTable : TDBaseTable<TDGmCustomizedtextListTable, TDGmCustomizedtextList, int>
{
	protected override string tableName => "gm_customizedtext_list";

	protected override string fingerprint => "2e95f16d216bbb705ca4d721f81d3172";

	protected override TDGmCustomizedtextList OnGenData(TDGmCustomizedtextList data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "functionName", 1 }
		};
	}
}
