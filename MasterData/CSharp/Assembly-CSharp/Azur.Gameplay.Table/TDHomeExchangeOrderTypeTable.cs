using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeExchangeOrderTypeTable : TDBaseTable<TDHomeExchangeOrderTypeTable, TDHomeExchangeOrderType, int>
{
	protected override string tableName => "home_exchange_order_type";

	protected override string fingerprint => "91e7bcfb0b7e280b20607da12283c4a5";

	protected override TDHomeExchangeOrderType OnGenData(TDHomeExchangeOrderType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "orderTypeID", 0 },
			{ "orderTime", 1 },
			{ "orderPeriod", 2 },
			{ "orderLevel", 3 },
			{ "orderNum", 4 }
		};
	}
}
