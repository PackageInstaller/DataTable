using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FengShenDataContainer : FengShenDataContainerBase, IFengShenDataContainer, IFengShenDataContainerBase
{
	private FengShenDataSection _0024Ugb;

	public override void _0024lFD(FengShenDataSectionBase p1)
	{
		base._0024lFD(p1);
		_0024Ugb = p1 as FengShenDataSection;
	}
}
