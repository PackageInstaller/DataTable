using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class HotSpringDataContainer : HotSpringDataContainerBase, IHotSpringDataContainer, IHotSpringDataContainerBase
{
	private HotSpringDataSection _0024xgb;

	public override void _0024PFD(HotSpringDataSectionBase p1)
	{
		base._0024PFD(p1);
		_0024xgb = p1 as HotSpringDataSection;
	}

	public IEnumerable<int> _0024pFD()
	{
		return _0024xgb.m_randomRoles;
	}
}
