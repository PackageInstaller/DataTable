using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SoulPlanDataContainer : SoulPlanDataContainerBase, ISoulPlanDataContainer, ISoulPlanDataContainerBase
{
	private SoulPlanDataSection _0024neb;

	public override void _0024JaD(SoulPlanDataSectionBase _1)
	{
		base._0024JaD(_1);
		_0024neb = (SoulPlanDataSection)_1;
	}

	public IEnumerable<SoulFilterPlanInfo> _0024jaD()
	{
		return _0024neb.m_filterPlanInfos;
	}
}
