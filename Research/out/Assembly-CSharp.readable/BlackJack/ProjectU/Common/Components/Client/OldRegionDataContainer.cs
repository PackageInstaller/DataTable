using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldRegionDataContainer : OldRegionDataContainerBase, IOldRegionDataContainer, IOldRegionDataContainerBase
{
	private OldRegionDataSection _0024zgb;

	public override void _0024TFD(OldRegionDataSectionBase p1)
	{
		base._0024TFD(p1);
		_0024zgb = p1 as OldRegionDataSection;
	}

	public IEnumerable<int> _0024tFD()
	{
		return _0024zgb._0024aWc();
	}
}
