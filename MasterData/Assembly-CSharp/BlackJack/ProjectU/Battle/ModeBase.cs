using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public abstract class ModeBase
{
	public abstract void Process(BattleModeHandler p1, Grid2D p2);

	public void TryProcessFacility(BattleModeHandler p1, Grid2D p2)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: false);
		p1.Set2ShowFacilityRange(p2, actor);
	}
}
