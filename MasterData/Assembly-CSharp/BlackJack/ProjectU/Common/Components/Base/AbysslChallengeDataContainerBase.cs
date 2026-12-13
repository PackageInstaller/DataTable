using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class AbysslChallengeDataContainerBase : IAbysslChallengeDataContainerBase
{
	private AbysslChallengeDataSectionBase _0024EOb;

	public virtual void _0024vzd(AbysslChallengeDataSectionBase _1)
	{
		_0024EOb = _1;
	}

	public T _0024tle<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return _0024EOb._0024TPc<T>(_1);
	}

	public IEnumerable<T> _0024Tle<T>() where T : IAbysslChallengeLevelBase
	{
		return _0024EOb._0024tPc<T>();
	}

	public int _0024ule()
	{
		return _0024EOb.m_sweepAvailableCount;
	}

	public void _0024Ule(int _1)
	{
		_0024EOb.m_sweepAvailableCount = _1;
		_0024EOb._0024scd();
	}

	public AbyssChallengeRoundInfo _0024vle()
	{
		return _0024EOb.CurRoundInfo;
	}

	public void _0024Vle(AbyssChallengeRoundInfo _1)
	{
		_0024EOb.CurRoundInfo = _1;
		_0024EOb._0024scd();
	}

	public void _0024wle()
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.FirstHalfRewardGet = true;
			_0024EOb._0024scd();
		}
	}

	public void _0024Wle()
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.FirstHalfPass = true;
			_0024EOb._0024scd();
		}
	}

	public void _0024xle()
	{
		if (_0024EOb.CurRoundInfo != null && _0024EOb.CurRoundInfo.FirstHalfPass)
		{
			_0024EOb.CurRoundInfo.FirstHalfPass = false;
			_0024EOb.CurRoundInfo.FirstHalfCharSimpleInfos.Clear();
			_0024EOb.CurRoundInfo.FirstHalfAchievementIds.Clear();
			_0024EOb._0024scd();
		}
	}

	public void _0024Xle(IEnumerable<int> _1)
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.FirstHalfAchievementIds.Clear();
			_0024EOb.CurRoundInfo.FirstHalfAchievementIds.AddRange(_1);
			_0024EOb._0024scd();
		}
	}

	public IEnumerable<int> _0024yle()
	{
		if (_0024EOb.CurRoundInfo == null)
		{
			yield break;
		}
		foreach (int firstHalfAchievementId in _0024EOb.CurRoundInfo.FirstHalfAchievementIds)
		{
			yield return firstHalfAchievementId;
		}
	}

	public void _0024Yle(IEnumerable<CharSimpleInfo> _1)
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.FirstHalfCharSimpleInfos.Clear();
			_0024EOb.CurRoundInfo.FirstHalfCharSimpleInfos.AddRange(_1);
			_0024EOb._0024scd();
		}
	}

	public void _0024zle(int _1, int _1)
	{
		if (_0024EOb.CurRoundInfo != null && _1 >= 0 && _1 < _0024EOb.CurRoundInfo.SecondFormationCharIds.Count)
		{
			_0024EOb.CurRoundInfo.SecondFormationCharIds.set_Item(_1, _1);
			_0024EOb._0024scd();
		}
	}

	public int _0024Zle()
	{
		if (_0024EOb.CurRoundInfo == null)
		{
			return 0;
		}
		return _0024EOb.CurRoundInfo.SecondTopDamage;
	}

	public void _0024aLe(int _1, IEnumerable<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		if (_0024EOb.CurRoundInfo != null && _1 > _0024EOb.CurRoundInfo.SecondTopDamage)
		{
			_0024EOb.CurRoundInfo.SecondTopDamage = _1;
			_0024EOb.CurRoundInfo.SecondCompetedInfo.CharSimpleInfos.Clear();
			_0024EOb.CurRoundInfo.SecondCompetedInfo.CharSimpleInfos.AddRange(_1);
			_0024EOb.CurRoundInfo.SecondCompetedInfo.ReInforceSkills.Clear();
			if (_1 != null)
			{
				_0024EOb.CurRoundInfo.SecondCompetedInfo.ReInforceSkills.AddRange(_1);
			}
			_0024EOb._0024scd();
		}
	}

	public int _0024ALe()
	{
		return _0024EOb.NewHardSweepStage;
	}

	public void _0024bLe(int _1, bool _1)
	{
		if (_1 >= 0 && (_1 || _1 > _0024EOb.NewHardSweepStage))
		{
			_0024EOb.NewHardSweepStage = _1;
			_0024EOb._0024scd();
		}
	}

	public void _0024BLe(int _1)
	{
		if (_1 > 0 && _0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.WeekSweepTimes += _1;
			_0024EOb.CurRoundInfo.TotalSweepTimes += _1;
			_0024EOb._0024scd();
		}
	}

	public void _0024cLe()
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.WeekSweepTimes = 0;
			_0024EOb._0024scd();
		}
	}

	public void _0024CLe(int _1)
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.SweepRewardNum = _1;
			_0024EOb._0024scd();
		}
	}

	public void _0024dLe(DateTime _1)
	{
		if (_0024EOb.CurRoundInfo != null)
		{
			_0024EOb.CurRoundInfo.NextWeeklyRefreshTime = _1;
			_0024EOb._0024scd();
		}
	}

	public void _0024DLe(Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			_1 = new Dictionary<int, int>();
		}
		_0024EOb.m_boss2RankP1 = _1;
	}

	public Dictionary<int, int> _0024eLe()
	{
		return _0024EOb.m_boss2RankP1;
	}
}
