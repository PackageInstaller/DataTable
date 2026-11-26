using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDIllustratedhandbookEnemyTable : TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>
{
	protected override string tableName => "illustratedhandbook_enemy";

	protected override string fingerprint => "00776d6af3412eef39cf335c972a0d08";

	protected override TDIllustratedhandbookEnemy OnGenData(TDIllustratedhandbookEnemy data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "unitId", 3 },
			{ "handbookenemytype", 4 },
			{ "handbookenemyScale", 5 },
			{ "handbookenemyPositionOffset", 6 },
			{ "handbookenemyRotation", 7 }
		};
	}
}
