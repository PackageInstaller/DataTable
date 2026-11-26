using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonExpTable : TDBaseTable<TDDungeonExpTable, TDDungeonExp, int>
{
	protected override string tableName => "dungeon_exp";

	protected override string fingerprint => "2e84f2cb27194a23b0cb18721381110a";

	protected override TDDungeonExp OnGenData(TDDungeonExp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "drop", 2 },
			{ "introduce", 3 },
			{ "doorId", 4 },
			{ "dungeonItem", 5 },
			{ "dungeonCard", 6 }
		};
	}
}
