using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWordsNarrationTable : TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>
{
	protected override string tableName => "words_narration";

	protected override string fingerprint => "6fba3c952806c21dc73f5fc9c8bb3d9c";

	protected override TDWordsNarration OnGenData(TDWordsNarration data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "content", 2 },
			{ "duration", 3 },
			{ "fadeInTime", 4 },
			{ "fadeOutTime", 5 },
			{ "writerInterval", 6 },
			{ "canSkip", 7 },
			{ "canClick", 8 },
			{ "disableInteract", 9 }
		};
	}
}
