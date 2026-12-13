using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FishDataContainer : FishDataContainerBase, IFishDataContainer, IFishDataContainerBase
{
	private FishDataSection _0024ZDb;

	public override void _0024mZd(FishDataSectionBase _1)
	{
		base._0024mZd(_1);
		_0024ZDb = _1 as FishDataSection;
	}
}
