using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDActivity
{
	public int rowOffset;

	public int id => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupOrder => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 2);

	public int reward => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("activity", TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetVString(rowOffset, 4));

	public int para => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 5);

	public int system => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> unlockCondition => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetVString(rowOffset, 7));

	public int systemJump => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 8);

	public string finishCondition => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString finishConditionVStr => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetVString(rowOffset, 9);

	public int taskType => TDBaseTable<TDActivityTable, TDActivity, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDActivity left, TDActivity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDActivity left, TDActivity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDActivity? left, TDActivity? right)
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

	public static bool operator !=(TDActivity? left, TDActivity? right)
	{
		return !(left == right);
	}
}
