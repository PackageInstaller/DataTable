using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSmeltReturnTable : TDBaseTable<TDSmeltReturnTable, TDSmeltReturn, int>
{
	protected override string tableName => "smelt_return";

	protected override string fingerprint => "383433a71521f2b7ec9dc887f95b884c";

	protected override void ClearExtend()
	{
	}

	protected override TDSmeltReturn OnGenData(TDSmeltReturn data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "itemId", 2 },
			{ "homeCoinNumber", 3 },
			{ "homeCoindumpNumber", 4 },
			{ "smeltCoinNumber", 5 },
			{ "dustNumber", 6 }
		};
	}
}
