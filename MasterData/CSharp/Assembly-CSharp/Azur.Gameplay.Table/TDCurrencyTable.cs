using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCurrencyTable : TDBaseTable<TDCurrencyTable, TDCurrency, int>
{
	protected override string tableName => "currency";

	protected override string fingerprint => "5fc2f5915ce918e4e47a6816b8a15f63";

	protected override void ClearExtend()
	{
	}

	protected override TDCurrency OnGenData(TDCurrency data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "desc", 2 },
			{ "specialDesc", 3 },
			{ "icon", 4 },
			{ "iconSmall", 5 },
			{ "dropPrefab", 6 },
			{ "quality", 7 },
			{ "way", 8 },
			{ "wayDesc", 9 },
			{ "wayMaterialFill", 10 },
			{ "showNum", 11 },
			{ "maxNum", 12 },
			{ "holdLimit", 13 }
		};
	}
}
