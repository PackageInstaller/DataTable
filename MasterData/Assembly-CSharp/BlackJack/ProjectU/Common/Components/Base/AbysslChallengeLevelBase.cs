using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AbysslChallengeLevelBase : LogicBaseDS, IAbysslChallengeLevelBase
{
	protected int m_levelId;

	protected int m_topDamage;

	protected int m_rankTopDamage;

	protected int m_oldTopDamage;

	protected int m_rankIndex;

	protected int m_rewardTopStageIndex = -1;

	protected AbysslChallengeLevelCompletedInfo m_topDamageCompletedInfo;

	protected long m_version;

	protected IAbysslChallengeLevelEnvBase m_envBase;

	protected List<int> m_affixIds = new List<int>();

	protected bool m_isOpen;

	protected DateTime m_startTime = DateTime.MaxValue;

	protected DateTime m_endTime = DateTime.MinValue;

	public AbysslChallengeLevelBase()
	{
		m_topDamageCompletedInfo = new AbysslChallengeLevelCompletedInfo();
	}

	public void _0024Quc(IAbysslChallengeLevelEnvBase _1)
	{
		m_envBase = _1;
		int num = _0024fmE();
		m_envBase._0024LgD("abysslchallenge level ={0} m_rewardTopStageIndex={1} m_topDamage={2} m_oldRankTopDamage ={3} m_currTopStageIndex={4}", _0024YLE(), m_rewardTopStageIndex, m_topDamage, m_rankTopDamage, num);
		if (num != m_rewardTopStageIndex)
		{
			m_envBase._0024mgD("abysslchallenge level ={0} currTopStageIndex and m_rewardTopStageIndex not match, currTopStageIndex={1} rewardTopStageIndex={2}", _0024YLE(), num, m_rewardTopStageIndex);
		}
	}

	public override bool _0024lmE(object _1)
	{
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = _1 as ConfigDataAbysslChallengeLevelInfo;
		m_levelId = configDataAbysslChallengeLevelInfo.ID;
		return true;
	}

	public AbysslChallengeType _0024yLE()
	{
		return _0024HmE().ChallengeType;
	}

	public int _0024YLE()
	{
		return m_levelId;
	}

	public virtual bool _0024zLE()
	{
		if (ConfigDataAbysslChallengeInfo.Default.CurRankIndex == m_rankIndex)
		{
			return false;
		}
		if (m_topDamage > m_rankTopDamage)
		{
			m_rankTopDamage = m_topDamage;
		}
		m_oldTopDamage = m_topDamage;
		m_topDamage = 0;
		List<CharSimpleInfo> list = new List<CharSimpleInfo>();
		list.AddRange(m_topDamageCompletedInfo.CompletedCharSimpleInfos);
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		list2.AddRange(m_topDamageCompletedInfo.ReInforceSkills);
		if (list.Count > 0)
		{
			m_topDamageCompletedInfo.OldCompletedCharSimpleInfos.set_Item(m_rankIndex, list);
		}
		if (list2.Count > 0)
		{
			m_topDamageCompletedInfo.OldReInforceSkills.set_Item(m_rankIndex, list2);
		}
		m_rankIndex = ConfigDataAbysslChallengeInfo.Default.CurRankIndex;
		m_topDamageCompletedInfo.RankIndex = m_rankIndex;
		m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
		m_topDamageCompletedInfo.ReInforceSkills.Clear();
		_0024bVc();
		return true;
	}

	public int _0024ZLE()
	{
		return m_rankTopDamage;
	}

	public int _0024amE()
	{
		return m_rankIndex;
	}

	public bool _0024AmE()
	{
		if (m_topDamage == 0)
		{
			return m_oldTopDamage != m_topDamage;
		}
		return false;
	}

	public int _0024bmE()
	{
		return m_topDamage;
	}

	public int _0024cmE()
	{
		if (m_topDamage < m_rankTopDamage)
		{
			return m_rankTopDamage;
		}
		return m_topDamage;
	}

	public AbysslChallengeLevelCompletedInfo _0024CmE()
	{
		return m_topDamageCompletedInfo;
	}

	public int _0024BmE()
	{
		return m_oldTopDamage;
	}

	public virtual bool _0024LmE(int _1, IEnumerable<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		if (_0024bmE() >= _1)
		{
			return false;
		}
		m_topDamage = _1;
		if (m_topDamageCompletedInfo == null)
		{
			m_topDamageCompletedInfo = new AbysslChallengeLevelCompletedInfo();
		}
		m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
		if (_1 != null)
		{
			m_topDamageCompletedInfo.CompletedCharSimpleInfos.AddRange(_1);
		}
		m_topDamageCompletedInfo.ReInforceSkills.Clear();
		if (_1 != null)
		{
			m_topDamageCompletedInfo.ReInforceSkills.AddRange(_1);
		}
		_0024bVc();
		return true;
	}

	private void _0024ruc(long _1)
	{
		if (m_version != _1)
		{
			m_envBase._0024LgD("ResetTopDamageInfo, levelId={0} version={1} newVersion={2}", _0024YLE(), m_version, _1);
			m_topDamage = 0;
			m_rewardTopStageIndex = -1;
			if (m_topDamageCompletedInfo != null)
			{
				m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
				m_topDamageCompletedInfo.ReInforceSkills.Clear();
			}
			m_version = _1;
			_0024bVc();
		}
	}

	public void _0024Ruc(int _1)
	{
		m_rewardTopStageIndex = _1;
		_0024bVc();
	}

	public void _0024suc(int _1)
	{
		m_topDamage = _1;
		if (m_rankTopDamage > _1)
		{
			_1 = m_rankTopDamage;
		}
		m_rewardTopStageIndex = _0024GmE(_1);
		if (m_topDamageCompletedInfo != null)
		{
			m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
			m_topDamageCompletedInfo.ReInforceSkills.Clear();
		}
		_0024bVc();
	}

	public IEnumerable<CharSimpleInfo> _0024dmE()
	{
		if (m_topDamageCompletedInfo == null)
		{
			return EnumerableEmptyRefs.EmptyCharSimpleInfo;
		}
		return m_topDamageCompletedInfo.CompletedCharSimpleInfos;
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _0024DmE()
	{
		if (m_topDamageCompletedInfo == null || m_topDamageCompletedInfo.ReInforceSkills == null)
		{
			yield break;
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in m_topDamageCompletedInfo.ReInforceSkills)
		{
			yield return reInforceSkill;
		}
	}

	public IEnumerable<CharSimpleInfo> _0024emE(int _1)
	{
		if (m_topDamageCompletedInfo == null)
		{
			return EnumerableEmptyRefs.EmptyCharSimpleInfo;
		}
		if (m_topDamageCompletedInfo.OldCompletedCharSimpleInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return EnumerableEmptyRefs.EmptyCharSimpleInfo;
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _0024EmE(int _1)
	{
		if (m_topDamageCompletedInfo == null || !m_topDamageCompletedInfo.OldReInforceSkills.TryGetValue(_1, out var value) || value == null)
		{
			yield break;
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in value)
		{
			yield return item;
		}
	}

	public int _0024fmE()
	{
		int num = _0024bmE();
		if (_0024ZLE() > num)
		{
			num = _0024ZLE();
		}
		return _0024GmE(num);
	}

	public int _0024FmE()
	{
		return m_rewardTopStageIndex;
	}

	public ConfigDataAbysslChallengeDamageInfo _0024gmE()
	{
		int index = _0024fmE();
		if (index < 0)
		{
			return null;
		}
		return _0024hmE().FirstOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex == index);
	}

	public int _0024GmE(int _1)
	{
		return _0024hmE().LastOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => _1 >= configDataAbysslChallengeDamageInfo.StageDamage)?.StageIndex ?? (-1);
	}

	public IEnumerable<ConfigDataAbysslChallengeDamageInfo> _0024hmE()
	{
		return _0024HmE().GetChallengeDamageInfos();
	}

	public ConfigDataAbysslChallengeLevelInfo _0024HmE()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_0024YLE());
	}

	public ConfigDataAbysslChallengeInfo _0024imE()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value;
	}

	public IEnumerable<int> _0024ImE()
	{
		return m_affixIds;
	}

	public bool _0024jmE(out int _1)
	{
		_1 = 0;
		if (_0024yLE() != AbysslChallengeType.AbysslChallengeType_Normal || _0024HmE().SweepEnergy < 0)
		{
			_1 = 12301;
			return false;
		}
		if (_0024fmE() < 0)
		{
			_1 = 12303;
			return false;
		}
		return true;
	}

	public bool _0024JmE()
	{
		if (_0024yLE() == AbysslChallengeType.AbysslChallengeType_Hard && !m_isOpen)
		{
			return false;
		}
		DateTime dateTime = m_envBase._0024ZFD();
		if (dateTime >= _0024kmE())
		{
			return dateTime < _0024KmE();
		}
		return false;
	}

	public DateTime _0024kmE()
	{
		if (_0024yLE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			ConfigDataAbysslChallengeInfo configDataAbysslChallengeInfo = _0024imE();
			AbysslLevelOpenInfo abysslLevelOpenInfo = configDataAbysslChallengeInfo.NormalOpenInfo.Find((AbysslLevelOpenInfo abysslLevelOpenInfo2) => abysslLevelOpenInfo2.LevelId == _0024YLE());
			if (abysslLevelOpenInfo != null)
			{
				return configDataAbysslChallengeInfo.DT_StartTime.AddSeconds(abysslLevelOpenInfo.StartTime);
			}
		}
		return m_startTime;
	}

	public DateTime _0024KmE()
	{
		if (_0024yLE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			return _0024imE().DT_Endime;
		}
		return m_endTime;
	}

	public void _0024Suc(AbysslChallengeOpenLevelInfo _1)
	{
		if (_0024yLE() != AbysslChallengeType.AbysslChallengeType_Hard)
		{
			return;
		}
		m_startTime = DateTime.MaxValue;
		m_endTime = DateTime.MinValue;
		m_affixIds.Clear();
		m_isOpen = false;
		ConfigDataAbysslChallengeInfo configDataAbysslChallengeInfo = _0024imE();
		if (_1 == null)
		{
			int num = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _0024YLE());
			m_startTime = configDataAbysslChallengeInfo.DT_HardStartTime.AddDays(num * configDataAbysslChallengeInfo.HardOpenPeriond);
			m_endTime = m_startTime.AddDays(configDataAbysslChallengeInfo.HardOpenPeriond);
			return;
		}
		long ticks = _1.StartTime.Ticks;
		if (_1.LevelId == _0024YLE())
		{
			m_isOpen = true;
			m_startTime = _1.StartTime;
			m_endTime = _1.EndTime;
			m_affixIds.AddRange(_1.AffixIds);
			if (m_version != ticks)
			{
				_0024ruc(ticks);
			}
			return;
		}
		int num2 = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _1.LevelId);
		int num3 = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _0024YLE()) - num2;
		if (num3 < 0)
		{
			num3 = configDataAbysslChallengeInfo.HardOpenList.Count + num3;
		}
		m_startTime = _1.StartTime.AddDays(num3 * configDataAbysslChallengeInfo.HardOpenPeriond);
		m_endTime = m_startTime.AddDays(configDataAbysslChallengeInfo.HardOpenPeriond);
	}
}
