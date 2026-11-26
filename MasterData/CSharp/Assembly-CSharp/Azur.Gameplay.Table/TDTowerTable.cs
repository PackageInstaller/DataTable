using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTowerTable : TDBaseTable<TDTowerTable, TDTower, int>
{
	protected override string tableName => "tower";

	protected override string fingerprint => "70971e356c0b3ef52bfaeaf4ff80d161";

	protected override TDTower OnGenData(TDTower data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "Id", 0 },
			{ "towerName", 1 },
			{ "towerDescription", 2 },
			{ "buffGroup", 3 },
			{ "version", 4 }
		};
	}
}
