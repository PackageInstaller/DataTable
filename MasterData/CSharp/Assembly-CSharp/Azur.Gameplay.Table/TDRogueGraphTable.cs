using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueGraphTable : TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>
{
	protected override string tableName => "rogue_graph";

	protected override string fingerprint => "afd145d314c806bfb44262e168266d81";

	protected override TDRogueGraph OnGenData(TDRogueGraph data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "graphId", 1 },
			{ "nodeIndex", 2 },
			{ "nodeId", 3 },
			{ "preNodeList", 4 },
			{ "nextNodeList", 5 },
			{ "nodeSort", 6 }
		};
	}
}
