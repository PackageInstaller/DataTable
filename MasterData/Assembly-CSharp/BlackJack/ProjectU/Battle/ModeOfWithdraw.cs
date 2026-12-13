using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfWithdraw : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		_1.SetUIState2Withdraw(actor);
	}
}
