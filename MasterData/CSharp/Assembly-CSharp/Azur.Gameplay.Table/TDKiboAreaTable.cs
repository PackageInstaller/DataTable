using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboAreaTable : TDBaseTable<TDKiboAreaTable, TDKiboArea, int>
{
	protected override string tableName => "kibo_area";

	protected override string fingerprint => "46a098ff92c8625690b1c08c1190371b";

	protected override TDKiboArea OnGenData(TDKiboArea data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "enemyGroups", 1 },
			{ "radius", 2 },
			{ "initEnemyCount", 3 },
			{ "MiniEnemyCount", 4 },
			{ "RelienishEnemyCount", 5 },
			{ "kiboNumLimit", 6 },
			{ "spawnerID", 7 }
		};
	}
}
