using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfExtraMove : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (BattleActorInfoManager.Instance.GetActor(_1, _1: true) == null && _1.ActionActor._0024pTb().Exists((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && Grid2D._0024ZEb(battleGridInfo4Move.m_battleGrid._0024dH(), _1)))
		{
			_1.ActionActor._0024HTb(_1);
			_1.UpdateDangerRange();
		}
	}
}
