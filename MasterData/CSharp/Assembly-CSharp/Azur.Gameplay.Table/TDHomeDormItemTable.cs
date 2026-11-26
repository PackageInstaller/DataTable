using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDormItemTable : TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>
{
	protected override string tableName => "home_dorm_item";

	protected override string fingerprint => "0bef65962a280ad90e88dbf2f4f8659d";

	protected override TDHomeDormItem OnGenData(TDHomeDormItem data, int rowOffset)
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
			{ "name", 2 },
			{ "icon", 3 },
			{ "itemDesc", 4 },
			{ "rarity", 5 },
			{ "tag", 6 },
			{ "skinBuyWay", 7 },
			{ "dormItemGetBg", 8 }
		};
	}
}
