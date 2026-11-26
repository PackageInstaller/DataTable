using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPlayercardDressListTable : TDBaseTable<TDPlayercardDressListTable, TDPlayercardDressList, int>
{
	protected override string tableName => "playercard_dress_list";

	protected override string fingerprint => "8ec9b6d60473eca40db50e7b3dce4b02";

	protected override TDPlayercardDressList OnGenData(TDPlayercardDressList data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "team", 1 },
			{ "name", 2 },
			{ "show", 3 },
			{ "order", 4 },
			{ "condition", 5 }
		};
	}
}
