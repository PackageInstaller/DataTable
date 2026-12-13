using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FishDataContainer : FishDataContainerBase, IFishDataContainer, IFishDataContainerBase
{
	private FishDataSection _0024XFb;

	public override void _0024JED(FishDataSectionBase _1)
	{
		base._0024JED(_1);
		_0024XFb = _1 as FishDataSection;
	}
}
