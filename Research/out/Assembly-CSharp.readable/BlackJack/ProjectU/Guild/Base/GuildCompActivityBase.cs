using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompActivityBase : GuildCompBase, IGuildCompActivityBase, IGuildCompBase, IGuildActivityBase
{
	protected IGuildActivityDataContainerBase m_dcBase;

	protected List<ILBGuildActivityBase> m_lbGuildActivitys = new List<ILBGuildActivityBase>();

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildMembersBase m_compMembersBase;

	protected IGuildCompEventDispatcherBase m_compEventDispatcherBase;

	protected IGuildEnvBase m_envBase;

	protected IGuildContextEnvBase m_contextEnvBase;

	protected GuildCompActivityBase(IGuildCompOwner p1, IGuildActivityDataContainerBase p2, IGuildEnvBase p3, IGuildContextEnvBase p4)
		: base(p1)
	{
		m_dcBase = p2;
		m_contextEnvBase = p4;
		m_envBase = p3;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_lbGuildActivitys.Clear();
		m_compBasicBase = m_owner._0024cdC();
		m_compMembersBase = m_owner._0024CdC();
		m_compEventDispatcherBase = m_owner._0024fdC();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_compEventDispatcherBase._0024gcC(() =>
		{
			_0024mBC()?._0024ABC();
		});
		m_compEventDispatcherBase._0024HcC((GuildMemberInfo guildMemberInfo, GuildMemberQuitReasonType guildMemberQuitReasonType) =>
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024mBC();
			if (iLBGuildExpeditionActivityBase != null)
			{
				ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024wbC();
				if (iLBExpeditionBossBase != null)
				{
					DateTime p2 = m_compBasicBase._0024xBC();
					if (iLBExpeditionBossBase._0024RbC(p2))
					{
						iLBGuildExpeditionActivityBase._0024bBC(iLBExpeditionBossBase._0024NbC(), guildMemberInfo.UserId);
					}
				}
			}
		});
		List<ulong> list = new List<ulong>();
		foreach (GuildActivityInfo item in m_dcBase._0024NdC())
		{
			if (!_0024OBC(item, out var p))
			{
				list.Add(item.InstanceId);
			}
			else
			{
				_0024PBC(p);
			}
		}
		foreach (ulong item2 in list)
		{
			m_dcBase._0024OdC(item2);
		}
		return true;
	}

	public override bool Tick()
	{
		m_contextEnvBase.GetCurrDateTime();
		List<ulong> list = new List<ulong>();
		foreach (ILBGuildActivityBase lbGuildActivity in m_lbGuildActivitys)
		{
			list.Add(lbGuildActivity._0024FBC());
		}
		foreach (ulong item in list)
		{
			ILBGuildActivityBase iLBGuildActivityBase = _0024NBC(item);
			if (iLBGuildActivityBase != null)
			{
				iLBGuildActivityBase._0024dBC();
				if (iLBGuildActivityBase._0024IBC())
				{
					_0024qBC(iLBGuildActivityBase);
					_0024nBC(iLBGuildActivityBase._0024FBC());
				}
			}
		}
		return true;
	}

	public bool _0024jBC(string p1, ulong p2, int p3, int p4, IEnumerable<int> p5, out int p6)
	{
		if (!_0024oBC(p1, p2, p3, out p6))
		{
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024mBC();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024VbC(p3);
		GuildExpeditionFightInfo guildExpeditionFightInfo = new GuildExpeditionFightInfo
		{
			Fight = p4,
			UserId = p1
		};
		guildExpeditionFightInfo.Characters.AddRange(p5);
		iLBExpeditionBossBase._0024ubC(p4, guildExpeditionFightInfo);
		m_owner._0024EdC()._0024mcC(new GameEventDefault(GameEventIdDefine.JoinGuildExpedition, iLBGuildExpeditionActivityBase._0024GBC(), p3));
		return true;
	}

	public bool _0024JBC(string p1, ulong p2, int p3, out int p4)
	{
		p4 = 0;
		if (p2 == 0 || p3 <= 0)
		{
			p4 = -33;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			p4 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024FBC() != p2)
		{
			p4 = -33;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024VbC(p3);
		if (iLBExpeditionBossBase == null)
		{
			p4 = 6156;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024xBC();
		if (iLBExpeditionBossBase._0024rbC() > dateTime)
		{
			p4 = 6154;
			return false;
		}
		if (!iLBExpeditionBossBase._0024SbC(p1))
		{
			p4 = 6155;
			return false;
		}
		if (iLBExpeditionBossBase._0024sbC(p1))
		{
			p4 = 6157;
			return false;
		}
		return true;
	}

	public bool _0024kBC(string p1, ulong p2, int p3)
	{
		m_dcBase._0024LdC(p2, p3, p1);
		return true;
	}

	public void _0024KBC(int p1)
	{
		m_dcBase._0024JdC(p1);
	}

	public int _0024lBC()
	{
		return _0024mBC()?._0024ybC() ?? 0;
	}

	public ILBGuildActivityBase _0024LBC(GuildActivityType p1)
	{
		return m_lbGuildActivitys.Find((ILBGuildActivityBase iLBGuildActivityBase) => iLBGuildActivityBase._0024gBC() == p1);
	}

	public ILBGuildExpeditionActivityBase _0024mBC()
	{
		return _0024LBC(GuildActivityType.GuildActivityType_ExpeditionFight) as ILBGuildExpeditionActivityBase;
	}

	public bool _0024MBC(GuildActivityType p1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024LBC(p1);
		if (iLBGuildActivityBase == null)
		{
			return false;
		}
		return _0024nBC(iLBGuildActivityBase._0024FBC());
	}

	public bool _0024nBC(ulong p1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024NBC(p1);
		if (iLBGuildActivityBase == null)
		{
			return false;
		}
		m_dcBase._0024OdC(p1);
		m_lbGuildActivitys.Remove(iLBGuildActivityBase);
		return true;
	}

	public ILBGuildActivityBase _0024NBC(ulong p1)
	{
		return m_lbGuildActivitys.Find((ILBGuildActivityBase iLBGuildActivityBase) => iLBGuildActivityBase._0024FBC() == p1);
	}

	public bool _0024oBC(string p1, ulong p2, int p3, out int p4)
	{
		p4 = 0;
		if (p2 == 0 || p3 <= 0)
		{
			p4 = -33;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			p4 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024FBC() != p2)
		{
			p4 = -33;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024VbC(p3);
		if (iLBExpeditionBossBase == null)
		{
			p4 = 6151;
			return false;
		}
		DateTime p5 = m_compBasicBase._0024xBC();
		if (!iLBExpeditionBossBase._0024RbC(p5))
		{
			p4 = 6151;
			return false;
		}
		if (iLBExpeditionBossBase._0024SbC(p1))
		{
			p4 = 6134;
			return false;
		}
		return true;
	}

	protected virtual bool _0024OBC(GuildActivityInfo p1, out ILBGuildActivityBase p2)
	{
		p2 = null;
		if (p1.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight)
		{
			if (ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(p1.ActivityId) == null)
			{
				DebugUtility._0024WDb("Guild GetConfigDataGuildExpeditionInfo Failed,ID={0}", p1.ActivityId);
				return false;
			}
			p2 = _0024pBC(p1 as GuildExpeditionActivityInfo);
			if (p2 == null)
			{
				return false;
			}
			if (!p2._0024CBC())
			{
				DebugUtility._0024WDb("BuildGuildActivityFactory Init Failed,ID={0}", p1.ActivityId);
				return false;
			}
			return true;
		}
		return false;
	}

	protected virtual ILBGuildExpeditionActivityBase _0024pBC(GuildExpeditionActivityInfo p1)
	{
		return new LBGuildExpeditionActivityBase(p1, m_envBase, m_contextEnvBase, m_dcBase);
	}

	protected virtual bool _0024PBC(ILBGuildActivityBase p1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024LBC(p1._0024gBC());
		if (iLBGuildActivityBase != null)
		{
			DebugUtility._0024WDb("AddLBGuildActivity Failed,Exists Already ActivityId={0} InstanceId={1}", iLBGuildActivityBase._0024GBC(), iLBGuildActivityBase._0024FBC());
			return false;
		}
		m_lbGuildActivitys.Add(p1);
		return true;
	}

	protected virtual void _0024qBC(ILBGuildActivityBase p1)
	{
		DebugUtility._0024VDb("Guild Activity End, GuildId={0} ActivityId={1} ActivityType={2}", m_compBasicBase._0024rBC(), p1._0024GBC(), p1._0024gBC());
		p1._0024DBC();
	}

	protected virtual void _0024QBC()
	{
		_0024mBC()?._0024ABC();
	}

	protected void _0024Sg(GuildMemberInfo p1, GuildMemberQuitReasonType p2)
	{
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024wbC();
		if (iLBExpeditionBossBase != null)
		{
			DateTime p3 = m_compBasicBase._0024xBC();
			if (iLBExpeditionBossBase._0024RbC(p3))
			{
				iLBGuildExpeditionActivityBase._0024bBC(iLBExpeditionBossBase._0024NbC(), p1.UserId);
			}
		}
	}
}
