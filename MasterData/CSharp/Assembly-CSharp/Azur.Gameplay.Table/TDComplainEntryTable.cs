using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDComplainEntryTable : TDBaseTable<TDComplainEntryTable, TDComplainEntry, int>
{
	protected override string tableName => "complain_entry";

	protected override string fingerprint => "3899424abe382613fd29b3d7cd070bb3";

	protected override TDComplainEntry OnGenData(TDComplainEntry data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "entryName", 1 },
			{ "entryType", 2 }
		};
	}
}
