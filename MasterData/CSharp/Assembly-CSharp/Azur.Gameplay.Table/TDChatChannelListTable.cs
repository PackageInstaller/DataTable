using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatChannelListTable : TDBaseTable<TDChatChannelListTable, TDChatChannelList, int>
{
	protected override string tableName => "chat_channel_list";

	protected override string fingerprint => "b77b4f940fcda371fc59d454127a4228";

	protected override TDChatChannelList OnGenData(TDChatChannelList data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "systemId", 2 },
			{ "show", 3 }
		};
	}
}
