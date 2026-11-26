using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDnatreeTable : TDBaseTable<TDHomeDnatreeTable, TDHomeDnatree, int>
{
	protected override string tableName => "home_dnatree";

	protected override string fingerprint => "57c812a6a595f03a58bea75766f1e6d0";

	protected override TDHomeDnatree OnGenData(TDHomeDnatree data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "treeType", 1 },
			{ "num", 2 },
			{ "treeOffset", 3 },
			{ "poolID", 4 },
			{ "harvestGold", 5 },
			{ "harvestPurple", 6 },
			{ "harvestOthers", 7 }
		};
	}
}
