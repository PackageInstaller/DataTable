namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompBase : IGuildCompBase
{
	protected IGuildCompOwner m_owner;

	protected GuildCompBase(IGuildCompOwner p1)
	{
		m_owner = p1;
	}

	public IGuildCompOwner _0024eG()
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
