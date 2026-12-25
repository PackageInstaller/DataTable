using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BattlePassDataContainer : BattlePassDataContainerBase, IBattlePassDataContainer, IBattlePassDataContainerBase
{
	private BattlePassDataSection _0024mgb;

	public override void _0024zfD(BattlePassDataSectionBase p1)
	{
		base._0024zfD(p1);
		_0024mgb = p1 as BattlePassDataSection;
	}
}
