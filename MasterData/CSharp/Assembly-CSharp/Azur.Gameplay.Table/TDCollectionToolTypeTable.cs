using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCollectionToolTypeTable : TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>
{
	protected override string tableName => "collection_tool_type";

	protected override string fingerprint => "edfbb51cf29e1adb182fb285d64cd359";

	protected override void ClearExtend()
	{
	}

	protected override TDCollectionToolType OnGenData(TDCollectionToolType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "type", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "typeIcon", 3 },
			{ "typegroup", 4 },
			{ "action", 5 }
		};
	}
}
