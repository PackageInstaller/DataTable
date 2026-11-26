using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDExploreTypeTable : TDBaseTable<TDExploreTypeTable, TDExploreType, int>
{
	protected override string tableName => "explore_type";

	protected override string fingerprint => "1720a2e4c07119b773ba754d1f8ce436";

	protected override TDExploreType OnGenData(TDExploreType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "introducetext", 1 },
			{ "Exploreimage", 2 },
			{ "desctext", 3 },
			{ "ExploreIcon", 4 }
		};
	}
}
