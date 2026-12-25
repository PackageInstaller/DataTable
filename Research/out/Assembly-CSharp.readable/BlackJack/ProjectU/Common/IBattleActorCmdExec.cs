namespace BlackJack.ProjectU.Common;

public interface IBattleActorCmdExec : IBattleActorCompOpCtx
{
	bool _0024fkC(FightCmd p1, bool p2 = false, bool p3 = false);

	bool _0024FkC(int p1, Grid2D p2, Grid2D p3, out int p4);
}
