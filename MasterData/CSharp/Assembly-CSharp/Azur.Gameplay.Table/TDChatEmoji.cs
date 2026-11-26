using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatEmoji
{
	public int rowOffset;

	public int id => TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetInt(rowOffset, 1);

	public int frame => TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] resource => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("chat_emoji", TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> resourceParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 6));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("chat_emoji", TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 7));

	public int isDefault => TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetInt(rowOffset, 8);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("chat_emoji", TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("chat_emoji", TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetVString(rowOffset, 11));

	public int rarity => TDBaseTable<TDChatEmojiTable, TDChatEmoji, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(22, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(22, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDChatEmoji left, TDChatEmoji right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatEmoji left, TDChatEmoji right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatEmoji? left, TDChatEmoji? right)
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

	public static bool operator !=(TDChatEmoji? left, TDChatEmoji? right)
	{
		return !(left == right);
	}
}
