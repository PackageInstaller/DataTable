using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Battle;

public class BattleResultGmTest : BattleResultLocal
{
	protected override int sectionId => 0;

	protected override void CollectBattleEndStepParam()
	{
		if (GameStaticVar.gamePlayer is IGamePlayerCompOwner gamePlayerCompOwner)
		{
			gamePlayerCompOwner._0024ikD<IGamePlayerCompBattleBase>("Battle")?._0024nfd();
		}
	}
}
