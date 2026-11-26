using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyGuidesCategoryTable : TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>
{
	protected override string tableName => "journey_guides_category";

	protected override string fingerprint => "d162d5fb00f3d4c6adb72ea631d3f8ed";

	protected override TDJourneyGuidesCategory OnGenData(TDJourneyGuidesCategory data, int rowOffset)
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
			{ "condition", 2 },
			{ "icon", 3 },
			{ "order", 4 }
		};
	}
}
