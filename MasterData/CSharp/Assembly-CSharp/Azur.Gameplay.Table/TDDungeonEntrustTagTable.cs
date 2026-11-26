using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustTagTable : TDBaseTable<TDDungeonEntrustTagTable, TDDungeonEntrustTag, int>
{
	protected override string tableName => "dungeon_entrust_tag";

	protected override string fingerprint => "45ebcd22458e395ea8078b3e679486a1";

	protected override TDDungeonEntrustTag OnGenData(TDDungeonEntrustTag data, int rowOffset)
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
			{ "color", 2 },
			{ "textColor", 3 },
			{ "icon", 4 },
			{ "ifFilter", 5 },
			{ "sort", 6 }
		};
	}
}
