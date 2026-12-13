using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BattlePassDataContainer : BattlePassDataContainerBase, IBattlePassDataContainer, IBattlePassDataContainerBase
{
	private BattlePassDataSection _0024OFb;

	public override void _0024xeD(BattlePassDataSectionBase _1)
	{
		base._0024xeD(_1);
		_0024OFb = _1 as BattlePassDataSection;
	}
}
