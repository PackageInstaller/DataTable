using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonStatuschangeTable : TDBaseTable<TDDungeonStatuschangeTable, TDDungeonStatuschange, int>
{
	protected override string tableName => "dungeon_statuschange";

	protected override string fingerprint => "c610295db66b77da028facf8d2d6d5f1";

	protected override TDDungeonStatuschange OnGenData(TDDungeonStatuschange data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "statusID", 0 },
			{ "sceneTypeid", 1 },
			{ "dungeonType", 2 },
			{ "playerLife", 3 },
			{ "playerHP", 4 },
			{ "kiboMP", 5 },
			{ "ultraEnergy", 6 },
			{ "entryEnergy", 7 },
			{ "playerCD", 8 },
			{ "kiboCD", 9 },
			{ "playerSigil", 10 },
			{ "playerBuff", 11 }
		};
	}
}
