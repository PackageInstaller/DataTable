using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldDifficultyTacticsTable : TDBaseTable<TDWorldDifficultyTacticsTable, TDWorldDifficultyTactics, int>
{
	protected override string tableName => "world_difficulty_tactics";

	protected override string fingerprint => "386d634518697d3f01623fcaf9bacbe5";

	protected override TDWorldDifficultyTactics OnGenData(TDWorldDifficultyTactics data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "type", 2 },
			{ "difficultLv", 3 },
			{ "para", 4 }
		};
	}
}
