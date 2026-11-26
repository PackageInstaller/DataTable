using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonItemTypeTable : TDBaseTable<TDCommonItemTypeTable, TDCommonItemType, int>
{
	protected override string tableName => "common_item_type";

	protected override string fingerprint => "68c5fde7018e8f47290808fc88c5c549";

	protected override TDCommonItemType OnGenData(TDCommonItemType data, int rowOffset)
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
			{ "icon", 2 },
			{ "typeName", 3 }
		};
	}
}
