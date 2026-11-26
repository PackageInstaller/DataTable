using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDProductsTypeTable : TDBaseTable<TDProductsTypeTable, TDProductsType, int>
{
	protected override string tableName => "products_type";

	protected override string fingerprint => "7bf28ff4e4f86fef0b6fb69630658732";

	protected override TDProductsType OnGenData(TDProductsType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "listNum", 2 }
		};
	}
}
