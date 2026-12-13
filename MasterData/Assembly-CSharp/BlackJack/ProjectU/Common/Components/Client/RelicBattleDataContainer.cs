using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RelicBattleDataContainer : RelicBattleDataContainerBase, IRelicBattleDataContainer, IRelicBattleDataContainerBase
{
	private RelicBattleDataSection _0024Geb;

	public override void _0024XZd(RelicBattleDataSectionBase _1)
	{
		base._0024XZd(_1);
		_0024Geb = _1 as RelicBattleDataSection;
	}
}
