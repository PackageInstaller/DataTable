using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueGatherGraphTable : TDBaseTable<TDRogueGatherGraphTable, TDRogueGatherGraph, int>
{
	protected override string tableName => "rogue_gather_graph";

	protected override string fingerprint => "c6cb5b7600c47a172990ed2a467aec2e";

	protected override TDRogueGatherGraph OnGenData(TDRogueGatherGraph data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "graphgather", 1 },
			{ "weight", 2 },
			{ "graphid", 3 }
		};
	}
}
