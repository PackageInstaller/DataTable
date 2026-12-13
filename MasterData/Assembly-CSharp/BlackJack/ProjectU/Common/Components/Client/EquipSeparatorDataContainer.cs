using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EquipSeparatorDataContainer : EquipSeparatorDataContainerBase, IEquipSeparatorDataContainer, IEquipSeparatorDataContainerBase
{
	private EquipSeparatorDataSection _0024vFb;

	public override void _0024GED(EquipSeparatorDataSectionBase _1)
	{
		base._0024GED(_1);
		_0024vFb = _1 as EquipSeparatorDataSection;
	}
}
