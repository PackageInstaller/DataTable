using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EquipSeparatorDataContainer : EquipSeparatorDataContainerBase, IEquipSeparatorDataContainer, IEquipSeparatorDataContainerBase
{
	private EquipSeparatorDataSection _0024Sgb;

	public override void _0024IFD(EquipSeparatorDataSectionBase p1)
	{
		base._0024IFD(p1);
		_0024Sgb = p1 as EquipSeparatorDataSection;
	}
}
