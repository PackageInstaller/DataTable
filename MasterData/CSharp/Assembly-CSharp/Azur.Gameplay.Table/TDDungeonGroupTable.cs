using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonGroupTable : TDBaseTable<TDDungeonGroupTable, TDDungeonGroup, int>
{
	protected override string tableName => "dungeon_group";

	protected override string fingerprint => "017a3cecaf1598b09a223711d3704c50";

	protected override TDDungeonGroup OnGenData(TDDungeonGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "dungeonGroupName", 2 },
			{ "doorId", 3 },
			{ "diffType", 4 },
			{ "dungeonGroupOrder", 5 },
			{ "dungeonGroupTag", 6 },
			{ "dungeonSystemType", 7 },
			{ "name", 8 },
			{ "unlockCondition", 9 },
			{ "description", 10 },
			{ "showLevel", 11 },
			{ "openType", 12 },
			{ "openTypeParam", 13 },
			{ "needPower", 14 },
			{ "firstLoot", 15 },
			{ "userExp", 16 },
			{ "cameraDistance", 17 },
			{ "cameraVerticalAngle", 18 },
			{ "cameraHorizontalAngle", 19 }
		};
	}
}
