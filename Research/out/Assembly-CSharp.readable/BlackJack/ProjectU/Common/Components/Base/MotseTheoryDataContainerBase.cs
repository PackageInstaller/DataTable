using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MotseTheoryDataContainerBase : IMotseTheoryDataContainerBase
{
	protected MotseTheoryDataSectionBase m_dsBase;

	public int _0024HDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			return m_dsBase.m_motseInfos.get_Item(p1).Complete2ScenarioId;
		}
		return 0;
	}

	public void _0024iDE(int p1, int p2)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.set_Item(p1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(p1).Id = p1;
		}
		m_dsBase.m_motseInfos.get_Item(p1).Complete2ScenarioId = p2;
		m_dsBase._0024wHd();
	}

	public int _0024IDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			return m_dsBase.m_motseInfos.get_Item(p1).GotHighestScore;
		}
		return 0;
	}

	public void _0024jDE(int p1, int p2)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.set_Item(p1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(p1).Id = p1;
		}
		m_dsBase.m_motseInfos.get_Item(p1).GotHighestScore = p2;
		m_dsBase._0024wHd();
	}

	public int _0024JDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			return m_dsBase.m_motseInfos.get_Item(p1).DailyChallengeTimes;
		}
		return 0;
	}

	public void _0024kDE(int p1, int p2)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.set_Item(p1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(p1).Id = p1;
		}
		m_dsBase.m_motseInfos.get_Item(p1).DailyChallengeTimes = p2;
		m_dsBase._0024wHd();
	}

	public HashSet<int> _0024KDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			return m_dsBase.m_motseInfos.get_Item(p1).ReceivedRewardIds;
		}
		return null;
	}

	public void _0024lDE(int p1, int p2)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.set_Item(p1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(p1).Id = p1;
		}
		m_dsBase.m_motseInfos.get_Item(p1).ReceivedRewardIds.Add(p2);
		m_dsBase._0024wHd();
	}

	public void _0024LDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.get_Item(p1).ReceivedRewardIds.Clear();
			m_dsBase._0024wHd();
		}
	}

	public HashSet<int> _0024mDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			return m_dsBase.m_motseInfos.get_Item(p1).ReceivedMissionScoreRewardIds;
		}
		return null;
	}

	public void _0024MDE(int p1, int p2)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.set_Item(p1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(p1).Id = p1;
		}
		m_dsBase.m_motseInfos.get_Item(p1).ReceivedMissionScoreRewardIds.Add(p2);
		m_dsBase._0024wHd();
	}

	public void _0024nDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.get_Item(p1).ReceivedMissionScoreRewardIds.Clear();
			m_dsBase._0024wHd();
		}
	}

	public Dictionary<int, MotseTheoryUnit> _0024NDE()
	{
		return m_dsBase.m_motseInfos;
	}

	public void _0024oDE(int p1, int p2)
	{
		if (!m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.set_Item(p1, new MotseTheoryUnit());
			m_dsBase.m_motseInfos.get_Item(p1).Id = p1;
		}
		m_dsBase.m_motseInfos.get_Item(p1).MissionScores += p2;
		m_dsBase._0024wHd();
	}

	public int _0024ODE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			return m_dsBase.m_motseInfos.get_Item(p1).MissionScores;
		}
		return 0;
	}

	public void _0024pDE(int p1)
	{
		if (m_dsBase.m_motseInfos.ContainsKey(p1))
		{
			m_dsBase.m_motseInfos.Remove(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024YTc(MotseTheoryDataSectionBase p1)
	{
		m_dsBase = p1;
	}
}
