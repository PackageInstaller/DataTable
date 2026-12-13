using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class EquipSeparatorDataContainer : EquipSeparatorDataContainerBase, IEquipSeparatorDataContainer, IEquipSeparatorDataContainerBase
{
	private EquipSeparatorDataSection _0024xDb;

	public override void _0024jZd(EquipSeparatorDataSectionBase _1)
	{
		base._0024jZd(_1);
		_0024xDb = _1 as EquipSeparatorDataSection;
	}
}
