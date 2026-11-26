using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStoryTable : TDBaseTable<TDStoryTable, TDStory, int>
{
	protected override string tableName => "story";

	protected override string fingerprint => "3a6485f4320904901ca3c4d5797d4ae1";

	protected override void ClearExtend()
	{
	}

	protected override TDStory OnGenData(TDStory data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "storyName", 1 },
			{ "storyType", 2 },
			{ "isSkip", 3 },
			{ "isSpeed", 4 },
			{ "synopsis", 5 },
			{ "coverdTime", 6 },
			{ "inBlack", 7 },
			{ "endCover", 8 },
			{ "outBlack", 9 },
			{ "unlockTime", 10 },
			{ "isAuto", 11 },
			{ "hideNPC", 12 },
			{ "shouNPC", 13 },
			{ "isRepeat", 14 },
			{ "hideStoryUI", 15 },
			{ "hideHud", 16 },
			{ "prepareType", 17 },
			{ "mapId", 18 },
			{ "isViewLog", 19 }
		};
	}
}
