using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeExchangeOrderTable : TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>
{
	protected override string tableName => "home_exchange_order";

	protected override string fingerprint => "58a8214fadc0a8e16605123b87f29dd4";

	protected override TDHomeExchangeOrder OnGenData(TDHomeExchangeOrder data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "orderID", 0 },
			{ "orderName", 1 },
			{ "orderSignature", 2 },
			{ "orderLevel", 3 },
			{ "orderUnlock", 4 },
			{ "orderNeedMaterials", 5 },
			{ "orderReward", 6 },
			{ "orderReputation", 7 }
		};
	}
}
