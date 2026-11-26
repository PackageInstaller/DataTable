using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWordsNarration
{
	public int rowOffset;

	public int id => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString content => Singleton<TableMgr>.Instance.GetLangStr("words_narration", TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetVString(rowOffset, 2));

	public float duration => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetFloat(rowOffset, 3);

	public float fadeInTime => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetFloat(rowOffset, 4);

	public float fadeOutTime => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetFloat(rowOffset, 5);

	public float writerInterval => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetFloat(rowOffset, 6);

	public int canSkip => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetInt(rowOffset, 7);

	public int canClick => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetInt(rowOffset, 8);

	public int disableInteract => TDBaseTable<TDWordsNarrationTable, TDWordsNarration, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDWordsNarration left, TDWordsNarration right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWordsNarration left, TDWordsNarration right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWordsNarration? left, TDWordsNarration? right)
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

	public static bool operator !=(TDWordsNarration? left, TDWordsNarration? right)
	{
		return !(left == right);
	}
}
