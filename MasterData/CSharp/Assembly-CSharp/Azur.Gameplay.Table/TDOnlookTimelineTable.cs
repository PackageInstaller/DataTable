using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDOnlookTimelineTable : TDBaseTable<TDOnlookTimelineTable, TDOnlookTimeline, long>
{
	protected override string tableName => "onlook_timeline";

	protected override string fingerprint => "25e48494958e943f136c4540c3d57801";

	protected override TDOnlookTimeline OnGenData(TDOnlookTimeline data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "autoDestroy", 1 },
			{ "trackMap", 2 },
			{ "dynamicBindings", 3 }
		};
	}
}
