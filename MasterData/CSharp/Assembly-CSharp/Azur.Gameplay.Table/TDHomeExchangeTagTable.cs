using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeExchangeTagTable : TDBaseTable<TDHomeExchangeTagTable, TDHomeExchangeTag, int>
{
	protected override string tableName => "home_exchange_tag";

	protected override string fingerprint => "9495c8823ac4b4c77b62ce1a20ad3091";

	protected override TDHomeExchangeTag OnGenData(TDHomeExchangeTag data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "TagID", 0 },
			{ "TagName", 1 },
			{ "TagDesc", 2 },
			{ "TagIcon", 3 }
		};
	}
}
