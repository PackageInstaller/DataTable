using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoDataContainer : FaBaoDataContainerBase, IFaBaoDataContainer
{
	private FaBaoDataSection _0024WFb;

	public override void _0024IED(FaBaoDataSectionBase _1)
	{
		base._0024IED(_1);
		_0024WFb = _1 as FaBaoDataSection;
	}
}
