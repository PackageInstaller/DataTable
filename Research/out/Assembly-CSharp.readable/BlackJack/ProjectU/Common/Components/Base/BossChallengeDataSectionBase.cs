using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BossChallengeDataSectionBase : DataSection
{
	protected HashSet<int> m_clearedLevelIds = new HashSet<int>();

	protected Dictionary<int, BossChallengeEntryInfo> m_entryInfos = new Dictionary<int, BossChallengeEntryInfo>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_BossChallenge;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_clearedLevelIds.Clear();
		m_entryInfos.Clear();
	}

	public BossChallengeEntryInfo _0024tvc(int p1)
	{
		if (m_entryInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024Tvc(BossChallengeEntryInfo p1)
	{
		m_entryInfos.Add(p1.EntryId, p1);
		_0024wHd();
	}

	public int _0024uvc(int p1)
	{
		if (m_entryInfos.TryGetValue(p1, out var value))
		{
			return value.HistoryMaxScore;
		}
		return 0;
	}

	public bool _0024Uvc(int p1)
	{
		return !m_clearedLevelIds.Contains(p1);
	}

	public void _0024vvc(int p1)
	{
		if (m_clearedLevelIds.Add(p1))
		{
			_0024wHd(p1: false);
		}
	}
}
