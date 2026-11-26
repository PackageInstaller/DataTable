using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelCompetitionRankTable : TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>
{
	private Dictionary<int, int> m_rankPointsStart;

	private Dictionary<int, int> m_rankPointsEnd;

	private Dictionary<int, int> m_rankToRewardRank;

	private Dictionary<int, int> m_ids;

	protected override string tableName => "kibo_duel_competition_rank";

	protected override string fingerprint => "c08dc4b477c5cd5e6366c83110ed93c0";

	protected override void ClearExtend()
	{
		m_rankPointsStart?.Clear();
		m_rankPointsStart = null;
		m_rankPointsEnd?.Clear();
		m_rankPointsEnd = null;
		m_rankToRewardRank?.Clear();
		m_rankToRewardRank = null;
		m_ids?.Clear();
		m_ids = null;
	}

	private void _TryInit()
	{
		if (m_rankPointsStart != null || m_rankPointsEnd != null || m_rankToRewardRank != null)
		{
			return;
		}
		EnsureDataParsed();
		m_rankPointsStart = new Dictionary<int, int>();
		m_rankPointsEnd = new Dictionary<int, int>();
		m_rankToRewardRank = new Dictionary<int, int>();
		m_ids = new Dictionary<int, int>();
		int num = 0;
		int value = 0;
		foreach (KeyValuePair<int, TDKiboDuelCompetitionRank> item in TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance())
		{
			_ = item.Value;
			int key = item.Key;
			if (key == 1)
			{
				value = item.Value.levlUpExp;
				continue;
			}
			m_rankPointsStart.TryAdd(key - 1, value);
			m_ids.TryAdd(num, key - 1);
			num++;
			m_rankPointsEnd.TryAdd(key - 1, item.Value.levlUpExp - 1);
			value = item.Value.levlUpExp;
		}
		m_rankPointsStart.TryAdd(num + 1, value);
		m_rankPointsEnd.TryAdd(num + 1, value);
		m_ids.TryAdd(num, num + 1);
		int num2 = 0;
		foreach (KeyValuePair<int, TDKiboDuelCompetitionRank> item2 in TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance())
		{
			_ = item2.Value;
			int key2 = item2.Key;
			int id = TDKiboDuelCompetitionRewardTable.GetId(num2);
			int id2 = TDKiboDuelCompetitionRewardTable.GetId(num2 + 1);
			if (id2 == 0)
			{
				m_rankToRewardRank.TryAdd(key2, id);
				break;
			}
			string[] array = TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(id2).condition.Split('|');
			List<int> list = new List<int>(array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(int.Parse(array[i]));
			}
			if (key2 < list.get_Item(1))
			{
				m_rankToRewardRank.TryAdd(key2, id);
				continue;
			}
			m_rankToRewardRank.TryAdd(key2, id2);
			num2++;
		}
	}

	public static int GetRankStartScore(int rank)
	{
		TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().m_rankPointsStart.GetValueOrDefault(rank, 0);
	}

	public static int GetRankEndScore(int rank)
	{
		TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().m_rankPointsEnd.GetValueOrDefault(rank, 0);
	}

	public static int GetRewardRank(int rank)
	{
		TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().m_rankToRewardRank.GetValueOrDefault(rank, 1);
	}

	public static int GetId(int index)
	{
		TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().m_ids.GetValueOrDefault(index, 0);
	}

	public static int GetCount()
	{
		TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRankTable, TDKiboDuelCompetitionRank, int>.GetInstance().m_ids.Count;
	}

	protected override TDKiboDuelCompetitionRank OnGenData(TDKiboDuelCompetitionRank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "ID", 0 },
			{ "name", 1 },
			{ "levlUpExp", 2 },
			{ "vModulus", 3 },
			{ "fModulus", 4 },
			{ "fluxNum", 5 },
			{ "rankReset", 6 },
			{ "rankTip", 7 },
			{ "rankTipIcon", 8 },
			{ "numIcon", 9 },
			{ "icon", 10 }
		};
	}
}
