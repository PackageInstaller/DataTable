using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class HotSpringDataContainer : HotSpringDataContainerBase, IHotSpringDataContainer, IHotSpringDataContainerBase
{
	private HotSpringDataSection _0024ZFb;

	public override void _0024NED(HotSpringDataSectionBase _1)
	{
		base._0024NED(_1);
		_0024ZFb = _1 as HotSpringDataSection;
	}

	public IEnumerable<int> _0024nED()
	{
		return _0024ZFb.m_randomRoles;
	}
}
