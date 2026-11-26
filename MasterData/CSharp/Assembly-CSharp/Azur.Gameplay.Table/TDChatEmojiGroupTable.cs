using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatEmojiGroupTable : TDBaseTable<TDChatEmojiGroupTable, TDChatEmojiGroup, int>
{
	protected override string tableName => "chat_emoji_group";

	protected override string fingerprint => "b3503f5ee6cb9f2131052f16ae04172b";

	protected override TDChatEmojiGroup OnGenData(TDChatEmojiGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "groupId", 0 },
			{ "icon", 1 },
			{ "name", 2 }
		};
	}
}
