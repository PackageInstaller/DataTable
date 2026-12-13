namespace BlackJack.ProjectU.Common;

public abstract class FaBaoActorCompBase : CommonActorCompBase
{
	protected new readonly IFaBaoActorCompOwner m_owner;

	protected FaBaoActorCompBase(IFaBaoActorCompOwner _1)
		: base(_1)
	{
		m_owner = _1;
	}
}
