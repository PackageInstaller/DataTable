using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatEmojiGroup
{
	public int rowOffset;

	public int groupId => TDBaseTable<TDChatEmojiGroupTable, TDChatEmojiGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatEmojiGroupTable, TDChatEmojiGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("chat_emoji_group", TDBaseTable<TDChatEmojiGroupTable, TDChatEmojiGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDChatEmojiGroup left, TDChatEmojiGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatEmojiGroup left, TDChatEmojiGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatEmojiGroup? left, TDChatEmojiGroup? right)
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

	public static bool operator !=(TDChatEmojiGroup? left, TDChatEmojiGroup? right)
	{
		return !(left == right);
	}
}
