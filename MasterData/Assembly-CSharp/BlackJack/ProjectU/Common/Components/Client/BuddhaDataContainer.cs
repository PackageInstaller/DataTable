using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BuddhaDataContainer : BuddhaDataContainerBase, IBuddhaDataContainer, IBuddhaDataContainerBase
{
	private BuddhaDataSection _0024QFb;

	public override void _0024ZeD(BuddhaDataSectionBase _1)
	{
		base._0024ZeD(_1);
		_0024QFb = _1 as BuddhaDataSection;
	}
}
