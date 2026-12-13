using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SoulPlanDataContainer : SoulPlanDataContainerBase, ISoulPlanDataContainer, ISoulPlanDataContainerBase
{
	private SoulPlanDataSection _0024lgb;

	public override void _0024hfD(SoulPlanDataSectionBase _1)
	{
		base._0024hfD(_1);
		_0024lgb = (SoulPlanDataSection)_1;
	}

	public IEnumerable<SoulFilterPlanInfo> _0024GfD()
	{
		return _0024lgb.m_filterPlanInfos;
	}
}
