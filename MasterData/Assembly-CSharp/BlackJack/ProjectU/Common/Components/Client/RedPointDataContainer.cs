using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RedPointDataContainer : RedPointDataContainerBase, IRedPointDataContainer, IRedPointDataContainerBase
{
	private RedPointDataSection _0024BGb;

	public override void _0024WFD(RedPointDataSectionBase p1)
	{
		base._0024WFD(p1);
		_0024BGb = p1 as RedPointDataSection;
	}
}
