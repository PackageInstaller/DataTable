using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatEmojiTable : TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>
{
	protected override string tableName => "chat_emoji";

	protected override string fingerprint => "31247d1d5a066b491cc600f2aa5367c4";

	protected override TDChatEmoji OnGenData(TDChatEmoji data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "frame", 2 },
			{ "resource", 3 },
			{ "name", 4 },
			{ "resourceParam", 5 },
			{ "way", 6 },
			{ "wayDesc", 7 },
			{ "isDefault", 8 },
			{ "desc", 9 },
			{ "specialDesc", 10 },
			{ "icon", 11 },
			{ "rarity", 12 }
		};
	}
}
