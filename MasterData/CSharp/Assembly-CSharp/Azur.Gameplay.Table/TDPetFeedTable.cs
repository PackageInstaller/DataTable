using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetFeedTable : TDBaseTable<TDPetFeedTable, TDPetFeed, int>
{
	protected override string tableName => "pet_feed";

	protected override string fingerprint => "ce364dc5577e145bda1574fb2774e847";

	protected override TDPetFeed OnGenData(TDPetFeed data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "intimity", 1 },
			{ "vigilant", 2 },
			{ "favorite", 3 },
			{ "dislike", 4 },
			{ "keyPoint", 5 },
			{ "dropId", 6 },
			{ "favoriteAnswer", 7 },
			{ "normalAnswer", 8 },
			{ "dislikeAnswer", 9 }
		};
	}
}
