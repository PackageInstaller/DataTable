using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTalentRank
{
	public int rowOffset;

	public int id => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetInt(rowOffset, 1);

	public int rank => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> rankBreakthroughItem => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> rankBreakthroughCoin => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetVString(rowOffset, 4));

	public int rankLevelLimit => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetInt(rowOffset, 5);

	public string attribute => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString attributeVStr => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetVString(rowOffset, 6);

	public string condition => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString conditionVStr => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetVString(rowOffset, 7);

	public bool isVisible => TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance().GetBool(rowOffset, 8);

	public static bool operator ==(TDTalentRank left, TDTalentRank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTalentRank left, TDTalentRank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTalentRank? left, TDTalentRank? right)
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

	public static bool operator !=(TDTalentRank? left, TDTalentRank? right)
	{
		return !(left == right);
	}
}
