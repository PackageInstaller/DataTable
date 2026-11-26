using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldDifficultyTable : TDBaseTable<TDWorldDifficultyTable, TDWorldDifficulty, int>
{
	protected override string tableName => "world_difficulty";

	protected override string fingerprint => "c0472133482a6bc53dd58cc41523d467";

	protected override TDWorldDifficulty OnGenData(TDWorldDifficulty data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "modifierName", 2 },
			{ "modifierTitle", 3 },
			{ "taskId", 4 },
			{ "note", 5 },
			{ "imgForeground", 6 },
			{ "imgBackground", 7 },
			{ "lockstargift", 8 },
			{ "lockskill", 9 },
			{ "lockSoulEssence", 10 },
			{ "lockpet", 11 }
		};
	}
}
