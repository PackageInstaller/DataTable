using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BossChallengeDataSectionBase : DataSection
{
	protected HashSet<int> m_clearedLevelIds = new HashSet<int>();

	protected Dictionary<int, BossChallengeEntryInfo> m_entryInfos = new Dictionary<int, BossChallengeEntryInfo>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_BossChallenge;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_clearedLevelIds.Clear();
		m_entryInfos.Clear();
	}

	public BossChallengeEntryInfo _0024dqc(int _1)
	{
		if (m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024Dqc(BossChallengeEntryInfo _1)
	{
		m_entryInfos.Add(_1.EntryId, _1);
		_0024scd();
	}

	public int _0024eqc(int _1)
	{
		if (m_entryInfos.TryGetValue(_1, out var value))
		{
			return value.HistoryMaxScore;
		}
		return 0;
	}

	public bool _0024Eqc(int _1)
	{
		return !m_clearedLevelIds.Contains(_1);
	}

	public void _0024fqc(int _1)
	{
		if (m_clearedLevelIds.Add(_1))
		{
			_0024scd(_1: false);
		}
	}
}
