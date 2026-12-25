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

	public LBGuildExpeditionActivityBase(GuildExpeditionActivityInfo p1, IGuildEnvBase p2, IGuildContextEnvBase p3, IGuildExpeditionActivityDataContainerBase p4)
		: base(p1, p3, p2)
	{
		m_readOnlyInfo = p1;
		m_config = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(p1.ActivityId);
		m_dcBase = p4;
	}

	public override bool _0024CBC()
	{
		if (!base._0024CBC())
		{
			return false;
		}
		m_lbExpeditionBoss.Clear();
		foreach (ExpeditionBossInfo expedtionInfo in m_readOnlyInfo.ExpedtionInfos)
		{
			ILBExpeditionBossBase item = _0024eBC(expedtionInfo);
			m_lbExpeditionBoss.Add(item);
		}
		DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
		if (m_lbExpeditionBoss.Count > 0)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
			if (currDateTime >= iLBExpeditionBossBase._0024rbC())
			{
				m_bossRewartStartFlag = true;
			}
		}
		return true;
	}

	public override void _0024dBC()
	{
		DateTime currDateTime = m_contextEnvBase.GetCurrDateTime();
		base._0024dBC();
		_0024Qg(currDateTime);
		_0024rg(currDateTime);
	}

	public override void _0024DBC()
	{
		base._0024DBC();
		bool flag = _0024XbC();
		if (flag)
		{
			m_dcBase._0024JdC(_0024xbC());
		}
		DebugUtility._0024VDb("GuildExpedition Activity End,ID={0},IsAllBossFinish={1}, LevelId={2} GroupId={3}", m_envBase._0024rBC(), flag, _0024xbC(), _0024WbC());
	}

	public List<ILBExpeditionBossBase> _0024vbC()
	{
		return m_lbExpeditionBoss;
	}

	public ILBExpeditionBossBase _0024VbC(int p1)
	{
		return m_lbExpeditionBoss.Find((ILBExpeditionBossBase iLBExpeditionBossBase) => iLBExpeditionBossBase._0024NbC() == p1);
	}

	public ILBExpeditionBossBase _0024wbC()
	{
		if (m_lbExpeditionBoss.Count > 0)
		{
			return m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
		}
		return null;
	}

	public int _0024WbC()
	{
		return m_readOnlyInfo.BossGroupId;
	}

	public int _0024xbC()
	{
		return m_readOnlyInfo.BossLevelId;
	}

	public bool _0024XbC()
	{
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(m_readOnlyInfo.BossGroupId);
		if (configDataGuildBossGroupInfo == null)
		{
			DebugUtility._0024WDb("IsFinishAllBoss:GetConfigDataGuildBossGroupInfo Faild, BossGroupId={0}", m_readOnlyInfo.BossGroupId);
			return false;
		}
		if (configDataGuildBossGroupInfo.BossList.Count == m_lbExpeditionBoss.Count)
		{
			return m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1)._0024ObC();
		}
		return false;
	}

	public int _0024ybC()
	{
		int num = m_lbExpeditionBoss.Count;
		if (num > 0 && !m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1)._0024ObC())
		{
			num--;
		}
		return num;
	}

	public ConfigDataGuildExpeditionInfo _0024YbC()
	{
		return m_config;
	}

	public DateTime _0024zbC(DateTime p1)
	{
		return m_config._0024Pjb(p1);
	}

	public DateTime _0024ZbC(DateTime p1)
	{
		return m_config._0024qjb(p1);
	}

	public DateTime _0024aBC(DateTime p1)
	{
		return m_config._0024Qjb(p1);
	}

	public virtual void _0024ABC()
	{
		foreach (ILBExpeditionBossBase item in _0024vbC())
		{
			item._0024UbC();
		}
	}

	public bool _0024bBC(int p1, string p2)
	{
		if (_0024VbC(p1) == null)
		{
			return false;
		}
		m_dcBase._0024mdC(_0024FBC(), p1, p2);
		return true;
	}

	public bool _0024BBC(int p1, string p2)
	{
		if (_0024VbC(p1) == null)
		{
			return false;
		}
		m_dcBase._0024MdC(_0024FBC(), p1, p2);
		return true;
	}

	public void _0024cBC()
	{
		List<int> list = new List<int>();
		foreach (ILBExpeditionBossBase item in _0024vbC())
		{
			list.Add(item._0024NbC());
		}
		foreach (int item2 in list)
		{
			_0024fBC(item2);
		}
	}

	public DateTime _0024Pg()
	{
		return m_contextEnvBase.GetCurrDateTime();
	}

	public ILBExpeditionBossBase _0024qg(DateTime p1)
	{
		foreach (ILBExpeditionBossBase item in _0024vbC())
		{
			if (item._0024RbC(p1))
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024Qg(DateTime p1)
	{
		DateTime dateTime = _0024zbC(p1);
		DateTime dateTime2 = _0024ZbC(p1);
		if (p1 < dateTime || p1 >= dateTime2 || _0024qg(p1) != null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = _0024wbC();
		if (iLBExpeditionBossBase != null && !iLBExpeditionBossBase._0024ObC())
		{
			return;
		}
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(m_readOnlyInfo.BossGroupId);
		if (configDataGuildBossGroupInfo == null)
		{
			DebugUtility._0024WDb("TickBossStart:GetConfigDataGuildBossGroupInfo Faild, BossGroupId={0}", m_readOnlyInfo.BossGroupId);
			return;
		}
		for (int i = 0; i < configDataGuildBossGroupInfo.BossList.Count; i++)
		{
			int p2 = configDataGuildBossGroupInfo.BossList.get_Item(i);
			ILBExpeditionBossBase p3 = _0024VbC(p2);
			if (p3 == null)
			{
				_0024EBC(p2, 0, dateTime, out p3);
				break;
			}
		}
	}

	protected void _0024rg(DateTime p1)
	{
		if (p1 >= _0024aBC(p1) && !m_bossRewartStartFlag)
		{
			if (m_lbExpeditionBoss.Count > 0)
			{
				ILBExpeditionBossBase iLBExpeditionBossBase = m_lbExpeditionBoss.get_Item(m_lbExpeditionBoss.Count - 1);
				m_envBase._0024mcC(new GameEventDefault(GameEventIdDefine.GuildExpeditionBossRewardStart, _0024GBC(), iLBExpeditionBossBase._0024NbC()));
			}
			m_bossRewartStartFlag = true;
		}
	}

	protected virtual ILBExpeditionBossBase _0024eBC(ExpeditionBossInfo p1)
	{
		return new LBExpeditionBossBase(p1, this, m_contextEnvBase, m_envBase, m_dcBase);
	}

	protected virtual bool _0024EBC(int p1, int p2, DateTime p3, out ILBExpeditionBossBase p4)
	{
		ExpeditionBossInfo expeditionBossInfo = new ExpeditionBossInfo
		{
			BossId = p1,
			Fight = p2,
			FightStartTime = p3
		};
		p4 = _0024eBC(expeditionBossInfo);
		m_lbExpeditionBoss.Add(p4);
		m_dcBase._0024kdC(m_readOnlyIBasenfo.InstanceId, expeditionBossInfo);
		m_envBase._0024mcC(new GameEventDefault(GameEventIdDefine.GuildExpeditionBossFightStart, m_readOnlyIBasenfo.ActivityId, p1));
		DebugUtility._0024VDb("Guild Expedition Start New Boss,GuildId={0}, BossId={1} Fight={2}", m_envBase._0024rBC(), p1, p2);
		return true;
	}

	protected virtual void _0024fBC(int p1)
	{
		m_lbExpeditionBoss.Remove((ILBExpeditionBossBase iLBExpeditionBossBase) => iLBExpeditionBossBase._0024NbC() == p1);
		m_dcBase._0024KdC(_0024FBC(), p1);
	}
}
