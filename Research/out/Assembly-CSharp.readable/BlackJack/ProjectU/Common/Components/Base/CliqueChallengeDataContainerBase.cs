using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueChallengeDataContainerBase : ICliqueChallengeDataContainerBase
{
	protected CliqueChallengeDataSectionBase m_dsBase;

	public virtual void _0024nxe(CliqueChallengeDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public CliqueChallenge _0024Ixe()
	{
		return m_dsBase.m_info;
	}

	public CliqueChallengeSparringMatchInfo _0024jxe(int p1, bool p2)
	{
		CliqueChallengeSparringMatchInfo value = null;
		if (m_dsBase.m_sparringMatchInfos.TryGetValue(p1, out value))
		{
			return value;
		}
		if (p2)
		{
			value = new CliqueChallengeSparringMatchInfo();
			m_dsBase.m_sparringMatchInfos.set_Item(p1, value);
			m_dsBase._0024wHd();
		}
		return value;
	}

	public void _0024Jxe(int p1, int p2, int p3)
	{
		if (p2 <= 0 || p3 <= 0)
		{
			return;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = _0024jxe(p1, p2: false);
		if (cliqueChallengeSparringMatchInfo != null)
		{
			int value = 0;
			if (!cliqueChallengeSparringMatchInfo.RacingFastPassInfo.TryGetValue(p2, out value) || p3 < value)
			{
				cliqueChallengeSparringMatchInfo.RacingFastPassInfo.set_Item(p2, p3);
				m_dsBase._0024wHd();
			}
		}
	}

	public void _0024kxe(int p1, IEnumerable<int> p2, DateTime p3)
	{
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = _0024jxe(p1, p2: false);
		if (cliqueChallengeSparringMatchInfo == null || cliqueChallengeSparringMatchInfo.IsRacingPass())
		{
			return;
		}
		foreach (int item in p2)
		{
			if (!cliqueChallengeSparringMatchInfo.RacingFastPassInfo.ContainsKey(item))
			{
				return;
			}
		}
		cliqueChallengeSparringMatchInfo.RacingPassTime = p3;
		m_dsBase._0024wHd();
	}

	public void _0024Kxe(int p1, int p2)
	{
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = _0024jxe(p1, p2: false);
		if (cliqueChallengeSparringMatchInfo != null && cliqueChallengeSparringMatchInfo.RacingRewardIndex <= p2)
		{
			cliqueChallengeSparringMatchInfo.RacingRewardIndex = p2;
			m_dsBase._0024wHd();
		}
	}

	public CliqueChallengeSMatchChallengeInfo _0024lxe(int p1, bool p2)
	{
		CliqueChallengeSMatchChallengeInfo value = null;
		if (m_dsBase.m_challengeSMatchInfos.TryGetValue(p1, out value))
		{
			return value;
		}
		if (p2)
		{
			value = new CliqueChallengeSMatchChallengeInfo();
			m_dsBase.m_challengeSMatchInfos.set_Item(p1, value);
			m_dsBase._0024wHd();
		}
		return value;
	}

	public void _0024Lxe(int p1, int p2, int p3)
	{
		CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = _0024lxe(p1, p2: false);
		if (cliqueChallengeSMatchChallengeInfo != null && (!cliqueChallengeSMatchChallengeInfo.ChallengeRewards.ContainsKey(p2) || cliqueChallengeSMatchChallengeInfo.ChallengeRewards.get_Item(p2) <= p3))
		{
			cliqueChallengeSMatchChallengeInfo.ChallengeRewards.set_Item(p2, p3);
			m_dsBase._0024wHd();
		}
	}

	public DateTime _0024mxe(CliqueChallengeCliqueType p1, DateTime p2, int p3, int p4)
	{
		CliqueChallengeCollectLimitOpenInfo cliqueChallengeCollectLimitOpenInfo = _0024Mxe(p1);
		if (cliqueChallengeCollectLimitOpenInfo == null || cliqueChallengeCollectLimitOpenInfo.EndDate <= p2)
		{
			cliqueChallengeCollectLimitOpenInfo = new CliqueChallengeCollectLimitOpenInfo(p1, p2, p2.AddHours(p3), p4);
			m_dsBase.CollectLimitOpenInfos.set_Item(cliqueChallengeCollectLimitOpenInfo.CliqueType, cliqueChallengeCollectLimitOpenInfo);
		}
		else
		{
			cliqueChallengeCollectLimitOpenInfo.EndDate = cliqueChallengeCollectLimitOpenInfo.EndDate.AddHours(p3);
			cliqueChallengeCollectLimitOpenInfo.Source = p4;
		}
		m_dsBase._0024wHd();
		return cliqueChallengeCollectLimitOpenInfo.EndDate;
	}

	public CliqueChallengeCollectLimitOpenInfo _0024Mxe(CliqueChallengeCliqueType p1)
	{
		if (!m_dsBase.CollectLimitOpenInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}
}
