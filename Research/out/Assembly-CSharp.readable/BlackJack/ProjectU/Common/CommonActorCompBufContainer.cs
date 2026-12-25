using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBufContainer(ICommonActorCompOwner p1) : CommonActorCompBase(p1), ICommonActorCompBufContainer, ICommonActorComp
{
	protected List<IBufProvider> m_bufProviders = new List<IBufProvider>();

	public void _0024bOC(IBufProvider p1)
	{
		m_bufProviders.Add(p1);
	}

	public void _0024BOC(IBufProvider p1)
	{
		m_bufProviders.Remove(p1);
	}
}
