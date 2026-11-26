using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingCollectionType
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_building_collection_type", TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> workMax => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDHomeBuildingCollectionType left, TDHomeBuildingCollectionType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingCollectionType left, TDHomeBuildingCollectionType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingCollectionType? left, TDHomeBuildingCollectionType? right)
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

	public static bool operator !=(TDHomeBuildingCollectionType? left, TDHomeBuildingCollectionType? right)
	{
		return !(left == right);
	}
}
