using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FengShenDataContainer : FengShenDataContainerBase, IFengShenDataContainer, IFengShenDataContainerBase
{
	private FengShenDataSection _0024xFb;

	public override void _0024jED(FengShenDataSectionBase _1)
	{
		base._0024jED(_1);
		_0024xFb = _1 as FengShenDataSection;
	}
}
