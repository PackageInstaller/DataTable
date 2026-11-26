using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMultiDungeonGroupTable : TDBaseTable<TDMultiDungeonGroupTable, TDMultiDungeonGroup, int>
{
	protected override string tableName => "multi_dungeon_group";

	protected override string fingerprint => "492cc59b9be8ede8add4d3828ed9df3e";

	protected override TDMultiDungeonGroup OnGenData(TDMultiDungeonGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "dungeonGroupId", 0 },
			{ "openTime", 1 },
			{ "closeTime", 2 }
		};
	}
}
