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

	public void _0024Lvc(IAbysslChallengeLevelEnvBase p1)
	{
		m_envBase = p1;
		int num = _0024WnE();
		m_envBase._0024NhD("abysslchallenge level ={0} m_rewardTopStageIndex={1} m_topDamage={2} m_oldRankTopDamage ={3} m_currTopStageIndex={4}", _0024qnE(), m_rewardTopStageIndex, m_topDamage, m_rankTopDamage, num);
		if (num != m_rewardTopStageIndex)
		{
			m_envBase._0024ohD("abysslchallenge level ={0} currTopStageIndex and m_rewardTopStageIndex not match, currTopStageIndex={1} rewardTopStageIndex={2}", _0024qnE(), num, m_rewardTopStageIndex);
		}
	}

	public override bool _0024CNE(object p1)
	{
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = p1 as ConfigDataAbysslChallengeLevelInfo;
		m_levelId = configDataAbysslChallengeLevelInfo.ID;
		return true;
	}

	public AbysslChallengeType _0024PnE()
	{
		return _0024znE().ChallengeType;
	}

	public int _0024qnE()
	{
		return m_levelId;
	}

	public virtual bool _0024QnE()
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
		_0024wwc();
		return true;
	}

	public int _0024rnE()
	{
		return m_rankTopDamage;
	}

	public int _0024RnE()
	{
		return m_rankIndex;
	}

	public bool _0024snE()
	{
		if (m_topDamage == 0)
		{
			return m_oldTopDamage != m_topDamage;
		}
		return false;
	}

	public int _0024SnE()
	{
		return m_topDamage;
	}

	public int _0024TnE()
	{
		if (m_topDamage < m_rankTopDamage)
		{
			return m_rankTopDamage;
		}
		return m_topDamage;
	}

	public AbysslChallengeLevelCompletedInfo _0024unE()
	{
		return m_topDamageCompletedInfo;
	}

	public int _0024tnE()
	{
		return m_oldTopDamage;
	}

	public virtual bool _0024dNE(int p1, IEnumerable<CharSimpleInfo> p2, List<PlayerTeamBattleFormationInfo.ReInforceItem> p3)
	{
		if (_0024SnE() >= p1)
		{
			return false;
		}
		m_topDamage = p1;
		if (m_topDamageCompletedInfo == null)
		{
			m_topDamageCompletedInfo = new AbysslChallengeLevelCompletedInfo();
		}
		m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
		if (p2 != null)
		{
			m_topDamageCompletedInfo.CompletedCharSimpleInfos.AddRange(p2);
		}
		m_topDamageCompletedInfo.ReInforceSkills.Clear();
		if (p3 != null)
		{
			m_topDamageCompletedInfo.ReInforceSkills.AddRange(p3);
		}
		_0024wwc();
		return true;
	}

	private void _0024mvc(long p1)
	{
		if (m_version != p1)
		{
			m_envBase._0024NhD("ResetTopDamageInfo, levelId={0} version={1} newVersion={2}", _0024qnE(), m_version, p1);
			m_topDamage = 0;
			m_rewardTopStageIndex = -1;
			if (m_topDamageCompletedInfo != null)
			{
				m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
				m_topDamageCompletedInfo.ReInforceSkills.Clear();
			}
			m_version = p1;
			_0024wwc();
		}
	}

	public void _0024Mvc(int p1)
	{
		m_rewardTopStageIndex = p1;
		_0024wwc();
	}

	public void _0024nvc(int p1)
	{
		m_topDamage = p1;
		if (m_rankTopDamage > p1)
		{
			p1 = m_rankTopDamage;
		}
		m_rewardTopStageIndex = _0024ynE(p1);
		if (m_topDamageCompletedInfo != null)
		{
			m_topDamageCompletedInfo.CompletedCharSimpleInfos.Clear();
			m_topDamageCompletedInfo.ReInforceSkills.Clear();
		}
		_0024wwc();
	}

	public IEnumerable<CharSimpleInfo> _0024UnE()
	{
		if (m_topDamageCompletedInfo == null)
		{
			return EnumerableEmptyRefs.EmptyCharSimpleInfo;
		}
		return m_topDamageCompletedInfo.CompletedCharSimpleInfos;
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _0024vnE()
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

	public IEnumerable<CharSimpleInfo> _0024VnE(int p1)
	{
		if (m_topDamageCompletedInfo == null)
		{
			return EnumerableEmptyRefs.EmptyCharSimpleInfo;
		}
		if (m_topDamageCompletedInfo.OldCompletedCharSimpleInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return EnumerableEmptyRefs.EmptyCharSimpleInfo;
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _0024wnE(int p1)
	{
		if (m_topDamageCompletedInfo == null || !m_topDamageCompletedInfo.OldReInforceSkills.TryGetValue(p1, out var value) || value == null)
		{
			yield break;
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in value)
		{
			yield return item;
		}
	}

	public int _0024WnE()
	{
		int num = _0024SnE();
		if (_0024rnE() > num)
		{
			num = _0024rnE();
		}
		return _0024ynE(num);
	}

	public int _0024xnE()
	{
		return m_rewardTopStageIndex;
	}

	public ConfigDataAbysslChallengeDamageInfo _0024XnE()
	{
		int index = _0024WnE();
		if (index < 0)
		{
			return null;
		}
		return _0024YnE().FirstOrDefault((ConfigDataAbysslChallengeDamageInfo p1) => p1.StageIndex == index);
	}

	public int _0024ynE(int p1)
	{
		return _0024YnE().LastOrDefault((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => p1 >= configDataAbysslChallengeDamageInfo.StageDamage)?.StageIndex ?? (-1);
	}

	public IEnumerable<ConfigDataAbysslChallengeDamageInfo> _0024YnE()
	{
		return _0024znE().GetChallengeDamageInfos();
	}

	public ConfigDataAbysslChallengeLevelInfo _0024znE()
	{
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_0024qnE());
	}

	public ConfigDataAbysslChallengeInfo _0024ZnE()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value;
	}

	public IEnumerable<int> _0024aNE()
	{
		return m_affixIds;
	}

	public bool _0024ANE(out int p1)
	{
		p1 = 0;
		if (_0024PnE() != AbysslChallengeType.AbysslChallengeType_Normal || _0024znE().SweepEnergy < 0)
		{
			p1 = 12301;
			return false;
		}
		if (_0024WnE() < 0)
		{
			p1 = 12303;
			return false;
		}
		return true;
	}

	public bool _0024bNE()
	{
		if (_0024PnE() == AbysslChallengeType.AbysslChallengeType_Hard && !m_isOpen)
		{
			return false;
		}
		DateTime dateTime = m_envBase._0024BhD();
		if (dateTime >= _0024BNE())
		{
			return dateTime < _0024cNE();
		}
		return false;
	}

	public DateTime _0024BNE()
	{
		if (_0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			ConfigDataAbysslChallengeInfo configDataAbysslChallengeInfo = _0024ZnE();
			AbysslLevelOpenInfo abysslLevelOpenInfo = configDataAbysslChallengeInfo.NormalOpenInfo.Find((AbysslLevelOpenInfo p1) => p1.LevelId == _0024qnE());
			if (abysslLevelOpenInfo != null)
			{
				return configDataAbysslChallengeInfo.DT_StartTime.AddSeconds(abysslLevelOpenInfo.StartTime);
			}
		}
		return m_startTime;
	}

	public DateTime _0024cNE()
	{
		if (_0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			return _0024ZnE().DT_Endime;
		}
		return m_endTime;
	}

	public void _0024Nvc(AbysslChallengeOpenLevelInfo p1)
	{
		if (_0024PnE() != AbysslChallengeType.AbysslChallengeType_Hard)
		{
			return;
		}
		m_startTime = DateTime.MaxValue;
		m_endTime = DateTime.MinValue;
		m_affixIds.Clear();
		m_isOpen = false;
		ConfigDataAbysslChallengeInfo configDataAbysslChallengeInfo = _0024ZnE();
		if (p1 == null)
		{
			int num = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _0024qnE());
			m_startTime = configDataAbysslChallengeInfo.DT_HardStartTime.AddDays(num * configDataAbysslChallengeInfo.HardOpenPeriond);
			m_endTime = m_startTime.AddDays(configDataAbysslChallengeInfo.HardOpenPeriond);
			return;
		}
		long ticks = p1.StartTime.Ticks;
		if (p1.LevelId == _0024qnE())
		{
			m_isOpen = true;
			m_startTime = p1.StartTime;
			m_endTime = p1.EndTime;
			m_affixIds.AddRange(p1.AffixIds);
			if (m_version != ticks)
			{
				_0024mvc(ticks);
			}
			return;
		}
		int num2 = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == p1.LevelId);
		int num3 = configDataAbysslChallengeInfo.HardOpenList.FindIndex((int num4) => num4 == _0024qnE()) - num2;
		if (num3 < 0)
		{
			num3 = configDataAbysslChallengeInfo.HardOpenList.Count + num3;
		}
		m_startTime = p1.StartTime.AddDays(num3 * configDataAbysslChallengeInfo.HardOpenPeriond);
		m_endTime = m_startTime.AddDays(configDataAbysslChallengeInfo.HardOpenPeriond);
	}
}
