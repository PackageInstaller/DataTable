using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Guild.Base;

public class LBGuildExpeditionActivityBase : LBGuildActivityBase, ILBGuildExpeditionActivityBase, ILBGuildActivityBase
{
	protected GuildExpeditionActivityInfo m_readOnlyInfo;

	protected List<ILBExpeditionBossBase> m_lbExpeditionBoss = new List<ILBExpeditionBossBase>();

	protected ConfigDataGuildExpeditionInfo m_config;

	protected IGuildExpeditionActivityDataContainerBase m_dcBase;

	protected bool m_bossRewartStartFlag;

	public LBGuildExpeditionActivityBase(GuildExpeditionActivityInfo _1, IGuildEnvBase _1, IGuildContextEnvBase _1, IGuildExpeditionActivityDataContainerBase _1)
		: base(_1, _1, _1)
	{
		m_readOnlyInfo = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(_1.ActivityId);
		m_dcBase = _1;
	}

	public override bool _0024HAC()
	{
		if (!base._0024HAC())
		{
			return false;
		}
		m_lbExpeditionBoss.Clear();
		foreach (ExpeditionBossInfo expedtionInfo in m_readOnlyInfo.ExpedtionInfos)
		{
			ILBExpeditionBossBase item = _0024jAC(expedtionInfo);
			m_lbExpeditionBoss.Add(item);
		}
		DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
		if (m_lbExpeditionBoss.Count > 0)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
			if (currDateTime >= iLBExpeditionBossBase._0024waC())
			{
				m_bossRewartStartFlag = true;
			}
		}
		return true;
	}

	public override void _0024iAC()
	{
		DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
		base._0024iAC();
		_0024Qg(currDateTime);
		_0024rg(currDateTime);
	}

	public override void _0024IAC()
	{
		base._0024IAC();
		bool flag = _0024CAC();
		if (flag)
		{
			m_dcBase._0024OcC(_0024cAC());
		}
		DebugUtility._0024qdb("GuildExpedition Activity End,ID={0},IsAllBossFinish={1}, LevelId={2} GroupId={3}", m_envBase._0024wAC(), flag, _0024cAC(), _0024BAC());
	}

	public List<ILBExpeditionBossBase> _0024aAC()
	{
		return m_lbExpeditionBoss;
	}

	public ILBExpeditionBossBase _0024AAC(int _1)
	{
		return m_lbExpeditionBoss.Find((ILBExpeditionBossBase iLBExpeditionBossBase) => iLBExpeditionBossBase._0024SaC() == _1);
	}

	public ILBExpeditionBossBase _0024bAC()
	{
		if (m_lbExpeditionBoss.Count > 0)
		{
			return m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
		}
		return null;
	}

	public int _0024BAC()
	{
		return m_readOnlyInfo.BossGroupId;
	}

	public int _0024cAC()
	{
		return m_readOnlyInfo.BossLevelId;
	}

	public bool _0024CAC()
	{
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(m_readOnlyInfo.BossGroupId);
		if (configDataGuildBossGroupInfo == null)
		{
			DebugUtility._0024rdb("IsFinishAllBoss:GetConfigDataGuildBossGroupInfo Faild, BossGroupId={0}", m_readOnlyInfo.BossGroupId);
			return false;
		}
		if (configDataGuildBossGroupInfo.BossList.Count == m_lbExpeditionBoss.Count)
		{
			return m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1)._0024TaC();
		}
		return false;
	}

	public int _0024dAC()
	{
		int num = m_lbExpeditionBoss.Count;
		if (num > 0 && !m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1)._0024TaC())
		{
			num--;
		}
		return num;
	}

	public ConfigDataGuildExpeditionInfo _0024DAC()
	{
		return m_config;
	}

	public DateTime _0024eAC(DateTime _1)
	{
		return m_config._0024JIb(_1);
	}

	public DateTime _0024EAC(DateTime _1)
	{
		return m_config._0024kIb(_1);
	}

	public DateTime _0024fAC(DateTime _1)
	{
		return m_config._0024KIb(_1);
	}

	public virtual void _0024FAC()
	{
		foreach (ILBExpeditionBossBase item in _0024aAC())
		{
			item._0024ZaC();
		}
	}

	public bool _0024gAC(int _1, string _1)
	{
		if (_0024AAC(_1) == null)
		{
			return false;
		}
		m_dcBase._0024rcC(_0024KAC(), _1, _1);
		return true;
	}

	public bool _0024GAC(int _1, string _1)
	{
		if (_0024AAC(_1) == null)
		{
			return false;
		}
		m_dcBase._0024RcC(_0024KAC(), _1, _1);
		return true;
	}

	public void _0024hAC()
	{
		List<int> list = new List<int>();
		foreach (ILBExpeditionBossBase item in _0024aAC())
		{
			list.Add(item._0024SaC());
		}
		foreach (int item2 in list)
		{
			_0024kAC(item2);
		}
	}

	public DateTime _0024Pg()
	{
		return m_contextEnvBase.GetCurrDateTime();
	}

	public ILBExpeditionBossBase _0024qg(DateTime _1)
	{
		foreach (ILBExpeditionBossBase item in _0024aAC())
		{
			if (item._0024WaC(_1))
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024Qg(DateTime _1)
	{
		DateTime dateTime = _0024eAC(_1);
		DateTime dateTime2 = _0024EAC(_1);
		if (_1 < dateTime || _1 >= dateTime2 || _0024qg(_1) != null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = _0024bAC();
		if (iLBExpeditionBossBase != null && !iLBExpeditionBossBase._0024TaC())
		{
			return;
		}
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(m_readOnlyInfo.BossGroupId);
		if (configDataGuildBossGroupInfo == null)
		{
			DebugUtility._0024rdb("TickBossStart:GetConfigDataGuildBossGroupInfo Faild, BossGroupId={0}", m_readOnlyInfo.BossGroupId);
			return;
		}
		for (int i = 0; i < configDataGuildBossGroupInfo.BossList.Count; i++)
		{
			int num = configDataGuildBossGroupInfo.BossList.get_Item(i);
			ILBExpeditionBossBase _2 = _0024AAC(num);
			if (_2 == null)
			{
				_0024JAC(num, 0, dateTime, out _2);
				break;
			}
		}
	}

	protected void _0024rg(DateTime _1)
	{
		if (_1 >= _0024fAC(_1) && !m_bossRewartStartFlag)
		{
			if (m_lbExpeditionBoss.Count > 0)
			{
				ILBExpeditionBossBase iLBExpeditionBossBase = m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
				m_envBase._0024rbC(new GameEventDefault(GameEventIdDefine.GuildExpeditionBossRewardStart, _0024LAC(), iLBExpeditionBossBase._0024SaC()));
			}
			m_bossRewartStartFlag = true;
		}
	}

	protected virtual ILBExpeditionBossBase _0024jAC(ExpeditionBossInfo _1)
	{
		return new LBExpeditionBossBase(_1, this, m_contextEnvBase, m_envBase, m_dcBase);
	}

	protected virtual bool _0024JAC(int _1, int _1, DateTime _1, out ILBExpeditionBossBase _1)
	{
		ExpeditionBossInfo expeditionBossInfo = new ExpeditionBossInfo
		{
			BossId = _1,
			Fight = _1,
			FightStartTime = _1
		};
		_1 = _0024jAC(expeditionBossInfo);
		m_lbExpeditionBoss.Add(_1);
		m_dcBase._0024pcC(m_readOnlyIBasenfo.InstanceId, expeditionBossInfo);
		m_envBase._0024rbC(new GameEventDefault(GameEventIdDefine.GuildExpeditionBossFightStart, m_readOnlyIBasenfo.ActivityId, _1));
		DebugUtility._0024qdb("Guild Expedition Start New Boss,GuildId={0}, BossId={1} Fight={2}", m_envBase._0024wAC(), _1, _1);
		return true;
	}

	protected virtual void _0024kAC(int _1)
	{
		m_lbExpeditionBoss.Remove((ILBExpeditionBossBase iLBExpeditionBossBase) => iLBExpeditionBossBase._0024SaC() == _1);
		m_dcBase._0024PcC(_0024KAC(), _1);
	}
}
