using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskUnused
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 1);

	public int tabType => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlockcondition => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockconditionVStr => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 3);

	public int filter => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 4);

	public int autoAccept => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 5);

	public int newShow => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 6);

	public int canRepeat => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("task_unused", TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task_unused", TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 9));

	public string taskReward => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString taskRewardVStr => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 10);

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 11));

	public int worldShow => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 12);

	public int mapShow => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 13);

	public int levelParameter => TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetInt(rowOffset, 14);

	public List<List<int>> difficultIndex => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTaskUnusedTable, TDTaskUnused, int>.GetInstance().GetVString(rowOffset, 15));

	public static bool operator ==(TDTaskUnused left, TDTaskUnused right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskUnused left, TDTaskUnused right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskUnused? left, TDTaskUnused? right)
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

	public static bool operator !=(TDTaskUnused? left, TDTaskUnused? right)
	{
		return !(left == right);
	}
}
