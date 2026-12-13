using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MotseTheoryDataContainerBase : IMotseTheoryDataContainerBase
{
	protected MotseTheoryDataSectionBase m_dsBase;

	public int _0024IVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).Complete2ScenarioId;
		}
		return 0;
	}

	public void _0024jVe(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).Complete2ScenarioId = _1;
		m_dsBase._0024scd();
	}

	public int _0024JVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).GotHighestScore;
		}
		return 0;
	}

	public void _0024kVe(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).GotHighestScore = _1;
		m_dsBase._0024scd();
	}

	public int _0024KVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).DailyChallengeTimes;
		}
		return 0;
	}

	public void _0024lVe(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).DailyChallengeTimes = _1;
		m_dsBase._0024scd();
	}

	public HashSet<int> _0024LVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).ReceivedRewardIds;
		}
		return null;
	}

	public void _0024mVe(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).ReceivedRewardIds.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024MVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.get_Item(_1).ReceivedRewardIds.Clear();
			m_dsBase._0024scd();
		}
	}

	public HashSet<int> _0024nVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).ReceivedMissionScoreRewardIds;
		}
		return null;
	}

	public void _0024NVe(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).ReceivedMissionScoreRewardIds.Add(_1);
		m_dsBase._0024scd();
	}

	public void _0024oVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.get_Item(_1).ReceivedMissionScoreRewardIds.Clear();
			m_dsBase._0024scd();
		}
	}

	public Dictionary<int, MotseTheoryUnit> _0024OVe()
	{
		return m_dsBase.m_motseInfos;
	}

	public void _0024pVe(int _1, int _1)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.set_Item(_1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(_1).Id = _1;
		}
		m_dsBase.m_motseInfos.get_Item(_1).MissionScores += _1;
		m_dsBase._0024scd();
	}

	public int _0024PVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			return m_dsBase.m_motseInfos.get_Item(_1).MissionScores;
		}
		return 0;
	}

	public void _0024qVe(int _1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(_1))
		{
			m_dsBase.m_motseInfos.Remove(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024kpc(MotseTheoryDataSectionBase _1)
	{
		m_dsBase = _1;
	}
}
