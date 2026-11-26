using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPreloadStateCustomTable : TDBaseTable<TDPreloadStateCustomTable, TDPreloadStateCustom, int>
{
	protected override string tableName => "preload_state_custom";

	protected override string fingerprint => "c0e377242ea8edc8339989b4e387c730";

	protected override TDPreloadStateCustom OnGenData(TDPreloadStateCustom data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "animStates", 1 }
		};
	}
}
