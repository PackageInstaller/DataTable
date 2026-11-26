using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoulessenceRankTable : TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>
{
	private static Dictionary<int, List<TDSoulessenceRank>> m_RankDict = new Dictionary<int, List<TDSoulessenceRank>>();

	protected override string tableName => "soulessence_rank";

	protected override string fingerprint => "37dd9a2238e91ee3bd9777991ff55286";

	protected override void ClearExtend()
	{
		m_RankDict.Clear();
	}

	public static List<TDSoulessenceRank> GetChildren(int relatedId)
	{
		TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().EnsureDataParsed();
		if (m_RankDict.TryGetValue(relatedId, out var value) && value != null)
		{
			return value;
		}
		return new List<TDSoulessenceRank>(0);
	}

	public static Dictionary<int, float> GetRankUpAttributeAll(int soulessenceId, int rank)
	{
		TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().EnsureDataParsed();
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		if (!m_RankDict.TryGetValue(soulessenceId, out var value) || value == null)
		{
			return dictionary;
		}
		for (int i = 0; i < value.Count; i++)
		{
			TDSoulessenceRank tDSoulessenceRank = value.get_Item(i);
			if (tDSoulessenceRank.rank != rank)
			{
				continue;
			}
			string rankUpAttributeAll = tDSoulessenceRank.rankUpAttributeAll;
			if (string.IsNullOrEmpty(rankUpAttributeAll))
			{
				return dictionary;
			}
			string[] array = rankUpAttributeAll.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split('#');
				if (array2 != null && array2.Length >= 2 && int.TryParse(array2[0], out var result) && float.TryParse(array2[1], out var result2))
				{
					dictionary.set_Item(result, result2);
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	public static TDSoulessenceRank GetRankUpTableDataByIdAndRank(int soulessenceId, int rank)
	{
		TDBaseTable<TDSoulessenceRankTable, TDSoulessenceRank, int>.GetInstance().EnsureDataParsed();
		if (!m_RankDict.TryGetValue(soulessenceId, out var value) || value == null)
		{
			return default;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).rank == rank)
			{
				return value.get_Item(i);
			}
		}
		return default;
	}

	protected override void CompleteRowAdd(TDSoulessenceRank tdData)
	{
		int relatedId = tdData.relatedId;
		if (m_RankDict.TryGetValue(relatedId, out var value))
		{
			value.Add(tdData);
			return;
		}
		m_RankDict.Add(relatedId, new List<TDSoulessenceRank> { tdData });
	}

	protected override TDSoulessenceRank OnGenData(TDSoulessenceRank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "relatedId", 1 },
			{ "rank", 2 },
			{ "rankUpItem", 3 },
			{ "rankUpCoin", 4 },
			{ "condition", 5 },
			{ "rankLevelLimit", 6 },
			{ "rankUpAttribute", 7 },
			{ "rankUpAttributeAll", 8 }
		};
	}
}
