using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDActivityTabTable : TDBaseTable<TDActivityTabTable, TDActivityTab, int>
{
	protected override string tableName => "activity_tab";

	protected override string fingerprint => "0de6406e9bea21de7d64f371f5cf77a3";

	protected override TDActivityTab OnGenData(TDActivityTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "systemId", 2 }
		};
	}
}
