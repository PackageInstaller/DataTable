using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGroupsTable : TDBaseTable<TDGroupsTable, TDGroups, int>
{
	protected override string tableName => "groups";

	protected override string fingerprint => "7ce832988871698ccd08b4c4cef25262";

	protected override void ClearExtend()
	{
	}

	protected override TDGroups OnGenData(TDGroups data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "reputation", 3 },
			{ "orderIcon", 4 },
			{ "reputationTabIcon", 5 }
		};
	}
}
