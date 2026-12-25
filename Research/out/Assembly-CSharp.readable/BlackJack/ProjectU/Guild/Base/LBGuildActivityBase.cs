using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class LBGuildActivityBase : ILBGuildActivityBase
{
	protected GuildActivityInfo m_readOnlyIBasenfo;

	protected IGuildContextEnvBase m_contextEnvBase;

	protected IGuildEnvBase m_envBase;

	public LBGuildActivityBase(GuildActivityInfo p1, IGuildContextEnvBase p2, IGuildEnvBase p3)
	{
		m_readOnlyIBasenfo = p1;
		m_contextEnvBase = p2;
		m_envBase = p3;
	}

	public ulong _0024FBC()
	{
		return m_readOnlyIBasenfo.InstanceId;
	}

	public GuildActivityType _0024gBC()
	{
		return m_readOnlyIBasenfo.ActivityType;
	}

	public int _0024GBC()
	{
		return m_readOnlyIBasenfo.ActivityId;
	}

	public DateTime _0024hBC()
	{
		return m_readOnlyIBasenfo.StartTime;
	}

	public DateTime _0024HBC()
	{
		return m_readOnlyIBasenfo.EndTime;
	}

	public bool _0024iBC()
	{
		return m_contextEnvBase.GetCurrDateTime() >= _0024hBC();
	}

	public bool _0024IBC()
	{
		return m_contextEnvBase.GetCurrDateTime() >= _0024HBC();
	}

	public virtual void _0024DBC()
	{
	}

	public virtual void _0024dBC()
	{
	}

	public virtual bool _0024CBC()
	{
		return true;
	}
}
