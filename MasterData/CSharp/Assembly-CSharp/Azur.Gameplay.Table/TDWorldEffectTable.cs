using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldEffectTable : TDBaseTable<TDWorldEffectTable, TDWorldEffect, int>
{
	protected override string tableName => "world_effect";

	protected override string fingerprint => "4cc3aa1fda2b792265f478075e63b706";

	protected override TDWorldEffect OnGenData(TDWorldEffect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "effectType", 1 },
			{ "effectPrefab", 2 },
			{ "effectLength", 3 },
			{ "reboundCount", 4 },
			{ "vfxPrefab", 5 }
		};
	}
}
