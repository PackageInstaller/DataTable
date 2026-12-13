namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompBase : IGuildCompBase
{
	protected IGuildCompOwner m_owner;

	protected GuildCompBase(IGuildCompOwner _1)
	{
		m_owner = _1;
	}

	public IGuildCompOwner _0024DG()
	{
		return m_owner;
	}

	public virtual bool Init()
	{
		return true;
	}

	public virtual bool PostInit()
	{
		return true;
	}

	public virtual bool Tick()
	{
		return true;
	}
}
