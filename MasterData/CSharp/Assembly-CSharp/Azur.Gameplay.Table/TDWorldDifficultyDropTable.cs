using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldDifficultyDropTable : TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>
{
	protected override string tableName => "world_difficulty_drop";

	protected override string fingerprint => "6a6d5d11f162559f5bd555f4b0211971";

	protected override TDWorldDifficultyDrop OnGenData(TDWorldDifficultyDrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "monsterType", 1 },
			{ "lowLevel", 2 },
			{ "topLevel", 3 },
			{ "drop", 4 },
			{ "worldStarlinkDna", 5 },
			{ "holeStarlinkDna", 6 },
			{ "technologyExp", 7 }
		};
	}
}
