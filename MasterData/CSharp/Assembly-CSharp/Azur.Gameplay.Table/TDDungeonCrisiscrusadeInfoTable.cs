using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonCrisiscrusadeInfoTable : TDBaseTable<TDDungeonCrisiscrusadeInfoTable, TDDungeonCrisiscrusadeInfo, int>
{
	protected override string tableName => "dungeon_crisiscrusade_info";

	protected override string fingerprint => "9b8b591b984b9578aec96aedea74ef0d";

	protected override TDDungeonCrisiscrusadeInfo OnGenData(TDDungeonCrisiscrusadeInfo data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "_name", 1 },
			{ "difficulty", 2 },
			{ "pic", 3 },
			{ "selectpic", 4 },
			{ "recommendlv", 5 },
			{ "level", 6 }
		};
	}
}
