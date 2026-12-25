using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ULRBoxDataContainer : ULRBoxDataContainerBase, IULRBoxDataContainer, IULRBoxDataContainerBase
{
	private ULRBoxDataSection _0024nGb;

	public override void _0024sgD(ULRBoxDataSectionBase p1)
	{
		base._0024sgD(p1);
		_0024nGb = p1 as ULRBoxDataSection;
	}
}
