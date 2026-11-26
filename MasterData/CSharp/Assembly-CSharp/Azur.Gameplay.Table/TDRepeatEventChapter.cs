using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRepeatEventChapter
{
	public int rowOffset;

	public int id => TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetInt(rowOffset, 0);

	public int group => TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetInt(rowOffset, 1);

	public int sort => TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("repeat_event_chapter", TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetVString(rowOffset, 3));

	public int levelGroup => TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetInt(rowOffset, 4);

	public int preLevel => TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetInt(rowOffset, 5);

	public int preLevelDiff => TDBaseTable<TDRepeatEventChapterTable, TDRepeatEventChapter, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDRepeatEventChapter left, TDRepeatEventChapter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRepeatEventChapter left, TDRepeatEventChapter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRepeatEventChapter? left, TDRepeatEventChapter? right)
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

	public static bool operator !=(TDRepeatEventChapter? left, TDRepeatEventChapter? right)
	{
		return !(left == right);
	}
}
