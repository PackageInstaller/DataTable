using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ULRBoxDataContainer : ULRBoxDataContainerBase, IULRBoxDataContainer, IULRBoxDataContainerBase
{
	private ULRBoxDataSection _0024Pgb;

	public override void _0024qfD(ULRBoxDataSectionBase _1)
	{
		base._0024qfD(_1);
		_0024Pgb = _1 as ULRBoxDataSection;
	}
}
