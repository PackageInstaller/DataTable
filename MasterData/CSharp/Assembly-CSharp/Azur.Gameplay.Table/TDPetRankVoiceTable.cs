using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetRankVoiceTable : TDBaseTable<TDPetRankVoiceTable, TDPetRankVoice, int>
{
	protected override string tableName => "pet_rank_voice";

	protected override string fingerprint => "e554f8ee5050efe6003228ac687f20e8";

	protected override TDPetRankVoice OnGenData(TDPetRankVoice data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "timeline", 1 },
			{ "stage", 2 },
			{ "audioEvent", 3 },
			{ "bgmEvent", 4 }
		};
	}
}
