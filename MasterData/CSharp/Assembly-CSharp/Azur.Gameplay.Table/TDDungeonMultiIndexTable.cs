using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonMultiIndexTable : TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>
{
	protected override string tableName => "dungeon_multi_index";

	protected override string fingerprint => "8287316d89ad2da7dd025f5ef8335ae0";

	protected override TDDungeonMultiIndex OnGenData(TDDungeonMultiIndex data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "simpleNum", 1 },
			{ "doubleNum", 2 },
			{ "tripleNum", 3 }
		};
	}
}
