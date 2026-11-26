using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameActivityCurrencyTable : TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>
{
	protected override string tableName => "game_activity_currency";

	protected override string fingerprint => "4c66511cd4ce56113386329f2964a102";

	protected override TDGameActivityCurrency OnGenData(TDGameActivityCurrency data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "_note", 2 },
			{ "desc", 3 },
			{ "specialDesc", 4 },
			{ "icon", 5 },
			{ "iconSmall", 6 },
			{ "quality", 7 },
			{ "way1", 8 },
			{ "way1desc", 9 },
			{ "way2", 10 },
			{ "way2desc", 11 },
			{ "way3", 12 },
			{ "way3desc", 13 },
			{ "maxNum", 14 },
			{ "isclear", 15 }
		};
	}
}
