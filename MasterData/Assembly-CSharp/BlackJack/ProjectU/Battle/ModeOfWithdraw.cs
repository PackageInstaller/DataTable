using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfWithdraw : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
		p1.SetUIState2Withdraw(actor);
	}
}
