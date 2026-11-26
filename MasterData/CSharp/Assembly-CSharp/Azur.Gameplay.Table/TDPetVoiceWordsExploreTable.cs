using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetVoiceWordsExploreTable : TDBaseTable<TDPetVoiceWordsExploreTable, TDPetVoiceWordsExplore, int>
{
	protected override string tableName => "pet_voice_words_explore";

	protected override string fingerprint => "adfdf6d44cb69528c3a9a065d2866a7e";

	protected override void ClearExtend()
	{
	}

	protected override TDPetVoiceWordsExplore OnGenData(TDPetVoiceWordsExplore data, int rowOffset)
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
			{ "PuzzleTalk", 2 },
			{ "PuzzleElement", 3 },
			{ "ActionFail", 4 }
		};
	}
}
