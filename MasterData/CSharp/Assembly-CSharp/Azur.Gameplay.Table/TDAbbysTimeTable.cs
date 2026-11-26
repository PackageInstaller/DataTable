using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAbbysTimeTable : TDBaseTable<TDAbbysTimeTable, TDAbbysTime, int>
{
	protected override string tableName => "abbys_time";

	protected override string fingerprint => "b8d0082ac88136c64a1bc4336adf1707";

	protected override TDAbbysTime OnGenData(TDAbbysTime data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "startTime", 1 },
			{ "endTime", 2 },
			{ "level", 3 },
			{ "reward", 4 },
			{ "buff", 5 }
		};
	}
}
