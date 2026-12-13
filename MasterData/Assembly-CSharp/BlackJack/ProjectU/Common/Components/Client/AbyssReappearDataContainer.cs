using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbyssReappearDataContainer : AbyssReappearDataContainerBase, IAbyssReappearDataContainer, IAbyssReappearDataContainerBase
{
	private AbyssReappearDataSection _0024oDb;

	public override void _0024Uzd(AbyssReappearDataSectionBase _1)
	{
		base._0024Uzd(_1);
		_0024oDb = _1 as AbyssReappearDataSection;
	}
}
