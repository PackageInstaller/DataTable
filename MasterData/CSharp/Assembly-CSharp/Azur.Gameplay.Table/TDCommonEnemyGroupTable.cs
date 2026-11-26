using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonEnemyGroupTable : TDBaseTable<TDCommonEnemyGroupTable, TDCommonEnemyGroup, int>
{
	protected override string tableName => "common_enemy_group";

	protected override string fingerprint => "b24377fd49030d66cd5d52c20ef7283c";

	protected override TDCommonEnemyGroup OnGenData(TDCommonEnemyGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "desc", 2 }
		};
	}
}
