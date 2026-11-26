using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldAreaLevelCollectTable : TDBaseTable<TDWorldAreaLevelCollectTable, TDWorldAreaLevelCollect, int>
{
	protected override string tableName => "world_area_level_collect";

	protected override string fingerprint => "10ab7adb16b1507d6491383c04ec7a2c";

	protected override TDWorldAreaLevelCollect OnGenData(TDWorldAreaLevelCollect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "areaName", 2 }
		};
	}
}
