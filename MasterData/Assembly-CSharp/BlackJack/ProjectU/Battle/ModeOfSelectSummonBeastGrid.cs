using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectSummonBeastGrid : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (BattleHelper._0024dVb(p1.ActiveControllerId, p1.ActiveHuanShouId, p2))
		{
			p1.SetUIState2SummonBeastConfirm(p2);
		}
	}
}
