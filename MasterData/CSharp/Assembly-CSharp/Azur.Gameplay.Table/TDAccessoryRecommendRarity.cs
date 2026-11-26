using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAccessoryRecommendRarity
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryRecommendRarityTable, TDAccessoryRecommendRarity, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> player_lv => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryRecommendRarityTable, TDAccessoryRecommendRarity, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> recommend_rarity => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryRecommendRarityTable, TDAccessoryRecommendRarity, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDAccessoryRecommendRarity left, TDAccessoryRecommendRarity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryRecommendRarity left, TDAccessoryRecommendRarity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryRecommendRarity? left, TDAccessoryRecommendRarity? right)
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

	public static bool operator !=(TDAccessoryRecommendRarity? left, TDAccessoryRecommendRarity? right)
	{
		return !(left == right);
	}
}
