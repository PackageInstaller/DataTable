using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FishDataContainer : FishDataContainerBase, IFishDataContainer, IFishDataContainerBase
{
	private FishDataSection _0024vgb;

	public override void _0024LFD(FishDataSectionBase p1)
	{
		base._0024LFD(p1);
		_0024vgb = p1 as FishDataSection;
	}
}
