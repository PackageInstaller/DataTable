using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ModeOfExtraMove : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		if (BattleActorInfoManager.Instance.GetActor(p2, p2: true) == null && p1.ActionActor._0024bUb().Exists((BattleGridInfo4Move battleGridInfo4Move) => battleGridInfo4Move.m_stayable && Grid2D._0024hFb(battleGridInfo4Move.m_battleGrid._0024DH(), p2)))
		{
			p1.ActionActor._0024Tub(p2);
			p1.UpdateDangerRange();
		}
	}
}
