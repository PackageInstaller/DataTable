using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMountSpeedTable : TDBaseTable<TDMountSpeedTable, TDMountSpeed, int>
{
	protected override string tableName => "mount_speed";

	protected override string fingerprint => "a090c21786ea142d9663ed0c8c621130";

	protected override TDMountSpeed OnGenData(TDMountSpeed data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "weight", 1 },
			{ "min", 2 },
			{ "max", 3 }
		};
	}
}
