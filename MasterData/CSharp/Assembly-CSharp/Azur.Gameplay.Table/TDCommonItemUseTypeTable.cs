using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonItemUseTypeTable : TDBaseTable<TDCommonItemUseTypeTable, TDCommonItemUseType, int>
{
	protected override string tableName => "common_item_use_type";

	protected override string fingerprint => "a13e2c0074ef97e24e4cee10fc39a252";

	protected override TDCommonItemUseType OnGenData(TDCommonItemUseType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "desc", 1 },
			{ "name", 2 },
			{ "useType", 3 }
		};
	}
}
