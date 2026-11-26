using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeResourceTable : TDBaseTable<TDHomeResourceTable, TDHomeResource, int>
{
	protected override string tableName => "home_resource";

	protected override string fingerprint => "a5fb08a9123a577345f29063e8cb1bfe";

	protected override TDHomeResource OnGenData(TDHomeResource data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "icon", 1 },
			{ "output", 2 },
			{ "drop", 3 }
		};
	}
}
