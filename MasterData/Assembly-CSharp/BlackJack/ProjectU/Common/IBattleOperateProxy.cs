using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleOperateProxy
{
	bool SetPlayerActorInFormation(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1);

	bool SetBattleAssist(ControllerId _1, int _1, out int _1);

	bool MovePlayerActorInFormation(ControllerId _1, int _1, Grid2D _1, out int _1);

	bool RemovePlayerActorInFormation(ControllerId _1, int _1, out int _1);

	bool FormationConfirm(ControllerId _1, out int _1);

	bool CancelFormationConfirm(ControllerId _1, out int _1);

	bool ManualActionCtxMakeSetTrusteeship(ControllerId _1, bool _1, out int _1);

	bool ManualActionCtxMakeCastSkill(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1);

	bool ManualActionCtxMakeWait(ControllerId _1, int _1, Grid2D _1, out int _1, uint _1 = 0u);

	bool ManualActionCtxSelectSkill(ControllerId _1, int _1, int _1, out int _1);

	bool ManualActionCtxUnSelectSkill(ControllerId _1, int _1, int _1, out int _1);

	bool ManualActionCtxSelectPassiveSkill(ControllerId _1, int _1, int _1, out int _1);

	bool ManualActionCtxUnSelectPassiveSkill(ControllerId _1, int _1, int _1, out int _1);

	bool GiveUp(ControllerId _1, out int _1);

	bool StartTeamQuitVote(ControllerId _1, out int _1);

	bool JoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1, out int _1);

	bool ManualActionCtxBanPick(ControllerId _1, int _1, List<int> _1, out int _1);

	bool SetFirstAction(ControllerId _1, bool _1, out int _1);

	bool UpdatePrepareTeam(ControllerId _1, List<int> _1, out int _1);

	bool ManualActionCtxExchangeHandCard(ControllerId _1, List<int> _1, long _1, out int _1);

	bool ManualActionCtxMakePlayCard(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1);

	bool ManualActionCtxMakeEndTurn(ControllerId _1, int _1, out int _1);

	bool ManualActionCtxMakeCastMonsterRefinerSpell(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1);

	bool ManualActionCtxMakeGMCmd(ControllerId _1, string _1, out int _1);

	bool SetReInforceActorInFormation(ControllerId _1, int _1, int _1, int _1, int _1, out int _1);

	bool RemoveReInforceActorInFormation(ControllerId _1, int _1, int _1, out int _1);

	bool MoveReInforceActorInFormation(ControllerId _1, int _1, int _1, out int _1);
}
