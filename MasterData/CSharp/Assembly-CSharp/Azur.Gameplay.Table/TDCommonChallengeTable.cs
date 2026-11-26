using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonChallengeTable : TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>
{
	private bool m_InitData;

	private Dictionary<int, List<int>> m_GroupChallengeKeyDict = new Dictionary<int, List<int>>();

	protected override string tableName => "common_challenge";

	protected override string fingerprint => "9f6c2f42bcfa6d44fae8d29dda6f2e00";

	protected override void ClearExtend()
	{
		m_GroupChallengeKeyDict.Clear();
		m_InitData = false;
	}

	public static IReadOnlyList<int> GetChallengeKeyList(int group)
	{
		TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().TryInit();
		return TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance().m_GroupChallengeKeyDict.GetValueOrDefault(group);
	}

	public void TryInit()
	{
		if (m_InitData)
		{
			return;
		}
		m_InitData = true;
		foreach (KeyValuePair<int, TDCommonChallenge> item in TDBaseTable<TDCommonChallengeTable, TDCommonChallenge, int>.GetInstance())
		{
			TDCommonChallenge value = item.Value;
			int id = value.id;
			int key = value.group;
			if (!m_GroupChallengeKeyDict.TryGetValue(key, out var value2))
			{
				value2 = new List<int>();
				m_GroupChallengeKeyDict.Add(key, value2);
			}
			if (!value2.Contains(id))
			{
				value2.Add(id);
			}
		}
	}

	protected override TDCommonChallenge OnGenData(TDCommonChallenge data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "type", 2 },
			{ "condition", 3 },
			{ "frontChallenge", 4 },
			{ "challengeCondition", 5 },
			{ "desc", 6 },
			{ "isSatisfy", 7 }
		};
	}
}
