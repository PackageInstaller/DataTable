using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonTimelimitTable : TDBaseTable<TDCommonTimelimitTable, TDCommonTimelimit, int>
{
	protected override string tableName => "common_timelimit";

	protected override string fingerprint => "312ad1deb12e780641d50dfbd1df3437";

	protected override TDCommonTimelimit OnGenData(TDCommonTimelimit data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "startTime", 1 },
			{ "endTime", 2 }
		};
	}
}
