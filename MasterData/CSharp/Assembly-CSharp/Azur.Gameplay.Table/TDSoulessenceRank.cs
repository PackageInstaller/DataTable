using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSoulessenceRank
{
	private Dictionary<int, float> m_RankUpAttributeCache;

	public int rowOffset;

	public int id => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetInt(rowOffset, 0);

	public int relatedId => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetInt(rowOffset, 1);

	public int rank => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> rankUpItem => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 3));

	public int rankUpCoin => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetInt(rowOffset, 4);

	public string condition => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString conditionVStr => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 5);

	public int rankLevelLimit => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetInt(rowOffset, 6);

	public string rankUpAttribute => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString rankUpAttributeVStr => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 7);

	public string rankUpAttributeAll => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString rankUpAttributeAllVStr => TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().GetVString(rowOffset, 8);

	public Dictionary<int, float> GetRankUpAttribute()
	{
		if (m_RankUpAttributeCache != null)
		{
			return m_RankUpAttributeCache;
		}
		m_RankUpAttributeCache = new Dictionary<int, float>();
		rankUpAttribute.ToDict(ref m_RankUpAttributeCache);
		return m_RankUpAttributeCache;
	}

	public void Reset()
	{
	}

	public static bool operator ==(TDSoulessenceRank left, TDSoulessenceRank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoulessenceRank left, TDSoulessenceRank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoulessenceRank? left, TDSoulessenceRank? right)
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

	public static bool operator !=(TDSoulessenceRank? left, TDSoulessenceRank? right)
	{
		return !(left == right);
	}
}
