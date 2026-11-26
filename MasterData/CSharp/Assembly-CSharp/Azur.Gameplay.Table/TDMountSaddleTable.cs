using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMountSaddleTable : TDBaseTable<TDMountSaddleTable, TDMountSaddle, int>
{
	protected override string tableName => "mount_saddle";

	protected override string fingerprint => "5733e610f212d71999aa7ef216f287b7";

	protected override TDMountSaddle OnGenData(TDMountSaddle data, int rowOffset)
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
			{ "specialDesc", 3 },
			{ "icon", 4 },
			{ "rarity", 5 },
			{ "defaultSaddle", 6 },
			{ "defaultID", 7 }
		};
	}
}
