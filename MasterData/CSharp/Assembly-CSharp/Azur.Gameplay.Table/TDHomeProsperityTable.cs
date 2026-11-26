using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeProsperityTable : TDBaseTable<TDHomeProsperityTable, TDHomeProsperity, int>
{
	protected override string tableName => "home_prosperity";

	protected override string fingerprint => "591db9f9593c82c79774d7d6589efef7";

	protected override TDHomeProsperity OnGenData(TDHomeProsperity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "prosperity", 1 },
			{ "reward", 2 },
			{ "icon", 3 },
			{ "unlockDesc", 4 }
		};
	}
}
