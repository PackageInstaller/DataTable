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

	public void _0024VPc(IAbysslChallengeLevelEnvBase _1)
	{
		m_envBase = _1;
		int num = _0024OEE();
		m_envBase._0024nbD("abysslchallenge level ={0} m_rewardTopStageIndex={1} m_topDamage={2} m_oldRankTopDamage ={3} m_currTopStageIndex={4}", _0024iEE(), m_rewardTopStageIndex, m_topDamage, m_rankTopDamage, num);
		if (num != m_rewardTopStageIndex)
		{
			m_envBase._0024NbD("abysslchallenge level ={0} currTopStageIndex and m_rewardTopStageIndex not match, currTopStageIndex={1} rewardTopStageIndex={2}", _0024iEE(), num, m_rewardTopStageIndex);
		}
	}

	public override bool _0024UEE(object _1)
	{
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = _1 as ConfigDataAbysslChallengeLevelInfo;
		m_levelId = configDataAbysslChallengeLevelInfo.ID;
		return true;
	}

	public AbysslChallengeType _0024HEE()
	{
		return _0024rEE().ChallengeType;
	}

	public int _0024iEE()
	{
		return m_levelId;
	}

	public virtual bool _0024IEE()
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
		_0024grc();
		return true;
	}

	public int _0024jEE()
	{
		return m_rankTopDamage;
	}

	public int _0024JEE()
	{
		return m_rankIndex;
	}

	public bool _0024kEE()
	{
		if (m_topDamage == 0)
		{
			return m_oldTopDamage != m_topDamage;
		}
		return false;
	}

	public int _0024KEE()
	{
		return m_topDamage;
	}

	public int _0024LEE()
	{
		if (m_topDamage < m_rankTopDamage)
		{
			return m_rankTopDamage;
		}
		return m_topDamage;
	}

	public AbysslChallengeLevelCompletedInfo _0024mEE()
	{
		return m_topDamageCompletedInfo;
	}

	public int _0024lEE()
	{
		return m_oldTopDamage;
	}

	public virtual bool _0024vEE(int _1, IEnumerable<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		if (_0024KEE() >= _1)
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
		_0024grc();
		return true;
	}

	private void _0024wPc(long _1)
	{
		if (m_version != _1)
		{
			m_envBase._0024nbD("ResetTopDamageInfo, levelId={0} version={1} newVersion={2}", _0024iEE(), m_version, _1);
			m_topDamage = 0;
			m_rewardTopStageIndex = -1;
			if (m_topDamageCompletedInfo != null)
			{
				m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
				m_topDamageCompletedInfo.ReInforceSkills.Clear();
			}
			m_version = _1;
			_0024grc();
		}
	}

	public void _0024WPc(int _1)
	{
		m_rewardTopStageIndex = _1;
		_0024grc();
	}

	public void _0024xPc(int _1)
	{
		m_topDamage = _1;
		if (m_rankTopDamage > _1)
		{
			_1 = m_rankTopDamage;
		}
		m_rewardTopStageIndex = _0024qEE(_1);
		if (m_topDamageCompletedInfo != null)
		{
			m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
			m_topDamageCompletedInfo.ReInforceSkills.Clear();
		}
		_0024grc();
	}

	public IEnumerable<CharSimpleInfo> _0024MEE()
	{
		if (m_topDamageCompletedInfo == null)
		{
			return EnumerableEmptyRefs.EmptyCharSimpleInfo;
		}
		return m_topDamageCompletedInfo.CompletedCharSimpleInfos;
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _0024nEE()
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

	public IEnumerable<CharSimpleInfo> _0024NEE(int _1)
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

	public IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _0024oEE(int _1)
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

	public int _0024OEE()
	{
		int num = _0024KEE();
		if (_0024jEE() > num)
		{
			num = _0024jEE();
		}
		return _0024qEE(num);
	}

	public int _0024pEE()
	{
		return m_rewardTopStageIndex;
	}

	public ConfigDataAbysslChallengeDamageInfo _0024PEE()
	{
		int index = _0024OEE();
		if (index < 0)
		{
			return null;
		}
		return _0024QEE().FirstOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex == index);
	}

	public int _0024qEE(int _1)
	{
		return _0024QEE().LastOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => _1 >= configDataAbysslChallengeDamageInfo.StageDamage)?.StageIndex ?? (-1);
	}

	public IEnumerable<ConfigDataAbysslChallengeDamageInfo> _0024QEE()
	{
		return _0024rEE().GetChallengeDamageInfos();
	}

	public ConfigDataAbysslChallengeLevelInfo _0024rEE()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_0024iEE());
	}

	public ConfigDataAbysslChallengeInfo _0024REE()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value;
	}

	public IEnumerable<int> _0024sEE()
	{
		return m_affixIds;
	}

	public bool _0024SEE(out int _1)
	{
		_1 = 0;
		if (_0024HEE() != AbysslChallengeType.AbysslChallengeType_Normal || _0024rEE().SweepEnergy < 0)
		{
			_1 = 12301;
			return false;
		}
		if (_0024OEE() < 0)
		{
			_1 = 12303;
			return false;
		}
		return true;
	}

	public bool _0024tEE()
	{
		if (_0024HEE() == AbysslChallengeType.AbysslChallengeType_Hard && !m_isOpen)
		{
			return false;
		}
		DateTime dateTime = m_envBase._0024bbD();
		if (dateTime >= _0024TEE())
		{
			return dateTime < _0024uEE();
		}
		return false;
	}

	public DateTime _0024TEE()
	{
		if (_0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			ConfigDataAbysslChallengeInfo configDataAbysslChallengeInfo = _0024REE();
			AbysslLevelOpenInfo abysslLevelOpenInfo = configDataAbysslChallengeInfo.NormalOpenInfo.Find((AbysslLevelOpenInfo abysslLevelOpenInfo2) => abysslLevelOpenInfo2.LevelId == _0024iEE());
			if (abysslLevelOpenInfo != null)
			{
				return configDataAbysslChallengeInfo.DT_StartTime.AddSeconds(abysslLevelOpenInfo.StartTime);
			}
		}
		return m_startTime;
	}

	public DateTime _0024uEE()
	{
		if (_0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			return _0024REE().DT_Endime;
		}
		return m_endTime;
	}

	public void _0024XPc(AbysslChallengeOpenLevelInfo _1)
	{
		if (_0024HEE() != AbysslChallengeType.AbysslChallengeType_Hard)
		{
			return;
		}
		m_startTime = DateTime.MaxValue;
		m_endTime = DateTime.MinValue;
		m_affixIds.Clear();
		m_isOpen = false;
		ConfigDataAbysslChallengeInfo configDataAbysslChallengeInfo = _0024REE();
		if (_1 == null)
		{
			int num = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _0024iEE());
			m_startTime = configDataAbysslChallengeInfo.DT_HardStartTime.AddDays(num * configDataAbysslChallengeInfo.HardOpenPeriond);
			m_endTime = m_startTime.AddDays(configDataAbysslChallengeInfo.HardOpenPeriond);
			return;
		}
		long ticks = _1.StartTime.Ticks;
		if (_1.LevelId == _0024iEE())
		{
			m_isOpen = true;
			m_startTime = _1.StartTime;
			m_endTime = _1.EndTime;
			m_affixIds.AddRange(_1.AffixIds);
			if (m_version != ticks)
			{
				_0024wPc(ticks);
			}
			return;
		}
		int num2 = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _1.LevelId);
		int num3 = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _0024iEE()) - num2;
		if (num3 < 0)
		{
			num3 = configDataAbysslChallengeInfo.HardOpenList.Count + num3;
		}
		m_startTime = _1.StartTime.AddDays(num3 * configDataAbysslChallengeInfo.HardOpenPeriond);
		m_endTime = m_startTime.AddDays(configDataAbysslChallengeInfo.HardOpenPeriond);
	}
}
