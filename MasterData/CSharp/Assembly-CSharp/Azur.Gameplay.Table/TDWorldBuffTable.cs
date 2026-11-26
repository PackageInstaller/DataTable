using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldBuffTable : TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>
{
	protected override string tableName => "world_buff";

	protected override string fingerprint => "7e1a8f74caa9789433cae6367624a3d8";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldBuff OnGenData(TDWorldBuff data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "buffIcon", 1 },
			{ "buffElementId", 2 },
			{ "condition", 3 },
			{ "duration_type", 4 },
			{ "duration", 5 },
			{ "group", 6 },
			{ "priority", 7 },
			{ "buffStrength", 8 }
		};
	}
}
