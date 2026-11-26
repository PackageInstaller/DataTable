using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDShopFurnitureRecommendTable : TDBaseTable<TDShopFurnitureRecommendTable, TDShopFurnitureRecommend, int>
{
	protected override string tableName => "shop_furniture_recommend";

	protected override string fingerprint => "d842ead726f2898c57c700ef02097024";

	protected override TDShopFurnitureRecommend OnGenData(TDShopFurnitureRecommend data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "startTime", 2 },
			{ "endTime", 3 },
			{ "showId", 4 },
			{ "jumpType", 5 },
			{ "param", 6 },
			{ "pic", 7 }
		};
	}
}
