using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatBubbleTable : TDBaseTable<TDChatBubbleTable, TDChatBubble, int>
{
	protected override string tableName => "chat_bubble";

	protected override string fingerprint => "91625339d584677b98236b00adb8124c";

	protected override TDChatBubble OnGenData(TDChatBubble data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "sort", 1 },
			{ "name", 2 },
			{ "desc", 3 },
			{ "specialDesc", 4 },
			{ "icon", 5 },
			{ "res", 6 },
			{ "vfx", 7 },
			{ "animation", 8 },
			{ "textColor", 9 },
			{ "showType", 10 },
			{ "showStartTime", 11 },
			{ "showEndTime", 12 },
			{ "rarity", 13 },
			{ "maxNum", 14 },
			{ "way", 15 },
			{ "wayDesc", 16 },
			{ "isDefault", 17 }
		};
	}
}
