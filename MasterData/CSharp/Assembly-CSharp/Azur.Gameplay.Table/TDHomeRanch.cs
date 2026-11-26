using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeRanch
{
	public int rowOffset;

	public int level => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetInt(rowOffset, 0);

	public string upgradeCondition => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString upgradeConditionVStr => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetVString(rowOffset, 1);

	public string cost => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString costVStr => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetVString(rowOffset, 2);

	public int petLimit => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetInt(rowOffset, 3);

	public int petProductLimit => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetInt(rowOffset, 4);

	public int storageLimit => TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetInt(rowOffset, 5);

	public List<LangString> upgradeDesc => Singleton<TableMgr>.Instance.GetListLangStr("home_ranch", TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDHomeRanch left, TDHomeRanch right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeRanch left, TDHomeRanch right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeRanch? left, TDHomeRanch? right)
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

	public static bool operator !=(TDHomeRanch? left, TDHomeRanch? right)
	{
		return !(left == right);
	}
}
