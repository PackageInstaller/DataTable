using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleOperateProxy
{
	bool SetPlayerActorInFormation(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4);

	bool SetBattleAssist(ControllerId p1, int p2, out int p3);

	bool MovePlayerActorInFormation(ControllerId p1, int p2, Grid2D p3, out int p4);

	bool RemovePlayerActorInFormation(ControllerId p1, int p2, out int p3);

	bool FormationConfirm(ControllerId p1, out int p2);

	bool CancelFormationConfirm(ControllerId p1, out int p2);

	bool ManualActionCtxMakeSetTrusteeship(ControllerId p1, bool p2, out int p3);

	bool ManualActionCtxMakeCastSkill(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, Grid2D p6, out int p7);

	bool ManualActionCtxMakeWait(ControllerId p1, int p2, Grid2D p3, out int p4, uint p5 = 0u);

	bool ManualActionCtxSelectSkill(ControllerId p1, int p2, int p3, out int p4);

	bool ManualActionCtxUnSelectSkill(ControllerId p1, int p2, int p3, out int p4);

	bool ManualActionCtxSelectPassiveSkill(ControllerId p1, int p2, int p3, out int p4);

	bool ManualActionCtxUnSelectPassiveSkill(ControllerId p1, int p2, int p3, out int p4);

	bool GiveUp(ControllerId p1, out int p2);

	bool StartTeamQuitVote(ControllerId p1, out int p2);

	bool JoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2, out int p3);

	bool ManualActionCtxBanPick(ControllerId p1, int p2, List<int> p3, out int p4);

	bool SetFirstAction(ControllerId p1, bool p2, out int p3);

	bool UpdatePrepareTeam(ControllerId p1, List<int> p2, out int p3);

	bool ManualActionCtxExchangeHandCard(ControllerId p1, List<int> p2, long p3, out int p4);

	bool ManualActionCtxMakePlayCard(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6);

	bool ManualActionCtxMakeEndTurn(ControllerId p1, int p2, out int p3);

	bool ManualActionCtxMakeCastMonsterRefinerSpell(ControllerId p1, Grid2D p2, Grid2D p3, int p4, out int p5);

	bool ManualActionCtxMakeGMCmd(ControllerId p1, string p2, out int p3);

	bool SetReInforceActorInFormation(ControllerId p1, int p2, int p3, int p4, int p5, out int p6);

	bool RemoveReInforceActorInFormation(ControllerId p1, int p2, int p3, out int p4);

	bool MoveReInforceActorInFormation(ControllerId p1, int p2, int p3, out int p4);
}
