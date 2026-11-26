using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyGuidesSubCategoryTable : TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>
{
	protected override string tableName => "journey_guides_subCategory";

	protected override string fingerprint => "a8d4c80d29321cdb3be5b2730ea5e3c9";

	protected override TDJourneyGuidesSubCategory OnGenData(TDJourneyGuidesSubCategory data, int rowOffset)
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
			{ "condition", 2 },
			{ "desc", 3 },
			{ "groupId", 4 },
			{ "jumpid", 5 },
			{ "tutorialid", 6 },
			{ "order", 7 },
			{ "image", 8 }
		};
	}
}
