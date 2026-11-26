using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMultiteamhubPageTable : TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>
{
	protected override string tableName => "multiteamhub_page";

	protected override string fingerprint => "1a996d48a0630f301da6cecaeb99e16e";

	protected override TDMultiteamhubPage OnGenData(TDMultiteamhubPage data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "open", 2 },
			{ "systemUnlockID", 3 },
			{ "resourceBar", 4 }
		};
	}
}
