using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingNum
{
	public int rowOffset;

	public List<List<int>> UnlockCondition => unlockCondition;

	public int id => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> unlockCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetVString(rowOffset, 2));

	public bool isFirst => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetBool(rowOffset, 3);

	public int addNum => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("home_building_num", TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetVString(rowOffset, 5));

	public bool isShowInHomeLevel => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetBool(rowOffset, 6);

	public string _note => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString _noteVStr => TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDHomeBuildingNum left, TDHomeBuildingNum right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingNum left, TDHomeBuildingNum right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingNum? left, TDHomeBuildingNum? right)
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

	public static bool operator !=(TDHomeBuildingNum? left, TDHomeBuildingNum? right)
	{
		return !(left == right);
	}
}
