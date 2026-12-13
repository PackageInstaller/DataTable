using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class AbysslChallengeDataContainerBase : IAbysslChallengeDataContainerBase
{
	private AbysslChallengeDataSectionBase _0024bRb;

	public virtual void _0024SeD(AbysslChallengeDataSectionBase _1)
	{
		_0024bRb = _1;
	}

	public T _0024nRe<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return _0024bRb._0024Ouc<T>(_1);
	}

	public IEnumerable<T> _0024NRe<T>() where T : IAbysslChallengeLevelBase
	{
		return _0024bRb._0024ouc<T>();
	}

	public int _0024oRe()
	{
		return _0024bRb.m_sweepAvailableCount;
	}

	public void _0024ORe(int _1)
	{
		_0024bRb.m_sweepAvailableCount = _1;
		_0024bRb._0024uGd();
	}

	public AbyssChallengeRoundInfo _0024pRe()
	{
		return _0024bRb.CurRoundInfo;
	}

	public void _0024PRe(AbyssChallengeRoundInfo _1)
	{
		_0024bRb.CurRoundInfo = _1;
		_0024bRb._0024uGd();
	}

	public void _0024qRe()
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.FirstHalfRewardGet = true;
			_0024bRb._0024uGd();
		}
	}

	public void _0024QRe()
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.FirstHalfPass = true;
			_0024bRb._0024uGd();
		}
	}

	public void _0024rRe()
	{
		if (_0024bRb.CurRoundInfo != null && _0024bRb.CurRoundInfo.FirstHalfPass)
		{
			_0024bRb.CurRoundInfo.FirstHalfPass = false;
			_0024bRb.CurRoundInfo.FirstHalfCharSimpleInfos.Clear();
			_0024bRb.CurRoundInfo.FirstHalfAchievementIds.Clear();
			_0024bRb._0024uGd();
		}
	}

	public void _0024RRe(IEnumerable<int> _1)
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.FirstHalfAchievementIds.Clear();
			_0024bRb.CurRoundInfo.FirstHalfAchievementIds.AddRange(_1);
			_0024bRb._0024uGd();
		}
	}

	public IEnumerable<int> _0024sRe()
	{
		if (_0024bRb.CurRoundInfo == null)
		{
			yield break;
		}
		foreach (int firstHalfAchievementId in _0024bRb.CurRoundInfo.FirstHalfAchievementIds)
		{
			yield return firstHalfAchievementId;
		}
	}

	public void _0024SRe(IEnumerable<CharSimpleInfo> _1)
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.FirstHalfCharSimpleInfos.Clear();
			_0024bRb.CurRoundInfo.FirstHalfCharSimpleInfos.AddRange(_1);
			_0024bRb._0024uGd();
		}
	}

	public void _0024tRe(int _1, int _1)
	{
		if (_0024bRb.CurRoundInfo != null && _1 >= 0 && _1 < _0024bRb.CurRoundInfo.SecondFormationCharIds.Count)
		{
			_0024bRb.CurRoundInfo.SecondFormationCharIds.set_Item(_1, _1);
			_0024bRb._0024uGd();
		}
	}

	public int _0024TRe()
	{
		if (_0024bRb.CurRoundInfo == null)
		{
			return 0;
		}
		return _0024bRb.CurRoundInfo.SecondTopDamage;
	}

	public void _0024uRe(int _1, IEnumerable<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		if (_0024bRb.CurRoundInfo != null && _1 > _0024bRb.CurRoundInfo.SecondTopDamage)
		{
			_0024bRb.CurRoundInfo.SecondTopDamage = _1;
			_0024bRb.CurRoundInfo.SecondCompetedInfo.CharSimpleInfos.Clear();
			_0024bRb.CurRoundInfo.SecondCompetedInfo.CharSimpleInfos.AddRange(_1);
			_0024bRb.CurRoundInfo.SecondCompetedInfo.ReInforceSkills.Clear();
			if (_1 != null)
			{
				_0024bRb.CurRoundInfo.SecondCompetedInfo.ReInforceSkills.AddRange(_1);
			}
			_0024bRb._0024uGd();
		}
	}

	public int _0024URe()
	{
		return _0024bRb.NewHardSweepStage;
	}

	public void _0024vRe(int _1, bool _1)
	{
		if (_1 >= 0 && (_1 || _1 > _0024bRb.NewHardSweepStage))
		{
			_0024bRb.NewHardSweepStage = _1;
			_0024bRb._0024uGd();
		}
	}

	public void _0024VRe(int _1)
	{
		if (_1 > 0 && _0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.WeekSweepTimes += _1;
			_0024bRb.CurRoundInfo.TotalSweepTimes += _1;
			_0024bRb._0024uGd();
		}
	}

	public void _0024wRe()
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.WeekSweepTimes = 0;
			_0024bRb._0024uGd();
		}
	}

	public void _0024WRe(int _1)
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.SweepRewardNum = _1;
			_0024bRb._0024uGd();
		}
	}

	public void _0024xRe(DateTime _1)
	{
		if (_0024bRb.CurRoundInfo != null)
		{
			_0024bRb.CurRoundInfo.NextWeeklyRefreshTime = _1;
			_0024bRb._0024uGd();
		}
	}

	public void _0024XRe(Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			_1 = new Dictionary<int, int>();
		}
		_0024bRb.m_boss2RankP1 = _1;
	}

	public Dictionary<int, int> _0024yRe()
	{
		return _0024bRb.m_boss2RankP1;
	}
}
