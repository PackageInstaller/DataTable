using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetVoiceWordsSystemTable : TDBaseTable<TDPetVoiceWordsSystemTable, TDPetVoiceWordsSystem, int>
{
	protected override string tableName => "pet_voice_words_system";

	protected override string fingerprint => "3e732d836139ebef0d41615077071eb6";

	protected override void ClearExtend()
	{
	}

	protected override TDPetVoiceWordsSystem OnGenData(TDPetVoiceWordsSystem data, int rowOffset)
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
			{ "Captured", 2 },
			{ "CaptureFail", 3 },
			{ "Greeting", 4 },
			{ "Upgrade", 5 },
			{ "Evolve", 6 },
			{ "IntoTeam", 7 },
			{ "IntoWheel", 8 },
			{ "IntoRide", 9 },
			{ "Touch", 10 },
			{ "Sleep", 11 },
			{ "Hungry", 12 },
			{ "Idle", 13 }
		};
	}
}
