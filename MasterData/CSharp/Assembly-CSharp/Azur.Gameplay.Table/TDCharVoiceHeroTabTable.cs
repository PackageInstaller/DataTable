using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCharVoiceHeroTabTable : TDBaseTable<TDCharVoiceHeroTabTable, TDCharVoiceHeroTab, int>
{
	protected override string tableName => "char_voice_hero_tab";

	protected override string fingerprint => "a8e01405f4c293a4bc3a1c66fe1394cf";

	protected override TDCharVoiceHeroTab OnGenData(TDCharVoiceHeroTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "detailsVoice", 2 },
			{ "detailsDelay", 3 },
			{ "skillVoice", 4 },
			{ "skillDelay", 5 },
			{ "talentVoice", 6 },
			{ "talentDelay", 7 },
			{ "equipVoice", 8 },
			{ "equipDelay", 9 },
			{ "soulessenceVoice", 10 },
			{ "soulessenceDelay", 11 },
			{ "breakVoice", 12 },
			{ "breakDelay", 13 },
			{ "dataVoice", 14 },
			{ "dataDelay", 15 }
		};
	}
}
