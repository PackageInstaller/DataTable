using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbyssReappearDataContainer : AbyssReappearDataContainerBase, IAbyssReappearDataContainer, IAbyssReappearDataContainerBase
{
	private AbyssReappearDataSection _0024mFb;

	public override void _0024seD(AbyssReappearDataSectionBase _1)
	{
		base._0024seD(_1);
		_0024mFb = _1 as AbyssReappearDataSection;
	}
}
