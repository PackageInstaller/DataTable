using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SoulPlanDataContainer : SoulPlanDataContainerBase, ISoulPlanDataContainer, ISoulPlanDataContainerBase
{
	private SoulPlanDataSection _0024IGb;

	public override void _0024jgD(SoulPlanDataSectionBase p1)
	{
		base._0024jgD(p1);
		_0024IGb = (SoulPlanDataSection)p1;
	}

	public IEnumerable<SoulFilterPlanInfo> _0024IgD()
	{
		return _0024IGb.m_filterPlanInfos;
	}
}
