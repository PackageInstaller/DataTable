using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPamiLetterText
{
	public int rowOffset;

	public int id => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetInt(rowOffset, 0);

	public int letterId => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString recipient => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_text", TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_text", TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString sign => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_text", TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 4));

	public string reward => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardVStr => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 5);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 6));

	public string voice => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString voiceVStr => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 7);

	public int time => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetInt(rowOffset, 8);

	public int jumpId => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetInt(rowOffset, 9);

	public LangString jumpText => Singleton<TableMgr>.Instance.GetLangStr("pami_letter_text", TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetVString(rowOffset, 10));

	public int teamId => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetInt(rowOffset, 11);

	public int isEnd => TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetInstance().GetInt(rowOffset, 12);

	public List<List<int>> GetRewardList()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(rewardVStr);
	}

	public static bool operator ==(TDPamiLetterText left, TDPamiLetterText right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPamiLetterText left, TDPamiLetterText right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPamiLetterText? left, TDPamiLetterText? right)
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

	public static bool operator !=(TDPamiLetterText? left, TDPamiLetterText? right)
	{
		return !(left == right);
	}
}
