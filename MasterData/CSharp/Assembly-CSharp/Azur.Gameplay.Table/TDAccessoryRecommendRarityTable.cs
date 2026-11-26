using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDAccessoryRecommendRarityTable : TDBaseTable<TDAccessoryRecommendRarityTable, TDAccessoryRecommendRarity, int>
{
	protected override string tableName => "accessory_recommend_rarity";

	protected override string fingerprint => "2027cca4dc801d626c17ff5262f410c3";

	protected override TDAccessoryRecommendRarity OnGenData(TDAccessoryRecommendRarity data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "player_lv", 1 },
			{ "recommend_rarity", 2 }
		};
	}
}
