using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FengShenDataContainer : FengShenDataContainerBase, IFengShenDataContainer, IFengShenDataContainerBase
{
	private FengShenDataSection _0024zDb;

	public override void _0024LZd(FengShenDataSectionBase _1)
	{
		base._0024LZd(_1);
		_0024zDb = _1 as FengShenDataSection;
	}
}
