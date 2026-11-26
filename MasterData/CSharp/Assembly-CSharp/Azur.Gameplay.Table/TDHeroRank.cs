using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHeroRank
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetInt(rowOffset, 1);

	public int rank => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> rankBreakthroughItem => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetVString(rowOffset, 3));

	public int rankBreakthroughCoin => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetInt(rowOffset, 4);

	public string condition => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString conditionVStr => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetVString(rowOffset, 5);

	public int rankLevelLimit => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetInt(rowOffset, 6);

	public string attribute => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString attributeVStr => TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetVString(rowOffset, 7);

	public List<int> skill => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHeroRankTable, TDHeroRank, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDHeroRank left, TDHeroRank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeroRank left, TDHeroRank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeroRank? left, TDHeroRank? right)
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

	public static bool operator !=(TDHeroRank? left, TDHeroRank? right)
	{
		return !(left == right);
	}
}
