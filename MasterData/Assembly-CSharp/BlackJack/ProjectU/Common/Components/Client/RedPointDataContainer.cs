using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RedPointDataContainer : RedPointDataContainerBase, IRedPointDataContainer, IRedPointDataContainerBase
{
	private RedPointDataSection _0024geb;

	public override void _0024xZd(RedPointDataSectionBase _1)
	{
		base._0024xZd(_1);
		_0024geb = _1 as RedPointDataSection;
	}
}
