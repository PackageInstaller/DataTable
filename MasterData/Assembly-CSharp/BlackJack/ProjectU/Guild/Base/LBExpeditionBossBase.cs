using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class LBExpeditionBossBase : ILBExpeditionBossBase
{
	protected ExpeditionBossInfo m_readOnlyInfo;

	protected ILBGuildExpeditionActivityBase m_owner;

	protected IGuildContextEnvBase m_contextEnvBase;

	protected IGuildExpeditionActivityDataContainerBase m_dcBase;

	protected ConfigDataGuildExpeditionBossInfo m_config;

	protected IGuildEnvBase m_envBase;

	protected DateTime? m_fightEndTime;

	protected DateTime? m_rewardStartTime;

	public LBExpeditionBossBase(ExpeditionBossInfo _1, ILBGuildExpeditionActivityBase _1, IGuildContextEnvBase _1, IGuildEnvBase _1, IGuildExpeditionActivityDataContainerBase _1)
	{
		m_owner = _1;
		m_readOnlyInfo = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(_1.BossId);
		m_envBase = _1;
		m_contextEnvBase = _1;
		m_dcBase = _1;
	}

	public int _0024SaC()
	{
		return m_readOnlyInfo.BossId;
	}

	public int _0024taC()
	{
		return m_readOnlyInfo.Fight;
	}

	public bool _0024TaC()
	{
		return m_readOnlyInfo.Fight >= m_config.Fight;
	}

	public int _0024UaC()
	{
		int num = _0024taC();
		int fight = _0024YaC().Fight;
		int num2 = (int)((double)fight * 0.3);
		int num3 = (int)((double)fight * 0.6);
		if (num < num2)
		{
			return 0;
		}
		if (num <= num3)
		{
			return 1;
		}
		if (num < fight)
		{
			return 2;
		}
		return 3;
	}

	public int _0024uaC()
	{
		if (_0024TaC())
		{
			return m_config.DropReward;
		}
		int num = _0024taC();
		int fight = _0024YaC().Fight;
		int num2 = (int)((double)fight * 0.3);
		int num3 = (int)((double)fight * 0.6);
		if (num <= num2)
		{
			return m_config.DropReward0;
		}
		if (num <= num3)
		{
			return m_config.DropReward3;
		}
		return m_config.DropReward6;
	}

	public DateTime _0024vaC()
	{
		return m_readOnlyInfo.FightStartTime;
	}

	public DateTime _0024VaC()
	{
		if (!m_fightEndTime.HasValue)
		{
			m_fightEndTime = m_owner._0024EAC(m_readOnlyInfo.FightStartTime);
		}
		return m_fightEndTime.Value;
	}

	public DateTime _0024waC()
	{
		if (!m_rewardStartTime.HasValue)
		{
			m_rewardStartTime = m_owner._0024fAC(m_readOnlyInfo.FightStartTime);
		}
		return m_rewardStartTime.Value;
	}

	public bool _0024WaC(DateTime _1)
	{
		if (_0024vaC() <= _1)
		{
			return _1 < _0024VaC();
		}
		return false;
	}

	public bool _0024xaC(string _1)
	{
		return m_readOnlyInfo.GetRewardMembers.Contains(_1);
	}

	public bool _0024XaC(string _1)
	{
		return m_readOnlyInfo.FightMemebers.Contains(_1);
	}

	public List<GuildExpeditionFightInfo> _0024yaC()
	{
		return m_readOnlyInfo.ExpeditionFightRecords;
	}

	public ConfigDataGuildExpeditionBossInfo _0024YaC()
	{
		return m_config;
	}

	public void _0024zaC(int _1, GuildExpeditionFightInfo _1 = null)
	{
		m_dcBase._0024qcC(m_owner._0024KAC(), _0024SaC(), _1, _1);
	}

	public void _0024ZaC()
	{
		if (!_0024TaC())
		{
			DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
			DateTime dateTime = m_owner._0024eAC(currDateTime);
			m_dcBase._0024scC(m_owner._0024KAC(), _0024SaC(), dateTime);
			m_rewardStartTime = null;
			m_fightEndTime = null;
		}
	}

	public ExpeditionBossInfo _0024pg()
	{
		return m_readOnlyInfo;
	}
}
