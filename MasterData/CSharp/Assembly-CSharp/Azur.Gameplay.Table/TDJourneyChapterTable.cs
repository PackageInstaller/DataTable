using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJourneyChapterTable : TDBaseTable<TDJourneyChapterTable, TDJourneyChapter, int>
{
	protected override string tableName => "journey_chapter";

	protected override string fingerprint => "3227ec0974685f992b2efb25997d4a67";

	protected override TDJourneyChapter OnGenData(TDJourneyChapter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "chapterTitleId", 0 },
			{ "name", 1 },
			{ "sort", 2 }
		};
	}
}
