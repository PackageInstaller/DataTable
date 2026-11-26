using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccountInitialTable : TDBaseTable<TDAccountInitialTable, TDAccountInitial, int>
{
	protected override string tableName => "account_Initial";

	protected override string fingerprint => "68530fdf9579b048c8e556f36c553d6e";

	protected override TDAccountInitial OnGenData(TDAccountInitial data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "itemId", 1 },
			{ "param", 2 },
			{ "itemId_tishen", 3 }
		};
	}
}
