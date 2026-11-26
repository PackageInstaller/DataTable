using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatChannelList
{
	public int rowOffset;

	public int id => TDBaseTable<TDChatChannelListTable, TDChatChannelList, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("chat_channel_list", TDBaseTable<TDChatChannelListTable, TDChatChannelList, int>.GetInstance().GetVString(rowOffset, 1));

	public int systemId => TDBaseTable<TDChatChannelListTable, TDChatChannelList, int>.GetInstance().GetInt(rowOffset, 2);

	public int show => TDBaseTable<TDChatChannelListTable, TDChatChannelList, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDChatChannelList left, TDChatChannelList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatChannelList left, TDChatChannelList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatChannelList? left, TDChatChannelList? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDChatChannelList? left, TDChatChannelList? right)
	{
		return !(left == right);
	}
}
