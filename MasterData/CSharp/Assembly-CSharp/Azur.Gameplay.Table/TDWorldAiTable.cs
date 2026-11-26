using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldAiTable : TDBaseTable<TDWorldAiTable, TDWorldAi, int>
{
	protected override string tableName => "world_ai";

	protected override string fingerprint => "fc1aa2bc9ddf5e19078872f597139667";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldAi OnGenData(TDWorldAi data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "path", 1 },
			{ "battleTreeId", 2 },
			{ "changeBattleTreeId", 3 },
			{ "subTrees", 4 },
			{ "paramFloat", 5 },
			{ "paramStr", 6 },
			{ "paramInt", 7 },
			{ "paramBool", 8 },
			{ "paramEnum", 9 }
		};
	}
}
