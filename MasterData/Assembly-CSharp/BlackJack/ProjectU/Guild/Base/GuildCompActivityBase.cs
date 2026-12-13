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

	protected GuildCompActivityBase(IGuildCompOwner _1, IGuildActivityDataContainerBase _1, IGuildEnvBase _1, IGuildContextEnvBase _1)
		: base(_1)
	{
		m_dcBase = _1;
		m_contextEnvBase = _1;
		m_envBase = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_lbGuildActivitys.Clear();
		m_compBasicBase = m_owner._0024hcC();
		m_compMembersBase = m_owner._0024HcC();
		m_compEventDispatcherBase = m_owner._0024kcC();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_compEventDispatcherBase._0024lbC(() =>
		{
			_0024rAC()?._0024FAC();
		});
		m_compEventDispatcherBase._0024MbC((GuildMemberInfo guildMemberInfo, GuildMemberQuitReasonType guildMemberQuitReasonType) =>
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024rAC();
			if (iLBGuildExpeditionActivityBase != null)
			{
				ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024bAC();
				if (iLBExpeditionBossBase != null)
				{
					DateTime dateTime = m_compBasicBase._0024cbC();
					if (iLBExpeditionBossBase._0024WaC(dateTime))
					{
						iLBGuildExpeditionActivityBase._0024gAC(iLBExpeditionBossBase._0024SaC(), guildMemberInfo.UserId);
					}
				}
			}
		});
		List<ulong> list = new List<ulong>();
		foreach (GuildActivityInfo item in m_dcBase._0024ScC())
		{
			if (!_0024TAC(item, out var ))
			{
				list.Add(item.InstanceId);
			}
			else
			{
				_0024UAC();
			}
		}
		foreach (ulong item2 in list)
		{
			m_dcBase._0024TcC(item2);
		}
		return true;
	}

	public override bool Tick()
	{
		m_contextEnvBase.GetCurrDateTime();
		List<ulong> list = new List<ulong>();
		foreach (ILBGuildActivityBase lbGuildActivity in m_lbGuildActivitys)
		{
			list.Add(lbGuildActivity._0024KAC());
		}
		foreach (ulong item in list)
		{
			ILBGuildActivityBase iLBGuildActivityBase = _0024SAC(item);
			if (iLBGuildActivityBase != null)
			{
				iLBGuildActivityBase._0024iAC();
				if (iLBGuildActivityBase._0024NAC())
				{
					_0024vAC(iLBGuildActivityBase);
					_0024sAC(iLBGuildActivityBase._0024KAC());
				}
			}
		}
		return true;
	}

	public bool _0024oAC(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024tAC(_1, _1, _1, out _1))
		{
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024rAC();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024AAC(_1);
		GuildExpeditionFightInfo guildExpeditionFightInfo = new GuildExpeditionFightInfo
		{
			Fight = _1,
			UserId = _1
		};
		guildExpeditionFightInfo.Characters.AddRange(_1);
		iLBExpeditionBossBase._0024zaC(_1, guildExpeditionFightInfo);
		m_owner._0024JcC()._0024rbC(new GameEventDefault(GameEventIdDefine.JoinGuildExpedition, iLBGuildExpeditionActivityBase._0024LAC(), _1));
		return true;
	}

	public bool _0024OAC(string _1, ulong _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == 0 || _1 <= 0)
		{
			_1 = -33;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024KAC() != _1)
		{
			_1 = -33;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024AAC(_1);
		if (iLBExpeditionBossBase == null)
		{
			_1 = 6156;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024cbC();
		if (iLBExpeditionBossBase._0024waC() > dateTime)
		{
			_1 = 6154;
			return false;
		}
		if (!iLBExpeditionBossBase._0024XaC(_1))
		{
			_1 = 6155;
			return false;
		}
		if (iLBExpeditionBossBase._0024xaC(_1))
		{
			_1 = 6157;
			return false;
		}
		return true;
	}

	public bool _0024pAC(string _1, ulong _1, int _1)
	{
		m_dcBase._0024QcC(_1, _1, _1);
		return true;
	}

	public void _0024PAC(int _1)
	{
		m_dcBase._0024OcC(_1);
	}

	public int _0024qAC()
	{
		return _0024rAC()?._0024dAC() ?? 0;
	}

	public ILBGuildActivityBase _0024QAC(GuildActivityType _1)
	{
		return m_lbGuildActivitys.Find((ILBGuildActivityBase iLBGuildActivityBase) => iLBGuildActivityBase._0024lAC() == _1);
	}

	public ILBGuildExpeditionActivityBase _0024rAC()
	{
		return _0024QAC(GuildActivityType.GuildActivityType_ExpeditionFight) as ILBGuildExpeditionActivityBase;
	}

	public bool _0024RAC(GuildActivityType _1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024QAC(_1);
		if (iLBGuildActivityBase == null)
		{
			return false;
		}
		return _0024sAC(iLBGuildActivityBase._0024KAC());
	}

	public bool _0024sAC(ulong _1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024SAC(_1);
		if (iLBGuildActivityBase == null)
		{
			return false;
		}
		m_dcBase._0024TcC(_1);
		m_lbGuildActivitys.Remove(iLBGuildActivityBase);
		return true;
	}

	public ILBGuildActivityBase _0024SAC(ulong _1)
	{
		return m_lbGuildActivitys.Find((ILBGuildActivityBase iLBGuildActivityBase) => iLBGuildActivityBase._0024KAC() == _1);
	}

	public bool _0024tAC(string _1, ulong _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == 0 || _1 <= 0)
		{
			_1 = -33;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024KAC() != _1)
		{
			_1 = -33;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024AAC(_1);
		if (iLBExpeditionBossBase == null)
		{
			_1 = 6151;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024cbC();
		if (!iLBExpeditionBossBase._0024WaC(dateTime))
		{
			_1 = 6151;
			return false;
		}
		if (iLBExpeditionBossBase._0024XaC(_1))
		{
			_1 = 6134;
			return false;
		}
		return true;
	}

	protected virtual bool _0024TAC(GuildActivityInfo _1, out ILBGuildActivityBase _1)
	{
		_1 = null;
		if (_1.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight)
		{
			if (ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(_1.ActivityId) == null)
			{
				DebugUtility._0024rdb("Guild GetConfigDataGuildExpeditionInfo Failed,ID={0}", _1.ActivityId);
				return false;
			}
			_1 = _0024uAC(_1 as GuildExpeditionActivityInfo);
			if (_1 == null)
			{
				return false;
			}
			if (!_1._0024HAC())
			{
				DebugUtility._0024rdb("BuildGuildActivityFactory Init Failed,ID={0}", _1.ActivityId);
				return false;
			}
			return true;
		}
		return false;
	}

	protected virtual ILBGuildExpeditionActivityBase _0024uAC(GuildExpeditionActivityInfo _1)
	{
		return new LBGuildExpeditionActivityBase(_1, m_envBase, m_contextEnvBase, m_dcBase);
	}

	protected virtual bool _0024UAC(ILBGuildActivityBase _1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024QAC(_1._0024lAC());
		if (iLBGuildActivityBase != null)
		{
			DebugUtility._0024rdb("AddLBGuildActivity Failed,Exists Already ActivityId={0} InstanceId={1}", iLBGuildActivityBase._0024LAC(), iLBGuildActivityBase._0024KAC());
			return false;
		}
		m_lbGuildActivitys.Add(_1);
		return true;
	}

	protected virtual void _0024vAC(ILBGuildActivityBase _1)
	{
		DebugUtility._0024qdb("Guild Activity End, GuildId={0} ActivityId={1} ActivityType={2}", m_compBasicBase._0024wAC(), _1._0024LAC(), _1._0024lAC());
		_1._0024IAC();
	}

	protected virtual void _0024VAC()
	{
		_0024rAC()?._0024FAC();
	}

	protected void _0024Sg(GuildMemberInfo _1, GuildMemberQuitReasonType _1)
	{
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024bAC();
		if (iLBExpeditionBossBase != null)
		{
			DateTime dateTime = m_compBasicBase._0024cbC();
			if (iLBExpeditionBossBase._0024WaC(dateTime))
			{
				iLBGuildExpeditionActivityBase._0024gAC(iLBExpeditionBossBase._0024SaC(), _1.UserId);
			}
		}
	}
}
