using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulEventoptionTable : TDBaseTable<TDGameEventsCulEventoptionTable, TDGameEventsCulEventoption, int>
{
	protected override string tableName => "game_events_cul_eventoption";

	protected override string fingerprint => "92ed031eecce2794bf7f75a55bd09924";

	protected override TDGameEventsCulEventoption OnGenData(TDGameEventsCulEventoption data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "optionId", 0 },
			{ "unlockCondition", 1 },
			{ "weight", 2 },
			{ "invisibleUnlock", 3 },
			{ "unlockDesc", 4 },
			{ "buttonType", 5 },
			{ "option", 6 },
			{ "optionIcon", 7 },
			{ "optionName", 8 },
			{ "optionDesc", 9 },
			{ "costPoints", 10 },
			{ "effect", 11 },
			{ "nextStep", 12 },
			{ "checkType", 13 },
			{ "checkDifficulty", 14 },
			{ "checklevel", 15 },
			{ "effectFail", 16 },
			{ "nextStepFail", 17 }
		};
	}
}
