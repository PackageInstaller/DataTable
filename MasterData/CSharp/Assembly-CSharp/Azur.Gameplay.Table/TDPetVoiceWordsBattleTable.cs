using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetVoiceWordsBattleTable : TDBaseTable<TDPetVoiceWordsBattleTable, TDPetVoiceWordsBattle, int>
{
	protected override string tableName => "pet_voice_words_battle";

	protected override string fingerprint => "85bbe3ad563bab8cb4a28b00fdc98e03";

	protected override void ClearExtend()
	{
	}

	protected override TDPetVoiceWordsBattle OnGenData(TDPetVoiceWordsBattle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "AceReady", 2 },
			{ "ResponseBreak", 3 },
			{ "ResponseLowHP", 4 },
			{ "ResponseSkill", 5 },
			{ "NormalAttack_01", 6 },
			{ "NormalAttack_02", 7 },
			{ "HeavyAttack_01", 8 },
			{ "BeHit", 9 },
			{ "InDanger", 10 },
			{ "Starve", 11 },
			{ "Dying", 12 },
			{ "IntoBattle", 13 }
		};
	}
}
