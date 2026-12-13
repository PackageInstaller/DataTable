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

	public ulong _0024KAC()
	{
		return m_readOnlyIBasenfo.InstanceId;
	}

	public GuildActivityType _0024lAC()
	{
		return m_readOnlyIBasenfo.ActivityType;
	}

	public int _0024LAC()
	{
		return m_readOnlyIBasenfo.ActivityId;
	}

	public DateTime _0024mAC()
	{
		return m_readOnlyIBasenfo.StartTime;
	}

	public DateTime _0024MAC()
	{
		return m_readOnlyIBasenfo.EndTime;
	}

	public bool _0024nAC()
	{
		return m_contextEnvBase.GetCurrDateTime() >= _0024mAC();
	}

	public bool _0024NAC()
	{
		return m_contextEnvBase.GetCurrDateTime() >= _0024MAC();
	}

	public virtual void _0024IAC()
	{
	}

	public virtual void _0024iAC()
	{
	}

	public virtual bool _0024HAC()
	{
		return true;
	}
}
