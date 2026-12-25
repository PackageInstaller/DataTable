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

	public LBExpeditionBossBase(ExpeditionBossInfo p1, ILBGuildExpeditionActivityBase p2, IGuildContextEnvBase p3, IGuildEnvBase p4, IGuildExpeditionActivityDataContainerBase p5)
	{
		m_owner = p2;
		m_readOnlyInfo = p1;
		m_config = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(p1.BossId);
		m_envBase = p4;
		m_contextEnvBase = p3;
		m_dcBase = p5;
	}

	public int _0024NbC()
	{
		return m_readOnlyInfo.BossId;
	}

	public int _0024obC()
	{
		return m_readOnlyInfo.Fight;
	}

	public bool _0024ObC()
	{
		return m_readOnlyInfo.Fight >= m_config.Fight;
	}

	public int _0024PbC()
	{
		int num = _0024obC();
		int fight = _0024TbC().Fight;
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

	public int _0024pbC()
	{
		if (_0024ObC())
		{
			return m_config.DropReward;
		}
		int num = _0024obC();
		int fight = _0024TbC().Fight;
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

	public DateTime _0024qbC()
	{
		return m_readOnlyInfo.FightStartTime;
	}

	public DateTime _0024QbC()
	{
		if (!m_fightEndTime.HasValue)
		{
			m_fightEndTime = m_owner._0024ZbC(m_readOnlyInfo.FightStartTime);
		}
		return m_fightEndTime.Value;
	}

	public DateTime _0024rbC()
	{
		if (!m_rewardStartTime.HasValue)
		{
			m_rewardStartTime = m_owner._0024aBC(m_readOnlyInfo.FightStartTime);
		}
		return m_rewardStartTime.Value;
	}

	public bool _0024RbC(DateTime p1)
	{
		if (_0024qbC() <= p1)
		{
			return p1 < _0024QbC();
		}
		return false;
	}

	public bool _0024sbC(string p1)
	{
		return m_readOnlyInfo.GetRewardMembers.Contains(p1);
	}

	public bool _0024SbC(string p1)
	{
		return m_readOnlyInfo.FightMemebers.Contains(p1);
	}

	public List<GuildExpeditionFightInfo> _0024tbC()
	{
		return m_readOnlyInfo.ExpeditionFightRecords;
	}

	public ConfigDataGuildExpeditionBossInfo _0024TbC()
	{
		return m_config;
	}

	public void _0024ubC(int p1, GuildExpeditionFightInfo p2 = null)
	{
		m_dcBase._0024ldC(m_owner._0024FBC(), _0024NbC(), p1, p2);
	}

	public void _0024UbC()
	{
		if (!_0024ObC())
		{
			DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
			DateTime p = m_owner._0024zbC(currDateTime);
			m_dcBase._0024ndC(m_owner._0024FBC(), _0024NbC(), p);
			m_rewardStartTime = null;
			m_fightEndTime = null;
		}
	}

	public ExpeditionBossInfo _0024pg()
	{
		return m_readOnlyInfo;
	}
}
