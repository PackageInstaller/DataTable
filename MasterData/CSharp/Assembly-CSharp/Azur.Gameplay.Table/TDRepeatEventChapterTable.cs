using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRepeatEventChapterTable : TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>
{
	protected override string tableName => "repeat_event_chapter";

	protected override string fingerprint => "da52b448c8ca953019c2169bb27f4dc7";

	protected override TDRepeatEventChapter OnGenData(TDRepeatEventChapter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "sort", 2 },
			{ "name", 3 },
			{ "levelGroup", 4 },
			{ "preLevel", 5 },
			{ "preLevelDiff", 6 }
		};
	}
}
