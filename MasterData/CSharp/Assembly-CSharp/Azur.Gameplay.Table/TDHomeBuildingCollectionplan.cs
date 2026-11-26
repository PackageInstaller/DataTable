using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingCollectionplan
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupId => TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building_collectionplan", TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> products => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetVString(rowOffset, 4));

	public int buildingObject => TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] buildingbackground => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDHomeBuildingCollectionplan left, TDHomeBuildingCollectionplan right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingCollectionplan left, TDHomeBuildingCollectionplan right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingCollectionplan? left, TDHomeBuildingCollectionplan? right)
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

	public static bool operator !=(TDHomeBuildingCollectionplan? left, TDHomeBuildingCollectionplan? right)
	{
		return !(left == right);
	}
}
