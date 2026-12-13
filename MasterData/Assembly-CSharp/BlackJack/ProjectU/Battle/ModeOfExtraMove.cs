using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfExtraMove : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		if (BattleActorInfoManager.Instance.GetActor(_1, _1: true) == null && _1.ActionActor._0024TTb().Exists((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && Grid2D._0024bfb(battleGridInfo4Move.m_battleGrid._0024DH(), _1)))
		{
			_1.ActionActor._0024mTb(_1);
			_1.UpdateDangerRange();
		}
	}
}
