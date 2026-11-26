using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatIsolateLangueTable : TDBaseTable<TDChatIsolateLangueTable, TDChatIsolateLangue, int>
{
	protected override string tableName => "chat_isolate_langue";

	protected override string fingerprint => "aa35fea5499686909b79d7c5c08cb745";

	protected override TDChatIsolateLangue OnGenData(TDChatIsolateLangue data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "isOpen", 1 },
			{ "isolateLangue", 2 }
		};
	}
}
