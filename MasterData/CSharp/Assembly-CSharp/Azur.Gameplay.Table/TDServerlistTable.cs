using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDServerlistTable : TDBaseTable<TDServerlistTable, TDServerlist, int>
{
	protected override string tableName => "serverlist";

	protected override string fingerprint => "eb7031da7c035791b0c9b196974f28ea";

	protected override TDServerlist OnGenData(TDServerlist data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "IP", 1 },
			{ "Port", 2 },
			{ "Desc", 3 }
		};
	}
}
