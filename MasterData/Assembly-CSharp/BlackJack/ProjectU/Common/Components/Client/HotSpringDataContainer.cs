using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class HotSpringDataContainer : HotSpringDataContainerBase, IHotSpringDataContainer, IHotSpringDataContainerBase
{
	private HotSpringDataSection _0024Beb;

	public override void _0024qZd(HotSpringDataSectionBase _1)
	{
		base._0024qZd(_1);
		_0024Beb = _1 as HotSpringDataSection;
	}

	public IEnumerable<int> _0024PZd()
	{
		return _0024Beb.m_randomRoles;
	}
}
