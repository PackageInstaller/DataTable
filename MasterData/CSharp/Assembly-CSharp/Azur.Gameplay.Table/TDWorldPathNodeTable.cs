using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldPathNodeTable : TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>
{
	protected override string tableName => "world_path_node";

	protected override string fingerprint => "6a0de85de57400b636d607ab962fee62";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldPathNode OnGenData(TDWorldPathNode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "sceneId", 1 },
			{ "pathNode", 2 },
			{ "pathJumpNode", 3 }
		};
	}
}
