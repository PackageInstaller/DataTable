using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ULRBoxDataContainer : ULRBoxDataContainerBase, IULRBoxDataContainer, IULRBoxDataContainerBase
{
	private ULRBoxDataSection _0024reb;

	public override void _0024RaD(ULRBoxDataSectionBase _1)
	{
		base._0024RaD(_1);
		_0024reb = _1 as ULRBoxDataSection;
	}
}
