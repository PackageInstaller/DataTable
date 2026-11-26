using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessorySubdescTable : TDBaseTable<TDAccessorySubdescTable, TDAccessorySubdesc, int>
{
	protected override string tableName => "accessory_subdesc";

	protected override string fingerprint => "669e62500f3b2695c9d6d18c6f6dc526";

	protected override TDAccessorySubdesc OnGenData(TDAccessorySubdesc data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "Id", 0 },
			{ "battleInfo", 1 },
			{ "desc", 2 }
		};
	}
}
