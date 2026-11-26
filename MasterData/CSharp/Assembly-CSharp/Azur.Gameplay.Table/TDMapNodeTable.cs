using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDMapNodeTable : TDBaseTable<TDMapNodeTable, TDMapNode, int>
{
	protected override string tableName => "map_node";

	protected override string fingerprint => "01ca03e69f93af4457a589d9c3db178b";

	protected override void ClearExtend()
	{
	}

	protected override TDMapNode OnGenData(TDMapNode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "iconBig", 3 }
		};
	}
}
