using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfBattleReplay : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		p1.ShowFacilityInfo(p2);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
		p1.SetUIState2BattleReplay(actor);
	}
}
