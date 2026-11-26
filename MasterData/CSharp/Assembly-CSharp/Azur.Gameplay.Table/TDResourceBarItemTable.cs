using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDResourceBarItemTable : TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>
{
	protected override string tableName => "resource_bar_item";

	protected override string fingerprint => "1795352072f76946274996617542454e";

	protected override TDResourceBarItem OnGenData(TDResourceBarItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "resourceType", 1 },
			{ "resourceID", 2 },
			{ "icon", 3 },
			{ "numType", 4 },
			{ "isAddSign", 5 },
			{ "system", 6 }
		};
	}
}
