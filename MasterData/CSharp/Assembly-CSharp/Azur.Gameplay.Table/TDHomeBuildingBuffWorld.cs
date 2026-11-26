using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingBuffWorld
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetInt(rowOffset, 0);

	public int level => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupId => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building_buff_world", TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> buffCondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 4));

	public int buffConditionLogic => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetInt(rowOffset, 5);

	public List<List<int>> buffParams => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> buffId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 7));

	public List<LangString> upgradeDesc => Singleton<TableMgr>.Instance.GetListLangStr("home_building_buff_world", TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 8));

	public string upgradeCondition => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString upgradeConditionVStr => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 9);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 10));

	public string material => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 11).value;

	public VString materialVStr => TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().GetVString(rowOffset, 11);

	public static bool operator ==(TDHomeBuildingBuffWorld left, TDHomeBuildingBuffWorld right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingBuffWorld left, TDHomeBuildingBuffWorld right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingBuffWorld? left, TDHomeBuildingBuffWorld? right)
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

	public static bool operator !=(TDHomeBuildingBuffWorld? left, TDHomeBuildingBuffWorld? right)
	{
		return !(left == right);
	}
}
