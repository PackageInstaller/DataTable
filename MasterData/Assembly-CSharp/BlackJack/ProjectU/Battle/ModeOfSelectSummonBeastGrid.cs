using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectSummonBeastGrid : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (BattleHelper._0024VUb(_1.ActiveControllerId, _1.ActiveHuanShouId, _1))
		{
			_1.SetUIState2SummonBeastConfirm(_1);
		}
	}
}
