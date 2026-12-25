using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RelicBattleDataContainer : RelicBattleDataContainerBase, IRelicBattleDataContainer, IRelicBattleDataContainerBase
{
	private RelicBattleDataSection _0024cGb;

	public override void _0024xFD(RelicBattleDataSectionBase p1)
	{
		base._0024xFD(p1);
		_0024cGb = p1 as RelicBattleDataSection;
	}
}
