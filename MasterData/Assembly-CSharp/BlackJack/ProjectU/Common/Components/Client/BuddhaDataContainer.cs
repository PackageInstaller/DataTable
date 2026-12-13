using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BuddhaDataContainer : BuddhaDataContainerBase, IBuddhaDataContainer, IBuddhaDataContainerBase
{
	private BuddhaDataSection _0024SDb;

	public override void _0024cZd(BuddhaDataSectionBase _1)
	{
		base._0024cZd(_1);
		_0024SDb = _1 as BuddhaDataSection;
	}
}
