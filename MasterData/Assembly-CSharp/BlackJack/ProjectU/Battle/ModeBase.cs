using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public abstract class ModeBase
{
	public abstract void Process(BattleModeHandler _1, Grid2D _1);

	public void TryProcessFacility(BattleModeHandler _1, Grid2D _1)
	{
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: false);
		_1.Set2ShowFacilityRange(_1, actor);
	}
}
