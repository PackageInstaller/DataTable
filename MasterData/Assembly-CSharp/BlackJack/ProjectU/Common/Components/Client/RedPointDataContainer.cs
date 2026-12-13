using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RedPointDataContainer : RedPointDataContainerBase, IRedPointDataContainer, IRedPointDataContainerBase
{
	private RedPointDataSection _0024egb;

	public override void _0024UED(RedPointDataSectionBase _1)
	{
		base._0024UED(_1);
		_0024egb = _1 as RedPointDataSection;
	}
}
