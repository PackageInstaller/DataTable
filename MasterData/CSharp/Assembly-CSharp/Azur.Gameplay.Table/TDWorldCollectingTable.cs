using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldCollectingTable : TDBaseTable<TDWorldCollectingTable, TDWorldCollecting, int>
{
	protected override string tableName => "world_collecting";

	protected override string fingerprint => "38821b08d0a115d7c0b177fbba0eb2fb";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldCollecting OnGenData(TDWorldCollecting data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "itemType", 2 },
			{ "itemId", 3 },
			{ "name", 4 },
			{ "spawnerId", 5 }
		};
	}
}
