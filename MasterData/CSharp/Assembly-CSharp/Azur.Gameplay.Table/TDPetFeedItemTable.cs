using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetFeedItemTable : TDBaseTable<TDPetFeedItemTable, TDPetFeedItem, int>
{
	protected override string tableName => "pet_feed_item";

	protected override string fingerprint => "be539f17fac21a5de532c9af9bed079e";

	protected override TDPetFeedItem OnGenData(TDPetFeedItem data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "param", 2 },
			{ "dnaParam", 3 },
			{ "homedropId", 4 },
			{ "isReuse", 5 },
			{ "bg", 6 }
		};
	}
}
