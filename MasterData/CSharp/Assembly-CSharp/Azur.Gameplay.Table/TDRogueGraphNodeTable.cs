using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueGraphNodeTable : TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>
{
	protected override string tableName => "rogue_graph_node";

	protected override string fingerprint => "668b582982808709290ade4884ba6465";

	protected override TDRogueGraphNode OnGenData(TDRogueGraphNode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "nodeId", 0 },
			{ "nodeType", 1 },
			{ "contentIdList", 2 },
			{ "contentWeightList", 3 },
			{ "nodeSubType", 4 }
		};
	}
}
