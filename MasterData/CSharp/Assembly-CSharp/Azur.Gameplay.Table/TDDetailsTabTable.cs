using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDetailsTabTable : TDBaseTable<TDDetailsTabTable, TDDetailsTab, int>
{
	protected override string tableName => "details_tab";

	protected override string fingerprint => "18b9c126db080ea97e3a230fb660c796";

	protected override TDDetailsTab OnGenData(TDDetailsTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "tabName", 1 }
		};
	}
}
