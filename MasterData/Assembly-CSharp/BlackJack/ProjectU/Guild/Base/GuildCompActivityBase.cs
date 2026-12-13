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
		m_compBasicBase = m_owner._0024lXc();
		m_compMembersBase = m_owner._0024LXc();
		m_compEventDispatcherBase = m_owner._0024oXc();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_compEventDispatcherBase._0024pWc(() =>
		{
			_0024vwc()?._0024Jwc();
		});
		m_compEventDispatcherBase._0024QWc((GuildMemberInfo guildMemberInfo, GuildMemberQuitReasonType guildMemberQuitReasonType) =>
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024vwc();
			if (iLBGuildExpeditionActivityBase != null)
			{
				ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024fwc();
				if (iLBExpeditionBossBase != null)
				{
					DateTime dateTime = m_compBasicBase._0024gWc();
					if (iLBExpeditionBossBase._0024Awc(dateTime))
					{
						iLBGuildExpeditionActivityBase._0024kwc(iLBExpeditionBossBase._0024WVc(), guildMemberInfo.UserId);
					}
				}
			}
		});
		List<ulong> list = new List<ulong>();
		foreach (GuildActivityInfo item in m_dcBase._0024WXc())
		{
			if (!_0024Xwc(item, out var ))
			{
				list.Add(item.InstanceId);
			}
			else
			{
				_0024Ywc();
			}
		}
		foreach (ulong item2 in list)
		{
			m_dcBase._0024XXc(item2);
		}
		return true;
	}

	public override bool Tick()
	{
		m_contextEnvBase.GetCurrDateTime();
		List<ulong> list = new List<ulong>();
		foreach (ILBGuildActivityBase lbGuildActivity in m_lbGuildActivitys)
		{
			list.Add(lbGuildActivity._0024Owc());
		}
		foreach (ulong item in list)
		{
			ILBGuildActivityBase iLBGuildActivityBase = _0024Wwc(item);
			if (iLBGuildActivityBase != null)
			{
				iLBGuildActivityBase._0024mwc();
				if (iLBGuildActivityBase._0024Rwc())
				{
					_0024zwc(iLBGuildActivityBase);
					_0024wwc(iLBGuildActivityBase._0024Owc());
				}
			}
		}
		return true;
	}

	public bool _0024swc(string _1, ulong _1, int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024xwc(_1, _1, _1, out _1))
		{
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024vwc();
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024Ewc(_1);
		GuildExpeditionFightInfo guildExpeditionFightInfo = new GuildExpeditionFightInfo
		{
			Fight = _1,
			UserId = _1
		};
		guildExpeditionFightInfo.Characters.AddRange(_1);
		iLBExpeditionBossBase._0024dwc(_1, guildExpeditionFightInfo);
		m_owner._0024NXc()._0024vWc(new GameEventDefault(GameEventIdDefine.JoinGuildExpedition, iLBGuildExpeditionActivityBase._0024Pwc(), _1));
		return true;
	}

	public bool _0024Swc(string _1, ulong _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == 0 || _1 <= 0)
		{
			_1 = -33;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024vwc();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024Owc() != _1)
		{
			_1 = -33;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024Ewc(_1);
		if (iLBExpeditionBossBase == null)
		{
			_1 = 6156;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024gWc();
		if (iLBExpeditionBossBase._0024awc() > dateTime)
		{
			_1 = 6154;
			return false;
		}
		if (!iLBExpeditionBossBase._0024Bwc(_1))
		{
			_1 = 6155;
			return false;
		}
		if (iLBExpeditionBossBase._0024bwc(_1))
		{
			_1 = 6157;
			return false;
		}
		return true;
	}

	public bool _0024twc(string _1, ulong _1, int _1)
	{
		m_dcBase._0024UXc(_1, _1, _1);
		return true;
	}

	public void _0024Twc(int _1)
	{
		m_dcBase._0024SXc(_1);
	}

	public int _0024uwc()
	{
		return _0024vwc()?._0024hwc() ?? 0;
	}

	public ILBGuildActivityBase _0024Uwc(GuildActivityType _1)
	{
		return m_lbGuildActivitys.Find((ILBGuildActivityBase iLBGuildActivityBase) => iLBGuildActivityBase._0024pwc() == _1);
	}

	public ILBGuildExpeditionActivityBase _0024vwc()
	{
		return _0024Uwc(GuildActivityType.GuildActivityType_ExpeditionFight) as ILBGuildExpeditionActivityBase;
	}

	public bool _0024Vwc(GuildActivityType _1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024Uwc(_1);
		if (iLBGuildActivityBase == null)
		{
			return false;
		}
		return _0024wwc(iLBGuildActivityBase._0024Owc());
	}

	public bool _0024wwc(ulong _1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024Wwc(_1);
		if (iLBGuildActivityBase == null)
		{
			return false;
		}
		m_dcBase._0024XXc(_1);
		m_lbGuildActivitys.Remove(iLBGuildActivityBase);
		return true;
	}

	public ILBGuildActivityBase _0024Wwc(ulong _1)
	{
		return m_lbGuildActivitys.Find((ILBGuildActivityBase iLBGuildActivityBase) => iLBGuildActivityBase._0024Owc() == _1);
	}

	public bool _0024xwc(string _1, ulong _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == 0 || _1 <= 0)
		{
			_1 = -33;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024vwc();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024Owc() != _1)
		{
			_1 = -33;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024Ewc(_1);
		if (iLBExpeditionBossBase == null)
		{
			_1 = 6151;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024gWc();
		if (!iLBExpeditionBossBase._0024Awc(dateTime))
		{
			_1 = 6151;
			return false;
		}
		if (iLBExpeditionBossBase._0024Bwc(_1))
		{
			_1 = 6134;
			return false;
		}
		return true;
	}

	protected virtual bool _0024Xwc(GuildActivityInfo _1, out ILBGuildActivityBase _1)
	{
		_1 = null;
		if (_1.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight)
		{
			if (ConfigDataLoader.Instance.GetConfigDataGuildExpeditionInfo(_1.ActivityId) == null)
			{
				DebugUtility._0024Pdb("Guild GetConfigDataGuildExpeditionInfo Failed,ID={0}", _1.ActivityId);
				return false;
			}
			_1 = _0024ywc(_1 as GuildExpeditionActivityInfo);
			if (_1 == null)
			{
				return false;
			}
			if (!_1._0024Lwc())
			{
				DebugUtility._0024Pdb("BuildGuildActivityFactory Init Failed,ID={0}", _1.ActivityId);
				return false;
			}
			return true;
		}
		return false;
	}

	protected virtual ILBGuildExpeditionActivityBase _0024ywc(GuildExpeditionActivityInfo _1)
	{
		return new LBGuildExpeditionActivityBase(_1, m_envBase, m_contextEnvBase, m_dcBase);
	}

	protected virtual bool _0024Ywc(ILBGuildActivityBase _1)
	{
		ILBGuildActivityBase iLBGuildActivityBase = _0024Uwc(_1._0024pwc());
		if (iLBGuildActivityBase != null)
		{
			DebugUtility._0024Pdb("AddLBGuildActivity Failed,Exists Already ActivityId={0} InstanceId={1}", iLBGuildActivityBase._0024Pwc(), iLBGuildActivityBase._0024Owc());
			return false;
		}
		m_lbGuildActivitys.Add(_1);
		return true;
	}

	protected virtual void _0024zwc(ILBGuildActivityBase _1)
	{
		DebugUtility._0024Odb("Guild Activity End, GuildId={0} ActivityId={1} ActivityType={2}", m_compBasicBase._0024aWc(), _1._0024Pwc(), _1._0024pwc());
		_1._0024Mwc();
	}

	protected virtual void _0024Zwc()
	{
		_0024vwc()?._0024Jwc();
	}

	protected void _0024sg(GuildMemberInfo _1, GuildMemberQuitReasonType _1)
	{
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _0024vwc();
		if (iLBGuildExpeditionActivityBase == null)
		{
			return;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024fwc();
		if (iLBExpeditionBossBase != null)
		{
			DateTime dateTime = m_compBasicBase._0024gWc();
			if (iLBExpeditionBossBase._0024Awc(dateTime))
			{
				iLBGuildExpeditionActivityBase._0024kwc(iLBExpeditionBossBase._0024WVc(), _1.UserId);
			}
		}
	}
}
