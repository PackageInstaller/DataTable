using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class AbysslChallengeDataContainerBase : IAbysslChallengeDataContainerBase
{
	private AbysslChallengeDataSectionBase _0024XRb;

	public virtual void _0024UfD(AbysslChallengeDataSectionBase p1)
	{
		_0024XRb = p1;
	}

	public T _0024cte<T>(int p1) where T : IAbysslChallengeLevelBase
	{
		return _0024XRb._0024Jvc<T>(p1);
	}

	public IEnumerable<T> _0024Cte<T>() where T : IAbysslChallengeLevelBase
	{
		return _0024XRb._0024jvc<T>();
	}

	public int _0024dte()
	{
		return _0024XRb.m_sweepAvailableCount;
	}

	public void _0024Dte(int p1)
	{
		_0024XRb.m_sweepAvailableCount = p1;
		_0024XRb._0024wHd();
	}

	public AbyssChallengeRoundInfo _0024ete()
	{
		return _0024XRb.CurRoundInfo;
	}

	public void _0024Ete(AbyssChallengeRoundInfo p1)
	{
		_0024XRb.CurRoundInfo = p1;
		_0024XRb._0024wHd();
	}

	public void _0024fte()
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.FirstHalfRewardGet = true;
			_0024XRb._0024wHd();
		}
	}

	public void _0024Fte()
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.FirstHalfPass = true;
			_0024XRb._0024wHd();
		}
	}

	public void _0024gte()
	{
		if (_0024XRb.CurRoundInfo != null && _0024XRb.CurRoundInfo.FirstHalfPass)
		{
			_0024XRb.CurRoundInfo.FirstHalfPass = false;
			_0024XRb.CurRoundInfo.FirstHalfCharSimpleInfos.Clear();
			_0024XRb.CurRoundInfo.FirstHalfAchievementIds.Clear();
			_0024XRb._0024wHd();
		}
	}

	public void _0024Gte(IEnumerable<int> p1)
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.FirstHalfAchievementIds.Clear();
			_0024XRb.CurRoundInfo.FirstHalfAchievementIds.AddRange(p1);
			_0024XRb._0024wHd();
		}
	}

	public IEnumerable<int> _0024hte()
	{
		if (_0024XRb.CurRoundInfo == null)
		{
			yield break;
		}
		foreach (int firstHalfAchievementId in _0024XRb.CurRoundInfo.FirstHalfAchievementIds)
		{
			yield return firstHalfAchievementId;
		}
	}

	public void _0024Hte(IEnumerable<CharSimpleInfo> p1)
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.FirstHalfCharSimpleInfos.Clear();
			_0024XRb.CurRoundInfo.FirstHalfCharSimpleInfos.AddRange(p1);
			_0024XRb._0024wHd();
		}
	}

	public void _0024ite(int p1, int p2)
	{
		if (_0024XRb.CurRoundInfo != null && p1 >= 0 && p1 < _0024XRb.CurRoundInfo.SecondFormationCharIds.Count)
		{
			_0024XRb.CurRoundInfo.SecondFormationCharIds.set_Item(p1, p2);
			_0024XRb._0024wHd();
		}
	}

	public int _0024Ite()
	{
		if (_0024XRb.CurRoundInfo == null)
		{
			return 0;
		}
		return _0024XRb.CurRoundInfo.SecondTopDamage;
	}

	public void _0024jte(int p1, IEnumerable<CharSimpleInfo> p2, List<PlayerTeamBattleFormationInfo.ReInforceItem> p3)
	{
		if (_0024XRb.CurRoundInfo != null && p1 > _0024XRb.CurRoundInfo.SecondTopDamage)
		{
			_0024XRb.CurRoundInfo.SecondTopDamage = p1;
			_0024XRb.CurRoundInfo.SecondCompetedInfo.CharSimpleInfos.Clear();
			_0024XRb.CurRoundInfo.SecondCompetedInfo.CharSimpleInfos.AddRange(p2);
			_0024XRb.CurRoundInfo.SecondCompetedInfo.ReInforceSkills.Clear();
			if (p3 != null)
			{
				_0024XRb.CurRoundInfo.SecondCompetedInfo.ReInforceSkills.AddRange(p3);
			}
			_0024XRb._0024wHd();
		}
	}

	public int _0024Jte()
	{
		return _0024XRb.NewHardSweepStage;
	}

	public void _0024kte(int p1, bool p2)
	{
		if (p1 >= 0 && (p2 || p1 > _0024XRb.NewHardSweepStage))
		{
			_0024XRb.NewHardSweepStage = p1;
			_0024XRb._0024wHd();
		}
	}

	public void _0024Kte(int p1)
	{
		if (p1 > 0 && _0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.WeekSweepTimes += p1;
			_0024XRb.CurRoundInfo.TotalSweepTimes += p1;
			_0024XRb._0024wHd();
		}
	}

	public void _0024lte()
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.WeekSweepTimes = 0;
			_0024XRb._0024wHd();
		}
	}

	public void _0024Lte(int p1)
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.SweepRewardNum = p1;
			_0024XRb._0024wHd();
		}
	}

	public void _0024mte(DateTime p1)
	{
		if (_0024XRb.CurRoundInfo != null)
		{
			_0024XRb.CurRoundInfo.NextWeeklyRefreshTime = p1;
			_0024XRb._0024wHd();
		}
	}

	public void _0024Mte(Dictionary<int, int> p1)
	{
		if (p1 == null)
		{
			p1 = new Dictionary<int, int>();
		}
		_0024XRb.m_boss2RankP1 = p1;
	}

	public Dictionary<int, int> _0024nte()
	{
		return _0024XRb.m_boss2RankP1;
	}
}
