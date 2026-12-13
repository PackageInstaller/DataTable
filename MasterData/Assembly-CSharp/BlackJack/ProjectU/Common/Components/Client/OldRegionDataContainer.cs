using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldRegionDataContainer : OldRegionDataContainerBase, IOldRegionDataContainer, IOldRegionDataContainerBase
{
	private OldRegionDataSection _0024Deb;

	public override void _0024uZd(OldRegionDataSectionBase _1)
	{
		base._0024uZd(_1);
		_0024Deb = _1 as OldRegionDataSection;
	}

	public IEnumerable<int> _0024TZd()
	{
		return _0024Deb._0024krc();
	}
}
