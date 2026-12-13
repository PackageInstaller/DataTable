using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfBattleReplay : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		_1.ShowFacilityInfo(_1);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
		_1.SetUIState2BattleReplay(actor);
	}
}
