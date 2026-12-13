using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class LBGuildActivityBase : ILBGuildActivityBase
{
	protected GuildActivityInfo m_readOnlyIBasenfo;

	protected IGuildContextEnvBase m_contextEnvBase;

	protected IGuildEnvBase m_envBase;

	public LBGuildActivityBase(GuildActivityInfo _1, IGuildContextEnvBase _1, IGuildEnvBase _1)
	{
		m_readOnlyIBasenfo = _1;
		m_contextEnvBase = _1;
		m_envBase = _1;
	}

	public ulong _0024Owc()
	{
		return m_readOnlyIBasenfo.InstanceId;
	}

	public GuildActivityType _0024pwc()
	{
		return m_readOnlyIBasenfo.ActivityType;
	}

	public int _0024Pwc()
	{
		return m_readOnlyIBasenfo.ActivityId;
	}

	public DateTime _0024qwc()
	{
		return m_readOnlyIBasenfo.StartTime;
	}

	public DateTime _0024Qwc()
	{
		return m_readOnlyIBasenfo.EndTime;
	}

	public bool _0024rwc()
	{
		return m_contextEnvBase.GetCurrDateTime() >= _0024qwc();
	}

	public bool _0024Rwc()
	{
		return m_contextEnvBase.GetCurrDateTime() >= _0024Qwc();
	}

	public virtual void _0024Mwc()
	{
	}

	public virtual void _0024mwc()
	{
	}

	public virtual bool _0024Lwc()
	{
		return true;
	}
}
