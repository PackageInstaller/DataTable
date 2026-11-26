using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelChapterTable : TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>
{
	protected override string tableName => "kibo_duel_chapter";

	protected override string fingerprint => "0147772c92e2ba91b8c4e06283fd764e";

	protected override TDKiboDuelChapter OnGenData(TDKiboDuelChapter data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "mode", 2 },
			{ "index", 3 },
			{ "condition", 4 },
			{ "kiboDuelGroupId", 5 }
		};
	}
}
