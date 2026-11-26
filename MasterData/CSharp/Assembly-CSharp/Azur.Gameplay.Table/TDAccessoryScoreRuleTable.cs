using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryScoreRuleTable : TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>
{
	protected override string tableName => "accessory_score_rule";

	protected override string fingerprint => "466f69800a30ed0a2a224cc47b244a8c";

	protected override TDAccessoryScoreRule OnGenData(TDAccessoryScoreRule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "score_intervil_min", 0 },
			{ "score_intervil_max", 1 },
			{ "rarity_probability_0", 2 },
			{ "score_max_0", 3 },
			{ "rarity_probability_1", 4 },
			{ "score_max_1", 5 },
			{ "rarity_probability_2", 6 },
			{ "score_max_2", 7 },
			{ "rarity_probability_3", 8 },
			{ "score_max_3", 9 },
			{ "rarity_probability_4", 10 },
			{ "score_max_4", 11 }
		};
	}
}
