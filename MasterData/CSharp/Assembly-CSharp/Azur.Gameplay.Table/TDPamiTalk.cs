using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPamiTalk
{
	public int rowOffset;

	public int id => TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetInt(rowOffset, 1);

	public int order => TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetInt(rowOffset, 2);

	public int weight => TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetInt(rowOffset, 3);

	public int startTime => TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetInt(rowOffset, 4);

	public int endTime => TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("pami_talk", TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("pami_talk", TDBaseTable<TDPamiTalkTable, TDPamiTalk, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDPamiTalk left, TDPamiTalk right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPamiTalk left, TDPamiTalk right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPamiTalk? left, TDPamiTalk? right)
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

	public static bool operator !=(TDPamiTalk? left, TDPamiTalk? right)
	{
		return !(left == right);
	}
}
