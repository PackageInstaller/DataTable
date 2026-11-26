using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopPoolTierTable : TDBaseTable<TDNestcoopPoolTierTable, TDNestcoopPoolTier, int>
{
	protected override string tableName => "nestcoop_pool_tier";

	protected override string fingerprint => "4aaab36287d86cbeaa69f1de9c6e5d28";

	protected override TDNestcoopPoolTier OnGenData(TDNestcoopPoolTier data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "poolID", 1 },
			{ "tierWeight", 2 }
		};
	}
}
