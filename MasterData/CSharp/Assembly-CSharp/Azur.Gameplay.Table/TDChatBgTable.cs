using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatBgTable : TDBaseTable<TDChatBgTable, TDChatBg, int>
{
	protected override string tableName => "chat_bg";

	protected override string fingerprint => "db68a427637a4a0f823066360f26e9b8";

	protected override TDChatBg OnGenData(TDChatBg data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(17)
		{
			{ "id", 0 },
			{ "sort", 1 },
			{ "name", 2 },
			{ "desc", 3 },
			{ "specialDesc", 4 },
			{ "icon", 5 },
			{ "res", 6 },
			{ "resSmall", 7 },
			{ "resSmallPreview", 8 },
			{ "showType", 9 },
			{ "showStartTime", 10 },
			{ "showEndTime", 11 },
			{ "rarity", 12 },
			{ "maxNum", 13 },
			{ "way", 14 },
			{ "wayDesc", 15 },
			{ "isDefault", 16 }
		};
	}
}
