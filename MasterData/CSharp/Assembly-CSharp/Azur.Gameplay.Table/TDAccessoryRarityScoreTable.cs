using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryRarityScoreTable : TDBaseTable<TDAccessoryRarityScoreTable, TDAccessoryRarityScore, int>
{
	protected override string tableName => "accessory_rarity_score";

	protected override string fingerprint => "fededb9d2389f777f28deed16cf1d7b7";

	protected override TDAccessoryRarityScore OnGenData(TDAccessoryRarityScore data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "rarity", 1 },
			{ "score_min", 2 },
			{ "score_max", 3 }
		};
	}
}
