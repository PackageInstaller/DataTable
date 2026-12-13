using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldRegionDataContainer : OldRegionDataContainerBase, IOldRegionDataContainer, IOldRegionDataContainerBase
{
	private OldRegionDataSection _0024Bgb;

	public override void _0024RED(OldRegionDataSectionBase _1)
	{
		base._0024RED(_1);
		_0024Bgb = _1 as OldRegionDataSection;
	}

	public IEnumerable<int> _0024rED()
	{
		return _0024Bgb._0024fVc();
	}
}
