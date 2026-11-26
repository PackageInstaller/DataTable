using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishEventTable : TDBaseTable<TDFishEventTable, TDFishEvent, int>
{
	protected override string tableName => "fish_event";

	protected override string fingerprint => "4f0fbb2068b9a7c3a5e4aa0123134ad7";

	protected override TDFishEvent OnGenData(TDFishEvent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "limit", 2 },
			{ "type", 3 },
			{ "perId", 4 },
			{ "reward", 5 },
			{ "icon", 6 },
			{ "desc", 7 },
			{ "param", 8 }
		};
	}
}
