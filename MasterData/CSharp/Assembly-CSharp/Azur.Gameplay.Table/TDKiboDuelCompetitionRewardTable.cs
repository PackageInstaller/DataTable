using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDKiboDuelCompetitionRewardTable : TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>
{
	private Dictionary<int, int> m_ids;

	protected override string tableName => "kibo_duel_competition_reward";

	protected override string fingerprint => "ea38e497d086671afd8781f3be0757b6";

	protected override void ClearExtend()
	{
		m_ids?.Clear();
		m_ids = null;
	}

	private void _TryInit()
	{
		if (m_ids != null)
		{
			return;
		}
		EnsureDataParsed();
		m_ids = new Dictionary<int, int>();
		int num = 0;
		foreach (KeyValuePair<int, TDKiboDuelCompetitionReward> item in TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance())
		{
			int key = item.Key;
			m_ids.TryAdd(num, key);
			num++;
		}
	}

	public static int GetId(int index)
	{
		TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().m_ids.GetValueOrDefault(index, 0);
	}

	public static int GetCount()
	{
		TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance()._TryInit();
		return TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetInstance().m_ids.Count;
	}

	protected override TDKiboDuelCompetitionReward OnGenData(TDKiboDuelCompetitionReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "ID", 0 },
			{ "name", 1 },
			{ "numIcon", 2 },
			{ "condition", 3 },
			{ "reward", 4 }
		};
	}
}
