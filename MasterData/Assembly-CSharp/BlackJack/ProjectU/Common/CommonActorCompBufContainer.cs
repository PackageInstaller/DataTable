using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBufContainer(ICommonActorCompOwner _1) : CommonActorCompBase(_1), ICommonActorCompBufContainer, ICommonActorComp
{
	protected List<IBufProvider> m_bufProviders = new List<IBufProvider>();

	public void _0024gjC(IBufProvider _1)
	{
		m_bufProviders.Add(_1);
	}

	public void _0024GjC(IBufProvider _1)
	{
		m_bufProviders.Remove(_1);
	}
}
