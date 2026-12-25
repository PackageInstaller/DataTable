namespace BlackJack.ProjectU.Common;

public abstract class CommonActorCompBase : ICommonActorComp
{
	protected readonly ICommonActorCompOwner m_owner;

	protected CommonActorCompBase(ICommonActorCompOwner p1)
	{
		m_owner = p1;
	}

	public virtual bool _0024BoC()
	{
		return true;
	}

	public virtual bool _0024coC()
	{
		return true;
	}

	public virtual void _0024koC()
	{
	}
}
