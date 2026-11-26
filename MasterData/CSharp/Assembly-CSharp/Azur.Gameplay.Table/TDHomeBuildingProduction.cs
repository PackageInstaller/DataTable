using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeBuildingProduction
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetInt(rowOffset, 1);

	public int groupId => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> tab => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetVString(rowOffset, 3));

	public int productionQueueNum => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> petSize => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetVString(rowOffset, 5));

	public int petHomeAttribute => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> laborType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetVString(rowOffset, 7));

	public int productListype => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetInt(rowOffset, 8);

	public bool reduceSatietyScoreBefore => TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance().GetBool(rowOffset, 9);

	public static bool operator ==(TDHomeBuildingProduction left, TDHomeBuildingProduction right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeBuildingProduction left, TDHomeBuildingProduction right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeBuildingProduction? left, TDHomeBuildingProduction? right)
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

	public static bool operator !=(TDHomeBuildingProduction? left, TDHomeBuildingProduction? right)
	{
		return !(left == right);
	}
}
