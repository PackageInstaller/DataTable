using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectRefinerSkillTarget : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (BattleStaticVar.mainBattle._0024UuC(BattleStaticVar.hostTeamControllerId, _1, Grid2D.Null, out var _))
		{
			_1.SetUiState2RefinerSkillTargetConfirm(_1, _1: true);
		}
	}
}
