using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldDifficultyCityTable : TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>
{
	protected override string tableName => "world_difficulty_city";

	protected override string fingerprint => "251cb9f8fd99f236db47a59ba9bb6358";

	protected override TDWorldDifficultyCity OnGenData(TDWorldDifficultyCity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "mapid", 1 },
			{ "difficultLv", 2 },
			{ "name", 3 },
			{ "modifierTitle", 4 },
			{ "desc", 5 },
			{ "condition", 6 },
			{ "dnaPoolList", 7 },
			{ "addPet", 8 },
			{ "petAbilityTop", 9 }
		};
	}
}
