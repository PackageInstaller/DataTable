using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSystemUnlockUnused
{
	public int rowOffset;

	public int id => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("system_unlock_unused", TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 1));

	public string unlockCondi => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString unlockCondiVStr => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 2);

	public int homeUnlock => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString lockTips => Singleton<TableMgr>.Instance.GetLangStr("system_unlock_unused", TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 4));

	public LangString gmCloseTips => Singleton<TableMgr>.Instance.GetLangStr("system_unlock_unused", TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 5));

	public string unlockTips => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString unlockTipsVStr => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 6);

	public int buttonShow => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<int>> targetParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 9));

	public int dungeon => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> resourceBar => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetVString(rowOffset, 11));

	public int upOneLevel => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 12);

	public int param => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 13);

	public int filterConfig => TDBaseTable<TDSystemUnlockUnusedTable, TDSystemUnlockUnused, int>.GetInstance().GetInt(rowOffset, 14);

	public static bool operator ==(TDSystemUnlockUnused left, TDSystemUnlockUnused right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSystemUnlockUnused left, TDSystemUnlockUnused right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSystemUnlockUnused? left, TDSystemUnlockUnused? right)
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

	public static bool operator !=(TDSystemUnlockUnused? left, TDSystemUnlockUnused? right)
	{
		return !(left == right);
	}
}
