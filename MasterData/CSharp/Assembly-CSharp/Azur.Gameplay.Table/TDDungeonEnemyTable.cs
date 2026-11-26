using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonEnemyTable : TDBaseTable<TDDungeonEnemyTable, TDDungeonEnemy, int>
{
	protected override string tableName => "dungeon_enemy";

	protected override string fingerprint => "e16e0b89b1820d581143b6b6ef81cf46";

	protected override TDDungeonEnemy OnGenData(TDDungeonEnemy data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "avatarTexture", 1 }
		};
	}
}
