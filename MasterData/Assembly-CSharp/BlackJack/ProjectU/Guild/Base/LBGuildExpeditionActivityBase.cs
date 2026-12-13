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

	public override bool _0024Lwc()
	{
		if (!base._0024Lwc())
		{
			return false;
		}
		m_lbExpeditionBoss.Clear();
		foreach (ExpeditionBossInfo expedtionInfo in m_readOnlyInfo.ExpedtionInfos)
		{
			ILBExpeditionBossBase item = _0024nwc(expedtionInfo);
			m_lbExpeditionBoss.Add(item);
		}
		DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
		if (m_lbExpeditionBoss.Count > 0)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
			if (currDateTime >= iLBExpeditionBossBase._0024awc())
			{
				m_bossRewartStartFlag = true;
			}
		}
		return true;
	}

	public override void _0024mwc()
	{
		DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
		base._0024mwc();
		_0024qg(currDateTime);
		_0024Qg(currDateTime);
	}

	public override void _0024Mwc()
	{
		base._0024Mwc();
		bool flag = _0024Gwc();
		if (flag)
		{
			m_dcBase._0024SXc(_0024gwc());
		}
		DebugUtility._0024Odb("GuildExpedition Activity End,ID={0},IsAllBossFinish={1}, LevelId={2} GroupId={3}", m_envBase._0024aWc(), flag, _0024gwc(), _0024Fwc());
	}

	public List<ILBExpeditionBossBase> _0024ewc()
	{
		return m_lbExpeditionBoss;
	}

	public ILBExpeditionBossBase _0024Ewc(int _1)
	{
		return m_lbExpeditionBoss.Find((ILBExpeditionBossBase iLBExpeditionBossBase) => iLBExpeditionBossBase._0024WVc() == _1);
	}

	public ILBExpeditionBossBase _0024fwc()
	{
		if (m_lbExpeditionBoss.Count > 0)
		{
			return m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
		}
		return null;
	}

	public int _0024Fwc()
	{
		return m_readOnlyInfo.BossGroupId;
	}

	public int _0024gwc()
	{
		return m_readOnlyInfo.BossLevelId;
	}

	public bool _0024Gwc()
	{
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(m_readOnlyInfo.BossGroupId);
		if (configDataGuildBossGroupInfo == null)
		{
			DebugUtility._0024Pdb("IsFinishAllBoss:GetConfigDataGuildBossGroupInfo Faild, BossGroupId={0}", m_readOnlyInfo.BossGroupId);
			return false;
		}
		if (configDataGuildBossGroupInfo.BossList.Count == m_lbExpeditionBoss.Count)
		{
			return m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1)._0024XVc();
		}
		return false;
	}

	public int _0024hwc()
	{
		int num = m_lbExpeditionBoss.Count;
		if (num > 0 && !m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1)._0024XVc())
		{
			num--;
		}
		return num;
	}

	public ConfigDataGuildExpeditionInfo _0024Hwc()
	{
		return m_config;
	}

	public DateTime _0024iwc(DateTime _1)
	{
		return m_config._0024hIb(_1);
	}

	public DateTime _0024Iwc(DateTime _1)
	{
		return m_config._0024HIb(_1);
	}

	public DateTime _0024jwc(DateTime _1)
	{
		return m_config._0024iIb(_1);
	}

	public virtual void _0024Jwc()
	{
		foreach (ILBExpeditionBossBase item in _0024ewc())
		{
			item._0024Dwc();
		}
	}

	public bool _0024kwc(int _1, string _1)
	{
		if (_0024Ewc(_1) == null)
		{
			return false;
		}
		m_dcBase._0024vXc(_0024Owc(), _1, _1);
		return true;
	}

	public bool _0024Kwc(int _1, string _1)
	{
		if (_0024Ewc(_1) == null)
		{
			return false;
		}
		m_dcBase._0024VXc(_0024Owc(), _1, _1);
		return true;
	}

	public void _0024lwc()
	{
		List<int> list = new List<int>();
		foreach (ILBExpeditionBossBase item in _0024ewc())
		{
			list.Add(item._0024WVc());
		}
		foreach (int item2 in list)
		{
			_0024owc(item2);
		}
	}

	public DateTime _0024pg()
	{
		return m_contextEnvBase.GetCurrDateTime();
	}

	public ILBExpeditionBossBase _0024Pg(DateTime _1)
	{
		foreach (ILBExpeditionBossBase item in _0024ewc())
		{
			if (item._0024Awc(_1))
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024qg(DateTime _1)
	{
		DateTime dateTime = _0024iwc(_1);
		DateTime dateTime2 = _0024Iwc(_1);
		if (_1 < dateTime || _1 >= dateTime2 || _0024Pg(_1) != null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = _0024fwc();
		if (iLBExpeditionBossBase != null && !iLBExpeditionBossBase._0024XVc())
		{
			return;
		}
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(m_readOnlyInfo.BossGroupId);
		if (configDataGuildBossGroupInfo == null)
		{
			DebugUtility._0024Pdb("TickBossStart:GetConfigDataGuildBossGroupInfo Faild, BossGroupId={0}", m_readOnlyInfo.BossGroupId);
			return;
		}
		for (int i = 0; i < configDataGuildBossGroupInfo.BossList.Count; i++)
		{
			int num = configDataGuildBossGroupInfo.BossList.get_Item(i);
			ILBExpeditionBossBase _2 = _0024Ewc(num);
			if (_2 == null)
			{
				_0024Nwc(num, 0, dateTime, out _2);
				break;
			}
		}
	}

	protected void _0024Qg(DateTime _1)
	{
		if (_1 >= _0024jwc(_1) && !m_bossRewartStartFlag)
		{
			if (m_lbExpeditionBoss.Count > 0)
			{
				ILBExpeditionBossBase iLBExpeditionBossBase = m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
				m_envBase._0024vWc(new GameEventDefault(GameEventIdDefine.GuildExpeditionBossRewardStart, _0024Pwc(), iLBExpeditionBossBase._0024WVc()));
			}
			m_bossRewartStartFlag = true;
		}
	}

	protected virtual ILBExpeditionBossBase _0024nwc(ExpeditionBossInfo _1)
	{
		return new LBExpeditionBossBase(_1, this, m_contextEnvBase, m_envBase, m_dcBase);
	}

	protected virtual bool _0024Nwc(int _1, int _1, DateTime _1, out ILBExpeditionBossBase _1)
	{
		ExpeditionBossInfo expeditionBossInfo = new ExpeditionBossInfo
		{
			BossId = _1,
			Fight = _1,
			FightStartTime = _1
		};
		_1 = _0024nwc(expeditionBossInfo);
		m_lbExpeditionBoss.Add(_1);
		m_dcBase._0024tXc(m_readOnlyIBasenfo.InstanceId, expeditionBossInfo);
		m_envBase._0024vWc(new GameEventDefault(GameEventIdDefine.GuildExpeditionBossFightStart, m_readOnlyIBasenfo.ActivityId, _1));
		DebugUtility._0024Odb("Guild Expedition Start New Boss,GuildId={0}, BossId={1} Fight={2}", m_envBase._0024aWc(), _1, _1);
		return true;
	}

	protected virtual void _0024owc(int _1)
	{
		m_lbExpeditionBoss.Remove((ILBExpeditionBossBase iLBExpeditionBossBase) => iLBExpeditionBossBase._0024WVc() == _1);
		m_dcBase._0024TXc(_0024Owc(), _1);
	}
}
