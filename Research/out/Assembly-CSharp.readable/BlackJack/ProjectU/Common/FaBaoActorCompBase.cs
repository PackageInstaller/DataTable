namespace BlackJack.ProjectU.Common;

public abstract class FaBaoActorCompBase : CommonActorCompBase
{
	protected new readonly IFaBaoActorCompOwner m_owner;

	protected FaBaoActorCompBase(IFaBaoActorCompOwner p1)
		: base(p1)
	{
		m_owner = p1;
	}
}
