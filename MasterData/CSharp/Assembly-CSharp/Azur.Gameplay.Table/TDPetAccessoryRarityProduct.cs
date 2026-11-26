using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetAccessoryRarityProduct
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetAccessoryRarityProductTable, TDPetAccessoryRarityProduct, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> laborScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPetAccessoryRarityProductTable, TDPetAccessoryRarityProduct, int>.GetInstance().GetVString(rowOffset, 1));

	public Dictionary<int, int> rarity_all => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDPetAccessoryRarityProductTable, TDPetAccessoryRarityProduct, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDPetAccessoryRarityProduct left, TDPetAccessoryRarityProduct right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetAccessoryRarityProduct left, TDPetAccessoryRarityProduct right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetAccessoryRarityProduct? left, TDPetAccessoryRarityProduct? right)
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

	public static bool operator !=(TDPetAccessoryRarityProduct? left, TDPetAccessoryRarityProduct? right)
	{
		return !(left == right);
	}
}
