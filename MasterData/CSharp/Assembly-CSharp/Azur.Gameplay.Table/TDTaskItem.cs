using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("task_item", TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("task_item", TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("task_item", TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetVString(rowOffset, 4));

	public int rarity => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 5);

	public int inBag => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 6);

	public List<LangString> tag => Singleton<TableMgr>.Instance.GetListLangStr("task_item", TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetVString(rowOffset, 7));

	public int maxNum => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 8);

	public int stackNum => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 9);

	public int existType => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 10);

	public int existNum => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 11);

	public int useType => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 12);

	public int bagType => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 13);

	public int canUse => TDBaseTable<TDTaskItemTable, TDTaskItem, int>.GetInstance().GetInt(rowOffset, 14);

	public static bool operator ==(TDTaskItem left, TDTaskItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskItem left, TDTaskItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskItem? left, TDTaskItem? right)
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

	public static bool operator !=(TDTaskItem? left, TDTaskItem? right)
	{
		return !(left == right);
	}
}
