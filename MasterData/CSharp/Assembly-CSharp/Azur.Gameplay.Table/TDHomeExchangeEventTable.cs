using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeExchangeEventTable : TDBaseTable<TDHomeExchangeEventTable, TDHomeExchangeEvent, int>
{
	protected override string tableName => "home_exchange_event";

	protected override string fingerprint => "6645abf36aed6d5293a1fea23808f8da";

	protected override TDHomeExchangeEvent OnGenData(TDHomeExchangeEvent data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "EventId", 0 },
			{ "EventUnlock", 1 },
			{ "EventDesc", 2 },
			{ "EventForeshowDesc", 3 },
			{ "PriceIncreaseTag", 4 }
		};
	}
}
