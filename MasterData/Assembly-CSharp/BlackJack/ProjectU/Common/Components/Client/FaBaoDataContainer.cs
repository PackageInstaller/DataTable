using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoDataContainer : FaBaoDataContainerBase, IFaBaoDataContainer
{
	private FaBaoDataSection _0024ugb;

	public override void _0024KFD(FaBaoDataSectionBase p1)
	{
		base._0024KFD(p1);
		_0024ugb = p1 as FaBaoDataSection;
	}
}
