using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonRandomTable : TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>
{
	protected override string tableName => "dungeon_random";

	protected override string fingerprint => "01dd72f16bab0aba9ba8258b81f54612";

	protected override TDDungeonRandom OnGenData(TDDungeonRandom data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "dungeonRandomName", 1 },
			{ "mainDungeon", 2 },
			{ "position", 3 },
			{ "victoryCondition", 4 },
			{ "failCondition", 5 },
			{ "challenge", 6 },
			{ "pathGroup", 7 },
			{ "pathTemplate", 8 },
			{ "pathPrefab", 9 },
			{ "bossRoomDir", 10 },
			{ "bossRoomPrefabIndex", 11 },
			{ "bossRoomPrefab", 12 }
		};
	}
}
