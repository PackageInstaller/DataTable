using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BuddhaDataContainer : BuddhaDataContainerBase, IBuddhaDataContainer, IBuddhaDataContainerBase
{
	private BuddhaDataSection _0024ogb;

	public override void _0024BFD(BuddhaDataSectionBase p1)
	{
		base._0024BFD(p1);
		_0024ogb = p1 as BuddhaDataSection;
	}
}
