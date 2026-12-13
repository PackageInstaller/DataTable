namespace BlackJack.ProjectU.Common;

public abstract class CommonActorCompBase : ICommonActorComp
{
	protected readonly ICommonActorCompOwner m_owner;

	protected CommonActorCompBase(ICommonActorCompOwner _1)
	{
		m_owner = _1;
	}

	public virtual bool _0024dnC()
	{
		return true;
	}

	public virtual bool _0024DnC()
	{
		return true;
	}

	public virtual void _0024LnC()
	{
	}
}
