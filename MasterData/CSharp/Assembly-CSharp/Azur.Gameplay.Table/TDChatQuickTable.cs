using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatQuickTable : TDBaseTable<TDChatQuickTable, TDChatQuick, int>
{
	protected override string tableName => "chat_quick";

	protected override string fingerprint => "b2b4fb167e5a98a9ed5ff6581600a3a8";

	protected override TDChatQuick OnGenData(TDChatQuick data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "words", 1 }
		};
	}
}
