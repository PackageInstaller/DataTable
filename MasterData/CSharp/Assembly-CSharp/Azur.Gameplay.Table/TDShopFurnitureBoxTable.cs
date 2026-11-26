using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDShopFurnitureBoxTable : TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>
{
	protected override string tableName => "shop_furniture_box";

	protected override string fingerprint => "1c303181020ad06769cc9322c787e7ba";

	protected override TDShopFurnitureBox OnGenData(TDShopFurnitureBox data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "type", 2 },
			{ "desc", 3 },
			{ "rewardShow", 4 },
			{ "giftShow", 5 }
		};
	}
}
