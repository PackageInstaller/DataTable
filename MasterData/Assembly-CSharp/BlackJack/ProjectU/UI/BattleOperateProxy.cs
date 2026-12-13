using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleOperateProxy : IBattleOperateProxy
{
	private readonly IClientGameSession m_clientGameSession;

	public BattleOperateProxy(IClientGameSession _1)
	{
		m_clientGameSession = _1;
	}

	public bool SetPlayerActorInFormation(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		RawBattleCommandSetPlayerActorInFormation rawBattleCommandSetPlayerActorInFormation = new RawBattleCommandSetPlayerActorInFormation(_1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandSetPlayerActorInFormation).Start();
		_1 = 0;
		return true;
	}

	public bool SetBattleAssist(ControllerId _1, int _1, out int _1)
	{
		RawBattleCommandSetBattleAssist rawBattleCommandSetBattleAssist = new RawBattleCommandSetBattleAssist(_1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandSetBattleAssist).Start();
		_1 = 0;
		return true;
	}

	public bool MovePlayerActorInFormation(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		RawBattleCommandMovePlayerActorInFormation rawBattleCommandMovePlayerActorInFormation = new RawBattleCommandMovePlayerActorInFormation(_1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandMovePlayerActorInFormation).Start();
		_1 = 0;
		return true;
	}

	public bool RemovePlayerActorInFormation(ControllerId _1, int _1, out int _1)
	{
		RawBattleCommandRemovePlayerActorInFormation rawBattleCommandRemovePlayerActorInFormation = new RawBattleCommandRemovePlayerActorInFormation(_1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandRemovePlayerActorInFormation).Start();
		_1 = 0;
		return true;
	}

	public bool FormationConfirm(ControllerId _1, out int _1)
	{
		RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = new RawBattleCommandFormationConfirm(_1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandFormationConfirm).Start();
		_1 = 0;
		return true;
	}

	public bool CancelFormationConfirm(ControllerId _1, out int _1)
	{
		RawBattleCommandCancelFormationConfirm rawBattleCommandCancelFormationConfirm = new RawBattleCommandCancelFormationConfirm(_1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandCancelFormationConfirm).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakeSetTrusteeship(ControllerId _1, bool _1, out int _1)
	{
		RawBattleCommandSetTrusteeship rawBattleCommandSetTrusteeship = new RawBattleCommandSetTrusteeship(_1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandSetTrusteeship).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakeCastSkill(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1)
	{
		int num = m_clientGameSession._0024cId()._0024IzC();
		RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill = new RawBattleCommandActorCastSkill(_1, num, _1, _1, _1, _1, _1, 0u);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandActorCastSkill).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakeWait(ControllerId _1, int _1, Grid2D _1, out int _1, uint _1 = 0u)
	{
		int num = m_clientGameSession._0024cId()._0024IzC();
		RawBattleCommandActorWait rawBattleCommandActorWait = new RawBattleCommandActorWait(_1, num, _1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandActorWait).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxSelectSkill(ControllerId _1, int _1, int _1, out int _1)
	{
		RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = new RawBattleCommandActorSelectSkill(_1, _1, SkillTypeEnum.PositiveSkill, _1, _1: true);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandActorSelectSkill).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxUnSelectSkill(ControllerId _1, int _1, int _1, out int _1)
	{
		RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = new RawBattleCommandActorSelectSkill(_1, _1, SkillTypeEnum.PositiveSkill, _1, _1: false);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandActorSelectSkill).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxSelectPassiveSkill(ControllerId _1, int _1, int _1, out int _1)
	{
		RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = new RawBattleCommandActorSelectSkill(_1, _1, SkillTypeEnum.PassiveSkill, _1, _1: true);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandActorSelectSkill).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxUnSelectPassiveSkill(ControllerId _1, int _1, int _1, out int _1)
	{
		RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = new RawBattleCommandActorSelectSkill(_1, _1, SkillTypeEnum.PassiveSkill, _1, _1: false);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandActorSelectSkill).Start();
		_1 = 0;
		return true;
	}

	public bool GiveUp(ControllerId _1, out int _1)
	{
		RawBattleCommandGiveUp rawBattleCommandGiveUp = new RawBattleCommandGiveUp(_1, GiveUpType.GiveUp);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandGiveUp).Start();
		_1 = 0;
		return true;
	}

	public bool StartTeamQuitVote(ControllerId _1, out int _1)
	{
		RawBattleCommandStartTeamQuitVote rawBattleCommandStartTeamQuitVote = new RawBattleCommandStartTeamQuitVote(_1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandStartTeamQuitVote).Start();
		_1 = 0;
		return true;
	}

	public bool JoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1, out int _1)
	{
		RawBattleCommandJoinTeamQuitVote rawBattleCommandJoinTeamQuitVote = new RawBattleCommandJoinTeamQuitVote(_1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandJoinTeamQuitVote).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxBanPick(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		RawBattleCommandBanPick rawBattleCommandBanPick = new RawBattleCommandBanPick(_1, _1, _1, 0u);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandBanPick).Start();
		_1 = 0;
		return true;
	}

	public bool SetFirstAction(ControllerId _1, bool _1, out int _1)
	{
		RawBattleCommandSetFirstAction rawBattleCommandSetFirstAction = new RawBattleCommandSetFirstAction(_1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandSetFirstAction).Start();
		_1 = 0;
		return true;
	}

	public bool UpdatePrepareTeam(ControllerId _1, List<int> _1, out int _1)
	{
		RawBattleCommandUpdatePrepareTeam rawBattleCommandUpdatePrepareTeam = new RawBattleCommandUpdatePrepareTeam(_1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandUpdatePrepareTeam).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxExchangeHandCard(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = new RawBattleCommandCardExchangeHandCard(_1, _1);
		rawBattleCommandCardExchangeHandCard.ExecuteTime = _1;
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandCardExchangeHandCard).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakePlayCard(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		int num = m_clientGameSession._0024cId()._0024IzC();
		RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard = new RawBattleCommandCardPlayCard(_1, num, _1, _1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandCardPlayCard).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakeEndTurn(ControllerId _1, int _1, out int _1)
	{
		int num = m_clientGameSession._0024cId()._0024IzC();
		RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn = new RawBattleCommandCardEndTurn(_1, num, _1, 0);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandCardEndTurn).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakeCastMonsterRefinerSpell(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		int num = m_clientGameSession._0024cId()._0024IzC();
		RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell = new RawBattleCommandCardCastMonsterRefinerSpell(_1, num, _1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandCardCastMonsterRefinerSpell).Start();
		_1 = 0;
		return true;
	}

	public bool ManualActionCtxMakeGMCmd(ControllerId _1, string _1, out int _1)
	{
		int num = m_clientGameSession._0024cId()._0024IzC();
		RawBattleCommandGMCmd rawBattleCommandGMCmd = new RawBattleCommandGMCmd(_1, num, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandGMCmd).Start();
		_1 = 0;
		return true;
	}

	public bool SetReInforceActorInFormation(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		RawBattleCommandSetReInforceActorInFormation rawBattleCommandSetReInforceActorInFormation = new RawBattleCommandSetReInforceActorInFormation(_1, _1, _1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandSetReInforceActorInFormation).Start();
		_1 = 0;
		return true;
	}

	public bool RemoveReInforceActorInFormation(ControllerId _1, int _1, int _1, out int _1)
	{
		RawBattleCommandRemoveReInforceActorInFormation rawBattleCommandRemoveReInforceActorInFormation = new RawBattleCommandRemoveReInforceActorInFormation(_1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandRemoveReInforceActorInFormation).Start();
		_1 = 0;
		return true;
	}

	public bool MoveReInforceActorInFormation(ControllerId _1, int _1, int _1, out int _1)
	{
		RawBattleCommandMoveReInforceActorInFormation rawBattleCommandMoveReInforceActorInFormation = new RawBattleCommandMoveReInforceActorInFormation(_1, _1, _1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024bId(), rawBattleCommandMoveReInforceActorInFormation).Start();
		_1 = 0;
		return true;
	}
}
