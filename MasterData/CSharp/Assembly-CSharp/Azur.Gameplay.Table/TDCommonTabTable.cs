using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonTabTable : TDBaseTable<TDCommonTabTable, TDCommonTab, int>
{
	protected override string tableName => "common_tab";

	protected override string fingerprint => "b777c7f6b3182f14536bee66857e770e";

	protected override TDCommonTab OnGenData(TDCommonTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "teamId", 1 },
			{ "name", 2 },
			{ "icon", 3 },
			{ "iconSmall", 4 },
			{ "productBuild", 5 },
			{ "value", 6 },
			{ "color", 7 }
		};
	}
}
