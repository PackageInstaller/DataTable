using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MotseTheoryDataContainerBase : IMotseTheoryDataContainerBase
{
	protected MotseTheoryDataSectionBase m_dsBase;

	public int _0024rcE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).Complete2ScenarioId;
		}
		return 0;
	}

	public void _0024RcE(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).Complete2ScenarioId = _1;
		m_dsBase._0024uGd();
	}

	public int _0024scE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).GotHighestScore;
		}
		return 0;
	}

	public void _0024ScE(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).GotHighestScore = _1;
		m_dsBase._0024uGd();
	}

	public int _0024tcE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).DailyChallengeTimes;
		}
		return 0;
	}

	public void _0024TcE(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).DailyChallengeTimes = _1;
		m_dsBase._0024uGd();
	}

	public HashSet<int> _0024ucE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).ReceivedRewardIds;
		}
		return null;
	}

	public void _0024UcE(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).ReceivedRewardIds.Add(_1);
		m_dsBase._0024uGd();
	}

	public void _0024vcE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.get_Item(_1).ReceivedRewardIds.Clear();
			m_dsBase._0024uGd();
		}
	}

	public HashSet<int> _0024VcE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).ReceivedMissionScoreRewardIds;
		}
		return null;
	}

	public void _0024wcE(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).ReceivedMissionScoreRewardIds.Add(_1);
		m_dsBase._0024uGd();
	}

	public void _0024WcE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.get_Item(_1).ReceivedMissionScoreRewardIds.Clear();
			m_dsBase._0024uGd();
		}
	}

	public Dictionary<int, MotseTheoryUnit> _0024xcE()
	{
		return m_dsBase.m_motseInfos;
	}

	public void _0024XcE(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).MissionScores += _1;
		m_dsBase._0024uGd();
	}

	public int _0024ycE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).MissionScores;
		}
		return 0;
	}

	public void _0024YcE(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.Remove(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024etc(MotseTheoryDataSectionBase _1)
	{
		m_dsBase = _1;
	}
}
