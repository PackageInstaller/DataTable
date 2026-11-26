using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEntrustGroupTable : TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>
{
	protected override string tableName => "dungeon_entrust_group";

	protected override string fingerprint => "0fb6591f7a4964b842170abebc571a40";

	protected override void ClearExtend()
	{
	}

	protected override TDDungeonEntrustGroup OnGenData(TDDungeonEntrustGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "chpname", 1 },
			{ "name", 2 },
			{ "unlock", 3 },
			{ "taskShow", 4 },
			{ "sortId", 5 },
			{ "prefeb", 6 },
			{ "dungeonPic", 7 },
			{ "titlePic", 8 },
			{ "textColor", 9 }
		};
	}
}
