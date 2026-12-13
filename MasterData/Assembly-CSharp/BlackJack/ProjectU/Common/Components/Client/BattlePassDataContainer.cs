using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BattlePassDataContainer : BattlePassDataContainerBase, IBattlePassDataContainer, IBattlePassDataContainerBase
{
	private BattlePassDataSection _0024QDb;

	public override void _0024Zzd(BattlePassDataSectionBase _1)
	{
		base._0024Zzd(_1);
		_0024QDb = _1 as BattlePassDataSection;
	}
}
