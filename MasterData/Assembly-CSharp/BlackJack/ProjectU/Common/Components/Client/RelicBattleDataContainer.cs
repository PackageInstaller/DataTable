using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RelicBattleDataContainer : RelicBattleDataContainerBase, IRelicBattleDataContainer, IRelicBattleDataContainerBase
{
	private RelicBattleDataSection _0024Egb;

	public override void _0024vED(RelicBattleDataSectionBase _1)
	{
		base._0024vED(_1);
		_0024Egb = _1 as RelicBattleDataSection;
	}
}
