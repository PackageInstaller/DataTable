using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CliqueChallengeDataContainerBase : ICliqueChallengeDataContainerBase
{
	protected CliqueChallengeDataSectionBase m_dsBase;

	public virtual void _0024yVe(CliqueChallengeDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public CliqueChallenge _0024TVe()
	{
		return m_dsBase.m_info;
	}

	public CliqueChallengeSparringMatchInfo _0024uVe(int _1, bool _1)
	{
		CliqueChallengeSparringMatchInfo value = null;
		if (m_dsBase.m_sparringMatchInfos.TryGetValue(_1, out value))
		{
			return value;
		}
		if (_1)
		{
			value = new CliqueChallengeSparringMatchInfo();
			m_dsBase.m_sparringMatchInfos.set_Item(_1, value);
			m_dsBase._0024uGd();
		}
		return value;
	}

	public void _0024UVe(int _1, int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = _0024uVe(_1, _1: false);
		if (cliqueChallengeSparringMatchInfo != null)
		{
			int value = 0;
			if (!cliqueChallengeSparringMatchInfo.RacingFastPassInfo.TryGetValue(_1, out value) || _1 < value)
			{
				cliqueChallengeSparringMatchInfo.RacingFastPassInfo.set_Item(_1, _1);
				m_dsBase._0024uGd();
			}
		}
	}

	public void _0024vVe(int _1, IEnumerable<int> _1, DateTime _1)
	{
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = _0024uVe(_1, _1: false);
		if (cliqueChallengeSparringMatchInfo == null || cliqueChallengeSparringMatchInfo.IsRacingPass())
		{
			return;
		}
		foreach (int item in _1)
		{
			if (!cliqueChallengeSparringMatchInfo.RacingFastPassInfo.ContainsKey(item))
			{
				return;
			}
		}
		cliqueChallengeSparringMatchInfo.RacingPassTime = _1;
		m_dsBase._0024uGd();
	}

	public void _0024VVe(int _1, int _1)
	{
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = _0024uVe(_1, _1: false);
		if (cliqueChallengeSparringMatchInfo != null && cliqueChallengeSparringMatchInfo.RacingRewardIndex <= _1)
		{
			cliqueChallengeSparringMatchInfo.RacingRewardIndex = _1;
			m_dsBase._0024uGd();
		}
	}

	public CliqueChallengeSMatchChallengeInfo _0024wVe(int _1, bool _1)
	{
		CliqueChallengeSMatchChallengeInfo value = null;
		if (m_dsBase.m_challengeSMatchInfos.TryGetValue(_1, out value))
		{
			return value;
		}
		if (_1)
		{
			value = new CliqueChallengeSMatchChallengeInfo();
			m_dsBase.m_challengeSMatchInfos.set_Item(_1, value);
			m_dsBase._0024uGd();
		}
		return value;
	}

	public void _0024WVe(int _1, int _1, int _1)
	{
		CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = _0024wVe(_1, _1: false);
		if (cliqueChallengeSMatchChallengeInfo != null && (!cliqueChallengeSMatchChallengeInfo.ChallengeRewards.ContainsKey(_1) || cliqueChallengeSMatchChallengeInfo.ChallengeRewards.get_Item(_1) <= _1))
		{
			cliqueChallengeSMatchChallengeInfo.ChallengeRewards.set_Item(_1, _1);
			m_dsBase._0024uGd();
		}
	}

	public DateTime _0024xVe(CliqueChallengeCliqueType _1, DateTime _1, int _1, int _1)
	{
		CliqueChallengeCollectLimitOpenInfo cliqueChallengeCollectLimitOpenInfo = _0024XVe(_1);
		if (cliqueChallengeCollectLimitOpenInfo == null || cliqueChallengeCollectLimitOpenInfo.EndDate <= _1)
		{
			cliqueChallengeCollectLimitOpenInfo = new CliqueChallengeCollectLimitOpenInfo(_1, _1, _1.AddHours(_1), _1);
			m_dsBase.CollectLimitOpenInfos.set_Item(cliqueChallengeCollectLimitOpenInfo.CliqueType, cliqueChallengeCollectLimitOpenInfo);
		}
		else
		{
			cliqueChallengeCollectLimitOpenInfo.EndDate = cliqueChallengeCollectLimitOpenInfo.EndDate.AddHours(_1);
			cliqueChallengeCollectLimitOpenInfo.Source = _1;
		}
		m_dsBase._0024uGd();
		return cliqueChallengeCollectLimitOpenInfo.EndDate;
	}

	public CliqueChallengeCollectLimitOpenInfo _0024XVe(CliqueChallengeCliqueType _1)
	{
		if (!m_dsBase.CollectLimitOpenInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}
}
