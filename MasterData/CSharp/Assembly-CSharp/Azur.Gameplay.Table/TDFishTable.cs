using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFishTable : TDBaseTable<TDFishTable, TDFish, int>
{
	protected override string tableName => "fish";

	protected override string fingerprint => "871d9c964700fe001d64e7a99f05b3af";

	protected override TDFish OnGenData(TDFish data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "fishName", 1 },
			{ "rarity", 2 },
			{ "description", 3 },
			{ "strength", 4 },
			{ "errors", 5 },
			{ "shape", 6 },
			{ "baitTime", 7 },
			{ "bait", 8 },
			{ "musicScore", 9 },
			{ "fishIllustrationResource", 10 },
			{ "lockDescription", 11 },
			{ "technologyExp", 12 }
		};
	}
}
