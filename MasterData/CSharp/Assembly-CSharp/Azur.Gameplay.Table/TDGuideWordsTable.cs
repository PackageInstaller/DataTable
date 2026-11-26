using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuideWordsTable : TDBaseTable<TDGuideWordsTable, TDGuideWords, int>
{
	protected override string tableName => "guide_words";

	protected override string fingerprint => "62092b0e4c92ebb4e9bf270f85246238";

	protected override TDGuideWords OnGenData(TDGuideWords data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "title", 1 },
			{ "talkIcon", 2 },
			{ "words", 3 },
			{ "mWords", 4 },
			{ "cWords", 5 }
		};
	}
}
