using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBufContainer(ICommonActorCompOwner _1) : CommonActorCompBase(_1), ICommonActorCompBufContainer, ICommonActorComp
{
	protected List<IBufProvider> m_bufProviders = new List<IBufProvider>();

	public void _0024CNC(IBufProvider _1)
	{
		m_bufProviders.Add(_1);
	}

	public void _0024dNC(IBufProvider _1)
	{
		m_bufProviders.Remove(_1);
	}
}
