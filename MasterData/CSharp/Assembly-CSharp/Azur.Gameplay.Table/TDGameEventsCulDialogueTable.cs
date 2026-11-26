using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulDialogueTable : TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>
{
	protected override string tableName => "game_events_cul_dialogue";

	protected override string fingerprint => "19c281cdf6c898e646d936085a91b46c";

	protected override TDGameEventsCulDialogue OnGenData(TDGameEventsCulDialogue data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "systemId", 1 },
			{ "condition", 2 },
			{ "character", 3 },
			{ "dialogueText", 4 },
			{ "Voice", 5 }
		};
	}
}
