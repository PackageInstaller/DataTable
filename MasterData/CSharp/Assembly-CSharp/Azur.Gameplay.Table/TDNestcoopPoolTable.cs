using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopPoolTable : TDBaseTable<TDNestcoopPoolTable, TDNestcoopPool, int>
{
	protected override string tableName => "nestcoop_pool";

	protected override string fingerprint => "c5921583db13c1b9e5e0ee00e7e41e9c";

	protected override TDNestcoopPool OnGenData(TDNestcoopPool data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "poolID", 1 },
			{ "enemyID", 2 },
			{ "starTier", 3 },
			{ "inPool", 4 },
			{ "weight", 5 }
		};
	}
}
