using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectRefinerSkillTarget : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (BattleStaticVar.mainBattle._0024XZC(BattleStaticVar.hostTeamControllerId, p2, Grid2D.Null, out var _))
		{
			p1.SetUiState2RefinerSkillTargetConfirm(p2, p2: true);
		}
	}
}
