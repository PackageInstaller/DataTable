using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustToggleTable : TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>
{
	protected override string tableName => "dungeon_entrust_toggle";

	protected override string fingerprint => "ead6ab26dd697720d31ee6dbee478f4a";

	protected override TDDungeonEntrustToggle OnGenData(TDDungeonEntrustToggle data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "showCondition", 2 },
			{ "dungeonEntrustType", 3 },
			{ "DungeonEntrustTypeIcon", 4 }
		};
	}
}
