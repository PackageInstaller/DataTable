using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetBreed
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetBreedTable, TDPetBreed, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> rule => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetBreedTable, TDPetBreed, int>.GetInstance().GetVString(rowOffset, 1));

	public int weight => TDBaseTable<TDPetBreedTable, TDPetBreed, int>.GetInstance().GetInt(rowOffset, 2);

	public int result => TDBaseTable<TDPetBreedTable, TDPetBreed, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDPetBreed left, TDPetBreed right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetBreed left, TDPetBreed right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetBreed? left, TDPetBreed? right)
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

	public static bool operator !=(TDPetBreed? left, TDPetBreed? right)
	{
		return !(left == right);
	}
}
