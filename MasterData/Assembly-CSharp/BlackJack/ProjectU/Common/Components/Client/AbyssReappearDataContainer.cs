using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class AbyssReappearDataContainer : AbyssReappearDataContainerBase, IAbyssReappearDataContainer, IAbyssReappearDataContainerBase
{
	private AbyssReappearDataSection _0024Jgb;

	public override void _0024ufD(AbyssReappearDataSectionBase p1)
	{
		base._0024ufD(p1);
		_0024Jgb = p1 as AbyssReappearDataSection;
	}
}
