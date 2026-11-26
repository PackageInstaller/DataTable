using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTechnologyTabTable : TDBaseTable<TDHomeTechnologyTabTable, TDHomeTechnologyTab, int>
{
	protected override string tableName => "home_technology_tab";

	protected override string fingerprint => "b368349abcff886f84884dc8a2516e95";

	protected override TDHomeTechnologyTab OnGenData(TDHomeTechnologyTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "tabCategory", 1 },
			{ "tabSubclass", 2 },
			{ "tabName", 3 }
		};
	}
}
