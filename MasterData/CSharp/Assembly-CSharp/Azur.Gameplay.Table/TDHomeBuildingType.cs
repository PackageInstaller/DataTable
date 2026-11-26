using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingType
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString typeName => Singleton<TableMgr>.Instance.GetLangStr("home_building_type", TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetInstance().GetVString(rowOffset, 1));

	public int homeManageTab => TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetInstance().GetInt(rowOffset, 2);

	public string typeIcon => TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString typeIconVStr => TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetInstance().GetVString(rowOffset, 3);

	public LangString labordesc => Singleton<TableMgr>.Instance.GetLangStr("home_building_type", TDBaseTable<TDHomeBuildingTypeTable, TDHomeBuildingType, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDHomeBuildingType left, TDHomeBuildingType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingType left, TDHomeBuildingType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingType? left, TDHomeBuildingType? right)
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

	public static bool operator !=(TDHomeBuildingType? left, TDHomeBuildingType? right)
	{
		return !(left == right);
	}
}
