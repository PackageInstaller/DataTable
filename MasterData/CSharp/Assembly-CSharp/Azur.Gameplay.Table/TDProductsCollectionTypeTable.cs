using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDProductsCollectionTypeTable : TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>
{
	protected override string tableName => "products_collection_type";

	protected override string fingerprint => "13313ce2b841852947654cb5335f6cd3";

	protected override void ClearExtend()
	{
	}

	protected override TDProductsCollectionType OnGenData(TDProductsCollectionType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "typeName", 1 },
			{ "isShowInOutput", 2 },
			{ "nameInOutput", 3 },
			{ "icon", 4 }
		};
	}
}
