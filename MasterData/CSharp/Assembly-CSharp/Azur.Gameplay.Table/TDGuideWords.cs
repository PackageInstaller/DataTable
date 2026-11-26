using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGuideWords
{
	public int rowOffset;

	public int id => TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetInt(rowOffset, 0);

	public string title => TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString titleVStr => TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetVString(rowOffset, 1);

	public string[] talkIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString words => Singleton<TableMgr>.Instance.GetLangStr("guide_words", TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString mWords => Singleton<TableMgr>.Instance.GetLangStr("guide_words", TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString cWords => Singleton<TableMgr>.Instance.GetLangStr("guide_words", TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDGuideWords left, TDGuideWords right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGuideWords left, TDGuideWords right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGuideWords? left, TDGuideWords? right)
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

	public static bool operator !=(TDGuideWords? left, TDGuideWords? right)
	{
		return !(left == right);
	}
}
