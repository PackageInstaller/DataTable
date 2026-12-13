namespace BlackJack.ProjectU.Common;

public abstract class CommonActorCompBase : ICommonActorComp
{
	protected readonly ICommonActorCompOwner m_owner;

	protected CommonActorCompBase(ICommonActorCompOwner _1)
	{
		m_owner = _1;
	}

	public virtual bool _0024GIC()
	{
		return true;
	}

	public virtual bool _0024hIC()
	{
		return true;
	}

	public virtual void _0024pIC()
	{
	}
}
