using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class OldWorldClassicDataContainer : OldWorldClassicDataContainerBase, IOldWorldClassicDataContainer, IOldWorldClassicDataContainerBase
{
	private OldWorldClassicDataSection _0024Zgb;

	public override void _0024uFD(OldWorldClassicDataSectionBase p1)
	{
		base._0024uFD(p1);
		_0024Zgb = p1 as OldWorldClassicDataSection;
	}
}
