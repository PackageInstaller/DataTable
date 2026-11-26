using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroRankTable : TDBaseTable<TDHeroRankTable, TDHeroRank, int>
{
	protected override string tableName => "hero_rank";

	protected override string fingerprint => "0987747a6a54bf77260bd534c545c3b8";

	protected override TDHeroRank OnGenData(TDHeroRank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "rank", 2 },
			{ "rankBreakthroughItem", 3 },
			{ "rankBreakthroughCoin", 4 },
			{ "condition", 5 },
			{ "rankLevelLimit", 6 },
			{ "attribute", 7 },
			{ "skill", 8 }
		};
	}
}
