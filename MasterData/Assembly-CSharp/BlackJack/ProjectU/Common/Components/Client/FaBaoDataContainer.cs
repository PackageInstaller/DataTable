using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoDataContainer : FaBaoDataContainerBase, IFaBaoDataContainer
{
	private FaBaoDataSection _0024YDb;

	public override void _0024lZd(FaBaoDataSectionBase _1)
	{
		base._0024lZd(_1);
		_0024YDb = _1 as FaBaoDataSection;
	}
}
