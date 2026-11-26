using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelChapter
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString type => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_chapter", TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetVString(rowOffset, 1));

	public int mode => TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetInt(rowOffset, 2);

	public int index => TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetInt(rowOffset, 3);

	public string condition => TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString conditionVStr => TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetVString(rowOffset, 4);

	public List<int> kiboDuelGroupId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDKiboDuelChapter left, TDKiboDuelChapter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelChapter left, TDKiboDuelChapter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelChapter? left, TDKiboDuelChapter? right)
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

	public static bool operator !=(TDKiboDuelChapter? left, TDKiboDuelChapter? right)
	{
		return !(left == right);
	}
}
