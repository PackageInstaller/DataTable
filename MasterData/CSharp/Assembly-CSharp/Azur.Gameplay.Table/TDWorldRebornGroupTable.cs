using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldRebornGroupTable : TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>
{
	protected override string tableName => "world_reborn_group";

	protected override string fingerprint => "f2dc8a2d604d2c1cc1494c0b45739e2d";

	protected override TDWorldRebornGroup OnGenData(TDWorldRebornGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "rebornCycle", 1 },
			{ "rebornQuantity", 2 },
			{ "appearCond", 3 },
			{ "rebornNow", 4 },
			{ "type", 5 },
			{ "useNonRepeat", 6 }
		};
	}
}
