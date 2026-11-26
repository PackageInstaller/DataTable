using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeTechnologyTreeTable : TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>
{
	protected override string tableName => "home_technology_tree";

	protected override string fingerprint => "f0687a272e855b417bf71f4bcba008a9";

	protected override TDHomeTechnologyTree OnGenData(TDHomeTechnologyTree data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(15)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "icon", 2 },
			{ "markIcon", 3 },
			{ "category", 4 },
			{ "nodeType", 5 },
			{ "locationX", 6 },
			{ "locationY", 7 },
			{ "pretechnologyTypeId", 8 },
			{ "posttechnologyTypeId", 9 },
			{ "nodeTypeIcon", 10 },
			{ "pretechnologyToIndex", 11 },
			{ "posttechnologyFromIndex", 12 },
			{ "isRecommend", 13 },
			{ "isAutoUnlock", 14 }
		};
	}
}
