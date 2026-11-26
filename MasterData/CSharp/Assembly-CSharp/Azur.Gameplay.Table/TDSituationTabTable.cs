using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSituationTabTable : TDBaseTable<TDSituationTabTable, TDSituationTab, int>
{
	protected override string tableName => "situation_tab";

	protected override string fingerprint => "7d72185619b9708a9214b926e9eb08b8";

	protected override TDSituationTab OnGenData(TDSituationTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "areaId", 0 },
			{ "tabId", 1 },
			{ "tabName", 2 },
			{ "tabIcon", 3 },
			{ "number", 4 }
		};
	}
}
