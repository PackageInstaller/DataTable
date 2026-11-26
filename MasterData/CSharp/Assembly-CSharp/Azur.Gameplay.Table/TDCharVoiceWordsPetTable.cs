using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharVoiceWordsPetTable : TDBaseTable<TDCharVoiceWordsPetTable, TDCharVoiceWordsPet, int>
{
	protected override string tableName => "char_voice_words_pet";

	protected override string fingerprint => "8074c4afc7ee205d263262bbcc01ab15";

	protected override TDCharVoiceWordsPet OnGenData(TDCharVoiceWordsPet data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "AceReady", 2 },
			{ "ResponseBreak", 3 },
			{ "ResponseLowHP", 4 },
			{ "ResponseSkill", 5 },
			{ "PassiveSkill", 6 },
			{ "PuzzleTalk", 7 },
			{ "PuzzleElement", 8 },
			{ "InDanger", 9 },
			{ "Dying", 10 },
			{ "IntoBattle", 11 },
			{ "ResponseCharge", 12 }
		};
	}
}
