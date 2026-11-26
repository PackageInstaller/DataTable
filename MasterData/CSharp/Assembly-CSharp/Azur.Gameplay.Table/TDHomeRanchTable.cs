using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeRanchTable : TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>
{
	protected override string tableName => "home_ranch";

	protected override string fingerprint => "570223cbdb911dd9017e5daa4390b8eb";

	protected override TDHomeRanch OnGenData(TDHomeRanch data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "level", 0 },
			{ "upgradeCondition", 1 },
			{ "cost", 2 },
			{ "petLimit", 3 },
			{ "petProductLimit", 4 },
			{ "storageLimit", 5 },
			{ "upgradeDesc", 6 }
		};
	}
}
