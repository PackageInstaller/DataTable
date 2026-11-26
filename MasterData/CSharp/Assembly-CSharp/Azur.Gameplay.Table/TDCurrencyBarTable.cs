using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCurrencyBarTable : TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>
{
	protected override string tableName => "currency_bar";

	protected override string fingerprint => "f4fabb8f88db81f88d74e26ec92259f3";

	protected override TDCurrencyBar OnGenData(TDCurrencyBar data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "classify", 1 },
			{ "viewType", 2 },
			{ "currencyList", 3 },
			{ "showJump", 4 },
			{ "_desc", 5 }
		};
	}
}
