using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPamiLetterReply
{
	public int rowOffset;

	public int id => TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString choiceTitle => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_reply", TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString recipient => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_reply", TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_reply", TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString sign => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_reply", TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetVString(rowOffset, 6));

	public int textId => TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDPamiLetterReply left, TDPamiLetterReply right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPamiLetterReply left, TDPamiLetterReply right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPamiLetterReply? left, TDPamiLetterReply? right)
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

	public static bool operator !=(TDPamiLetterReply? left, TDPamiLetterReply? right)
	{
		return !(left == right);
	}
}
