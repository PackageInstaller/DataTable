using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetBuilding
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetBuildingTable, TDPetBuilding, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> condition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDPetBuildingTable, TDPetBuilding, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> petFunction => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetBuildingTable, TDPetBuilding, int>.GetInstance().GetVString(rowOffset, 2));

	public List<float> para => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDPetBuildingTable, TDPetBuilding, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDPetBuilding left, TDPetBuilding right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetBuilding left, TDPetBuilding right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetBuilding? left, TDPetBuilding? right)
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

	public static bool operator !=(TDPetBuilding? left, TDPetBuilding? right)
	{
		return !(left == right);
	}
}
